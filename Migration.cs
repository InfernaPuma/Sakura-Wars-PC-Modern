using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using static System.IO.Path;

internal sealed partial class Storage {
    internal static bool Complete(string path){
        if(String.IsNullOrWhiteSpace(path)||path.StartsWith(@"\\"))return false;
        try{
            if(!IsPathRooted(path)||!File.Exists(Combine(path,"SAVE","INDEX.DAT")))return false;
            Plain(path);
            foreach(string sub in new[]{"MACRO","MOVIE","SAKURA1","SAKURA2","SAKURA3","SAVE"}){
                string dir=Combine(path,sub);
                Plain(dir);
                if(!Directory.Exists(dir))return false;
            }
            return true;
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}catch(NotSupportedException){}
        return false;
    }
    internal static string DetectGame(IEnumerable<string> candidates){
        return candidates.Distinct(StringComparer.OrdinalIgnoreCase).FirstOrDefault(Complete)??"";
    }
    internal void SnapshotProfile(){
        string current=Combine(Root,"launcher.txt"),previous=Combine(Root,"pre-beta4.txt");
        if(File.Exists(current)&&!File.Exists(previous)){
            Plain(current);
            File.Copy(current,previous,false);
        }
    }
}
