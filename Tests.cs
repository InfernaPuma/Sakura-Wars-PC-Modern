using System;
using System.IO;
using System.IO.Compression;
using static System.IO.Path;
class Tests{
    static void Require(bool check){if(!check)throw new Exception("Unexpected test result");}
    static void Reject(Action action){try{action();}catch(IOException){return;}throw new Exception("Invalid input accepted");}
    static void Main(){
        string root=Combine(GetTempPath(),"Sakura Test 桜 "+Guid.NewGuid());
        var s=new Storage(root);
        try{
            string profile=Combine(root,"launcher.txt");
            File.WriteAllText(profile,"scale=2");s.SnapshotProfile();
            Storage.Write(profile,new byte[]{1});s.SnapshotProfile();
            Require(File.ReadAllText(Combine(root,"pre-beta4.txt"))=="scale=2");
            var wrong=Combine(root,"ADVcore.exe");
            File.WriteAllBytes(wrong,new byte[1024]);
            Reject(()=>Storage.CheckEngineIdentity(wrong));
            Directory.CreateDirectory(s.Save);
            string f=Combine(s.Save,"INDEX.DAT");
            File.WriteAllText(f,"first");
            var a=s.Backup();
            string copy=Combine(root,"transfer");
            Directory.CreateDirectory(copy);
            Storage.CopyPreferences(root,copy);
            Require(File.ReadAllText(Combine(copy,"Backups",a,"SAVE","INDEX.DAT"))=="first");
            Require(File.ReadAllBytes(Combine(copy,"launcher.txt"))[0]==1);
            Reject(()=>Storage.ImportLegacy(root,copy,(i,n)=>{}));
            string broken=Combine(root,"failed-transfer");
            Reject(()=>Storage.ImportLegacy(root,broken,(i,n)=>{}));
            Require(!Directory.Exists(broken)&&File.ReadAllText(f)=="first");
            Console.WriteLine("PASS profile migration, existing destination and interrupted import");
            File.WriteAllText(f,"second");
            s.Restore(a);
            Require(File.ReadAllText(f)=="first"&&Directory.GetDirectories(s.Vault).Length==2);
            File.WriteAllText(Combine(s.Vault,a,"SAVE","INDEX.DAT"),"bad");
            Reject(()=>s.Restore(a));Require(File.ReadAllText(f)=="first");
            Reject(()=>s.Restore(".."));
            string extra=Combine(s.Save,"x.exe");File.WriteAllText(extra,"invalid");Reject(()=>s.Backup());File.Delete(extra);
            File.Delete(f);Reject(()=>s.Backup());
            Storage.Write(f,new byte[]{1});Storage.Write(f,new byte[]{2});Require(File.ReadAllBytes(f)[0]==2);
            Reject(()=>Storage.Inventory(s.Play,null,(i,n)=>{}));
            foreach(string d in new[]{"MACRO","MOVIE","SAKURA1","SAKURA2","SAKURA3"})Directory.CreateDirectory(Combine(s.Play,d));
            for(int i=0;i<7082;i++) File.WriteAllText(Combine(s.Play,new[]{"MACRO","MOVIE","SAKURA1","SAKURA2","SAKURA3"}[i%5],i+".BIN"),"fixture");
            File.WriteAllText(Combine(s.Play,"MACRO","ignore.exe"),"ignored");
            Require(Storage.DetectGame(new[]{root,Combine(root,"absent"),s.Play})==s.Play);
            Require(Storage.DetectGame(new[]{root})=="");
            Console.WriteLine("PASS preference snapshot, invalid engine rejection and game folder detection");
            int last=0;
            string dst=Combine(root,"copy");
            string hash=Storage.Inventory(s.Play,dst,(i,n)=>{Require(i>last&&n==7082);last=i;});
            Require(last==7082&&hash==Storage.Inventory(dst,null,(i,n)=>{}));
            Require(!File.Exists(Combine(dst,"MACRO","ignore.exe")));
            File.WriteAllText(Combine(dst,"MACRO","5.BIN"),"changed");
            Require(hash!=Storage.Inventory(dst,null,(i,n)=>{}));
            Console.WriteLine("PASS save backup, restore, corruption, unsafe input, atomic write, 7082-file copy, progress, filtering and changed data");
            s.AddSeconds(36);s.AddSeconds(24);Require(s.Seconds()==60);
            string shots=Combine(s.Play,"shots");Directory.CreateDirectory(shots);
            File.WriteAllText(Combine(shots,"shot0001.bmp"),"preview");
            File.WriteAllText(Combine(shots,"ignore.exe"),"invalid");
            Require(s.Shots().Length==1);
            string photo=s.Backup();
            Require(File.ReadAllText(Combine(s.Vault,photo,"preview.bmp"))=="preview");
            string failure=Combine(root,"rollback");
            Directory.CreateDirectory(Combine(failure,"MACRO"));
            Reject(()=>s.SwapAssets(failure));
            Require(File.Exists(Combine(s.Play,"MACRO","5.BIN")));
            s.SwapAssets(dst);
            Require(File.ReadAllText(Combine(s.Play,"MACRO","5.BIN"))=="changed");
            Require(File.ReadAllText(Combine(dst+".previous","MACRO","5.BIN"))=="fixture");
            Require(s.Shots().Length==1 && File.ReadAllBytes(f)[0]==2);
            Console.WriteLine("PASS repair swap, rollback, save retention, playtime and backup preview");
            string app=Combine(root,"app"),zip=Combine(root,"new.zip");
            Directory.CreateDirectory(Combine(app,"Engine"));
            Directory.CreateDirectory(Combine(app,"Data"));
            File.WriteAllText(Combine(app,"Data","launcher.txt"),"keep");
            using(var z=new ZipArchive(File.Create(zip),ZipArchiveMode.Create)){
                foreach(string name in Updates.Files){
                    File.WriteAllText(Combine(app,name),"prior");
                    using(var w=new StreamWriter(z.CreateEntry("SakuraModern/"+name).Open()))w.Write("next");
                }
            }
            var a1=new Updates.Asset{name="SakuraModern-3.9.0-Portable-x64.zip",digest="sha256:"+Storage.Hash(zip)};
            var r=new Updates.Release{tag_name="v3.9.0",assets=new[]{a1}};
            Require(Updates.Select(r)==null);
            a1.browser_download_url="https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/releases/download/v3.9.0/"+a1.name;
            Require(Updates.Select(r)==a1);
            using(var buf=new MemoryStream()){
                var json=new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(Updates.Release));
                json.WriteObject(buf,r);buf.Position=0;
                Require(Updates.Select((Updates.Release)json.ReadObject(buf)).name==a1.name);
            }
            r.prerelease=true;Require(Updates.Select(r)==null);
            Reject(()=>Updates.Apply(zip,"bad",app));
            Updates.Apply(zip,a1.digest,app);
            foreach(string name in Updates.Files)Require(File.ReadAllText(Combine(app,name))=="next");
            Require(File.ReadAllText(Combine(app,"Data","launcher.txt"))=="keep");
            using(var z=new ZipArchive(File.Open(zip,FileMode.Open),ZipArchiveMode.Update))z.CreateEntry("../Data/launcher.txt");
            Reject(()=>Updates.Apply(zip,"sha256:"+Storage.Hash(zip),app));
            Console.WriteLine("PASS update selection, checksum, replacement, Data preservation, unexpected ZIP entry rejection");
        }finally{Directory.Delete(root,true);}
    }
}
