using UnityEngine;
using System.Collections.Generic;

public class AdaptiveDifficultyManager : MonoBehaviour
{
    [Header("Existing player components")]
    [SerializeField] PlayerJump playerJump;
    [SerializeField] LandingDetector landingDetector;
    [SerializeField] GroundDetector groundDetector;
    [SerializeField] FallDetector fallDetector;
    [Header("Set only after testing reachable gaps in your game")]
    [SerializeField] float minimumSafeWidth = 1.2f;
    [SerializeField] float maximumSafeVerticalGap = 1.5f;
    [SerializeField] float maximumSafeHorizontalGap = 1.8f;
    [Tooltip("Disable to keep the original fixed generator configuration.")]
    [SerializeField] bool enableAdaptation = true;
    public bool Active => enableAdaptation && PlayerProfileManager.SelectedMode == GameMode.Accessible;
    public int DifficultyLevel { get; private set; }
    public int ConfigurationVersion { get; private set; }
    public int WindowCount => count;
    float[] configuration;
    readonly Dictionary<Platform,int> versions = new Dictionary<Platform,int>();
    int count, successes, dwellCount, jumpVersion;
    float dwell, sumDwell, jumpDwell, startY;
    bool pending, ended, ready, seenGround;
    Platform previous;
    int previousID;
    bool sourceCurrent;

