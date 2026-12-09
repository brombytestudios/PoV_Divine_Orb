// Offline-Pruefung von PoV Divine Orb (ab 1.3.5) und PoV Mirror Well (ab 1.2.4) gegen die Item-Umstellungen von PoV 7.5.0
// (08.12.2026, Docs\DivineOrb-MirrorWell-PoV750.md), mit echtem PoV unter .NET Framework und den echten pt.gear-Umschlaegen
// einer Charakterkopie aus PoV 7.3.0 (Marke "tiers8", alter Katalog-Stempel), so wie sie die Spieler mitbringen.
// PoV 7.5.0 dreht die Stufen um (T8 ist jetzt die staerkste): GearEnvelope.Decode liest einen Umschlag mit Marke ungleich
// "tiers9" ueber TierNames.FromEnvelope (Tn -> T(9-n)) und setzt die Marke; Werte rechnet es dabei nicht neu. Seit 7.4.0
// rechnet AffixRefresh.Refresh nur noch Items mit pt.born = "2" neu (Identify.Current). Der Werte-Schutz beider Mods
// (Prefix rechnet Faktoren heraus und schreibt, Postfix rechnet sie hinein und schreibt) laeuft bei alten Items trotzdem bei
// jedem Refresh, weil ihr Stempel nie aktuell wird. Dieser Test belegt, dass dabei nichts kippt:
//  A. PoV-Stellen, an denen das haengt (rot, wenn PoV sie wieder aendert): TierNames.Flip/FromEnvelope, Identify.Current
//     (nur "2"), Refresh fasst alte Items nicht an, Decode setzt die Marke "tiers9".
//  B. Umschlaege im Original: Stufen nach Decode = umgedrehte Stufen aus dem Text des Umschlags; Decode/Encode ist danach
//     stabil (keine zweite Umkehr), Werte unveraendert.
//  C. Altes Item (pt.born fehlt oder "1") mit Brunnen-Faktoren (x2, x-1) bzw. Corrupted-Faktor 2, Umschlag im Original-
//     Format: dreimal Prefix + Refresh + Postfix (drei Anmeldungen). Stufen einmal umgedreht, Werte bitgleich, ab dem
//     zweiten Lauf aendert sich der Umschlag nicht mehr.
//  D. Neues Item (pt.born = "2") mit alter Marke und altem Stempel: Stufen wie bei PoV allein, Werte = PoV allein mal Faktor.
//  E. Mirror Well: Fingerabdruck der offenen Wahl (PoV.Signature) eines alten Rings vor und nach Refresh gleich.
// Unter PoV 7.4.0 und 7.3.0 (ohne Stufen-Umkehr) laufen C bis E ebenfalls; A und B pruefen dann, dass es die Umkehr nicht gibt.
// Bau (x64, .NET Framework 4):
//   csc -nologo -target:exe -platform:x64 -out:FlipTest750.exe -r:<core>\BepInEx.dll -r:<core>\0Harmony.dll
//       -r:<Managed>\assembly_valheim.dll -r:<Managed>\UnityEngine.CoreModule.dll -r:<Managed>\netstandard.dll FlipTest750.cs
// Aufruf: FlipTest750.exe "<core>;<managed-patched>;<Managed>;<PoV-Ordner>;<Jotunn-Ordner>;<SeneaL-API-Ordner>"
//         <PathOfValheiman.dll> <PoVDivineOrb.dll oder -> <PoVMirrorWell.dll oder -> <Kopie.fch>
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx.Logging;
using HarmonyLib;

