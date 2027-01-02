using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
class UpgradeTest{
[STAThread] static void Main(string[] args){
var root=Path.Combine(Application.StartupPath,"Data");
if(Directory.Exists(root))throw new Exception("Test requires empty profile");
string save=Path.Combine(root,"Play","SAVE"),profile=Path.Combine(root,"launcher.txt");
Directory.CreateDirectory(save);
string fixture="edge=4\nmode=1\nscale=2\npad=1\nface=3\nbold=1\nlanguage=1\nfilter=3\nzone=2\npalette=1\n";
File.WriteAllText(profile,fixture);
File.WriteAllText(Path.Combine(save,"INDEX.DAT"),"original");
File.WriteAllText(Path.Combine(save,"DATA01.SAV"),"continue");
var shots=Path.Combine(root,"Play","shots");
Directory.CreateDirectory(shots);
using(var pic=new Bitmap(640,480)){
 using(var g=Graphics.FromImage(pic))g.Clear(Color.MistyRose);
 pic.Save(Path.Combine(shots,"sample.png"),System.Drawing.Imaging.ImageFormat.Png);
}
var type=Assembly.LoadFrom(args[0]).GetType("Launcher");
Application.EnableVisualStyles();
for(int i=0;i<2;i++){
 using(Form form=(Form)Activator.CreateInstance(type,true)){
 form.Show(); Application.DoEvents();
 var flags=BindingFlags.Instance|BindingFlags.NonPublic;
 if(i==0){
    var store=type.GetField("store",flags).GetValue(form);
    store.GetType().GetMethod("Backup",flags).Invoke(store,null);
    type.GetMethod("UpdateState",flags).Invoke(form,null);
 }
 if(args.Length>1){
    File.Copy(args[1],Path.Combine(root,"English.tsv"),true);
    if(i==0){
        var pref=Path.Combine(root,"NativeReading.txt");
        Func<int> speed=()=>((int[])type.GetMethod("Reading",flags).Invoke(form,null))[1];
        if(speed()!=255)throw new Exception("New profile speed");
        File.WriteAllText(pref,"1,0,1,v2");
        if(speed()!=0)throw new Exception("Explicit Instant lost");
        File.WriteAllText(pref,"1,50,1");
        if(speed()!=50)throw new Exception("Slow lost");
        File.WriteAllText(pref,"1,25,1,v3");
        if(speed()!=25)throw new Exception("Explicit Medium lost");
        File.WriteAllText(pref,"1,25,1,v2");
        if(speed()!=255)throw new Exception("Previous Medium default");
        File.WriteAllText(pref,"1,0,1");
        if(speed()!=255)throw new Exception("Legacy zero migration");
    }
    using(var tick=new System.Windows.Forms.Timer{Interval=350}){
      tick.Tick+=(sender,ev)=>{
        var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(z=>z.Text.StartsWith("Reading studio"));
        if(dialog==null)return;
        tick.Stop();
        if(!dialog.Controls.OfType<Label>().Any(z=>z.Text.Contains("drafts")))throw new Exception("Missing progress");
        var inputs=dialog.Controls.OfType<ComboBox>().ToArray();
        if(inputs.Length!=3 || inputs[0].SelectedIndex!=(i==0?1:2))throw new Exception("Missing reading settings");
        if(i==1 && inputs[2].SelectedIndex!=1)throw new Exception("Lost timer setting");
        if(inputs[1].SelectedIndex!=0)throw new Exception("Original not selected");
        if(String.Join("|",inputs[1].Items.Cast<string>())!="Original|Fast|Medium|Slow|Instant")throw new Exception("Speed list");
        inputs[0].SelectedIndex=2;
        inputs[2].SelectedIndex=1;
        using(var pic=new Bitmap(dialog.Width,dialog.Height)){
          dialog.DrawToBitmap(pic,new Rectangle(0,0,pic.Width,pic.Height));
          pic.Save(Path.Combine(Application.StartupPath,"studio"+i+".png"));
        }
        dialog.Controls.OfType<Button>().Single(z=>z.Text=="Save settings").PerformClick();
      };
      tick.Start();
      type.GetMethod("ReadingDesk",flags).Invoke(form,null);
    }
    if(args.Length>2){
        string macro=Path.Combine(root,"Play","MACRO");
        Directory.CreateDirectory(macro);
        foreach(var f in Directory.GetFiles(args[2]))File.Copy(f,Path.Combine(macro,Path.GetFileName(f)),true);
        type.GetMethod("PrepareReader",flags).Invoke(form,null);
        if(File.ReadAllBytes(Path.Combine(root,"Play","Story.cfg"))[3]!=2)throw new Exception("Japanese with F7 lost");
        if(File.ReadAllBytes(Path.Combine(root,"Play","Story.cfg"))[4]!=255)throw new Exception("Speed not saved");
        if(File.Exists(Path.Combine(root,"Japanese.tsv")))throw new Exception("Unnecessary Japanese export");
    }
    Console.WriteLine("PASS reading studio, progress and settings");
 }
 if((bool)type.GetField("night",flags).GetValue(form)!=(i==0))throw new Exception("theme persistence");

 var launch=(Button)type.GetField("play",flags).GetValue(form);
 if(!File.Exists(Path.Combine(Application.StartupPath,"Engine","ADVcore.exe")) &&
    (!launch.Enabled || launch.Text!="Build && play"))throw new Exception("Fresh setup unavailable");
 var go=type.GetMethod("Navigate",BindingFlags.Instance|BindingFlags.NonPublic);
 var pad=type.GetMethod("PadInput",BindingFlags.Instance|BindingFlags.NonPublic);
 var theme=form.Controls.OfType<Button>().Single(c=>c.Text.EndsWith("theme"));
 for(int page=0;page<7;page++){
    go.Invoke(form,new object[]{page});
    Application.DoEvents();
    var sidebar=(Panel)type.GetField("side",flags).GetValue(form);
    var deck=(Panel)type.GetField("tabs",flags).GetValue(form);
    var active=deck.Controls.OfType<Panel>().Single(c=>c.Visible);
    if((sidebar.BackColor.GetBrightness()>0.5)!=(i==1) ||
       (active.BackColor.GetBrightness()>0.5)!=(i==1) ||
       (active.ForeColor.GetBrightness()>0.5)!=(i==0))throw new Exception("theme mismatch on page "+page);
    if(page==1){
        var panel=form.Controls.OfType<Panel>().Single(c=>c.Controls.OfType<ComboBox>().Count()==0 && c.Controls.OfType<Panel>().Any());
        var display=panel.Controls.OfType<Panel>().Single(c=>c.Visible);
        var aspect=display.Controls.OfType<ComboBox>().Single(c=>c.AccessibleName=="Aspect ratio");
        if(aspect.SelectedIndex!=(i==0?4:0))throw new Exception("aspect preference mismatch");
        foreach(int mode in new[]{5,3,4})aspect.SelectedIndex=mode;
        if(display.Controls.OfType<Button>().Any()||display.Controls.OfType<ComboBox>().Count()!=6)throw new Exception("Unexpected display controls");
        if(form.Controls.OfType<Panel>().Any(p=>p.Controls.OfType<PictureBox>().Any()))throw new Exception("Sidebar art still present");
    }
    if(page==4||page==5){
        var box=(PictureBox)type.GetField(page==4?"thumb":"photo",flags).GetValue(form);
        if(box.Image==null)throw new Exception("missing preview");
    }
    if(i==0 || page==1){
       using(var bmp=new Bitmap(form.Width,form.Height)){
          using(var g=Graphics.FromImage(bmp))g.CopyFromScreen(form.Location,Point.Empty,bmp.Size);
          bmp.Save(Path.Combine(Application.StartupPath,"page"+page+(i==1?"-light":"")+".png"));
       }
    }
 }
 var opts=(System.Collections.Generic.Dictionary<string,ComboBox>)type.GetField("boxes",flags).GetValue(form);
 opts["aspect"].SelectedIndex=0;
 theme.PerformClick();Application.DoEvents();
 pad.Invoke(form,new object[]{512});Application.DoEvents();
 pad.Invoke(form,new object[]{2});Application.DoEvents();
 if(!form.Controls.OfType<Label>().Any(x=>x.Text=="Overview"))throw new Exception("pad navigation");
  form.Close();Application.DoEvents();
 }
 foreach(var item in fixture.Trim().Split('\n'))if(!File.ReadAllLines(profile).Contains(item))throw new Exception("lost setting "+item);
 if(File.ReadAllText(Path.Combine(root,"pre-beta4.txt"))!=fixture||File.ReadAllText(Path.Combine(save,"INDEX.DAT"))!="original"||File.ReadAllText(Path.Combine(save,"DATA01.SAV"))!="continue")throw new Exception("changed data");
}
Console.WriteLine("PASS two UI sessions, seven pages, theme and simulated pad navigation, ten settings, pre-beta4.txt, SAVE/INDEX.DAT, DATA01.SAV");
}}
