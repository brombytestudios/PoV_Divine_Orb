// Offline-Pruefung von PoV Divine Orb 1.3.2 gegen echtes PoV 7.0.2 und 7.1.2 (.NET Framework statt Unity-Mono), 05.12.2026.
// Bau (x64, .NET Framework 4):
//   csc /nologo /target:exe /platform:x64 /out:Pov712Test.exe /r:<core>\0Harmony.dll /r:<core>\BepInEx.dll
//       /r:<Managed>\assembly_valheim.dll /r:<Managed>\UnityEngine.CoreModule.dll /r:<Managed>\netstandard.dll Pov712Test.cs
// Aufruf: Pov712Test.exe "<core>;<managed-patched>;<Managed>;<PoV-Ordner>" <PathOfValheiman.dll> <PoVDivineOrb.dll> <Kopie.fch>
//   <managed-patched> = assembly_valheim ohne Default-Interface-Methoden (Tools\PoVMirrorWell\test\Patch-ManagedForTests.ps1,
//   nur im Temp-Ordner); damit laufen PoVs LootCatalog, GearEnvelope, ItemTooltip.Inert und Identify-IL auch offline.
// Prueft:
//  A. Resolve() des Plugins gegen das geladene PoV (alle Reflection-Namen und Signaturen), dazu jedes Harmony-Ziel aus
//     Awake/Red.Patch: vorhanden, eindeutig, und jeder Parameter unserer Prefixe/Postfixe passt per Name und Typ.
//  B. Transpiler auf Identify+RuneTarget.Prefix am echten IL: genau ein Tor, und zwar hinter dem ItemCorruption.Is, dem
//     PoVs TellCannotModify folgt (PoV 7.1: davor eine Legendary-Sperre mit eigenem Is); dazu nachgebaute Folgen.
//  C. CorruptGate mit Diagnosezeile. D. LootBeam-Transpiler am echten IL.
//  E. Werte-Schutz: echte pt.gear-Umschlaege durch PoVs AffixRefresh.Refresh (alter Stempel) mit Prefix/Postfix des
//     Plugins von Hand davor/danach (Harmony kann offline nicht einhaengen): Brunnen-Faktoren, Corrupted-Faktor,
//     Looking-Glass-Fall (angehaengte Reflected-Eigenschaft), aktueller Stempel.
//  F. Gem gewaehrende Eigenschaften (PoV 7.1 ItemGrants.GrantingAffix): kein Corrupted-Kandidat, rote Zeile richtig gezaehlt.
//  G. Attribut-Namen alt/neu ueber PoVs Attributes.Parse. H. Mirror lehnt Legendary ab.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;

static class Pov712Test
{
    static string[] dirs;
    static int bad, checks;
    static readonly List<string> logLines = new List<string>();
    const BindingFlags S = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const BindingFlags All = BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    static Type plug;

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
    static object Get(string field) { return plug.GetField(field, S).GetValue(null); }
    static void Set(string field, object v) { plug.GetField(field, S).SetValue(null, v); }

