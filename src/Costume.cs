using System;
using System.Windows.Media;

namespace ChenPet
{
    internal sealed class Costume
    {
        const string L = Ink.Line;
        readonly DrawingGroup coat = Ink.Layer(Coat);
        readonly DrawingGroup lower = Ink.Layer(LowerBody);
        readonly DrawingGroup plaitRoot = Ink.Layer(PlaitRoot), plait = Ink.Layer(Plait);
        readonly DrawingGroup brush = Ink.Layer(HairBrush), tassel = Ink.Layer(Tassel);

        // Three separate pivots let the looser end lag behind the heavier plait.
        static void PlaitRoot(DrawingContext d)
        {
            Ink.P(d,"M148 185 Q142 214 123 226 Q120 243 102 245 Q89 256 72 247 L73 225 Q84 214 99 216 Q115 198 117 185Z",
                "98535B/703440/49273B",L,3.4);
            Ink.P(d,"M100 216 Q104 229 103 243 Q87 243 84 222 Q93 215 100 216Z",
                "AE675F/874553/5A2A3F","462332",1.8);
            Ink.P(d,"M104 217 Q115 202 124 195 Q124 221 105 234Z","7E3948/492537");
            Ink.P(d,"M86 222 Q89 232 101 239 L93 229 L100 231 L93 224Z","AB5D5C");
            Ink.P(d,"M90 221 L97 218 L94 222 L98 222 L99 225Z","D58A76");
        }

        static void Plait(DrawingContext d)
        {
            Ink.P(d,"M92 236 C86 249 78 257 65 256 Q58 269 48 269 L42 279 L30 268 Q28 252 43 248 Q47 234 61 235 Q76 212 88 231Z",
                "A05958/76384A/502940",L,3.3);
            Ink.P(d,"M65 235 Q75 218 84 229 L80 242 L73 235 L74 246Z","BD766D/824655");
            Ink.P(d,"M62 235 Q76 236 84 249 Q63 262 48 240 Q53 234 62 235Z",
                "AB615C/884556/582B3B","512835",1.9);
            Ink.P(d,"M52 239 Q63 240 77 250 L65 247 L69 252 Q56 248 52 239Z","AF635F");
            Ink.P(d,"M53 238 L63 237 L59 239 L64 243 L54 241Z M72 230 L78 225 L73 233Z","E59583");
            Ink.P(d,"M44 247 C53 246 57 250 60 254 Q54 264 47 268 Q39 258 44 247Z",
                "B0716D/8D4850/602F3E","4D2534",1.8);
            Ink.P(d,"M44 251 Q47 256 47 264 L51 256 L56 254 L50 250Z","C77369");
            Ink.P(d,"M35 256 L39 251 L38 260 L35 265Z","B36462");
        }

        static void HairBrush(DrawingContext d)
        {
            Ink.P(d,"M35 269 C26 277 19 284 21 301 L27 295 Q24 311 16 315 Q33 316 40 304 L41 312 Q57 297 44 278Z",
                "673442/AE615D/783742/552D3E",L,3.25);
            Ink.P(d,"M32 278 C26 284 24 289 23 295 L30 288 Q27 305 23 311 Q38 301 37 282 L34 290Z",
                "9A515A/D28171/A45453");
            Ink.P(d,"M44 287 Q50 298 43 306 L42 297 L40 302 Z M31 292 L35 286 L32 296 L32 293 L29 296Z","EFA083");
            Ink.P(d,"M21 306 Q14 295 26 282 M33 311 Q41 304 40 290",null,"562638",1.3);
            Ink.P(d,"M34 262 L49 273 L43 282 L28 271Z","D1A078/FFF0BC/AF6A4E",L,2.5);
            Ink.P(d,"M37 264 L45 271 L40 279 L32 272Z","812C3F/BE5150","5D373D",1.35);
            Ink.Star(d,38,271,4.3,"FFEAB4",-12);
        }