static class FlipTest750
{
    static string[] dirs;
    static int bad, checks;
    static readonly List<string> logLines = new List<string>();
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    static void Check(bool ok, string what) { checks++; if (!ok) { bad++; if (bad <= 40) System.Console.WriteLine("FEHLER: " + what); } }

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
        foreach (string p in Directory.GetFiles(dirs[1], "*.dll")) Assembly.LoadFrom(p);
        try { return Run(a[1], a[2] == "-" ? null : a[2], a[3] == "-" ? null : a[3], a[4]); }
        catch (Exception e) { System.Console.WriteLine("ABBRUCH " + e); return 2; }
    }

    static ManualLogSource Src(string name)
    {
        var src = new ManualLogSource(name);
        src.LogEvent += (s, e) =>
        {
            string l = "[" + name + " " + e.Level + "] " + e.Data;
            logLines.Add(l);
            if (e.Level != LogLevel.Info) System.Console.WriteLine("  " + l);
        };
        return src;
    }

    // ---- PoV
    static MethodInfo decode, encode, refresh, flip, fromEnv, current;
    static FieldInfo fAffs, fExt, fMods, fDef, fTier, fVal, fRol;
    static string stamp;

    class Guard
    {
        public string Name;
        public MethodInfo Pre, Post;
        public Func<IList, float[], Dictionary<string, string>> Keys;   // eigene Item-Daten zu den Faktoren
        public float[] FactorsFor(int n)
        {
            var f = new float[n];
            for (int i = 0; i < n; i++) f[i] = Pattern == 0 ? (i % 3 == 0 ? 2f : i % 3 == 1 ? -1f : 1f) : (i == 0 ? 2f : 1f);
            return f;
        }
        public int Pattern;   // 0 = Brunnen (x2, x-1, x1 reihum), 1 = Corrupted (Zeile 0 mal 2)
    }

    static int Run(string povPath, string orbPath, string wellPath, string fch)
    {
        Assembly pov = Assembly.LoadFrom(povPath);
        System.Console.WriteLine("PoV " + pov.GetName().Version + " (" + povPath + ")");
        Type tEnv = pov.GetType("PassiveTree.Loot.GearEnvelope", true), tCat = pov.GetType("PassiveTree.Loot.LootCatalog", true);
        Type tRefresh = pov.GetType("PassiveTree.Loot.AffixRefresh", true), tNames = pov.GetType("PassiveTree.Loot.TierNames", false);
        Type tIdentify = pov.GetType("PassiveTree.Identify", false);
        Type tAff = tEnv.GetNestedType("Affix", All), tRaw = tEnv.GetNestedType("RawMod", All);
        decode = tEnv.GetMethod("Decode", All, null, new[] { typeof(string) }, null);
        encode = tEnv.GetMethod("Encode", All, null, Type.EmptyTypes, null);
        fAffs = tEnv.GetField("Affixes", All); fExt = tEnv.GetField("Extensions", All);
        fMods = tAff.GetField("Mods", All); fDef = tAff.GetField("Def", All); fTier = tAff.GetField("Tier", All);
        fVal = tRaw.GetField("Value", All); fRol = tRaw.GetField("Rolled", All);
        refresh = tRefresh.GetMethod("Refresh", All, null, new[] { typeof(ItemDrop.ItemData) }, null);
        flip = tNames != null ? tNames.GetMethod("Flip", All, null, new[] { typeof(string) }, null) : null;
        fromEnv = tNames != null ? tNames.GetMethod("FromEnvelope", All, null, new[] { typeof(string), typeof(string) }, null) : null;
        current = tIdentify != null ? tIdentify.GetMethod("Current", All, null, new[] { typeof(ItemDrop.ItemData) }, null) : null;
        Check(decode != null && encode != null && refresh != null && fAffs != null && fExt != null && fExt.FieldType == typeof(string[]) && fMods != null &&
              fDef != null && fTier != null && fTier.FieldType == typeof(string) && fVal != null && fRol != null,
              "GearEnvelope (Decode, Encode, Affixes, Extensions, Affix.Def/Tier/Mods, RawMod.Value/Rolled) oder AffixRefresh.Refresh fehlt");
        if (bad > 0) return Done();
        tCat.GetMethod("Load", All).Invoke(null, null);
        stamp = tCat.GetProperty("Stamp", All).GetValue(null, null) as string;
        System.Console.WriteLine("  Katalog-Stempel: " + stamp);
        Check(!string.IsNullOrEmpty(stamp), "kein Katalog-Stempel");
        bool flips = fromEnv != null;

        // ---------------------------------------------------------------- A
        System.Console.WriteLine("--- A. PoV-Stellen (Stufen-Umkehr, Geburtsmarke)");
        if (flips)
        {
            Check(flip != null, "TierNames.Flip(string) fehlt");
            string[][] f = { new[] { "T1", "T8" }, new[] { "T2", "T7" }, new[] { "T4", "T5" }, new[] { "T8", "T1" }, new[] { "T0", "T0" }, new[] { "", "" } };
            if (flip != null) foreach (string[] p in f) Check((string)flip.Invoke(null, new object[] { p[0] }) == p[1], "TierNames.Flip(" + p[0] + ") = " + flip.Invoke(null, new object[] { p[0] }) + ", erwartet " + p[1]);
            string[][] e = { new[] { "T3", "tiers9", "T3" }, new[] { "T3", "tiers8", "T6" }, new[] { "T1", "tiers8", "T8" }, new[] { "T0", "tiers8", "T0" },
                             new[] { "T5", null, "T1" }, new[] { "T1", "", "T5" } };
            foreach (string[] p in e)
                Check((string)fromEnv.Invoke(null, new object[] { p[0], p[1] }) == p[2], "TierNames.FromEnvelope(" + p[0] + ", " + (p[1] ?? "null") + ") = " + fromEnv.Invoke(null, new object[] { p[0], p[1] }) + ", erwartet " + p[2]);
            System.Console.WriteLine("  Stufen-Umkehr: ja (TierNames.FromEnvelope; tiers8: Tn -> T(9-n), aelter: erst FromOld)");
        }
        else System.Console.WriteLine("  Stufen-Umkehr: nein (PoV vor 7.5.0)");
        bool bornGate = current != null;
        if (bornGate)
        {
            Check(!(bool)current.Invoke(null, new object[] { Item("x", null) }) && !(bool)current.Invoke(null, new object[] { Item("x", "1") }) &&
                  (bool)current.Invoke(null, new object[] { Item("x", "2") }) && !(bool)current.Invoke(null, new object[] { Item("x", "3") }),
                  "Identify.Current soll genau bei pt.born = \"2\" wahr sein (PoV 7.4.0 und 7.5.0)");
            System.Console.WriteLine("  Identify.Current: nur pt.born = \"2\" (alte Items rechnet Refresh nicht neu)");
        }
        else System.Console.WriteLine("  Identify.Current: gibt es nicht");

        // ---------------------------------------------------------------- B
        System.Console.WriteLine("--- B. Umschlaege im Original");
        var raws = new List<string>();
        var seenRaw = new HashSet<string>();
        foreach (string r in Extract(File.ReadAllBytes(fch), "pt.gear")) if (seenRaw.Add(r)) raws.Add(r);
        int m8 = 0, m9 = 0, mOther = 0, withAff = 0, tiersSeen = 0, textChecked = 0, flipped = 0;
        var usable = new List<string>();
        foreach (string raw in raws)
        {
            bool is8 = Has(raw, "tiers8"), is9 = Has(raw, "tiers9");
            if (is8) m8++; else if (is9) m9++; else mOther++;
            object env = decode.Invoke(null, new object[] { raw });
            IList affs = env != null ? (IList)fAffs.GetValue(env) : null;
            if (affs == null || affs.Count == 0) continue;
            withAff++;
            string[] ext = (string[])fExt.GetValue(env);
            if (flips) Check(ext != null && ext.Length > 0 && ext[0] == "tiers9", "Decode setzt die Marke nicht auf tiers9: " + (ext != null && ext.Length > 0 ? ext[0] : "(leer)"));
            string[] t1 = Tiers(affs);
            tiersSeen += t1.Length;
            // Stufen aus dem Text des Umschlags (unabhaengig von PoVs Decode): je Eigenschaft steht "<Def>" und kurz danach "T<n>".
            if (is8)
            {
                for (int i = 0; i < affs.Count; i++)
                {
                    string def = (string)fDef.GetValue(affs[i]);
                    string old = TierInText(raw, def, i, affs);
                    if (old == null) continue;
                    textChecked++;
                    string want = flips ? FlipName(old) : old;
                    if (want != old) flipped++;
                    Check(t1[i] == want, "Stufe von " + def + ": im Umschlag " + old + ", nach Decode " + t1[i] + ", erwartet " + want);
                }
            }
            // Decode/Encode stabil
            string raw2 = (string)encode.Invoke(env, null);
            object env2 = decode.Invoke(null, new object[] { raw2 });
            Check(Same(Tiers((IList)fAffs.GetValue(env2)), t1), "zweites Decode dreht die Stufen noch einmal um");
            Check(SameValues(Values(raw2), Values(raw)), "Decode/Encode aendert Werte");
            string raw3 = (string)encode.Invoke(env2, null);
            Check(raw3 == raw2, "Decode/Encode ist nach dem ersten Lauf nicht stabil");
            if (flips) Check(Has(raw2, "tiers9") && !Has(raw2, "tiers8"), "geschriebener Umschlag traegt nicht die Marke tiers9");
            if (affs.Count >= 3) usable.Add(raw);
        }
        System.Console.WriteLine("  Umschlaege " + raws.Count + " (Marke tiers8: " + m8 + ", tiers9: " + m9 + ", andere: " + mOther + "), mit Eigenschaften " + withAff +
                                 ", Stufen " + tiersSeen + ", davon am Text geprueft " + textChecked + " (umgedreht " + flipped + ")");
        if (usable.Count > 0)
        {
            // Ausschnitt ab der ersten Eigenschaft (ohne den Kopf des Umschlags), Steuerzeichen als Punkt
            string t0 = Text(usable[0]), d0 = (string)fDef.GetValue(((IList)fAffs.GetValue(decode.Invoke(null, new object[] { usable[0] })))[0]);
            int at = Math.Max(0, t0.IndexOf(d0, StringComparison.Ordinal));
            System.Console.WriteLine("  Beispiel ab der ersten Eigenschaft: " + Cut(Regex.Replace(t0.Substring(at), "[^ -~]", "."), 90));
            string tail = t0.Length > 60 ? t0.Substring(t0.Length - 60) : t0;
            System.Console.WriteLine("  Beispiel Ende des Umschlags: " + Regex.Replace(tail, "[^ -~]", "."));
        }
        // Der fuer C und D nachgestellte Umschlag (Stufen und Marke zurueck auf alt) ohne Faktoren: wie viele sind bytegleich mit dem Original?
        int exact = 0;
        foreach (string raw in usable) if (OldFormat(raw, null, flips && Has(raw, "tiers8")) == raw) exact++;
        System.Console.WriteLine("  nachgestellter Umschlag ohne Faktoren bytegleich mit dem Original: " + exact + " von " + usable.Count);
        Check(usable.Count > 0, "kein Umschlag mit mindestens 3 Eigenschaften in der Charakterkopie");
        Check(textChecked > 0 || m8 == 0, "keine Stufe am Text des Umschlags pruefbar (Format geaendert?)");
        if (flips) Check(m8 == 0 || flipped > 0, "kein Umschlag mit umgedrehter Stufe gefunden");

        // ---------------------------------------------------------------- Plugins
        var guards = new List<Guard>();
        Type tWellPoV = null;
        if (orbPath != null)
        {
            Type orb = Assembly.LoadFrom(orbPath).GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin", true);
            orb.GetField("log", All).SetValue(null, Src("Orb"));
            var failed = new List<string>();
            Check((bool)orb.GetMethod("Resolve", All).Invoke(null, new object[] { failed }), "Divine Orb Resolve: " + string.Join(", ", failed.ToArray()));
            orb.GetField("mCatalogStamp", All).SetValue(null, tCat.GetProperty("Stamp", All).GetGetMethod(true));
            orb.GetField("fEnvExtensions", All).SetValue(null, fExt);
            Func<ItemDrop.ItemData, float[]> src = it =>
            {
                string r;
                if (it.m_customData == null || !it.m_customData.TryGetValue("senfdeckel.reflected", out r) || !r.StartsWith("1|")) return null;
                string v = r.Substring(2);
                var f = new float[v.Length - 2];
                for (int i = 0; i < f.Length; i++) f[i] = v[i] == 'D' ? 2f : v[i] == 'N' ? -1f : 1f;
                return f;
            };
            orb.GetMethod("AddRefreshFactors", All).Invoke(null, new object[] { src });
            string ver = (string)orb.GetField("PluginVersion", All).GetRawConstantValue();
            MethodInfo pre = orb.GetMethod("RefreshPrefix", All), post = orb.GetMethod("RefreshPostfix", All);
            guards.Add(new Guard { Name = "Divine Orb " + ver + ", Brunnen-Faktoren", Pre = pre, Post = post, Pattern = 0, Keys = (affs, f) => new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + Variant(f) } } });
            guards.Add(new Guard { Name = "Divine Orb " + ver + ", Corrupted Orb", Pre = pre, Post = post, Pattern = 1, Keys = (affs, f) => new Dictionary<string, string> { { "senfdeckel.corrupted", "1|0|" + fDef.GetValue(affs[0]) + "|2" } } });
        }
        if (wellPath != null)
        {
            Assembly wa = Assembly.LoadFrom(wellPath);
            Type tPlug = wa.GetType("Senfdeckel.PoVMirrorWell.PoVMirrorWellPlugin", true), tGuard = wa.GetType("Senfdeckel.PoVMirrorWell.Guard", true);
            tWellPoV = wa.GetType("Senfdeckel.PoVMirrorWell.PoV", true);
            tPlug.GetField("Log", All).SetValue(null, Src("Well"));
            Check((bool)tWellPoV.GetMethod("Init", All).Invoke(null, null), "Mirror Well PoV.Init");
            Check((bool)tWellPoV.GetMethod("InitGuard", All).Invoke(null, null), "Mirror Well PoV.InitGuard");
            string ver = (string)tPlug.GetField("PluginVersion", All).GetRawConstantValue();
            guards.Add(new Guard { Name = "Mirror Well " + ver + ", eigener Werte-Schutz", Pre = tGuard.GetMethod("RefreshPrefix", All), Post = tGuard.GetMethod("RefreshPostfix", All), Pattern = 0,
                                   Keys = (affs, f) => new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + Variant(f) } } });
        }

        // ---------------------------------------------------------------- C
        System.Console.WriteLine("--- C. Altes Item (pt.born fehlt oder 1), Umschlag im Original-Format, drei Laeufe");
        if (!bornGate) System.Console.WriteLine("  entfaellt: PoV vor 7.4.0 rechnet auch alte Items neu (dafuer D und Pov712Test E)");
        foreach (Guard g in guards)
        {
            if (!bornGate) break;
            int items = 0, writes = 0;
            foreach (string raw in usable)
            {
                object env0 = decode.Invoke(null, new object[] { raw });
                IList a0 = (IList)fAffs.GetValue(env0);
                string[] wantTiers = Tiers(a0);
                float[] f = g.FactorsFor(a0.Count);
                string start = OldFormat(raw, f, flips && Has(raw, "tiers8"));
                float[][] want = Values(start);
                // Der Umweg ueber OldFormat muss den Umschlag der Spieler treffen: gleiche Marke im Text, gleiche Werte mal Faktor.
                Check(Has(raw, "tiers8") == Has(start, "tiers8"), g.Name + ": Test-Umschlag traegt nicht die Marke des Originals");
                float[][] baseV = Values(raw);
                for (int i = 0; i < f.Length; i++) for (int k = 0; k < baseV[i].Length; k++) Check(want[i][k] == baseV[i][k] * f[i], g.Name + ": Test-Umschlag Zeile " + i + " nicht Original mal Faktor");
                foreach (string born in new[] { null, "1" })
                {
                    ItemDrop.ItemData it = Item(start, born);
                    foreach (var kv in g.Keys(a0, f)) it.m_customData[kv.Key] = kv.Value;
                    string prev = start, afterFirst = null;
                    for (int round = 1; round <= 3; round++)
                    {
                        object[] pa = { it, null };
                        g.Pre.Invoke(null, pa);
                        object ret = refresh.Invoke(null, new object[] { it });
                        bool povDid = ret is bool && (bool)ret;
                        g.Post.Invoke(null, new object[] { it, pa[1] });
                        string now = it.m_customData["pt.gear"];
                        if (bornGate) Check(!povDid, g.Name + ": PoV rechnet ein altes Item neu (pt.born " + (born ?? "fehlt") + ")");
                        object env = decode.Invoke(null, new object[] { now });
                        Check(Same(Tiers((IList)fAffs.GetValue(env)), wantTiers), g.Name + ", Lauf " + round + ": Stufen " + string.Join(",", Tiers((IList)fAffs.GetValue(env))) + " statt " + string.Join(",", wantTiers));
                        Check(SameValues(Values(now), want), g.Name + ", Lauf " + round + ": Werte veraendert (pt.born " + (born ?? "fehlt") + ")");
                        Check(SameValues(Rolls(now), Rolls(start)), g.Name + ", Lauf " + round + ": Rohwuerfe veraendert");
                        if (flips) Check(Has(now, "tiers9") && !Has(now, "tiers8"), g.Name + ", Lauf " + round + ": Marke nicht tiers9");
                        if (round == 1) { afterFirst = now; if (now != prev) writes++; }
                        else Check(now == afterFirst, g.Name + ", Lauf " + round + ": Umschlag aendert sich weiter (Drift)");
                        prev = now;
                    }
                    items++;
                }
            }
            System.Console.WriteLine("  " + g.Name + ": " + items + " Items mal 3 Laeufe, davon beim ersten Lauf neu geschrieben " + writes);
            Check(items > 0, g.Name + ": kein Item geprueft");
        }

        // ---------------------------------------------------------------- D
        System.Console.WriteLine("--- D. Neues Item (pt.born = 2), alte Marke und alter Stempel");
        foreach (Guard g in guards)
        {
            int items = 0, touched = 0;
            foreach (string raw in usable)
            {
                object env0 = decode.Invoke(null, new object[] { raw });
                IList a0 = (IList)fAffs.GetValue(env0);
                float[] f = g.FactorsFor(a0.Count);
                bool unflip = flips && Has(raw, "tiers8");
                ItemDrop.ItemData plain = Item(OldFormat(raw, null, unflip), "2");
                refresh.Invoke(null, new object[] { plain });
                string povRaw = plain.m_customData["pt.gear"];
                float[][] N = Values(povRaw);
                string[] povTiers = Tiers((IList)fAffs.GetValue(decode.Invoke(null, new object[] { povRaw })));
                ItemDrop.ItemData it = Item(OldFormat(raw, f, unflip), "2");
                foreach (var kv in g.Keys(a0, f)) it.m_customData[kv.Key] = kv.Value;
                object[] pa = { it, null };
                g.Pre.Invoke(null, pa);
                refresh.Invoke(null, new object[] { it });
                g.Post.Invoke(null, new object[] { it, pa[1] });
                string now = it.m_customData["pt.gear"];
                float[][] M = Values(now);
                Check(Same(Tiers((IList)fAffs.GetValue(decode.Invoke(null, new object[] { now }))), povTiers), g.Name + ": Stufen weichen von PoV allein ab");
                Check(M.Length == N.Length, g.Name + ": Zahl der Eigenschaften");
                for (int i = 0; i < f.Length && i < M.Length; i++) for (int k = 0; k < N[i].Length; k++)
                    Check(Near(M[i][k], N[i][k] * f[i]), g.Name + ", Zeile " + i + ": " + M[i][k] + " soll " + N[i][k] * f[i]);
                if (!SameValues(N, Values(raw))) touched++;
                string[] ext = (string[])fExt.GetValue(decode.Invoke(null, new object[] { now }));
                Check(ext != null && ext.Length > 1 && ext[1] == stamp, g.Name + ": Stempel nach Refresh nicht aktuell");
                items++;
            }
            System.Console.WriteLine("  " + g.Name + ": " + items + " Items, bei " + touched + " aendert PoV allein Werte");
            Check(items > 0, g.Name + ": kein Item geprueft");
        }

        // ---------------------------------------------------------------- E
        System.Console.WriteLine("--- E. Mirror Well: Fingerabdruck der offenen Wahl ueber das Update");
        if (tWellPoV == null) System.Console.WriteLine("  entfaellt (ohne Mirror Well)");
        else
        {
            MethodInfo sig = tWellPoV.GetMethod("Signature", All);
            int same = 0, n = 0, newChanged = 0;
            foreach (string raw in usable)
            {
                foreach (string born in new[] { null, "1" })
                {
                    ItemDrop.ItemData it = Item(raw, born);
                    it.m_customData["senfdeckel.well.pending"] = "1|x|DDN===/-|NDD===/-";
                    string before = (string)sig.Invoke(null, new object[] { it });
                    refresh.Invoke(null, new object[] { it });
                    ItemDrop.ItemData again = Item(it.m_customData["pt.gear"], born);
                    string after = (string)sig.Invoke(null, new object[] { again });
                    n++;
                    if (before == after) same++;
                    if (bornGate) Check(before == after, "offene Wahl: Fingerabdruck eines alten Rings aendert sich durch Refresh");
                }
                ItemDrop.ItemData neu = Item(raw, "2");
                string b2 = (string)sig.Invoke(null, new object[] { neu });
                refresh.Invoke(null, new object[] { neu });
                if (b2 != (string)sig.Invoke(null, new object[] { Item(neu.m_customData["pt.gear"], "2") })) newChanged++;
            }
            System.Console.WriteLine("  alte Items: " + same + " von " + n + " Fingerabdruecken gleich; neue Items (pt.born = 2): bei " + newChanged + " von " + usable.Count + " aendert PoVs Neuberechnung den Fingerabdruck");
        }
        int warn = logLines.Count(l => l.Contains(" Warning]") || l.Contains(" Error]"));
        Check(warn == 0, warn + " Warnung(en)/Fehler der Plugins im Lauf");
        return Done();
    }

    static int Done()
    {
        System.Console.WriteLine((bad == 0 ? "ALLE PRUEFUNGEN BESTANDEN" : bad + " FEHLER") + " (" + checks + " Pruefungen)");
        return bad == 0 ? 0 : 1;
    }

    // ---- Helfer
    static ItemDrop.ItemData Item(string raw, string born)
    {
        var it = new ItemDrop.ItemData();
        it.m_shared = new ItemDrop.ItemData.SharedData();
        it.m_shared.m_name = "$test_item";
        it.m_customData = new Dictionary<string, string>();
        it.m_customData["pt.gear"] = raw;
        if (born != null) it.m_customData["pt.born"] = born;
        return it;
    }

    static string FlipName(string t)
    {
        if (t != null && t.Length == 2 && t[0] == 'T' && t[1] >= '1' && t[1] <= '8') return "T" + (char)('0' + (9 - (t[1] - '0')));
        return t;
    }

    // Umschlag der Spieler nachstellen: Werte mal Faktor, Stufen und Marke wie im Original (vor PoVs Umkehr), alter Stempel bleibt.
    static string OldFormat(string raw, float[] f, bool unflip)
    {
        object env = decode.Invoke(null, new object[] { raw });
        IList affs = (IList)fAffs.GetValue(env);
        for (int i = 0; i < affs.Count; i++)
        {
            if (f != null && i < f.Length)
                foreach (object m in (IList)fMods.GetValue(affs[i]))
                {
                    fVal.SetValue(m, (float)fVal.GetValue(m) * f[i]);
                    fRol.SetValue(m, (float)fRol.GetValue(m) * f[i]);
                }
            if (unflip) fTier.SetValue(affs[i], FlipName((string)fTier.GetValue(affs[i])));
        }
        if (unflip) ((string[])fExt.GetValue(env))[0] = "tiers8";
        return (string)encode.Invoke(env, null);
    }

    // pt.gear ist Base64 ueber einem Binaerformat mit laengenpraefigierten Texten: als Latin-1 lesbar machen.
    static readonly Dictionary<string, string> texts = new Dictionary<string, string>();
    static string Text(string raw)
    {
        string t;
        if (texts.TryGetValue(raw, out t)) return t;
        try { t = Encoding.GetEncoding(28591).GetString(Convert.FromBase64String(raw)); }
        catch (FormatException) { t = raw; }
        texts[raw] = t;
        return t;
    }

    static bool Has(string raw, string word) { return Text(raw).Contains(word); }

    // Alte Stufe einer Eigenschaft aus den Bytes des Umschlags, ohne PoVs Decode: das n-te Vorkommen von <Laenge><Def>,
    // kurz danach <2>"T<Ziffer>" (Laengenbyte 2, dann der Name der Stufe).
    static string TierInText(string raw, string def, int index, IList affs)
    {
        if (string.IsNullOrEmpty(def) || def.Length > 127) return null;
        string text = Text(raw), key = (char)def.Length + def;
        int nth = 0;
        for (int i = 0; i < index; i++) if ((string)fDef.GetValue(affs[i]) == def) nth++;
        int pos = -1;
        for (int k = 0; k <= nth; k++) { pos = text.IndexOf(key, pos + 1, StringComparison.Ordinal); if (pos < 0) return null; }
        int from = pos + key.Length;
        Match m = Regex.Match(text.Substring(from, Math.Min(12, text.Length - from)), "\\x02(T[0-8])");
        return m.Success ? m.Groups[1].Value : null;
    }

    static string[] Tiers(IList affs)
    {
        var r = new string[affs.Count];
        for (int i = 0; i < r.Length; i++) r[i] = (string)fTier.GetValue(affs[i]);
        return r;
    }

    static float[][] Values(string raw) { return Read(raw, fVal); }
    static float[][] Rolls(string raw) { return Read(raw, fRol); }

    static float[][] Read(string raw, FieldInfo field)
    {
        IList affs = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { raw }));
        var r = new float[affs.Count][];
        for (int i = 0; i < affs.Count; i++)
        {
            IList mods = (IList)fMods.GetValue(affs[i]);
            r[i] = new float[mods.Count];
            for (int k = 0; k < mods.Count; k++) r[i][k] = (float)field.GetValue(mods[k]);
        }
        return r;
    }

    static bool Same(string[] a, string[] b) { return a.Length == b.Length && !a.Where((t, i) => t != b[i]).Any(); }

    static bool SameValues(float[][] a, float[][] b)
    {
        if (a.Length != b.Length) return false;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i].Length != b[i].Length) return false;
            for (int k = 0; k < a[i].Length; k++) if (a[i][k] != b[i][k]) return false;
        }
        return true;
    }

    static bool Near(float a, float b) { return Math.Abs(a - b) <= 1e-4f * Math.Max(1f, Math.Abs(b)); }
    static string Cut(string s, int n) { return s.Length <= n ? s : s.Substring(0, n) + "..."; }

    static string Variant(float[] f)
    {
        var sb = new StringBuilder();
        foreach (float x in f) sb.Append(x == 2f ? 'D' : x == -1f ? 'N' : '=');
        return sb.Append("/-").ToString();
    }

    static List<string> Extract(byte[] data, string key)
    {
        var list = new List<string>();
        byte[] k = Encoding.UTF8.GetBytes(key);
        for (int i = 0; i + k.Length + 2 < data.Length; i++)
        {
            if (data[i] != k.Length) continue;
            bool hit = true;
            for (int j = 0; j < k.Length; j++) if (data[i + 1 + j] != k[j]) { hit = false; break; }
            if (!hit) continue;
            int p = i + 1 + k.Length, len = 0, shift = 0;
            while (p < data.Length) { int b = data[p++]; len |= (b & 0x7F) << shift; if ((b & 0x80) == 0) break; shift += 7; }
            if (len <= 0 || p + len > data.Length) continue;
            list.Add(Encoding.UTF8.GetString(data, p, len));
        }
        return list;
    }
}
