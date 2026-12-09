// Offline-Pruefung der farbigen Tooltip-Kopfzeile von PoV Divine Orb (rot, ab 1.3.4) und PoV Mirror Well (lila, ab 1.2.3)
// gegen echtes PoV 7.4.0 und 7.3.0 unter .NET Framework, mit echtem Harmony (08.12.2026, Docs\DivineOrb-MirrorWell-PoV740.md).
// Anlass: PoV 7.4.0 zeichnet den Kopf in ItemTooltip.Show je nach Stil mit CardHeading (PoV 2.0) oder ClassicCrest (PoV);
// Crest gibt es noch, aber nur als Huelle ohne Aufrufer. Ein Patch auf Crest bindet weiter und wirkt nie.
//  A. PoV: welche Kopf-Methoden gibt es, welche ruft Show (IL). 7.4.0: CardHeading und ClassicCrest, Crest nicht.
//  B. Je Plugin: HeadTargets liefert genau die von Show gerufenen Methoden, nichts fehlt; jede liest die Stil-Farben
//     Name, Label und Rail (sonst haette der Farbtausch dort keine Wirkung); die Felder fuer den Tausch sind da.
//  C. Echtes Harmony: Red.Patch / Purple.Patch wie in Awake. Je Kopf-Methode genau ein Prefix (CrestPrefix) und ein
//     Finalizer (CrestFinalizer) je Plugin, Head mit HeadPostfix, ArtBox mit ArtBoxPrefix, beim Brunnen RarityLabel mit
//     LabelPostfix; nichts an einer Methode, die Show nicht ruft; Startzeile "Tooltip-Kopf eingehakt" im Log.
//  D. Fehlende Ziele (nachgebaute Typen): keine Methode -> leere Liste, kein Fehler; nur eine der beiden neuen -> diese
//     eine plus Eintrag in missing; alte Form -> Crest; neue und alte zugleich -> nur die neuen. Divine Orb zusaetzlich:
//     Red.Patch gegen einen Typ ohne Kopf-Methoden meldet die Kopfzeile in failed und wirft nicht.
// Aeltere Fassungen (Divine Orb bis 1.3.3, Mirror Well bis 1.2.2, ohne HeadTargets) gelten als "fest auf Crest": gegen 7.4.0
// meldet B dann die tote Stelle (Gegenprobe). Der Farbtausch selbst (Prefix/Finalizer zur Laufzeit) braucht Unity-Nativcode
// und laeuft nur im Spiel.
// Bau (x64, .NET Framework 4):
//   csc -nologo -target:exe -platform:x64 -out:KopfTest740.exe -r:<core>\BepInEx.dll -r:<core>\0Harmony.dll
//       -r:<Managed>\assembly_valheim.dll -r:<Managed>\UnityEngine.CoreModule.dll -r:<Managed>\netstandard.dll KopfTest740.cs
// Aufruf: KopfTest740.exe "<core>;<managed-patched>;<Managed>;<PoV-Ordner>;<Jotunn-Ordner>;<SeneaL-API-Ordner>"
//         <PathOfValheiman.dll> <PoVDivineOrb.dll oder -> <PoVMirrorWell.dll oder ->
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

static class KopfTest740
{
    static string[] dirs;
    static int bad, checks;
    static readonly List<string> logLines = new List<string>();
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    const string OrbGuid = "senfdeckel.povdivineorb", MwGuid = "senfdeckel.povmirrorwell";
    static readonly string[] HeadNames = { "CardHeading", "ClassicCrest", "Crest" };

