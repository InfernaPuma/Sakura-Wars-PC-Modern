using System;
using System.IO;
using System.Linq;
class CatalogTests {
    static void Assert(bool ok){if(!ok)throw new Exception("Catalog test failed");}
    static void Main(string[] args){
        var t=args[2];
        var raw=Catalog.Extract(args[0]);var c=Catalog.Load(args[1]);
        Console.WriteLine(c.Summary());
        string file=Path.Combine(t,"roundtrip.tsv");c.Save(file);
        Assert(Catalog.Load(file).Rows.Select(r=>String.Join("\t",r)).SequenceEqual(c.Rows.Select(r=>String.Join("\t",r))));
        var a=raw.Rows.Select(r=>r[1]).ToArray();
        var b=c.Rows.Select(r=>r[1]).ToArray();
        Console.WriteLine("Extracted "+a.Length+" entries. Unmatched "+a.Except(b).Count());
        Assert(a.SequenceEqual(b));
        string dir=Path.Combine(t,"tables-test");
        string source=Path.Combine(dir,"MACRO");Directory.CreateDirectory(source);
        foreach(string path in Directory.GetFiles(Path.Combine(args[0],"MACRO")))File.Copy(path,Path.Combine(source,Path.GetFileName(path)),true);
        string absent=Path.Combine(dir,"absent.tsv");
        Catalog.Prepare(dir,absent,new[]{0,0,1});
        Assert(!File.Exists(absent) && !File.Exists(Path.Combine(dir,"Japanese.tsv")));
        File.WriteAllText(file,"malformed");
        Catalog.Prepare(dir,file,new[]{0,0,1});
        Assert(File.ReadAllText(file)=="malformed");
        Catalog.Prepare(dir,args[1],new[]{2,0,2});
        Assert(File.ReadAllBytes(Path.Combine(dir,"Story.cfg"))[3]==2);
        Catalog.Prepare(dir,file,new[]{0,0,1});
        Console.WriteLine("PASS Japanese without a catalog, invalid English ignored, bilingual start");
        Assert(File.ReadAllBytes(Path.Combine(dir,"Story.cfg"))[3]==0);
        c.Compile(dir,new[]{1,0,2});
        string check=Path.Combine(dir,"MACRO_EN","0101TBL.BIN");
        byte[] before=File.ReadAllBytes(check);
        var huge=Catalog.Load(args[1]);
        foreach(var entry in huge.Rows)entry[2]=new string('Z',512);
        try{huge.Compile(dir,new[]{1,0,2});throw new Exception("Overflow accepted");}catch(IOException err){Assert(err.Message.Contains("16-bit"));}
        Assert(before.SequenceEqual(File.ReadAllBytes(check)));
        Console.WriteLine("PASS overflow rejection and prior English table preservation");
        var key=Catalog.Key(a[0]);
        File.WriteAllText(file,"Key\tEnglish\n"+key+"\tSample text\n");
        Assert(c.Merge(file)==1 && c.Rows[0][2]=="Sample text");
        File.AppendAllText(file,key+"\tSecond\n");
        try{c.Merge(file);throw new Exception("Duplicate accepted");}catch(IOException){}
        File.WriteAllText(file,"bad header\n");
        try{Catalog.Load(file);throw new Exception("Malformed accepted");}catch(IOException){}
        Console.WriteLine("PASS extraction, TSV round trip, catalog generation and keyed contributions");
    }
}
