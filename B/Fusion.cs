using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
public partial class Pet {
 // Atlas coordinates in the approved three 1774 x 887 model sheets.
 readonly int[,] cuts={
 {0,1060,0,1540,396,1305},{0,215,444,701,844,470},
 {0,1060,0,1540,396,1305},{1,181,458,676,843,439},
 {1,1080,456,1550,844,1310},{2,225,0,768,377,499},
 {0,220,0,711,394,473},{0,1050,444,1510,842,1303},
 {1,213,0,706,415,461},{1,1080,0,1540,417,1310},
 {2,1060,0,1550,383,1310},{2,245,445,728,837,471},
 {2,1050,445,1560,837,1300}};
 BitmapSource[] still=new BitmapSource[13],live=new BitmapSource[13];
 public void EndShow(){showPose=-1;} public BitmapSource Template(){return head;} int currentPose=-1,showPose=-1,tapPose=-1;
 double poseTime,wakeUntil=-1;
 public int TapPose {get{return tapPose;}}
 void WakeUp(){if(t-lastActivity>15)wakeUntil=t+1.08;}
 static BitmapSource ImageOf(byte[] a,int w,int h){
  var z=BitmapSource.Create(w,h,96,96,PixelFormats.Pbgra32,null,a,w*4);z.Freeze();return z;
 }
 void Prepare(){
  for(int s=0;s<3;s++){
   var src=new FormatConvertedBitmap(Atlas("set"+s),PixelFormats.Bgra32,null,0);
   for(int n=0;n<13;n++){
    if(cuts[n,0]!=s)continue;
    int x=cuts[n,1],y=cuts[n,2],w=cuts[n,3]-x,h=cuts[n,4]-y;
    byte[] a=new byte[w*h*4];src.CopyPixels(new Int32Rect(x,y,w,h),a,w*4,0);
    var raw=(byte[])a.Clone(); // Composite against the desktop. Preserve enclosed white teeth and catchlights.
    for(int j=0;j<h;j++)for(int i=0;i<w;i++){
     int q=(j*w+i)*4;int v=Math.Min(a[q],Math.Min(a[q+1],a[q+2]));
          // Teeth and the mouth highlights are interior, fully opaque artwork.
     int px=x+i,py=y+j;
     if((s==0&&((px>=1254&&px<=1319&&py>=262&&py<=320)||
                (px>=458&&px<=525&&py>=637&&py<=710)||
                (px>=1204&&px<=1276&&py>=605&&py<=676)))||
        (s==1&&px>=1294&&px<=1370&&py>=185&&py<=252)||
        (s==2&&((px>=1284&&px<=1373&&py>=124&&py<=249)||
                (px>=1251&&px<=1334&&py>=680&&py<=768))))continue;
     if(v<160||v<200&&a[q+2]-v>22)continue;
     if(v>226&&j>100&&j<h-40){
      int k=1;while(k<12&&i>k&&raw[q-k*4+2]>155)k++;
      int m=1;while(m<12&&i+m<w&&raw[q+m*4+2]>155)m++;
      int up=1,down=1;while(up<10&&raw[q-up*w*4+2]>165)up++;while(down<10&&raw[q+down*w*4+2]>165)down++;if(up<10&&down<10&&k<12&&m<12&&i>k&&i+m<w&&raw[q-k*4+2]<155&&raw[q+m*4+2]<155)continue;
     }
     int alpha=(int)Clamp((249-v)*2.9,0,255);
     for(int c=0;c<3;c++)a[q+c]=(byte)Math.Max(0,a[q+c]+alpha-255);
     a[q+3]=(byte)alpha;
    }
    still[n]=ImageOf(a,w,h);
    if(n==0)BuildHead(a,w,h);
   }
  }
 }
 void BuildHead(byte[] a,int w,int h){
  // Isolate the head above the neckline. Keep the outer ears free to bounce.
  var clip=Geometry.Parse("M0 0 H480 V296 H365 L353 270 C333 298 292 326 254 334 Q201 347 144 299 L144 296 L118 327 V339 H0 Z");
  var vis=new DrawingVisual();
  using(var ctx=vis.RenderOpen()){
   ctx.PushClip(clip);ctx.DrawImage(still[0],new Rect(0,0,w,h));ctx.Pop();
  }
  var tmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);tmp.Render(vis);tmp.CopyPixels(a,w*4,0);  // End the cheek at its ink contour, excluding the red shirt in the atlas.
  for(int i=265;i<355;i++){
   for(int j=250;j<h;j++){
    int q=(j*w+i)*4;
    if(a[q+1]>108)continue;
    if(a[q+3]>160){a[q]=29;a[q+1]=40;a[q+2]=68;a[q+3]=255;}
    for(int k=j+1;k<h;k++)Array.Clear(a,(k*w+i)*4,4);
    break;
   }
  }
  for(int frame=0;frame<13;frame++){
   byte[] buf=new byte[a.Length];double u=(frame-6)/6.0;
   for(int j=0;j<h;j++)for(int i=0;i<w;i++){
    double edge=Clamp((Math.Abs(i-228)-116)/75,0,1);
    double hair=Clamp((95-j)/93.0,0,1);
    double yy=j+u*(edge*edge*11*(i<228?1:-.85)+hair*3);
    double xx=i+u*hair*hair*9;
    int sy=(int)yy,sx=(int)xx;
    if(yy<0||sy>=h-1||xx<0||sx>=w-1)continue;
    int to=(j*w+i)*4,from=(sy*w+sx)*4;
    double fx=xx-sx,fy=yy-sy;
    for(int c=0;c<4;c++,from++){
     double top=a[from]+fx*(a[from+4]-a[from]);
     double bottom=a[from+4*w]+fx*(a[from+4*w+4]-a[from+4*w]);
     buf[to+c]=(byte)(.5+top+(bottom-top)*fy);
    }
   }
   live[frame]=ImageOf(buf,w,h);
  }
 }
 int Pick(){
  if(showPose>=0)return showPose;
  if(ShuffleActive)return tapPose;
  int slot=(int)mood;
  if(custom[slot]!=null)return -2;
  if(sampleUntil>t||binding[slot]!=slot)return binding[slot];
  if(slot==2)return binding[slot];
  if(slot!=0)return slot;
  if(paused)return 0;
  if(t<wakeUntil)return 11;
  double idle=t-lastActivity;
  if(idle>12.8)return 10;
  if(idle>7.2&&idle<10.6)return 8;
  if(t-lastHit<.65)return 0;
  if(t-wheel<.84)return 12;
  if(t-lastClick<.86&&t-lastClick>.18&&mb!=0)return 9;
  return 0;
 }
 void LiveFace(){
  double cycle=Sin(t*2.8),age=t-lastHit;
  double flick=Sin(19*age)*Math.Exp(-age*4)+.16*cycle+.32*Sin(t*8)*heat;
  int index=(int)Clamp(Math.Round(6+6*flick),0,12);
  T(chinX,chinY);A(turn+7+cycle*3.2+heat*Sin(t*12)*2.6);S(1.30,1.30);T(-248,-336);
  d.DrawImage(live[index],new Rect(0,0,480,396));
  // Clean white enamel at any desktop scale, with fine warm separators.
  F("M198 283 Q225 285 251 266 C259 284 256 309 244 317 C230 327 207 304 198 283Z","#A43E60","#47251C",1.75);
  F("M226 313 Q230 297 253 298 Q251 312 243 317 Q236 322 226 313Z","#FA91AF","#54252B",1.2);
  F("M210 283 Q226 281 239 274 L241 280 Q229 287 213 289 Z","#FFFFFF","#67323A",.85);
  F("M218 282 L220 287 M225 280 L227 285 M232 278 L234 282",null,"#B2827C",.75);
  bool blink=Math.Abs(t%3.83-2.28)<.08||Math.Abs(t%10.6-5.4)<.065;
  for(int k=0;k<2;k++){
   double x=k==0?177:251,y=k==0?261:243;
   T(x,y);A(-14);
   E(0,0,10,11,"#FFD0A8");
   if(blink)F("M-8 1 Q0 8 8 1",null,"#48281C",2.2);
   else{E(eyeX*3,eyeY*2.5,6.9,8,"#170F11");E(eyeX*3+1,eyeY*2.5-3,2.2,2.2,"#FFFFFF");}
   Pop(2);
  }
  Pop(4);
 }
 void Act(int n,double age){
  var a=still[n];double w=a.PixelWidth,h=a.PixelHeight;
  double bounce=age<.6?Math.Exp(-age*6)*Sin(age*15):0;
  double breathe=Sin(t*(n==5?1.85:3.3));
  double roll=(n==5?.6:1.6)*breathe+4*bounce;
  if(n==1||n==7)roll+=2.4*Sin(age*12);
  if(n==4)roll+=1.8*Sin(age*24);
  double scale=Math.Min(1.33,500/h);
  double dy=4*breathe+29*bounce+(n==7?19*Math.Abs(Sin(age*6)):0);
  // Pivot at the waist. The desk masks the bottom of the shirt.
  double baseY=558; double baseX=455+gx*7+(n==8||n==11?-82:n==12?88:n==3?-18:0); T(baseX,baseY);A(roll);S(scale,scale+dy/h);
    if(n==5||n==12)d.PushClip(G(n==5?"M-450 -500 H450 V-14 H164 V0 H-450Z":"M-450 -500 H450 V-14 H99 V0 H-450Z"));
  d.DrawImage(a,new Rect(cuts[n,1]-cuts[n,5],-h,w,h));
  Pop(n==5||n==12?4:3);
  SmallDesk();Decorations();
  string front=n==5?"M145 316 H313 V377 H145Z":n==4?"M164 343 H205 V388 H185 L183 366 L164 358Z M246 343 H277 L263 366 V388 H246Z":n==2?"M108 339 H191 L200 396 H108Z M222 350 H303 L310 396 H221Z":n==12?"M155 350 H183 L177 372 V392 H164 V372Z":null;
  if(front!=null){
   T(baseX,baseY);A(roll);S(scale,scale+dy/h);T(cuts[n,1]-cuts[n,5],-h);
   d.PushClip(G(front));d.DrawImage(a,new Rect(0,0,w,h));Pop();
   if(n==4){F("M185 381 V393 Q192 402 198 393 V380 M248 381 V393 Q255 401 261 393 V381","#FFD0A8","#49271C",1.8);}
   if(n==12)F("M164 385 V397 Q170 404 176 397 V384","#FFD0A8","#49271C",1.8);
   Pop(4);
  }
  if(sparkle&&(n==1||n==7||n==12)){
   for(int k=0;k<5;k++){double v=(age*1.3+k*.2)%1;star(k%2==0?125+35*Sin(k+age):765+37*Sin(k+age),420-280*v,17*Sin(v*Math.PI),k%2==0?gold:pink);}
  }
 }
 // Sleeve caps are part of the shirt silhouette. Local +X points away from the chest.
 double ShirtAngle(){return lean*.1+1.4*Sin(t*2.65);}
 void Shirt(){
  const string ink="#47251C";
  F("M-65 -23 Q0 -35 65 -23 C158 -10 192 31 220 87 Q197 110 144 116 L151 210 H-151 L-144 116 Q-197 110 -220 87 C-192 31 -158 -10 -65 -23Z","#F42230",ink,3);
  F("M-144 116 Q-139 98 -140 79 M144 116 Q139 98 140 79",null,ink,2.6);
  E(0,8,57,37,"#FFD0A8",ink,2.7);
  F("M0 55 L17 86 L52 92 L27 117 L32 152 L0 136 L-32 152 L-27 117 L-52 92 L-17 86Z","#FFEA38",ink,1.8);
 }
 const double BodySize=.56, Chin=477, Palm=.73, DeskSize=.65;
 void BoardTransform(){T(450,552);S(DeskSize,DeskSize);T(-410,-550);}
 void SmallDesk(){BoardTransform();desk();Pop(3);}
 void SwingArm(Hand hand,bool leftSide){
  const string ink="#47251C",skinTone="#FFD0A8";
  double sign=leftSide?-1:1;
  double rot=ShirtAngle()*Math.PI/180;
  double cx=447+lean,cy=Chin-33*BodySize+breath+bob;
  double grip=leftSide?hand.grip:0;
  double x=450+(hand.x+grip*11-410)*DeskSize,y=552+(hand.y-8-grip*4-550)*DeskSize;
  double startX=cx+sign*BodySize*177*Math.Cos(rot)-95*BodySize*Math.Sin(rot);
  double startY=cy+sign*BodySize*177*Math.Sin(rot)+95*BodySize*Math.Cos(rot);
  double reach=(x-startX)*sign;
  double ex=startX+sign*(14+Clamp(reach*.34,-48,44)+3*Sin(t*2.8+sign));
  double ey=startY+Clamp((y-startY)*.57,21,75)+hand.push*4;
  double angle=Clamp(Math.Atan2(ex-x,y-ey)*180/Math.PI,-54,54)*(1-grip)+grip*15;
  double a=angle*Math.PI/180,wx=x+Palm*32*Sin(a),wy=y-Palm*32*Math.Cos(a);
  T(x,y);A(angle);S(-sign*Palm,Palm);
  E(0,0,38,9,"#39291614");Pop(3);
  // A rounded elbow joins the upper arm to the forearm. Draw the skin across
  // both segments and the palm in one pass to avoid a line at the wrist.
  var curve=new StreamGeometry();
  using(var g=curve.Open()){
   g.BeginFigure(new Point(startX,startY),false,false);
   g.QuadraticBezierTo(new Point((startX+ex)*.5+sign*5,(startY+ey)*.5),new Point(ex*.74+startX*.26,ey*.74+startY*.26),true,true);
   g.QuadraticBezierTo(new Point(ex,ey),new Point(ex*.68+wx*.32,ey*.68+wy*.32),true,true);
   g.QuadraticBezierTo(new Point((ex+wx)*.5,(ey+wy)*.5+6),new Point(wx,wy),true,true);
  }
  string palm=grip>.5?"M-21 -39 Q-32 -32 -32 -12 Q-32 0 -23 -2 Q-19 9 -9 5 Q-3 15 6 6 Q16 11 20 -3 Q24 -9 25 -14 Q36 -1 40 -12 Q44 -24 22 -39 Z":"M-21 -39 Q-32 -29 -32 -9 Q-32 4 -21 0 Q-16 11 -7 6 Q1 16 8 6 Q20 12 22 -7 L23 -13 Q34 0 40 -8 Q46 -19 22 -39 Z";
  for(int layer=0;layer<2;layer++){
   bool outline=layer==0;
   var pen=new Pen(B(outline?ink:skinTone),outline?42*Palm+5:42*Palm){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
   d.DrawGeometry(null,pen,curve);
   T(x,y);A(angle);S(-sign*Palm,Palm);
   F(palm,skinTone,outline?ink:null,5);
   if(!outline)F(grip>.5?"M-23 -2 Q-24 -9 -21 -14 M-9 5 Q-11 -5 -7 -11 M6 6 Q6 -2 9 -9":"M-21 0 Q-23 -8 -20 -15 M-7 6 Q-9 -4 -6 -12 M8 6 Q10 -2 10 -10",null,ink,2.4);
   Pop(3);
  }
  // Lay only the cuff back over the upper arm.
  T(cx,cy);A(ShirtAngle());S(sign*BodySize,BodySize);
  F("M136 58 L191 53 Q212 70 219 87 Q197 110 144 116 Q139 98 140 79Z","#F42230");
  F("M220 87 Q197 110 144 116 Q139 98 140 79",null,ink,3);
  Pop(3);
 }
 void Perform(){
  int n=Pick();
  if(n!=currentPose){currentPose=n;poseTime=t;}
  double age=t-poseTime;
  if(n>0){Act(n,age);return;}
  character();SmallDesk();reach(left,true);reach(right,false);Chest();
  if(n<0)portrait();else LiveFace();
 }
 public void Reel(string path,bool armsOnly=false){
  using(var file=new BinaryWriter(File.Create(path))){
   for(int i=0;i<240;i++){
    Play(i);if(armsOnly)showPose=0;Step(1.0/30);
    if(i%2!=0)continue;
    var visual=new DrawingVisual();
    RenderOptions.SetBitmapScalingMode(visual,BitmapScalingMode.HighQuality);
    using(var ctx=visual.RenderOpen()){
     ctx.DrawRectangle(B("#FFF9E7/#C8EEDA"),null,new Rect(0,0,420,352));
     ctx.PushTransform(new ScaleTransform(420.0/W,420.0/W));
     Paint(ctx);ctx.Pop();
    }
    var bmp=new RenderTargetBitmap(420,352,96,96,PixelFormats.Pbgra32);bmp.Render(visual);
    var enc=new GifBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));
    byte[] bytes;using(var ms=new MemoryStream()){enc.Save(ms);bytes=ms.ToArray();}
    int flags=bytes[10],palette=(flags&128)>0?3*(2<<(flags&7)):0,off=13+palette;
    if(i==0){
     file.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));file.Write(bytes,6,4);
     file.Write(new byte[]{112,0,0,33,255,11});file.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));
     file.Write(new byte[]{3,1,0,0,0});
    }
    while(bytes[off]==33){off+=2;while(bytes[off]>0)off+=1+bytes[off];off++;}
    if(bytes[off]!=44)throw new InvalidDataException("GIF frame");
    file.Write(new byte[]{33,249,4,4,(byte)(i%6==0?6:7),0,0,0});
    file.Write(bytes,off,9);
    if((bytes[off+9]&128)!=0)file.Write(bytes,off+9,bytes.Length-off-10);
    else{
     file.Write((byte)(128|(flags&7)));file.Write(bytes,13,palette);
     file.Write(bytes,off+10,bytes.Length-off-11);
    }
   }
   file.Write((byte)59);
  }
 }
 void Samples(string dir){
  Reset();Step(8);if(Pick()!=8)throw new Exception("rest");
  Step(5.5);if(Pick()!=10)throw new Exception("stretch");
  Step(3);if(Pick()!=5)throw new Exception("sleep");
  Move(.2,.1,0,false);Step(.05);if(Pick()!=11)throw new Exception("wake");
  Reset();Step(1);Move(.2,.3,0,true);Step(.05);if(Pick()!=12)throw new Exception("wink");
  for(int i=0;i<120;i++){int old=tapPose;Tap();Step(.03);if(Pick()==old||Pick()<1||Pick()>12)throw new Exception("pose shuffle");}
  Reset();Step(.8);
  for(int n=0;n<13;n++){
   showPose=n;Save(Path.Combine(dir,"pose"+n+".png"),450,true);
  }
  showPose=-1;
 }
}