        static void Lapel(DrawingContext d)
        {
            Ink.P(d,"M108 246 L137 219 L147 208 L154 214 L157 243 L168 249 Q160 271 156 302 L131 290 L136 260Z",
                "762D37/B04546/762739","502634",2.4);
            Ink.P(d,"M119 243 L137 228 L136 239 L144 226 L141 247 L150 250 L144 273 L130 249Z",
                "9C3C41/6F2A39");
            Ink.P(d,"M115 242 L135 225 L126 239 L128 235 L125 244 L137 250 L127 249Z M144 252 L154 253 L148 263 L151 255Z",
                "DC7866");
            Ink.P(d,"M159 246 L168 249 Q158 277 156 294 L152 299 Q154 275 164 250Z",
                "E7976E/9F4040");
            Ink.P(d,"M147 274 Q148 260 156 260 L159 265 L153 273 L150 267 L147 280 L152 287",
                null,"CF845F",1.45);
            Ink.P(d,"M154 262 L157 265 L154 269 L152 265Z","ECC28D");
        }

        static void Coat(DrawingContext d)
        {
            Ink.P(d,"M99 304 Q85 274 102 243 L129 227 L134 201 L237 201 L243 227 L266 239 Q284 249 271 304Z",
                "622B36/923441/7C2C39/452133",L,3.4);
            Ink.P(d,"M98 274 Q105 262 116 256 L113 274 L143 296 L100 298Z M272 285 L248 266 L240 283 L228 296 L274 299Z","532134");
            Ink.P(d,"M106 243 L128 230 L124 238 L109 252Z M240 231 L263 239 L270 252 L254 241Z",
                "AB514B");
            Ink.P(d,"M139 210 L185 226 L229 209 L224 297 L145 299Z",
                "271E2D/494150/221E2B",L,2.3);
            // Fitted dark collar and the split ivory waistcoat from the original design.
            Ink.P(d,"M163 214 L185 225 L212 213 L197 245 L185 238 L174 246Z",
                "2B222F/554D57/342B3C",L,2);
            Ink.P(d,"M165 231 L173 241 L184 236 L176 244Z M198 241 L204 232 L197 243 L191 239Z","92808A");
            Ink.P(d,"M187 241 L187 294",null,"241D2A",1.45);
            Ink.P(d,"M149 245 L160 248 L193 289 L211 244 L227 249 L218 301 L147 302Z",
                "D3BBA8/FFF4DE/E5D1B7",L,2);
            Ink.P(d,"M163 266 L195 290 L177 274 L156 254 L159 262Z M207 266 L215 260 L193 290 L215 276 L203 287 L199 295 L189 286Z",
                "BFA89C");
            Ink.P(d,"M168 276 L186 285 L174 282 L179 290 L164 281Z M201 293 L218 277 L212 289Z",
                "FFF9ED");
            Lapel(d);
            Ink.At(d,370,0,0,-1,1);
            Lapel(d);
            d.Pop();
            Ink.P(d,"M161 251 L214 253 L211 259 L162 257Z","675051/443542",L,1.3);
            Ink.P(d,"M169 251 L171 251 L171 258 L169 258Z M205 252 L207 252 L207 259 L205 259Z",
                "F0D8AC/A57556");
            // Keep the clasp on the visible collar above the raised keycaps.
            Ink.At(d,0,-11);
            Ink.P(d,"M163 227 L185 254 L208 226",null,"211925",3.7);
            Ink.P(d,"M163 227 L185 254 L208 226",null,"C5926A",1.45);
            foreach(int sign in new[]{-1,1})
            {
                Ink.At(d,185,0,0,sign,1);
                for(int i=0; i<5; i++)
                {
                    double x=4.2+i*3.65,y=249-i*4.58;
                    Ink.At(d,x,y,38);
                    Ink.E(d,0,0,i%2==0?1.58:.82,2.4,"996B53","F0D09C",1);
                    d.Pop();
                }
                Ink.P(d,"M13 234 L18 231 L17 237 L13 238Z","FFE7B2/BD8864","573739",1);
                d.Pop();
            }
            // Sword hilt clasp: dark recesses in both loops and a faceted garnet.
            Ink.P(d,"M169 256 Q164 247 173 247 L180 251 L185 247 L190 251 L197 247 Q206 247 201 256 L198 261 L193 262 L185 270 L177 262 L172 261Z",
                "FFEAC0/D0A174/845349",L,2.25);
            Ink.P(d,"M169 251 L173 250 L181 254 L178 258 L173 257Z M201 251 L197 250 L189 254 L192 258 L197 257Z",
                "553342/362435");
            Ink.P(d,"M170 249 L174 248 L180 252 M190 252 L197 248 L200 250 M174 259 L177 260 L184 267",
                null,"FFF5CF",1.1);
            Ink.P(d,"M185 248 L193 256 L185 266 L177 256Z","F9CE88/BD8456","693B40",1.75);
            Ink.P(d,"M185 251 L190 256 L185 262 L180 256Z","FA8A5C/BE374A/751F3B","521E33",1.2);
            Ink.Star(d,184,254.7,2.7,"FFF3BD");
            Ink.E(d,185,268,2.6,2.6,"BF854F",L,1.7);
            Ink.E(d,185,268,1,1,"FFF2C1");
            d.Pop();
        }

