using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Runtime.Serialization.Json;
using System.Windows.Forms;
using static System.IO.Path;

public static class Updates {
    const string Repo="InfernaPuma/Sakura-Wars-PC-Modern";
    internal static readonly string[] Files={"LICENSE","README.txt","CREDITS.md","Engine/ADVcore.exe","SakuraModern.exe"};
    public class Asset {public string name{get;set;} public string digest{get;set;} public string browser_download_url{get;set;} }
    public class Release {public string tag_name{get;set;}public bool draft{get;set;}public bool prerelease{get;set;} public Asset[] assets{get;set;}}
    static void Fetch(string url,Stream dest,int limit){
        // This is the launcher's only network operation. Checks and installs run serially.
        var prior=ServicePointManager.SecurityProtocol;
        try{
            ServicePointManager.SecurityProtocol=SecurityProtocolType.SystemDefault;
            try{FetchOnce(url,dest,limit);}
            catch(WebException ex) when (ex.Status==WebExceptionStatus.SecureChannelFailure && dest.Position==0){
                ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
                FetchOnce(url,dest,limit);
            }
        }catch(WebException ex) when(ex.Status==WebExceptionStatus.SecureChannelFailure || ex.Status==WebExceptionStatus.TrustFailure){
            throw new IOException("Could not connect securely to GitHub. Check the Windows clock, Windows Update and your network or proxy. You can still play offline.",ex);
        }finally{ServicePointManager.SecurityProtocol=prior;}
    }
    static void FetchOnce(string url,Stream dest,int limit){
        var request=(HttpWebRequest)WebRequest.Create(url);
        request.UserAgent="SakuraModern/3.9";request.Timeout=15000;request.ReadWriteTimeout=20000;
        using(var response=request.GetResponse()){
            if(response.ResponseUri.Scheme!="https")throw new IOException("HTTPS required.");
            using(var input=response.GetResponseStream()){
                byte[] buffer=new byte[65536];int got;
                while((got=input.Read(buffer,0,buffer.Length))!=0){
                    limit-=got;if(limit<0)throw new IOException("Update too large.");
                    dest.Write(buffer,0,got);
                }
            }
        }
    }
    internal static Asset Select(Release r){
        if(r==null||r.draft||r.prerelease||r.assets==null||!Regex.IsMatch(r.tag_name??"",@"\Av\d+\.\d+\.\d+\z"))return null;
        Version version;
        if(!Version.TryParse(r.tag_name.Substring(1),out version)||version<new Version(3,9,0))return null;
        string name="SakuraModern-"+r.tag_name.Substring(1)+"-Portable-x64.zip";
        return r.assets.FirstOrDefault(a=>a!=null&&a.name==name&&a.browser_download_url=="https://github.com/"+Repo+"/releases/download/"+r.tag_name+"/"+name&&Regex.IsMatch(a.digest??"",@"\Asha256:[0-9a-f]{64}\z"));
    }
    internal static Asset Check(){
        using(var stream=new MemoryStream()){
            try{Fetch("https://api.github.com/repos/"+Repo+"/releases/latest",stream,1048576);}
            catch(WebException ex){var response=ex.Response as HttpWebResponse;if(response!=null&&response.StatusCode==HttpStatusCode.NotFound){response.Close();return null;}throw;}
            stream.Position=0;
            return Select((Release)new DataContractJsonSerializer(typeof(Release)).ReadObject(stream));
        }
    }
    internal static void Install(Asset a,string root){
        var file=Combine(root,"Download-"+Guid.NewGuid()+".zip");
        try{
            using(var output=new FileStream(file,FileMode.CreateNew))Fetch(a.browser_download_url,output,33554432);
            Apply(file,a.digest,root);
        }finally{if(File.Exists(file))File.Delete(file);}
    }
    internal static void Apply(string file,string digest,string root){
        Storage.Plain(root);Storage.Plain(Combine(root,"Engine"));
        if("sha256:"+Storage.Hash(file)!=digest)throw new IOException("Update checksum mismatch.");
        string stage=Combine(root,"Update-"+Guid.NewGuid()),old=stage+".previous";
        Directory.CreateDirectory(Combine(stage,"Engine"));
        try{
            using(var input=File.OpenRead(file))using(var zip=new ZipArchive(input,ZipArchiveMode.Read)){
                if(zip.Entries.Count!=Files.Length)throw new IOException("Unexpected package layout.");
                foreach(var name in Files){
                    var entry=zip.GetEntry("SakuraModern/"+name);
                    if(entry==null||entry.Length<=0||entry.Length>33554432)throw new IOException("Missing or invalid "+name);
                    Storage.Plain(Combine(root,name));
                    using(var src=entry.Open())using(var dst=new FileStream(Combine(stage,name),FileMode.CreateNew)){
                        byte[] bytes=new byte[32768];int n;
                        while((n=src.Read(bytes,0,bytes.Length))>0){
                            if(dst.Position+n>entry.Length)throw new IOException("Invalid file length.");
                            dst.Write(bytes,0,n);
                        }
                        if(dst.Length!=entry.Length)throw new IOException("Incomplete download.");
                    }
                }
            }
            Directory.CreateDirectory(Combine(old,"Engine"));
            var moved=new Stack<string>();var installed=new Stack<string>();
            try{
                foreach(string name in Files){
                    File.Move(Combine(root,name),Combine(old,name));moved.Push(name);
                    File.Move(Combine(stage,name),Combine(root,name));installed.Push(name);
                }
            }catch{
                foreach(var n in installed)File.Move(Combine(root,n),Combine(stage,n));
                foreach(var n in moved)File.Move(Combine(old,n),Combine(root,n));
                throw;
            }
        }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
    }
}
