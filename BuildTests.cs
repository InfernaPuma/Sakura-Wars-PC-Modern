using System;
using System.IO;
using static System.IO.Path;
class BuildTests {
    static void Require(bool ok){if(!ok)throw new Exception("Local build test failed.");}
    static void Reject(Action act){try{act();}catch(IOException){return;}throw new Exception("Invalid build accepted");}
    static void Main(string[] args){
        string work=args[0];
        if(Directory.Exists(work))throw new IOException("Choose a new test folder.");
        var src=LocalBuild.Read(args[1],LocalBuild.SourceHash);
        var py=LocalBuild.Read(args[2],LocalBuild.PythonHash);
        var corrupted=(byte[])src.Clone();corrupted[45]^=1;
        Reject(()=>LocalBuild.Stage(work,corrupted,py));
        Require(!Directory.Exists(work));
        var damaged=(byte[])py.Clone(); damaged[0]^=1;
        Reject(()=>LocalBuild.Stage(work,src,damaged));
        Require(!Directory.Exists(work));
        LocalBuild.Stage(work,src,py);
        foreach(var f in new[]{"apply.py","ModernDisplay.h","MenuEnglish.h","Reader.h","edits.json"})
            Require(File.Exists(Combine(work,"src","tools",f)));
        Require(File.Exists(Combine(work,"src","tools","direct.py")));
        Require(File.Exists(Combine(work,"py","python.exe")));
        Require(LocalBuild.Progress("[1/201] cl file.obj")==10);
        Require(LocalBuild.Progress("[201/201] link ADVcore.exe")==97);
        Require(LocalBuild.Progress("[2/0] invalid")==-1);
        var driver=new LocalBuild(work);
        Reject(()=>driver.Publish(new byte[88888]));
        Require(driver.Active()=="");
        Console.WriteLine("PASS pinned archives, modified input, staging, progress, invalid output and no prior engine");
        if(args.Length>3){
            // Separate fixture for storage testing only. Never executed.
            byte[] fixture=File.ReadAllBytes(args[3]);
            string path=driver.Publish(fixture);
            Require(driver.Active()==path);
            Reject(()=>driver.Publish(new byte[99999]));
            Require(driver.Active()==path);
            File.AppendAllText(path,"damage");
            Reject(()=>driver.Active());
            driver.Previous();
            Require(driver.Active()=="");
            Console.WriteLine("PASS activation, failed rebuild, changed output rejection and rollback");
        }
    }
}
