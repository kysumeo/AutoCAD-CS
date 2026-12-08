using CadDustLab;
using System.Text.Json;

static class SettingsChecks
{
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    static bool Mono(int c)=>((c>>16)&255)==((c>>8)&255)&&((c>>8)&255)==(c&255);
    static void Save(string name,Frame frame)=>File.WriteAllText("../../frame-settings-"+name+".json",JsonSerializer.Serialize(frame));

    public static void Run()
    {
        var scene=new Scene(File.ReadAllText("../../assets/scene.json"));
        var player=new Player(scene);var game=new Combat(scene,true);game.RestartRound(player);
        Check(game.Language==UiLanguage.English&&!game.TeamColorOutlines,"New game must be English and monochrome");
        Check(game.InterfaceSize==4&&Combat.InterfaceScale(5)==Combat.InterfaceScale(4),"Interface default/maximum must be 4");
        // Use the physical-input path: multi-digit input must accumulate across
        // frames, zero is a digit here, and apply/cancel must not leak into combat.
        var physical=new PhysicalInput();var held=new bool[256];double inputTime=100;
        physical.GainFocus(held,inputTime);physical.Capture(true);
        void Keys(params int[] keys)
        {
            foreach(int key in keys)
            {
                held[key]=true;physical.Sample(held,inputTime+=4);
                held[key]=false;physical.Sample(held,inputTime+=4);
            }
            game.Step(.001,player,new(Actions:physical.Read(inputTime).Actions));
        }
        Check(game.MouseSensitivity==10&&game.MouseScale==1,"Default mouse feel changed");
        foreach(int digit in new[]{3,1,2})
        {
            Keys(0x48,0x35);Check(game.Menu==Combat.LanguageMenu&&game.LanguageFromSettings,"H/5 did not open language");
            Keys(0x60+digit);
            Check(game.Menu==Combat.SettingsMenu&&game.Language==(digit==1?UiLanguage.Russian:digit==2?UiLanguage.English:UiLanguage.Chinese),"Language selection did not return to settings");
            Keys(0x35,27);Check(game.Menu==Combat.SettingsMenu,"Language cancellation did not return to H");Keys(0x48);
        }
        Keys(KeyActions.LanguageKey,0x32);Check(!game.MenuOpen,"L shortcut stopped closing after selection");
        Keys(0x48,0x36);Keys(0x62);Keys(0x65);
        Check(game.SensitivityEntry=="25"&&game.MouseSensitivity==10,"Two-digit entry applied early or lost a digit");
        Keys(13);Check(game.MouseSensitivity==25&&game.Menu==Combat.SettingsMenu&&Math.Abs(game.MouseScale-2.5)<1e-10,"Two-digit mouse setting not applied");
        Keys(0x36,0x31,0x30,0x30,0x39);Check(game.SensitivityEntry=="100","Input overflow changed numeric buffer");
        Keys(13);Check(game.MouseSensitivity==100,"Three-digit maximum rejected");
        Keys(0x36,0x30,13);Check(game.SensitivityError&&game.Menu==Combat.SensitivityMenu&&game.MouseSensitivity==100,"Zero escaped editor or was accepted");
        Keys(8,0x31,0x30,0x31,13);Check(game.SensitivityError&&game.MouseSensitivity==100,"Out-of-range value accepted");
        Keys(27);Check(game.Menu==Combat.SettingsMenu&&game.MouseSensitivity==100,"Cancel changed sensitivity");
        Keys(0x36,13);Check(game.SensitivityError,"Empty input accepted");
        Keys(0x32,0x35,8,0x30,13);Check(game.MouseSensitivity==20&&!game.SensitivityError,"Backspace did not edit a multi-digit value");
        game.RestartRound(player,true);Check(game.MouseSensitivity==20,"Round restart reset sensitivity");
        game.CloseMenu();var awp=Combat.Catalog.First(w=>w.Id=="awp");Check(game.Buy(awp),"Could not prepare scoped sensitivity check");
        game.ToggleScope();Check(Math.Abs(game.MouseScale-2*40d/90)<1e-10,"Sensitivity broke scope scaling");
        Keys(0x48,0x36,0x31,0x30,13,0x48);game.RestartRound(player,true);
        Check(game.MouseSensitivity==10&&!game.MenuOpen,"Could not restore default settings");
        var before=game.Snapshot();
        game.Handle(0x48);game.Handle(0x33);
        Check(game.TeamColorOutlines&&game.Menu==6,"H/3 must toggle colours and leave settings open");
        var after=game.Snapshot();
        Check(after.Round==before.Round&&after.Ammo==before.Ammo&&after.Money==before.Money&&after.Difficulty==before.Difficulty&&after.PlayerTeam==before.PlayerTeam,
            "Colour toggle changed gameplay state");
        for(int difficulty=0;difficulty<4;difficulty++)
        {
            if(game.Menu!=6)game.Handle(0x48);
            game.Handle(0x31);game.Handle(0x31+difficulty);
            Check(game.Difficulty==difficulty&&game.Menu==Combat.SettingsMenu&&game.TeamColorOutlines,"Difficulty choices 1-4 regressed");
        }
        // Settings remain usable after death and a manual restart retains preferences.
        game.CloseMenu();game.HurtPlayer(500,player);game.Handle(0x48);game.Handle(0x33);
        Check(game.Dead&&!game.TeamColorOutlines&&game.Menu==6,"Dead player cannot use settings");
        game.Handle(0x33);game.RestartRound(player,true);
        Check(game.TeamColorOutlines,"Restart reset outline preference");
        // Test the actual team menu, including bot balancing, rather than only a colour helper.
        foreach(var team in new[]{Team.CT,Team.T})
        {
            game.Step(.001,player,new(Actions:new[]{0x4d,team==Team.CT?0x32:0x31}));
            Check(game.PlayerTeam==team&&game.TeamColorOutlines&&game.Bots.Count(b=>!b.Enemy)==4&&game.Bots.Count(b=>b.Enemy)==5,"Team switch reset mode/balance");
            var live=game.Snapshot() with{Freeze=0,Notice=""};
            foreach(bool enabled in new[]{false,true})
            {
                var snapshot=live with{TeamColorOutlines=enabled};
                var score=scene.Render(0,player.Camera,snapshot with{Score=true});
                var plan=scene.Render(0,player.Camera,snapshot with{Dead=true,DeathCamera=false,SpectatorMode=2});
                foreach(bool isCt in new[]{false,true})
                {
                    int expected=enabled?(isCt==(team==Team.CT)?TeamColors.Ally:TeamColors.Enemy):DraftGeometry.White;
                    string heading=isCt?"COUNTER-TERRORISTS — CT":"TERRORISTS — T";
                    Check(score.Labels.Single(l=>l.Text==heading).Color==expected,"Score heading relative colour wrong");
                    foreach(var row in snapshot.Scores.Where(s=>s.IsCt==isCt))
                        Check(score.Labels.Single(l=>l.Text==row.Name).Color==expected,"Score row relative colour wrong");
                    foreach(var actor in snapshot.Actors.Where(a=>a.IsCt==isCt&&a.Fall==0))
                        Check(plan.Labels.Single(l=>l.Text==$"{(isCt?"CT":"T")}{actor.Id:00}").Color==expected,"Map label relative colour wrong");
                    if(enabled)Check(plan.Polygons.Any(p=>p.Points.Length==3&&p.Color==expected),"Map triangle colour missing");
                }
                if(!enabled)Check(score.Labels.All(l=>Mono(l.Color))&&plan.Labels.All(l=>Mono(l.Color)),"Colour leaked into default score/map");
                Save($"score-{team}-{enabled}",score);Save($"plan-{team}-{enabled}",plan);
            }
        }
        foreach(var language in new[]{UiLanguage.Russian,UiLanguage.English,UiLanguage.Chinese})
        {
            game.Handle(KeyActions.LanguageKey);game.Handle(language switch{UiLanguage.Russian=>0x31,UiLanguage.English=>0x32,_=>0x33});
            game.Handle(0x48);
            foreach(bool enabled in new[]{false,true})
            {
                if(game.TeamColorOutlines!=enabled)game.Handle(0x33);
                var frame=scene.Render(0,player.Camera,game.Snapshot());
                string title=language.Pick("НАСТРОЙКИ ИГРЫ","GAME SETTINGS","游戏设置");
                string state=enabled?language.Pick("ВКЛ.","ON","开"):language.Pick("ВЫКЛ.","OFF","关");
                Check(frame.Labels.Any(l=>l.Text==title)&&frame.Labels.Any(l=>l.Text.StartsWith("3  ")&&l.Text.EndsWith(state)),"Settings translation/state missing");
                var countdown=frame.Labels.Single(l=>l.Text.StartsWith(language.Pick("ПОДГОТОВКА:","WARMUP:","回合准备：")));
                Check(countdown.Position.Y+countdown.Height < -145&&countdown.Position.Y > -303,"Countdown overlaps settings");
                Save($"menu-{language}-{enabled}",frame);
            }
            game.Handle(27);Check(!game.MenuOpen,"Escape did not close settings");
        }
        // The menu must consume held fire even after the freeze period expires.
        for(int i=0;i<155;i++)game.Step(.02,player,new());
        int shots=game.Shots;game.Step(.02,player,new(Fire:true,Actions:new[]{0x48,0x33}));
        Check(game.Shots==shots&&game.Menu==6,"Colour selection leaked held fire");

        // Vary count through the public API and the actual H menu. Include the
        // player in parity, reserve a distinct player spawn, and retain preferences.
        bool extraCt=false,extraT=false;
        foreach(var team in new[]{Team.T,Team.CT})
        for(int count=1;count<=game.MaxBots;count++)
        {
            game.ChangeTeam(team,player);game.SetBotCount(count,player);game.CloseMenu();
            Check(game.Bots.Count==count,"Bot count was not applied");
            int ct=game.Bots.Count(b=>b.IsCt)+(team==Team.CT?1:0),t=count+1-ct;
            Check(Math.Abs(ct-t)<=1,"Auto-balance ignored player/parity");
            if(count%2==0){extraCt|=ct>t;extraT|=t>ct;}
            Check(game.Bots.All(b=>b.Enemy==(b.IsCt!=(team==Team.CT))),"Wrong relative team");
            Check(game.Bots.Select(b=>b.Home).Distinct().Count()==count&&game.Bots.All(b=>(b.Eye-player.Eye).Length>25),"Overlapping spawn");
            var scoreFrame=scene.Render(0,player.Camera,game.Snapshot() with{Score=true,Freeze=0});
            Check(scoreFrame.Labels.All(l=>l.Position.Y>=-400&&l.Position.Y+l.Height<=430),"Large roster escaped score panel");
        }
        Check(extraCt&&extraT,"Odd roster always gives extra slot to one team");
        game.SetBotCount(7,player);game.CloseMenu();int initialRound=game.RoundNumber;
        game.Step(.001,player,new(Actions:new[]{0x48,0x32,0x31,0x33}));
        Check(game.Bots.Count==6&&game.RoundNumber==initialRound+1,"H count apply did not restart with selected count");
        game.Handle(0x48);game.Handle(0x32);game.Handle(0x32);game.Handle(27);game.Handle(27);
        Check(game.Bots.Count==6&&!game.MenuOpen,"Cancel applied pending count");
        foreach(var language in new[]{UiLanguage.Russian,UiLanguage.English,UiLanguage.Chinese})
        foreach(int size in new[]{1,2,3,4})
        {
            game.Handle(KeyActions.LanguageKey);game.Handle(language switch{UiLanguage.Russian=>0x31,UiLanguage.English=>0x32,_=>0x33});
            game.Handle(0x48);game.Handle(0x34);game.Handle(0x30+size);
            Check(game.InterfaceSize==size&&game.Menu==Combat.InterfaceMenu,"Size selection failed");
            game.Handle(0x35);Check(game.InterfaceSize==size,"Removed interface size 5 was accepted");
            var score=scene.Render(0,player.Camera,game.Snapshot() with{Menu=-1,Score=true,Freeze=0,TeamColorOutlines=true});
            string legend=language.Pick("Синий — союзник, красный — враг","Blue — teammate, red — enemy","蓝色 — 队友，红色 — 敌人");
            Check(score.Labels.Count(l=>l.Text==legend)==1,"Score title covered by duplicate colour legend");
            var plan=scene.Render(0,player.Camera,game.Snapshot() with{Menu=-1,Dead=true,DeathCamera=false,SpectatorMode=2,Freeze=0});
            string planTitle=language.Pick("ПЛАН DUST 2 | НАБЛЮДЕНИЕ","DUST 2 MAP | SPECTATING","DUST 2 地图 | 观战");
            Check(Math.Abs(plan.Labels.Single(l=>l.Text==planTitle).Height-24*Combat.InterfaceScale(size))<1e-8,"Plan annotation ignored interface size");
            foreach(int menu in new[]{-1,0,4,6,7,8,9,10,11,12})
            {
                var frame=scene.Render(0,player.Camera,game.Snapshot() with{Menu=menu,Freeze=2.5,Notice=""});
                Check(frame.Labels.All(l=>l.Height>0&&l.Position.X>=-800&&l.Position.Y>=-450&&l.Position.Y+l.Height<450),"UI scale clipped vertical text");
                Check(frame.Strokes.SelectMany(s=>s.Points).All(p=>Math.Abs(p.X)<=800&&Math.Abs(p.Y)<=450),"UI table escaped screen");
                if(menu==6)Save($"scale-{language}-{size}",frame);
                if(menu==12&&size==4)Save($"sensitivity-{language}",frame);
            }
            game.CloseMenu();
        }
        game.SetBotCount(9,player);
        // Every baked pose: same geometry and black masks, only stroke colours change.
        var eye=new V(0,-200,64);var right=new V(1,0,0);
        foreach(bool isCt in new[]{false,true})
        for(int pose=0;pose<12;pose++)
        for(int direction=0;direction<8;direction++)
        {
            var actor=new ActorView(1,new V(0,0,64),isCt,pose==0||pose>=9?0:((pose-1)%4)*.25,pose>=9?(pose-9+.1)/3:0,false)
            {Speed=pose is >=1 and <=4?130:pose is >=5 and <=8?220:0,Heading=direction*Math.PI/4};
            var mono=ActorSlides.Draw(actor,eye,right).ToArray();
            Check(mono.Any(p=>p.Color==DraftGeometry.Black)&&mono.Any(p=>p.Color!=DraftGeometry.Black),"Fixture has no masks/strokes");
            Check(mono.All(p=>p.Color is DraftGeometry.Black or DraftGeometry.White or 0xbcbcbc),"Body hatch was retained instead of contours only");
            foreach(int tint in new[]{TeamColors.Ally,TeamColors.Enemy})
            {
                var colored=ActorSlides.Draw(actor,eye,right,tint).ToArray();
                Check(mono.Length==colored.Length,"Outline mode changed geometry count");
                for(int i=0;i<mono.Length;i++)
                {
                    Check(mono[i].Points.SequenceEqual(colored[i].Points),"Outline mode changed geometry");
                    Check(colored[i].Color==(mono[i].Color==DraftGeometry.Black?DraftGeometry.Black:tint),"Mask tinted or stroke not coloured");
                }
            }
        }
        // Side-by-side render fixtures exercise scene/BSP integration in both player teams.
        var previewPlayer=new Player(scene);
        var forward=(scene.Position(100)-previewPlayer.Eye).Unit;
        var sideways=new V(forward.Y,-forward.X,0).Unit;
        var near=scene.GroundNear(previewPlayer.Eye+forward*170);
        var actors=new[]{new ActorView(1,near+sideways*26,true,0,0,false),new ActorView(2,near-sideways*26,false,0,0,false)};
        var baseline=game.Snapshot() with{Actors=actors,Menu=-1,Freeze=0,Notice="",Dead=false,Language=UiLanguage.English};
        foreach(var team in new[]{Team.T,Team.CT})
        foreach(bool enabled in new[]{false,true})
        {
            var frame=scene.Render(0,previewPlayer.Camera,baseline with{PlayerTeam=team,TeamColorOutlines=enabled});VectorBatch.Build(frame);
            foreach(var actor in actors)
            {
                var parts=frame.Polygons.Where(p=>p.FaceId==-100-actor.Id).ToArray();
                Check(parts.Length>0,"Actor not visible in scene fixture");
                if(enabled)Check(parts.All(p=>p.Color==DraftGeometry.Black||p.Color==TeamColors.For(actor.IsCt,team)),"Scene did not apply outline mode");
                else Check(parts.All(p=>Mono(p.Color)),"Scene leaked colour with mode off");
            }
            Save($"actors-{team}-{enabled}",frame);
        }
        Console.WriteLine("SETTINGS CHECKS PASSED: H language and numeric sensitivity (keypad, zero, two/three digits, editing, validation, cancel, scope); ru/en/zh; teams; 192 poses without body hatch; unchanged black masks; restart/death/input.");
    }
}
