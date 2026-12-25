using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Diagnostics;
using System.Globalization;

namespace ChenPet
{
    internal sealed partial class Scene : FrameworkElement
    {
        internal readonly Keys board = new Keys();
        readonly Lap lap = new Lap();
        readonly Costume coat = new Costume();
        internal readonly Portrait face = new Portrait();
        readonly Blade blade = new Blade();
        internal readonly SwordMotion dance = new SwordMotion();

        internal const double BoardScale=1, BoardX=6, BoardY=0;
        internal readonly Reactions reaction = new Reactions();
        readonly Func<int,double> pressure;
        double typingSpeed;
        static Point OnLap(Point p)
        {
            return new Point(BoardX+p.X*BoardScale,BoardY+p.Y*BoardScale);
        }
        Point MousePos { get { return OnLap(board.MouseCenter(padX,padY)); } }
        readonly Stopwatch watch=Stopwatch.StartNew();
        readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Render);
        double t, last, lastMotion=-30, wheelAt=-30, tap=-30, slash=-30, ward=-30, wake=-30;
        double cursorX, cursorY, gazeX, gazeY, energy, wheelDirection, lastSmite=-30;
        double speakAt=-30, speakFor;
        FormattedText saying;
        internal readonly Hand left=new Hand(-1), right=new Hand(1);
        double keySide;
        readonly Presses keys=new Presses(256), mouse=new Presses(3);
        Matrix bladeMatrix=Matrix.Identity;
        double keyRow;
        struct Spark { public double birth; public Point point; public bool lit; }
        readonly Spark[] sparks=new Spark[14];
        int nextSpark;

