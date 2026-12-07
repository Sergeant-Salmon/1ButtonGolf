using UnityEngine;

public static class SpiniPresentation
{
    static AudioSource audio;
    static AudioClip good, normal, streak, end;
    public static void Background(Camera camera, SpriteRenderer reference)
    {
        if (!camera || !reference || camera.transform.Find("Spini Background")) return;
        var tex = new Texture2D(768,432,TextureFormat.RGBA32,false);
        tex.filterMode=FilterMode.Bilinear; tex.wrapMode=TextureWrapMode.Clamp;
        var pixels=new Color32[768*432];
        Color centre=new Color32(41,66,55,255), edge=new Color32(23,42,34,255);
        for(int y=0;y<432;y++) for(int x=0;x<768;x++) {
            float u=(x-383.5f)/384f,v=(y-215.5f)/216f;
            Color c=Color.Lerp(centre,edge,Mathf.Clamp01(Mathf.Sqrt(u*u+v*v)*.8f));
            float dx=x%24-12,dy=y%24-12;
            if(dx*dx+dy*dy<2.5f) c=Color.Lerp(c,new Color32(145,181,155,255),.12f);
            pixels[y*768+x]=c;
        }
        tex.SetPixels32(pixels);tex.Apply();
        var g=new GameObject("Spini Background");g.transform.SetParent(camera.transform,false);
        g.transform.localPosition=new Vector3(0,0,20);
        var r=g.AddComponent<SpriteRenderer>();r.sprite=Sprite.Create(tex,new Rect(0,0,768,432),new Vector2(.5f,.5f),432);
        r.sharedMaterial=reference.sharedMaterial;r.sortingLayerID=reference.sortingLayerID;r.sortingOrder=-100;
        float h=camera.orthographicSize*2;g.transform.localScale=new Vector3(h*Mathf.Max(1,camera.aspect/(16f/9f))*1.12f,h*1.12f,1);
    }
    public static void Reward(MonoBehaviour owner,bool clean,int multiplier,int strokes,int delta)
    {
        var a=SpiniAudio.Instance;
        bool played=a && SpiniAudio.Play(strokes==1?a.holeInOne:delta>0?a.birdie:delta==0?a.par:a.overPar);
        if(!played){Init(owner); audio.PlayOneShot(clean?(multiplier>1?streak:good):normal,.65f*(a?a.effectsVolume:1));}
        if(a && clean && multiplier>1) SpiniAudio.Play(a.multiplierIncrease);
        if(a && !clean) SpiniAudio.Play(a.streakBroken);
    }
    public static void GameOver(MonoBehaviour owner){var a=SpiniAudio.Instance;if(a && SpiniAudio.Play(a.gameOver))return;Init(owner);audio.PlayOneShot(end,.65f*(a?a.effectsVolume:1));}
    static void Init(MonoBehaviour owner)
    {
        if(audio) return;
        audio=owner.gameObject.AddComponent<AudioSource>();audio.playOnAwake=false;audio.spatialBlend=0;
        good=Tone("Clean hole",new float[]{523,659,784});normal=Tone("Hole complete",new float[]{440,523});
        streak=Tone("Multiplier",new float[]{523,659,784,1047});end=Tone("Run over",new float[]{392,330,262});
    }
    static AudioClip Tone(string name,float[] notes)
    {
        const int rate=22050, step=2205, length=4400;
        var data=new float[(notes.Length-1)*step+length];
        for(int n=0;n<notes.Length;n++) for(int i=0;i<length;i++) {
            float t=i/(float)rate, env=Mathf.Min(1,i/110f)*Mathf.Pow(1-i/(float)length,2);
            data[n*step+i]+=.19f*env*(Mathf.Sin(2*Mathf.PI*notes[n]*t)+.18f*Mathf.Sin(4*Mathf.PI*notes[n]*t));
        }
        var clip=AudioClip.Create(name,data.Length,1,rate,false);clip.SetData(data,0);return clip;
    }
}