        // The keyboard normally covers this layer. The input-bar scene calls
        // FullBody so the waist belt, trousers and boots remain visible.
        static void LowerBody(DrawingContext d)
        {
            // Long split coat tails echo the original red/grey silhouette and
            // establish a clean back layer behind the trouser legs.
            Ink.P(d,"M113 270 L257 270 Q261 307 289 373 Q251 391 207 382 L186 355 L166 384 Q125 390 79 394 Q104 327 113 270Z",
                "462338/382132/552A3D",L,3.6);
            Ink.P(d,"M83 390 Q103 337 116 287 L145 322 L139 376 L106 385Z M230 304 L253 288 Q268 342 289 375 L249 382Z",
                "7F4A55/5D3B46/8D635B");
            Ink.P(d,"M82 392 Q106 342 117 284 L131 321 L105 376 L128 380Z M249 290 Q269 341 290 378 L269 379 L250 357 L258 379 L242 381Z",
                "A03645/7A2B3C/61233A","4A2635",2);
            Ink.P(d,"M86 388 L106 345 M271 350 L287 375 L271 376 M87 390 L105 384",null,"F4B274",2);
            Ink.P(d,"M107 382 L126 344 L119 372 L141 378Z M242 359 L249 344 L265 377Z","30232F");

            // Grey-green trousers have a centre seam, broad knee folds and a
            // viewer-left thigh harness from the source character design.
            Ink.P(d,"M136 296 Q118 329 121 369 L117 381 L122 391 L119 401 Q139 416 171 405 L176 397 L174 382 L185 347 L194 386 L192 399 L200 406 Q225 413 245 402 L248 392 L245 381 L251 370 Q250 329 236 297Z",
                "5D5C60/484853/343540/403B49",L,3.7);
            Ink.P(d,"M136 303 L185 317 L235 304 L243 338 L231 365 L232 342 L210 354 L219 344 L196 352 L185 346 L175 355 L154 350 L163 345 L127 360Z",
                "30303E/45404D");
            Ink.P(d,"M126 347 L132 326 L131 368 L143 375 L124 370Z M122 380 L146 385 L133 389 L164 397 L148 394 L167 404 L146 404 L125 400 L133 394 L121 389Z M165 359 L180 342 L178 359 L169 386 L148 381 L169 378Z",
                "393542/292635");
            Ink.P(d,"M194 359 L204 367 L197 360 L209 392 L196 384 L213 401 L240 397 L236 404 L204 406 L196 398Z M239 346 L250 375 L244 384 L229 389 L240 389 L223 397 L225 377 L234 378Z",
                "41404E/302D3C");
            Ink.P(d,"M129 372 L158 371 L165 376 L139 374 L150 378 L132 377Z M129 390 L143 393 L149 398 L136 396Z M196 351 L218 345 L207 355 L216 353 L204 361Z M208 371 L222 358 L222 365 L230 351 L229 369 L214 379 L216 371Z M206 386 L219 383 L215 390 L230 383 L221 393Z",
                "8A7E86/6B6472");
            Ink.P(d,"M165 342 L181 333 L176 345 L168 349Z M222 378 L236 374 L227 379Z M128 389 L138 391 L132 393Z","B39DA1");
            Ink.P(d,"M188 327 L183 337 L185 349 M126 402 Q140 408 154 405 M201 402 L212 403",null,"807580",1.35);

            // Belt, centre buckle, keeper loops and a single thigh strap.
            Ink.P(d,"M126 286 Q184 294 244 286 L244 301 Q184 309 126 300Z","2E2A34/1C1B24",L,2.3);
            Ink.P(d,"M135 289 Q184 297 237 289",null,"B29A7D",1.55);
            Ink.P(d,"M177 291 L195 291 L195 306 L177 306Z","B88966/63464A",L,1.7);
            Ink.P(d,"M181 294 L191 294 L191 303 L181 303Z","F0CB8E");
            Ink.P(d,"M155 299 L164 301 L160 315 L151 312Z M211 300 L220 298 L224 312 L216 315Z","66515A/3F3443",L,1.2);
            Ink.P(d,"M119 352 Q144 348 177 352 L177 367 Q143 372 119 367Z","514451/282230",L,2.4);
            Ink.P(d,"M124 355 Q150 351 173 355",null,"A49490",1.35);
            Ink.E(d,143,359,11,11,"F4D29B/B67956",L,2);
            Ink.E(d,143,359,7.6,7.6,"332737","74504D",1.3);
            Ink.P(d,"M138 353 L145 352 L147 366 L139 367Z M155 353 L160 352 L161 365 L155 365Z","8D7884/4A3947",L,1.4);
            Ink.P(d,"M137 352 Q144 347 151 355",null,"FFF4C7",1.35);
            Ink.E(d,167,357,1.8,1.8,"DCA16A"); Ink.E(d,167,362,1,1,"DC9965");

            // Tall split boots finish on the same baseline. The toe caps and
            // straps echo the dark metal footwear in the reference art.
            Ink.At(d,148,449); Boot(d); d.Pop();
            Ink.At(d,222,449,0,-1,1); Boot(d); d.Pop();
        }

