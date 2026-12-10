using System;
using UnityEngine;

// Executes the two neural networks from the supplied ONNX using the same raw inputs.
public static class AdaptiveModel
{
    static float[] Decode(string data) {
        byte[] b = Convert.FromBase64String(data);
        float[] a = new float[b.Length / 4];
        for (int i = 0; i < a.Length; i++) {
            if (!BitConverter.IsLittleEndian) Array.Reverse(b, i * 4, 4);
            a[i] = BitConverter.ToSingle(b, i * 4);
        }
        return a;
    }
    static readonly float[][] CW = { Decode(AdaptiveModelWeights.cW0), Decode(AdaptiveModelWeights.cW1), Decode(AdaptiveModelWeights.cW2) };
    static readonly float[][] CB = { Decode(AdaptiveModelWeights.cB0), Decode(AdaptiveModelWeights.cB1), Decode(AdaptiveModelWeights.cB2) };
    static readonly float[][] RW = { Decode(AdaptiveModelWeights.rW0), Decode(AdaptiveModelWeights.rW1), Decode(AdaptiveModelWeights.rW2) };
    static readonly float[][] RB = { Decode(AdaptiveModelWeights.rB0), Decode(AdaptiveModelWeights.rB1), Decode(AdaptiveModelWeights.rB2) };
    static readonly float[] Lo = { .5f,.7f,.1f,.3f,0f,.3f }, Hi = { 3f,3.5f,2.3f,2.8f,1.8f,3.5f };
    static readonly float[] Step = { .26f,.30f,.20f,.26f,.23f,.33f }, Sign = { -1,-1,1,1,1,1 };
    static readonly float[] Easy = {2.2f,3f,.3f,.7f,.1f,.7f}, Hard = {.65f,1.05f,1.7f,2.5f,1.4f,3.1f};
    public static bool Valid(float[] x) {
        if (x == null || x.Length < 6) return false;
        for(int i=0;i<6;i++) if(float.IsNaN(x[i]) || float.IsInfinity(x[i]) || x[i]<Lo[i] || x[i]>Hi[i]) return false;
        return x[0]<=x[1] && x[2]<=x[3] && x[4]<=x[5];
    }
    static float[] Network(float[] a,float[][] w,float[][] b) {
        for(int l=0;l<3;l++) {
            float[] y=new float[b[l].Length];
            for(int j=0;j<y.Length;j++) {
                double sum=b[l][j];
                for(int i=0;i<a.Length;i++) sum+=(double)a[i]*w[l][i*y.Length+j];
                y[j]=(float)(l<2?Math.Max(0,sum):sum);
            }
            a=y;
        }
        return a;
    }
    public static void Predict(float[] x,out float[] probabilities,out float[] raw) {
        if(x==null || x.Length!=9 || !Valid(x) || x[6]<0 || x[7]<0 || x[6]+x[7]!=10 || x[6]!=Mathf.Floor(x[6]) || x[7]!=Mathf.Floor(x[7]) || !(x[8]>=.1f && x[8]<=15f)) throw new ArgumentException("Invalid DDA features");
        probabilities=Network(x,CW,CB); raw=Network(x,RW,RB);
        float max=Mathf.Max(probabilities),sum=0;
        for(int i=0;i<5;i++){probabilities[i]=Mathf.Exp(probabilities[i]-max);sum+=probabilities[i];}
        for(int i=0;i<5;i++) probabilities[i]/=sum;
    }
    public static float[] Guard(float[] x,float[] raw) {
        float score=x[6]/10f-.065f*Mathf.Clamp(x[8]-2f,-1f,4f);
        int direction=score>=.79f?1:score<=.48f?-1:0;
        float[] y=new float[6];
        for(int i=0;i<6;i++){
            if(float.IsNaN(raw[i])||float.IsInfinity(raw[i])) throw new ArgumentException("Nonfinite prediction");
            float d=direction*Sign[i];
            y[i]=Mathf.Clamp(x[i]+d*Mathf.Clamp(d*(raw[i]-x[i]),0,Step[i]),Lo[i],Hi[i]);
        }
        for(int i=0;i<6;i+=2) if(y[i]>y[i+1]) {if(direction*Sign[i]>0)y[i]=y[i+1];else y[i+1]=y[i];}
        return y;
    }
    public static int Level(float[] y){float s=0;for(int i=0;i<6;i++)s+=(y[i]-Easy[i])/(Hard[i]-Easy[i]);return Mathf.Clamp(Mathf.FloorToInt(s/6*4+1.5f),1,5);}
}
