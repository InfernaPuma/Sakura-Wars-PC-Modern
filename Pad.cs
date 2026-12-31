using System;
using System.Windows.Forms;
using System.Linq;
using System.Runtime.InteropServices;
internal partial class Launcher {
    [StructLayout(LayoutKind.Sequential)]
    struct State { public uint packet; public ushort buttons; public byte lt,rt; public short lx,ly,rx,ry; }
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("xinput1_4.dll")]
    static extern uint XInputGetState(uint index,out State state);
    void StartPad(){
        if(Environment.OSVersion.Platform!=PlatformID.Win32NT)return;
        var timer=new Timer{Interval=55};int prior=0;
        timer.Tick+=(sender,e)=>{
            if(busy||Form.ActiveForm!=this||!Enabled)return;
            try{
                State pad=new State();uint i=0;
                while(i<4 && XInputGetState(i,out pad)!=0)i++;
                if(i==4){prior=0;timer.Interval=1100;return;}
                timer.Interval=55;
                int down=pad.buttons|(pad.ly>19000?1:pad.ly< -19000?2:0)|(pad.lx>19000?8:pad.lx< -19000?4:0);
                int pressed=down&~prior;prior=down;
                if(pressed!=0)PadInput(pressed);
            }catch(DllNotFoundException){timer.Stop();}catch(EntryPointNotFoundException){timer.Stop();}
            catch(Exception ex){timer.Stop();Error(ex);}
        };
        FormClosed+=(s,e)=>timer.Dispose();timer.Start();
    }
    void PadInput(int pressed){
        if((pressed&0x300)!=0){
            Navigate((nav.Count+tabs.SelectedIndex+((pressed&256)!=0?-1:1))%nav.Count);
            tabs.SelectedTab.SelectNextControl(null,true,true,true,true);return;
        }
        if((pressed&8192)!=0){Navigate(0);play.Focus();return;}
        if((pressed&16)!=0){play.PerformClick();return;}
        var fields=tabs.SelectedTab.Controls.Cast<Control>().Concat(new Control[]{theme,play})
            .Where(c=>c.CanSelect && (c is Button||c is ComboBox)).ToList();
        int pos=fields.FindIndex(c=>c.Focused);
        if(fields.Count==0)return;
        if((pressed&3)!=0||pos<0){fields[pos<0?0:(pos+fields.Count+((pressed&1)!=0?-1:1))%fields.Count].Focus();return;}
        var box=fields[pos] as ComboBox;
        if((pressed&12)!=0){
            int n=(pressed&4)!=0?-1:1;
            if(tabs.SelectedIndex==5)Slide(n);
            else if(box!=null&&box.Items.Count>0)box.SelectedIndex=(box.SelectedIndex+n+box.Items.Count)%box.Items.Count;
        }
        if((pressed&4096)!=0){
            if(box!=null&&box.Items.Count>0)box.SelectedIndex=(box.SelectedIndex+1)%box.Items.Count;
            else if(fields[pos] is Button)((Button)fields[pos]).PerformClick();
        }
    }
}