        static void Boot(DrawingContext d)
        {
            Ink.P(d,"M-20 -47 L19 -46 Q14 -33 17 -24 L22 -15 L22 -4 C18 0 -28 3 -34 -4 Q-38 -14 -28 -20 L-19 -26 L-21 -31Z","58434B/342838/201928",L,3.8);
            Ink.P(d,"M-32 -11 Q-22 -2 19 -11 L20 -4 C12 -1 -26 1 -32 -5Z","463141/261A28","201628",1.75);
            Ink.P(d,"M-31 -14 C-27 -21 -17 -17 -14 -29 L9 -27 Q16 -21 17 -13 C4 -8 -24 -6 -31 -14Z","4B414E/2C283A/483341");
            Ink.P(d,"M-31 -13 Q-23 -17 -12 -16 L-20 -14 L-10 -14 L-6 -11 L-27 -11Z M15 -18 L10 -23 L14 -16 L11 -12 L17 -14Z","92808A/625164");
            Ink.P(d,"M-30 -8 Q-11 -4 18 -10",null,"E4A56C",1.65);
            Ink.P(d,"M-17 -44 L13 -44 L15 -30 L-15 -28Z","544856/282231");
            Ink.P(d,"M-14 -42 L-1 -32 L12 -42 L8 -45 L-1 -39 L-9 -45Z","FFE7AA/C67E5B",L,1.8);
            Ink.P(d,"M-1 -32 L-9 -41 L-2 -37 L9 -44Z","FFF0BA");
            Ink.P(d,"M-17 -26 L17 -31 L18 -25 L-20 -20Z","554350/282132",L,1.7);
            Ink.P(d,"M-17 -26 L-11 -28 L-10 -20 L-16 -18Z","FCE3A3/BA8358",L,1.45);
            Ink.P(d,"M-16 -25 L-13 -26 L-12 -22 L-15 -21Z","57303E");
            Ink.E(d,-19,-14,3,.85,"EFCEC1");
        }

        static void Tassel(DrawingContext d)
        {
            Ink.P(d,"M-2 4 Q-3 13 -6 20 L-1 18 L1 24 L4 17 L7 20 L2 4Z","813044/C94847/8C293B",L,1.65);
            Ink.P(d,"M.1 6 L-2.5 16 L-1 15 L.6 21 L1 12 L4 16Z","F87C59");
            Ink.E(d,0,4,3.3,3.5,"FFF2BD/B6744E",L,1.65);
            Ink.E(d,0,3,1.25,.8,"FFF7D0");
        }

        // Each stage follows its parent with a different time constant. A repeated
        // render at the same timestamp must not advance the animation.
        double previous=-1,mid,tip,pendant;

