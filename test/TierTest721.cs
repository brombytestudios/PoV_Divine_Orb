// Offline-Pruefung von PoV Divine Orb gegen PoV 7.2 (Affix-Stufen T3/T2/T1 wuerfeln jetzt), 06.12.2026.
// PoV 7.2: LootCatalog.TierDef.Allows schliesst die reservierten Stufen T1-T3 (TierNames.Reserved) nicht mehr aus; der Katalog
// gibt ihnen Gewicht 25/10/4 ab Itemlevel 181/246/320 (Spannen unveraendert). Essenzen, Verzaubern und Runen-Stufe-heben
// bleiben bei T4. Echte Items mit T1-T3 gibt es in der Test-Charakterdatei noch nicht; der Test stellt sie aus echten
// pt.gear-Umschlaegen her (Stufe auf T1/T2/T3 gesetzt, Wurf mitgezogen) und laesst PoVs AffixRefresh.Refresh sie normieren.
// Bau (x64, .NET Framework 4), wie Pov712Test.cs:
//   csc -nologo -target:exe -platform:x64 -out:TierTest721.exe -r:<core>\0Harmony.dll -r:<core>\BepInEx.dll
//       -r:<Managed>\assembly_valheim.dll -r:<Managed>\UnityEngine.CoreModule.dll -r:<Managed>\netstandard.dll TierTest721.cs
// Aufruf: TierTest721.exe "<core>;<managed-patched>;<Managed>;<PoV-Ordner>" <PathOfValheiman.dll> <PoVDivineOrb.dll> <Kopie.fch>
// Prueft:
//  A. Voraussetzung: Stufen T1-T3 im Katalog; TierDef.Allows(MinLevel) (7.2: ja; vorher: nein) und Gewicht.
//  B. PoVs Refresh mit T1-T3-Umschlaegen (alter Stempel): Stufe bleibt, Werte liegen in der Spanne, zweiter Lauf aendert nichts.
//  C. Werte-Schutz des Orbs mit T1-T3: Brunnen-Faktoren (x2, x-1), Corrupted-Faktor 2 und 5 (Config-Grenze), Looking-Glass-
//     Anhang, aktueller Stempel; ohne Schutz klemmt PoV (Beleg, dass der Test greift).
//  D. Corrupted Orb: Kandidaten und rote Zeile haengen nicht an der Stufe (T1-T3-Umschlag = Original).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;

static class TierTest721
{
    static string[] dirs;
    static int bad, checks;
    static readonly List<string> logLines = new List<string>();
    const BindingFlags S = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static Type plug;
    static MethodInfo decode, encode, mFind, mTierOf, mAllows, mTagsOf, mMultFor;
    static FieldInfo fTarget, fDefMods, fAffs, fExt, fMods, fDef, fTier, fPlace, fVal, fRol, fTMin, fTMax, fTStep, fTMinLevel, fTWeight, fTId, fTiers;