        sealed class Presses
        {
            readonly double[] impact;
            readonly bool[] held;
            public Presses(int n) { impact=new double[n]; held=new bool[n]; Clear(); }
            public void Set(int k,bool down,double time)
            {
                held[k]=down;
                if(down) impact[k]=time;
            }
            public void Schedule(int key,double when){ impact[key]=when; }
            public bool Held(int k){return held[k];}
            public double Read(int k,double time)
            {
                double age=time-impact[k];
                if(age<0)return 0;
                if(held[k])return 1;
                return Ink.Clamp((.19-age)/.12);
            }
            public void Clear()
            {
                for(int i=0;i<held.Length;i++) { impact[i]=-30; held[i]=false; }
            }
        }
        internal sealed class Hand
        {
            public readonly Limb rig;
            public double at=-30, duration=.1;
            public Point goal, current;
            readonly Point home;
            Point start;
            double angle, roll, startRoll;
            public bool onMouse;
            public int code=-1;
            public double Contact { get {return at+duration;} }
            public Hand(int side)
            {
                rig=new Limb(side);
                start=current=goal=home=new Point(side<0?135:232,249);
                angle=roll=startRoll=side*13;
            }
            public void Hit(Point pt,double time,int key,bool pad)
            {
                start=current;
                startRoll=roll;
                onMouse=pad;
                code=key;
                double reach=rig.Side*(pt.X-home.X);
                rig.Finger=pad?(key==1?1:key==2?2:3):reach>20?0:reach>7?1:reach>-5?2:3;
                if(!pad&&key==32)rig.Finger=4;
                angle=pad?0:rig.Side*Ink.Clamp(18-reach*.60,-14,30);
                goal=pt-Limb.Pad(rig.Side,rig.Finger,angle);
                duration=Ink.Clamp(.057+.00132*(goal-start).Length,.06,.178);
                at=time;
            }
            public void Reset(double time)
            {
                start=goal=current;
                angle=startRoll=roll;
                duration=.06;
                at=time-.22;
                code=-1;
                onMouse=false;
            }
            public void Step(Scene s,Point shoulder)
            {
                int side=rig.Side;
                double passed=s.t-Contact;
                bool held=code>=0 && (onMouse?s.mouse:s.keys).Held(code);
                double u=Ink.Smooth((s.t-at)/duration);
                double maintain=held?1:1-Ink.Smooth((passed-(onMouse?.49:.17))/.31);
                if(onMouse)maintain=Math.Max(maintain,Ink.Smooth((.79-(s.t-s.mouseAt))/.34));
                double press=held?1:1-Ink.Smooth((passed-.041)/.105);
                if(onMouse&&maintain>0)
                {
                    var m=s.MousePos;
                    m.X+=code<=0?-6:code==1?6:0;
                    m.Y-=code==2?9:7;
                    goal=m-Limb.Pad(side,rig.Finger,0);
                }
                // Lift, approach on an arc, tap, then pull back clear of the caps.
                Point p=start+(goal-start)*u;
                p.Y-=Math.Sin(u*Math.PI)*Math.Min(10,(goal-start).Length*.24+2);
                double touch=code<0?0:Ink.Smooth((u-.42)/.58)*press;
                p.Y-=(onMouse?0:4)*(1-press);
                if(!onMouse && code>=0)p.Y+=s.board.Offset(code)*touch*BoardScale;
                current=home+(p-home)*maintain;
                roll=Ink.Mix(side*13,Ink.Mix(startRoll,angle,u),maintain);
                double depth=62+Ink.Clamp((current.Y-260)*.48,0,15);
                double plant=side<0?s.plant:0;
                double raise=side>0?s.signal:0;
                double repose=s.meditation;
                Point wrist=current;
                double a=roll;
                if(repose>0)
                {
                    var prayer=new Point(196+side*27,273);
                    wrist+=(prayer-wrist)*repose;
                    a=Ink.Mix(a,side*65,repose);
                }
                if(side<0)
                {
                    // The elbow finds the board first. The cheek descends last.
                    var cradle=s.PalmRest;
                    wrist+=(cradle-wrist)*plant;
                    wrist.X-=Math.Sin(plant*Math.PI)*12;
                    a=Ink.Mix(a,-173+13*s.sleep,plant);
                    double supportWeight=s.signal*(1-plant)*(1-s.dance.Extend)*(1-maintain);
                    var support=new Point(Math.Min(194,s.dance.GripX-28),s.dance.GripY+14);
                    wrist+=(support-wrist)*supportWeight;
                    a=Ink.Mix(a,-110,supportWeight);
                }
                else
                {
                    var guard=new Point(s.dance.GripX,s.dance.GripY);
                    wrist+=(guard-wrist)*raise;
                    wrist.X+=5*Math.Sin(raise*Math.PI)*(1-s.dance.Extend);
                    a=Ink.Mix(a,s.dance.Angle,raise);
                    wrist+=(new Point(214,267)-wrist)*s.plant;
                    a=Ink.Mix(a,47,s.plant);
                }
                double hug=s.brace;
                if(hug>0)
                {
                    // Reach around the temples from outside, keeping each elbow
                    // below the hand and both palms clear of the eyes.
                    var ear=s.HeadPoint(185+side*96,182);
                    wrist+=(ear-wrist)*hug;
                    wrist.X+=side*18*Math.Sin(hug*Math.PI);
                    a=Ink.Mix(a,side*195,hug);
                }
                double cover=Math.Max(hug,Math.Max(Math.Max(raise,s.plant),repose));
                rig.Angle=a;
                rig.Touch=touch*(1-cover);
                rig.Sign=raise;
                rig.Solve(shoulder,wrist,depth+Math.Sin(Math.PI*cover)*9,plant);
            }
        }
        public Scene():this(Environment.TickCount){}
        internal Scene(int seed)
        {
            chance=new Random(seed);
            pressure=KeyPressure;
            Advance(0);
            timer.Interval=TimeSpan.FromMilliseconds(32);
            timer.Tick+=delegate { Advance(watch.Elapsed.TotalSeconds); InvalidateVisual(); };
            Loaded+=delegate { timer.Start(); };
            Unloaded+=delegate { timer.Stop(); };
        }
        void Active()
        {
            if(doze>.5 && t-last>1)wake=t;
            last=t;
            if(timer.Interval.TotalMilliseconds>34) timer.Interval=TimeSpan.FromMilliseconds(30);
        }
        public void Key(int virtualKey,bool down)
        {
            if(virtualKey<0||virtualKey>255)return;
            bool repeated=keys.Held(virtualKey);
            if(down && repeated){Active();return;} // Hold the cap without relaunching its cue.
            keys.Set(virtualKey,down,t);
            if(!down)return;
            Active();
            ResumeWork();
            typingSpeed=t-tap<.23?Math.Min(1,typingSpeed+.38):0;
            tap=t;
            Point goal=OnLap(board.Target(virtualKey));
            bool low=goal.X<187;
            var hand=low?left:right;
            keySide=Ink.Clamp((goal.X-166)/114,-1,1);
            keyRow=Ink.Clamp((goal.Y-308)/33,-1,1);
            double ready=doze*.68+meditation*.35+Math.Max(brace*.23,low?0:signal*.22);
            hand.Hit(goal,t+ready,virtualKey,false);
            keys.Schedule(virtualKey, hand.Contact-.012);
            reaction.Fire(virtualKey,hand.Contact,goal);
            if(!low)contactAt=t;
            energy=Math.Min(1,energy+.21);
            sparks[nextSpark++%sparks.Length]=new Spark{birth=hand.Contact,point=goal,lit=true};
            if(virtualKey==13 && t-lastSmite>.85)
            {
                lastSmite=t; ward=hand.Contact; energy=1;
            }
        }

