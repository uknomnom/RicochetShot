using System;
using System.Collections.Generic;
using System.Globalization;

namespace RicochetShot
{
    // Engine-independent simulation. Unity and the CLI tests use this exact file.
    public struct V2
    {
        public float X, Y;
        public V2(float x, float y) { X = x; Y = y; }
        public float Length { get { return (float)Math.Sqrt(X * X + Y * Y); } }
        public V2 Unit { get { float n = Length; return n > 0.00001f ? this / n : new V2(1, 0); } }
        public static V2 operator +(V2 a, V2 b) { return new V2(a.X+b.X,a.Y+b.Y); }
        public static V2 operator -(V2 a, V2 b) { return new V2(a.X-b.X,a.Y-b.Y); }
        public static V2 operator *(V2 a, float s) { return new V2(a.X*s,a.Y*s); }
        public static V2 operator /(V2 a, float s) { return new V2(a.X/s,a.Y/s); }
        public static float Dot(V2 a, V2 b) { return a.X*b.X+a.Y*b.Y; }
        public static V2 Reflect(V2 d, V2 n) { return d - n * (2 * Dot(d,n)); }
        public bool Finite { get { return !float.IsNaN(X) && !float.IsNaN(Y) && !float.IsInfinity(X) && !float.IsInfinity(Y); } }
    }
    public class Wall
    {
        public float X,Y,W,H; public bool Absorb;
        public Wall(float x,float y,float w,float h,bool absorb=false) { X=x;Y=y;W=w;H=h;Absorb=absorb; }
    }
    public class Target
    {
        public V2 P; public int HP, InitialHP; public float Radius=20;
        public Target(float x,float y,int hp=1) { P=new V2(x,y);HP=InitialHP=hp; }
    }
    public class Level
    {
        public string Name, Hint; public V2 Gun; public int Ammo, Par;
        public Wall[] Walls; public Target[] Targets;
        public Level(string name,string hint,V2 gun,int ammo,int par,Wall[] walls,Target[] targets)
        { Name=name;Hint=hint;Gun=gun;Ammo=ammo;Par=par;Walls=walls;Targets=targets; }
    }
    public static class Levels
    {
        public static Level[] All()
        {
            V2 gun=new V2(150,590);
            return new [] {
                new Level("Khởi động", "Di chuột để ngắm. Nhấn chuột trái để bắn.",gun,5,2,
                    new Wall[0],new []{new Target(500,480),new Target(900,250)}),
                new Level("Qua bức tường", "Tường tối hấp thụ đạn. Thử bật qua mép trên!",gun,3,1,
                    new []{new Wall(500,350,60,340,true)},new []{new Target(900,550)}),
                new Level("Một phát, ba đích", "Đạn xuyên qua mục tiêu đã trúng. Tìm đường thẳng nối cả ba.",gun,3,1,
                    new Wall[0],new []{new Target(480,440),new Target(740,322),new Target(1000,204)}),
                new Level("Chọn đường bay", "Xanh: bật lại. Tối: hấp thụ. Quan sát đường ngắm.",gun,4,2,
                    new []{new Wall(520,330,55,360,true),new Wall(760,260,140,22)},
                    new []{new Target(930,555),new Target(420,240)}),
                new Level("Phát bắn quyết định", "Mục tiêu tím có giáp: cần hai viên đạn khác nhau.",gun,6,4,
                    new []{new Wall(500,350,55,340,true),new Wall(720,260,140,22)},
                    new []{new Target(960,530,2),new Target(350,250),new Target(430,215)})
            };
        }
    }
    public struct Hit
    {
        public bool Found, Absorb; public float Distance; public V2 Normal;
    }
    public static class Geometry
    {
        const float Eps=0.0001f;
        public static float Circle(V2 p,V2 d,V2 center,float r,float max)
        {
            V2 m=p-center; float c=V2.Dot(m,m)-r*r;
            if(c<=0) return 0;
            float b=V2.Dot(m,d), disc=b*b-c;
            if(disc<0 || b>0) return float.PositiveInfinity;
            float t=-b-(float)Math.Sqrt(Math.Max(0,disc));
            return t>=0 && t<=max ? t : float.PositiveInfinity;
        }
        static void Candidate(ref Hit best,float t,V2 n,float max)
        {
            if(t>=-Eps && t<=max && (!best.Found || t<best.Distance))
            { best.Found=true; best.Distance=Math.Max(0,t);best.Normal=n; }
        }
        // Exact swept-circle/rectangle collision: four offset faces and four rounded corners.
        public static Hit Box(V2 p,V2 d,float max,Wall w,float r)
        {
            Hit h=new Hit { Distance=max, Absorb=w.Absorb };
            float t,q;
            if(d.X>Eps) { t=(w.X-r-p.X)/d.X; q=p.Y+t*d.Y; if(q>=w.Y && q<=w.Y+w.H) Candidate(ref h,t,new V2(-1,0),max); }
            if(d.X< -Eps) { t=(w.X+w.W+r-p.X)/d.X; q=p.Y+t*d.Y; if(q>=w.Y && q<=w.Y+w.H) Candidate(ref h,t,new V2(1,0),max); }
            if(d.Y>Eps) { t=(w.Y-r-p.Y)/d.Y; q=p.X+t*d.X; if(q>=w.X && q<=w.X+w.W) Candidate(ref h,t,new V2(0,-1),max); }
            if(d.Y< -Eps) { t=(w.Y+w.H+r-p.Y)/d.Y; q=p.X+t*d.X; if(q>=w.X && q<=w.X+w.W) Candidate(ref h,t,new V2(0,1),max); }
            for(int x=0;x<2;x++) for(int y=0;y<2;y++)
            {
                V2 c=new V2(w.X+x*w.W,w.Y+y*w.H);
                t=Circle(p,d,c,r,max); if(float.IsInfinity(t)) continue;
                V2 at=p+d*t, delta=at-c;
                if((x==0 ? delta.X<=Eps : delta.X>=-Eps) && (y==0 ? delta.Y<=Eps : delta.Y>=-Eps)
                    && V2.Dot(d,delta)<-Eps) Candidate(ref h,t,delta.Unit,max);
            }
            return h;
        }
    }
    public class Bullet
    {
        public V2 P,D; public int Bounces; public float Age;
        public HashSet<int> HitTargets=new HashSet<int>();
        public List<V2> Trail=new List<V2>();
    }
    public enum Phase { Playing, Paused, Won, Lost }
    public struct GameEvent
    {
        public string Kind; public V2 P;
        public GameEvent(string kind,V2 p) { Kind=kind;P=p; }
    }
    public class Simulation
    {
        public const float Left=50,Top=150,Right=1150,Bottom=690, BulletRadius=5,Speed=620;
        public const int MaxBounces=5;
        public Level Level; public Phase State=Phase.Playing;
        public int Ammo, Shots, TotalBounces; public float Elapsed, Cooldown;
        public List<Wall> Walls=new List<Wall>();
        public List<Target> Targets=new List<Target>();
        public List<Bullet> Bullets=new List<Bullet>();
        public List<GameEvent> Events=new List<GameEvent>();
        public Simulation(Level level) { Load(level); }
        public int Remaining { get { int n=0; foreach(Target t in Targets) if(t.HP>0)n++; return n; } }
        public int Stars { get { return State!=Phase.Won ? 0 : Shots<=Level.Par ? 3 : Shots<=Level.Par+1 ? 2 : 1; } }
        public void Load(Level level)
        {
            Level=level; Ammo=level.Ammo;Shots=TotalBounces=0;Elapsed=Cooldown=0;State=Phase.Playing;
            Bullets.Clear();Events.Clear();Walls.Clear();Targets.Clear();
            Walls.Add(new Wall(Left-20,Top-20,Right-Left+40,20));
            Walls.Add(new Wall(Left-20,Bottom,Right-Left+40,20));
            Walls.Add(new Wall(Left-20,Top,20,Bottom-Top));
            Walls.Add(new Wall(Right,Top,20,Bottom-Top));
            foreach(Wall w in level.Walls) Walls.Add(new Wall(w.X,w.Y,w.W,w.H,w.Absorb));
            foreach(Target t in level.Targets) Targets.Add(new Target(t.P.X,t.P.Y,t.InitialHP));
        }
        public bool Fire(V2 toward)
        {
            V2 v=toward-Level.Gun;
            if(State!=Phase.Playing || Ammo<=0 || Cooldown>0 || !v.Finite || v.Length<8) return false;
            V2 d=v.Unit, p=Level.Gun+d*32;
            if(p.X<Left+BulletRadius || p.X>Right-BulletRadius || p.Y<Top+BulletRadius || p.Y>Bottom-BulletRadius) return false;
            Bullets.Add(new Bullet { P=p,D=d }); Ammo--;Shots++;Cooldown=0.18f;
            Events.Add(new GameEvent("shot",p)); return true;
        }
        public void TogglePause() { if(State==Phase.Playing)State=Phase.Paused;else if(State==Phase.Paused)State=Phase.Playing; }
        public Hit FirstWall(V2 p,V2 d,float max)
        {
            Hit best=new Hit { Distance=max };
            foreach(Wall w in Walls)
            {
                Hit h=Geometry.Box(p,d,max,w,BulletRadius);
                if(!h.Found)continue;
                if(!best.Found || h.Distance<best.Distance-0.001f) best=h;
                else if(Math.Abs(h.Distance-best.Distance)<=0.001f)
                { best.Normal=(best.Normal+h.Normal).Unit;best.Absorb|=h.Absorb; }
            }
            return best;
        }
        public List<V2> Preview(V2 toward,int reflections=1)
        {
            List<V2> points=new List<V2>(); V2 delta=toward-Level.Gun;
            if(!delta.Finite || delta.Length<8)return points;
            V2 d=delta.Unit,p=Level.Gun+d*32;points.Add(p);
            for(int i=0;i<=reflections;i++)
            {
                Hit h=FirstWall(p,d,1800); V2 end=p+d*(h.Found?h.Distance:1800);points.Add(end);
                if(!h.Found || h.Absorb)break;
                d=V2.Reflect(d,h.Normal).Unit;p=end+h.Normal*0.03f;
            }
            return points;
        }
        public void Step(float dt)
        {
            if(State!=Phase.Playing || dt<=0 || float.IsNaN(dt) || float.IsInfinity(dt))return;
            Elapsed+=dt;Cooldown=Math.Max(0,Cooldown-dt);
            for(int i=Bullets.Count-1;i>=0;i--)
            {
                Bullet b=Bullets[i]; b.Age+=dt;float distance=Speed*dt;bool alive=b.Age<9;
                int loops=0;
                while(alive && distance>0.0001f && loops++<32)
                {
                    Hit wall=FirstWall(b.P,b.D,distance);
                    float nearest=wall.Found?wall.Distance:distance;int targetIndex=-1;
                    for(int j=0;j<Targets.Count;j++)
                    {
                        Target target=Targets[j];if(target.HP<=0 || b.HitTargets.Contains(j))continue;
                        float t=Geometry.Circle(b.P,b.D,target.P,target.Radius+BulletRadius,nearest);
                        if(!float.IsInfinity(t) && (!wall.Found || t<nearest-0.001f) && (targetIndex<0 || t<nearest))
                        { nearest=t;targetIndex=j; }
                    }
                    b.P+=b.D*nearest;distance-=nearest;
                    if(targetIndex>=0)
                    {
                        Target target=Targets[targetIndex];target.HP--;b.HitTargets.Add(targetIndex);
                        Events.Add(new GameEvent(target.HP<=0?"destroy":"armor",target.P));
                        continue;
                    }
                    if(wall.Found)
                    {
                        if(wall.Absorb || b.Bounces>=MaxBounces)
                        { Events.Add(new GameEvent("absorb",b.P));alive=false; }
                        else
                        {
                            b.D=V2.Reflect(b.D,wall.Normal).Unit;b.P+=wall.Normal*0.03f;b.Bounces++;TotalBounces++;
                            Events.Add(new GameEvent("bounce",b.P));
                        }
                    }
                    else break;
                }
                if(loops>=32)alive=false;
                b.Trail.Add(b.P);if(b.Trail.Count>16)b.Trail.RemoveAt(0);
                if(!alive)Bullets.RemoveAt(i);
            }
            if(Remaining==0) { State=Phase.Won;Events.Add(new GameEvent("win",Level.Gun)); }
            else if(Ammo==0 && Bullets.Count==0) { State=Phase.Lost;Events.Add(new GameEvent("lose",Level.Gun)); }
        }
    }
    public class Progress
    {
        public int[] Best=new int[5];
        public int Unlocked { get { int n=1;while(n<5 && Best[n-1]>0)n++;return n; } }
        public void Complete(int level,int stars)
        { if(level>=0 && level<5)Best[level]=Math.Max(Best[level],Math.Max(0,Math.Min(3,stars))); }
        public string Encode() { return string.Join(",",Array.ConvertAll(Best,x=>x.ToString(CultureInfo.InvariantCulture))); }
        public void Decode(string data)
        {
            Best=new int[5];if(data==null)return;string[] parts=data.Split(',');
            for(int i=0;i<Math.Min(5,parts.Length);i++)
            { int n;if(int.TryParse(parts[i],NumberStyles.Integer,CultureInfo.InvariantCulture,out n))Best[i]=Math.Max(0,Math.Min(3,n)); }
        }
    }
}
