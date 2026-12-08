using CadDustLab;

static class FocusChecks
{
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    internal static void Run()
    {
        var focus=new InputFocus();var physical=new PhysicalInput();var keys=new bool[256];double now=1000;
        bool Ready(bool foreground=true,bool documentFrame=true,bool suspended=false,bool shortcut=false)
            =>focus.CanCapture(foreground,documentFrame,suspended,physical.FocusReady,shortcut);
        void Capture()
        {
            Check(Ready()&&physical.Capture(true),"Capture before physical focus was ready");focus.CaptureSucceeded();
        }
        physical.GainFocus(keys,now);
        Check(!Ready(),"Startup stole input without F6/CS16START");
        focus.Release(interrupted:true);Check(!Ready(),"Switching windows started a never-started game");
        focus.RequestStart();Capture();
        foreach(int key in new[]{0x57,1,27})
        {
            keys[key]=true;physical.Sample(keys,now+=4);
        }
        physical.Read(now); // Drain the original playing actions.
        for(int cycle=0;cycle<100;cycle++)
        {
            // The UI can observe Alt before the input thread sees focus loss.
            focus.Release(interrupted:true);physical.Capture(false);
            Check(focus.Pending&&focus.Automatic&&!Ready(shortcut:true),"Alt/Win held during automatic return");
            physical.LoseFocus();
            Check(!physical.Capture(true)&&!Ready(),"Capture raced ahead of focus priming");
            Check(!Ready(foreground:false),"Game captured another application");
            focus.Release(interrupted:true);Check(focus.Pending,"Repeated focus-loss notifications forgot return intent");
            // Releases outside AutoCAD never reached the old event stream.
            Array.Clear(keys,0,keys.Length);physical.GainFocus(keys,now+=16);
            Check(!Ready(documentFrame:false),"Automatic return stole input from an owned window");
            Check(!Ready(suspended:true),"Automatic return captured a modal dialog");
            Capture();
            var clean=physical.Read(now);
            Check(!clean.Held.Any(x=>x)&&!clean.FireTap&&clean.Actions.Length==0,"Old movement/fire/Esc replayed on return");
            keys[0x42]=true;physical.Sample(keys,now+=4);keys[0x42]=false;physical.Sample(keys,now+=4);
            Check(physical.Read(now).Actions.SequenceEqual(new[]{0x42}),"Focus priming disabled actions after capture");
            keys[0x57]=true;keys[1]=true;physical.Sample(keys,now+=4);
            var live=physical.Read(now);Check(live.Held[0x57]&&live.Held[1],"Fresh movement/fire lost after focus return");
        }
        // A key still physically held on return must be released before use.
        focus.Release(interrupted:true);physical.LoseFocus();keys[27]=keys[0x75]=true;
        physical.GainFocus(keys,now+=16);Capture();
        var held=physical.Read(now);
        Check(!held.Held[0x57]&&!held.Held[1]&&!held.Held[27]&&!held.Held[0x75]&&!held.FireTap&&held.Actions.Length==0,"Held keys activated on return");
        Array.Clear(keys,0,keys.Length);physical.Sample(keys,now+=4);
        keys[27]=true;physical.Sample(keys,now+=4);
        Check(physical.Read(now).Actions.Contains(27),"Esc did not rearm after a release");
        // Every explicit pause cancels automatic return, including a pending one.
        foreach(string reason in new[]{"F6","escape","held Escape","paused","dialog opened","stopped"})
        {
            focus.Release(interrupted:false);physical.Capture(false);
            physical.LoseFocus();focus.Release(interrupted:true);
            Array.Clear(keys,0,keys.Length);physical.GainFocus(keys,now+=16);
            Check(!Ready(),reason+" resumed after switching windows");
            focus.RequestStart();Capture();focus.Release(interrupted:true);
            focus.Release(interrupted:false);Check(!Ready(),reason+" did not cancel pending return");
        }
        // Explicit command start remains pending until sampling catches up.
        physical.LoseFocus();focus.RequestStart();Check(!Ready(),"Command captured before sampler readiness");
        physical.GainFocus(keys,now+=16);
        Check(Ready(documentFrame:false),"Explicit command from floating AutoCAD UI was rejected");
        Capture();
        focus.Release(interrupted:false);physical.Capture(false);
        keys[0x75]=true;physical.Sample(keys,now+=4);
        Check(physical.Read(now).Actions.SequenceEqual(new[]{0x75}),"F6 did not start from a manual pause");
        Console.WriteLine("FOCUS CHECKS PASSED: 100 Alt+Tab cycles, startup/manual pauses, sampler readiness, held/released keys, modal/owned-window guards, explicit command start.");
    }
}