        public void Mouse(int button,bool down)
        {
            if(button<0||button>2)return;
            mouse.Set(button,down,t);
            if (!down)return;
            Active();
            if(hasLook && Hit(lastLookX,lastLookY)) return;
            ResumeWork();
            mouseAt=contactAt=t;
            Point m=MousePos;
            m.X+=button==0?-7:button==1?7:0;
            m.Y-=4;
            right.Hit(m,t+doze*.68+meditation*.35+Math.Max(brace*.23,signal*.22),button,true);
            reaction.MouseClick(button,right.Contact);
            energy=Math.Min(1,energy+.32);
        }
        public void Wheel(int sign)
        {
            Active(); ResumeWork(); wheelAt=t; wheelDirection=sign;
            Point pt=MousePos;pt.Y-=6;
            mouseAt=contactAt=t;
            right.Hit(pt,t+doze*.68+meditation*.35+Math.Max(brace*.23,signal*.22),2,true);
        }
        bool hasLook;
        public void Look(double x,double y)
        {
            // Coordinates are in design units; the pointer may be on another monitor.
            cursorX=Math.Tanh((x-196)/435);
            cursorY=Math.Tanh((y-143)/345);
            if(hasLook && !Hit(x,y) && t-tap>.35 && t-slash>SwordMotion.Duration && t-castHand>1.52 && beat==Beat.None)
            {
                // Follow the mouse with a relaxed hand, without synthesizing a click.
                if(!right.onMouse || t-mouseAt>.76)
                {
                    Point p=MousePos; p.X-=6; p.Y-=7;
                    right.Hit(p,t+doze*.68+meditation*.32,0,true);
                    right.code=-1;
                }
                mouseAt=t;
            }
            hasLook=true;lastLookX=x;lastLookY=y;
            lastMotion=t; Active();
        }
        public void ReleaseInputs()
        {
            keys.Clear(); mouse.Clear(); reaction.Clear(); typingSpeed=0; left.Reset(t);right.Reset(t);tap=lastMotion=wheelAt=mouseAt=-30;
            hasLook=false;cursorX=cursorY=0;
            for(int i=0;i<sparks.Length;i++) sparks[i].lit=false;
        }
        static bool Oval(double x,double y,double cx,double cy,double rx,double ry)
        {
            double a=(x-cx)/rx,b=(y-cy)/ry;
            return a*a+b*b<=1;
        }
        bool IsBlade(double x,double y)
        {
            if(dance.Behind && (IsHead(x,y)||y>225))return false;
            Matrix inverse=bladeMatrix;
            inverse.Invert();
            Point p=inverse.Transform(new Point(x,y));
            return p.Y>=-59 && p.Y<=114 && Math.Abs(p.X)<(Math.Abs(p.Y)<16?29:19);
        }
        bool IsHead(double x,double y)
        {
            Point crown=HeadPoint(185,144);
            return Oval(x,y,crown.X,crown.Y,111,93)||OnTuft(x,y);
        }
        public bool Hit(double x,double y)
        {
            Point m=MousePos;
            return IsBlade(x,y)||IsHead(x,y)||Oval(x,y,195,267,83,65)||
                Oval(x,y,85,252,24,49)||
                (y>=254 && y<=387 && Math.Abs(x-200)<159+Math.Min(30,(y-254)*.25))||Oval(x,y,m.X,m.Y,25,34)||
                Oval(x,y,left.rig.Wrist.X,left.rig.Wrist.Y,17,21)||Oval(x,y,right.rig.Wrist.X,right.rig.Wrist.Y,17,21);
        }
        void Say(string text,double seconds,double start=-1)
        {
            saying=new FormattedText(text,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,
                new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.Medium,FontStretches.Normal),
                29,Ink.B("FFF2CD"),1);
            if(saying.Width>329)saying.SetFontSize(29*329/saying.Width);
            saying.TextAlignment=TextAlignment.Center;
            speakFor=seconds; speakAt=start<0?t:start;
        }
        double sleep, calm, focus, happy, sway, ring, charge, action, wheel, blink;
        double flyX,flyY,headX,headY,tilt,dy,turn,neck,lean,lag,breath;
        double signal,plant,doze,meditation,rhythm;
        double lastLookX=196,lastLookY=140,padX,padY,mouseAt=-30,contactAt=-30;
        double castHand=-30,petWeight,headNod;
        static double Span(double age,double span,double fade)
        {
            return Ink.Smooth(age/fade)*Ink.Smooth((span-age)/fade);
        }
        static double Move(double x,double y,double step)
        {return x+Ink.Clamp(y-x,-step,step);}
        internal Point PalmRest
        {
            get {
                // Fixed hand in space. The head comes to the palm, not vice versa.
                return new Point(112,236+breath*.35);
            }
        }
        Point HeadPoint(double x,double y)
        {
            double a=tilt*Math.PI/180;
            x-=185;y-=190;
            return new Point(196+.99*(headX+x*Math.Cos(a)-y*Math.Sin(a)),
                             174.3+.9*(headY+x*Math.Sin(a)+y*Math.Cos(a)));
        }
        Matrix chestPose;
        internal void Advance(double time)
        {
            // Substeps make passive motion independent of the current render rate.
            double remaining=Math.Max(0,time-t);
            if(remaining>4){t=time-4;remaining=4;}
            do
            {
                double dt=Math.Min(1.0/60,remaining);
                t+=dt; remaining-=dt; Pose(dt);
            }
            while(remaining>.000001);
            t=time;
            double idle=t-last;
            double frame=idle>40?84:idle<3 || (idle>35&&idle<40)?24:42;
            if(timer.Interval.TotalMilliseconds!=frame) timer.Interval=TimeSpan.FromMilliseconds(frame);
        }

        void Pose(double dt)
        {
            double idle=t-last;
            double rest=idle>=36?1:0;
            doze=Move(doze,rest,dt/(rest>0?2.85:.68));
            plant=Ink.Smooth(doze/.53);
            sleep=Ink.Smooth((doze-.52)/.48);
            double nodOff=Span(doze,.66,.32);
            board.Step(dt,pressure);
            calm=Span(idle-18,8,1);
            meditation=Move(meditation,calm,dt*2.9);
            rhythm=Ink.Follow(rhythm,t-tap<.34?1:0,t-tap<.34?9:3,dt);
            Interact(dt,idle);
            double spell=t-slash;
            wheel=wheelDirection*Span(t-wheelAt,.51,.11);
            if(t-tap>.26)typingSpeed=Ink.Follow(typingSpeed,0,6,dt);
            double allow=(1-plant)*(1-meditation)*(1-happy);
            reaction.Step(face,t,dt,idle,allow*(1-Span(spell,SwordMotion.Duration,.16))*(1-Span(t-castHand,1.62,.16)),typingSpeed);
            dance.Step(t,dt,spell,t-ward,t-castHand,idle,t-tap,keyRow,keySide,gazeX,gazeY,sleep,meditation,happy,wheel,rhythm,reaction);
            action=dance.Summon;
            ring=Math.Max(dance.Ward,meditation);
            double invoke=dance.Gesture;
            double avail=contactAt<Math.Max(slash,castHand)?1:Ink.Smooth((t-contactAt-.37)/.27);
            if(right.code>=0 && (right.onMouse?mouse:keys).Held(right.code))avail=0;
            signal=Move(signal,invoke*(1-plant)*(1-meditation)*avail,dt*4.4);
            energy=Math.Max(0,energy-dt*.44);
            charge=Math.Max(Math.Max(Math.Max(energy,ring),action),Math.Max(dance.Sense,dance.Protect));
            double draw=dance.Gather;
            double cut=dance.Extend;
            double eyes=Math.Min(Math.Abs(t%4.7-3.62),Math.Abs(t%6.3-1.74));
            blink=Math.Max(Math.Max(Math.Max(1-Ink.Smooth(eyes/.145),Ink.Smooth((doze-.15)/.65)),meditation),Math.Min(1,happy*1.25));
            blink=Math.Max(blink*(1-Math.Max(action,dance.Gesture)),dance.Shut);
            if(confused>0)
            {
                double twice=1-Ink.Smooth(Math.Min(Math.Abs(spell-1.16),Math.Abs(spell-1.48))/.11);
                blink=Ink.Mix(blink,twice,confused);
            }
            if(listening>0)blink*=1-listening;
            double look=1-Ink.Smooth((t-lastMotion-1.15)/2.15);
            flyX=dance.Wisp.X; flyY=dance.Wisp.Y;
            focus=dance.Pursuit;
            double toward=Ink.Mix(cursorX*look,dance.EyeX,focus);
            double elevation=Ink.Mix(cursorY*look,dance.EyeY,focus);
            double typing=Ink.Smooth((.47-(t-tap))/.27);
            double holding=Ink.Smooth((.85-(t-mouseAt))/.35);
            double targetX=Ink.Mix(toward,keySide*.44,typing);
            targetX=Ink.Mix(targetX,dance.EyeX,action);
            double targetY=Ink.Mix(elevation,.86,typing);
            targetY=Ink.Mix(targetY,dance.EyeY,action);
            targetX=Ink.Mix(targetX,reaction.AimX,reaction.Aim);
            targetY=Ink.Mix(targetY,reaction.AimY,reaction.Aim);
            StoryGaze(ref targetX,ref targetY);
            double attend=allow*(1-.88*face.Shock);
            gazeX=Ink.Follow(gazeX,Ink.Clamp(targetX,-1,1)*attend,21,dt);
            gazeY=Ink.Follow(gazeY,Ink.Clamp(targetY,-1,1)*attend,21,dt);
            // Eyes lead, neck turns next, clavicles follow. Independent mouse and
            // gaze channels prevent the mouse from moving while watching a wisp.
            double previous=neck;
            neck=Ink.Follow(neck,gazeX,8.6,dt);
            turn=Ink.Follow(turn,neck,5.3,dt);
            lag=Ink.Follow(lag,Ink.Clamp((neck-previous)*6.5/Math.Max(.015,dt)*.07,-1,1),9,dt);
            padX=Ink.Follow(padX,cursorX,10,dt);
            padY=Ink.Follow(padY,cursorY,10,dt);
            sway=Math.Sin(t*2.1);
            breath=Ink.Mix(sway,Math.Sin(t*1.42),sleep);
            double lift=t-wake;
            double waking=lift<1.15?Span(lift-.26,.8,.3):0;
            lean=Ink.Clamp(.29*turn+.55*holding+.2*petWeight-.28*draw+.48*cut-.95*sleep+keySide*.42*typing,-1,1);
            dy=-1.8*breath+sleep*6+2*rhythm-2.5*meditation-2*waking+reaction.Lift*.35-4*shiver+2*brace;
            headNod=Ink.Follow(headNod,gazeY*2.35+2*rhythm+happy*4+3*nodOff+4*draw+reaction.Lift*.65,14,dt);
            headX=neck*5.1+lean*9+1.8*petWeight-12*sleep;
            headY=Math.Max(-8.8,dy+headNod+sleep*11+2*meditation-1.7*waking+4.3*pulse+9*brace-2*pointUp);
            tilt=4.5*contactX*wonder-6*listening+confused*7+4*shiver+music*5*Math.Sin(t*3.4)+neck*4.2+petWeight*7+lean*2.2-14*sleep+draw*3-cut*4+reaction.Roll+.46*Math.Sin(t*1.56);
            face.PoseTuft(t,gazeX,gazeY,happy,dance.Resolve,sleep,lag);
            chestPose=Matrix.Identity;
            chestPose.Translate(-185,-222);
            chestPose.Scale(.91,.94);
            chestPose.Translate(196,221);
            chestPose.RotateAt(6.7*lean,196,302);
            chestPose.Translate(2*lean,dy);
            left.Step(this,chestPose.Transform(new Point(128,244)));
            right.Step(this,chestPose.Transform(new Point(242,244)));
            bladeMatrix=dance.Pose;
        }
        double KeyPressure(int vk)
        {
            return keys.Read(vk,t);
        }
        double MousePressure(int i)
        {
            return Math.Max(mouse.Read(i,t),right.onMouse && right.code==i ? right.rig.Touch : 0);
        }
        void DrawSword(DrawingContext d)
        {
            d.PushTransform(new MatrixTransform(bladeMatrix));
            blade.Draw(d,t,charge,dance.Tassel);
            d.Pop();
        }
        void DrawSwordTrail(DrawingContext d)
        {
            double k=dance.Trail;
            if(k<.01)return;
            Point oldGuard=dance.PreviousPose.Transform(new Point());
            Point newGuard=dance.Pose.Transform(new Point());
            for(int i=0;i<5;i++)
            {
                double local=18+i*18;
                Point oldTip=dance.PreviousPose.Transform(new Point(0,local));
                Point newTip=dance.Pose.Transform(new Point(0,local));
                double fade=k*(1-i*.13);
                d.PushOpacity(fade*.34);
                d.DrawLine(Ink.PenFor("8D2946",5.2-i*.55),oldTip,newTip);
                d.Pop();
                d.PushOpacity(fade*.78);
                d.DrawLine(Ink.PenFor(i==0?"FFE7A8":"E89A6C",1.25),oldTip,newTip);
                d.Pop();
            }
            d.PushOpacity(k*.45);
            d.DrawLine(Ink.PenFor("FFF1B9",2.2),oldGuard,newGuard);
            d.Pop();
        }
        void DrawMagicLink(DrawingContext d)
        {
            double k=dance.Thread*signal;
            if(dance.TipGlow*signal>.01)
            {
                d.PushOpacity(dance.TipGlow*signal);
                Point spark=right.rig.SignTip;
                Ink.Star(d,spark.X,spark.Y,11,"FFB739",t*70);
                Ink.Star(d,spark.X,spark.Y,7,"FFFECC",t*70);
                d.Pop();
            }
            if(k<.025 || dance.Behind)return;
            Point p0=right.rig.SignTip;
            Point p2=dance.Guard;
            Point p1=new Point((p0.X+p2.X)*.5-12,(p0.Y+p2.Y)*.5+21);
            Point previous=p0;
            for(int i=1;i<=8;i++)
            {
                double u=i/8.0;
                double q=1-u;
                Point next=new Point(q*q*p0.X+2*q*u*p1.X+u*u*p2.X,
                                     q*q*p0.Y+2*q*u*p1.Y+u*u*p2.Y);
                d.PushOpacity(k*(.35+.65*(1-u)));
                d.DrawLine(Ink.PenFor("F8B96A",1.15),previous,next);
                d.Pop();
                previous=next;
            }
            d.PushOpacity(k*.72);
            Ink.Star(d,p0.X,p0.Y,4.5,"FFF5BE",t*80);
            d.Pop();
            d.PushOpacity(k*.5);
            Ink.Star(d,p2.X,p2.Y,4.2,"FFD77D",t*55);
            d.Pop();
        }
        internal double PreviewSize=260;
        protected override void OnRender(DrawingContext d) { Paint(d); }
        public void Paint(DrawingContext d)
        {
            double magic=Math.Max(ring,action);
            if(magic>0) Rune(d,magic*.83);
            bool behind=dance.Behind;
            if(behind)
            {
                DrawSwordTrail(d);
                DrawSword(d);
            }
            d.PushTransform(new MatrixTransform(chestPose));
            coat.Body(d,t,0,lag);
            d.Pop();
            lap.Desk(d);
            Ink.At(d,BoardX,BoardY,0,BoardScale,BoardScale);
            Window host=Window.GetWindow(this);
            board.Draw(d,pressure,MousePressure,wheel,padX,padY,host==null?PreviewSize:host.ActualWidth);
            d.Pop();
            left.rig.DrawUpper(d); right.rig.DrawUpper(d);
            Ink.At(d,196,222,0,.99,.90);
            Ink.At(d,-185,-243);
            face.Draw(d,t,gazeX,gazeY,blink,happy,dance.Resolve,sleep,lag,tilt,headX,headY);
            d.Pop();d.Pop();
            left.rig.DrawLower(d); right.rig.DrawLower(d);
            Point m=MousePos;
            for(int i=0;i<3;i++)
            {
                double press=MousePressure(i);
                if(press<=0)continue;
                d.PushOpacity(press);
                Ink.Star(d,m.X+(i==0?-19:i==1?19:0),m.Y-4,11,"FFB53D",15);
                Ink.Star(d,m.X+(i==0?-19:i==1?19:0),m.Y-4,7,"FFFADB",15);
                d.Pop();
            }
            if(Math.Abs(wheel)>.001)
            {
                d.PushOpacity(Math.Abs(wheel));
                Ink.At(d,m.X+30,m.Y-9*wheel,0,1,Math.Sign(wheel));
                string chevrons="M-5 1 L0 -4 L5 1 M-5 9 L0 4 L5 9";
                Ink.P(d,chevrons,null,Ink.Line,5);
                Ink.P(d,chevrons,null,Ink.Gold,2.6);
                d.Pop();d.Pop();
            }
            if(!behind)
            {
                DrawSwordTrail(d);
                DrawSword(d);
            }
            DrawMagicLink(d);
            Effects(d);
            reaction.Draw(d);
            StoryArt(d);
            if(saying!=null && t-speakAt<speakFor) Bubble(d);
        }
        // The glow and both engraved rings are frozen once. Only the two
        // rotation angles and the reveal transform change during a cast.
        static class WardArt
        {
            internal static readonly DrawingGroup Outer=Ink.Layer(Rim);
            internal static readonly DrawingGroup Inner=Ink.Layer(Constellation);

            static void Rim(DrawingContext d)
            {
                var light=new RadialGradientBrush();
                light.GradientStops.Add(new GradientStop(Color.FromArgb(0,255,179,79),.50));
                light.GradientStops.Add(new GradientStop(Color.FromArgb(40,254,124,57),.77));
                light.GradientStops.Add(new GradientStop(Color.FromArgb(143,255,184,71),.91));
                light.GradientStops.Add(new GradientStop(Color.FromArgb(0,255,169,76),1));
                d.DrawEllipse(light,null,new Point(),196,196);
                Ink.E(d,0,0,181,181,null,"B0803040",7.4);
                Ink.E(d,0,0,181,181,null,"FFCE74",4.2);
                Ink.E(d,0,0,181,181,null,"FFF8BB",1.9);
                Ink.E(d,0,0,168,168,null,"B5893135",3.5);
                Ink.E(d,0,0,168,168,null,"FFDB87",1.9);
                for(int i=0;i<8;i++)
                {
                    Ink.Pivot(d,0,0,i*45);
                    // An eight-point compass. The red lozenge and swept guards
                    // match the clasp at the throat of his jacket.
                    Ink.P(d,"M0 -194 L9 -183 L24 -180 L12 -174 L8 -173 L0 -157 L-8 -173 L-12 -174 L-24 -180 L-9 -183Z",
                        "FFFFDC/FFD789/D57A40","7A3040",2);
                    Ink.P(d,"M0 -189 L7 -179 L0 -164 L-7 -179Z","FE9654/A43542/531D37","7D283A",1.4);
                    Ink.Star(d,0,-178,6.7,"FFF9CE");
                    Ink.P(d,"M-16 -180 L-10 -178 M10 -178 L16 -180 M-32 -176 L-50 -169 M32 -176 L50 -169",
                        null,"FFF5B7",2.4);
                    Ink.Pivot(d,0,0,22.5);
                    Ink.P(d,"M-23 -167 Q-7 -170 0 -187 Q7 -170 23 -167 Q7 -168 0 -155 Q-7 -168 -23 -167Z",
                        "F7B556/FFF6AD/EE904C","9B3D37",1.7);
                    Ink.Star(d,0,-170,10,"FFFDE5");
                    d.Pop();d.Pop();
                }
            }
            static void Constellation(DrawingContext d)
            {
                for(int i=0;i<8;i++)
                {
                    Ink.Pivot(d,0,0,i*45);
                    Ink.P(d,"M-54 -144 A154 154 0 0 1 54 -144 M-28 -149 L0 -137 L28 -149",
                        null,"D39B453D",3.4);
                    Ink.P(d,"M-54 -144 A154 154 0 0 1 54 -144 M-28 -149 L0 -137 L28 -149",
                        null,"FFE494",1.8);
                    Ink.E(d,0,-137,3,3,"FFF6B6","BB4A3F",1.5);
                    Ink.E(d,0,-154,3.5,3.5,"FFF6B6","BB4A3F",1.5);
                    Ink.Pivot(d,0,0,22.5);
                    Ink.Star(d,0,-154,8.7,"FFF5B7");
                    d.Pop();d.Pop();
                }
            }
        }
        void Rune(DrawingContext d,double k) { DrawWard(d,k,t); }
        internal static void DrawWard(DrawingContext d,double k,double t)
        {
            // Even the widest sword point stays inside the 400-unit window.
            double scale=.79+.21*Ink.Clamp(k/.83);
            d.PushOpacity(k);
            Ink.At(d,200,199,t*17,scale,scale);
            d.DrawDrawing(WardArt.Outer);
            Ink.Pivot(d,0,0,-t*43);
            d.DrawDrawing(WardArt.Inner);
            d.Pop();d.Pop();d.Pop();
        }
        void Effects(DrawingContext d)
        {
            for(int i=0;i<sparks.Length;i++)
            {
                double p=(t-sparks[i].birth)*2.4;
                if(!sparks[i].lit||p<0||p>=1) continue;
                Point pos=sparks[i].point;
                d.PushOpacity(1-p);
                Ink.Star(d,pos.X+9*Math.Sin(i*11)*p,pos.Y-25*p,9-p*5,"FFC353",p*48);
                Ink.Star(d,pos.X+9*Math.Sin(i*11)*p,pos.Y-25*p,5-p*3,"FFFFD6",p*48);
                d.Pop();
            }
            for(int i=0;i<3;i++)
            {
                if(dance.Behind)break;
                double seed=i*2.1;
                Point at=bladeMatrix.Transform(new Point(25*Math.Cos(seed+t),27+75*Math.Sin(seed+t)));
                Ink.Star(d,at.X,at.Y,3.2+charge*5,
                    i==0?"FFB65A":"FFE19A",t*45);
            }
            if(focus>0)
            {
                d.PushOpacity(focus);
                Ink.E(d,flyX,flyY,21,21,"3BFEC23C");
                Ink.E(d,flyX,flyY,12,12,"73FFBB3E");
                Ink.Star(d,flyX,flyY,15,"FFFFAE",t*72);
                Ink.Star(d,flyX-13,flyY+9,6,"FFC95B",t*56);
                d.Pop();
            }
            for(int i=0;i<3;i++)
            {
                if(happy>.04 && rub>.05)
                {
                    double p=(t*.78+i*.33)%1;
                    d.PushOpacity(happy*(1-p*.65));
                    Ink.At(d,54+14*Math.Sin(i*4+t*2),132-87*p,-16,.96-p*.3,.96-p*.3);
                    Ink.P(d,"M0 11 C-25 -4 -9 -17 0 -8 C10 -18 22 -2 0 11Z","FF9292/E43859","782F46",2);
                    Ink.E(d,-6,-6,2.2,1.6,"FFEACB");
                    d.Pop();d.Pop();
                }
                if(sleep>0)
                {
                    double p=(t*.34+i*.33)%1;
                    d.PushOpacity(sleep*Math.Sin(p*Math.PI));
                    Ink.At(d,291+p*42,121-p*76,12-p*32,.61+p*.5,.61+p*.5);
                    string z="M-7 -8 L8 -8 L-7 8 L9 8";
                    Ink.P(d,z,null,"512535",6.5);
                    Ink.P(d,z,null,"FFE6A8",3.5);
                    d.Pop(); d.Pop();
                }
            }
        }
        void Bubble(DrawingContext d)
        {
            double p=Span(t-speakAt,speakFor,.16);
            if(p<=0)return;
            d.PushOpacity(p);
            double w=saying.Width+43, h=saying.Height+10;
            Ink.At(d,200,378-h*.5+4*(1-p));
            var box=new Rect(-w*.5,-h*.5,w,h);
            d.DrawRoundedRectangle(Ink.B("FD452034"),Ink.PenFor("552232",5),box,17,17);
            d.DrawRoundedRectangle(Ink.B("FA653041/FB3B2030"),Ink.PenFor("F7CB84",2.5),box,17,17);
            Ink.At(d,0,-h*.5);
            Ink.P(d,"M-11 0 L-2 -9 Q0 -11 2 -9 L11 0", "623044","F7CB84",2.5);
            d.Pop();
            Ink.Star(d,-w*.5+12,0,7,"FFDA91");
            Ink.Star(d,w*.5-12,0,7,"FFDA91");
            d.DrawText(saying,new Point(0,-saying.Height*.5-1));
            d.Pop();d.Pop();
        }
    }
}
