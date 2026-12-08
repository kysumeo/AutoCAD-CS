using CadDustLab;
using System.Diagnostics;
using System.Text.Json;
internal static class Perf
{
    private static long? AllocatedBytes()
    {
#if NETFRAMEWORK
        return null;
#else
        return GC.GetAllocatedBytesForCurrentThread();
#endif
    }
    internal static void Run(Scene scene,string label)
    {
        var player=new Player(scene);var game=new Combat(scene,true);game.RestartRound(player);
        var baseline=game.Snapshot() with{Freeze=0,Notice="",Menu=-1};
        var camera=player.Camera;var forward=new V(Math.Sin(camera.Yaw),Math.Cos(camera.Yaw),0);
        var right=new V(forward.Y,-forward.X,0);
        var behind=Enumerable.Range(1,9).Select(i=>new ActorView(i,camera.Eye-forward*400+right*(i-5)*5,i%2==0,0,0,false)).ToArray();
        var reports=new List<object>();
        void Measure(string name,CombatSnapshot snapshot,bool route=false)
        {
            CameraPose Camera(int i)=>route?new(scene.Position(scene.RouteLength*(i%80)/80),i*.061,Math.Sin(i*.1)*.45):camera;
            for(int i=0;i<24;i++)VectorBatch.Build(scene.Render(i/60.0,Camera(i),snapshot));
            long? bytes=AllocatedBytes();int gc0=GC.CollectionCount(0),gc1=GC.CollectionCount(1),gc2=GC.CollectionCount(2);
            var render=new double[240];var pack=new double[240];long polygons=0;
            for(int i=0;i<240;i++)
            {
                long start=Stopwatch.GetTimestamp();var frame=scene.Render(i/60.0,Camera(i),snapshot);
                render[i]=Compat.Elapsed(start).TotalMilliseconds;start=Stopwatch.GetTimestamp();VectorBatch.Build(frame);
                pack[i]=Compat.Elapsed(start).TotalMilliseconds;polygons+=frame.Polygons.Count;
            }
            reports.Add(new{name,frames=240,renderMeanMs=render.Average(),renderP95Ms=render.OrderBy(x=>x).ElementAt(227),
                packMeanMs=pack.Average(),allocatedBytesPerFrame=(AllocatedBytes()-bytes)/240,meanPolygons=polygons/240.0,
                gen0=GC.CollectionCount(0)-gc0,gen1=GC.CollectionCount(1)-gc1,gen2=GC.CollectionCount(2)-gc2});
        }
        Measure("fixed-empty",baseline with{Actors=Array.Empty<ActorView>()});
        Measure("fixed-nine-behind",baseline with{Actors=behind});
        scene.ActorCullingEnabled=false;Measure("fixed-nine-behind-no-cull",baseline with{Actors=behind});scene.ActorCullingEnabled=true;
        Measure("route-nine-glock",baseline,true);
        Measure("route-nine-ak47",baseline with{Weapon=Combat.Catalog.First(w=>w.Id=="ak47"),MoveSpeed=220,WalkPhase=.35},true);
        var visible=baseline.Actors.Take(3).Select((a,i)=>a with{Eye=camera.Eye+forward*180+right*(i-1)*38}).ToArray();
        Measure("fixed-three-in-front",baseline with{Actors=visible});
        var report=JsonSerializer.Serialize(new{label,mode="production vector renderer + combat snapshots + weapon + vector packing",
            note="CPU preparation only, not AutoCAD presented FPS",reports},new JsonSerializerOptions{WriteIndented=true});
        Console.WriteLine(report);File.WriteAllText($"../../perf-{label}.json",report);
    }
}
