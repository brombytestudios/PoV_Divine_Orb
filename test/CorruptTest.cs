// Bau (x64, .NET Framework 4):
//   csc /nologo /target:exe /platform:x64 /out:CorruptTest.exe /r:<core>\0Harmony.dll /r:<core>\BepInEx.dll
//       /r:<Managed>\assembly_valheim.dll /r:<Managed>\UnityEngine.CoreModule.dll CorruptTest.cs
// Aufruf: CorruptTest.exe "<core>;<Managed>;<PoV-Ordner>" <PathOfValheiman.dll> <PoVDivineOrb.dll> <Kopie.fch>
// Offline-Pruefung des Corrupted Divine Orb (1.3.0), Grenzen wie BeamTest.cs (Einhaengen scheitert unter .NET Framework an
// Unity-ECalls, geprueft wird der Umbau ueber PatchProcessor.GetCurrentInstructions):
// 1. Transpiler auf PassiveTree.Identify+RuneTarget.Prefix: genau ein "call ItemCorruption.Is; ldloc.2; call CorruptGate".
// 2. CorruptGate: Mirror darf auf korrumpierte Items, alles andere nicht.
// 3. Echte pt.gear aus einer Kopie der Charakterdatei: Kandidaten (Praefix/Suffix, nicht inert, kein Effekt-Affix, Werte
//    bekannt) mit PoVs eigenen ItemTooltip.Inert und GearEvaluator.OncePerFamily; dazu die Zeilenfolge im Tooltip.
// 05.12.2026 (1.3.2, PoV 7.1.2): PoV 7.1 hat in RuneTarget.Prefix ein zweites ItemCorruption.Is (Legendary-Sperre). Das Tor
// gehoert hinter das Is, dem TellCannotModify folgt; jedes andere Is bleibt ohne Tor. Die nachgebaute Folge hat darum
// jetzt TellCannotModify wie das echte IL (1.3.1 baut das Tor ohne diese Pruefung ein). Unter PoV 7 offline nur mit
// <managed-patched> (assembly_valheim ohne Default-Interface-Methoden, Patch-ManagedForTests.ps1) vor <Managed>.
// Ausfuehrlicher fuer 1.3.2: Pov712Test.cs.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;

