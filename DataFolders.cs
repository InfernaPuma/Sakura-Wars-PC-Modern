using System.IO;
using static System.IO.Path;

internal sealed partial class Storage {
    const string Origin="data-folder.txt";
    internal string CheckFolders(){
        Local(Play);
        foreach(var name in new[]{"MACRO","MOVIE","SAKURA1","SAKURA2","SAKURA3"})Plain(Combine(Play,name));
        if(Directory.Exists(Combine(Play,"shots")))Plain(Combine(Play,"shots"));
        return Play;
    }
}
