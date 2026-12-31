using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.IO.Path;

internal sealed partial class Storage {
    // A pre-existing Data directory always belongs to this copy of the app.
    internal static bool HasLegacy(string old){
        return File.Exists(Combine(old,"launcher.txt"))||File.Exists(Combine(old,"Play","SAVE","INDEX.DAT"))||
            Directory.Exists(Combine(old,"Backups"));
    }
    static void CopyChecked(string from,string to){
        Plain(from);
        Directory.CreateDirectory(GetDirectoryName(to));
        File.Copy(from,to,false);
        File.SetAttributes(to,FileAttributes.Normal);
        if(Hash(from)!=Hash(to))throw new IOException("File changed while importing. "+from);
    }
    static void CopyProfile(string old,string stage,Action<int,int> report){
        Plain(old);
        var dest=new Storage(stage);
        string earlier=Combine(old,"Play");
        if(Directory.Exists(earlier)){
            Plain(earlier);
            string assets=earlier,marker=Combine(earlier,Origin);
            if(File.Exists(marker)){
                Plain(marker);
                assets=File.ReadAllText(marker);
                Local(assets);
            }
            if(Inventory(assets,dest.Play,report)!=DataId)
                throw new IOException("Earlier game data differs from the DVD. Your old files are unchanged.");
            var saves=Combine(earlier,"SAVE");
            if(Directory.Exists(saves))CopySave(saves,dest.Save);
            var shots=Combine(earlier,"shots");
            if(Directory.Exists(shots)){
                Plain(shots);
                foreach(var f in Directory.GetFiles(shots)){
                    string ext=GetExtension(f).ToLowerInvariant();
                    if(ext==".bmp"||ext==".png")CopyChecked(f,Combine(dest.Play,"shots",GetFileName(f)));
                }
            }
        }
        CopyPreferences(old,stage);
    }
    internal static void CopyPreferences(string old,string stage){
        foreach(var name in new[]{"launcher.txt","pre-beta4.txt"}){
            string input=Combine(old,name);
            if(File.Exists(input))CopyChecked(input,Combine(stage,name));
        }
        string backups=Combine(old,"Backups");
        if(!Directory.Exists(backups))return;
        Plain(backups);
        foreach(var folder in Directory.GetDirectories(backups)){
            Plain(folder);
            string id=GetFileName(folder);
            if(id.StartsWith("."))continue;
            string checks=Combine(folder,"checks.txt");
            if(!File.Exists(checks))continue;
            Plain(checks);
            string output=Combine(stage,"Backups",id);
            if(CopySave(Combine(folder,"SAVE"),Combine(output,"SAVE"))!=File.ReadAllText(checks))
                throw new IOException("Backup verification failed for "+id+". The previous profile is untouched.");
            CopyChecked(checks,Combine(output,"checks.txt"));
        }
    }
    internal static void ImportLegacy(string old,string target,Action<int,int> report){
        if(Directory.Exists(target)||File.Exists(target))throw new IOException("This folder already contains data. Nothing was replaced.");
        string stage=target+".import-"+Guid.NewGuid().ToString("N");
        try{
            CopyProfile(old,stage,report);
            Directory.Move(stage,target);
        }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
    }
    internal static bool FirstRun(string old,string target){
        if(Directory.Exists(target)){Plain(target);return true;}
        if(!HasLegacy(old))return true;
        var choice=MessageBox.Show("Copy your previous PC Modern profile into this folder?\r\n\r\nYes copies game data, saves, verified backups, screenshots and settings. Allow 2 GiB plus room for backups. Your old files stay in place.\r\n\r\nNo starts fresh here. Cancel closes the launcher.",
            "Bring your progress with you",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
        if(choice!=DialogResult.Yes)return choice==DialogResult.No;
        using(var dialog=new Form{Text="Copying your PC Modern profile",StartPosition=FormStartPosition.CenterScreen,ClientSize=new Size(490,112),
            ControlBox=false,FormBorderStyle=FormBorderStyle.FixedDialog,BackColor=Color.FromArgb(253,249,244),Font=new Font("Segoe UI",10)}){
            var label=new Label{Bounds=new Rectangle(20,18,450,38),Text="Checking your previous profile…"};
            var bar=new ProgressBar{Bounds=new Rectangle(20,62,450,16)};
            dialog.Controls.Add(label);dialog.Controls.Add(bar);
            bool complete=false;
            dialog.FormClosing+=(s,e)=>e.Cancel=!complete;
            dialog.Shown+=async (s,e)=>{
                try{
                    await Task.Run(()=>ImportLegacy(old,target,(i,n)=>dialog.Invoke((Action)(()=>{
                        label.Text=i==n?"Checking saves and backups…":String.Format("Copying game data   {0:N0} / {1:N0}",i,n);
                        bar.Value=95*i/n;
                    }))));
                    complete=true;dialog.DialogResult=DialogResult.OK;
                }catch(Exception error){
                    MessageBox.Show(dialog,error.Message+"\r\n\r\nYour old profile is unchanged. Close other launchers and retry, or choose No to start fresh.","Import stopped");
                    complete=true;dialog.DialogResult=DialogResult.Cancel;
                }
            };
            return dialog.ShowDialog()==DialogResult.OK;
        }
    }
}