        public void Body(DrawingContext d, double t, double dy, double activity)
        {
            double dt=Ink.Clamp(t-previous,0,.2);
            if(previous<0 || t<previous) mid=tip=pendant=0;
            previous=t;
            double turn=Ink.Clamp(activity,-1,1);
            mid=Ink.Mix(mid,turn,1-Math.Exp(-dt*13));
            tip=Ink.Mix(tip,mid,1-Math.Exp(-dt*9));
            pendant=Ink.Mix(pendant,turn,1-Math.Exp(-dt*15));
            double baseAngle=.8*Math.Sin(2.2*t)+turn*2;
            double bend=.7*Math.Sin(2.2*t-.34)+mid*2.1;
            double hangingAngle=1.5*Math.Sin(2.2*t-.8)+tip*6;
            Ink.At(d,0,dy);
            Ink.Pivot(d,123,201,baseAngle);
            d.DrawDrawing(plaitRoot);
            Ink.Pivot(d,82,236,bend);
            d.DrawDrawing(plait);
            Ink.Pivot(d,38,271,hangingAngle-bend-baseAngle);
            d.DrawDrawing(brush);
            d.Pop();
            d.Pop();
            d.Pop();
            d.DrawDrawing(coat);
            Ink.At(d,185,257,pendant*15+1.3*Math.Sin(t*2.2-.36));
            d.DrawDrawing(tassel);
            d.Pop();
            d.Pop();
        }

        public void FullBody(DrawingContext d, double t, double dy, double activity)
        {
            d.DrawDrawing(lower);
            Body(d,t,dy,activity);
            Ink.At(d,0,dy*.5);
            d.DrawDrawing(waist);
            d.Pop();
        }
        static readonly DrawingGroup waist=Ink.Layer(delegate(DrawingContext d) {
            // Split waistcoat with the dark green facing and slung hip belt.
            Ink.P(d,"M104 284 L142 278 L158 285 L204 292 L229 280 L266 289 L278 344 L244 331 L233 351 L194 324 L158 343 L125 353 L102 332Z","85343B/69263B/481E32",L,3.5);
            Ink.P(d,"M111 300 L121 311 L128 288 L148 280 L156 335 L133 345 L114 334 L105 346Z M222 280 L252 291 L270 341 L226 330Z","88877A/6C675E/433D42",L,2.6);
            Ink.P(d,"M153 283 L193 291 L217 278 L233 336 L192 320 L159 349 L147 342Z","E2CEB8/FFF8DE/EAD1C0",L,2.1);
            Ink.P(d,"M151 279 L159 268 L188 284 L205 270 L219 276 L212 298 L167 308 L152 298Z","FEF4DA/F5E3CC");
            Ink.P(d,"M152 270 L193 287 L215 263 M192 287 L196 315",null,"987972",1.7);
            Ink.E(d,194,292,4,4,"44343C",L,1.2);
            Ink.P(d,"M121 315 L244 289 L247 304 L122 331Z","5A5158/392F39/221A27",L,3);
            Ink.P(d,"M126 317 L216 298 M141 325 L194 313",null,"A99181",1.45);
            Ink.E(d,150,316,8,9,"EBC995/B17F5C",L,2);
            Ink.E(d,152,316,5.5,5.5,"332633");
            Ink.P(d,"M172 305 L193 300 L197 316 L176 320Z","FFEBB4/B07C5E",L,2.2);
            Ink.P(d,"M177 308 L190 304 L192 313 L178 316Z","3C2C37",L,1.2);
            Ink.P(d,"M207 305 L229 286 L241 294 L227 313 L220 303 L209 316 L211 304 L201 299Z","FFF1BF/BB875D/835356",L,2.4);
            Ink.P(d,"M219 296 L226 294 L231 301 L226 308 L219 304Z","E95A4B/84223D",L,1.6);
            Ink.P(d,"M228 308 Q230 341 244 361 L231 366 Q219 342 223 308Z","FFF5DB/D1BCAF/FFF2CD",L,2.1);
            Ink.P(d,"M225 319 L227 343 L236 361",null,"A17E71",1.6);
            Ink.P(d,"M220 307 L230 305 L233 316 L220 319Z","57333F/E7AC62/382931",L,2);
        });
    }
}
