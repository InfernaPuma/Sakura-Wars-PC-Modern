using System.Windows.Forms;
internal partial class Launcher {
    Updates.Asset pending;
    void CheckUpdates(){
        if(pending==null){
            Job(()=>pending=Updates.Check(),"Checking GitHub…","No compatible stable release found.",()=>{
                if(pending==null)return;
                status.Text=pending.name;update.Text="Apply update";
            });
        }else{
            string root=Application.StartupPath;
            Job(()=>Updates.Install(pending,root),"Downloading and verifying…","Update installed.",()=>{
                MessageBox.Show(this,"Reopen SakuraModern.exe to use the update. Your Data folder is unchanged.","Update complete");
                Close();
            });
        }
    }
}
