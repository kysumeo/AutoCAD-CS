using CadDustLab;
using System.Text.Json;

static class OptimizationChecks
{
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    internal static void Run()
    {
        var scene=new Scene(File.ReadAllText("../../assets/scene.json"));var player=new Player(scene);var game=new Combat(scene);
        foreach(var bot in game.Bots){bot.NextShot=1e9;bot.Health=1e9;}
        int moving=0;var previous=game.Bots.Select(b=>b.Eye).ToArray();
        for(int i=0;i<240;i++)
        {
            game.Step(.016,player,new());bool changed=false;
            for(int j=0;j<previous.Length;j++)
            {
                double delta=(game.Bots[j].Eye-previous[j]).Length;
                if(delta>.001)changed=true;
                Check(delta<7,"Bot teleported within a 16 ms simulation step");
                Check(scene.CanOccupy(game.Bots[j].Eye),"Bot movement entered solid");previous[j]=game.Bots[j].Eye;
            }
            if(changed)moving++;
        }
        Check(moving>210,$"Bot positions still advance at the decision rate: {moving}/240");
        var snapshot=game.Snapshot() with{Freeze=0,Notice="",Menu=-1,TeamColorOutlines=true};
        var retained=scene.Render(game.Time,player.Camera,snapshot);string saved=JsonSerializer.Serialize(retained);
        int samples=0;
        for(int i=0;i<72;i++)
        {
            var camera=new CameraPose(scene.Position(scene.RouteLength*(i%24)/24),i*Math.PI/12,Math.Sin(i)*.65);
            var forward=new V(Math.Sin(camera.Yaw),Math.Cos(camera.Yaw),0);var right=new V(forward.Y,-forward.X,0);
            var actors=Enumerable.Range(1,5).Select(id=>new ActorView(id,camera.Eye+forward*(id==1?-20:60+id*40)+right*(id-3)*80,id%2==0,i*.25,i%4==0?.8:0,false)
                {Heading=i*.3,Speed=180}).ToArray();
            var input=snapshot with{Actors=actors};
            scene.ActorCullingEnabled=false;var reference=scene.Render(i,camera,input);
            scene.ActorCullingEnabled=true;var culled=scene.Render(i,camera,input);
            Check(JsonSerializer.Serialize(reference)==JsonSerializer.Serialize(culled),$"Culling removed visible geometry at sample {i}");
            VectorBatch.Build(culled);samples++;
        }
        Check(JsonSerializer.Serialize(retained)==saved,"Scratch arena mutated a previously published frame");
        int traces=0;
        foreach(var position in scene.TerroristSpawns.Take(3).Concat(scene.CounterSpawns.Take(3)))
        for(int i=0;i<12;i++)
        {
            var from=scene.GroundNear(position);var direction=new V(Math.Sin(i*Math.PI/6),Math.Cos(i*Math.PI/6),i%3==0?-.5:.1).Unit;
            double hit=scene.Trace(from,from+direction*2048,out var normal);if(hit>=1)continue;
            Check(normal.Length>.99&&normal.Dot(direction)<.0001,"Trace returned an invalid hit surface normal");
            var point=from+direction*(2048*hit);var strokes=ImpactDrawing.Cross(new(point,0,false){Normal=normal}).ToArray();
            Check(strokes.Length==2&&strokes.All(s=>s.Points.Length==4&&s.Color==DraftGeometry.White),"Impact is not two monochrome strokes");
            foreach(var p in strokes.SelectMany(s=>s.Points))Check(Math.Abs((p-point).Dot(normal)-.15)<.001,"Impact left its wall plane");
            traces++;
        }
        Check(traces>30,"Not enough real wall impact fixtures");
        Console.WriteLine($"OPTIMIZATION CHECKS PASSED: {moving}/240 moving frames; {samples} exact culling comparisons; immutable published frames; {traces} surface crosses.");
    }
}
