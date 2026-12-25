using System;
using System.Windows;
using System.Windows.Media;

namespace ChenPet
{
    internal sealed partial class Scene
    {
        // Tap targets are resolved on press. A moving blade or curl may no
        // longer be under the pointer when Windows delivers the release.
        internal enum Target { Body, Hair, Tuft, Sword }
        enum Beat { None, Tap, Flick, Rub, Listen, Cover, Sense, Recall }
        Beat beat;
        readonly Random chance;
        double at=-30, lastHead=-30, pending=-1, waveStart=-30, strokeAt=-30;
        double hairX,hairY, travel, firstX, towards, contactX;
        int clicksOnHead, phase, headIndex, bladeIndex, memoryIndex;
        bool battleLine, recalled, sang, eight;
        double aura, wonder, pulse, music, listening, rub, brace, shiver, confused, pointUp;
        double clockAt=-30;
        DateTime lastEpisode;
        static readonly string[] greetings={
            "我不是宠物。","我是剑灵。","你也要叫我小呆毛吗？",
            "师父说，养我就够了。","你为什么要摸剑灵的头？"};
        static readonly string[] breeze={
            "这是在做什么？","古人类都这样吗？","好像……风。","像师父唱歌的时候。"};
        static readonly string[] resonance={
            "嗯？你在碰我。","这也是我。","赛博恩第一次碰我的时候，\n也很惊讶。",
            "X 金属很贵吗？","铃兰很早就知道我在这里了。"};
        static readonly string[] memories={
            "师父今天会唱歌吗？","麦伦的药是甜的。","铃兰加糖的时候，\n明明笑了。",
            "塔拉撒里昂的歌像海浪。","化毛膏……\n究竟是什么武林秘药？","烬行找到我的时候，\n在想什么呢？"};
        const string Episode="八点了，该看\n麦伦船长历险记了。";
        internal string Line { get { return saying!=null && t>=speakAt && t<speakAt+speakFor?saying.Text:""; } }
        internal Point TuftPoint {get {return HeadPoint(face.TuftCenter.X,face.TuftCenter.Y);} }
        bool OnTuft(double x,double y)
        {
            Point p=TuftPoint;
            return Oval(x,y,p.X,p.Y,25,18);
        }
        internal Target Pick(double x,double y)
        {
            if(OnTuft(x,y))return Target.Tuft;
            if(IsBlade(x,y))return Target.Sword;
            return IsHead(x,y)?Target.Hair:Target.Body;
        }
        public void Welcome()
        {
            Active(); Say("我是谶。\n星际猎手的剑灵。",3.1);
        }
        void Begin(Beat kind,double when)
        {
            beat=kind; at=when; phase=-1; sang=false; eight=false;
            speakFor=0;
        }
        void StopRubbing()
        {
            waveStart=strokeAt=-30;travel=0;
        }
        void ResumeWork()
        {
            StopRubbing();
            clicksOnHead=0; pending=-1;
            if(beat!=Beat.None)Begin(Beat.None,t);
        }
        public void Touch(double x,double y,int clicks)
        { TouchAt(Pick(x,y),x,clicks); }
        internal void TouchAt(Target target,double x,int clicks)
        {
            Active(); StopRubbing();
            if(t-slash<SwordMotion.Duration)return;
            double when=t+doze*.68+meditation*.35;
            contactX=Ink.Clamp((x-196)/101,-1,1);
            pending=-1;
            if(target==Target.Hair)
            {
                clicksOnHead=t-lastHead<.48?clicksOnHead+1:1;
                lastHead=t;
                if(clicksOnHead>=3 || clicks==3)
                {
                    clicksOnHead=0; castHand=ward=-30;
                    Begin(Beat.Cover,when);
                    Say("呆毛也是剑灵的一部分！",2.18,when);
                    return;
                }
                // Wait for a third tap on the head only. Body double clicks
                // cast immediately and a single tap still reacts on the spot.
                if(clicks==2 || clicksOnHead==2)
                {
                    clicksOnHead=2; pending=t+.43;
                    return;
                }
                castHand=ward=-30;
                Begin(Beat.Tap,when);
                Say(greetings[headIndex++%greetings.Length],2,when);
                return;
            }
            clicksOnHead=0;
            if(target==Target.Tuft)
            {
                castHand=ward=-30;
                Begin(Beat.Flick,when);
                Say("小呆毛？你在叫我？",1.78,when);
            }
            else if(clicks==2)
                Cast(when);
            else if(target==Target.Sword)
            {
                castHand=ward=-30;
                Begin(Beat.Sense,when);
                Say(resonance[bladeIndex++%resonance.Length],2.55,when);
            }
            else
            {
                Begin(Beat.None,when);
                castHand=ward=when; energy=1;
                Say("星际猎手，护阵！",1.8,when);
            }
        }
        void Cast(double when)
        {
            Begin(Beat.None,when);
            clicksOnHead=0;pending=-1;
            castHand=ward=-30; slash=when; energy=1;
            dance.FirstBattle=chance.Next(6)==0;
            battleLine=false;
            if(!dance.FirstBattle)Say("这次，我会挥剑了。",1.7,when);
        }
        public void Stroke(double x,double y)
        {
            if(y>151 || !IsHead(x,y) || t-slash<SwordMotion.Duration ||
               t-castHand<1.62 || pending>=0 || (beat==Beat.Cover && t-at<1.86))return;
            if(t-strokeAt>.52)
            {
                waveStart=t;firstX=x;travel=0;
            }
            else travel+=Math.Min(32,Math.Sqrt((x-hairX)*(x-hairX)+(y-hairY)*(y-hairY)));
            hairX=x;hairY=y;strokeAt=t;
            if(beat==Beat.Rub) {Active();return;}
            // Ignore a single mouse pass, and sub-pixel jitter on the way to a click.
            if(t-waveStart<.16 || travel<66 || travel-Math.Abs(x-firstX)<24)return;
            Active();clicksOnHead=0;
            Begin(Beat.Rub,t+doze*.68+meditation*.35);
            towards=Ink.Clamp((x-196)/92,-1,1);
        }