    public void Initialize(float minWidth,float maxWidth,float minVertical,float maxVertical,float minHorizontal,float maxHorizontal)
    {
        configuration=new[]{minWidth,maxWidth,minVertical,maxVertical,minHorizontal,maxHorizontal};
        ready=AdaptiveModel.Valid(configuration) && IsSafe(configuration);
        if(Active && !ready) Debug.LogWarning("DDA: baseline outside model limits or configured safety limits. Fixed gameplay retained.",this);
        if(ready) DifficultyLevel=AdaptiveModel.Level(configuration);
    }
    bool IsSafe(float[] y) => y[0]>=minimumSafeWidth && y[3]<=maximumSafeVerticalGap && y[5]<=maximumSafeHorizontalGap;
    public bool TryGetBounds(out float[] bounds) {
        bounds=null;
        if(!Active || !ready || ended)return false;
        bounds=(float[])configuration.Clone();return true;
    }
    public void StampPlatform(Platform p) {
        if(Active && ready && p!=null)versions[p]=ConfigurationVersion;
    }
    bool IsCurrent(Platform p) => p!=null && versions.TryGetValue(p,out int v) && v==ConfigurationVersion;
    void OnEnable() {
        if(!playerJump || !landingDetector || !groundDetector || !fallDetector) {
            Debug.LogError("DDA: assign all four player references.",this);enabled=false;return;
        }
        playerJump.Jumped+=OnJump;
        landingDetector.SurfaceLanded+=OnLanding;
        fallDetector.Fallen+=OnFall;
    }
    void OnDisable(){
        if(playerJump)playerJump.Jumped-=OnJump;
        if(landingDetector)landingDetector.SurfaceLanded-=OnLanding;
        if(fallDetector)fallDetector.Fallen-=OnFall;
    }
    void FixedUpdate(){
        if(!Active||!ready||ended)return;
        if(!pending && groundDetector.IsGrounded){dwell+=Time.fixedDeltaTime;seenGround=true;}
    }
    void OnJump(){
        if(!Active||!ready||ended||pending)return;
        pending=true;startY=playerJump.transform.position.y;jumpVersion=ConfigurationVersion;
        jumpDwell=seenGround?dwell:float.NaN;dwell=0;seenGround=false;
        previous=landingDetector.CurrentPlatform;
        previousID=previous!=null?previous.PlatformID:-1;
        sourceCurrent=(ConfigurationVersion==0 && previous==null) || IsCurrent(previous);
    }
    void OnLanding(Collider2D surface){
        if(!Active||!ready||ended)return;
        if(pending){
            Platform target=surface.GetComponentInParent<Platform>();
            bool sameSource=target!=null && target==previous && target.PlatformID==previousID;
            bool valid=sourceCurrent && jumpVersion==ConfigurationVersion &&
                (IsCurrent(target) || (target==null && ConfigurationVersion==0));
            bool success=target!=null && !sameSource && playerJump.transform.position.y-startY>.2f;
            pending=false;
            if(valid)Record(success);else ResetWindow();
        }
        dwell=0;seenGround=true;
    }
    void OnFall(){
        if(!Active||!ready||ended)return;
        if(pending && sourceCurrent && jumpVersion==ConfigurationVersion){
            // Terminal outcome is recorded, but never adapt a finished session.
            count++;if(jumpDwell>=.1f && jumpDwell<=15f){sumDwell+=jumpDwell;dwellCount++;}
        }
        ended=true;pending=false;
    }
    void ResetWindow(){count=successes=dwellCount=0;sumDwell=0;}
    void Record(bool success){
        count++;if(success)successes++;
        if(jumpDwell>=.1f && jumpDwell<=15f){sumDwell+=jumpDwell;dwellCount++;}
        Debug.Log($"DDA window: {count}/10; successes={successes}",this);
        if(count<10)return;
        float[] x=new float[9];System.Array.Copy(configuration,x,6);
        x[6]=successes;x[7]=10-successes;x[8]=dwellCount>0?sumDwell/dwellCount:2f;
        try{
            AdaptiveModel.Predict(x,out float[] probabilities,out float[] raw);
            float[] result=AdaptiveModel.Guard(x,raw);
            // Additional project-specific limits; these never push a valid baseline toward harder settings.
            result[0]=Mathf.Max(result[0],minimumSafeWidth);
            result[1]=Mathf.Max(result[1],result[0]);
            result[3]=Mathf.Min(result[3],maximumSafeVerticalGap);
            result[2]=Mathf.Min(result[2],result[3]);
            result[5]=Mathf.Min(result[5],maximumSafeHorizontalGap);
            result[4]=Mathf.Min(result[4],result[5]);
            if(AdaptiveModel.Valid(result) && IsSafe(result)){
                bool changed=false;for(int i=0;i<6;i++)changed|=Mathf.Abs(result[i]-configuration[i])>.00001f;
                if(changed){configuration=result;ConfigurationVersion++;DifficultyLevel=AdaptiveModel.Level(result);}
                Debug.Log($"DDA level {DifficultyLevel}, epoch {ConfigurationVersion}, bounds: "+string.Join(", ",configuration),this);
            }else Debug.LogWarning("DDA prediction rejected by tested safety limits; previous settings retained.",this);
        }catch(System.Exception e){Debug.LogWarning("DDA fallback: "+e.Message,this);}
        ResetWindow();
    }
    [ContextMenu("Test trained model")]
    void SelfTest(){
        float[] x={1.57831705f,2.15561008f,.77912301f,1.40441799f,.56448001f,1.72185397f,10f,0f,1.48211801f};
        float[] expected={1.45008445f,1.99491191f,.90253401f,1.57432592f,.72802830f,1.96184146f};
        AdaptiveModel.Predict(x,out float[] probabilities,out float[] raw);
        float error=0;for(int i=0;i<6;i++)error=Mathf.Max(error,Mathf.Abs(raw[i]-expected[i]));
        if(error<.0001f && probabilities[2]>.999f)Debug.Log("DDA model self-test PASS; max error "+error,this);
        else Debug.LogError("DDA model self-test FAILED; max error "+error,this);
    }
    // Choose a signed horizontal distance that is feasible within the actual walls.
    // If the requested minimum cannot fit, choose zero rather than cross a wall.
    public static float ChooseX(float lastX,float minGap,float maxGap,float minX,float maxX){
        if(minX>maxX)return (minX+maxX)*.5f;
        lastX=Mathf.Clamp(lastX,minX,maxX);
        float left=Mathf.Min(maxGap,lastX-minX),right=Mathf.Min(maxGap,maxX-lastX);
        bool l=left>=minGap,r=right>=minGap;
        if(!l&&!r)return lastX;
        bool goRight=r&&(!l||Random.value>.5f);
        return lastX+(goRight?Random.Range(minGap,right):-Random.Range(minGap,left));
    }
}
