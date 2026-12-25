using System;
using System.Windows;
using ChenPet;
class MotionChecks
{
    static double now,maxDelta;
    static Scene pet;
    static void To(double end)
    {
        while(now<end){
            var a=pet.left.rig.Wrist;
            var b=pet.right.rig.Wrist;
            now=Math.Min(end,now+.01);
            pet.Advance(now);
            maxDelta=Math.Max(maxDelta,Math.Max((pet.left.rig.Wrist-a).Length,(pet.right.rig.Wrist-b).Length));
            foreach(var arm in new[]{pet.left.rig,pet.right.rig})
            {
                if(arm.UpperError>.0001||arm.LowerError>.0001) throw new Exception("length");
                if(arm.Plant>.9999 && (arm.Elbow-Limb.Brace).Length>.07)throw new Exception("elbow contact");
            }
        }
    }
    public static void Run()
    {
        pet=new Scene(708);
        var board=pet.board;
        int count=0;
        for(int vk=8;vk<=222;vk++)
        {
            var center=board.Target(vk);
            if(vk!=32 && center==board.Target(32))continue;
            var contact=new Point(Scene.BoardX+Scene.BoardScale*center.X,Scene.BoardY+Scene.BoardScale*center.Y);
            pet.Key(vk,true);
            var h=contact.X<187?pet.left:pet.right;
            To(h.Contact+.01);
            contact.Y+=pet.board.Offset(vk)*Scene.BoardScale;
            if((contact-h.rig.End).Length>.1 || h.rig.Touch<.99)throw new Exception("Missed key "+vk);
            To(now+.093);
            contact.Y=Scene.BoardY+Scene.BoardScale*(center.Y+pet.board.Offset(vk));
            if((contact-h.rig.End).Length>.1 || h.rig.Touch<.99)throw new Exception("Slipped key "+vk+" "+(contact-h.rig.End).Length);
            pet.Key(vk,false);
            To(now+.033);
            count++;
        }
        Console.WriteLine("Key contact checks: "+count);
        To(now+39.4);
        if(pet.left.rig.Plant!=1) throw new Exception("no rest");
        pet.Key(65,true);
        To(now+.2);
        if(pet.left.rig.Plant!=1) throw new Exception("released before lifting cheek");
        To(now+.68);
        if(pet.left.rig.Plant!=0 || pet.left.rig.Touch<.95)throw new Exception("wake");
        pet.Key(65,false);
        pet.Look(900,-200);
        To(now+.4);
        pet.Mouse(0,true);
        To(now+.3);
        pet.Mouse(0,false);
        pet.Key(13,true);
        To(now+.4);
        pet.Key(13,false);
        pet.Touch(342,169,2);
        To(now+.6);
        pet.Mouse(1,true);
        To(now+.35);
        pet.Mouse(1,false);
        To(now+1.6);
        Console.WriteLine("Transitions (wake, key, mouse, spell interruption) OK. Largest wrist step per 10ms: "+maxDelta);
        if(maxDelta>23)throw new Exception("wrist jumped");
        To(now+2);
        int[] specials={32,27,8,46,9,13,20,16,160,161,17,18,91,92,162,163,164,165,37,38,39,40,112,123};
        foreach(int k in specials) {
            pet.Key(k,true);
            To(now+.35);
            var f=pet.face;
            if(k==32 && f.Joy<.9 || k==27 && f.Shock<.9 || (k==8||k==46) && f.Pout<.9 ||
               k==9 && f.Wink<.9 || k==13 && f.Effort<.9 ||
               k>=37 && k<=40 && pet.reaction.Aim<.6) throw new Exception("Missing cue "+k);
            if(Math.Abs(pet.board.Offset(k)-4.45)>.02)throw new Exception("Failed to settle "+k);
            for(int i=0;i<10;i++){To(now+.12);pet.Key(k,true);}
            if(f.Joy+f.Wink+f.Shock+f.Pout+f.Effort>.05)throw new Exception("Repeated cue "+k);
            pet.Key(k,false);
            To(now+.09);
            if(pet.board.Offset(k)>-.9)throw new Exception("No rebound "+k);
            To(now+.61);
            if(Math.Abs(pet.board.Offset(k))>.02)throw new Exception("Stuck key "+k);
        }
        pet.Key(162,true);
        To(now+.08);
        pet.Key(32,true);
        To(now+.34);
        if(pet.board.Offset(32)<4.4 || pet.board.Offset(162)<4.4 || pet.face.Joy<.9) throw new Exception("Chord");
        pet.ReleaseInputs();
        To(now+.8);
        if(pet.board.Offset(162)>.03||pet.board.Offset(32)>.03)throw new Exception("clear pressure");
        To(now+33.4);
        if(pet.face.Yawn<.9)throw new Exception("Yawn");
        To(now+5.5);
        pet.Key(32,true);To(now+.045);pet.Key(32,false);
        To(now+.18);
        if(pet.left.rig.Plant!=1||pet.face.Joy>.01||pet.board.Offset(32)>0)throw new Exception("Early reaction");
        To(now+.86);
        if(pet.face.Joy<.95||pet.left.rig.Plant>.01)throw new Exception("Missed joy after wake");
        Console.WriteLine("Specials: "+specials.Length+"; chord, hold, rebound, release, yawn and delayed wake OK.");
    }
}