        // Idle chatter is limited to one memory between meditation and sleep.
        void Recall(DateTime now)
        {
            bool due=now.Hour==20 && now.Minute==0 && now.Date!=lastEpisode;
            Begin(Beat.Recall,t);
            eight=due;
            if(due)lastEpisode=now.Date;
            int index=memoryIndex%memories.Length;
            sang=!due && (index==0||index==3);
            if(!due)memoryIndex++;
            Say(due?Episode:memories[index],3.8);
        }
        void Interact(double dt,double idle)
        {
            if(pending>=0 && t>=pending)Cast(t+doze*.68+meditation*.35);
            if(idle<1)recalled=false;
            if(beat==Beat.Recall && idle<1)Begin(Beat.None,t);
            if(idle>=27 && idle<31 && !recalled)
            {
                recalled=true;
                Recall(DateTime.Now);
            }
            // If already resting at 20:00, quietly remember the show once.
            if(idle>4 && idle<34 && beat!=Beat.Recall && t-clockAt>=1 && t-speakAt>speakFor)
            {
                clockAt=t;
                var now=DateTime.Now;
                if(now.Hour==20 && now.Minute==0 && now.Date!=lastEpisode)Recall(now);
            }
            double age=t-at;
            if(beat==Beat.Rub && age>=0)
            {
                if(t-strokeAt>.52)
                {
                    if(age>=1.75)
                    {
                        Begin(Beat.Listen,t);
                        Say("风怎么停了？",2.25);
                    }
                    else Begin(Beat.None,t);
                    age=0;
                }
                else
                {
                    int next=age>=5.75?3:age>=3.75?2:age>=1.75?1:0;
                    if(next!=phase){phase=next;Say(breeze[phase],phase==3?2.5:1.78);}
                    towards=Ink.Follow(towards,Ink.Clamp((hairX-196)/88,-1,1),5,dt);
                }
            }
            if(age>4.2 && beat!=Beat.Rub)beat=Beat.None;
            double spell=t-slash;
            if(dance.FirstBattle && !battleLine && spell>=1.51 && spell<SwordMotion.Duration)
            {
                battleLine=true;
                Say("挥剑是什么？",1.64);
            }
            confused=dance.FirstBattle?Span(spell-.86,1.92,.24):0;
            double curious=beat==Beat.Tap?Span(age,1.9,.24):0;
            double flick=beat==Beat.Flick?Span(age,1.48,.16):0;
            face.Flick=flick*Math.Exp(-2.1*Math.Max(0,age))*Math.Sin(age*21-1.3)*1.5;
            pointUp=flick;
            double protect=beat==Beat.Cover?Span(age,2.22,.41):0;
            brace=Move(brace,protect,dt*4.7);
            dance.Protect=brace;
            dance.Sense=Ink.Follow(dance.Sense,beat==Beat.Sense?Span(age,2.19,.25):0,16,dt);
            shiver=beat==Beat.Sense?Span(age,.57,.19):0;
            aura=beat==Beat.Sense?Span(age,1.32,.32):0;
            listening=Ink.Follow(listening,beat==Beat.Listen?Span(age,2.22,.24):0,18,dt);
            double memory=beat==Beat.Recall?Span(age,3.75,.45):0;
            music=memory*(sang?1:0);
            pulse=beat==Beat.Tap?Span(age,.54,.18):0;
            rub=Ink.Follow(rub,beat==Beat.Rub?Ink.Smooth(age/.35):0,12,dt);
            double leanIn=rub*Ink.Smooth((age-.34)/3.5);
            happy=Ink.Follow(happy,leanIn*.88+music*.46,9,dt);
            petWeight=Ink.Follow(petWeight,leanIn*(towards*.48+.52*Math.Sin(t*2.3)),8,dt);
            wonder=Ink.Follow(wonder,Math.Max(Math.Max(curious,rub*(1-Ink.Smooth((age-.45)/1.8))),
                   Math.Max(.8*dance.Sense,Math.Max(.64*memory*(1-music),.92*brace))),15,dt);
            face.Curious=wonder;
            face.Peek=listening;
            face.Dazed=Math.Max(confused,flick*.89);
        }

