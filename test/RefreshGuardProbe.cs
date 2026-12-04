// Sonde fuer den Werte-Schutz (PoV Divine Orb 1.3.1 + PoV Mirror Well 1.1.1) im echten Server unter Mono, nur zum Testen.
// Offline unter .NET Framework laesst sich PoV 7 nicht pruefen: LootCatalog nutzt Default-Interface-Methoden
// (TypeLoadException), die nur Mono kann.
// Bau (Bibliothek, .NET Framework 4):
//   csc /nologo /target:library /out:RefreshGuardProbe.dll /r:<core>\0Harmony.dll /r:<core>\BepInEx.dll
//       /r:<Managed>\assembly_valheim.dll /r:<Managed>\UnityEngine.CoreModule.dll /r:<Managed>\netstandard.dll RefreshGuardProbe.cs
// Einsatz: nur in server-pov7\BepInEx\plugins\Senfdeckel-TEST-RefreshGuardProbe\ zusammen mit probe.fch (Kopie einer
// Charakterdatei). Laeuft einmal, sobald PoVs LootCatalog.Stamp gesetzt ist, schreibt "REFRESHPROBE"-Zeilen ins Log.
// Danach wieder entfernen.
// Je echtem pt.gear-Umschlag (nur solche, deren Werte PoV beim Laden aus der Sprosse neu setzt), ueber den echten,
// von Divine Orb gepatchten PassiveTree.Loot.AffixRefresh.Refresh:
// 1. Grundlage N: Umschlag mit altem Stempel, ohne eigene Schluessel (Schutz greift nicht).
// 2. Ohne Schutz: skalierte Werte ohne Schluessel -> PoV setzt sie zurueck (Fehlerbild, muss != N*f sein).
// 3. Spiegelbrunnen-Variante mit "senfdeckel.reflected": Ergebnis = N*f.
// 4. Corrupted Orb (Eigenschaft 0 mal 2) mit "senfdeckel.corrupted": Ergebnis = N*2 dort, sonst N.
// 5. Stempel aktuell: nichts aendert sich (exakt).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace Senfdeckel.Test
{
    [BepInPlugin("senfdeckel.test.refreshguardprobe", "Refresh Guard Probe (TEST)", "1.0.0")]
    [BepInDependency("senfdeckel.povdivineorb")]
    [BepInDependency("senfdeckel.povmirrorwell", BepInDependency.DependencyFlags.SoftDependency)]
    public class RefreshGuardProbe : BaseUnityPlugin
    {
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        static ManualLogSource log;
        static MethodInfo decode, encode, refresh;
        static FieldInfo fAffixes, fExt, fMods, fValue, fRolled, fDef;
        static PropertyInfo pStamp;
        static int fails, checks;
        float next;
        bool done;

        void Awake()
        {
            log = Logger;
            Type tEnv = Type.GetType("PassiveTree.Loot.GearEnvelope, PathOfValheiman");
            Type tCat = Type.GetType("PassiveTree.Loot.LootCatalog, PathOfValheiman");
            Type tRefresh = Type.GetType("PassiveTree.Loot.AffixRefresh, PathOfValheiman");
            if (tEnv == null || tCat == null || tRefresh == null) { log.LogError("REFRESHPROBE: PoV-7-Typen fehlen"); done = true; return; }
            Type tAffix = tEnv.GetNestedType("Affix"), tRaw = tEnv.GetNestedType("RawMod");
            decode = tEnv.GetMethod("Decode", All, null, new[] { typeof(string) }, null);
            encode = tEnv.GetMethod("Encode", All, null, Type.EmptyTypes, null);
            fAffixes = tEnv.GetField("Affixes", All); fExt = tEnv.GetField("Extensions", All);
            fMods = tAffix.GetField("Mods", All); fDef = tAffix.GetField("Def", All);
            fValue = tRaw.GetField("Value", All); fRolled = tRaw.GetField("Rolled", All);
            pStamp = tCat.GetProperty("Stamp", All);
            refresh = tRefresh.GetMethod("Refresh", All, null, new[] { typeof(ItemDrop.ItemData) }, null);
            log.LogInfo("REFRESHPROBE: bereit, wartet auf PoVs Katalog.");
        }

        void Update()
        {
            if (done || Time.time < next) return;
            next = Time.time + 2f;
            string stamp = pStamp.GetValue(null, null) as string;
            if (string.IsNullOrEmpty(stamp)) return;
            done = true;
            try { Run(stamp); }
            catch (Exception e) { log.LogError("REFRESHPROBE ABBRUCH: " + e); }
        }

        static void Check(bool ok, string what) { checks++; if (!ok) { fails++; log.LogError("REFRESHPROBE FEHLER: " + what); } }

        void Run(string stamp)
        {
            string fch = Path.Combine(Path.GetDirectoryName(Info.Location), "probe.fch");
            if (!File.Exists(fch)) { log.LogError("REFRESHPROBE: probe.fch fehlt"); return; }
            log.LogInfo("REFRESHPROBE: Katalog-Stempel " + stamp + ", Schutz aktiv: " + GuardActive());
            int tested = 0, seen = 0;
            var doneRaw = new HashSet<string>();
            foreach (string raw in Extract(File.ReadAllBytes(fch), "pt.gear"))
            {
                if (!doneRaw.Add(raw)) continue;
                seen++;
                object env0 = decode.Invoke(null, new object[] { raw });
                IList a0 = env0 != null ? (IList)fAffixes.GetValue(env0) : null;
                if (a0 == null || a0.Count < 3) continue;
                string old = WithStamp(raw, "alt");
                float[] f = Pattern(a0.Count);
                float[][] N = RunPov(old, null);
                float[][] U = RunPov(Scaled(old, f), null);
                if (N == null || U == null) continue;
                bool povTouches = false;
                for (int i = 0; i < f.Length; i++) if (f[i] != 1f && N[i].Length > 0 && !Near(U[i][0], N[i][0] * f[i])) povTouches = true;
                if (!povTouches) continue;
                tested++;
                string variant = Variant(f);

                float[][] M = RunPov(Scaled(old, f), new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } });
                for (int i = 0; i < f.Length; i++)
                    for (int k = 0; k < N[i].Length; k++)
                        Check(Near(M[i][k], N[i][k] * f[i]), "Brunnen " + variant + " Zeile " + i + " Mod " + k + ": " + M[i][k] + " soll " + (N[i][k] * f[i]));

                float[] c = new float[a0.Count];
                for (int i = 0; i < c.Length; i++) c[i] = 1f;
                c[0] = 2f;
                string def0 = (string)fDef.GetValue(a0[0]);
                float[][] C = RunPov(Scaled(old, c), new Dictionary<string, string> { { "senfdeckel.corrupted", "1|0|" + def0 + "|2" } });
                for (int i = 0; i < c.Length; i++)
                    for (int k = 0; k < N[i].Length; k++)
                        Check(Near(C[i][k], N[i][k] * c[i]), "Corrupted Zeile " + i + " Mod " + k + ": " + C[i][k] + " soll " + (N[i][k] * c[i]));

                string cur = Scaled(WithStamp(raw, stamp), f);
                float[][] before = Values(cur);
                float[][] S = RunPov(cur, new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } });
                for (int i = 0; i < f.Length; i++)
                    for (int k = 0; k < before[i].Length; k++)
                        Check(S[i][k] == before[i][k], "Stempel aktuell, Zeile " + i + " veraendert: " + before[i][k] + " -> " + S[i][k]);

                if (tested <= 2)
                {
                    log.LogInfo("REFRESHPROBE Beispiel " + tested + " (" + a0.Count + " Eigenschaften, Variante " + variant + "):");
                    for (int i = 0; i < f.Length; i++)
                        if (N[i].Length > 0)
                            log.LogInfo(string.Format(CultureInfo.InvariantCulture,
                                "REFRESHPROBE   Zeile {0}: normal {1:0.###}  x{2}  ohne Schutz {3:0.###}  mit Schutz {4:0.###}", i, N[i][0], f[i], U[i][0], M[i][0]));
                }
            }
            Check(tested > 0, "kein Umschlag geprueft");
            log.LogInfo("REFRESHPROBE: Umschlaege " + seen + ", geprueft " + tested + ", Pruefungen " + checks + ": " +
                        (fails == 0 ? "ALLE BESTANDEN" : fails + " FEHLER"));
        }

        static string GuardActive()
        {
            Type t = Type.GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin, PoVDivineOrb");
            PropertyInfo p = t != null ? t.GetProperty("RefreshGuardActive", All) : null;
            return p != null ? p.GetValue(null, null).ToString() : "unbekannt";
        }

        static float[] Pattern(int n)
        {
            var f = new float[n];
            for (int i = 0; i < n; i++) f[i] = i % 3 == 0 ? 2f : i % 3 == 1 ? -1f : 1f;
            return f;
        }

        static string Variant(float[] f)
        {
            var sb = new StringBuilder();
            foreach (float x in f) sb.Append(x == 2f ? 'D' : x == -1f ? 'N' : '=');
            return sb.Append("/-").ToString();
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
            IList affs = (IList)fAffixes.GetValue(env);
            for (int i = 0; i < affs.Count && i < f.Length; i++)
                foreach (object m in (IList)fMods.GetValue(affs[i]))
                {
                    fValue.SetValue(m, (float)fValue.GetValue(m) * f[i]);
                    fRolled.SetValue(m, (float)fRolled.GetValue(m) * f[i]);
                }
            return (string)encode.Invoke(env, null);
        }

        static float[][] Values(string raw)
        {
            object env = decode.Invoke(null, new object[] { raw });
            IList affs = (IList)fAffixes.GetValue(env);
            var r = new float[affs.Count][];
            for (int i = 0; i < affs.Count; i++)
            {
                IList mods = (IList)fMods.GetValue(affs[i]);
                r[i] = new float[mods.Count];
                for (int k = 0; k < mods.Count; k++) r[i][k] = (float)fValue.GetValue(mods[k]);
            }
            return r;
        }

        static float[][] RunPov(string raw, Dictionary<string, string> extra)
        {
            var it = new ItemDrop.ItemData();
            it.m_shared = new ItemDrop.ItemData.SharedData();
            it.m_shared.m_name = "$test_ring";
            it.m_customData = new Dictionary<string, string>();
            it.m_customData["pt.gear"] = raw;
            if (extra != null) foreach (var kv in extra) it.m_customData[kv.Key] = kv.Value;
            try { refresh.Invoke(null, new object[] { it }); }
            catch (Exception e) { log.LogWarning("REFRESHPROBE: PoV Refresh wirft: " + (e.InnerException ?? e)); return null; }
            return Values(it.m_customData["pt.gear"]);
        }

        static bool Near(float a, float b) { return Math.Abs(a - b) <= 1e-4f * Math.Max(1f, Math.Abs(b)); }

        // pt.gear-Werte aus der Charakterdatei (Valheim-ZPackage: Laenge als 7-Bit-Varint vor UTF-8-Text).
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
}
