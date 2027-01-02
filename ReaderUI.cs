using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using static System.IO.Path;

internal partial class Launcher {
    string ScriptFile {get{return Combine(store.Root,"English.tsv");}}
    string PrefFile {get{return Combine(store.Root,"NativeReading.txt");}}
    string QuickFile {get{return Combine(store.Root,"Quick.txt");}}
    static readonly int[][] Choices={
        new[]{0,1,2},
        new[]{255,12,25,50,0},new[]{1,2,3,4}};
    int[] Reading(){
        var cfg=new[]{File.Exists(ScriptFile)?1:0,255,1};
        if(File.Exists(PrefFile)){
            Storage.Plain(PrefFile);
            var values=File.ReadAllText(PrefFile).Split(',');
            // Old launchers saved their default even when speed was untouched.
            if(values.Length==3 && values[1]=="0" ||
               values.Length==4 && values[3]=="v2" && values[1]=="25")values[1]="255";
            for(int i=0;i<cfg.Length && i<values.Length;i++){
                int n;if(Int32.TryParse(values[i],out n)&&Choices[i].Contains(n))cfg[i]=n;
            }
        }
        return cfg;
    }
    void PrepareReader(){
        var cfg=Reading();
        if(File.Exists(Combine(store.Play,"ReaderSeen.dat")))Storage.Plain(Combine(store.Play,"ReaderSeen.dat"));
        Catalog.Prepare(store.Play,ScriptFile,cfg);
    }
    void ReadingDesk(){
        using(var d=new Form{Text="Reading studio   /   PC Modern",ClientSize=new Size(610,525),
            StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,
            MaximizeBox=false,MinimizeBox=false,Font=new Font("Segoe UI",10),
            BackColor=night?Color.FromArgb(34,30,52):Color.FloralWhite,ForeColor=night?Color.White:ink}){
            Note(d,"Story language",22,18,365,38,17);
            var report=Note(d,"",22,60,568,48);
            var opts=Reading();
            var titles=new[]{"Dialogue","Text speed","LIPS time"};
            var labels=new[]{"Japanese|English|Japanese with F7 switching","Original|Fast|Medium|Slow|Instant","Original|2×|3×|4×"};
            var lists=new ComboBox[3];
            for(int i=0;i<3;i++){
                Note(d,titles[i],22,106+44*i,173,28);
                var box=lists[i]=new ComboBox{Bounds=new Rectangle(203,102+i*44,380,29),DropDownStyle=ComboBoxStyle.DropDownList};
                box.Items.AddRange(labels[i].Split('|'));box.SelectedIndex=Array.IndexOf(Choices[i],opts[i]);d.Controls.Add(box);
            }
            Note(d,"Click to finish dialogue",22,232,560,28,12);
            Note(d,"Click once to reveal the line. Click again to advance.",22,262,566,30);
            Action refresh=()=>{
                try{report.Text=File.Exists(ScriptFile)?Catalog.Load(ScriptFile).Summary():"Japanese is ready without a TSV. Import English.tsv for English.";}
                catch(Exception e){report.Text=e.Message;}
            };
            refresh();
            Btn(d,"Import TSV",22,298,132,()=>{
                using(var file=new OpenFileDialog{Filter="Translation or contribution|*.tsv"}){
                    if(file.ShowDialog(d)!=DialogResult.OK)return;
                    bool patch=File.ReadLines(file.FileName).FirstOrDefault()=="Key\tEnglish";
                    var c=Catalog.Load(patch?ScriptFile:file.FileName);
                    int n=patch?c.Merge(file.FileName):c.Rows.Count;
                    if(MessageBox.Show(d,"Apply "+n+" rows? The current TSV will be backed up.","Import",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                    c.Save(ScriptFile);refresh();
                    if(lists[0].SelectedIndex==0)lists[0].SelectedIndex=1;
                }
            });
            Btn(d,"Template",163,298,111,()=>{
                if(File.Exists(ScriptFile)){MessageBox.Show(d,"English.tsv already exists. Your edits were kept.");return;}
                var c=Catalog.Extract(Directory.Exists(store.Play)?store.Play:source.Text);
                string dest=ScriptFile;c.Save(dest);refresh();
                MessageBox.Show(d,c.Rows.Count+" unique entries written to "+dest);
            });
            Btn(d,"Open folder",283,298,137,()=>Open(store.Root));
            Btn(d,"Refresh",429,298,154,refresh);
            Note(d,"Edit Data / English.tsv, then reopen the game. Set Source to Reviewed after checking a line. Imported files are saved immediately.",22,350,566,55);
            Note(d,"F7  Switch language    PgUp / PgDn  History    End  Live",22,408,570,44);
            Btn(d,"Save settings",392,463,191,()=>{
                Storage.Write(PrefFile,Encoding.UTF8.GetBytes(String.Join(",",lists.Select((b,i)=>Choices[i][b.SelectedIndex].ToString()))+",v3"));
                d.Close();
            },true);
            d.ShowDialog(this);
        }
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData){
        if(!busy && (keyData==Keys.F5 || keyData==Keys.F6)){
            try{
                if(keyData==Keys.F5)
                    Job(()=>Storage.Write(QuickFile,Encoding.UTF8.GetBytes(store.Backup())),"Saving…","Quick backup of on-disk saves complete.");
                else if(!File.Exists(QuickFile))MessageBox.Show(this,"Use F5 in the launcher to back up your game saves first.");
                else if(MessageBox.Show(this,"Restore the last F5 backup? Current saves will be backed up first.","Quick restore",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes)
                    Job(()=>store.Restore(File.ReadAllText(QuickFile)),"Restoring…","Quick backup restored. Load the slot in game.");
            }catch(Exception ex){Error(ex);}
            return true;
        }
        return base.ProcessCmdKey(ref msg,keyData);
    }
}
