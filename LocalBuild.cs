using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Net;
using System.Linq;
using System.Security.Cryptography;
using static System.IO.Path;

// This driver runs only the reviewed, byte-identical source archive's build scripts.
internal sealed class LocalBuild {
    internal const string SourceName="SakuraModern-3.3.0-Source.zip";
    internal const string SourceHash="8f416d018c1a600b51c4a9efcdf89c51b8357ecdb16c4c6ae02180e335949dd7";
    internal const string Commit="81b377687aad90662a46c2159af06ce22369cfae";
    internal const string SourceUrl="https://codeload.github.com/InfernaPuma/Sakura-Wars-PC-Modern/zip/"+Commit;
    internal const string PythonName="python-3.13.17-embed-amd64.zip";
    internal const string PythonHash="9e35319bffedab8b36ad44d8f377cb4f1733bcec257a0b6d04d94f01486ddb38";
    internal const string Url="https://www.python.org/ftp/python/3.13.17/"+PythonName;
    readonly string root;
    internal LocalBuild(string dir){root=dir;}
    internal string Log {get{return Combine(root,"Build.log");}}
    static readonly string[] Edits={"apply.py","edits.json","ModernDisplay.h","MenuEnglish.h","Reader.h"};
    static byte[] Resource(string name){
        using(var src=typeof(LocalBuild).Assembly.GetManifestResourceStream("Modern."+name))
        using(var dst=new MemoryStream()){
            if(src==null)throw new IOException("Launcher is missing "+name);
            src.CopyTo(dst);return dst.ToArray();
        }
    }
    static readonly byte[] Recipe=Encoding.ASCII.GetBytes(SourceHash+String.Concat(Edits.Select(n=>Sum(Resource(n)))));
    internal static byte[] Download(string url,string hash){
        using(var output=new MemoryStream()){
            Updates.Fetch(url,output,16000000);
            byte[] bytes=output.ToArray();
            if(Sum(bytes)!=hash)throw new IOException("Build input checksum mismatch. No downloaded code was run. See README.txt.");
            return bytes;
        }
    }
    string Receipt {get{return Combine(root,"local-409.dat");}}
    internal string Products {get{return Combine(root,"Builds");}}
    internal static string Downloads {get{return Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");}}
    internal static string Suggested(string name,string root){
        return new[]{root,Downloads,AppDomain.CurrentDomain.BaseDirectory}.Select(d=>Combine(d,name)).FirstOrDefault(File.Exists)??"";
    }
    internal static string Sum(byte[] data){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
    }
    internal static byte[] Read(string file,string hash){
        Storage.Plain(file);
        using(var f=File.OpenRead(file)){
            if(f.Length>16000000)throw new IOException("Unexpected archive size.");
            var data=new byte[(int)f.Length];
            for(int i=0;i<data.Length;){
                int got=f.Read(data,i,data.Length-i);if(got==0)throw new EndOfStreamException();i+=got;
            }
            if(Sum(data)!=hash)throw new IOException("Archive verification failed. Use the unchanged "+(hash==SourceHash?SourceName:PythonName)+".");
            return data;
        }
    }
    static void Extract(byte[] data,string target,string prefix){
        string basePath=GetFullPath(target)+DirectorySeparatorChar;
        using(var zip=new ZipArchive(new MemoryStream(data,false),ZipArchiveMode.Read)){
            foreach(var e in zip.Entries){
                if(!e.FullName.StartsWith(prefix,StringComparison.Ordinal)||e.FullName.EndsWith("/"))continue;
                string relative=e.FullName.Substring(prefix.Length).Replace('/',DirectorySeparatorChar);
                string output=GetFullPath(Combine(target,relative));
                if(!output.StartsWith(basePath,StringComparison.OrdinalIgnoreCase)||relative.Contains(":"))throw new IOException("Unexpected archive path.");
                Directory.CreateDirectory(GetDirectoryName(output));
                using(var src=e.Open())using(var dst=new FileStream(output,FileMode.CreateNew,FileAccess.Write))src.CopyTo(dst);
            }
        }
    }
    internal static void Stage(string work,byte[] source,byte[] python){
        if(Sum(source)!=SourceHash||Sum(python)!=PythonHash)throw new IOException("Unexpected build input.");
        Extract(source,Combine(work,"src"),"Sakura-Wars-PC-Modern-"+Commit+"/Source/");
        foreach(var name in Edits)File.WriteAllBytes(Combine(work,"src","tools",name),Resource(name));
        Extract(python,Combine(work,"py"),"");
        File.WriteAllText(Combine(work,"py","python313._pth"),"python313.zip\r\n.\r\n..\\src\\tools\r\n",Encoding.ASCII);
        if(Directory.Exists(Combine(work,"src","build"))||Directory.GetFiles(work,"ADVcore.exe",SearchOption.AllDirectories).Length!=0)
            throw new IOException("Build must start without a previous engine.");
    }
    static string VSWhere {get{return Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Microsoft Visual Studio","Installer","vswhere.exe");}}
    static string Discover(string required){
        if(!File.Exists(VSWhere))return "";
        var info=new ProcessStartInfo(VSWhere,"-latest -products * -version \"[15.0,19.0)\" "+required+" -property installationPath -utf8"){
            WorkingDirectory=GetDirectoryName(VSWhere),UseShellExecute=false,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8,CreateNoWindow=true};
        using(var p=Process.Start(info)){
            string result=p.StandardOutput.ReadToEnd().Trim().TrimStart('\uFEFF');
            p.WaitForExit();return p.ExitCode==0&&Directory.Exists(result)?result:"";
        }
    }
    internal static string Compiler(){return Discover("-requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64");}
    internal static void InstallTools(){
        string winget=Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Microsoft","WindowsApps","winget.exe");
        if(!File.Exists(winget))throw new IOException("Windows Package Manager is unavailable. Install App Installer or use Microsoft's Build Tools installer. See README.txt.");
        var info=new ProcessStartInfo(winget,"install --exact --id Microsoft.VisualStudio.2022.BuildTools --source winget --interactive --override \"--wait --norestart --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended\""){
            UseShellExecute=false,WorkingDirectory=Environment.SystemDirectory,CreateNoWindow=false};
        using(var p=Process.Start(info)){
            p.WaitForExit();
            if(p.ExitCode!=0)throw new IOException("WinGet exited with "+p.ExitCode+". If Build Tools already exists, use Modify in Visual Studio Installer and select Desktop development with C++.");
        }
    }
    internal static int Progress(string line){
        var m=Regex.Match(line,@"^\[(\d{1,4})/(\d{1,4})\] ");
        if(!m.Success)return -1;
        int i=int.Parse(m.Groups[1].Value),n=int.Parse(m.Groups[2].Value);
        return n>0&&i>0&&i<=n?10+87*i/n:-1;
    }
    static void Run(string work,string args,Action<string> line){
        var info=new ProcessStartInfo(Combine(work,"py","python.exe"),"-I -B -u -X utf8 "+args){
            WorkingDirectory=Combine(work,"src"),RedirectStandardOutput=true,RedirectStandardError=true,
            StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8,UseShellExecute=false,CreateNoWindow=true};
        foreach(string key in new[]{"CL","_CL_","LINK","_LINK_","INCLUDE","LIB","LIBPATH","PYTHONPATH","PYTHONHOME","VSINSTALLDIR","VSCMD_VER"})
            info.EnvironmentVariables.Remove(key);
        info.EnvironmentVariables["PATH"]=Environment.SystemDirectory+";"+Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        using(var child=new Process{StartInfo=info}){
            Exception logging=null;var gate=new object();
            DataReceivedEventHandler read=(sender,e)=>{if(e.Data!=null)lock(gate){try{line(e.Data);}catch(Exception ex){logging=ex;}}};
            child.OutputDataReceived+=read;child.ErrorDataReceived+=read;
            child.Start();child.BeginOutputReadLine();child.BeginErrorReadLine();child.WaitForExit();
            if(logging!=null)throw logging;
            if(child.ExitCode!=0)throw new IOException("Build stopped (exit "+child.ExitCode+"). Open Build log for the compiler message.");
        }
    }
    internal static void Inspect(byte[] b){
        if(b.Length<65536||b.Length>32000000||b[0]!=77||b[1]!=90)throw new IOException("Invalid build output.");
        int i=BitConverter.ToInt32(b,60);
        if(i<64||i>b.Length-96||BitConverter.ToUInt32(b,i)!=0x4550||BitConverter.ToUInt16(b,i+4)!=0x14c||
           BitConverter.ToUInt16(b,i+24)!=267||BitConverter.ToUInt16(b,i+92)!=2)
            throw new IOException("Expected an x86 Windows GUI executable.");
        string a=Encoding.Unicode.GetString(b),c=Encoding.Unicode.GetString(b,1,b.Length-1);
        foreach(string opt in new[]{"-dir","-fullscreen","-dialogue-style","-font-choice","-font-bold","-edge","-pixel-filter","-aspect","-effect","-edge-aa","-buttons"}){
            if(!a.Contains(opt+"\0")&&!c.Contains(opt+"\0"))throw new IOException("Output lacks "+opt);
        }
    }
    internal string Active(){
        if(!File.Exists(Receipt))return "";
        if(new FileInfo(Receipt).Length>65536)throw new IOException("Invalid build record length.");
        Storage.Plain(Receipt);
        string id=Encoding.ASCII.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Receipt),Recipe,DataProtectionScope.CurrentUser));
        if(!Regex.IsMatch(id,@"\A[a-f0-9]{64}\z"))throw new IOException("Invalid local build record.");
        string path=Combine(Products,id,"ADVcore.exe");
        Storage.Plain(Products);Storage.Plain(GetDirectoryName(path));
        if(Storage.Hash(path)!=id)throw new IOException("Local engine changed. Rebuild or use the previous engine.");
        return path;
    }
    internal void Previous(){
        if(File.Exists(Receipt)){Storage.Plain(Receipt);File.Move(Receipt,Receipt+"."+Guid.NewGuid()+".bak");}
    }
    internal string Publish(byte[] exe){
        Inspect(exe);
        string id=Sum(exe),dir=Combine(Products,id),path=Combine(dir,"ADVcore.exe");
        Directory.CreateDirectory(Products);Storage.Plain(Products);
        Directory.CreateDirectory(dir);Storage.Plain(dir);
        if(File.Exists(path)&&Storage.Hash(path)!=id){
            Storage.Plain(path);
            File.Move(path,path+"."+Guid.NewGuid().ToString("N")+".invalid");
        }
        if(!File.Exists(path))Storage.Write(path,exe);
        if(Storage.Hash(path)!=id)throw new IOException("Stored engine failed verification.");
        var record=ProtectedData.Protect(Encoding.ASCII.GetBytes(id),Recipe,DataProtectionScope.CurrentUser);
        Storage.Write(Receipt,record);
        return path;
    }
    internal string Build(string archive,bool install,Action<int,string> report){
        Storage.Local(root);
        string work=Combine(root,"job-"+Guid.NewGuid().ToString("N").Substring(0,10));
        if(File.Exists(Log))Storage.Plain(Log);
        using(var log=new StreamWriter(Log,false,Encoding.UTF8){AutoFlush=true}){
            try{
                if(new DriveInfo(GetPathRoot(root)).AvailableFreeSpace<2L*1024*1024*1024)throw new IOException("Allow 2 GiB for the build.");
                report(1,archive==""?"Downloading verified source from GitHub…":"Verifying source archive…");
                if(archive!="")Storage.Local(archive);
                byte[] source=archive==""?Download(SourceUrl,SourceHash):Read(archive,SourceHash);
                log.WriteLine("Source SHA-256 "+SourceHash);
                string vs=Compiler();
                if(vs==""&&install){report(2,"Complete Microsoft setup, then return here.");InstallTools();vs=Compiler();}
                if(vs=="")throw new IOException("No C++ x86 compiler found. Install Build Tools and a Windows SDK. Restart if requested.");
                log.WriteLine("MSVC installation "+vs);
                report(4,"Checking the temporary Python runtime…");
                string py=Suggested(PythonName,root);
                if(py!="")Storage.Local(py);
                else report(5,"Downloading isolated Python from python.org…");
                byte[] runtime=py==""?Download(Url,PythonHash):Read(py,PythonHash);
                Directory.CreateDirectory(work);
                Stage(work,source,runtime);
                report(7,"Applying 4.0 graphics, text and input changes…");
                Run(work,"tools/apply.py .",log.WriteLine);
                report(8,"Configuring the x86 compiler and Windows SDK…");
                Action<string> line=s=>{
                    log.WriteLine(s);
                    int n=Progress(s);if(n>=0)report(n,s);
                };
                Run(work,"tools/configure.py --toolchain msvc --vs \""+vs+"\"",line);
                Run(work,"tools/direct.py",line);
                report(98,"Checking the linker map and engine…");
                int groups=0;
                Run(work,"tools/layout.py",s=>{
                    line(s);
                    if(Regex.IsMatch(s,@"^(constants|initialised data|zero data): [1-9][0-9]* globals,"))groups++;
                });
                if(groups!=3)throw new IOException("Cannot confirm all three data sections. Check Build log.");
                byte[] output=File.ReadAllBytes(Combine(work,"src","build","bin","ADVcore.exe"));
                log.WriteLine("Local output SHA-256 "+Sum(output));
                return Publish(output);
            }catch(Exception e){log.WriteLine(e.Message);throw;}
            finally{try{if(Directory.Exists(work))Directory.Delete(work,true);}catch(IOException){}catch(UnauthorizedAccessException){}}
        }
    }
}