    static void Check(bool ok, string what)
    {
        checks++;
        if (!ok) { bad++; System.Console.WriteLine("FEHLER: " + what); }
    }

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
        catch (Exception e) { System.Console.WriteLine("ABBRUCH " + e); return 2; }
    }

    static object Call(string name, params object[] args) { return plug.GetMethod(name, S).Invoke(null, args); }
    static void Set(string field, object v) { plug.GetField(field, S).SetValue(null, v); }

    static int Run(string povPath, string ourPath, string fch)
    {
        Assembly.LoadFrom(povPath);
        Assembly our = Assembly.LoadFrom(ourPath);
        plug = our.GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin", true);
        System.Console.WriteLine("Divine Orb " + plug.GetField("PluginVersion", S).GetValue(null) + " gegen " + povPath);
        ManualLogSource src = new ManualLogSource("Orb");
        src.LogEvent += (s, e) => { string l = "[" + e.Level + "] " + e.Data; logLines.Add(l); if (!l.Contains("uebernommene Eigenschaft")) System.Console.WriteLine("  " + l); };
        Set("log", src);
        var failed = new List<string>();
        Check((bool)Call("Resolve", failed) && failed.Count == 0, "Resolve: " + string.Join(", ", failed.ToArray()));

        Type tCat = AccessTools.TypeByName("PassiveTree.Loot.LootCatalog"), tEnv = AccessTools.TypeByName("PassiveTree.Loot.GearEnvelope");
        Type tRefresh = AccessTools.TypeByName("PassiveTree.Loot.AffixRefresh");
        Type tAffDef = AccessTools.Inner(tCat, "AffixDef"), tTierDef = AccessTools.Inner(tCat, "TierDef");
        Type tAff = AccessTools.Inner(tEnv, "Affix"), tRaw = AccessTools.Inner(tEnv, "RawMod");
        decode = AccessTools.Method(tEnv, "Decode", new[] { typeof(string) }); encode = AccessTools.Method(tEnv, "Encode", Type.EmptyTypes);
        fAffs = AccessTools.Field(tEnv, "Affixes"); fExt = AccessTools.Field(tEnv, "Extensions");
        fMods = AccessTools.Field(tAff, "Mods"); fDef = AccessTools.Field(tAff, "Def"); fTier = AccessTools.Field(tAff, "Tier"); fPlace = AccessTools.Field(tAff, "Place");
        fVal = AccessTools.Field(tRaw, "Value"); fRol = AccessTools.Field(tRaw, "Rolled");
        mFind = AccessTools.Method(tCat, "Find", new[] { typeof(string) }); mTierOf = AccessTools.Method(tAffDef, "Tier", new[] { typeof(string) });
        fTiers = AccessTools.Field(tAffDef, "Tiers");
        fTId = AccessTools.Field(tTierDef, "Id"); fTMin = AccessTools.Field(tTierDef, "Min"); fTMax = AccessTools.Field(tTierDef, "Max"); fTStep = AccessTools.Field(tTierDef, "Step");
        fTMinLevel = AccessTools.Field(tTierDef, "MinLevel"); fTWeight = AccessTools.Field(tTierDef, "Weight"); mAllows = AccessTools.Method(tTierDef, "Allows", new[] { typeof(int) });
        MethodInfo refresh = AccessTools.Method(tRefresh, "Refresh", new[] { typeof(ItemDrop.ItemData) });
        mTagsOf = AccessTools.Method(AccessTools.TypeByName("PassiveTree.Loot.ItemTags"), "Of", new[] { typeof(ItemDrop.ItemData) });
        Type tTags = AccessTools.TypeByName("PassiveTree.Loot.ItemTags"), tTarget = AccessTools.Inner(tCat, "Target");
        mMultFor = AccessTools.Method(AccessTools.TypeByName("PassiveTree.Loot.LootRoller"), "MultFor", new[] { tAffDef, tTags, tTarget });
        fTarget = AccessTools.Field(tAff, "Target");
        fDefMods = AccessTools.Field(tAffDef, "Mods");
        AccessTools.Method(tCat, "Load").Invoke(null, null);
        string stamp = AccessTools.PropertyGetter(tCat, "Stamp").Invoke(null, null) as string;
        System.Console.WriteLine("  Katalog-Stempel: " + stamp);
        Check(!string.IsNullOrEmpty(stamp), "kein Katalog-Stempel");

        // ---------------------------------------------------------------- A
        System.Console.WriteLine("--- A. Stufen T1-T3 im Katalog");
        IList defs = (IList)AccessTools.Field(tCat, "Affixes").GetValue(null);
        int withHigh = 0, allowed = 0, weighted = 0;
        foreach (object d in defs)
        {
            IList tiers = fTiers.GetValue(d) as IList;
            if (tiers == null) continue;
            bool any = false;
            foreach (object t in tiers)
            {
                string id = (string)fTId.GetValue(t);
                if (id != "T1" && id != "T2" && id != "T3") continue;
                any = true;
                int lvl = Math.Max(1, (int)fTMinLevel.GetValue(t));
                if ((bool)mAllows.Invoke(t, new object[] { lvl })) allowed++;
                if ((float)fTWeight.GetValue(t) > 0f) weighted++;
            }
            if (any) withHigh++;
        }
        System.Console.WriteLine("  Eigenschaften mit T1-T3: " + withHigh + ", Stufen T1-T3 mit Allows(MinLevel) = true: " + allowed + ", mit Gewicht > 0: " + weighted);
        Check(withHigh > 0, "keine Eigenschaft mit T1-T3 im Katalog");

        // ---------------------------------------------------------------- B, C
        System.Console.WriteLine("--- B/C. Refresh und Werte-Schutz mit T1-T3");
        Set("mCatalogStamp", AccessTools.PropertyGetter(tCat, "Stamp"));
        Set("fEnvExtensions", fExt);
        MethodInfo pre = plug.GetMethod("RefreshPrefix", S), post = plug.GetMethod("RefreshPostfix", S);
        Func<ItemDrop.ItemData, float[]> well = it =>
        {
            string r;
            if (it.m_customData == null || !it.m_customData.TryGetValue("senfdeckel.reflected", out r) || !r.StartsWith("1|")) return null;
            string v = r.Substring(2);
            int n = v.Length - 2;
            var f = new float[n];
            for (int i = 0; i < n; i++) f[i] = v[i] == 'D' ? 2f : v[i] == 'N' ? -1f : 1f;
            return f;
        };
        Call("AddRefreshFactors", well);
        Func<string, Dictionary<string, string>, bool, string> runPov = (raw, extra, guard) =>
        {
            var it = NewItem(raw);
            if (extra != null) foreach (var kv in extra) it.m_customData[kv.Key] = kv.Value;
            object[] pa = { it, null };
            if (guard) pre.Invoke(null, pa);
            refresh.Invoke(null, new object[] { it });
            if (guard) post.Invoke(null, new object[] { it, pa[1] });
            return it.m_customData["pt.gear"];
        };
        int seen = 0, tested = 0, legendary = 0, tierCount = 0, inSpan = 0;
        var perTier = new Dictionary<string, int> { { "T1", 0 }, { "T2", 0 }, { "T3", 0 } };
        var doneRaw = new HashSet<string>();
        var tRaws = new List<KeyValuePair<string, string>>();   // (Original, T-Umschlag nach PoVs Normierung, aktueller Stempel)
        foreach (string raw in Extract(File.ReadAllBytes(fch), "pt.gear"))
        {
            if (!doneRaw.Add(raw)) continue;
            seen++;
            IList a0 = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { raw }));
            if (a0 == null || a0.Count < 3) continue;
            int shifted;
            string high = TierShift(WithStamp(raw, "alt"), out shifted);
            if (shifted == 0) continue;
            // B: PoV normiert die T-Umschlaege; Stufe bleibt, Wurf in der Spanne, zweiter Lauf aendert nichts
            string norm = runPov(high, null, false);
            IList na = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { norm }));
            for (int i = 0; i < na.Count; i++)
            {
                string want = (string)fTier.GetValue(((IList)fAffs.GetValue(decode.Invoke(null, new object[] { high })))[i]);
                string got = (string)fTier.GetValue(na[i]);
                Check(got == want, "Stufe nach Refresh " + got + " statt " + want);
                if (perTier.ContainsKey(got))
                {
                    perTier[got]++;
                    tierCount++;
                    // Wurf = Final(Min + Step * Sprosse, Itemfaktor, Step) wie in PoVs Refresh: geteilt durch den Faktor in [Min, Max]
                    object defObj = mFind.Invoke(null, new object[] { (string)fDef.GetValue(na[i]) });
                    object td = mTierOf.Invoke(defObj, new object[] { got });
                    float lo = (float)fTMin.GetValue(td), hi = (float)fTMax.GetValue(td), st = (float)fTStep.GetValue(td);
                    float mult = (float)mMultFor.Invoke(null, new object[] { defObj, mTagsOf.Invoke(null, new object[] { NewItem(norm) }), fTarget.GetValue(na[i]) });
                    foreach (object m in (IList)fMods.GetValue(na[i]))
                    {
                        float x = (float)fRol.GetValue(m);
                        if (Math.Abs(mult - 1f) > 1e-5f && Math.Abs(mult) > 1e-5f) x /= mult;
                        bool ok = x >= lo - st * 0.51f && x <= hi + st * 0.51f;
                        Check(ok, string.Format(CultureInfo.InvariantCulture, "{0} {1}: Wurf {2} (Faktor {3}) ausserhalb {4}..{5}", fDef.GetValue(na[i]), got, fRol.GetValue(m), mult, lo, hi));
                        if (ok) inSpan++;
                    }
                }
            }
            string norm2 = runPov(WithStamp(norm, "alt"), null, false);
            float[][] v1 = Values(norm), v2 = Values(norm2);
            bool same = true;
            for (int i = 0; i < v1.Length; i++) for (int k = 0; k < v1[i].Length; k++) if (!Near(v1[i][k], v2[i][k])) same = false;
            Check(same, "zweiter Refresh aendert T-Werte");
            tRaws.Add(new KeyValuePair<string, string>(raw, WithStamp(norm, stamp)));

            // C: wie Pov712Test Abschnitt E, nur mit T1-T3
            string old = WithStamp(norm, "alt");
            float[] f = new float[a0.Count];
            for (int i = 0; i < f.Length; i++) f[i] = i % 3 == 0 ? 2f : i % 3 == 1 ? -1f : 1f;
            float[][] N = Values(runPov(old, null, true));
            float[][] U = Values(runPov(Scaled(old, f), null, true));
            bool povTouches = false;
            for (int i = 0; i < f.Length; i++) if (f[i] != 1f && N[i].Length > 0 && !Near(U[i][0], N[i][0] * f[i])) povTouches = true;
            if (!povTouches) continue;
            tested++;
            var sb = new StringBuilder();
            foreach (float x in f) sb.Append(x == 2f ? 'D' : x == -1f ? 'N' : '=');
            string variant = sb.Append("/-").ToString();
            float[][] M = Values(runPov(Scaled(old, f), new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } }, true));
            for (int i = 0; i < f.Length; i++) for (int k = 0; k < N[i].Length; k++)
                Check(Near(M[i][k], N[i][k] * f[i]), "Brunnen Zeile " + i + ": " + M[i][k] + " soll " + N[i][k] * f[i]);
            foreach (float cf in new[] { 2f, 5f })
            {
                float[] c = new float[a0.Count];
                for (int i = 0; i < c.Length; i++) c[i] = 1f;
                c[0] = cf;
                string def0 = (string)fDef.GetValue(((IList)fAffs.GetValue(decode.Invoke(null, new object[] { old })))[0]);
                float[][] C = Values(runPov(Scaled(old, c), new Dictionary<string, string> { { "senfdeckel.corrupted", "1|0|" + def0 + "|" + cf.ToString(CultureInfo.InvariantCulture) } }, true));
                for (int i = 0; i < c.Length; i++) for (int k = 0; k < N[i].Length; k++)
                    Check(Near(C[i][k], N[i][k] * c[i]), "Corrupted x" + cf + " Zeile " + i + ": " + C[i][k] + " soll " + N[i][k] * c[i]);
            }
            string lg = AppendReflected(tAff, Scaled(old, f));
            if (lg != null)
            {
                legendary++;
                int logBefore = logLines.Count;
                float[][] L = Values(runPov(lg, new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } }, true));
                Check(L.Length == f.Length + 1, "Looking-Glass: " + L.Length + " Eigenschaften");
                for (int i = 0; i < f.Length; i++) for (int k = 0; k < N[i].Length; k++)
                    Check(Near(L[i][k], N[i][k] * f[i]), "Looking-Glass Zeile " + i + ": " + L[i][k] + " soll " + N[i][k] * f[i]);
                bool diag = false;
                for (int i = logBefore; i < logLines.Count; i++) if (logLines[i].Contains("uebernommene Eigenschaft")) diag = true;
                Check(diag, "Looking-Glass: Diagnosezeile fehlt");
            }
            string cur = Scaled(WithStamp(norm, stamp), f);
            float[][] B0 = Values(cur);
            float[][] S0 = Values(runPov(cur, new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } }, true));
            for (int i = 0; i < f.Length; i++) for (int k = 0; k < B0[i].Length; k++)
                Check(S0[i][k] == B0[i][k], "Stempel aktuell, Zeile " + i + " veraendert");
            if (tested == 1)
            {
                IList ta = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { old }));
                for (int i = 0; i < f.Length; i++)
                    if (N[i].Length > 0)
                        System.Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "  Beispiel Zeile {0} ({1} {2}): normal {3:0.###} x{4} ohne Schutz {5:0.###} mit Schutz {6:0.###}",
                            i, fDef.GetValue(ta[i]), fTier.GetValue(ta[i]), N[i][0], f[i], U[i][0], M[i][0]));
            }
        }
        System.Console.WriteLine("  Umschlaege " + seen + ", mit T1-T3 " + tRaws.Count + " (Eigenschaften T1 " + perTier["T1"] + ", T2 " + perTier["T2"] + ", T3 " + perTier["T3"] +
                                 ", Wuerfe in der Spanne " + inSpan + "), Werte-Schutz geprueft " + tested + ", davon Looking-Glass " + legendary);
        Check(tRaws.Count > 0 && tested > 0, "kein T1-T3-Umschlag geprueft");
        Check(perTier["T1"] > 0 && perTier["T2"] > 0 && perTier["T3"] > 0, "nicht alle Stufen T1-T3 geprueft");

        // ---------------------------------------------------------------- D
        System.Console.WriteLine("--- D. Corrupted Orb: Kandidaten und rote Zeile unabhaengig von der Stufe");
        int dTested = 0;
        foreach (var kv in tRaws)
        {
            List<int> c0 = (List<int>)Call("CorruptCandidates", NewItem(kv.Key));
            List<int> c1 = (List<int>)Call("CorruptCandidates", NewItem(kv.Value));
            Check(string.Join(",", c0) == string.Join(",", c1), "Kandidaten " + string.Join(",", c0) + " vs. T " + string.Join(",", c1));
            if (c1.Count == 0) continue;
            int idx = c1[c1.Count - 1];
            IList affs = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { kv.Value }));
            string tag = "1|" + idx + "|" + fDef.GetValue(affs[idx]) + "|2";
            var i0 = NewItem(kv.Key); i0.m_customData["senfdeckel.corrupted"] = tag;
            var i1 = NewItem(kv.Value); i1.m_customData["senfdeckel.corrupted"] = tag;
            Check((int)Call("CorruptRowOffset", i0) == (int)Call("CorruptRowOffset", i1), "rote Zeile haengt an der Stufe");
            dTested++;
        }
        System.Console.WriteLine("  Umschlaege verglichen: " + dTested);
        Check(dTested > 0, "D: nichts verglichen");

        System.Console.WriteLine((bad == 0 ? "ALLE PRUEFUNGEN BESTANDEN" : bad + " FEHLER") + " (" + checks + " Pruefungen)");
        return bad == 0 ? 0 : 1;
    }

    // Setzt Eigenschaft i auf T1/T2/T3 (reihum), falls die Eigenschaft diese Stufe kennt; Wurf und Wert im Verhaeltnis der
    // Spannen-Hoechstwerte mitgezogen (PoVs Refresh normiert danach auf eine Sprosse der neuen Stufe).
    static string TierShift(string raw, out int shifted)
    {
        shifted = 0;
        object env = decode.Invoke(null, new object[] { raw });
        IList affs = (IList)fAffs.GetValue(env);
        for (int i = 0; i < affs.Count; i++)
        {
            object a = affs[i];
            object def = mFind.Invoke(null, new object[] { (string)fDef.GetValue(a) });
            if (def == null) continue;
            string want = "T" + (1 + (i % 3));
            object tNew = mTierOf.Invoke(def, new object[] { want });
            object tOld = mTierOf.Invoke(def, new object[] { (string)fTier.GetValue(a) });
            if (tNew == null || tOld == null || (float)fTStep.GetValue(tNew) <= 0f) continue;
            // nur Eigenschaften, die PoVs Refresh auch normiert (gleiche Zahl Mods wie die Definition)
            if (((IList)fDefMods.GetValue(def)).Count != ((IList)fMods.GetValue(a)).Count) continue;
            float oldMax = (float)fTMax.GetValue(tOld), newMax = (float)fTMax.GetValue(tNew);
            float r = oldMax != 0f ? newMax / oldMax : 1f;
            foreach (object m in (IList)fMods.GetValue(a))
            {
                fVal.SetValue(m, (float)fVal.GetValue(m) * r);
                fRol.SetValue(m, (float)fRol.GetValue(m) * r);
            }
            fTier.SetValue(a, want);
            shifted++;
        }
        return (string)encode.Invoke(env, null);
    }

    static ItemDrop.ItemData NewItem(string raw)
    {
        var it = new ItemDrop.ItemData();
        it.m_shared = new ItemDrop.ItemData.SharedData();
        it.m_shared.m_name = "$test_item";
        it.m_customData = new Dictionary<string, string>();
        it.m_customData["pt.gear"] = raw; it.m_customData["pt.born"] = "2"; /* ab PoV 7.4.0: Item gilt als unter 7.4.0 entstanden (Identify.Current); 7.3.0 stoert die Marke nicht */
        return it;
    }

    static string WithStamp(string raw, string s)
    {
        object env = decode.Invoke(null, new object[] { raw });
        string[] ext = (string[])fExt.GetValue(env);
        if (ext == null || ext.Length < 2)
        {
            var n = new string[Math.Max(2, ext != null ? ext.Length : 0)];
            if (ext != null) ext.CopyTo(n, 0);
            ext = n;
            fExt.SetValue(env, ext);
        }
        ext[1] = s;
        return (string)encode.Invoke(env, null);
    }

    static string Scaled(string raw, float[] f)
    {
        object env = decode.Invoke(null, new object[] { raw });
        IList affs = (IList)fAffs.GetValue(env);
        for (int i = 0; i < affs.Count && i < f.Length; i++)
            foreach (object m in (IList)fMods.GetValue(affs[i]))
            {
                fVal.SetValue(m, (float)fVal.GetValue(m) * f[i]);
                fRol.SetValue(m, (float)fRol.GetValue(m) * f[i]);
            }
        return (string)encode.Invoke(env, null);
    }

    // Wie ReflectionRecipe.Forge: Kopie der ersten Eigenschaft mit Place = 2 (Reflected) hinten anhaengen.
    static string AppendReflected(Type tAff, string raw)
    {
        object env = decode.Invoke(null, new object[] { raw });
        IList affs = (IList)fAffs.GetValue(env);
        object src = affs[0];
        object copy = Activator.CreateInstance(tAff);
        foreach (FieldInfo f in tAff.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) f.SetValue(copy, f.GetValue(src));
        IList mods = (IList)Activator.CreateInstance(fMods.FieldType);
        foreach (object m in (IList)fMods.GetValue(src))
            mods.Add(m.GetType().GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(m, null));
        fMods.SetValue(copy, mods);
        fPlace.SetValue(copy, Enum.ToObject(fPlace.FieldType, 2));
        affs.Add(copy);
        string outRaw = (string)encode.Invoke(env, null);
        IList back = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { outRaw }));
        if (back.Count != affs.Count || Convert.ToInt32(fPlace.GetValue(back[back.Count - 1])) != 2) return null;   // PoV 7.0.2: kein Reflected
        return outRaw;
    }

    static float[][] Values(string raw)
    {
        IList affs = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { raw }));
        var r = new float[affs.Count][];
        for (int i = 0; i < affs.Count; i++)
        {
            IList mods = (IList)fMods.GetValue(affs[i]);
            r[i] = new float[mods.Count];
            for (int k = 0; k < mods.Count; k++) r[i][k] = (float)fVal.GetValue(mods[k]);
        }
        return r;
    }

    static bool Near(float a, float b) { return Math.Abs(a - b) <= 1e-4f * Math.Max(1f, Math.Abs(b)); }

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
