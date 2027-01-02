using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using Microsoft.Win32;
using static System.IO.Path;

[assembly:System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly:System.Reflection.AssemblyVersion("4.0.0.10")]
[assembly:System.Reflection.AssemblyInformationalVersion("4.0.0-beta.1")]
internal partial class Launcher:Form {
    static string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    static readonly string data=Combine(Application.StartupPath,"Data");
    Storage store=new Storage(data);
    string profile;
    LocalBuild builder;
    Panel buildTab;
    TextBox archive;
    bool compiled;
    Button previous;
    bool busy;
    Color rose=Color.FromArgb(149,32,73),ink=Color.FromArgb(37,30,57);
    Deck tabs=new Deck();
    TextBox source=new TextBox(),engine=new TextBox();
    Label status;
    Button setup,play,browse;

    Label buildState;
    readonly string bundled=Combine(Application.StartupPath,"Engine","ADVcore.exe");
    Label dataTitle,hint;
    bool independent,profileBlocked;
    const int LeftEdge=220;
    ProgressBar progress=new ProgressBar{Bounds=new Rectangle(243,382,572,7)};
    ComboBox copies;
    Dictionary<string,ComboBox> boxes=new Dictionary<string,ComboBox>();
    Label Note(Control parent,string text,int x,int y,int w,int h,int size=10){
        var l=new Label{Text=text,Bounds=new Rectangle(x,y,w,h),UseMnemonic=false,Font=new Font("Segoe UI",size,size>10?FontStyle.Bold:FontStyle.Regular)};
        parent.Controls.Add(l);return l;
    }
    Button Btn(Control p,string text,int x,int y,int w,Action a,bool primary=false){
        var b=new Button{Bounds=new Rectangle(x,y,w,37),Text=text,FlatStyle=FlatStyle.Flat,BackColor=primary?rose:Color.FromArgb(243,228,231),ForeColor=primary?Color.White:ink};
        b.FlatAppearance.BorderSize=0;
        b.Tag=primary?"primary":"button";b.Cursor=Cursors.Hand;
                b.Click+=(s,e)=>{try{a();}catch(Exception err){Error(err);}};
        p.Controls.Add(b);return b;
    }
    Panel Page(string title){
        var p=new Panel{Dock=DockStyle.Fill};
        var n=tabs.Pages.Count;
        var button=Btn(this,title.Trim(),14,96+n*43,184,()=>Navigate(n));
        button.TextAlign=ContentAlignment.MiddleLeft;
        button.Padding=new Padding(12,0,0,0);
        nav.Add(button);tabs.Add(p);
        return p;
    }
    ComboBox Choice(Control p,int i,string name,string key,string options){
        int spacing=p==tabs.Pages[1]?44:37;
        Note(p,name,18,16+spacing*i,170,27);
        var b=new ComboBox{AccessibleName=name,Bounds=new Rectangle(190,13+spacing*i,355,28),DropDownStyle=ComboBoxStyle.DropDownList};
        b.Items.AddRange(options.Split(new char[] { '|' }));b.SelectedIndex=0;p.Controls.Add(b);
        if(key!=null)boxes.Add(key,b);
        return b;
    }
    void Error(Exception e){status.Text="Check the details and try again.";MessageBox.Show(this,e.Message,"PC Modern",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    IEnumerable<string> Roots(){
        foreach(var v in new[]{"3.6.2","3.6.1","3.6.0"}){
            foreach(var view in new[]{RegistryView.Registry64,RegistryView.Registry32}){
                string path=null;
                try{
                    using(var hive=RegistryKey.OpenBaseKey(RegistryHive.CurrentUser,view))
                    using(var key=hive.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\SakuraModern"+v.Replace(".","")+"Preview"))
                        if(key!=null)path=key.GetValue("InstallLocation") as string;
                }catch{}
                if(!String.IsNullOrWhiteSpace(path)&&!path.StartsWith(@"\\")&&path.IndexOfAny(GetInvalidPathChars())<0)yield return path;
            }
            yield return Combine(local,"Programs","SakuraModern-"+v);
        }
    }
    IEnumerable<string> Locations(){
        yield return source.Text;
        yield return Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Games","Sakura1");
        yield return Combine(Application.StartupPath,"Play");
        yield return Combine(Application.StartupPath,"Original");
        foreach(var candidate in new[]{"SakuraModern","SakuraModern-3.7.0-beta.7"}){
            var parent=Directory.GetParent(Application.StartupPath);
            if(parent!=null)yield return Combine(parent.FullName,candidate,"Data","Play");
        }
        yield return Combine(Application.StartupPath,"Game");
        yield return Combine(Application.StartupPath,"Sakura1");
        yield return Application.StartupPath;
        var neighbor=Directory.GetParent(Application.StartupPath);
        if(neighbor!=null)yield return Combine(neighbor.FullName,"Sakura1");
        foreach(string root in Roots())yield return Combine(root,"Play");
        foreach(var user in new[]{RegistryHive.CurrentUser,RegistryHive.LocalMachine})
        foreach(var view in new[]{RegistryView.Registry32,RegistryView.Registry64}){
            string path=null;
            try{
                using(var hive=RegistryKey.OpenBaseKey(user,view))
                using(var k=hive.OpenSubKey(@"Software\SEGA\SAKURA"))
                    if(k!=null)path=k.GetValue("Install Directory") as string;
            }catch{}
            if(!String.IsNullOrWhiteSpace(path))yield return path.Trim().Trim('"');
        }
        foreach(var folder in new[]{Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.ProgramFiles})
            yield return Combine(Environment.GetFolderPath(folder),"SEGA","Sakura1");
        DriveInfo[] drives;
        try{drives=DriveInfo.GetDrives();}catch(IOException){drives=new DriveInfo[0];}
        foreach(var drive in drives){
            if(drive.DriveType!=DriveType.Fixed||!drive.IsReady)continue;
            foreach(string name in new[]{"Sakura1","Sakura"})
                foreach(string parent in new[]{"SEGA","Games","Games\\SEGA"})
                    yield return Combine(drive.Name,parent,name);
        }
    }
    void VerifySelected(string file){
        if(compiled){
            if(file==""||file!=builder.Active())throw new IOException("Local build verification failed.");
            Storage.Local(file);
        }else Storage.Engine(file);
    }
    void LaunchOrBuild(){
        if(!independent){BuildNow(true);return;}
        if(Directory.Exists(store.Play))StartGame();else Prepare();
    }
    void BuildNow(bool launch){
        if(launch)OfferLegacySettings();
        string input=archive.Text;
        if(input!=""&&!File.Exists(input))throw new IOException("Choose the source ZIP again or use automatic download.");
        bool install=LocalBuild.Compiler()=="";
        string msg="Build the 4.0 engine on this PC? The launcher checks the source from GitHub and an isolated Python runtime from python.org against pinned SHA-256 hashes. Local verified archives work offline. Your saves stay in Data.";
        if(install)msg+="\r\n\r\nNo compatible x86 compiler was detected. Allow WinGet to open Microsoft Build Tools 2022 setup? This installs system-wide tools, can use several GB and may require administrator approval. Review the terms in setup.";
        else msg+="\r\n\r\nUses the installed x86 compiler and Windows SDK.";
        if(launch)msg+=" The game will start after setup.";
        if(MessageBox.Show(this,msg,"Build engine locally",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        Navigate(tabs.Pages.IndexOf(buildTab));
        Job(()=>{
            var output=builder.Build(input,install,(n,message)=>Invoke((Action)(()=>{
                progress.Value=n;status.Text=message;
            })));
            Invoke((Action)(()=>{engine.Text=output;compiled=true;}));
        },"Preparing a clean build…","Build verified. Your engine is ready.",()=>{
            Navigate(0);
            if(launch)LaunchOrBuild();
        });
    }
    void BuildControls(){
        buildTab=Page("Engine");
        buildState=Note(buildTab,"Local engine",18,14,544,36,13);
        Note(buildTab,"Build once on this PC. Setup uses a verified GitHub snapshot, the 4.0 changes in this launcher and a temporary Python runtime.",18,55,544,58);
        archive=new TextBox{Bounds=new Rectangle(18,128,393,28),ReadOnly=true,AccessibleName="Source archive",
            Text=LocalBuild.Suggested(LocalBuild.SourceName,store.Root)};
        buildTab.Controls.Add(archive);
        Btn(buildTab,"Browse",425,122,130,()=>{
            using(var dialog=new OpenFileDialog{Filter="Source archive|*.zip",RestoreDirectory=true}){
                if(dialog.ShowDialog()==DialogResult.OK)archive.Text=dialog.FileName;
            }
        });
        Btn(buildTab,"Auto download",18,174,170,()=>archive.Text="");
        Note(buildTab,"Leave the path blank for GitHub.",200,182,353,39);
        Note(buildTab,"Requires Microsoft C++ tools and a Windows SDK. Review installation prompts before continuing.",18,232,536,53);
        Btn(buildTab,"Build locally",18,302,156,()=>BuildNow(false),true);
        Btn(buildTab,"Build log",182,302,115,()=>{
            if(!File.Exists(builder.Log))throw new IOException("No build log yet.");
            Process.Start(new ProcessStartInfo(Combine(Environment.SystemDirectory,"notepad.exe"),"\""+builder.Log+"\""){UseShellExecute=false});
        });
        previous=Btn(buildTab,"Use legacy engine",305,302,250,()=>{
            Storage.Engine(bundled);builder.Previous();Locate();
        });
    }
    void Locate(){
        if(Directory.Exists(store.Play))source.Text=store.Play;
        else source.Text=Storage.DetectGame(Locations());
        compiled=false;engine.Text="";
        bool invalid=false;
        try{
            string built=builder.Active();
            if(built!=""){Storage.Local(built);compiled=true;engine.Text=built;}
        }catch(Exception ex) when(ex is System.Security.Cryptography.CryptographicException||ex is IOException||ex is UnauthorizedAccessException){
            invalid=true;
        }
        if(!compiled&&File.Exists(bundled)&&Storage.Hash(bundled)==Storage.EngineId)engine.Text=bundled;
        UpdateState();
        if(!independent){
            status.Text=invalid?"Previous build unavailable for this account. Rebuild locally.":source.Text==""?"Choose your game folder to begin.":"Ready for first-time setup.";
        }else status.Text=play.Enabled?"Ready to play. Saves are backed up before launch.":
            (Directory.Exists(store.Play)?"Restore a backup in Save manager.":"Choose your Japanese PC game folder.");
    }
    void ChooseData(){
        using(var d=new FolderBrowserDialog{ShowNewFolderButton=false,Description="Choose Sakura1 or a previous Play folder with MOVIE and SAVE."}){
            if(d.ShowDialog()!=DialogResult.OK)return;
            Storage.Local(d.SelectedPath);
            if(!Storage.Complete(d.SelectedPath))throw new IOException("Choose the parent of MACRO, MOVIE, SAKURA1 through SAKURA3 and SAVE. Check SAVE for INDEX.DAT.");
            source.Text=d.SelectedPath;
            Locate();
        }
    }
    void LoadLegacy(string file){
            Storage.Local(file);
            if(new FileInfo(file).Length>65536)throw new IOException("Invalid preferences.");
            var reader=new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(Dictionary<string,object>),
                new System.Runtime.Serialization.Json.DataContractJsonSerializerSettings{UseSimpleDictionaryFormat=true});
            Dictionary<string,object> prior;
            using(var input=File.OpenRead(file))prior=(Dictionary<string,object>)reader.ReadObject(input);
            if(prior==null)throw new IOException("The settings file is empty.");
            foreach(var pair in boxes){
                object value;
                if(!prior.TryGetValue(pair.Key,out value))continue;
                if(pair.Key=="pad"&&value is bool)pair.Value.SelectedIndex=(bool)value?0:1;
                else if(pair.Key=="bold"&&value is bool)pair.Value.SelectedIndex=(bool)value?1:0;
                else if(value is string&&pair.Value.Items.Contains(value))pair.Value.SelectedItem=value;
            }
    }
    void Remember(){
        if(profileBlocked)throw new IOException("Cannot save settings until the profile backup succeeds. Check My files.");
        var lines=boxes.Select(k=>k.Key+"="+k.Value.SelectedIndex).Concat(new[]{"night="+(night?"1":"0"),"source="+(Directory.Exists(store.Play)?"":source.Text)});
        Storage.Write(profile,Encoding.UTF8.GetBytes(String.Join("\n",lines)));
    }
    void UpdateState(){
        bool ready=Directory.Exists(store.Play);
        RefreshStats(ready);
        if(ready)source.Text=store.Play;
        independent=(compiled||engine.Text==bundled)&&File.Exists(engine.Text);
        previous.Visible=compiled&&File.Exists(bundled);
        buildState.Text=compiled?"Local engine ready":independent?"Legacy engine (Japanese only)":"First-time engine setup";
        bool hasData=source.Text.Length>0;
        bool hasSave=File.Exists(Combine(store.Save,"INDEX.DAT"));
        dataTitle.Text=ready?"Game data   /   Local copy":hasData?"Game data   /   Folder found":"Game data   /   Choose a folder";
        browse.Visible=!ready;source.Width=ready?browse.Right-source.Left:browse.Left-source.Left-10;
        hint.Text=ready?"Move the entire SakuraModern folder to take your saves, settings and screenshots with you.":"Allow 2 GiB free beside the launcher. Your original installation stays untouched.";
        if(!independent)hint.Text="First run builds a local engine. The launcher will ask before downloading tools. Keep at least 4 GiB free plus space for Microsoft tools.";
        setup.Enabled=ready&&!busy;
        play.Text=!independent?"Build && play":ready?"Play":"Set up && play";
        play.Enabled=hasData&&(!ready||hasSave);
        AcceptButton=tabs.SelectedTab==buildTab?null:play.Enabled?play:(!hasData?browse:null);
        copies.Items.Clear();
        foreach(var d in Directory.GetDirectories(store.Vault).OrderByDescending(x=>x))
            if(!GetFileName(d).StartsWith(".")&&File.Exists(Combine(d,"checks.txt")))copies.Items.Add(GetFileName(d));
        if(copies.Items.Count>0)copies.SelectedIndex=0;else ShowBackup();
    }
    async void Job(Action work,string note,string done,Action next=null){
        if(busy)return;
        busy=true;tabs.Enabled=play.Enabled=false;status.Text=note;progress.Value=0;
        bool success=false;
        try{Remember();await Task.Run(work);success=true;status.Text=done;progress.Value=100;}
        catch(Exception ex){Error(ex);}
        finally{busy=false;tabs.Enabled=true;try{UpdateState();}catch(Exception ex){success=false;Error(ex);}}
        if(success&&next!=null)try{next();}catch(Exception ex){Error(ex);}
    }
    void OfferLegacySettings(){
        string path=source.Text;
        if(!Directory.Exists(store.Play)&&!File.Exists(profile)&&
           String.Equals(GetFileName(path),"Play",StringComparison.OrdinalIgnoreCase)){
            var preferences=Combine(GetDirectoryName(path),"Preferences.json");
            if(File.Exists(preferences)&&MessageBox.Show(this,"Bring over display, text and controller settings from this Play folder's launcher?",
                "Previous settings found",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                LoadLegacy(preferences);
        }
    }
    void Prepare(){
        string path=source.Text,exe=engine.Text;
        bool first=!Directory.Exists(store.Play);
        OfferLegacySettings();
        Job(()=>{
            if(exe.Length>0)VerifySelected(exe);
            Action<int,int> report=(i,n)=>Invoke((Action)(()=>{progress.Value=99*i/n;status.Text=String.Format("{0:N0} / {1:N0} files",i,n);}));
            store.Prepare(path,report);
        },"Checking game data…","Verified. Ready to play.",first?(Action)StartGame:null);
    }
    int Id(string key){return boxes[key].SelectedIndex;}
    void StartGame(){
        string exe=engine.Text;
        var ini=new Dictionary<string,string>{
            {"fullscreen",Id("mode").ToString()},{"scale",boxes["scale"].Text},{"integer",Id("filter")==0?"1":"0"},{"smooth",Id("filter")==2?"1":"0"},
            {"remember_window","0"},{"pad",Id("pad")==0?"1":"0"},{"pad_dead_zone",boxes["zone"].Text},{"language",boxes["language"].Text}};
        string args="-dir \""+store.Play+"\" -dialogue-style "+Id("palette");
        args+=boxes["language"].Text=="english"?" -english":" -japanese";
        if(Id("face")>0)args+=" -font-choice "+Id("face");
        if(Id("bold")>0)args+=" -font-bold";
        if(Id("edge")>0)args+=" -edge "+Id("edge");
        if(Id("filter")>2)args+=" -pixel-filter "+(Id("filter")-2);
        args+=" -aspect "+Id("aspect")+" -effect "+Id("effect")+" -buttons "+String.Concat(Enumerable.Range(0,14).Select(i=>(char)(65+Id("button"+i))));
        if(Id("aa")==1)args+=" -edge-aa";
        Job(()=>{
            VerifySelected(exe);store.CheckFolders();store.Backup();
            if(compiled)PrepareReader();
            string file=Combine(store.Save,"port.ini");
            var encoding=Encoding.GetEncoding(28591);
            var lines=File.Exists(file)?encoding.GetString(File.ReadAllBytes(file)).Replace("\r","").Split(new char[] { '\n' }):new string[0];
            var keep=lines.Where(l=>!ini.ContainsKey(l.Split(new char[] { '=' })[0].Trim().ToLowerInvariant()));
            Storage.Write(file,encoding.GetBytes(String.Join("\r\n",keep.Where(l=>l.Length!=0).Concat(ini.Select(k=>k.Key+" = "+k.Value)))+"\r\n"));
            using(var proc=Process.Start(new ProcessStartInfo(exe,args){UseShellExecute=false,WorkingDirectory=store.Play})){
                var clock=Stopwatch.StartNew();proc.WaitForExit();store.AddSeconds((long)clock.Elapsed.TotalSeconds);if(proc.ExitCode!=0)throw new IOException("Game exit code "+proc.ExitCode+". Check the engine and verify the copy.");
            }
        },"F9 fit   ·   F10 fullscreen   ·   F12 capture","Game closed. Save backup kept.");
    }
    void Open(string dir){Storage.Local(dir);Process.Start(new ProcessStartInfo(dir){UseShellExecute=true});}
    Launcher(){
        profile=Combine(store.Root,"launcher.txt");builder=new LocalBuild(store.Root);
        DrawLauncher();
        if(File.Exists(profile))foreach(var l in File.ReadAllLines(profile)){
            var a=l.Split(new[]{'='},2);int i;if(a.Length!=2)continue;
            if(a[0]=="night")night=a[1]=="1";else if(a[0]=="source")source.Text=a[1];else if(a[0]=="engine")continue;
            else if(boxes.ContainsKey(a[0])&&int.TryParse(a[1],out i)&&i>=0&&i<boxes[a[0]].Items.Count)boxes[a[0]].SelectedIndex=i;
        }
        try{
            profileBlocked=true;store.SnapshotProfile();profileBlocked=false;
            Locate();
        }catch(Exception e){
            compiled=false;engine.Text="";UpdateState();Shown+=(sender,args)=>Error(e);
        }
        Navigate(0);StartPad();
        FormClosing+=(s,e)=>{if(busy){e.Cancel=true;status.Text="Wait for the task or game to finish.";return;}if(!profileBlocked)try{Remember();}catch(Exception ex){Error(ex);}};
    }
    [STAThread] static void Main(){
        try{
            bool first;
            using(var mutex=new Mutex(true,@"Local\SakuraModernLauncher35",out first)){
                if(!first){MessageBox.Show("Close the other launcher first.");return;}
                Application.EnableVisualStyles();
                if(!Storage.FirstRun(Combine(local,"SakuraModern","Beta370"),data))return;
                Application.Run(new Launcher());
            }
        }catch(UnauthorizedAccessException){MessageBox.Show("Move the complete app folder to a writable folder such as Games inside your user folder. PC Modern stores its data beside the launcher.","Folder access needed");}
        catch(Exception ex){MessageBox.Show(ex.Message,"Sakura Wars PC Modern");}
    }
}
