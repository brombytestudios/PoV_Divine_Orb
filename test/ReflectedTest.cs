// Bau (x64, .NET Framework 4):
//   csc /nologo /target:exe /platform:x64 /out:ReflectedTest.exe /r:<core>\0Harmony.dll /r:<core>\BepInEx.dll
//       /r:<Managed>\assembly_valheim.dll /r:<Managed>\UnityEngine.CoreModule.dll /r:<Managed>\netstandard.dll
//       /r:<PoVDivineOrb.dll> ReflectedTest.cs
// Aufruf: ReflectedTest.exe "<core>;<Managed>" <PoVDivineOrb.dll>
// Offline-Pruefung von 1.3.1 (PoV 7, Tear of the Nameless), ohne geladenes PoV:
// 1. WhyNotFullRare sperrt ein Item mit "pt.reflected" (Divine Orb, Corrupted Orb, Spiegelbrunnen nutzen diese Pruefung).
// 2. WhyNotMirror (Mirror of Kalandra) lehnt "pt.reflected" ab.
// 3. Die Tear (PT_TearOfTheNameless) prallt an Mirrored-Items mit eigener Meldung ab, an gesperrten Brunnen-Items mit
//    der Brunnen-Meldung; an freien Items entscheidet PoV (own = false).
// 4. Ohne "pt.reflected" bleibt alles wie in 1.3.0 (IsPovReflected false, IsLocked unveraendert).
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

static class ReflectedTest
{
    static int fails;

    static void Check(string name, bool ok, string detail)
    {
        System.Console.WriteLine((ok ? "ok    " : "FEHLER") + " " + name + (detail != null ? " -> " + detail : ""));
        if (!ok) fails++;
    }

    static int Main(string[] args)
    {
        string[] dirs = args[0].Split(';');
        AppDomain.CurrentDomain.AssemblyResolve += (s, e) =>
        {
            string n = new AssemblyName(e.Name).Name + ".dll";
            foreach (string d in dirs) { string p = Path.Combine(d, n); if (File.Exists(p)) return Assembly.LoadFrom(p); }
            return null;
        };
        return Run(args[1]);
    }

    static ItemDrop.ItemData Item(params string[] keys)
    {
        var it = new ItemDrop.ItemData();
        it.m_shared = new ItemDrop.ItemData.SharedData();
        it.m_shared.m_itemType = ItemDrop.ItemData.ItemType.Chest;
        it.m_customData = new Dictionary<string, string>();
        foreach (string k in keys) it.m_customData[k] = "1";
        return it;
    }

    static int Run(string dll)
    {
        Assembly a = Assembly.LoadFrom(dll);
        Type t = a.GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin", true);
        const BindingFlags S = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        MethodInfo fullRare = t.GetMethod("WhyNotFullRare", S, null, new[] { typeof(ItemDrop.ItemData), typeof(string) }, null);
        MethodInfo whyMirror = t.GetMethod("WhyNotMirror", S);
        MethodInfo whyAny = t.GetMethod("WhyNotAny", S);
        MethodInfo isRefl = t.GetMethod("IsPovReflected", S);
        MethodInfo isLocked = t.GetMethod("IsLocked", S);

        var refl = Item("pt.reflected", "pt.gear");
        string w = (string)fullRare.Invoke(null, new object[] { refl, "be reflected" });
        Check("WhyNotFullRare sperrt pt.reflected", w == "A reflected item keeps its properties: they cannot be changed", w);
        w = (string)whyMirror.Invoke(null, new object[] { refl });
        Check("Mirror of Kalandra lehnt pt.reflected ab", w == "Reflected items cannot be mirrored", w);
        Check("IsPovReflected true", (bool)isRefl.Invoke(null, new object[] { refl }), null);
        Check("IsLocked bleibt fuer PoV-Runen frei (PoV entscheidet selbst)", !(bool)isLocked.Invoke(null, new object[] { refl }), null);

        object[] p = { "PT_TearOfTheNameless", Item("senfdeckel.mirrored"), false };
        w = (string)whyAny.Invoke(null, p);
        Check("Tear an Mirrored: eigene Meldung", w == "Mirrored items cast no reflection" && (bool)p[2], w);
        p = new object[] { "PT_TearOfTheNameless", Item("senfdeckel.well.pending"), false };
        w = (string)whyAny.Invoke(null, p);
        Check("Tear an offener Brunnen-Wahl: Brunnen-Meldung", w == "Choose a reflection at the Mirror Well first" && (bool)p[2], w);
        p = new object[] { "PT_TearOfTheNameless", Item("pt.gear"), false };
        w = (string)whyAny.Invoke(null, p);
        Check("Tear an freiem Item: PoV entscheidet", w == null && !(bool)p[2], w);
        p = new object[] { "PT_RuneOfChaos", Item("senfdeckel.mirrored"), false };
        w = (string)whyAny.Invoke(null, p);
        Check("andere PoV-Rune an Mirrored: alte Meldung", w == "Mirrored items cannot be modified" && (bool)p[2], w);

        var plain = Item("pt.gear");
        Check("ohne pt.reflected: IsPovReflected false", !(bool)isRefl.Invoke(null, new object[] { plain }), null);
        w = (string)whyMirror.Invoke(null, new object[] { Item("senfdeckel.mirrored", "pt.reflected") });
        Check("Mirrored und reflected: Mirrored-Meldung zuerst", w == "Mirrored items cannot be mirrored again", w);

        System.Console.WriteLine(fails == 0 ? "ALLE OK" : fails + " FEHLER");
        return fails == 0 ? 0 : 1;
    }
}