    static int Run(string povPath, string ourPath, string fch)
    {
        Assembly pov = Assembly.LoadFrom(povPath);
        Assembly our = Assembly.LoadFrom(ourPath);
        plug = our.GetType("Senfdeckel.PoVDivineOrb.PoVDivineOrbPlugin", true);
        string ver = (string)plug.GetField("PluginVersion", S).GetValue(null);
        System.Version pv = pov.GetName().Version;
        System.Console.WriteLine("Divine Orb " + ver + " gegen PoV " + pv + " (" + Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(povPath)))) + ")");
        ManualLogSource src = new ManualLogSource("Orb");
        src.LogEvent += (s, e) => { string l = "[" + e.Level + "] " + e.Data; logLines.Add(l); System.Console.WriteLine("  " + l); };
        Set("log", src);
        bool is71 = AccessTools.TypeByName("PassiveTree.Gems.ItemGrants") != null && AccessTools.Method(AccessTools.TypeByName("PassiveTree.Gems.ItemGrants"), "GrantingAffix") != null;

        // ---------------------------------------------------------------- A
        System.Console.WriteLine("--- A. Resolve und Harmony-Ziele");
        var failed = new List<string>();
        bool resolved = (bool)Call("Resolve", failed);
        Check(resolved && failed.Count == 0, "Resolve: " + string.Join(", ", failed.ToArray()));
        var failedCorrupt = new List<string>();
        Call("CheckCorruptApi", failedCorrupt);
        Check(failedCorrupt.Count == 0 && (bool)Get("corruptApiOk"), "CheckCorruptApi: " + string.Join(", ", failedCorrupt.ToArray()));
        System.Console.WriteLine("  Resolve: " + (resolved ? "ok" : "FEHLT " + string.Join(", ", failed.ToArray())) + ", ItemGrants.GrantingAffix " +
                                 (plug.GetField("mGrantingAffix", S) == null ? "(nicht in dieser Plugin-Version)" : Get("mGrantingAffix") != null ? "da" : "nicht da"));
        Type tRune = AccessTools.TypeByName("PassiveTree.Loot.RuneActions"), tEval = AccessTools.TypeByName("PassiveTree.Loot.GearEvaluator");
        Type tTip = AccessTools.TypeByName("PassiveTree.UI.ItemTooltip"), tCat = AccessTools.TypeByName("PassiveTree.Loot.LootCatalog");
        Type tCraft = AccessTools.TypeByName("PassiveTree.RunicCraft.Craft"), tEnch = AccessTools.TypeByName("PassiveTree.RunicCraft.Enchants");
        Type tDrops = AccessTools.TypeByName("PassiveTree.Loot.LootDrops"), tRefresh = AccessTools.TypeByName("PassiveTree.Loot.AffixRefresh");
        Type tSheet = AccessTools.Inner(tTip, "Sheet"), tModel = AccessTools.Inner(tTip, "Model");
        Type tSkin = AccessTools.TypeByName("PassiveTree.UI.InventorySlotSkin");
        Type tRed = plug.GetNestedType("Red", All);
        var targets = new List<object[]> {
            new object[] { AccessTools.Method(tRune, "CanTarget"), "CanTargetPrefix" },
            new object[] { AccessTools.Method(tRune, "WhyNot"), "WhyNotPrefix" },
            new object[] { AccessTools.Method(tRune, "Apply"), "ApplyPrefix" },
            new object[] { AccessTools.Method(tEval, "AddStats"), "AddStatsPostfix" },
            new object[] { AccessTools.Method(tEval, "HasCharacter"), "HasCharacterPostfix" },
            new object[] { AccessTools.Method(tTip, "GearRows"), "GearRowsPrefix" },
            new object[] { AccessTools.Method(tTip, "GearRows"), "GearRowsPostfix" },
            new object[] { AccessTools.Method(tCat, "Load"), "CatalogLoadPostfix" },
            new object[] { AccessTools.Method(tCraft, "Apply"), "AnvilPrefix" },
            new object[] { AccessTools.Method(tCraft, "Apply"), "AnvilPostfix" },
            new object[] { AccessTools.Method(tCraft, "Validate"), "ValidatePostfix" },
            new object[] { AccessTools.Method(tEnch, "Why"), "EnchantWhyPostfix" },
            new object[] { AccessTools.Method(tEnch, "Remove"), "EnchantRemovePrefix" },
            new object[] { AccessTools.Method(typeof(CharacterDrop), "OnDeath"), "OnDeathPostfix" },
            new object[] { AccessTools.Method(tDrops, "TableAllows"), "TableAllowsPrefix" },
            new object[] { AccessTools.Method(tRefresh, "Refresh", new[] { typeof(ItemDrop.ItemData) }), "RefreshPrefix" },
            new object[] { AccessTools.Method(tRefresh, "Refresh", new[] { typeof(ItemDrop.ItemData) }), "RefreshPostfix" },
            new object[] { AccessTools.Method(tSkin, "Dress", new[] { typeof(InventoryElement), typeof(ItemDrop.ItemData) }), "Red.DressPostfix" },
            new object[] { AccessTools.Method(tTip, "Head"), "Red.HeadPostfix" },
            new object[] { AccessTools.Method(tSheet, "ArtBox"), "Red.ArtBoxPrefix" },
        };
        // Kopf-Ziele (08.12.2026, PoV 7.4.0): ab Divine Orb 1.3.4 waehlt Red.HeadTargets je PoV-Fassung (CardHeading und
        // ClassicCrest, bis 7.3.0 Crest); 1.3.3 und aelter haken fest auf Crest ein. Jedes Ziel muss von ItemTooltip.Show
        // gerufen werden: unter 7.4.0 gibt es Crest noch, aber nur als Huelle ohne Aufrufer, ein Patch darauf wirkt nicht.
        MethodInfo headTargets = tRed.GetMethod("HeadTargets", S);
        var heads = new List<MethodInfo>();
        var headMissing = new List<string>();
        if (headTargets != null) heads = (List<MethodInfo>)headTargets.Invoke(null, new object[] { tTip, tSheet, tModel, headMissing });
        else heads.Add(AccessTools.Method(tTip, "Crest", new[] { tSheet, tModel }));
        Check(heads.Count > 0 && heads[0] != null && headMissing.Count == 0, "Kopf-Ziele: " + heads.Count + " gefunden, fehlt: " + string.Join("; ", headMissing.ToArray()));
        var shown = new HashSet<int>();
        MethodInfo show = AccessTools.Method(tTip, "Show", new[] { tSheet, tModel });
        Check(show != null, "ItemTooltip.Show(Sheet, Model) fehlt");
        if (show != null)
            foreach (CodeInstruction ci in PatchProcessor.GetOriginalInstructions(show))
            {
                MethodBase mb = ci.operand as MethodBase;
                if (mb != null && mb.DeclaringType == tTip) shown.Add(mb.MetadataToken);
            }
        var headNames = new List<string>();
        foreach (MethodInfo hm in heads)
        {
            if (hm == null) continue;
            headNames.Add(hm.Name);
            targets.Add(new object[] { hm, "Red.CrestPrefix" });
            targets.Add(new object[] { hm, "Red.CrestFinalizer" });
            Check(shown.Contains(hm.MetadataToken), "Kopf-Ziel ItemTooltip." + hm.Name + " wird von ItemTooltip.Show nicht gerufen (tote Stelle, Kopf bliebe in PoVs Farbe)");
        }
        foreach (string n in new[] { "CardHeading", "ClassicCrest", "Crest" })
        {
            MethodInfo pm = tTip.GetMethod(n, All | BindingFlags.DeclaredOnly, null, new[] { tSheet, tModel }, null);
            if (pm != null && shown.Contains(pm.MetadataToken)) Check(headNames.Contains(n), "ItemTooltip.Show ruft " + n + ", der rote Kopf ist dort nicht eingehakt");
        }
        System.Console.WriteLine("  Kopf-Ziele: " + string.Join(", ", headNames.ToArray()) + " (alle von ItemTooltip.Show gerufen: " + (bad == 0 ? "ja" : "siehe FEHLER") + ")");
        foreach (object[] t in targets)
        {
            MethodInfo target = t[0] as MethodInfo;
            string name = (string)t[1];
            MethodInfo mine = name.StartsWith("Red.") ? tRed.GetMethod(name.Substring(4), S) : plug.GetMethod(name, S);
            Check(target != null, name + ": Ziel fehlt");
            Check(mine != null, name + ": eigene Methode fehlt");
            if (target == null || mine == null) continue;
            var tp = new Dictionary<string, ParameterInfo>();
            foreach (ParameterInfo p in target.GetParameters()) tp[p.Name] = p;
            foreach (ParameterInfo p in mine.GetParameters())
            {
                if (p.Name.StartsWith("__")) continue;
                ParameterInfo q;
                bool ok = tp.TryGetValue(p.Name, out q);
                if (ok)
                {
                    Type want = p.ParameterType.IsByRef ? p.ParameterType.GetElementType() : p.ParameterType;
                    Type have = q.ParameterType.IsByRef ? q.ParameterType.GetElementType() : q.ParameterType;
                    ok = want == typeof(object) || want.IsAssignableFrom(have) || (want == typeof(int) && have.IsEnum);
                    // ref auf einem Prefix-Parameter ist bei Harmony erlaubt (aendert das Argument), auch wenn PoV ihn nicht per ref nimmt
                }
                Check(ok, name + ": Parameter " + p.Name + " passt nicht zu " + target.DeclaringType.Name + "." + target.Name);
            }
        }
        System.Console.WriteLine("  Harmony-Ziele: " + targets.Count + " geprueft (Name, Eindeutigkeit, Parameter per Name/Typ).");
        foreach (string f in new[] { "targeted", "UseHints" })
        {
            Type owner = f == "targeted" ? tRune : tTip;
            Check(AccessTools.Field(owner, f) != null, owner.Name + "." + f + " fehlt");
        }
        Check(AccessTools.PropertyGetter(tCat, "Stamp") != null && AccessTools.Field(AccessTools.TypeByName("PassiveTree.Loot.GearEnvelope"), "Extensions").FieldType == typeof(string[]),
              "LootCatalog.Stamp / GearEnvelope.Extensions (string[])");

        // ---------------------------------------------------------------- B
        System.Console.WriteLine("--- B. Transpiler Identify+RuneTarget.Prefix");
        Type tCorr = AccessTools.TypeByName("PassiveTree.ItemCorruption");
        MethodInfo isM = AccessTools.Method(tCorr, "Is", new[] { typeof(ItemDrop.ItemData) });
        MethodInfo tellM = AccessTools.Method(tCorr, "TellCannotModify");
        MethodInfo prefix = AccessTools.Method(AccessTools.Inner(AccessTools.TypeByName("PassiveTree.Identify"), "RuneTarget"), "Prefix");
        MethodInfo trans = plug.GetMethod("RuneTargetTranspiler", S);
        List<CodeInstruction> orig = PatchProcessor.GetOriginalInstructions(prefix);
        int isCount = 0, lockIs = -1;
        for (int i = 0; i < orig.Count; i++)
            if (Calls(orig[i], isM))
            {
                isCount++;
                for (int k = i + 1; k <= i + 3 && k < orig.Count; k++) if (Calls(orig[k], tellM)) { if (lockIs < 0) lockIs = i; break; }
            }
        System.Console.WriteLine("  Original: " + orig.Count + " Befehle, ItemCorruption.Is " + isCount + "x, Korrumpiert-Sperre (Is + TellCannotModify) an Stelle " + lockIs);
        var outList = new List<CodeInstruction>((IEnumerable<CodeInstruction>)trans.Invoke(null, new object[] { orig }));
        GateCheck("echtes IL", outList, isM, tellM, true);

        MethodInfo dummy = typeof(Pov712Test).GetMethod("Dummy", S);
        // A: Aufbau PoV 7.0.2
        var shapeA = new List<CodeInstruction> {
            I(OpCodes.Stloc_2), I(OpCodes.Ldloc_2), I(OpCodes.Ldstr, "PT_RuneOfInsight"), I(OpCodes.Pop), I(OpCodes.Pop),
            I(OpCodes.Ldarg_2), I(OpCodes.Call, isM), I(OpCodes.Brfalse_S), I(OpCodes.Call, tellM),
            I(OpCodes.Ldarg_2), I(OpCodes.Call, isM), I(OpCodes.Pop) };
        GateCheck("Folge 7.0.2", Trans(trans, shapeA), isM, tellM, true);
        // B: Aufbau PoV 7.1.2 (Legendary-Sperre mit eigenem Is davor, ohne TellCannotModify)
        var shapeB = new List<CodeInstruction> {
            I(OpCodes.Ldarg_2), I(OpCodes.Call, dummy), I(OpCodes.Brfalse_S), I(OpCodes.Ldloc_2), I(OpCodes.Ldstr, "PT_RuneOfCorruption"), I(OpCodes.Pop), I(OpCodes.Pop),
            I(OpCodes.Ldarg_2), I(OpCodes.Call, isM), I(OpCodes.Brfalse_S), I(OpCodes.Ldloc_0), I(OpCodes.Pop),
            I(OpCodes.Ldloc_2), I(OpCodes.Ldstr, "PT_RuneOfInsight"), I(OpCodes.Pop), I(OpCodes.Pop),
            I(OpCodes.Ldarg_2), I(OpCodes.Call, isM), I(OpCodes.Brfalse_S), I(OpCodes.Call, tellM) };
        GateCheck("Folge 7.1.2", Trans(trans, shapeB), isM, tellM, true);
        // C: kein Runenname in lokal 2 -> unveraendert
        var shapeC = new List<CodeInstruction> { I(OpCodes.Ldarg_2), I(OpCodes.Call, isM), I(OpCodes.Brfalse_S), I(OpCodes.Call, tellM) };
        GateCheck("ohne Runenname", Trans(trans, shapeC), isM, tellM, false);
        // D: Runenname, aber das Is danach ist nicht PoVs Korrumpiert-Sperre -> unveraendert
        var shapeD = new List<CodeInstruction> { I(OpCodes.Ldloc_2), I(OpCodes.Ldstr, "PT_RuneOfInsight"), I(OpCodes.Pop), I(OpCodes.Pop),
            I(OpCodes.Ldarg_2), I(OpCodes.Call, isM), I(OpCodes.Brfalse_S), I(OpCodes.Ldloc_0) };
        GateCheck("Is ohne TellCannotModify", Trans(trans, shapeD), isM, tellM, false);

        // ---------------------------------------------------------------- C
        System.Console.WriteLine("--- C. CorruptGate");
        MethodInfo gate = plug.GetMethod("CorruptGate", S);
        int before = logLines.Count;
        Check(!(bool)gate.Invoke(null, new object[] { true, "Senf_MirrorOfKalandra" }), "Mirror auf Korrumpiertem gesperrt");
        Check((bool)gate.Invoke(null, new object[] { true, "PT_GreatRuneOfFate" }), "PoV-Rune auf Korrumpiertem frei");
        Check((bool)gate.Invoke(null, new object[] { true, "Senf_DivineOrb" }), "Divine Orb auf Korrumpiertem frei");
        Check(!(bool)gate.Invoke(null, new object[] { false, "Senf_MirrorOfKalandra" }), "Mirror auf normalem Item: Tor sagt nicht korrumpiert");
        Check(logLines.Count - before == 1 && logLines[logLines.Count - 1].Contains("korrumpiertes Item"), "genau eine Diagnosezeile fuer Mirror auf Korrumpiertem");

        // ---------------------------------------------------------------- D
        System.Console.WriteLine("--- D. LootBeam-Transpiler");
        MethodInfo late = AccessTools.Method(AccessTools.Inner(AccessTools.TypeByName("PassiveTree.LootBeam"), "Runner"), "LateUpdate");
        var beamOut = new List<CodeInstruction>((IEnumerable<CodeInstruction>)plug.GetMethod("BeamTranspiler", S).Invoke(null, new object[] { PatchProcessor.GetOriginalInstructions(late) }));
        int beam = 0;
        foreach (CodeInstruction ci in beamOut) { MethodInfo m = ci.operand as MethodInfo; if (m != null && m.Name == "BeamRarity") beam++; }
        Check(beam == 1 && (int)Get("beamHooks") == 1, "BeamRarity " + beam + "x statt 1x");
        System.Console.WriteLine("  BeamRarity " + beam + "x hinter Rarity.Of.");

        // ---------------------------------------------------------------- E
        System.Console.WriteLine("--- E. Werte-Schutz mit PoVs AffixRefresh.Refresh");
        Type tEnv = AccessTools.TypeByName("PassiveTree.Loot.GearEnvelope");
        Type tAff = AccessTools.Inner(tEnv, "Affix"), tRaw = AccessTools.Inner(tEnv, "RawMod");
        MethodInfo decode = AccessTools.Method(tEnv, "Decode", new[] { typeof(string) }), encode = AccessTools.Method(tEnv, "Encode", Type.EmptyTypes);
        FieldInfo fAffs = AccessTools.Field(tEnv, "Affixes"), fExt = AccessTools.Field(tEnv, "Extensions");
        FieldInfo fMods = AccessTools.Field(tAff, "Mods"), fDef = AccessTools.Field(tAff, "Def"), fPlace = AccessTools.Field(tAff, "Place");
        FieldInfo fVal = AccessTools.Field(tRaw, "Value"), fRol = AccessTools.Field(tRaw, "Rolled");
        MethodInfo refresh = AccessTools.Method(tRefresh, "Refresh", new[] { typeof(ItemDrop.ItemData) });
        string stamp = null;
        try
        {
            AccessTools.Method(tCat, "Load").Invoke(null, null);
            stamp = AccessTools.PropertyGetter(tCat, "Stamp").Invoke(null, null) as string;
        }
        catch (Exception e) { System.Console.WriteLine("  LootCatalog.Load offline nicht lauffaehig: " + Inner(e).GetType().Name + ": " + Inner(e).Message); }
        System.Console.WriteLine("  Katalog-Stempel: " + (stamp ?? "(leer)"));
        // wie PatchRefreshGuard, ohne Harmony (offline nicht einhaengbar): Felder setzen, Prefix/Postfix von Hand
        Set("mCatalogStamp", AccessTools.PropertyGetter(tCat, "Stamp"));
        Set("fEnvExtensions", fExt);
        MethodInfo pre = plug.GetMethod("RefreshPrefix", S), post = plug.GetMethod("RefreshPostfix", S);
        // Spiegelbrunnen als Quelle: Faktoren aus "senfdeckel.reflected" = "1|<Variante>" (D=2, N=-1, ==1)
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
        Func<string, Dictionary<string, string>, float[][]> runPov = (raw, extra) =>
        {
            var it = NewItem(raw);
            if (extra != null) foreach (var kv in extra) it.m_customData[kv.Key] = kv.Value;
            object[] pa = { it, null };
            pre.Invoke(null, pa);
            refresh.Invoke(null, new object[] { it });
            post.Invoke(null, new object[] { it, pa[1] });
            return Values(decode, fAffs, fMods, fVal, it.m_customData["pt.gear"]);
        };
        int tested = 0, seen = 0, legendary = 0;
        var doneRaw = new HashSet<string>();
        var rawList = Extract(File.ReadAllBytes(fch), "pt.gear");
        if (!string.IsNullOrEmpty(stamp))
            foreach (string raw in rawList)
            {
                if (!doneRaw.Add(raw)) continue;
                seen++;
                IList a0 = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { raw }));
                if (a0 == null || a0.Count < 3) continue;
                string old = WithStamp(decode, encode, fExt, raw, "alt");
                float[] f = new float[a0.Count];
                for (int i = 0; i < f.Length; i++) f[i] = i % 3 == 0 ? 2f : i % 3 == 1 ? -1f : 1f;
                float[][] N = runPov(old, null);
                float[][] U = runPov(Scaled(decode, encode, fAffs, fMods, fVal, fRol, old, f), null);
                bool povTouches = false;
                for (int i = 0; i < f.Length; i++) if (f[i] != 1f && N[i].Length > 0 && !Near(U[i][0], N[i][0] * f[i])) povTouches = true;
                if (!povTouches) continue;
                tested++;
                var sb = new StringBuilder();
                foreach (float x in f) sb.Append(x == 2f ? 'D' : x == -1f ? 'N' : '=');
                string variant = sb.Append("/-").ToString();
                // Brunnen
                float[][] M = runPov(Scaled(decode, encode, fAffs, fMods, fVal, fRol, old, f), new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } });
                for (int i = 0; i < f.Length; i++) for (int k = 0; k < N[i].Length; k++)
                    Check(Near(M[i][k], N[i][k] * f[i]), "Brunnen Zeile " + i + ": " + M[i][k] + " soll " + N[i][k] * f[i]);
                // Corrupted Orb (Eigenschaft 0 mal 2)
                float[] c = new float[a0.Count];
                for (int i = 0; i < c.Length; i++) c[i] = 1f;
                c[0] = 2f;
                float[][] C = runPov(Scaled(decode, encode, fAffs, fMods, fVal, fRol, old, c), new Dictionary<string, string> { { "senfdeckel.corrupted", "1|0|" + fDef.GetValue(a0[0]) + "|2" } });
                for (int i = 0; i < c.Length; i++) for (int k = 0; k < N[i].Length; k++)
                    Check(Near(C[i][k], N[i][k] * c[i]), "Corrupted Zeile " + i + ": " + C[i][k] + " soll " + N[i][k] * c[i]);
                // Looking-Glass: Rare mit Brunnen-Werten, hinten eine uebernommene Eigenschaft (Place Reflected = 2, Kopie von 0)
                string lg = AppendReflected(decode, encode, fAffs, fMods, fDef, fPlace, tAff, Scaled(decode, encode, fAffs, fMods, fVal, fRol, old, f));
                if (lg != null)
                {
                    legendary++;
                    int logBefore = logLines.Count;
                    float[][] L = runPov(lg, new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } });
                    Check(L.Length == f.Length + 1, "Looking-Glass: " + L.Length + " Eigenschaften");
                    for (int i = 0; i < f.Length; i++) for (int k = 0; k < N[i].Length; k++)
                        Check(Near(L[i][k], N[i][k] * f[i]), "Looking-Glass Zeile " + i + ": " + L[i][k] + " soll " + N[i][k] * f[i]);
                    // die angehaengte Zeile ist eine Kopie der (verdoppelten) Zeile 0 ohne eigenen Faktor: PoV rechnet sie wie ohne Schutz (U)
                    for (int k = 0; k < U[0].Length && L.Length > f.Length; k++)
                        Check(Near(L[f.Length][k], U[0][k]), "Looking-Glass angehaengte Zeile: " + L[f.Length][k] + " soll " + U[0][k] + " (PoV ohne Faktor)");
                    bool diag = false;
                    for (int i = logBefore; i < logLines.Count; i++) if (logLines[i].Contains("uebernommene Eigenschaft")) diag = true;
                    Check(diag, "Looking-Glass: Diagnosezeile fehlt");
                }
                // Stempel aktuell: nichts aendert sich
                string cur = Scaled(decode, encode, fAffs, fMods, fVal, fRol, WithStamp(decode, encode, fExt, raw, stamp), f);
                float[][] B0 = Values(decode, fAffs, fMods, fVal, cur);
                float[][] S0 = runPov(cur, new Dictionary<string, string> { { "senfdeckel.reflected", "1|" + variant } });
                for (int i = 0; i < f.Length; i++) for (int k = 0; k < B0[i].Length; k++)
                    Check(S0[i][k] == B0[i][k], "Stempel aktuell, Zeile " + i + " veraendert");
                if (tested == 1)
                    for (int i = 0; i < f.Length; i++)
                        if (N[i].Length > 0)
                            System.Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "  Beispiel Zeile {0}: normal {1:0.###} x{2} ohne Schutz {3:0.###} mit Schutz {4:0.###}", i, N[i][0], f[i], U[i][0], M[i][0]));
            }
        System.Console.WriteLine("  Umschlaege " + seen + ", mit PoV-Neuberechnung geprueft " + tested + ", davon Looking-Glass-Fall " + legendary);
        if (string.IsNullOrEmpty(stamp)) System.Console.WriteLine("  E uebersprungen (kein Katalog-Stempel offline).");
        else Check(tested > 0, "kein Umschlag geprueft");

        // ---------------------------------------------------------------- F
        System.Console.WriteLine("--- F. Gem gewaehrende Eigenschaften (PoV 7.1 ItemGrants)");
        Type tGrants = AccessTools.TypeByName("PassiveTree.Gems.ItemGrants");
        MethodInfo reg = tGrants != null ? AccessTools.Method(tGrants, "RegisterAffix") : null;
        if (!is71 || reg == null || plug.GetField("mGrantingAffix", S) == null)
            System.Console.WriteLine("  uebersprungen (" + (!is71 ? "PoV ohne ItemGrants.GrantingAffix" : "Plugin ohne mGrantingAffix") + ").");
        else
        {
            int fTested = 0;
            MethodInfo inert = AccessTools.Method(tTip, "Inert", new[] { tAff });
            foreach (string raw in doneRaw.Count > 0 ? new List<string>(doneRaw) : rawList)
            {
                IList affs = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { raw }));
                // Umschlag mit 3+3 sichtbaren Zeilen
                var vis = new List<int>();
                for (int place = 0; place <= 1; place++)
                    for (int i = 0; i < affs.Count; i++)
                        if (Convert.ToInt32(fPlace.GetValue(affs[i])) == place && !(bool)inert.Invoke(null, new object[] { affs[i] })) vis.Add(i);
                if (vis.Count < 4) continue;
                var it = NewItem(raw);
                List<int> candBefore = (List<int>)Call("CorruptCandidates", it);
                if (candBefore.Count < 3) continue;
                int grantIdx = vis[0];                               // erste sichtbare Zeile gewaehrt kuenftig einen Gem
                int target = vis[vis.Count - 1];                     // rote Zeile: die letzte sichtbare
                string gdef = (string)fDef.GetValue(affs[grantIdx]);
                if (vis.FindAll(x => (string)fDef.GetValue(affs[x]) == gdef).Count > 1) continue;
                // vorher: rote Zeile an Position vis.Count-1
                int rowBefore = RedRow(it, affs, fDef, target);
                reg.Invoke(null, new object[] { gdef, Enum.ToObject(AccessTools.TypeByName("PassiveTree.Stat"), 1) });
                List<int> candAfter = (List<int>)Call("CorruptCandidates", NewItem(raw));
                int rowAfter = RedRow(NewItem(raw), affs, fDef, target);
                Check(candBefore.Contains(grantIdx) && !candAfter.Contains(grantIdx), "Gem-Eigenschaft " + gdef + " ist noch Kandidat");
                Check(candAfter.Count == candBefore.Count - 1, "Kandidaten " + candBefore.Count + " -> " + candAfter.Count);
                Check(rowBefore == vis.Count - 1, "rote Zeile vorher an " + rowBefore + " statt " + (vis.Count - 1));
                Check(rowAfter == vis.Count - 2, "rote Zeile mit ausgeblendeter Gem-Zeile an " + rowAfter + " statt " + (vis.Count - 2));
                System.Console.WriteLine("  " + gdef + " gewaehrt einen Gem: Kandidaten " + candBefore.Count + " -> " + candAfter.Count + ", rote Zeile " + rowBefore + " -> " + rowAfter);
                if (++fTested >= 3) break;
            }
            Check(fTested > 0, "F: kein Umschlag geprueft");
        }

        // ---------------------------------------------------------------- G
        System.Console.WriteLine("--- G. Attribut-Namen");
        Type tStat = AccessTools.TypeByName("PassiveTree.Stat");
        Type tModT = AccessTools.TypeByName("PassiveTree.Mod");
        FieldInfo fKey = AccessTools.Field(tModT, "Key");
        bool renamed = Enum.IsDefined(tStat, "AttrStrength");
        string[] olds = { "AttrMight", "AttrFinesse", "AttrSpirit" }, news = { "AttrStrength", "AttrDexterity", "AttrIntelligence" };
        bool hasFallback = plug.GetMethod("LiveStat", S) != null;
        for (int i = 0; i < 3; i++)
            foreach (string n in new[] { olds[i], news[i] })
            {
                object[] args = { n, "flat", "", 12f, null };
                object mod = Call("MakeMod", args);
                int key = mod != null ? Convert.ToInt32(fKey.GetValue(mod)) : -1;
                string text = null;
                try { text = (string)Call("TextOf", "1;w.attribute;" + n + ";flat;;12;12;12;20"); } catch (Exception e) { text = "(" + Inner(e).GetType().Name + ")"; }
                System.Console.WriteLine("  " + n + ": " + (mod != null ? "Stat " + key : "nicht lesbar (" + args[4] + ")") + ", Text \"" + text + "\"");
                bool expect = hasFallback || renamed || n == olds[i];
                Check((mod != null) == expect, n + (expect ? " nicht lesbar" : " unerwartet lesbar"));
                if (mod != null) Check(key == 246 + i, n + " ergibt Stat " + key + " statt " + (246 + i));
            }
        // ganze Liste wie SelfCheck
        int okRows = 0, badRows = 0;
        Array pool = (Array)Get("Pool");
        Type tEntry = plug.GetNestedType("Entry", All);
        foreach (object e in pool)
        {
            string stat = (string)tEntry.GetField("Stat").GetValue(e), form = (string)tEntry.GetField("Form").GetValue(e), chips = (string)tEntry.GetField("Chips").GetValue(e);
            string variant = (string)tEntry.GetField("Variant").GetValue(e);
            var vars = new List<string[]>();
            if (variant == "element") foreach (string el in new[] { "Fire", "Frost", "Lightning", "Poison", "Spirit" }) vars.Add(new[] { stat, form, "Physical," + el });
            else if (variant == "pool") { vars.Add(new[] { "MaxStaminaFlat", form, chips }); vars.Add(new[] { "MaxEitrFlat", form, chips }); }
            else if (variant == "attr") foreach (string at in olds) vars.Add(new[] { at, form, chips });
            else if (variant == "speed") { vars.Add(new[] { stat, form, chips }); vars.Add(new[] { "CastSpeedPct", null, chips }); }
            else vars.Add(new[] { stat, form, chips });
            foreach (string[] v in vars)
            {
                object[] args = { v[0], v[1] ?? "native", v[2], 1f, null };
                if (Call("MakeMod", args) != null) okRows++; else { badRows++; System.Console.WriteLine("  ungueltig: " + v[0] + " (" + args[4] + ")"); }
            }
        }
        Check(badRows == 0, "Divine-Liste: " + badRows + " ungueltig");
        System.Console.WriteLine("  Divine-Liste: " + okRows + " Zeilen gueltig, " + badRows + " ungueltig (PoV " + (renamed ? "mit neuen Attribut-Namen" : "mit alten Attribut-Namen") + ").");

        // ---------------------------------------------------------------- H
        System.Console.WriteLine("--- H. Mirror und Legendary");
        if (plug.GetMethod("IsLegendary", S) == null) System.Console.WriteLine("  uebersprungen (Plugin ohne Legendary-Pruefung).");
        else
        {
            MethodInfo realRarity = (MethodInfo)Get("mRarityOf");
            Set("mRarityOf", typeof(Pov712Test).GetMethod("FakeRarity", S));
            foreach (int r in new[] { 2, 3, 4 })
            {
                fakeRarity = r;
                var it = NewItem(rawList.Count > 0 ? rawList[0] : "");
                it.m_shared.m_itemType = ItemDrop.ItemData.ItemType.OneHandedWeapon;
                string why = null;
                try { why = (string)Call("WhyNotMirror", it); } catch (Exception e) { why = "(" + Inner(e).Message + ")"; }
                System.Console.WriteLine("  Seltenheit " + r + ": " + (why ?? "passt"));
                Check((r == 4) == (why == "Legendary items cannot be mirrored"), "Mirror, Seltenheit " + r + ": " + why);
            }
            Set("mRarityOf", realRarity);
        }

        System.Console.WriteLine((bad == 0 ? "ALLE PRUEFUNGEN BESTANDEN" : bad + " FEHLER") + " (" + checks + " Pruefungen)");
        return bad == 0 ? 0 : 1;
    }

    static int fakeRarity;
    static int FakeRarity(ItemDrop.ItemData it) { return fakeRarity; }
    static bool Dummy(ItemDrop.ItemData it) { return false; }

    static CodeInstruction I(OpCode op) { return new CodeInstruction(op); }
    static CodeInstruction I(OpCode op, object operand) { return new CodeInstruction(op, operand); }
    static bool Calls(CodeInstruction ci, MethodInfo m) { return (ci.opcode == OpCodes.Call || ci.opcode == OpCodes.Callvirt) && ci.operand is MethodInfo && (MethodInfo)ci.operand == m; }
    static List<CodeInstruction> Trans(MethodInfo trans, List<CodeInstruction> list)
    {
        return new List<CodeInstruction>((IEnumerable<CodeInstruction>)trans.Invoke(null, new object[] { list }));
    }

    // Tor genau einmal (want) bzw. gar nicht; wenn ja: direkt hinter dem Is, dem TellCannotModify folgt.
    static void GateCheck(string what, List<CodeInstruction> list, MethodInfo isM, MethodInfo tellM, bool want)
    {
        int gates = 0;
        for (int i = 0; i < list.Count; i++)
        {
            MethodInfo m = list[i].operand as MethodInfo;
            if (m == null || m.Name != "CorruptGate") continue;
            gates++;
            bool placed = i >= 2 && list[i - 1].opcode == OpCodes.Ldloc_2 && Calls(list[i - 2], isM);
            bool tell = false;
            for (int k = i + 1; k <= i + 3 && k < list.Count; k++) if (Calls(list[k], tellM)) tell = true;
            Check(placed && tell, what + ": Tor nicht hinter dem Is der Korrumpiert-Sperre (Stelle " + i + ")");
            System.Console.WriteLine("  " + what + ": Tor an Stelle " + i + (placed && tell ? " hinter Is, danach TellCannotModify" : " FALSCH"));
            for (int k = Math.Max(0, i - 3); k <= Math.Min(list.Count - 1, i + 2); k++) System.Console.WriteLine("      " + (k == i ? ">" : " ") + " " + list[k]);
        }
        Check(gates == (want ? 1 : 0), what + ": Tor " + gates + "x statt " + (want ? 1 : 0) + "x");
        int hooks = (int)Get("mirrorGateHooks");
        Check(hooks == (want ? 1 : 0), what + ": mirrorGateHooks " + hooks);
        if (!want && gates == 0) System.Console.WriteLine("  " + what + ": unveraendert (richtig).");
    }

    // Rote Zeile des Corrupted Orbs (Zeile unter PoVs Eigenschaftszeilen, -1 = keine), ueber CorruptRowOffset (1.3.2;
    // MarkCorruptRow selbst braucht Unitys ColorUtility).
    static int RedRow(ItemDrop.ItemData it, IList affs, FieldInfo fDef, int idx)
    {
        it.m_customData["senfdeckel.corrupted"] = "1|" + idx + "|" + fDef.GetValue(affs[idx]) + "|2";
        return (int)Call("CorruptRowOffset", it);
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

    static string WithStamp(MethodInfo decode, MethodInfo encode, FieldInfo fExt, string raw, string s)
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

    static string Scaled(MethodInfo decode, MethodInfo encode, FieldInfo fAffs, FieldInfo fMods, FieldInfo fVal, FieldInfo fRol, string raw, float[] f)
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

    // Wie ReflectionRecipe.Forge: neue Eigenschaft mit Place = 2 (Reflected) hinten anhaengen, hier eine Kopie der ersten.
    static string AppendReflected(MethodInfo decode, MethodInfo encode, FieldInfo fAffs, FieldInfo fMods, FieldInfo fDef, FieldInfo fPlace, Type tAff, string raw)
    {
        object env = decode.Invoke(null, new object[] { raw });
        IList affs = (IList)fAffs.GetValue(env);
        object src = affs[0];
        object copy = Activator.CreateInstance(tAff);
        foreach (FieldInfo f in tAff.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) f.SetValue(copy, f.GetValue(src));
        // Mods als eigene Liste mit eigenen Objekten (Werte der Basis, ohne Faktor: Spalte 0 hat Faktor 2 -> halbieren)
        IList mods = (IList)Activator.CreateInstance(fMods.FieldType);
        foreach (object m in (IList)fMods.GetValue(src))
        {
            object c = m.GetType().GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(m, null);
            mods.Add(c);
        }
        fMods.SetValue(copy, mods);
        fPlace.SetValue(copy, Enum.ToObject(fPlace.FieldType, 2));
        affs.Add(copy);
        string outRaw = (string)encode.Invoke(env, null);
        // Rundweg pruefen: PoV 7.0.2 liest Place mit "& 1" (Reflected gibt es dort nicht), 7.1.2 mit Min(.., 2)
        IList back = (IList)fAffs.GetValue(decode.Invoke(null, new object[] { outRaw }));
        if (back.Count != affs.Count || Convert.ToInt32(fPlace.GetValue(back[back.Count - 1])) != 2)
        {
            System.Console.WriteLine("  Looking-Glass-Fall: PoV kennt Place Reflected nicht (" + (back.Count == affs.Count ? "Place " + Convert.ToInt32(fPlace.GetValue(back[back.Count - 1])) : back.Count + " Eigenschaften") + "), uebersprungen.");
            return null;
        }
        return outRaw;
    }

    static float[][] Values(MethodInfo decode, FieldInfo fAffs, FieldInfo fMods, FieldInfo fVal, string raw)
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
    static Exception Inner(Exception e) { while (e.InnerException != null) e = e.InnerException; return e; }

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