static class CorruptTest
{
    static string[] dirs;
    static int bad;
    static bool offlineLimit;
    static void Check(bool ok, string what) { if (!ok) { bad++; System.Console.WriteLine("FEHLER: " + what); } }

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
        try { return Run(a[1], a[2], a[3]); }
        catch (Exception e) { System.Console.WriteLine("FEHLER " + e); return 2; }
    }

    static int Run(string povPath, string ourPath, string fch)
    {
        const BindingFlags S = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        Assembly.LoadFrom(povPath);
        Assembly our = Assembly.LoadFrom(ourPath);
        Type plug = our.GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin", true);
        ManualLogSource src = new ManualLogSource("Test");
        src.LogEvent += (s, e) => System.Console.WriteLine("[" + e.Level + "] " + e.Data);
        plug.GetField("log", S).SetValue(null, src);

        var failed = new List<string>();
        // Resolve selbst laesst sich unter .NET Framework nicht uebersetzen (Valheim-Schnittstelle mit Standardmethoden),
        // darum die fuer den Corrupted Orb noetigen Felder wie in Resolve setzen.
        Type tEnv0 = AccessTools.TypeByName("PassiveTree.Loot.GearEnvelope");
        Type tAff0 = AccessTools.Inner(tEnv0, "Affix"), tRaw0 = AccessTools.Inner(tEnv0, "RawMod");
        Action<string, object> set = (n, v) => plug.GetField(n, S).SetValue(null, v);
        set("tItemTooltip", AccessTools.TypeByName("PassiveTree.UI.ItemTooltip"));
        set("tGearEnvelope", tEnv0);
        set("mGearOf", AccessTools.Method(tEnv0, "Of", new[] { typeof(ItemDrop.ItemData) }));
        set("mEnvDecode", AccessTools.Method(tEnv0, "Decode", new[] { typeof(string) }));
        set("mEnvWrite", AccessTools.Method(tEnv0, "Write", new[] { typeof(ItemDrop.ItemData) }));
        set("fEnvAffixes", AccessTools.Field(tEnv0, "Affixes"));
        set("fAffDef", AccessTools.Field(tAff0, "Def"));
        set("fAffPlace", AccessTools.Field(tAff0, "Place"));
        set("fAffMods", AccessTools.Field(tAff0, "Mods"));
        set("fRawValue", AccessTools.Field(tRaw0, "Value"));
        set("fRawRolled", AccessTools.Field(tRaw0, "Rolled"));
        set("pRawKnown", AccessTools.Property(tRaw0, "Known"));
        set("mInert", AccessTools.Method(AccessTools.TypeByName("PassiveTree.UI.ItemTooltip"), "Inert", new[] { tAff0 }));
        set("mOncePerFamily", AccessTools.Method(AccessTools.TypeByName("PassiveTree.Loot.GearEvaluator"), "OncePerFamily", new[] { tAff0 }));
        set("mCorruptSet", AccessTools.Method(AccessTools.TypeByName("PassiveTree.ItemCorruption"), "Set", new[] { typeof(ItemDrop.ItemData) }));
        failed.Clear();
        plug.GetMethod("CheckCorruptApi", S).Invoke(null, new object[] { failed });
        Check(failed.Count == 0, "CheckCorruptApi: " + string.Join(", ", failed.ToArray()));
        Check((bool)plug.GetField("corruptApiOk", S).GetValue(null), "corruptApiOk");

        // 1. Transpiler
        failed.Clear();
        plug.GetMethod("PatchMirrorOnCorrupted", S).Invoke(null, new object[] { new Harmony("test.corrupt"), failed });
        System.Console.WriteLine("Einhaengen: " + (failed.Count == 0 ? "ok" : string.Join(", ", failed.ToArray()) + " (unter .NET Framework erwartet)"));
        Type tTarget = AccessTools.Inner(AccessTools.TypeByName("PassiveTree.Identify"), "RuneTarget");
        List<CodeInstruction> now;
        try { now = PatchProcessor.GetCurrentInstructions(AccessTools.Method(tTarget, "Prefix")); }
        catch (TypeLoadException)
        {
            // Unter .NET Framework liest Harmony diese Methode nicht (sie beruehrt Valheim-Typen mit Schnittstellen-
            // Standardmethoden). Der Aufbau ist per Mono.Cecil geprueft; im Spiel zeigt es die Log-Zeile "Mirror of Kalandra
            // kopiert auch korrumpierte Items."
            System.Console.WriteLine("Transpiler: unter .NET Framework nicht pruefbar (IL nicht lesbar), uebersprungen.");
            now = new List<CodeInstruction>();
        }
        int seen = now.Count == 0 ? 1 : 0;
        for (int i = 0; i < now.Count; i++)
        {
            MethodInfo m = now[i].operand as MethodInfo;
            if (m == null || m.Name != "Is" || m.DeclaringType.FullName != "PassiveTree.ItemCorruption") continue;
            for (int k = Math.Max(0, i - 2); k <= Math.Min(now.Count - 1, i + 5); k++) System.Console.WriteLine("  " + (k == i ? ">" : " ") + " " + now[k]);
            bool gated = i + 2 < now.Count && now[i + 1].opcode == OpCodes.Ldloc_2 && (now[i + 2].operand as MethodInfo) != null
                && ((MethodInfo)now[i + 2].operand).Name == "CorruptGate";
            int j = gated ? i + 3 : i + 1;
            bool lockIs = j + 1 < now.Count && (now[j].opcode == OpCodes.Brfalse_S || now[j].opcode == OpCodes.Brfalse)
                && (now[j + 1].operand as MethodInfo) != null && ((MethodInfo)now[j + 1].operand).Name == "TellCannotModify";
            if (lockIs) { seen++; Check(gated, "Korrumpiert-Sperre (Is, TellCannotModify) ohne Tor"); }
            else Check(!gated, "Tor an einem anderen ItemCorruption.Is (PoV 7.1: Legendary-Sperre)");
        }
        Check(seen == 1, "Korrumpiert-Sperre " + seen + "x statt 1x");
        if (now.Count > 0) Check((int)plug.GetField("mirrorGateHooks", S).GetValue(null) == 1, "mirrorGateHooks != 1");

        // 1b. Transpiler direkt auf einer nachgebauten Befehlsfolge (Aufbau aus Mono.Cecil, PoV 6.0.16):
        //     ldloc.2; ldstr "PT_RuneOfInsight"; ... ldarg.2; call ItemCorruption.Is; brfalse.s
        {
            MethodInfo isM = AccessTools.Method(AccessTools.TypeByName("PassiveTree.ItemCorruption"), "Is", new[] { typeof(ItemDrop.ItemData) });
            MethodInfo tellM = AccessTools.Method(AccessTools.TypeByName("PassiveTree.ItemCorruption"), "TellCannotModify");
            var fake = new List<CodeInstruction> {
                new CodeInstruction(OpCodes.Stloc_2), new CodeInstruction(OpCodes.Ldloc_2), new CodeInstruction(OpCodes.Ldstr, "PT_RuneOfInsight"),
                new CodeInstruction(OpCodes.Pop), new CodeInstruction(OpCodes.Pop),
                new CodeInstruction(OpCodes.Ldarg_2), new CodeInstruction(OpCodes.Call, isM), new CodeInstruction(OpCodes.Brfalse_S, null),
                new CodeInstruction(OpCodes.Call, tellM),
                new CodeInstruction(OpCodes.Ldarg_2), new CodeInstruction(OpCodes.Call, isM), new CodeInstruction(OpCodes.Pop) };
            var outList = new List<CodeInstruction>((IEnumerable<CodeInstruction>)plug.GetMethod("RuneTargetTranspiler", S).Invoke(null, new object[] { fake }));
            int gates = 0;
            for (int i = 0; i < outList.Count; i++)
            {
                MethodInfo m = outList[i].operand as MethodInfo;
                if (m != null && m.Name == "CorruptGate")
                {
                    gates++;
                    Check(i >= 2 && outList[i - 1].opcode == OpCodes.Ldloc_2 && (outList[i - 2].operand as MethodInfo) == isM && outList[i + 1].opcode == OpCodes.Brfalse_S,
                        "Tor sitzt nicht zwischen Is und brfalse.s");
                }
            }
            Check(gates == 1, "Tor " + gates + "x eingebaut (nur beim ersten Is)");
            Check(outList.Count == fake.Count + 2, "Befehlszahl " + outList.Count + " statt " + (fake.Count + 2));
            Check((int)plug.GetField("mirrorGateHooks", S).GetValue(null) == 1, "mirrorGateHooks != 1");
            var noName = new List<CodeInstruction> { new CodeInstruction(OpCodes.Ldarg_2), new CodeInstruction(OpCodes.Call, isM), new CodeInstruction(OpCodes.Brfalse_S, null) };
            var outNo = new List<CodeInstruction>((IEnumerable<CodeInstruction>)plug.GetMethod("RuneTargetTranspiler", S).Invoke(null, new object[] { noName }));
            Check(outNo.Count == noName.Count && (int)plug.GetField("mirrorGateHooks", S).GetValue(null) == 0, "ohne Runenname in lokal 2 darf nichts geaendert werden");
            System.Console.WriteLine("Transpiler auf nachgebauter Folge: Tor genau einmal hinter ItemCorruption.Is; ohne Runenname unveraendert.");
        }

        // 2. Tor
        MethodInfo gate = plug.GetMethod("CorruptGate", S);
        Func<bool, string, bool> G = (c, r) => (bool)gate.Invoke(null, new object[] { c, r });
        Check(!G(true, "Senf_MirrorOfKalandra"), "Mirror auf Corrupted gesperrt");
        Check(G(true, "Senf_DivineOrb"), "Divine Orb auf Corrupted erlaubt");
        Check(G(true, "Senf_CorruptedDivineOrb"), "Corrupted Orb auf Corrupted erlaubt");
        Check(G(true, "PT_GreatRuneOfFate"), "PoV-Rune auf Corrupted erlaubt");
        Check(!G(false, "PT_GreatRuneOfFate"), "PoV-Rune auf normalem Item gesperrt");
        System.Console.WriteLine("CorruptGate: Mirror frei, alles andere wie PoV.");

        // 3. Kandidaten an echten Umschlaegen
        Type tEnv = AccessTools.TypeByName("PassiveTree.Loot.GearEnvelope");
        MethodInfo decode = AccessTools.Method(tEnv, "Decode", new[] { typeof(string) });
        FieldInfo fAff = AccessTools.Field(tEnv, "Affixes");
        Type tAffix = AccessTools.Inner(tEnv, "Affix");
        FieldInfo fDef = AccessTools.Field(tAffix, "Def"), fPlace = AccessTools.Field(tAffix, "Place");
        MethodInfo inert = AccessTools.Method(AccessTools.TypeByName("PassiveTree.UI.ItemTooltip"), "Inert", new[] { tAffix });
        MethodInfo once = AccessTools.Method(AccessTools.TypeByName("PassiveTree.Loot.GearEvaluator"), "OncePerFamily", new[] { tAffix });
        MethodInfo cand = plug.GetMethod("CorruptCandidates", S);
        var seenRaw = new HashSet<string>();
        int items = 0, withAll = 0, effect = 0, inertN = 0;
        foreach (string raw in Extract(File.ReadAllBytes(fch), "pt.gear"))
        {
            if (!seenRaw.Add(raw)) continue;
            var it = new ItemDrop.ItemData();
            it.m_customData = new Dictionary<string, string>();
            it.m_customData["pt.gear"] = raw;
            object env = decode.Invoke(null, new object[] { raw });
            IList affs = (IList)fAff.GetValue(env);
            if (affs.Count == 0) continue;
            List<int> c;
            try { c = (List<int>)cand.Invoke(null, new object[] { it }); }
            catch (Exception e)
            {
                System.Console.WriteLine("CorruptCandidates nicht aufrufbar: " + Inner(e).GetType().Name + ": " + Inner(e).Message);
                try
                {
                    bool i0 = (bool)inert.Invoke(null, new object[] { affs[0] });
                    bool o0 = (bool)once.Invoke(null, new object[] { affs[0] });
                    System.Console.WriteLine("  direkt: Inert=" + i0 + ", OncePerFamily=" + o0 + " fuer " + fDef.GetValue(affs[0]));
                }
                catch (Exception e2) { System.Console.WriteLine("  auch direkt nicht: " + Inner(e2).GetType().Name + ": " + Inner(e2).Message); }
                // PoVs ItemTooltip.Inert/GearEvaluator.OncePerFamily laufen nur unter Unity (gleiche Grenze wie oben).
                offlineLimit = Inner(e) is TypeLoadException;
                break;
            }
            items++;
            var rows = new List<string>();
            int pre = 0, suf = 0;
            for (int place = 0; place <= 1; place++)
                for (int i = 0; i < affs.Count; i++)
                {
                    object x = affs[i];
                    if (Convert.ToInt32(fPlace.GetValue(x)) != place) continue;
                    bool isInert = (bool)inert.Invoke(null, new object[] { x });
                    bool isOnce = (bool)once.Invoke(null, new object[] { x });
                    if (place == 0) pre++; else suf++;
                    if (isInert) { inertN++; continue; }
                    if (isOnce) effect++;
                    rows.Add(i + ":" + fDef.GetValue(x) + (isOnce ? "(Effekt)" : "") + (c.Contains(i) ? "*" : ""));
                    Check(c.Contains(i) == !isOnce, "Kandidat falsch: " + fDef.GetValue(x));
                }
            if (pre == 3 && suf == 3) withAll++;
            if (items <= 4) System.Console.WriteLine("  Zeilen im Tooltip (Index:Def, * = Kandidat): " + string.Join("  ", rows.ToArray()));
        }
        System.Console.WriteLine("Umschlaege: " + items + " (3+3: " + withAll + "), Effekt-Affixe " + effect + ", inerte " + inertN);
        if (offlineLimit) System.Console.WriteLine("Kandidaten: unter .NET Framework nicht pruefbar (PoV-Helfer brauchen Unity), uebersprungen.");
        else Check(items > 0, "keine Umschlaege geprueft");
        System.Console.WriteLine(bad == 0 ? "ALLE PRUEFUNGEN BESTANDEN" : bad + " FEHLER");
        return bad == 0 ? 0 : 1;
    }

    static Exception Inner(Exception e) { while (e.InnerException != null) e = e.InnerException; return e; }

    static List<string> Extract(byte[] b, string key)
    {
        var res = new List<string>();
        byte[] k = Encoding.ASCII.GetBytes(key);
        for (int i = 0; i + k.Length + 2 < b.Length; i++)
        {
            if (b[i] != k.Length) continue;
            bool ok = true;
            for (int j = 0; j < k.Length; j++) if (b[i + 1 + j] != k[j]) { ok = false; break; }
            if (!ok) continue;
            int p = i + 1 + k.Length, len = 0, shift = 0;
            while (p < b.Length)
            {
                byte x = b[p++];
                len |= (x & 0x7F) << shift;
                shift += 7;
                if ((x & 0x80) == 0) break;
                if (shift > 28) { len = -1; break; }
            }
            if (len <= 0 || p + len > b.Length) continue;
            res.Add(Encoding.UTF8.GetString(b, p, len));
        }
        return res;
    }
}
