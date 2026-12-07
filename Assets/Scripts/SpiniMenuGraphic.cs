using UnityEngine;
using UnityEngine.UI;

public class SpiniMenuGraphic : MaskableGraphic
{
    static readonly Color Cream = new Color32(255,245,220,255);
    static readonly Color Lime = new Color32(166,217,119,255);
    static readonly Color Green = new Color32(70,107,84,255);
    static readonly Color Dark = new Color32(23,37,31,255);

    float phase;
    void Update()
    {
        if (!Application.isPlaying) return;
        phase=Mathf.Repeat(Time.unscaledTime,3.5f)/3.5f;
        SetVerticesDirty();
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Vector2 a = new Vector2(-290,-35), b = new Vector2(290,-5);
        for (int i=0;i<19;i++)
        {
            float t0=(i+.45f)/20f, t1=(i+.95f)/20f;
            if(t0<.055f || t1>.94f) continue;
            Line(vh, Curve(a,b,t0), Curve(a,b,t1), 4f, Lime);
        }

        Disc(vh,b,34,Lime);
        Disc(vh,b,25,Green);
        Disc(vh,b,20,Dark);
        float t=Mathf.Clamp01((phase-.15f)/.47f);
        float radius=22*(1-Mathf.Clamp01((phase-.60f)/.09f));
        if(radius>.1f) Disc(vh,Curve(a,b,t),radius,Cream);
        if(phase>.63f && phase<.88f) {
            float f=(phase-.63f)/.25f; Color c=Lime;c.a=(1-f)*.65f;
            float r=Mathf.Lerp(35,57,f);
            for(int i=0;i<48;i++) {
                float a0=i*Mathf.PI*2/48,a1=(i+1)*Mathf.PI*2/48;
                Line(vh,b+new Vector2(Mathf.Cos(a0),Mathf.Sin(a0))*r,b+new Vector2(Mathf.Cos(a1),Mathf.Sin(a1))*r,3,c);
            }
        }
    }
    static Vector2 Curve(Vector2 a,Vector2 b,float t)
    { return Vector2.Lerp(a,b,t)+Vector2.up*(85f*4f*t*(1f-t)); }
    static void Disc(VertexHelper vh,Vector2 p,float r,Color c)
    {
        int start=vh.currentVertCount;
        vh.AddVert(p,c,Vector2.zero);
        for(int i=0;i<=48;i++)
        {
            float angle=i*Mathf.PI*2/48;
            vh.AddVert(p+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*r,c,Vector2.zero);
            if(i>0) vh.AddTriangle(start,start+i,start+i+1);
        }
    }
    static void Line(VertexHelper vh,Vector2 a,Vector2 b,float width,Color c)
    {
        Vector2 d=(b-a).normalized, n=new Vector2(-d.y,d.x)*width*.5f;
        int k=vh.currentVertCount;
        vh.AddVert(a+n,c,Vector2.zero); vh.AddVert(a-n,c,Vector2.zero);
        vh.AddVert(b-n,c,Vector2.zero); vh.AddVert(b+n,c,Vector2.zero);
        vh.AddTriangle(k,k+1,k+2); vh.AddTriangle(k,k+2,k+3);
    }
}
