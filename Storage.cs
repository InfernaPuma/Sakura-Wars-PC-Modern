using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using static System.IO.Path;

internal sealed partial class Storage {
    internal const string EngineId="4cdfbc773408035059a9a544aa1cfde05e82d16729b6999bc4783b95a50c1613";
    const string DataId="8b10eccf086863f9926210b13d71e685dd8ad99340977da0be2e1fdf6e0360ae";
    internal readonly string Root,Play,Save,Vault;
    internal Storage(string root){
        Root=root; Play=Combine(root,"Play"); Save=Combine(Play,"SAVE"); Vault=Combine(root,"Backups");
        Directory.CreateDirectory(root); Plain(root);
        Directory.CreateDirectory(Vault); Plain(Vault);
    }
    internal static void Plain(string p){
        if((File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)
            throw new IOException("Linked paths are unsupported. "+p);
    }
    internal static void Local(string p){
        if(String.IsNullOrEmpty(p)||!IsPathRooted(p)||p.StartsWith(@"\\")||
            new DriveInfo(GetPathRoot(p)).DriveType!=DriveType.Fixed)
            throw new IOException("Choose a folder on a local fixed drive.");
        for(string q=GetFullPath(p);q!=null;q=GetDirectoryName(q)) Plain(q);
    }
    static string Hex(byte[] b){return BitConverter.ToString(b).Replace("-","").ToLowerInvariant();}
    internal static string Hash(string p){
        Plain(p);
        using(var h=SHA256.Create())using(var f=File.OpenRead(p))return Hex(h.ComputeHash(f));
    }
    internal static void Engine(string p){
        Local(p);
        CheckEngineIdentity(p);
    }
    internal static void CheckEngineIdentity(string p){
        if(!String.Equals(GetFileName(p),"ADVcore.exe",StringComparison.OrdinalIgnoreCase)||Hash(p)!=EngineId)
            throw new IOException("Engine verification failed. Reinstall or extract the full portable package.");
    }
    internal static void Write(string p,byte[] data){
        string tmp=p+"."+Guid.NewGuid().ToString("N");
        try{
        File.WriteAllBytes(tmp,data);
        if(File.Exists(p)){Plain(p);File.Replace(tmp,p,null);}else File.Move(tmp,p);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    static IEnumerable<string> Walk(string dir){
        Plain(dir);
        foreach(string f in Directory.GetFileSystemEntries(dir)){
            Plain(f);
            if(Directory.Exists(f)){foreach(string child in Walk(f))yield return child;}
            else yield return f;
        }
    }
    // DVD cabinet checksums identify the layout. Engine identity uses SHA-256 separately.
    internal static string Inventory(string source,string dest,Action<int,int> report){
        var rows=new SortedDictionary<string,string>(StringComparer.Ordinal);
        var files=new[]{"MACRO","MOVIE","SAKURA1","SAKURA2","SAKURA3"}
            .SelectMany(d=>Walk(Combine(source,d))).Where(p=>Regex.IsMatch(p,@"\.(bin|bmp|dat|mpg|od|pri|spr|tab|wav)$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant)).ToArray();
        if(files.Length!=7082)throw new IOException("Expected 7,082 data files including MOVIE. Found "+files.Length+". Use an unmodified DVD installation or Play folder.");
        int i=0;
        using(var md=MD5.Create()){
            foreach(string f in files){
                string rel=f.Substring(source.TrimEnd(DirectorySeparatorChar).Length+1);
                string path=f;
                if(dest!=null){
                    path=Combine(dest,rel);Directory.CreateDirectory(GetDirectoryName(path));
                    using(var input=File.OpenRead(f))using(var output=new FileStream(path,FileMode.CreateNew))input.CopyTo(output);
                }
                using(var stream=File.OpenRead(path)){
                    string key=rel.Replace('/','\\').ToUpperInvariant();
                    rows.Add(key,key+"|"+stream.Length+"|"+Hex(md.ComputeHash(stream))+"\n");
                }
                if(++i%25==0||i==files.Length)report(i,files.Length);
            }
        }
        using(var sha=SHA256.Create())return Hex(sha.ComputeHash(Encoding.UTF8.GetBytes(String.Concat(rows.Values))));
    }
    internal void Prepare(string source,Action<int,int> report){
        bool fresh=!Directory.Exists(Play);
        Local(fresh?source:Play);
        if(fresh&&new DriveInfo(GetPathRoot(Root)).AvailableFreeSpace<2L*1024*1024*1024)
            throw new IOException("Free at least 2 GiB on your launcher drive before setup.");
        string stage=Combine(Root,"Import-"+Guid.NewGuid().ToString("N"));
        try{
            if(Inventory(fresh?source:CheckFolders(),fresh?stage:null,report)!=DataId)
                throw new IOException("Data verification failed. Use the Japanese PC DVD release.");
            if(fresh){
                CopySave(Combine(source,"SAVE"),Combine(stage,"SAVE"),true);
                Directory.Move(stage,Play);
            }
        }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
    }
    static string Digest(string dir,bool importing=false){
        Plain(dir);
        var rows=new SortedDictionary<string,string>(StringComparer.Ordinal);
        foreach(var f in Directory.GetFileSystemEntries(dir)){
            Plain(f);
            string n=GetFileName(f).ToUpperInvariant();
            if(!Regex.IsMatch(n,@"\A((INDEX|KEY|SYSTEM|ALBUM|MINIGAME)\.DAT|DATA[0-9]+\.SAV|PORT\.INI(\.ORIGINAL)?)\z")){
                if(importing)continue;
                throw new IOException("Unrecognized save entry. "+f);
            }
            if(new FileInfo(f).Length>32*1024*1024)throw new IOException("Oversized save file. "+f);
            rows.Add(n,Hash(f));
        }
        if(!rows.ContainsKey("INDEX.DAT"))throw new IOException("Missing SAVE/INDEX.DAT.");
        return String.Join("\n",rows.Select(k=>k.Key+" "+k.Value));
    }
    static string CopySave(string from,string to,bool importing=false){
        string before=Digest(from,importing);
        Directory.CreateDirectory(to);
        var inputs=Directory.GetFiles(from).ToDictionary(p=>GetFileName(p),StringComparer.OrdinalIgnoreCase);
        foreach(string row in before.Split(new char[] { '\n' })){
            string name=row.Split(new char[] { ' ' })[0];
            string input=inputs[name];
            File.Copy(input,Combine(to,name));
            File.SetAttributes(Combine(to,name),FileAttributes.Normal);
        }
        if(before!=Digest(to)||before!=Digest(from,importing))throw new IOException("Save changed during copy.");
        return before;
    }
    internal string Backup(){
        Plain(Play);Plain(Vault);
        string id=DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss")+" "+Guid.NewGuid().ToString("N").Substring(0,8);
        string temp=Combine(Vault,"."+id);
        string digest=CopySave(Save,Combine(temp,"SAVE"));
        File.WriteAllText(Combine(temp,"checks.txt"),digest);
        var image=Shots().FirstOrDefault();
        if(image!=null && new FileInfo(image).Length<=8388608)
            try{File.Copy(image,Combine(temp,"preview"+GetExtension(image).ToLowerInvariant()));}catch(IOException){}catch(UnauthorizedAccessException){}
        Directory.Move(temp,Combine(Vault,id));
        return id;
    }
    internal void Restore(string id){
        if(!Regex.IsMatch(id,@"\A[0-9-]{10} [0-9-]{8} [a-f0-9]{8}\z"))throw new IOException("Select a backup.");
        Plain(Play); Plain(Vault);
        string snap=Combine(Vault,id),pending=Combine(Root,"Restore-"+Guid.NewGuid()),old=pending+".previous";
        Plain(snap);Plain(Combine(snap,"checks.txt"));
        if(CopySave(Combine(snap,"SAVE"),pending)!=File.ReadAllText(Combine(snap,"checks.txt")))
            throw new IOException("Backup failed verification. Current saves are unchanged.");
        bool saved=Directory.Exists(Save);
        if(saved){Backup();Directory.Move(Save,old);}
        try{Directory.Move(pending,Save);}
        catch{if(saved)Directory.Move(old,Save);throw;}
        if(saved)Directory.Delete(old,true);
    }
}