    static void Check(bool ok, string what) { checks++; if (!ok) { bad++; System.Console.WriteLine("FEHLER: " + what); } }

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
        try { return Run(a[1], a[2] == "-" ? null : a[2], a[3] == "-" ? null : a[3]); }
        catch (Exception e) { System.Console.WriteLine("ABBRUCH " + e); return 2; }
    }

    static ManualLogSource Src(string name)
    {
        var src = new ManualLogSource(name);
        src.LogEvent += (s, e) => { string l = "[" + name + " " + e.Level + "] " + e.Data; logLines.Add(l); System.Console.WriteLine("  " + l); };
        return src;
    }

    static MethodInfo Own(Type t, string name, params Type[] sig)
    {
        return t == null ? null : t.GetMethod(name, All | BindingFlags.DeclaredOnly, null, sig, null);
    }

    static string Owners(Patches p)
    {
        if (p == null) return "(kein Patch)";
        return "Prefix [" + string.Join(", ", p.Prefixes.Select(x => x.owner + ":" + x.PatchMethod.Name).ToArray()) + "] Postfix [" +
               string.Join(", ", p.Postfixes.Select(x => x.owner + ":" + x.PatchMethod.Name).ToArray()) + "] Finalizer [" +
               string.Join(", ", p.Finalizers.Select(x => x.owner + ":" + x.PatchMethod.Name).ToArray()) + "]";
    }

    static int Has(IEnumerable<Patch> list, string owner, string method)
    {
        return list.Count(x => x.owner == owner && x.PatchMethod.Name == method);
    }

    class Plug
    {
        public string Name, Guid, Colour, Version;
        public Type Holder;            // Red bzw. Purple
        public bool Fixed;             // alte Fassung ohne HeadTargets: fest auf Crest
        public List<MethodInfo> Heads = new List<MethodInfo>();
        public List<string> Missing = new List<string>();
    }

    static int Run(string povPath, string orbPath, string wellPath)
    {
        Assembly pov = Assembly.LoadFrom(povPath);
        System.Console.WriteLine("PoV " + pov.GetName().Version + " (" + povPath + ")");

        // ---------------------------------------------------------------- A. PoV
        System.Console.WriteLine("--- A. Kopf-Methoden in PoV");
        Type tTip = AccessTools.TypeByName("PassiveTree.UI.ItemTooltip");
        Type tSheet = tTip != null ? tTip.GetNestedType("Sheet", All) : null, tModel = tTip != null ? tTip.GetNestedType("Model", All) : null;
        Type tRarity = AccessTools.TypeByName("PassiveTree.Rarity");
        Type tStyle = tRarity != null ? tRarity.GetNestedType("Style", All) : null;
        Check(tTip != null && tSheet != null && tModel != null && tStyle != null, "ItemTooltip, Sheet, Model oder Rarity.Style fehlt");
        if (tTip == null || tSheet == null || tModel == null || tStyle == null) return Done();
        Type[] sig = { tSheet, tModel };
        MethodInfo show = Own(tTip, "Show", sig);
        Check(show != null, "ItemTooltip.Show(Sheet, Model) fehlt");
        var shown = new Dictionary<int, int>();   // MetadataToken -> IL-Stelle in Show
        if (show != null)
        {
            List<CodeInstruction> il = PatchProcessor.GetOriginalInstructions(show);
            for (int i = 0; i < il.Count; i++)
            {
                MethodBase mb = il[i].operand as MethodBase;
                if (mb != null && mb.DeclaringType == tTip && !shown.ContainsKey(mb.MetadataToken)) shown[mb.MetadataToken] = i;
            }
        }
        var exists = new Dictionary<string, MethodInfo>();
        var live = new List<string>();
        foreach (string n in HeadNames)
        {
            MethodInfo m = Own(tTip, n, sig);
            if (m == null) { System.Console.WriteLine("  " + n + ": gibt es nicht"); continue; }
            exists[n] = m;
            bool called = shown.ContainsKey(m.MetadataToken);
            if (called) live.Add(n);
            ParameterInfo[] ps = m.GetParameters();
            System.Console.WriteLine("  " + n + "(" + ps[0].ParameterType.Name + " " + ps[0].Name + ", " + ps[1].ParameterType.Name + " " + ps[1].Name + "): " +
                                     (called ? "von Show gerufen (IL-Stelle " + shown[m.MetadataToken] + ")" : "von Show NICHT gerufen"));
            Check(ps[1].Name == "m", n + ": zweiter Parameter heisst " + ps[1].Name + " statt m (der Prefix bindet per Name)");
        }
        bool v2 = exists.ContainsKey("CardHeading");
        Type tLayout = tTip.GetNestedType("Layout", All);
        if (v2)
        {
            Check(live.Contains("CardHeading") && live.Contains("ClassicCrest") && !live.Contains("Crest"),
                  "7.4.0-Aufbau erwartet: Show ruft CardHeading und ClassicCrest, nicht Crest; gerufen: " + string.Join(", ", live.ToArray()));
            Check(tLayout != null && tLayout.IsEnum && string.Join(",", Enum.GetNames(tLayout)) == "Vanilla,PoV,PoV2",
                  "ItemTooltip.Layout soll Vanilla, PoV, PoV2 sein: " + (tLayout != null ? string.Join(",", Enum.GetNames(tLayout)) : "fehlt"));
            Check(AccessTools.PropertyGetter(tTip, "CardsV2") != null && AccessTools.PropertyGetter(tTip, "Wanted") != null, "ItemTooltip.CardsV2 / Wanted fehlt");
        }
        else Check(live.Count == 1 && live[0] == "Crest", "Aufbau bis 7.3.0 erwartet: Show ruft nur Crest; gerufen: " + string.Join(", ", live.ToArray()));
        Check(live.Count > 0, "Show ruft keine bekannte Kopf-Methode");

        foreach (string f in new[] { "Name", "Label", "Rail", "RailLow", "Wash" })
        {
            FieldInfo fi = tStyle.GetField(f, All);
            Check(fi != null && fi.FieldType.FullName == "UnityEngine.Color", "Rarity.Style." + f + " (Color) fehlt");
        }
        Check(tRarity.GetField("All", All) != null && tModel.GetField("Rare", All) != null, "Rarity.All oder Model.Rare fehlt");
        foreach (string n in live)
        {
            var reads = new HashSet<string>();
            foreach (CodeInstruction ci in PatchProcessor.GetOriginalInstructions(exists[n]))
            {
                FieldInfo fi = ci.operand as FieldInfo;
                if (fi != null && fi.DeclaringType == tStyle) reads.Add(fi.Name);
            }
            System.Console.WriteLine("  " + n + " liest aus dem Stil: " + string.Join(", ", reads.OrderBy(x => x).ToArray()));
            Check(reads.Contains("Name") && reads.Contains("Label") && reads.Contains("Rail"), n + " liest Name/Label/Rail nicht mehr aus dem Stil: der Farbtausch haette dort keine Wirkung");
        }

        // ---------------------------------------------------------------- Plugins
        var plugs = new List<Plug>();
        Type orb = null;
        if (orbPath != null)
        {
            orb = Assembly.LoadFrom(orbPath).GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin", true);
            orb.GetField("log", All).SetValue(null, Src("Orb"));
            var failed = new List<string>();
            bool ok = (bool)orb.GetMethod("Resolve", All).Invoke(null, new object[] { failed });
            Check(ok, "Divine Orb Resolve: " + string.Join(", ", failed.ToArray()));
            plugs.Add(new Plug { Name = "Divine Orb", Guid = OrbGuid, Colour = "Rot", Holder = orb.GetNestedType("Red", All),
                                 Version = (string)orb.GetField("PluginVersion", All).GetRawConstantValue() });
        }
        if (wellPath != null)
        {
            Assembly wa = Assembly.LoadFrom(wellPath);
            Type well = wa.GetType("Senfdeckel.PoVMirrorWell.PoVMirrorWellPlugin", true);
            well.GetField("Log", All).SetValue(null, Src("Well"));
            plugs.Add(new Plug { Name = "Mirror Well", Guid = MwGuid, Colour = "Lila", Holder = wa.GetType("Senfdeckel.PoVMirrorWell.Purple", true),
                                 Version = (string)well.GetField("PluginVersion", All).GetRawConstantValue() });
        }

        // ---------------------------------------------------------------- B. Auswahl der Ziele
        System.Console.WriteLine("--- B. Kopf-Ziele je Plugin");
        foreach (Plug p in plugs)
        {
            MethodInfo ht = p.Holder.GetMethod("HeadTargets", All);
            p.Fixed = ht == null;
            if (ht != null) p.Heads = (List<MethodInfo>)ht.Invoke(null, new object[] { tTip, tSheet, tModel, p.Missing });
            else if (exists.ContainsKey("Crest")) p.Heads.Add(exists["Crest"]);
            string[] names = p.Heads.Select(x => x.Name).ToArray();
            System.Console.WriteLine("  " + p.Name + " " + p.Version + (p.Fixed ? " (ohne HeadTargets, fest auf Crest)" : "") + ": " + string.Join(", ", names) +
                                     (p.Missing.Count > 0 ? "; fehlt: " + string.Join("; ", p.Missing.ToArray()) : ""));
            Check(p.Missing.Count == 0, p.Name + ": fehlende Kopf-Ziele " + string.Join("; ", p.Missing.ToArray()));
            foreach (MethodInfo m in p.Heads)
                Check(shown.ContainsKey(m.MetadataToken), p.Name + ": Kopf-Ziel ItemTooltip." + m.Name + " wird von Show nicht gerufen (tote Stelle, Kopf bliebe in PoVs Farbe)");
            foreach (string n in live)
                Check(names.Contains(n), p.Name + ": Show ruft " + n + ", " + p.Colour + " ist dort nicht eingehakt");
        }

        // ---------------------------------------------------------------- C. echtes Harmony
        System.Console.WriteLine("--- C. Einhaken mit echtem Harmony");
        MethodInfo head = AccessTools.Method(tTip, "Head"), art = AccessTools.Method(tSheet, "ArtBox");
        MethodInfo label = AccessTools.Method(tTip, "RarityLabel", new[] { tModel, tStyle });
        Check(head != null && art != null && label != null, "ItemTooltip.Head, Sheet.ArtBox oder ItemTooltip.RarityLabel fehlt");
        foreach (Plug p in plugs)
        {
            int logStart = logLines.Count;
            var failed = new List<string>();
            p.Holder.GetMethod("Patch", All).Invoke(null, new object[] { new Harmony(p.Guid), failed });
            System.Console.WriteLine("  " + p.Name + " " + p.Version + ": nicht eingehakt: " + (failed.Count == 0 ? "-" : string.Join(", ", failed.ToArray())));
            Check(failed.Count == 0, p.Name + ": nicht eingehakt " + string.Join(", ", failed.ToArray()));
            if (!p.Fixed)
            {
                var hooks = (string[])p.Holder.GetField("HeadHooks", All).GetValue(null);
                Check(string.Join(",", hooks) == string.Join(",", p.Heads.Select(x => x.Name).ToArray()), p.Name + ": HeadHooks = " + string.Join(",", hooks));
                int lines = 0;
                for (int i = logStart; i < logLines.Count; i++) if (logLines[i].Contains("Tooltip-Kopf eingehakt") && logLines[i].Contains(" Info]")) lines++;
                Check(lines == 1, p.Name + ": Startzeile 'Tooltip-Kopf eingehakt' " + lines + "x statt 1x");
                for (int i = logStart; i < logLines.Count; i++)
                    Check(!logLines[i].Contains(" Warning]") && !logLines[i].Contains(" Error]"), p.Name + ": Warnung/Fehler beim Einhaken: " + logLines[i]);
            }
        }
        foreach (Plug p in plugs)
        {
            foreach (MethodInfo m in p.Heads)
            {
                Patches pi = Harmony.GetPatchInfo(m);
                System.Console.WriteLine("  " + m.Name + ": " + Owners(pi));
                Check(pi != null && Has(pi.Prefixes, p.Guid, "CrestPrefix") == 1 && Has(pi.Finalizers, p.Guid, "CrestFinalizer") == 1,
                      p.Name + ": an " + m.Name + " genau ein CrestPrefix und ein CrestFinalizer erwartet: " + Owners(pi));
                Check(pi != null && pi.Prefixes.Count == plugs.Count(x => x.Heads.Any(y => y.MetadataToken == m.MetadataToken)) && pi.Finalizers.Count == pi.Prefixes.Count && pi.Postfixes.Count == 0,
                      m.Name + ": fremde oder doppelte Patches: " + Owners(pi));
            }
            Patches hp = Harmony.GetPatchInfo(head), ap = Harmony.GetPatchInfo(art), lp = Harmony.GetPatchInfo(label);
            Check(hp != null && Has(hp.Postfixes, p.Guid, "HeadPostfix") == 1, p.Name + ": HeadPostfix an ItemTooltip.Head fehlt: " + Owners(hp));
            Check(ap != null && Has(ap.Prefixes, p.Guid, "ArtBoxPrefix") == 1, p.Name + ": ArtBoxPrefix an Sheet.ArtBox fehlt: " + Owners(ap));
            if (p.Guid == MwGuid) Check(lp != null && Has(lp.Postfixes, p.Guid, "LabelPostfix") == 1, "Mirror Well: LabelPostfix an RarityLabel fehlt: " + Owners(lp));
        }
        foreach (string n in HeadNames)
        {
            if (!exists.ContainsKey(n) || live.Contains(n)) continue;
            Patches pi = Harmony.GetPatchInfo(exists[n]);
            bool none = pi == null || (pi.Prefixes.Count == 0 && pi.Postfixes.Count == 0 && pi.Finalizers.Count == 0);
            System.Console.WriteLine("  " + n + " (von Show nicht gerufen): " + Owners(pi));
            Check(none, n + " wird von Show nicht gerufen und ist trotzdem gepatcht: " + Owners(pi));
        }

        // ---------------------------------------------------------------- D. fehlende Ziele
        System.Console.WriteLine("--- D. Fehlende Kopf-Methoden (nachgebaute Typen)");
        Type fs = typeof(FakeSheet), fm = typeof(FakeModel);
        foreach (Plug p in plugs)
        {
            if (p.Fixed) { System.Console.WriteLine("  " + p.Name + " " + p.Version + ": ohne HeadTargets, D entfaellt"); continue; }
            MethodInfo ht = p.Holder.GetMethod("HeadTargets", All);
            object[][] cases = {
                new object[] { "keine Methode", typeof(FakeNone), "", 0 },
                new object[] { "nur CardHeading", typeof(FakeCardOnly), "CardHeading", 1 },
                new object[] { "nur ClassicCrest", typeof(FakeClassicOnly), "ClassicCrest", 1 },
                new object[] { "nur Crest (bis 7.3.0)", typeof(FakeOld), "Crest", 0 },
                new object[] { "alle drei (7.4.0)", typeof(FakeAll), "CardHeading,ClassicCrest", 0 },
                new object[] { "falsche Signatur", typeof(FakeWrongSig), "", 0 },
            };
            foreach (object[] c in cases)
            {
                var miss = new List<string>();
                var got = (List<MethodInfo>)ht.Invoke(null, new object[] { c[1], fs, fm, miss });
                string names = string.Join(",", got.Select(x => x.Name).ToArray());
                Check(names == (string)c[2] && miss.Count == (int)c[3], p.Name + ", " + c[0] + ": Ziele '" + names + "' (erwartet '" + c[2] + "'), fehlt " + miss.Count + " (erwartet " + c[3] + ")");
                if ((int)c[3] == 1) Check(miss[0].Contains((string)c[2] == "CardHeading" ? "ClassicCrest" : "CardHeading"), p.Name + ", " + c[0] + ": missing nennt die fehlende Methode nicht: " + miss[0]);
            }
            var none = (List<MethodInfo>)ht.Invoke(null, new object[] { null, null, null, null });
            Check(none != null && none.Count == 0, p.Name + ": HeadTargets(null) soll eine leere Liste geben");
            var noMissList = (List<MethodInfo>)ht.Invoke(null, new object[] { typeof(FakeCardOnly), fs, fm, null });
            Check(noMissList.Count == 1, p.Name + ": HeadTargets ohne missing-Liste");
            System.Console.WriteLine("  " + p.Name + " " + p.Version + ": " + (cases.Length + 2) + " Faelle");
        }
        if (orb != null && !plugs[0].Fixed)
        {
            // Red.Patch gegen einen Tooltip-Typ ohne Kopf-Methoden: muss durchlaufen und die Kopfzeile in failed melden.
            FieldInfo fTip = orb.GetField("tItemTooltip", All);
            object keep = fTip.GetValue(null);
            Type red = plugs[0].Holder;
            object keepHooks = red.GetField("HeadHooks", All).GetValue(null);
            var failed = new List<string>();
            Exception thrown = null;
            try
            {
                fTip.SetValue(null, typeof(FakeNone));
                red.GetMethod("Patch", All).Invoke(null, new object[] { new Harmony(OrbGuid + ".kopftest-ohne-ziel"), failed });
            }
            catch (Exception e) { thrown = e; }
            finally { fTip.SetValue(null, keep); }
            System.Console.WriteLine("  Divine Orb, Red.Patch ohne Kopf-Methoden: " + (thrown != null ? "AUSNAHME " + thrown : "failed = " + string.Join(" | ", failed.ToArray())));
            Check(thrown == null, "Red.Patch ohne Kopf-Methoden wirft: " + thrown);
            Check(failed.Count == 1 && failed[0].Contains("Kopf"), "Red.Patch ohne Kopf-Methoden: genau ein Eintrag zur Kopfzeile erwartet: " + string.Join(" | ", failed.ToArray()));
            foreach (string n in live)
            {
                Patches pi = Harmony.GetPatchInfo(exists[n]);
                Check(pi != null && !pi.Owners.Contains(OrbGuid + ".kopftest-ohne-ziel"), n + ": trotz fehlender Ziele gepatcht");
            }
            Check(((string[])red.GetField("HeadHooks", All).GetValue(null)).SequenceEqual((string[])keepHooks), "HeadHooks nach dem Fehlfall veraendert");
        }
        return Done();
    }

    static int Done()
    {
        System.Console.WriteLine((bad == 0 ? "ALLE PRUEFUNGEN BESTANDEN" : bad + " FEHLER") + " (" + checks + " Pruefungen)");
        return bad == 0 ? 0 : 1;
    }

    class FakeSheet { }
    class FakeModel { }
    class FakeNone { }
    class FakeCardOnly { static void CardHeading(FakeSheet s, FakeModel m) { } }
    class FakeClassicOnly { static void ClassicCrest(FakeSheet s, FakeModel m) { } }
    class FakeOld { static void Crest(FakeSheet s, FakeModel m) { } }
    class FakeAll
    {
        static void CardHeading(FakeSheet s, FakeModel m) { }
        static void ClassicCrest(FakeSheet s, FakeModel m) { }
        static void Crest(FakeSheet s, FakeModel m) { ClassicCrest(s, m); }
    }
    class FakeWrongSig
    {
        static void CardHeading(FakeModel m) { }
        static void ClassicCrest(FakeSheet s) { }
        static void Crest(FakeModel m, FakeSheet s) { }
    }
}
