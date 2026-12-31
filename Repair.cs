using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using static System.IO.Path;

internal sealed partial class Storage {
    internal void Repair(string source,Action<int,int> report){
        Local(source); Local(Play);
        if(GetFullPath(source).TrimEnd(DirectorySeparatorChar).Equals(GetFullPath(Play),StringComparison.OrdinalIgnoreCase))
            throw new IOException("Select a separate original installation.");
        if(new DriveInfo(GetPathRoot(Root)).AvailableFreeSpace<2147483648L)
            throw new IOException("Allow 2 GiB for the verified replacement.");
        string stage=Combine(Root,"Repair-"+Guid.NewGuid().ToString("N"));
        try{
            if(Inventory(source,stage,report)!=DataId)
                throw new IOException("The source did not match the Japanese DVD. Your game is unchanged.");
        }catch{
            if(Directory.Exists(stage))Directory.Delete(stage,true);
            throw;
        }
        SwapAssets(stage);
    }
    internal void SwapAssets(string stage){
        var names=new[]{"MACRO","MOVIE","SAKURA1","SAKURA2","SAKURA3"};
        string old=stage+".previous";
        var installed=new Stack<string>();
        var moved=new Stack<string>();
        Directory.CreateDirectory(old);
        try{
            foreach(string name in names){
                string active=Combine(Play,name);
                if(Directory.Exists(active)){
                    Plain(active);
                    Directory.Move(active,Combine(old,name));moved.Push(name);
                }
                Directory.Move(Combine(stage,name),active);installed.Push(name);
            }
        }catch{
            foreach(string name in installed)Directory.Move(Combine(Play,name),Combine(stage,name));
            foreach(string name in moved)Directory.Move(Combine(old,name),Combine(Play,name));
            throw;
        }
        Directory.Delete(stage);
        // Keep the old files for manual recovery, including any player mods.
    }
    internal string[] Shots(){
        var dir=Combine(Play,"shots");
        if(!Directory.Exists(dir))return new string[0];
        Plain(Play);Plain(dir);
        return Directory.GetFiles(dir).Where(p=>new[]{".bmp",".png"}.Contains(GetExtension(p).ToLowerInvariant()))
            .Where(p=>(File.GetAttributes(p)&FileAttributes.ReparsePoint)==0)
            .OrderByDescending(p=>File.GetLastWriteTimeUtc(p)).ToArray();
    }
    internal long Seconds(){
        string path=Combine(Root,"time.txt");long n;
        return File.Exists(path)&&long.TryParse(File.ReadAllText(path),out n)&&n>=0&&n<10000000000L?n:0;
    }
    internal void AddSeconds(long n){
        Write(Combine(Root,"time.txt"),System.Text.Encoding.ASCII.GetBytes((Seconds()+Math.Max(n,0)).ToString()));
    }
}