        void StoryArt(DrawingContext d)
        {
            double puzzle=Math.Max(confused,listening*.88);
            if(puzzle>.01)
            {
                d.PushOpacity(puzzle);
                Ink.At(d,61+3*Math.Sin(t*4),93-9*puzzle+3*Math.Sin(t*5),-13,puzzle,puzzle);
                string hook="M-13 -12 C-13 -32 18 -32 14 -13 Q14 -6 4 -1 Q0 1 0 6";
                Ink.P(d,hook,null,"582738",14);
                Ink.P(d,hook,null,"FFD66F",8.2);
                Ink.P(d,"M-13 -14 Q-11 -23 -3 -24",null,"FFFDD2",2.8);
                Ink.E(d,0,20,6.6,6.7,"FFE886/FFAB51","582738",3.4);
                Ink.Star(d,22,4,7,"FFE599");
                d.Pop();d.Pop();
            }
            if(brace>.03 || pointUp>.03)
            {
                double alarm=Math.Max(brace,pointUp);
                d.PushOpacity(alarm);
                for(int side=-1;side<=1;side+=2)
                {
                    Ink.At(d,199+side*118,69+2*Math.Sin(t*19),side*17,side*alarm,alarm);
                    Ink.P(d,"M2 0 L7 -22 L14 -18 L9 1Z M15 7 L31 -6 L34 2 L19 12Z","FFF2AA/FFA643","6C2E36",2.8);
                    d.Pop();
                }
                d.Pop();
            }
            if(aura>.01 && !dance.Behind)
            {
                Point g=dance.Guard;
                d.PushOpacity(aura);
                Ink.At(d,g.X,g.Y,t*28);
                Ink.E(d,0,0,15,15,"35FEB35B","FFE5A0",2.4);
                Ink.Star(d,0,0,11,"FFF9CB");
                Ink.Star(d,18,-10,6,"FFD479");
                d.Pop();d.Pop();
            }
            if(music>.01 || (eight && beat==Beat.Recall))
            {
                d.PushOpacity(eight?Span(t-at,3.75,.35):music);
                Ink.At(d,53,116+6*Math.Sin(t*4),-13);
                if(eight)
                {
                    Ink.P(d,"M-16 -13 L0 0 L15 -13",null,Ink.Line,5);
                    Ink.P(d,"M-16 -13 L0 0 L15 -13",null,Ink.Gold,2.5);
                    d.DrawRoundedRectangle(Ink.B("CD6063/903B49"),Ink.PenFor(Ink.Line,3),new Rect(-23,0,46,33),7,7);
                    d.DrawRoundedRectangle(Ink.B("FFEBAF"),Ink.PenFor(Ink.Line,2),new Rect(-19,5,29,22),4,4);
                    Ink.P(d,"M-10 9 L2 16 L-10 23Z","A53B4D");
                    Ink.E(d,16,12,2,2,"FFF5D1");Ink.E(d,16,21,2,2,"FFF5D1");
                }
                else
                {
                    Ink.P(d,"M-12 7 V-16 L18 -22 V3 C18 17 -1 18 -1 10 Q-1 2 11 3 V-11 L-5 -8 V10 C-5 21 -24 24 -24 15 Q-24 7 -12 7Z",
                        "FFFFCC/FECA55/F77F5E","612943",3.1);
                    Ink.Star(d,8,-36,8,"FFC46B");
                    Ink.Star(d,27,-29,6,"FFF6A2");
                }
                d.Pop();d.Pop();
            }
        }
        void StoryGaze(ref double horizontal,ref double vertical)
        {
            double k=Math.Max(Math.Max(dance.Sense,pointUp),Math.Max(Math.Max(rub,listening),Math.Max(wonder,confused)));
            double x=contactX,y=-.55;
            if(beat==Beat.Sense){x=Ink.Mix(1,contactX*.35,Ink.Smooth((t-at-.62)/.55));y=.12;}
            if(rub>.15)x=towards;
            if(listening>.1)x=cursorX*.84+.38*Math.Sin(t*4);
            if(beat==Beat.Recall){x=-.44;y=-.68;}
            if(pointUp>.05){x=.27;y=-1;}
            if(confused>.08){x=Math.Sin((t-slash)*4)*.6;y=.12;}
            horizontal=Ink.Mix(horizontal,x,k);
            vertical=Ink.Mix(vertical,y,k);
        }
    }
}
