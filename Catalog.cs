using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using static System.IO.Path;

internal sealed class Catalog {
    internal const string Header="ID\tJapanese\tEnglish\tSource";
    internal readonly List<string[]> Rows=new List<string[]>();
    readonly HashSet<string> keys=new HashSet<string>(StringComparer.Ordinal);
    static readonly Encoding Utf=new UTF8Encoding(false,true);
    static IEnumerable<string[]> Read(string file,string header){
        Storage.Plain(file);
        if(new FileInfo(file).Length>16000000)throw new IOException("Translation file exceeds 16 MB.");
        string[] lines=File.ReadAllLines(file,Utf);
        if(lines.Length<2 || lines.Length>60001 || lines[0]!=header)
            throw new IOException("Expected a UTF-8 TSV with header "+header);
        for(int i=1;i<lines.Length;i++){
            string[] r=lines[i].Split('\t');
            if(r.Length!=header.Split('\t').Length || r.Any(x=>x.Any(Char.IsControl)))
                throw new IOException("Invalid tab or control character on line "+(i+1));
            yield return r;
        }
    }
    internal static Catalog Load(string file){
        var c=new Catalog();var ids=new HashSet<int>();
        foreach(var r in Read(file,Header)){
            int id;
            if(!Int32.TryParse(r[0],out id)||id<1||!ids.Add(id)||!c.keys.Add(r[1])||
                String.IsNullOrWhiteSpace(r[1])||r[1].Length>512||r[2].Length>512||r[3].Length>80)
                throw new IOException("Duplicate or invalid translation at row "+(c.Rows.Count+2));
            c.Rows.Add(r);
        }
        return c;
    }
    static int Big(byte[] data,int p){
        if(p<0||p+1>=data.Length)throw new IOException("Incomplete message table.");
        return data[p]*256+data[p+1];
    }
    internal static Catalog Extract(string root){
        var c=new Catalog();
        string macro=Combine(root,"MACRO");Storage.Plain(macro);
        var sjis=Encoding.GetEncoding(932,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        foreach(string path in Directory.GetFiles(macro,"*TBL.BIN").OrderBy(x=>x,StringComparer.OrdinalIgnoreCase)){
            Storage.Plain(path);
            if(new FileInfo(path).Length>4194304)throw new IOException("Oversized message table.");
            var b=File.ReadAllBytes(path);int n=Big(b,0), start=4+2*n;
            if(n%2!=0||start>b.Length)throw new IOException("Invalid table in "+GetFileName(path));
            for(int p=4;p<start;p+=4){
                if(Big(b,p)==0)continue;
                int q=start+Big(b,p+2)*2;
                if(q>=b.Length)throw new IOException("Message beyond table.");
                int end=Array.IndexOf(b,(byte)0,q);
                if(end<=q||end-q>512)throw new IOException("Invalid message length.");
                string jp=sjis.GetString(b,q,end-q);
                if(jp.Any(Char.IsControl))throw new IOException("Control in dialogue.");
                if(c.keys.Add(jp))c.Rows.Add(new[]{(c.Rows.Count+1).ToString(),jp,"","Untranslated"});
            }
        }
        if(c.Rows.Count==0)throw new IOException("No MACRO message tables found.");
        return c;
    }
    internal string Summary(){
        int filled=Rows.Count(r=>!String.IsNullOrWhiteSpace(r[2]));
        int reviewed=Rows.Count(r=>r[3]=="Reviewed"&&!String.IsNullOrWhiteSpace(r[2]));
        int drafts=Rows.Count(r=>r[3].IndexOf("draft",StringComparison.OrdinalIgnoreCase)>=0);
        return String.Format("{0:N0} / {1:N0} with English    •    {2:N0} drafts    •    {3:N0} reviewed",filled,Rows.Count,drafts,reviewed);
    }
    internal static string Key(string jp){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Utf.GetBytes(jp))).Replace("-","").ToLowerInvariant();
    }
    internal int Merge(string patch){
        var map=Rows.ToDictionary(r=>Key(r[1]));
        var used=new HashSet<string>();int count=0;
        foreach(var r in Read(patch,"Key\tEnglish")){
            string[] row;
            if(!map.TryGetValue(r[0],out row)||!used.Add(r[0])||String.IsNullOrWhiteSpace(r[1])||r[1].Length>512)
                throw new IOException("Unknown, duplicate or invalid contribution at row "+(used.Count+1));
            if(row[2]!=r[1]){row[2]=r[1];row[3]="Community draft";count++;}
        }
        return count;
    }
    internal void Save(string file){
        string data=Header+"\n"+String.Join("\n",Rows.Select(r=>String.Join("\t",r)))+"\n";
        if(File.Exists(file)){Storage.Plain(file);File.Copy(file,file+"."+Guid.NewGuid().ToString("N")+".bak");}
        Storage.Write(file,Utf.GetBytes("\uFEFF"+data));
    }
    internal static void Prepare(string dir,string file,int[] cfg){
        Storage.Plain(dir);
        Storage.Plain(Combine(dir,"MACRO"));
        if(cfg[0]==0){
            // Japanese-only sessions must not depend on translation files or stale builds.
            Storage.Write(Combine(dir,"Story.cfg"),new byte[]{83,87,51,0,(byte)cfg[1],(byte)cfg[2]});
            return;
        }
        if(!File.Exists(file))throw new IOException("Import English.tsv under Dialogue or choose Japanese.");
        Load(file).Compile(dir,cfg);
    }
    static void Word(byte[] b,int pos,int v){
        if(v<0 || v>65535)throw new IOException("Dialogue table exceeds its 16-bit offset limit. Shorten the edited translations.");
        b[pos]=(byte)(v>>8);b[pos+1]=(byte)v;
    }
    static byte[] Translate(byte[] src,Dictionary<string,string> translations){
        int words=Big(src,0),tail=2*Big(src,2),index=words*2;
        if(words<2 || (words&1)!=0 || tail<index || tail>src.Length || Big(src,index)!=0)
            throw new IOException("Invalid MACRO table header.");
        var sjis=Encoding.GetEncoding(932,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var header=new byte[index];Array.Copy(src,header,index);
        using(var dst=new MemoryStream()){
            dst.Write(header,0,index);
            int expected=index;
            for(int pos=4;pos<index;pos+=4){
                int record=words*2+2*Big(src,pos+2);
                if(record!=expected || record+6>tail || Big(src,pos)==0)throw new IOException("Unexpected MACRO record.");
                int stop=Array.IndexOf(src,(byte)0,record+4,tail-record-4);
                if(stop<=record+4 || stop+1>=tail || src[stop+1]!=0)throw new IOException("Bad MACRO string terminator.");
                expected=stop+2;
                string jp=sjis.GetString(src,record+4,stop-record-4),en;
                Word(header,pos+2,(int)dst.Position/2-words);
                dst.Write(src,record,4);
                if(translations.TryGetValue(jp,out en) && !String.IsNullOrWhiteSpace(en)){
                    // Tag UTF-8 so untranslated lines still follow the original CP932 path.
                    dst.WriteByte(1);dst.WriteByte(69);
                    byte[] bytes=Utf.GetBytes(en.Trim());
                    dst.Write(bytes,0,bytes.Length);
                }else dst.Write(src,record+4,stop-record-4);
                dst.WriteByte(0);dst.WriteByte(0);
                if((dst.Position&1)!=0)dst.WriteByte(0);
            }
            if(expected!=tail)throw new IOException("Unexpected timing data position.");
            Word(header,2,(int)dst.Position/2);
            dst.Write(src,tail,src.Length-tail);
            dst.Position=0;dst.Write(header,0,index);
            return dst.ToArray();
        }
    }
    internal void Compile(string dir,int[] cfg){
        Storage.Plain(dir);
        string original=Combine(dir,"MACRO"),english=Combine(dir,"MACRO_EN");
        string token=Guid.NewGuid().ToString("N");
        string stage=english+"."+token,old=english+".previous-"+token;
        Storage.Plain(original);
        var translations=Rows.ToDictionary(r=>r[1],r=>r[2],StringComparer.Ordinal);
        Directory.CreateDirectory(stage);
        int count=0;
        try{
            foreach(string path in Directory.GetFiles(original)){
                Storage.Plain(path);
                string name=GetFileName(path),target=Combine(stage,name);
                if(!name.EndsWith("TBL.BIN",StringComparison.OrdinalIgnoreCase)){
                    File.Copy(path,target);continue;
                }
                if(new FileInfo(path).Length>4194304)throw new IOException("Oversized message table.");
                File.WriteAllBytes(target,Translate(File.ReadAllBytes(path),translations));count++;
            }
            if(count==0)throw new IOException("No dialogue tables in MACRO.");
            byte[] settings={83,87,51,(byte)cfg[0],(byte)cfg[1],(byte)cfg[2]};
            bool previous=Directory.Exists(english);
            if(previous){
                Storage.Plain(english);
                if(Directory.GetDirectories(english).Length!=0 || Directory.GetFiles(english).Any(f=>!File.Exists(Combine(stage,GetFileName(f)))))
                    throw new IOException("Move extra files out of MACRO_EN before rebuilding.");
                foreach(var f in Directory.GetFiles(english))Storage.Plain(f);
                if(Directory.GetFiles(stage).All(f=>File.Exists(Combine(english,GetFileName(f))) &&
                    Storage.Hash(f)==Storage.Hash(Combine(english,GetFileName(f))))){
                    Storage.Write(Combine(dir,"Story.cfg"),settings);
                    return;
                }
                Directory.Move(english,old);
            }
            try{
                Directory.Move(stage,english);
                Storage.Write(Combine(dir,"Story.cfg"),settings);
            }catch{
                if(Directory.Exists(english))Directory.Move(english,stage);
                if(previous)Directory.Move(old,english);
                throw;
            }
            // Keep any prior differing set, including manual edits, for recovery.
        }finally{
            if(Directory.Exists(stage)){
                foreach(var f in Directory.GetFiles(stage))File.SetAttributes(f,FileAttributes.Normal);
                Directory.Delete(stage,true);
            }
        }
    }
}
