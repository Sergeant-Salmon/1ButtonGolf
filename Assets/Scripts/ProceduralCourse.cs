using System;
using System.Collections.Generic;
using UnityEngine;

// Runtime generator. All templates are connected cell maps; walls follow their outlines.
public sealed class ProceduralCourse
{
    readonly CourseManager manager;
    readonly GameObject[] originals;
    readonly SpriteRenderer floor;
    readonly BoxCollider2D wall;
    readonly HoleController cup;
    readonly WaterHazard water;
    readonly SandTrap sand;
    GameObject generated;
    readonly List<Sprite> wallSprites = new List<Sprite>();
    readonly List<Vector2[]> edges = new List<Vector2[]>();
    readonly Dictionary<int,Sprite> cornerSprites = new Dictionary<int,Sprite>();
    readonly System.Random random = new System.Random();
    static readonly Color Grass = new Color32(112,184,90,255), Stripe = new Color32(125,195,101,255), Wall = new Color32(38,61,53,255), Highlight = new Color32(70,107,84,255);
    static readonly string[][][] Maps = {
        new[]{new[]{"............",".S..........","............","      ......","      ......","      ....H."},new[]{"............","..........H.","............","....        ","....        ",".S..        "}},
        new[]{new[]{"....        ",".S..        ","............","............","        ....","        ..H."},new[]{"............",".S..........","....    ....","....    ....","....AA......","..........H."}},
        new[]{new[]{"............",".S..WW......","....WW..B...","....WW......","............","..........H."},new[]{"............",".S..........","....    ....","....    ....","....    ....","..........H."}},
        new[]{new[]{"............","............","...      ...","...      ...",".S.      .H.","...      ..."},new[]{"............",".S..........","         ...","............","............",".H..        "}},
        new[]{new[]{"............",".S..........","         ...","         ...","............","............","...         ","...         ","............","..........H."},new[]{"............",".S..........","         ...","         ...","............","............","...         ",".H.         "},new[]{"............",".S..WW......","....WW......","...      ...","...      ...","......AA.B..","............","..........H."},new[]{"............",".S..........","...WWW......","...WWW......","...    .....","...    .....","......AA....","..........H."},new[]{"............",".S..........","....    ....","....    ....","....    ....","....    ....","..AA....WW..","..........H."}}
    };
    static readonly int[] Pars = {3,4,4,4,4};
    public ProceduralCourse(CourseManager manager)
    {
        this.manager=manager; originals=(GameObject[])manager.holeObjects.Clone();
        foreach(var root in originals)
        {
            foreach(var r in root.GetComponentsInChildren<SpriteRenderer>(true)) if(r.name=="CourseFloor" && floor==null) floor=r;
            foreach(var c in root.GetComponentsInChildren<BoxCollider2D>(true)) if(!c.isTrigger && c.GetComponent<SpriteRenderer>()!=null && wall==null) wall=c;
            if(cup==null) cup=root.GetComponentInChildren<HoleController>(true);
            if(water==null) water=root.GetComponentInChildren<WaterHazard>(true);
            if(sand==null) sand=root.GetComponentInChildren<SandTrap>(true);
        }
    }
    public bool Ready => floor!=null && floor.sprite!=null && wall!=null && cup!=null && water!=null && sand!=null;
    public void Generate(int holeNumber)
    {
        if(!Ready) return;
        foreach(var root in originals) root.SetActive(false);
        if(generated!=null){generated.SetActive(false); UnityEngine.Object.Destroy(generated);}
        foreach(var sprite in wallSprites) UnityEngine.Object.Destroy(sprite);
        wallSprites.Clear(); edges.Clear();
        generated=new GameObject("Generated Course"); generated.SetActive(false);
        manager.holeObjects=new GameObject[1]; manager.holeStartPositions=new Transform[1]; int tier=Mathf.Min(4,(holeNumber-1)/2); manager.holePars=new[]{Pars[tier]};
        Build(tier);
        generated.SetActive(true);
    }
    int lastTier=-1, lastMap=-1;
    void Build(int tier)
    {
        int choice=random.Next(Maps[tier].Length);
        if(tier==lastTier && choice==lastMap) choice=(choice+1)%Maps[tier].Length;
        lastTier=tier; lastMap=choice;
        string[] map=Maps[tier][choice];
        if(tier==4 && choice<=1) manager.holePars[0]=5;
        if(!Valid(map)) throw new InvalidOperationException("Disconnected course template");
        int rows=map.Length, cols=map[0].Length;
        float sx=(float)(1.35+random.NextDouble()*.10), sy=Mathf.Min((float)(1.35+random.NextDouble()*.15),9.2f/rows);
        int mx=random.Next(2)==0?1:-1, my=random.Next(2)==0?1:-1;
        Vector2 P(float x,float y)=>new Vector2((x-(cols-1)*.5f)*sx*mx, ((rows-1)*.5f-y)*sy*my);
        bool Open(int x,int y)=>x>=0&&x<cols&&y>=0&&y<rows&&map[y][x]!=' ';
        var root=new GameObject("Generated Hole "+(tier+1)); root.transform.SetParent(generated.transform,false); root.SetActive(false);
        manager.holeObjects[0]=root;
        var start=new GameObject("StartPosition").transform; start.SetParent(root.transform,false); manager.holeStartPositions[0]=start;
        for(int y=0;y<rows;y++) for(int x=0;x<cols;x++)
        {
            if(!Open(x,y)) continue;
            Vector2 p=P(x,y); char c=map[y][x];
            bool tl=!Open(x-1,y)&&!Open(x,y-1), tr=!Open(x+1,y)&&!Open(x,y-1);
            bool bl=!Open(x-1,y)&&!Open(x,y+1), br=!Open(x+1,y)&&!Open(x,y+1);
            int mask=(tl?1:0)|(tr?2:0)|(br?4:0)|(bl?8:0);
            if(mask==0) Rect(root.transform,"Grass",p,new Vector2(sx+.005f,sy+.005f),0,x%2==0?Stripe:Grass,-10);
            else {
                var tile=Rect(root.transform,"Chamfered Grass",p,new Vector2(sx,sy),0,x%2==0?Stripe:Grass,-10);
                tile.GetComponent<SpriteRenderer>().sprite=CornerSprite(mask);
                tile.transform.localScale=new Vector3(sx*mx,sy*my,1);
            }
            const float k=.38f;
            if(tl) Edge(root.transform,P(x-.5f+k,y-.5f),P(x-.5f,y-.5f+k));
            if(tr) Edge(root.transform,P(x+.5f-k,y-.5f),P(x+.5f,y-.5f+k));
            if(bl) Edge(root.transform,P(x-.5f+k,y+.5f),P(x-.5f,y+.5f-k));
            if(br) Edge(root.transform,P(x+.5f-k,y+.5f),P(x+.5f,y+.5f-k));
            if(c=='S') start.position=p;
            if(c=='B') Edge(root.transform,p+new Vector2(-sx*.38f,-sy*.38f),p+new Vector2(sx*.38f,sy*.38f));
            if(c=='H')
            {
                var h=UnityEngine.Object.Instantiate(cup,root.transform); h.transform.position=p; h.transform.rotation=Quaternion.identity; h.gameObject.SetActive(true); h.powerController=manager.powerController;
            }
            if(!Open(x-1,y)) Edge(root.transform,P(x-.5f,y-.5f+(tl?k:0)),P(x-.5f,y+.5f-(bl?k:0)));
            if(!Open(x+1,y)) Edge(root.transform,P(x+.5f,y-.5f+(tr?k:0)),P(x+.5f,y+.5f-(br?k:0)));
            if(!Open(x,y-1)) Edge(root.transform,P(x-.5f+(tl?k:0),y-.5f),P(x+.5f-(tr?k:0),y-.5f));
            if(!Open(x,y+1)) Edge(root.transform,P(x-.5f+(bl?k:0),y+.5f),P(x+.5f-(br?k:0),y+.5f));
        }
        DrawWallVisuals(root.transform);
        SpiniPresentation.Background(Camera.main,floor);
        foreach(var tile in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            if(tile.name!="Grass" && tile.name!="Chamfered Grass") continue;
            var shadow=new GameObject("Course Shadow"); shadow.transform.SetParent(root.transform,false);
            shadow.transform.position=tile.transform.position+new Vector3(.18f,-.24f,0);
            shadow.transform.localScale=tile.transform.localScale;
            var sr=shadow.AddComponent<SpriteRenderer>();sr.sprite=tile.sprite;sr.sharedMaterial=tile.sharedMaterial;
            sr.sortingLayerID=tile.sortingLayerID;sr.sortingOrder=-20;sr.color=new Color32(18,31,25,255);
        }
        // Merge horizontal hazard runs into individual ponds/bunkers; preserve source trigger and particles.
        for(int y=0;y<rows;y++) for(int x=0;x<cols;x++)
        {
            char c=map[y][x]; if(c!='W'&&c!='A') continue;
            int end=x; while(end+1<cols&&map[y][end+1]==c)end++;
            // Adjacent identical rows are merged too.
            if(y>0 && SameRun(map,y-1,x,end,c)){x=end;continue;}
            int bottom=y; while(bottom+1<rows&&SameRun(map,bottom+1,x,end,c))bottom++;
            Vector2 p=P((x+end)*.5f,(y+bottom)*.5f); Vector2 size=new Vector2((end-x+1)*sx*.82f,(bottom-y+1)*sy*.82f);
            if(c=='W') {var h=UnityEngine.Object.Instantiate(water,root.transform); PlaceHazard(h.transform,p,size); h.ballStartPosition=start; h.powerController=manager.powerController;}
            else {var h=UnityEngine.Object.Instantiate(sand,root.transform); PlaceHazard(h.transform,p,size); h.speedMultiplier=.96f;}
            x=end;
        }
    }
    Sprite CornerSprite(int mask)
    {
        if(cornerSprites.TryGetValue(mask,out var existing)) return existing;
        var tex=Texture2D.whiteTexture;
        var sprite=Sprite.Create(tex,new UnityEngine.Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),tex.width,0,SpriteMeshType.FullRect);
        const float k=.38f;
        var v=new List<Vector2>();
        // Clockwise perimeter, matching the unmirrored cell coordinates.
        if((mask&1)!=0){v.Add(new Vector2(-.5f,.5f-k));v.Add(new Vector2(-.5f+k,.5f));}else v.Add(new Vector2(-.5f,.5f));
        if((mask&2)!=0){v.Add(new Vector2(.5f-k,.5f));v.Add(new Vector2(.5f,.5f-k));}else v.Add(new Vector2(.5f,.5f));
        if((mask&4)!=0){v.Add(new Vector2(.5f,-.5f+k));v.Add(new Vector2(.5f-k,-.5f));}else v.Add(new Vector2(.5f,-.5f));
        if((mask&8)!=0){v.Add(new Vector2(-.5f+k,-.5f));v.Add(new Vector2(-.5f,-.5f+k));}else v.Add(new Vector2(-.5f,-.5f));
        var triangles=new List<ushort>();
        for(int i=1;i<v.Count-1;i++){triangles.Add(0);triangles.Add((ushort)i);triangles.Add((ushort)(i+1));}
        // OverrideGeometry expects vertices in sprite rect pixel coordinates.
        for(int i=0;i<v.Count;i++) v[i]=new Vector2((v[i].x+.5f)*tex.width,(v[i].y+.5f)*tex.height);
        sprite.OverrideGeometry(v.ToArray(),triangles.ToArray());
        cornerSprites[mask]=sprite;return sprite;
    }
    static bool SameRun(string[] map,int y,int a,int b,char c){if(a>0&&map[y][a-1]==c)return false;if(b+1<map[y].Length&&map[y][b+1]==c)return false;for(int x=a;x<=b;x++)if(map[y][x]!=c)return false;return true;}
    void PlaceHazard(Transform t,Vector2 p,Vector2 size)
    {
        t.position=p; t.rotation=Quaternion.identity; var r=t.GetComponent<SpriteRenderer>(); var b=r.sprite.bounds.size;
        t.localScale=new Vector3(size.x/b.x,size.y/b.y,1); t.gameObject.SetActive(true);
    }
    GameObject Rect(Transform parent,string name,Vector2 p,Vector2 size,float angle,Color colour,int order)
    {
        var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.position=p;g.transform.rotation=Quaternion.Euler(0,0,angle);
        var r=g.AddComponent<SpriteRenderer>();r.sprite=floor.sprite;r.sharedMaterial=floor.sharedMaterial;r.sortingLayerID=floor.sortingLayerID;r.sortingOrder=order;r.color=colour;
        var b=r.sprite.bounds.size;g.transform.localScale=new Vector3(size.x/b.x,size.y/b.y,1);return g;
    }
    void Edge(Transform parent,Vector2 a,Vector2 b)
    {
        Vector2 d=b-a;float angle=Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg;float length=d.magnitude+.14f;Vector2 p=(a+b)*.5f;
        var g=Rect(parent,"Boundary",p,new Vector2(length,.28f),angle,Wall,0);
        var c=g.AddComponent<BoxCollider2D>();c.size=floor.sprite.bounds.size;c.sharedMaterial=wall.sharedMaterial;
        g.GetComponent<SpriteRenderer>().enabled=false;
        edges.Add(new[]{a,b});
    }
    // Visual joins are independent of the original physics rectangles.
    static Vector2 Normal(Vector2 d) => new Vector2(-d.y,d.x).normalized;
    Vector2 Join(int index, Vector2 endpoint, Vector2 normal)
    {
        for(int j=0;j<edges.Count;j++)
        {
            if(j==index) continue;
            var e=edges[j];
            if((e[0]-endpoint).sqrMagnitude>0.000001f && (e[1]-endpoint).sqrMagnitude>0.000001f) continue;
            // For right-angle joins choose the normal pointing to the same
            // side of the continuous path, not an arbitrary perpendicular.
            Vector2 currentAway=(edges[index][0]-endpoint).sqrMagnitude<0.000001f ? edges[index][1]-endpoint : edges[index][0]-endpoint;
            Vector2 otherAway=(e[0]-endpoint).sqrMagnitude<0.000001f ? e[1]-endpoint : e[0]-endpoint;
            Vector2 other=Normal(-otherAway);
            if(Vector2.Dot(Normal(currentAway),normal)<0) other=-other;
            float denominator=1f+Vector2.Dot(normal,other);
            if(denominator>0.25f) return (normal+other)/denominator;
        }
        return normal;
    }
    void DrawWallVisuals(Transform parent)
    {
        for(int i=0;i<edges.Count;i++)
        {
            Vector2 a=edges[i][0], b=edges[i][1];
            Vector2 n=Normal(b-a), ja=Join(i,a,n), jb=Join(i,b,n);
            WallQuad(parent,a,b,ja,jb,-.14f,.14f,Wall,0);
            float side=Vector2.Dot(n,new Vector2(-.6f,1f))>=0?1f:-1f;
            WallQuad(parent,a,b,ja,jb,.075f*side,.14f*side,Highlight,1);
        }
    }
    void WallQuad(Transform parent,Vector2 a,Vector2 b,Vector2 ja,Vector2 jb,float lo,float hi,Color colour,int order)
    {
        var v=new[]{a+ja*lo,b+jb*lo,b+jb*hi,a+ja*hi};
        if(lo>hi){var t=v[1];v[1]=v[3];v[3]=t;}
        // Sprite geometry uses pixel coordinates. Reverse to clockwise winding.
        Array.Reverse(v);
        Vector2 min=v[0],max=v[0];
        foreach(var point in v){min=Vector2.Min(min,point);max=Vector2.Max(max,point);}
        Vector2 size=max-min;
        if(size.x<.0001f || size.y<.0001f) return;
        var tex=Texture2D.whiteTexture;
        var sprite=Sprite.Create(tex,new UnityEngine.Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),tex.width,0,SpriteMeshType.FullRect);
        for(int k=0;k<v.Length;k++) v[k]=new Vector2((v[k].x-min.x)/size.x*tex.width,(v[k].y-min.y)/size.y*tex.height);
        sprite.OverrideGeometry(v,new ushort[]{0,1,2,0,2,3});
        wallSprites.Add(sprite);
        var g=new GameObject(order==0?"Joined Wall":"Joined Highlight");
        g.transform.SetParent(parent,false);g.transform.position=(min+max)*.5f;
        g.transform.localScale=new Vector3(size.x,size.y,1);
        var r=g.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sharedMaterial=floor.sharedMaterial;r.sortingLayerID=floor.sortingLayerID;r.sortingOrder=order;r.color=colour;
    }
    static bool Valid(string[] map)
    {
        int w=map[0].Length,h=map.Length;var seen=new bool[w,h];var q=new Queue<Vector2Int>();
        for(int y=0;y<h;y++){if(map[y].Length!=w)return false;for(int x=0;x<w;x++)if(map[y][x]=='S'){q.Enqueue(new Vector2Int(x,y));seen[x,y]=true;}}
        var dirs=new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
        while(q.Count>0){var p=q.Dequeue();if(map[p.y][p.x]=='H')return true;foreach(var d in dirs){var n=p+d;if(n.x<0||n.y<0||n.x>=w||n.y>=h||seen[n.x,n.y]||map[n.y][n.x]==' '||(map[n.y][n.x]=='W'||map[n.y][n.x]=='B'))continue;seen[n.x,n.y]=true;q.Enqueue(n);}}
        return false;
    }
}
