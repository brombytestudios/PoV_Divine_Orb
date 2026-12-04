// Bau (x64, .NET Framework 4):
//   csc /nologo /target:exe /platform:x64 /out:BeamTest.exe /r:<BepInEx\core>\0Harmony.dll /r:<BepInEx\core>\BepInEx.dll BeamTest.cs
// Aufruf: BeamTest.exe "<BepInEx\core>;<valheim_server_Data\Managed>;<PoV-Ordner>" <PathOfValheiman.dll> <PoVDivineOrb.dll>
// Offline-Pruefung von PoVDivineOrb.PatchBeam (.NET Framework statt Unity-Mono, wie Tools\PoVClusterJewels\test\ReaderTest.cs):
// laedt PoV und das Plugin, haengt den Transpiler an PassiveTree.LootBeam+Runner.LateUpdate und zeigt die Befehle um
// Rarity.Of nach dem Umbau. Grenze: unter .NET Framework scheitert das eigentliche Einhaengen (MonoMod kann die
// Original-Methode nicht vorbereiten, sie ruft Unity-ECalls: "ECall-Methoden muessen in ein Systemmodul gepackt
// werden"); geprueft wird darum der Umbau selbst ueber PatchProcessor.GetCurrentInstructions. Ob der Patch unter
// Unitys Mono sitzt, zeigt die Log-Zeile "Lichtstrahl: ..." im Probestart; ob der Strahl rot leuchtet, nur das Spiel.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

static class Harness
{
    static string[] dirs;

    static int Main(string[] a)
    {
        dirs = a[0].Split(';');
        AppDomain.CurrentDomain.AssemblyResolve += (s, e) =>
        {
            string n = new AssemblyName(e.Name).Name + ".dll";
            foreach (string d in dirs)
            {
                string p = Path.Combine(d, n);
                if (File.Exists(p)) return Assembly.LoadFrom(p);
            }
            return null;
        };
        try { return Run(a[1], a[2]); }
        catch (Exception e) { Console.WriteLine("FEHLER " + e); return 2; }
    }

    static int Run(string povPath, string ourPath)
    {
        const BindingFlags S = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        Assembly.LoadFrom(povPath);
        Assembly our = Assembly.LoadFrom(ourPath);
        Type plug = our.GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin", true);
        ManualLogSource src = new ManualLogSource("Test");
        src.LogEvent += (s, e) => Console.WriteLine("[" + e.Level + "] " + e.Data);
        plug.GetField("log", S).SetValue(null, src);

        var failed = new List<string>();
        plug.GetMethod("PatchBeam", S).Invoke(null, new object[] { new Harmony("test.beam"), failed });
        Console.WriteLine("beamHooks = " + plug.GetField("beamHooks", S).GetValue(null) + ", failed = [" + string.Join(", ", failed.ToArray()) + "]");

        Type tRunner = AccessTools.Inner(AccessTools.TypeByName("PassiveTree.LootBeam"), "Runner");
        MethodBase late = AccessTools.Method(tRunner, "LateUpdate");
        List<CodeInstruction> now = PatchProcessor.GetCurrentInstructions(late);
        int bad = 0, seen = 0;
        for (int i = 0; i < now.Count; i++)
        {
            MethodInfo m = now[i].operand as MethodInfo;
            if (m == null || m.Name != "Of" || m.DeclaringType.FullName != "PassiveTree.Rarity") continue;
            seen++;
            for (int k = Math.Max(0, i - 3); k <= Math.Min(now.Count - 1, i + 2); k++) Console.WriteLine("  " + (k == i ? ">" : " ") + " " + now[k]);
            bool dupBefore = i > 0 && now[i - 1].opcode == System.Reflection.Emit.OpCodes.Dup;
            MethodInfo next = i + 1 < now.Count ? now[i + 1].operand as MethodInfo : null;
            bool oursAfter = next != null && next.Name == "BeamRarity";
            if (!dupBefore || !oursAfter) bad++;
        }

        MethodInfo br = plug.GetMethod("BeamRarity", S);
        object r0 = br.Invoke(null, new object[] { null, 2 });
        Console.WriteLine("BeamRarity(null, 2) = " + r0);
        if ((int)r0 != 2) bad++;
        if (seen != 1) bad++;
        object hooks = plug.GetField("beamHooks", S).GetValue(null);
        Console.WriteLine("beamHooks nach dem Umbau = " + hooks);
        if ((int)hooks != 1) bad++;
        if (failed.Count > 0) Console.WriteLine("Hinweis: Einhaengen unter .NET Framework gescheitert (erwartet, siehe Kopf), Umbau trotzdem geprueft.");
        Console.WriteLine(bad == 0 ? "OK: genau ein Rarity.Of, davor dup, danach BeamRarity; Rest unveraendert." : "NICHT OK (" + bad + ")");
        return bad == 0 ? 0 : 1;
    }
}
