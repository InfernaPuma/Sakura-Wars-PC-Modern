using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using static System.IO.Path;
internal partial class Launcher {
    sealed class Deck:Panel {
        public List<Panel> Pages=new List<Panel>();
        public void Add(Panel p){Pages.Add(p);Controls.Add(p);p.Visible=false;}
        int current;
        public int SelectedIndex {get{return current;}set{
            current=value;
            foreach(var page in Pages)page.Visible=page==SelectedTab;
            SelectedTab.BringToFront();
        }}
        public Panel SelectedTab {get{return Pages[current];}}
    }
    List<Button> nav=new List<Button>();
    bool night=true;
    Panel side;
    Button theme,fix,update;
    Label heading,time,saveInfo,caption,count;
    PictureBox thumb,photo;
    Panel preview;
    string[] images=new string[0];
    int photoIndex;
    string shots {get{return Combine(store.Play,"shots");}}
    static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
    void DrawLauncher(){
        Text="Sakura Wars PC Modern 3.9.0 Preview 4";
        Font=new Font("Segoe UI",10);
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(864,552);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        side=new Panel{Bounds=new Rectangle(0,0,212,552),BackColor=C("211a35")};Controls.Add(side);
        Note(side,"Sakura Wars",20,15,189,38,19).ForeColor=Color.White;
        Note(side,"P C   M O D E R N",23,56,172,25).ForeColor=C("ffb4bd");
        Note(side,"LB  /  RB     Switch page",21,502,188,31).ForeColor=C("ffb4bd");
        heading=Note(this,"",246,17,340,49,21);
        theme=Btn(this,"Light theme",681,21,150,()=>{night=!night;PaintTheme();});
        tabs.Bounds=new Rectangle(245,81,586,365);Controls.Add(tabs);
        progress.Bounds=new Rectangle(245,460,586,5);Controls.Add(progress);
        var home=Page("Overview");var display=Page("Display");var pad=Page("Controller");
        var text=Page("Dialogue");var saves=Page("Save manager");var gallery=Page("Gallery");
        if(developer)BuildControls();
        foreach(var b in nav)b.BringToFront();
        dataTitle=Note(home,"Game data",20,18,540,30,13);
        source.Bounds=new Rectangle(20,60,410,29);source.AccessibleName="Game data";source.ReadOnly=true;home.Controls.Add(source);
        browse=Btn(home,"Browse",441,54,122,ChooseData);
        hint=Note(home,"",20,106,546,52);
        setup=Btn(home,"Verify files",20,164,124,Prepare);
        fix=Btn(home,"Repair",152,164,112,RepairGame);
        Btn(home,"Rescan",272,164,122,Locate);
        Btn(home,"My files",402,164,161,()=>Open(Application.StartupPath));
        time=Note(home,"",20,227,546,35,13);
        update=Btn(home,"Check for updates",20,290,216,CheckUpdates);
        Btn(home,"Read guide",246,290,146,()=>Process.Start(Combine(Application.StartupPath,"README.txt")));
        Note(home,"3.9   /   PREVIEW 4",414,299,166,30);
        Choice(display,0,"Window mode","mode","Window|Borderless fullscreen");
        Choice(display,1,"Scale","scale","auto|1|2|3|4|5|6|7|8");
        Choice(display,2,"Scaling","filter","Sharp integer|Fit screen|Smooth|Nearest pixel|Quarter steps");
        var aspect=Choice(display,3,"Aspect ratio","aspect","Original 4:3|Stretch to 16:10|Stretch to 16:9|Fill window|Smart fit|Original 4:3 + soft edges");
        Choice(display,4,"Screen effect","effect","Off|Scanlines|CRT mask");
        Choice(display,5,"Edge smoothing","aa","Off|2x adaptive");
        var tip=Note(display,"",18,280,546,79);
        Action explain=()=>{
            string[] tips={
                "Sharp integer may leave borders. Choose Fit screen for the largest 4:3 picture or Smart fit to fill the margins.",
                "Stretches the picture to 16:10. Some borders may remain.",
                "Stretches the picture to 16:9. Some borders may remain.",
                "Fills the window without cropping. Shapes stretch to match the window.",
                "Fills near-4:3 windows. For wider or taller windows, keeps the picture at 4:3 with soft colors in the margins.",
                "Keeps the entire 4:3 picture and fills the margins with soft colors sampled from the game."
            };
            if(aspect.SelectedIndex>=0)tip.Text=tips[aspect.SelectedIndex]+"\nF9 cycles fit modes. F10 toggles fullscreen.";
        };
        aspect.SelectedIndexChanged+=(sender,args)=>explain();
        aspect.SelectedIndex=4;
        Choice(pad,0,"Game input","pad","Enabled|Disabled");
        Choice(pad,1,"Stick dead zone (%)","zone","10|15|20|25|30|35|40|45|50|55|60|65|70|75|80|85|90").SelectedIndex=2;
        string[] names={"A","B","X","Y","LB","RB","LT","RT","Start","Back","Up","Down","Left","Right"};
        for(int i=0;i<14;i++){
            int x=18+275*(i/7),y=92+31*(i%7);
            Note(pad,names[i],x,y,66,28);
            var b=new ComboBox{AccessibleName="Input for "+names[i],Bounds=new Rectangle(x+73,y-3,174,27),DropDownStyle=ComboBoxStyle.DropDownList};
            b.Items.AddRange(names);b.Items.Add("Unbound");b.SelectedIndex=i;pad.Controls.Add(b);boxes.Add("button"+i,b);
        }
        Note(pad,"Choose the input for each game action.",18,307,340,55);
        Btn(pad,"Reset buttons",376,310,169,()=>{for(int i=0;i<14;i++)boxes["button"+i].SelectedIndex=i;});
        Choice(text,0,"Settings language","language","english|japanese");
        Choice(text,1,"Font","face","Game default|MS Mincho|Yu Gothic|Meiryo");
        Choice(text,2,"Weight","bold","Regular|Bold");
        Choice(text,3,"Palette","palette","Original|High contrast|Black without shadow");
        Choice(text,4,"Outline","edge","Use palette shadow|No shadow|White outline 1 px|White outline 2 px|Black outline 1 px|Black outline 2 px");
        preview=new Panel{Bounds=new Rectangle(18,207,528,94)};text.Controls.Add(preview);
        preview.Paint+=(s,e)=>Sample(e.Graphics);
        foreach(var b in boxes.Values)b.SelectedIndexChanged+=(s,e)=>preview.Invalidate();
        Note(text,"Font preview only. The story remains in Japanese.",18,315,545,37);
        copies=Choice(saves,0,"Backup time",null,"");
        saveInfo=Note(saves,"",18,83,231,144);
        thumb=Picture(saves,257,61,288,216);
        copies.SelectedIndexChanged+=(s,e)=>ShowBackup();
        Btn(saves,"Back up now",18,300,155,()=>Job(()=>store.Backup(),"Saving…","Backup verified."));
        Btn(saves,"Restore",185,300,155,()=>{
            string id=copies.Text;
            if(id!=""&&MessageBox.Show(this,"Restore "+id+"? Current saves will be backed up first.","Restore saves",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes)
                Job(()=>store.Restore(id),"Restoring…","Backup restored.");
        });
        Btn(saves,"Open backups",352,300,193,()=>Open(store.Vault));
        photo=Picture(gallery,122,12,336,252);caption=Note(gallery,"",18,269,545,29);
        Btn(gallery,"Previous",18,307,112,()=>Slide(-1));
        Btn(gallery,"Next",138,307,94,()=>Slide(1));
        count=Note(gallery,"",244,313,125,30);
        Btn(gallery,"Open folder",374,307,171,()=>{if(Directory.Exists(shots))Open(shots);else status.Text="Press F12 during play to start your gallery.";});
        photo.DoubleClick+=(s,e)=>{if(photo.Image!=null)using(var f=new Form{Text=caption.Text,ClientSize=new Size(800,600),StartPosition=FormStartPosition.CenterParent}){
            f.Controls.Add(new PictureBox{Dock=DockStyle.Fill,BackColor=Color.Black,Image=photo.Image,SizeMode=PictureBoxSizeMode.Zoom});f.ShowDialog(this);
        }};
        status=Note(this,"",245,484,393,64);
        play=Btn(this,"Play",648,482,183,()=>{if(Directory.Exists(store.Play))StartGame();else Prepare();},true);
        play.Height=48;play.Font=new Font("Segoe UI",13,FontStyle.Bold);
    }
    void Navigate(int n){
        if(busy)return;
        tabs.SelectedIndex=n;heading.Text=nav[n].Text;
        if(n==5){images=store.Shots();photoIndex=0;Slide(0);}
        if(n==4)ShowBackup();
        PaintTheme();
        AcceptButton=tabs.SelectedTab==buildTab?null:play.Enabled?play:null;
    }
    void PaintTheme(){
        BackColor=night?C("191727"):C("faf6f1");ForeColor=night?C("fff4ed"):ink;
        side.BackColor=night?C("211a35"):C("f3e4e7");
        side.ForeColor=night?Color.White:ink;
        foreach(Label label in side.Controls.OfType<Label>())
            label.ForeColor=label.Text=="Sakura Wars"?side.ForeColor:(night?C("ffb4bd"):rose);
        tabs.BackColor=BackColor;
        tabs.ForeColor=ForeColor;
        thumb.BackColor=photo.BackColor=night?C("191727"):C("f7eeed");
        theme.Text=night?"Light theme":"Dark theme";
        foreach(var p in tabs.Pages){
            p.ForeColor=ForeColor;
            p.BackColor=night?C("2b273e"):Color.White;
            foreach(var label in p.Controls.OfType<Label>())label.ForeColor=ForeColor;
            foreach(Control c in p.Controls)if(c is TextBox||c is ComboBox){
                c.BackColor=night?C("413951"):C("faf4f3");c.ForeColor=ForeColor;
            }
        }
        foreach(var b in Controls.OfType<Button>().Concat(tabs.Pages.SelectMany(p=>p.Controls.OfType<Button>()))){
            if(nav.Contains(b)){b.BackColor=b==nav[tabs.SelectedIndex]?rose:side.BackColor;b.ForeColor=b==nav[tabs.SelectedIndex]?Color.White:side.ForeColor;}
            else if(b==play||Equals(b.Tag,"primary")){b.BackColor=night?C("ffacc0"):rose;b.ForeColor=night?ink:Color.White;}
            else{b.BackColor=night?C("493d58"):C("f3e4e7");b.ForeColor=ForeColor;}
        }
    }
    void Sample(Graphics g){
        var r=preview.ClientRectangle;
        if(r.Width<=0||r.Height<=0)return;
        using(var gradient=new LinearGradientBrush(r,C("fce8c7"),C("d99ba3"),0f))g.FillRectangle(gradient,r);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        int edge=Id("edge"),palette=Id("palette");
        using(var font=new Font(Id("face")==0?"MS Gothic":boxes["face"].Text,18,Id("bold")==1?FontStyle.Bold:FontStyle.Regular))
        using(var path=new GraphicsPath()){
            path.AddString("桜の季節ですね。\nThe cherry trees are in bloom.",font.FontFamily,(int)font.Style,23*r.Height/94f,new PointF(15,10),StringFormat.GenericDefault);
            if(edge>=2)using(var pen=new Pen(edge>=4?Color.Black:Color.White,2+2*(edge%2)){LineJoin=LineJoin.Round})g.DrawPath(pen,path);
            if(edge==0&&palette!=2){g.TranslateTransform(1,1);g.FillPath(palette==1?Brushes.White:Brushes.Silver,path);g.TranslateTransform(-1,-1);}
            g.FillPath(edge>=4?Brushes.White:Brushes.Black,path);
        }
    }
    void RefreshStats(bool ready){
        fix.Enabled=ready;long sec=store.Seconds();
        time.Text=String.Format("Time played     {0} h   {1:00} min",sec/3600,sec/60%60);
        if(tabs.SelectedIndex==5){images=store.Shots();photoIndex=0;Slide(0);}
    }
    PictureBox Picture(Control p,int x,int y,int w,int h){
        var pic=new PictureBox{Bounds=new Rectangle(x,y,w,h),SizeMode=PictureBoxSizeMode.Zoom,BackColor=C("191727")};p.Controls.Add(pic);return pic;
    }
    bool DisplayPhoto(PictureBox pic,string file){
        var prior=pic.Image;pic.Image=null;if(prior!=null)prior.Dispose();
        try{
            if(file==null||!File.Exists(file)||new FileInfo(file).Length>8388608)return false;
            Storage.Plain(file);
            using(var img=Image.FromFile(file)){
                if(img.Width>4096||img.Height>4096)return false;
                pic.Image=new Bitmap(img);
            }
            return true;
        }catch(Exception){return false;}
    }
    void Slide(int delta){
        if(images.Length==0){DisplayPhoto(photo,null);caption.Text="Press F12 in game to capture your first screenshot.";count.Text="";return;}
        photoIndex=(photoIndex+images.Length+delta)%images.Length;
        var f=images[photoIndex];
        caption.Text=DisplayPhoto(photo,f)?GetFileName(f)+"    /    "+File.GetLastWriteTime(f).ToString("g"):"Image unavailable";
        count.Text=(photoIndex+1)+" / "+images.Length;
    }
    void ShowBackup(){
        if(copies.SelectedIndex<0){DisplayPhoto(thumb,null);saveInfo.Text="No backups yet.";return;}
        var dir=Combine(store.Vault,copies.Text);
        var file=new[]{"preview.bmp","preview.png"}.Select(n=>Combine(dir,n)).FirstOrDefault(File.Exists);
        var has=DisplayPhoto(thumb,file);
        saveInfo.Text=copies.Text.Substring(0,Math.Min(19,copies.Text.Length))+"\n\n"+(has?"Last F12 capture at backup time":"No capture attached.\nPress F12 while playing before the next backup.");
    }
    void RepairGame(){
        using(var d=new FolderBrowserDialog{ShowNewFolderButton=false,Description="Select the original Japanese game directory for repair."}){
            if(d.ShowDialog()!=DialogResult.OK)return;
            var dir=d.SelectedPath;
            if(MessageBox.Show(this,"Replace all five game asset folders from this source? The previous folders stay in Data for recovery. Saves and screenshots stay in place.","Repair game",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            Job(()=>store.Repair(dir,(i,n)=>Invoke((Action)(()=>{progress.Value=i*99/n;status.Text="Checking replacement   "+i+" / "+n;}))),"Verifying source…","Repaired. Old assets kept in Data.");
        }
    }
}
