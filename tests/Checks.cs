using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using ChenPet;

// The scene stays detached. No application window, event loop or live input.
static class Checks
{
    static void Expect(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    static string Text(Scene pet)
    {
        return (pet.Line ?? "").Replace("\r","").Replace("\n","").Replace(" ","");
    }

    static void Paint(Scene pet)
    {
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen()) pet.Paint(dc);
        Expect(!visual.ContentBounds.IsEmpty, "Empty drawing");
    }

    static void Advance(Scene pet, double seconds)
    {
        pet.Advance(seconds);
        foreach (var arm in new[] {pet.left.rig, pet.right.rig})
        {
            Expect(arm.UpperError < .0001 && arm.LowerError < .0001, "Arm length at " + seconds);
            Expect(arm.Wrist.X >= 0 && arm.Wrist.X <= 400 &&
                   arm.Wrist.Y >= 0 && arm.Wrist.Y <= 400, "Invalid wrist at " + seconds);
        }
    }

    static void Head()
    {
        var pet = new Scene(701);
        Expect(pet.Hit(184,110), "Head is not clickable");
        pet.Touch(184,110,1);
        double curious=0;
        for (int i=1;i<=40;i++)
        {
            Advance(pet,i*.025);
            curious=Math.Max(curious,pet.face.Curious);
        }
        Expect(curious>.45,"Head tap missed the curious expression");
        Paint(pet);

        pet = new Scene(702);
        Point tuft = pet.TuftPoint;
        Expect(pet.Hit(tuft.X,tuft.Y), "Tuft center is not clickable");
        pet.Touch(tuft.X,tuft.Y,1);
        double peak=0;
        for (int i=1;i<=60;i++)
        {
            Advance(pet,i*.0125);
            peak=Math.Max(peak,Math.Abs(pet.face.Flick));
        }
        Expect(peak>.15,"Tuft tap missed spring movement");
        Advance(pet,2.5);
        Expect(Math.Abs(pet.face.Flick)<.1,"Tuft never settled");

        // A third tap takes precedence, but a normal double tap still casts.
        pet = new Scene(707);
        pet.Touch(184,110,1);
        Advance(pet,.18);
        pet.Touch(184,110,2);
        Advance(pet,.54);
        Expect(pet.dance.Summon<.01,"Head double-click jumped ahead of the triple-tap window");
        Advance(pet,1.40);
        Expect(pet.dance.Summon>.5 && pet.dance.Protect<.01,"Head double-click did not cast");

        pet = new Scene(703);
        for (int i=0;i<3;i++)
        {
            Advance(pet,i*.18);
            pet.Touch(184,110,i+1);
        }
        Advance(pet,.36+.60);
        Point left=pet.left.rig.Wrist, right=pet.right.rig.Wrist;
        Expect(pet.dance.Protect>.5 && left.X<155 && right.X>237 &&
               left.Y<235 && right.Y<235,
               String.Format("Triple tap did not guard the head. Protect={0:F2} wrists {1} / {2}",
                             pet.dance.Protect,left,right));
        Paint(pet);
        Console.WriteLine("PASS head tap, tuft spring, delayed double tap, triple tap. Wrist positions {0:F1} / {1:F1}",left,right);
    }

    static void Stroke()
    {
        var pet = new Scene(704);
        for (int i=0;i<=20;i++)
        {
            Advance(pet,i*.035);
            pet.Stroke(116+7*i,96);
        }
        Advance(pet,1);
        Expect(Text(pet).Length==0,"Straight pointer pass started an unintended stroke");
        pet = new Scene(704);
        var cues = new[]{"这是在做什么","古人类","风","师父"};
        int next=0;
        double t=0;
        var times = new List<string>();
        for (int i=0;i*.035<=6.6;i++)
        {
            t=i*.035;
            Advance(pet,t);
            pet.Stroke(186+70*Math.Sin(t*6),96);
            string line=Text(pet);
            if (next<cues.Length && line.Contains(cues[next]))
            {
                times.Add(t.ToString("F2"));
                next++;
                Paint(pet);
            }
        }
        Expect(next==cues.Length,"Stroke stopped at stage "+next+" with "+Text(pet));
        Advance(pet,t+.95);
        Expect(Text(pet).Contains("风怎么停了") && pet.face.Peek>.35,
               "No peek after sustained stroke. Line="+Text(pet)+" Peek="+pet.face.Peek);
        Paint(pet);
        Console.WriteLine("PASS four stroke stages at {0}s and pause peek",string.Join(", ",times));
    }

    static void Sword()
    {
        var pet = new Scene(705);
        Point guard=pet.dance.Guard;
        Expect(pet.Hit(guard.X,guard.Y), "Guard is not clickable");
        pet.Touch(guard.X,guard.Y,1);
        Advance(pet,.36);
        Expect(pet.dance.Sense>.35 && pet.dance.Summon<.05,"Blade did not respond to single tap");
        Paint(pet);

        int normal=0, special=0;
        const int trials=64;
        for (int i=0;i<trials;i++)
        {
            double start=4+3.8*i;
            Advance(pet,start);
            pet.Touch(190,235,2);
            Advance(pet,start+1.85);
            if (pet.dance.FirstBattle)
            {
                Expect(pet.face.Dazed>.4 && Text(pet).Contains("挥剑是什么"),
                       "Missing first-battle question or expression. Line="+Text(pet)+" Dazed="+pet.face.Dazed);
                if (special++==0) Paint(pet);
            }
            else
            {
                Expect(pet.dance.Summon>.5,"Normal double click missed cast at "+start);
                if (normal++==0) Paint(pet);
            }
        }
        Expect(normal>0 && special>0,"Seed 705 did not exercise both sword branches");
        Console.WriteLine("PASS sword sense, seed 705 produced {0} casts and {1} first battles",normal,special);
    }

    static void Memory()
    {
        var pet = new Scene(706);
        for (int i=0;i<=640;i++)
        {
            double t=.05*i;
            Advance(pet,t);
            if (t<19 || Text(pet).Length==0) continue;
            Paint(pet);
            Console.WriteLine("PASS idle memory at {0:F2}s",t);
            return;
        }
        throw new Exception("No idle memory between 19 and 32 seconds");
    }

    static void Editor()
    {
        var bar = new InputBar(delegate { });
        var root = (Canvas)((Viewbox)bar.Content).Child;
        var editor = (TextBox)root.Children[4];
        var options = (StackPanel)root.Children[7];
        var word = (Button)options.Children[1];
        word.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        string text = (string)word.Content;
        Expect(text.Length > 0 && editor.Text == text, "Insert suggestion");
        var pet = new Scene(709);
        pet.Key(65,true);
        pet.Key(65,false);
        Expect(editor.Text == text, "Desktop key reached editor");
        var clear = (Button)root.Children[root.Children.Count-1];
        clear.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Expect(editor.Text.Length == 0, "Clear editor");
        bar.Close();
        Console.WriteLine("PASS editor insert, key isolation and clear");
    }

    [STAThread] static int Main()
    {
        int failures=0;
        foreach (Action test in new Action[]{Head,Stroke,Sword,Memory,Editor,MotionChecks.Run})
        {
            try { test(); }
            catch(Exception e) { Console.Error.WriteLine("FAIL "+test.Method.Name+" "+e.Message); failures++; }
        }
        return failures==0?0:1;
    }
}
