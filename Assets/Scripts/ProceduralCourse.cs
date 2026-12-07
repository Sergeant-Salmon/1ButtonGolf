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
    readonly System.Random random = new System.Random();
    static readonly Color Grass = new Color32(112,184,90,255), Stripe = new Color32(125,195,101,255), Wall = new Color32(38,61,53,255), Highlight = new Color32(70,107,84,255);
    static readonly string[][][] Maps = {
        new[]{new[]{"............",".S..........","............","......      ","......      ","....H.      "},new[]{"      ......","      ....H.","............","............",".S..........","............"}},
        new[]{new[]{"............",".S..........","....    ....","....    ....","....    ....","....    ..H."},new[]{"....        ",".S..        ","............","............","        ....","        ..H."}},
        new[]{new[]{"............",".S..........","....WWWW....","....WWWW....","............","..........H."},new[]{"............",".S..    ....","....    ....","....    ....","......AA....","..........H."}},
        new[]{new[]{"............",".S..........","        ....","............","............","....    ..H."},new[]{"............",".S..........","....    ....","....    ....","....    ....","..H.    ...."}},
        new[]{new[]{"............",".S..........","....    ....","....    ....","....WW......","..........H."},new[]{"............",".S..WW......","....WW......","......  ....","....AA  ....","..........H."}}
    };
    static readonly int[] Pars = {3,4,4,5,5};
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
    public void Generate()
    {
        if(!Ready) return;
        foreach(var root in originals) root.SetActive(false);
        if(generated!=null){generated.SetActive(false); UnityEngine.Object.Destroy(generated);}
        generated=new GameObject("Generated Course"); generated.SetActive(false);
        manager.holeObjects=new GameObject[5]; manager.holeStartPositions=new Transform[5]; manager.holePars=(int[])Pars.Clone();
        for(int tier=0;tier<5;tier++) Build(tier);
        generated.SetActive(true);
    }
    void Build(int tier)
    {
        string[] map=Maps[tier][random.Next(Maps[tier].Length)];
        if(!Valid(map)) throw new InvalidOperationException("Disconnected course template");
        int rows=map.Length, cols=map[0].Length;
        float sx=(float)(1.35+random.NextDouble()*.10), sy=(float)(1.35+random.NextDouble()*.15);
        int mx=random.Next(2)==0?1:-1, my=random.Next(2)==0?1:-1;
        Vector2 P(float x,float y)=>new Vector2((x-(cols-1)*.5f)*sx*mx, ((rows-1)*.5f-y)*sy*my);
        bool Open(int x,int y)=>x>=0&&x<cols&&y>=0&&y<rows&&map[y][x]!=' ';
        var root=new GameObject("Generated Hole "+(tier+1)); root.transform.SetParent(generated.transform,false); root.SetActive(false);
        manager.holeObjects[tier]=root;
        var start=new GameObject("StartPosition").transform; start.SetParent(root.transform,false); manager.holeStartPositions[tier]=start;
        for(int y=0;y<rows;y++) for(int x=0;x<cols;x++)
        {
            if(!Open(x,y)) continue;
            Vector2 p=P(x,y); char c=map[y][x];
            Rect(root.transform,"Grass",p,new Vector2(sx+.005f,sy+.005f),0,Grass,-10);
            Rect(root.transform,"Stripe",p+new Vector2(-sx*.25f,0),new Vector2(sx*.5f,sy+.005f),0,Stripe,-9);
            if(c=='S') start.position=p;
            if(c=='H')
            {
                var h=UnityEngine.Object.Instantiate(cup,root.transform); h.transform.position=p; h.transform.rotation=Quaternion.identity; h.gameObject.SetActive(true); h.powerController=manager.powerController;
            }
            if(!Open(x-1,y)) Edge(root.transform,P(x-.5f,y-.5f),P(x-.5f,y+.5f));
            if(!Open(x+1,y)) Edge(root.transform,P(x+.5f,y-.5f),P(x+.5f,y+.5f));
            if(!Open(x,y-1)) Edge(root.transform,P(x-.5f,y-.5f),P(x+.5f,y-.5f));
            if(!Open(x,y+1)) Edge(root.transform,P(x-.5f,y+.5f),P(x+.5f,y+.5f));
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
            else {var h=UnityEngine.Object.Instantiate(sand,root.transform); PlaceHazard(h.transform,p,size);}
            x=end;
        }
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
        Vector2 d=b-a;float angle=Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg;float length=d.magnitude+.28f;Vector2 p=(a+b)*.5f;
        var g=Rect(parent,"Boundary",p,new Vector2(length,.28f),angle,Wall,0);
        var c=g.AddComponent<BoxCollider2D>();c.size=floor.sprite.bounds.size;c.sharedMaterial=wall.sharedMaterial;
        Vector2 normal=new Vector2(-d.y,d.x).normalized;if(Vector2.Dot(normal,new Vector2(-.6f,1))<0)normal=-normal;
        Rect(parent,"Wall Highlight",p+normal*.095f,new Vector2(length,.065f),angle,Highlight,1);
    }
    static bool Valid(string[] map)
    {
        int w=map[0].Length,h=map.Length;var seen=new bool[w,h];var q=new Queue<Vector2Int>();
        for(int y=0;y<h;y++){if(map[y].Length!=w)return false;for(int x=0;x<w;x++)if(map[y][x]=='S'){q.Enqueue(new Vector2Int(x,y));seen[x,y]=true;}}
        var dirs=new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
        while(q.Count>0){var p=q.Dequeue();if(map[p.y][p.x]=='H')return true;foreach(var d in dirs){var n=p+d;if(n.x<0||n.y<0||n.x>=w||n.y>=h||seen[n.x,n.y]||map[n.y][n.x]==' '||map[n.y][n.x]=='W')continue;seen[n.x,n.y]=true;q.Enqueue(n);}}
        return false;
    }
}
