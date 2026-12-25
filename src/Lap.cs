using System.Windows.Media;

namespace ChenPet
{
    internal sealed class Lap
    {
        const string Edge="322331";
        readonly DrawingGroup tray=Ink.Layer(Table);
        static void Table(DrawingContext d)
        {
            // All of the seated lower body is tucked behind this desktop.
            Ink.E(d,198,382,166,10,"34241C2B");
            Ink.P(d,"M35 266 Q38 254 51 254 H351 Q364 254 366 267 L389 360 L389 375 Q389 387 377 387 H24 Q11 387 11 375 L11 360 Z",
                "BD8264/814046/703440/412536",Edge,4);
            Ink.P(d,"M35 265 Q38 254 51 254 H351 Q364 254 366 267 L389 360 Q390 374 377 375 H23 Q10 374 11 360Z",
                "995653/663741/44283A",Edge,3);
            Ink.P(d,"M17 364 L40 268 Q42 260 52 260 H350 Q359 260 361 269 L383 362 Q383 369 376 369 H23Z",
                "56323B/452639/311E30","E6A770",2);
            Ink.P(d,"M322 281 Q339 268 357 283 L370 343 Q372 360 349 363 H324 Q310 360 311 346Z",
                "502C3B/74404B/62303E","A5655C",1.8);
            Ink.P(d,"M321 283 Q341 269 357 287 M321 353 Q334 362 358 354 M317 378 H373 Q383 378 385 374 M21 379 H86",
                null,"F7C482",2);
            Ink.P(d,"M376 338 L383 364 L377 370 L358 370 L366 365 L374 365 L372 361 L378 360Z M17 374 L22 379 L37 379 L45 384 H26Z",
                "FBD593/B36654","502C39",1.25);
            Ink.E(d,342,345,28,12,"91322230");
            Ink.P(d,"M310 336 L310 360 Q310 375 298 379 H47 Q23 379 25 365 L47 282Z","88301C27");
        }
        public void Desk(DrawingContext d){ d.DrawDrawing(tray); }
    }
}
