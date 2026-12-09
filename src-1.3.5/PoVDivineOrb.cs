// PoV Divine Orb: neue Items "Divine Orb" und "Mirror of Kalandra" fuer Path of Valheiman 6.0.16 (Valheim 1.0.32).
//
// Icons (ab 1.1.1 gerendert): icons\png\divine-orb.png und mirror.png aus Tools\PoVIconForge\Make-Icons.ps1.
// Mirror of Kalandra (ab 1.1.0): kopiert Ausruestung (Waffe, Ruestung, Schild, Ring, Guertel, jede Seltenheit samt
// Uniques) mit allen Daten (PoV-Eigenschaften, Sockel, Sigille, Stufe, Divine-Enchant) ins Inventar. Die Kopie ist
// "Mirrored" (m_customData["senfdeckel.mirrored"]): keine Runen, kein Runenamboss, kein Verzaubern (1.2.0), kein Divine
// Orb, kein neues Spiegeln.
// Das Original bleibt frei. Items mit Inhalt oder Daten fremder Mods (z. B. Rucksack-Inhalt) lassen sich nicht spiegeln;
// welche Item-Daten kopiert, abgelehnt oder weggelassen werden: CopyKeys/RefuseKeys/DropKeys (1.1.2).
// Beide Items leuchten beim Drop mit dem roten Unique-Strahl von PoV (1.1.2, nur der Strahl, sonst keine Unique-Regeln).
// 1.2.0: gemeinsame Sperre mit dem Spiegelbrunnen (PoV Mirror Well): gesperrt ist ein Item mit "senfdeckel.mirrored" oder
// mit offener Brunnen-Wahl "senfdeckel.well.pending". Neu gesperrt: Verzaubern und Entzaubern am Runentisch
// (RunicCraft.Enchants.Why/Remove). Oeffentliche Helfer fuer den Brunnen: IsLocked, IsRing, WhyNotFullRare(it, what),
// HasDivineLine, DivineLineText, ScaleDivineLine.
// 1.3.0: "Corrupted Divine Orb" (roter Orb, Wunsch des Nutzers vom 03.12.2026), Drops wie der Divine Orb. Auf einem vollen
// Rare-Item verdoppelt er eine zufaellige der 6 Eigenschaften (rot angezeigt) und korrumpiert das Item mit PoVs eigener
// Kennung "pt.corrupt" (PoV sperrt dann selbst Runen, Runenamboss, Runentisch, Affixe, Aufwerten und zeigt unten "Corrupted").
// Eigene Daten: m_customData["senfdeckel.corrupted"] = "1|<Affix-Index>|<Def>|<Faktor>"; damit zusaetzlich gesperrt wie
// Mirrored (auch Aufstiegsrunen) und rot im Inventar und Tooltip-Kopf. Nur der Mirror of Kalandra kopiert es noch
// (Transpiler auf PoVs Klick-Pruefung Identify.RuneTarget.Prefix); die Kopie ist Mirrored und Corrupted.
// Drop: dieselben Bosse wie die Unique-Gems mit einem Zehntel ihrer Chance, dazu 1:10.000 bei goldenen Gegnern.
// 1.3.1 (PoV 7, 04.12.2026): PoVs Tear of the Nameless markiert Kopien mit "pt.reflected". Solche Items nehmen keinen
// Divine Orb, keinen Corrupted Orb und keinen Spiegelbrunnen (Pruefung in WhyNotFullRare) und keinen Mirror of Kalandra.
// Umgekehrt prallte die Tear schon vorher an unseren gesperrten Items ab (fremde Rune); fuer Mirrored-Items jetzt mit
// eigener Meldung. Unter PoV 6.0.16 gibt es den Schluessel nicht, dort aendert sich nichts.
// 1.3.2 (PoV 7.1.2, 05.12.2026; laeuft weiter unter 7.0.2, Pruefung mit Mono.Cecil, Docs\PoV-7.0.3-Befund.md):
// - Mirror auf korrumpierten Items: PoV 7.1 setzt in Identify.RuneTarget.Prefix vor die Korrumpiert-Sperre eine
//   Legendary-Sperre mit eigenem ItemCorruption.Is. Der Transpiler nahm "das erste Is" und sass damit unter 7.1.2 an
//   der falschen Stelle (Mirror auf Korrumpierten wieder gesperrt, Log meldete trotzdem Erfolg). Jetzt: das erste Is
//   nach "PT_RuneOfInsight", dem PoVs TellCannotModify folgt; Diagnosezeile je Mirror-Klick auf ein korrumpiertes Item.
// - Legendary (Rarity 4, Looking-Glass): der Mirror lehnt sie selbst ab (PoV sperrt sie beim Klick ohnehin).
// - Werte-Schutz: Looking-Glass-Legendaries behalten die Daten des Rare-Items und bekommen PoVs uebernommene
//   Eigenschaften (Place Reflected) hinten angehaengt. Faktoren gelten dann fuer die ersten Eigenschaften, die
//   angehaengten bleiben 1 (vorher: Laenge passt nicht -> kein Schutz). Diagnosezeile je solchem Item.
// - Corrupted Orb: Eigenschaften, die PoV 7.1 im Tooltip ausblendet (ItemGrants.GrantingAffix, gewaehrte Gems), zaehlen
//   weder als Kandidat noch beim Einfaerben der roten Zeile.
// - Attribute: PoV 7.1.1 nennt AttrMight/AttrFinesse/AttrSpirit jetzt AttrStrength/AttrDexterity/AttrIntelligence (gleiche
//   Zahlen 246-248, PoV liest die alten Namen weiter). Gespeichert wird weiter der alte Name (lesbar unter 7.0.2 und
//   7.1.2); kennt PoV einen Namen nicht, wird der Name der anderen Generation versucht.
// 1.3.3 (PoV 7.2.1, 06.12.2026, Wunsch des Nutzers: eigene Items im Looking-Glass sperren; laeuft weiter unter 7.0.2 und 7.1.2):
// - Looking-Glass-Amboss (PoV 7.1+, ReflectionRecipe.Read): Items mit "senfdeckel.mirrored", "senfdeckel.reflected",
//   "senfdeckel.divine" oder "senfdeckel.well.pending" nimmt der Amboss nicht, als Rare und als Unique. Postfix setzt
//   ReflectionRecipe.Error wie PoV bei seinen "pt.reflected"-Kopien: das Fenster zeigt den Grund, Forge gibt null zurueck,
//   nichts wird verbraucht, die Items bleiben im Amboss-Fach. Diagnosezeile je Sperre. PoV 7.0.2: kein Amboss, kein Patch.
//   PoV Mirror Well ab 1.2.2 traegt dieselbe Sperre und laesst sie Divine Orb, sobald dieser Read gepatcht hat.
// 1.3.4 (PoV 7.4.0, 08.12.2026; laeuft weiter unter 7.3.0 und aelter): roter Tooltip-Kopf an der neuen Stelle. PoV 7.4.0
//   zeichnet den Kopf in ItemTooltip.Show je nach Stil mit CardHeading (PoV 2.0) oder ClassicCrest (PoV klassisch);
//   Crest ist dort nur noch eine Huelle ohne Aufrufer, der Patch darauf wirkte nicht mehr. Red.HeadTargets waehlt die
//   Ziele je PoV-Fassung. Sonst unveraendert gegenueber 1.3.3. Docs\DivineOrb-MirrorWell-PoV740.md.
// 1.3.5 (PoV 7.5.0, 08.12.2026; laeuft weiter unter 7.4.0, 7.3.0 und aelter): PoV 7.5.0 hat den klassischen Tooltip-Stil
//   entfernt (ItemTooltip.ClassicCrest, GemCrest und Sheet.ClassicSurface gibt es nicht mehr); es bleiben die Karten
//   "PoV 2.0" (CardHeading). Ein fehlendes ClassicCrest ist deshalb kein Fehler mehr: keine Warnung je Start. Was nur der
//   klassische Kopf braucht (Rarity.Style.RailLow und Wash, Sheet.ArtBox fuer den Kopf-Nebel), ist jetzt optional und wird
//   ohne klassischen Kopf nicht eingehakt. Sonst unveraendert gegenueber 1.3.4. Docs\DivineOrb-MirrorWell-PoV750.md.
//
// Der Orb gibt einem Rare-Item mit allen 6 Eigenschaften (3 Praefixe + 3 Suffixe, identifiziert, nicht Unique, nicht
// korrumpiert) einen 7., roten Enchant. Ein weiterer Orb wuerfelt ihn neu (andere Zeile). Die Werte kommen aus einer
// festen Liste je Item-Art (Waffe, Ruestung, Schild, Schmuck) und skalieren mit der Item-Stufe (unter 77: 60 %,
// 77-129: 80 %, ab 130: 100 %). Der Enchant verschwindet nur, wenn das Item am Runenamboss neu gerollt wird
// (seine PoV-Eigenschaften aendern sich in RunicCraft.Craft.Apply). Aufwerten, Reparieren, Runen, Sigille: bleibt.
// Herkunft: seltener PoV-Waehrungsdrop (Gewicht 8, ab Stufe 77), eigene Chance bei blauen und goldenen Gegnern und
// Boss-Drop genau wie die Unique-Gems (gleiche Bosse, gleiche Chance je Kill, gleicher PoV-Schalter "Uniques from bosses").
//
// Technik (mit Mono.Cecil in PoV 6.0.16 geprueft, Notizen in Docs\Zusatzmods.md):
// - Speicher: eigener Schluessel im Item, m_customData["senfdeckel.divine"] = "1;eintrag;Stat;form;chips;wert;anzeige;
//   von;bis". PoVs "pt.gear" bleibt unangetastet. Ohne Plugin ignoriert PoV den Schluessel, das Item bleibt heil.
// - Bedienung wie PoV-Runen: Prefab-Name in RuneActions.targeted, Prefixe auf RuneActions.CanTarget/WhyNot/Apply.
//   PoV erledigt Cursor, Sperre fuer korrumpierte Items, Verbrauch, Meldung und Tooltip-Auffrischung.
// - Werte: Postfix auf GearEvaluator.AddStats (wie PoV: StampItem setzen, StatSet.AddAll), Mod ueber die offizielle
//   API Valheiman.Api.Attributes.Parse. Text ueber Attributes.Describe. HasCharacter-Postfix fuer An-/Ablegen.
// - Anzeige: Postfix auf ItemTooltip.GearRows haengt eine Zeile an Model.Affixes an (Warn = eigene Farbe bleibt).
// - Drops: CurrencyDef in LootCatalog.Currency (Postfix auf LootCatalog.Load), Postfix auf CharacterDrop.OnDeath.
//   Boss: je PoV-Tabelle mit Unique-Gems (Boss gebunden, nur PT_Jewel_*) eine Kopie "senf-divine-<id>" mit dem Orb
//   als einzigem Eintrag (Chance, Versuche, Seltenheitsfaktor uebernommen) in LootCatalog.Tables. Prefix auf
//   LootDrops.TableAllows: der Orb folgt dort dem Schalter fuer Uniques statt dem fuer Waehrung.
// Path of Valheiman wird nur per Reflection angesprochen. Fehlt Wesentliches nach einem Update, bleibt das Plugin aus.
// Gebaut mit csc (.NET Framework 4, C# 5): Tools\PoVDivineOrb\Build-PoVDivineOrb.ps1
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Senfdeckel.PoVDivineOrb
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency(PovGuid, BepInDependency.DependencyFlags.HardDependency)]
    public class PoVDivineOrbPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "senfdeckel.povdivineorb";
        public const string PluginName = "PoV Divine Orb";
        public const string PluginVersion = "1.3.5";
        const string PovGuid = "treextr.pathofvalheiman";

        public const string PrefabName = "Senf_DivineOrb";
        public const string DataKey = "senfdeckel.divine";
        const string DropFlag = "senfdeckel.divine.rolled";
        const string SourcePrefab = "AmberPearl";
        const string IconResource = "icons.divine-orb.png";
        const string BossTablePrefix = "senf-divine-";
        const string UniqueGemPrefix = "PT_Jewel_";

        public const string MirrorName = "Senf_MirrorOfKalandra";
        public const string MirrorKey = "senfdeckel.mirrored";
        const string MirrorIconResource = "icons.mirror.png";
        const string MirrorTablePrefix = "senf-mirror-";
        const string MirroredText = "Mirrored items cannot be modified";
        // Spiegelbrunnen (Plugin PoV Mirror Well): zwei Varianten warten am Ring, bis der Spieler eine waehlt. Solange ist der
        // Ring gesperrt wie ein gespiegelter (sonst passten die Varianten nicht mehr zu seinen Werten).
        public const string PendingKey = "senfdeckel.well.pending";
        public const string ReflectedKey = "senfdeckel.reflected";
        const string PendingText = "Choose a reflection at the Mirror Well first";
        // Corrupted Divine Orb (1.3.0)
        public const string CorruptName = "Senf_CorruptedDivineOrb";
        public const string CorruptKey = "senfdeckel.corrupted";
        public const string PovCorruptKey = "pt.corrupt";
        // PoV 7 (Tear of the Nameless): gespiegelte Kopie, PassiveTree.Loot.ItemReflected.Is prueft genau diesen Schluessel.
        public const string PovReflectedKey = "pt.reflected";
        const string PovReflectedText = "A reflected item keeps its properties: they cannot be changed";
        const string PovTearName = "PT_TearOfTheNameless";
        const string CorruptIconResource = "icons.corrupted-orb.png";
        const string CorruptTablePrefix = "senf-corrupt-";
        const string CorruptedText = "Corrupted items cannot be modified";
        // Item-Daten (m_customData) beim Spiegeln, geprueft am 03.12.2026 per Cecil ueber alle Mods im Pack (Docs\Zusatzmods.md).
        // Eintrag mit Punkt am Ende = Praefix, sonst der Schluessel selbst und alles darunter (Eintrag + ".").
        // Uebernehmen: eigene Daten, Path of Valheiman (pt., PathOfValheiman., valheiman., pov.; die ersten drei zaehlt PoV selbst
        // zu seinen Item-Daten, Valheiman.Api.Items.Signature) und reine Herkunftsangaben von Beyond und Admin Panel.
        static readonly string[] CopyKeys = { "senfdeckel.", "pt.", "PathOfValheiman.", "valheiman.", "pov.", "brom8.beyond.origin.", "beyond.restored", "ap_prov" };
        // Ablehnen: Inhalte und Einzelstuecke (Runentresor, Koecher, Grossstapel, Handel, Grab, Trinket, Schiffskiste, Fracht).
        // Alles, was in keiner Liste steht (Taschen, Rucksaecke, andere Mods), wird ebenfalls abgelehnt.
        static readonly string[] RefuseKeys = { "pt.runevault", "pt.quiver", "pt.bigstack", "pt.merch", "pt.grave", "pt.trinket", "pt.pack", "pt.ship", "pt.work.cargo" };
        // Weglassen: Zustand des Originals, den die Mods bei Bedarf neu anlegen (Guertel-Slot, Todes-Zelle, Armbrust-Magazin mit
        // Magazin-ID, SeneaL-Wiederanlegen nach dem Tod, Slot-GUID der Dreanegade-Klassenmods).
        static readonly string[] DropKeys = { "pt.belt", "valheiman.equipment.v1.cell", "pov.xbow.", "seneal.eq", "DO_CustomSlotGuid" };

        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static readonly System.Random rng = new System.Random();
        static ManualLogSource log;

        // Konfiguration
        static ConfigEntry<string> cfgName;
        static ConfigEntry<string> cfgColor;
        static ConfigEntry<int> cfgStack;
        static ConfigEntry<float> cfgWeight;
        static ConfigEntry<int> cfgFromLevel;
        static ConfigEntry<float> cfgBlue;
        static ConfigEntry<float> cfgGold;
        static ConfigEntry<int> cfgEliteLevel;
        static ConfigEntry<bool> cfgBoss;
        static ConfigEntry<string> cfgMirrorName;
        static ConfigEntry<int> cfgMirrorStack;
        static ConfigEntry<float> cfgMirrorBoss;
        static ConfigEntry<float> cfgMirrorGold;
        static ConfigEntry<float> cfgScaleLow;
        static ConfigEntry<float> cfgScaleMid;
        static ConfigEntry<float> cfgScaleHigh;
        static ConfigEntry<bool> cfgLogPool;
        static ConfigEntry<string> cfgCorruptName, cfgCorruptColor, cfgCorruptLight;
        static ConfigEntry<int> cfgCorruptStack, cfgCorruptFromLevel;
        static ConfigEntry<float> cfgCorruptFactor, cfgCorruptWeight, cfgCorruptBlue, cfgCorruptGold;
        static ConfigEntry<bool> cfgCorruptBoss;

        // ---------------------------------------------------------------- Liste der Werte
        enum Cat { None, Weapon, Armour, Shield, Jewel }

        // Varianten, die beim Wuerfeln aufgeloest werden
        const string VarElement = "element";   // Chips "Physical,<Element>"
        const string VarAttr = "attr";         // Stat AttrMight/AttrFinesse/AttrSpirit nach Waffe
        const string VarSpeed = "speed";       // AttackSpeedPct (increased) oder CastSpeedPct (native) bei Magie
        const string VarPool = "pool";         // MaxStaminaFlat oder MaxEitrFlat

        class Entry
        {
            public string Id;
            public Cat Cat;
            public string Stat;
            public string Form;   // "flat", "increased", "more" oder null (native)
            public string Chips;  // Komma-Liste der Subjekte oder ""
            public float Min, Max, Step;
            public bool Pct;      // Anzeige in Prozent, PoV-Wert = Anzeige * 0.01
            public bool Neg;      // Wert negativ (weniger erlittener Schaden)
            public string Variant;
            public Entry(string id, Cat cat, string stat, string form, string chips, float min, float max, float step, bool pct, bool neg, string variant)
            {
                Id = id; Cat = cat; Stat = stat; Form = form; Chips = chips; Min = min; Max = max; Step = step; Pct = pct; Neg = neg; Variant = variant;
            }
        }

        static readonly string[] Elements = { "Fire", "Frost", "Lightning", "Poison", "Spirit" };

        static readonly Entry[] Pool =
        {
            // Waffen
            new Entry("w.gain-extra", Cat.Weapon, "GainAsExtra", null, "Physical,Fire", 8f, 15f, 1f, true, false, VarElement),
            new Entry("w.crit-chance", Cat.Weapon, "CritChance", "increased", "", 25f, 45f, 1f, true, false, null),
            new Entry("w.crit-damage", Cat.Weapon, "CritDamagePct", null, "", 15f, 30f, 1f, true, false, null),
            new Entry("w.speed", Cat.Weapon, "AttackSpeedPct", "increased", "", 5f, 10f, 1f, true, false, VarSpeed),
            new Entry("w.lifesteal", Cat.Weapon, "LifestealPct", null, "", 0.6f, 1.2f, 0.1f, true, false, null),
            new Entry("w.attribute", Cat.Weapon, "AttrMight", "flat", "", 12f, 20f, 1f, false, false, VarAttr),
            new Entry("w.damage", Cat.Weapon, "DamagePct", "increased", "", 15f, 25f, 1f, true, false, null),
            // Ruestung (Helm, Brust, Beine, Umhang)
            new Entry("a.life", Cat.Armour, "MaxHealthFlat", "flat", "", 30f, 50f, 1f, false, false, null),
            new Entry("a.ele-resist", Cat.Armour, "ResistancePct", "flat", "Elemental", 8f, 12f, 1f, true, false, null),
            new Entry("a.less-damage", Cat.Armour, "DamageTakenPct", null, "", 3f, 6f, 1f, true, true, null),
            new Entry("a.move", Cat.Armour, "MoveSpeedPct", null, "", 4f, 8f, 1f, true, false, null),
            new Entry("a.regen", Cat.Armour, "HealthRegenPct", null, "", 20f, 30f, 1f, true, false, null),
            new Entry("a.pool", Cat.Armour, "MaxStaminaFlat", "flat", "", 30f, 45f, 1f, false, false, VarPool),
            new Entry("a.armour", Cat.Armour, "ArmorPct", "increased", "", 15f, 30f, 1f, true, false, null),
            new Entry("a.stagger", Cat.Armour, "StaggerResistPct", null, "", 15f, 25f, 1f, true, false, null),
            // Schilde
            new Entry("s.block", Cat.Shield, "BlockPowerPct", null, "", 20f, 35f, 1f, true, false, null),
            new Entry("s.parry", Cat.Shield, "ParryBonusPct", null, "", 20f, 35f, 1f, true, false, null),
            new Entry("s.life", Cat.Shield, "MaxHealthFlat", "flat", "", 30f, 50f, 1f, false, false, null),
            new Entry("s.ele-resist", Cat.Shield, "ResistancePct", "flat", "Elemental", 8f, 12f, 1f, true, false, null),
            new Entry("s.less-damage", Cat.Shield, "DamageTakenPct", null, "", 3f, 6f, 1f, true, true, null),
            new Entry("s.stamina-regen", Cat.Shield, "StaminaRegenPct", null, "", 12f, 20f, 1f, true, false, null),
            // Schmuck (Ringe, Guertel)
            new Entry("j.ele-resist", Cat.Jewel, "ResistancePct", "flat", "Elemental", 8f, 12f, 1f, true, false, null),
            new Entry("j.life", Cat.Jewel, "MaxHealthFlat", "flat", "", 25f, 40f, 1f, false, false, null),
            new Entry("j.move", Cat.Jewel, "MoveSpeedPct", null, "", 3f, 6f, 1f, true, false, null),
            new Entry("j.lifesteal", Cat.Jewel, "LifestealPct", null, "", 0.4f, 0.8f, 0.1f, true, false, null),
            new Entry("j.crit-damage", Cat.Jewel, "CritDamagePct", null, "", 10f, 20f, 1f, true, false, null),
            new Entry("j.stamina-regen", Cat.Jewel, "StaminaRegenPct", null, "", 10f, 16f, 1f, true, false, null),
        };

        // Gespeicherter Enchant
        class Divine
        {
            public string Entry, Stat, Form, Chips;
            public float Value, Shown, Lo, Hi;
            public object Mod;    // geboxter PassiveTree.Mod (Cache)
            public string Text;   // Beschreibung (Cache)
        }

        static readonly Dictionary<string, Divine> parsed = new Dictionary<string, Divine>();

        // ---------------------------------------------------------------- Reflection
        static Type tRuneActions, tItemsApi, tAffixCatalogApi, tAttributesApi, tAttributeRow, tMod, tStatSet, tGearEvaluator,
            tUtilitySlots, tItemTooltip, tTipAffix, tTipModel, tLootCatalog, tCurrencyDef, tGearEnvelope, tEnvAffix, tRawMod,
            tCreaturesApi, tEquipmentApi, tKillCredit, tLootSystem, tLootDrops, tTableDef, tEntryDef, tLootContext;
        static MethodInfo mRarityOf, mIsCorrupted, mIsIdentified, mItemLevel, mAffixesOf, mAffixLimit, mTagsOf, mParse, mDescribe,
            mAddAll, mWorn, mRings, mEffect, mRecompute, mDetails, mGearOf, mCreatureRarity, mCreatureLevel, mIsRing, mOfKill, mLootDisabled,
            mUpdateRegisters, mLootAllows, mInvalidateAffixes;
        static object groupUniques;
        static FieldInfo fTables, fCtxSource, fStampItem, fModValue, fRowAttribute, fRowValue, fRowForm, fRowChips, fModelAffixes, fTipName, fTipEffect,
            fTipKind, fTipTint, fTipAccent, fTipWarn, fTipModified, fCurrency, fCatalogLoaded, fEnvAffixes, fAffDef, fAffTier, fAffMods,
            fRawRolled, fLastResult, fLastTierUp, fNamedPrefabs;
        static PropertyInfo pAffixPlace, pAffixText, pAffixId, pRawKnown;
        static Type tRarityEnum, tPlaceEnum;
        // 1.3.0 (Corrupted Divine Orb)
        static MethodInfo mEnvDecode, mEnvWrite, mInert, mOncePerFamily, mCorruptSet;
        static FieldInfo fAffPlace, fRawValue;
        // 1.3.2 (PoV 7.1): Gem gewaehrende Eigenschaften (im Tooltip ausgeblendet); fehlt unter 7.0.2
        static MethodInfo mGrantingAffix;
        const int LegendaryRarity = 4;        // Valheiman.Api.Rarity.Legendary / PassiveTree.ItemRarity.Legendary
        const int ReflectedPlace = 2;         // PassiveTree.Loot.LootCatalog.Place.Reflected (PoV 7.1, Looking-Glass)

        static GameObject prefab;          // Divine Orb
        static GameObject mirrorPrefab;    // Mirror of Kalandra
        static GameObject corruptPrefab;   // Corrupted Divine Orb
        static GameObject holder;
        static Sprite icon, mirrorIcon, corruptIcon;
        static FieldInfo fPlanItem;
        static bool selfChecked;
        static readonly HashSet<string> warned = new HashSet<string>();

        void Awake()
        {
            log = Logger;
            BindConfig();
            var failed = new List<string>();
            if (!Resolve(failed))
            {
                log.LogError("PoV Divine Orb bleibt aus, Path of Valheiman passt nicht (fehlt: " + string.Join(", ", failed.ToArray()) + ").");
                return;
            }
            var harmony = new Harmony(PluginGuid);
            Type me = typeof(PoVDivineOrbPlugin);
            Patch(harmony, failed, true, "RuneActions.CanTarget", AccessTools.Method(tRuneActions, "CanTarget"), me, "CanTargetPrefix", null);
            Patch(harmony, failed, true, "RuneActions.WhyNot", AccessTools.Method(tRuneActions, "WhyNot"), me, "WhyNotPrefix", null);
            Patch(harmony, failed, true, "RuneActions.Apply", AccessTools.Method(tRuneActions, "Apply"), me, "ApplyPrefix", null);
            Patch(harmony, failed, true, "GearEvaluator.AddStats", AccessTools.Method(tGearEvaluator, "AddStats"), me, null, "AddStatsPostfix");
            Patch(harmony, failed, false, "GearEvaluator.HasCharacter", AccessTools.Method(tGearEvaluator, "HasCharacter"), me, null, "HasCharacterPostfix");
            Patch(harmony, failed, false, "ItemTooltip.GearRows", AccessTools.Method(tItemTooltip, "GearRows"), me, "GearRowsPrefix", "GearRowsPostfix");
            Patch(harmony, failed, false, "LootCatalog.Load", AccessTools.Method(tLootCatalog, "Load"), me, null, "CatalogLoadPostfix");
            Type tCraft = AccessTools.TypeByName("PassiveTree.RunicCraft.Craft");
            Patch(harmony, failed, false, "RunicCraft.Craft.Apply", tCraft != null ? AccessTools.Method(tCraft, "Apply") : null, me, "AnvilPrefix", "AnvilPostfix");
            Patch(harmony, failed, false, "RunicCraft.Craft.Validate", tCraft != null ? AccessTools.Method(tCraft, "Validate") : null, me, null, "ValidatePostfix");
            Type tEnchants = AccessTools.TypeByName("PassiveTree.RunicCraft.Enchants");
            Patch(harmony, failed, false, "RunicCraft.Enchants.Why", tEnchants != null ? AccessTools.Method(tEnchants, "Why") : null, me, null, "EnchantWhyPostfix");
            Patch(harmony, failed, false, "RunicCraft.Enchants.Remove", tEnchants != null ? AccessTools.Method(tEnchants, "Remove") : null, me, "EnchantRemovePrefix", null);
            Type tPlan = tCraft != null ? AccessTools.Inner(tCraft, "Plan") : null;
            if (tPlan != null) fPlanItem = AccessTools.Field(tPlan, "Item");
            Patch(harmony, failed, false, "CharacterDrop.OnDeath", AccessTools.Method(typeof(CharacterDrop), "OnDeath"), me, null, "OnDeathPostfix");
            Patch(harmony, failed, false, "LootDrops.TableAllows", tLootDrops != null ? AccessTools.Method(tLootDrops, "TableAllows") : null, me, "TableAllowsPrefix", null);
            Patch(harmony, failed, true, "ObjectDB.Awake", AccessTools.Method(typeof(ObjectDB), "Awake"), me, null, "OdbPostfix");
            Patch(harmony, failed, true, "ObjectDB.CopyOtherDB", AccessTools.Method(typeof(ObjectDB), "CopyOtherDB"), me, null, "OdbPostfix");
            Patch(harmony, failed, true, "ZNetScene.Awake", AccessTools.Method(typeof(ZNetScene), "Awake"), me, null, "ScenePostfix");
            PatchBeam(harmony, failed);
            PatchMirrorOnCorrupted(harmony, failed);
            PatchRefreshGuard(harmony);
            Red.Patch(harmony, failed);
            Glass.Patch(harmony, failed);
            CheckCorruptApi(failed);
            if (failed.Count > 0)
                log.LogWarning("PoV Divine Orb: nicht alles eingehakt (" + string.Join(", ", failed.ToArray()) + ").");

            try
            {
                var targeted = AccessTools.Field(tRuneActions, "targeted").GetValue(null) as HashSet<string>;
                if (targeted != null) { targeted.Add(PrefabName); targeted.Add(MirrorName); targeted.Add(CorruptName); }
                else log.LogError("RuneActions.targeted nicht gefunden: der Orb laesst sich nicht anwenden.");
            }
            catch (Exception e) { Fail("RuneActions.targeted", e); }

            try
            {
                var hints = AccessTools.Field(tItemTooltip, "UseHints").GetValue(null) as List<Func<ItemDrop.ItemData, string>>;
                if (hints != null) hints.Add(UseHint);
            }
            catch (Exception e) { Fail("UseHints", e); }

            try
            {
                if (fCatalogLoaded != null && (bool)fCatalogLoaded.GetValue(null)) AddCurrency();
            }
            catch (Exception e) { Fail("Currency", e); }
            try
            {
                if (fCatalogLoaded != null && (bool)fCatalogLoaded.GetValue(null)) AddBossTables();
            }
            catch (Exception e) { Fail("Boss", e); }

            log.LogInfo(PluginName + " " + PluginVersion + " geladen (" + Pool.Length + " Werte in der Liste).");
        }

        void BindConfig()
        {
            cfgName = Config.Bind("Item", "Name", "Divine Orb", "Angezeigter Name des Items (PoV-Texte sind englisch).");
            cfgColor = Config.Bind("Item", "Enchant colour", "#FF4A3A", "Farbe des 7. Enchants und der Zeile \"Mirrored\" im Tooltip (Hex).");
            cfgStack = Config.Bind("Item", "Stack size", 20, new ConfigDescription("Stapelgroesse des Orbs.", new AcceptableValueRange<int>(1, 999)));
            cfgWeight = Config.Bind("Drops", "Currency weight", 8f, new ConfigDescription("Gewicht im PoV-Waehrungsdrop (Familie runes). Zum Vergleich: Great Rune of Fate 5, Great Rune of Ascent 10, Crimson Seal 80. 0 = kein Waehrungsdrop.", new AcceptableValueRange<float>(0f, 1000f)));
            cfgFromLevel = Config.Bind("Drops", "Currency from level", 77, new ConfigDescription("Ab dieser Gebietsstufe kann der Orb als Waehrung droppen (77 = Berge).", new AcceptableValueRange<int>(0, 400)));
            cfgBlue = Config.Bind("Drops", "Blue enemy chance", 0.003f, new ConfigDescription("Chance je getoetetem blauen (magischen) Gegner. 0.003 = 0,3 %.", new AcceptableValueRange<float>(0f, 1f)));
            cfgGold = Config.Bind("Drops", "Gold enemy chance", 0.01f, new ConfigDescription("Chance je getoetetem goldenen (seltenen) oder noch selteneren Gegner. 0.01 = 1 %.", new AcceptableValueRange<float>(0f, 1f)));
            cfgEliteLevel = Config.Bind("Drops", "Enemy drop from level", 0, new ConfigDescription("Ab dieser Gegnerstufe droppen blaue/goldene Gegner den Orb (0 = ueberall).", new AcceptableValueRange<int>(0, 400)));
            cfgBoss = Config.Bind("Drops", "Boss drops like unique gems", true, "Bosse droppen den Orb genau wie ihre Unique-Gems: dieselben Bosse, dieselbe Chance je Kill (aus den PoV-Tabellen uebernommen, z. B. Eikthyr 7 %, Moder 4 %, Yagluth 10 %), eigener Wurf neben dem Gem. Folgt dem PoV-Schalter \"Uniques from bosses\".");
            cfgMirrorName = Config.Bind("Mirror", "Name", "Mirror of Kalandra", "Angezeigter Name des Spiegels.");
            cfgMirrorStack = Config.Bind("Mirror", "Stack size", 10, new ConfigDescription("Stapelgroesse des Spiegels.", new AcceptableValueRange<int>(1, 999)));
            cfgMirrorBoss = Config.Bind("Mirror", "Boss chance factor", 0.1f, new ConfigDescription("Anteil der Unique-Gem-Chance je Boss-Kill (dieselben Bosse wie die Unique-Gems). 0.1 = ein Zehntel: Eikthyr 0,7 %, Moder 0,4 %, Yagluth 1 %. 0 = kein Boss-Drop.", new AcceptableValueRange<float>(0f, 1f)));
            cfgMirrorGold = Config.Bind("Mirror", "Gold enemy chance", 0.0001f, new ConfigDescription("Chance je getoetetem goldenen (seltenen) oder noch selteneren Gegner. 0.0001 = 1 zu 10.000.", new AcceptableValueRange<float>(0f, 1f)));
            cfgScaleLow = Config.Bind("Values", "Scale below 77", 0.6f, new ConfigDescription("Anteil der Werte bei Item-Stufe unter 77.", new AcceptableValueRange<float>(0.1f, 2f)));
            cfgScaleMid = Config.Bind("Values", "Scale 77 to 129", 0.8f, new ConfigDescription("Anteil der Werte bei Item-Stufe 77 bis 129.", new AcceptableValueRange<float>(0.1f, 2f)));
            cfgScaleHigh = Config.Bind("Values", "Scale 130 and up", 1f, new ConfigDescription("Anteil der Werte ab Item-Stufe 130.", new AcceptableValueRange<float>(0.1f, 2f)));
            cfgLogPool = Config.Bind("Debug", "Log pool texts", false, "Beim Start alle Zeilen der Liste mit PoV-Text ins Log schreiben (Pruefung).");
            // Corrupted Divine Orb (1.3.0): Standardwerte wie beim Divine Orb ("genauso selten").
            cfgCorruptName = Config.Bind("Corrupted", "Name", "Corrupted Divine Orb", "Angezeigter Name des roten Orbs.");
            cfgCorruptStack = Config.Bind("Corrupted", "Stack size", 20, new ConfigDescription("Stapelgroesse des roten Orbs.", new AcceptableValueRange<int>(1, 999)));
            cfgCorruptFactor = Config.Bind("Corrupted", "Value factor", 2f, new ConfigDescription("Faktor fuer die zufaellige Eigenschaft (2 = verdoppelt).", new AcceptableValueRange<float>(1f, 5f)));
            cfgCorruptWeight = Config.Bind("Corrupted", "Currency weight", 8f, new ConfigDescription("Gewicht im PoV-Waehrungsdrop (wie der Divine Orb). 0 = kein Waehrungsdrop.", new AcceptableValueRange<float>(0f, 1000f)));
            cfgCorruptFromLevel = Config.Bind("Corrupted", "Currency from level", 77, new ConfigDescription("Ab dieser Gebietsstufe kann der rote Orb als Waehrung droppen.", new AcceptableValueRange<int>(0, 400)));
            cfgCorruptBlue = Config.Bind("Corrupted", "Blue enemy chance", 0.003f, new ConfigDescription("Chance je getoetetem blauen Gegner (eigener Wurf neben dem Divine Orb).", new AcceptableValueRange<float>(0f, 1f)));
            cfgCorruptGold = Config.Bind("Corrupted", "Gold enemy chance", 0.01f, new ConfigDescription("Chance je getoetetem goldenen oder selteneren Gegner (eigener Wurf).", new AcceptableValueRange<float>(0f, 1f)));
            cfgCorruptBoss = Config.Bind("Corrupted", "Boss drops like unique gems", true, "Bosse droppen den roten Orb wie ihre Unique-Gems (eigener Wurf, gleiche Chance wie der Divine Orb).");
            cfgCorruptColor = Config.Bind("Corrupted", "Colour", "#C8202E", "Rot korrumpierter Items: Inventarfeld, Tooltip-Rahmen (Hex).");
            cfgCorruptLight = Config.Bind("Corrupted", "Colour light", "#EB3B42", "Helles Rot: Name und verdoppelte Zeile (Hex; PoVs eigenes \"Corrupted\" hat dieselbe Farbe).");
        }

        static bool Resolve(List<string> failed)
        {
            tRuneActions = Need(failed, "PassiveTree.Loot.RuneActions");
            tItemsApi = Need(failed, "Valheiman.Api.Items");
            tAffixCatalogApi = Need(failed, "Valheiman.Api.AffixCatalog");
            tAttributesApi = Need(failed, "Valheiman.Api.Attributes");
            tAttributeRow = Need(failed, "Valheiman.Api.AttributeRow");
            tMod = Need(failed, "PassiveTree.Mod");
            tStatSet = Need(failed, "PassiveTree.StatSet");
            tGearEvaluator = Need(failed, "PassiveTree.Loot.GearEvaluator");
            tUtilitySlots = Need(failed, "PassiveTree.Gear.UtilitySlots");
            tItemTooltip = Need(failed, "PassiveTree.UI.ItemTooltip");
            tLootCatalog = Need(failed, "PassiveTree.Loot.LootCatalog");
            tGearEnvelope = Need(failed, "PassiveTree.Loot.GearEnvelope");
            tCreaturesApi = Need(failed, "Valheiman.Api.Creatures");
            tEquipmentApi = Need(failed, "Valheiman.Api.Equipment");
            tRarityEnum = Need(failed, "Valheiman.Api.Rarity");
            tPlaceEnum = Need(failed, "Valheiman.Api.AffixPlace");
            tKillCredit = AccessTools.TypeByName("PassiveTree.KillCredit");
            tLootSystem = AccessTools.TypeByName("PassiveTree.Loot.LootSystem");
            tLootDrops = AccessTools.TypeByName("PassiveTree.Loot.LootDrops");
            if (failed.Count > 0) return false;

            tTipAffix = AccessTools.Inner(tItemTooltip, "Affix");
            tTipModel = AccessTools.Inner(tItemTooltip, "Model");
            tCurrencyDef = AccessTools.Inner(tLootCatalog, "CurrencyDef");
            tEnvAffix = AccessTools.Inner(tGearEnvelope, "Affix");
            tRawMod = AccessTools.Inner(tGearEnvelope, "RawMod");

            mRarityOf = NeedM(failed, tItemsApi, "RarityOf", typeof(ItemDrop.ItemData));
            mIsCorrupted = NeedM(failed, tItemsApi, "IsCorrupted", typeof(ItemDrop.ItemData));
            mIsIdentified = NeedM(failed, tItemsApi, "IsIdentified", typeof(ItemDrop.ItemData));
            mItemLevel = NeedM(failed, tItemsApi, "ItemLevel", typeof(ItemDrop.ItemData));
            mAffixesOf = NeedM(failed, tItemsApi, "Affixes", typeof(ItemDrop.ItemData));
            mAffixLimit = AccessTools.Method(tItemsApi, "AffixLimit");
            mTagsOf = NeedM(failed, tAffixCatalogApi, "TagsOf", typeof(ItemDrop.ItemData));
            mParse = AccessTools.Method(tAttributesApi, "Parse", new[] { tAttributeRow, tMod.MakeByRefType(), typeof(string).MakeByRefType() });
            if (mParse == null) failed.Add("Attributes.Parse");
            mDescribe = NeedM(failed, tAttributesApi, "Describe", tAttributeRow);
            mAddAll = AccessTools.Method(tStatSet, "AddAll", new[] { typeof(IEnumerable<>).MakeGenericType(tMod) });
            if (mAddAll == null) failed.Add("StatSet.AddAll");
            mWorn = NeedM(failed, tGearEvaluator, "Worn", typeof(Inventory));
            mRings = NeedM(failed, tUtilitySlots, "Rings", typeof(Player));
            mEffect = AccessTools.Method(tGearEvaluator, "Effect", new[] { typeof(ItemDrop.ItemData) });
            mRecompute = AccessTools.Method(tGearEvaluator, "Recompute", new[] { typeof(Humanoid), typeof(ItemDrop.ItemData) });
            Type tItemAffixes = AccessTools.TypeByName("PassiveTree.ItemAffixes");
            mInvalidateAffixes = tItemAffixes != null ? AccessTools.Method(tItemAffixes, "Invalidate", new[] { typeof(ItemDrop.ItemData) }) : null;
            mDetails = AccessTools.PropertyGetter(tItemTooltip, "Details");
            mGearOf = AccessTools.Method(tGearEnvelope, "Of", new[] { typeof(ItemDrop.ItemData) });
            mCreatureRarity = AccessTools.Method(tCreaturesApi, "RarityOf", new[] { typeof(Character) });
            mCreatureLevel = AccessTools.Method(tCreaturesApi, "Level", new[] { typeof(Character) });
            mIsRing = AccessTools.Method(tEquipmentApi, "IsRing", new[] { typeof(ItemDrop.ItemData) });
            mOfKill = tKillCredit != null ? AccessTools.Method(tKillCredit, "OfKill", new[] { typeof(Character) }) : null;
            mLootDisabled = tLootSystem != null ? AccessTools.PropertyGetter(tLootSystem, "Disabled") : null;
            mUpdateRegisters = AccessTools.Method(typeof(ObjectDB), "UpdateRegisters");

            fStampItem = NeedF(failed, tStatSet, "StampItem");
            fModValue = NeedF(failed, tMod, "Value");
            fRowAttribute = NeedF(failed, tAttributeRow, "Attribute");
            fRowValue = NeedF(failed, tAttributeRow, "Value");
            fRowForm = NeedF(failed, tAttributeRow, "Form");
            fRowChips = NeedF(failed, tAttributeRow, "Chips");
            if (tTipModel != null) fModelAffixes = AccessTools.Field(tTipModel, "Affixes");
            if (tTipAffix != null)
            {
                fTipName = AccessTools.Field(tTipAffix, "Name");
                fTipEffect = AccessTools.Field(tTipAffix, "Effect");
                fTipKind = AccessTools.Field(tTipAffix, "Kind");
                fTipTint = AccessTools.Field(tTipAffix, "Tint");
                fTipAccent = AccessTools.Field(tTipAffix, "Accent");
                fTipWarn = AccessTools.Field(tTipAffix, "Warn");
                fTipModified = AccessTools.Field(tTipAffix, "Modified");
            }
            fCurrency = AccessTools.Field(tLootCatalog, "Currency");
            fCatalogLoaded = AccessTools.Field(tLootCatalog, "loaded");
            fTables = AccessTools.Field(tLootCatalog, "Tables");
            tTableDef = AccessTools.Inner(tLootCatalog, "TableDef");
            tEntryDef = AccessTools.Inner(tLootCatalog, "EntryDef");
            if (tLootDrops != null)
            {
                tLootContext = AccessTools.Inner(tLootDrops, "Context");
                if (tLootContext != null) fCtxSource = AccessTools.Field(tLootContext, "Source");
            }
            if (tLootSystem != null)
            {
                Type tGroup = AccessTools.Inner(tLootSystem, "Group");
                if (tGroup != null && Enum.IsDefined(tGroup, "Uniques"))
                {
                    groupUniques = Enum.Parse(tGroup, "Uniques");
                    mLootAllows = AccessTools.Method(tLootSystem, "Allows", new[] { tGroup, typeof(string) });
                }
            }
            fEnvAffixes = AccessTools.Field(tGearEnvelope, "Affixes");
            if (tEnvAffix != null)
            {
                fAffDef = AccessTools.Field(tEnvAffix, "Def");
                fAffTier = AccessTools.Field(tEnvAffix, "Tier");
                fAffMods = AccessTools.Field(tEnvAffix, "Mods");
            }
            if (tRawMod != null) fRawRolled = AccessTools.Field(tRawMod, "Rolled");
            fLastResult = AccessTools.Field(tRuneActions, "LastResult");
            fLastTierUp = AccessTools.Field(tRuneActions, "LastTierUp");
            fNamedPrefabs = AccessTools.Field(typeof(ZNetScene), "m_namedPrefabs");
            Type tAffixInfo = AccessTools.TypeByName("Valheiman.Api.AffixInfo");
            if (tAffixInfo != null)
            {
                pAffixPlace = AccessTools.Property(tAffixInfo, "Place");
                pAffixText = AccessTools.Property(tAffixInfo, "Text");
                pAffixId = AccessTools.Property(tAffixInfo, "Id");
            }
            if (pAffixPlace == null) failed.Add("AffixInfo.Place");
            // 1.3.0: fehlt hier etwas, bleibt nur der Corrupted Orb wirkungslos (Meldung beim Anwenden), der Rest laeuft.
            mEnvDecode = AccessTools.Method(tGearEnvelope, "Decode", new[] { typeof(string) });
            mEnvWrite = AccessTools.Method(tGearEnvelope, "Write", new[] { typeof(ItemDrop.ItemData) });
            if (tEnvAffix != null)
            {
                fAffPlace = AccessTools.Field(tEnvAffix, "Place");
                mInert = AccessTools.Method(tItemTooltip, "Inert", new[] { tEnvAffix });
                mOncePerFamily = AccessTools.Method(tGearEvaluator, "OncePerFamily", new[] { tEnvAffix });
            }
            if (tRawMod != null)
            {
                fRawValue = AccessTools.Field(tRawMod, "Value");
                pRawKnown = AccessTools.Property(tRawMod, "Known");
            }
            Type tCorruption = AccessTools.TypeByName("PassiveTree.ItemCorruption");
            mCorruptSet = tCorruption != null ? AccessTools.Method(tCorruption, "Set", new[] { typeof(ItemDrop.ItemData) }) : null;
            Type tGrants = AccessTools.TypeByName("PassiveTree.Gems.ItemGrants");
            mGrantingAffix = tGrants != null ? AccessTools.Method(tGrants, "GrantingAffix", new[] { typeof(string) }) : null;
            return failed.Count == 0;
        }

        static Type Need(List<string> failed, string name)
        {
            Type t = AccessTools.TypeByName(name);
            if (t == null) failed.Add(name);
            return t;
        }

        static MethodInfo NeedM(List<string> failed, Type t, string name, params Type[] args)
        {
            MethodInfo m = AccessTools.Method(t, name, args);
            if (m == null) failed.Add(t.Name + "." + name);
            return m;
        }

        static FieldInfo NeedF(List<string> failed, Type t, string name)
        {
            FieldInfo f = AccessTools.Field(t, name);
            if (f == null) failed.Add(t.Name + "." + name);
            return f;
        }

        static void Patch(Harmony h, List<string> failed, bool vital, string what, MethodBase target, Type me, string prefix, string postfix)
        {
            try
            {
                if (target == null) { failed.Add(what + (vital ? " (wichtig)" : "")); return; }
                h.Patch(target,
                    prefix != null ? new HarmonyMethod(AccessTools.Method(me, prefix)) : null,
                    postfix != null ? new HarmonyMethod(AccessTools.Method(me, postfix)) : null);
            }
            catch (Exception e) { failed.Add(what); Fail(what, e); }
        }

        // ---------------------------------------------------------------- Lichtstrahl beim Drop (1.1.2)
        // PoVs LootBeam haengt an jedem ItemDrop und holt die Seltenheit nur in LootBeam.Runner.LateUpdate ueber
        // Rarity.Of(drop.m_itemData). Dort (und nur dort) laeuft das Ergebnis durch BeamRarity: Divine Orb und Mirror
        // bekommen den Strahl der Uniques (ItemRarity 3, wie die Cluster-Juwele). Rarity.Fix waere global und wuerde
        // Entzaubern, Haendlerpreise, Salvage, Lootfilter und das Zaehlen der Uniques mit aendern, darum nicht.
        const int UniqueRarity = 3;
        static int beamHooks;

        static void PatchBeam(Harmony h, List<string> failed)
        {
            try
            {
                Type tBeam = AccessTools.TypeByName("PassiveTree.LootBeam");
                Type tRunner = tBeam != null ? AccessTools.Inner(tBeam, "Runner") : null;
                MethodInfo target = tRunner != null ? AccessTools.Method(tRunner, "LateUpdate") : null;
                if (target == null) { failed.Add("LootBeam.Runner.LateUpdate"); return; }
                beamHooks = 0;
                h.Patch(target, null, null, new HarmonyMethod(AccessTools.Method(typeof(PoVDivineOrbPlugin), "BeamTranspiler")));
                if (beamHooks == 1) log.LogInfo("Lichtstrahl: Divine Orb, Corrupted Divine Orb und Mirror of Kalandra leuchten beim Drop wie Uniques.");
                else failed.Add("LootBeam (Rarity.Of " + beamHooks + "x gefunden)");
            }
            catch (Exception e) { failed.Add("LootBeam"); Fail("LootBeam", e); }
        }

        static IEnumerable<CodeInstruction> BeamTranspiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo mine = AccessTools.Method(typeof(PoVDivineOrbPlugin), "BeamRarity");
            int found = 0;   // je Lauf zaehlen: Harmony baut die Methode neu, wenn ein anderer Mod sie spaeter patcht
            foreach (CodeInstruction ci in code)
            {
                MethodInfo m = ci.operand as MethodInfo;
                if (ci.opcode == OpCodes.Call && m != null && m.Name == "Of" && m.DeclaringType != null && m.DeclaringType.FullName == "PassiveTree.Rarity")
                {
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length == 1 && ps[0].ParameterType == typeof(ItemDrop.ItemData))
                    {
                        // vorher: item -> Rarity.Of -> rarity; jetzt: item, item -> Rarity.Of -> item, rarity -> BeamRarity -> rarity
                        CodeInstruction dup = new CodeInstruction(OpCodes.Dup);
                        dup.labels.AddRange(ci.labels);
                        ci.labels.Clear();
                        yield return dup;
                        yield return ci;
                        yield return new CodeInstruction(OpCodes.Call, mine);
                        found++;
                        continue;
                    }
                }
                yield return ci;
            }
            beamHooks = found;
        }

        // int statt PassiveTree.ItemRarity (Enum auf int, im IL gleich), PoV wird nicht referenziert.
        static int BeamRarity(ItemDrop.ItemData item, int rarity)
        {
            if (item != null && item.m_dropPrefab != null)
            {
                string n = item.m_dropPrefab.name;
                if (n == PrefabName || n == MirrorName || n == CorruptName) return UniqueRarity;
            }
            return rarity;
        }

        static void Fail(string what, Exception e)
        {
            if (warned.Add("fail-" + what)) log.LogError("PoV Divine Orb, " + what + ": " + e);
        }

        static void WarnOnce(string key, string msg)
        {
            if (warned.Add(key)) log.LogWarning(msg);
        }

        // ---------------------------------------------------------------- Item (Prefab, Icon, Registrierung)

        static void OdbPostfix(ObjectDB __instance)
        {
            try
            {
                if (__instance == null || __instance.m_items == null || __instance.m_items.Count == 0) return;
                GameObject src = null;
                foreach (GameObject go in __instance.m_items)
                    if (go != null && go.name == SourcePrefab) { src = go; break; }
                EnsurePrefabs(src);
                foreach (GameObject p in new[] { prefab, mirrorPrefab, corruptPrefab })
                {
                    if (p == null || __instance.m_items.Contains(p)) continue;
                    string n = p.name;
                    __instance.m_items.RemoveAll(delegate (GameObject g) { return g != null && g.name == n; });
                    __instance.m_items.Add(p);
                }
                if (prefab == null && mirrorPrefab == null && corruptPrefab == null) return;
                if (mUpdateRegisters != null) mUpdateRegisters.Invoke(__instance, null);
                SelfCheck();
            }
            catch (Exception e) { Fail("ObjectDB", e); }
        }

        static void ScenePostfix(ZNetScene __instance)
        {
            try
            {
                if (__instance == null) return;
                GameObject src = __instance.GetPrefab(SourcePrefab);
                if (src == null && ObjectDB.instance != null) src = ObjectDB.instance.GetItemPrefab(SourcePrefab);
                EnsurePrefabs(src);
                var named = fNamedPrefabs != null ? fNamedPrefabs.GetValue(__instance) as Dictionary<int, GameObject> : null;
                foreach (GameObject p in new[] { prefab, mirrorPrefab, corruptPrefab })
                {
                    if (p == null) continue;
                    if (!__instance.m_prefabs.Contains(p)) __instance.m_prefabs.Add(p);
                    if (named != null) named[p.name.GetStableHashCode()] = p;
                }
            }
            catch (Exception e) { Fail("ZNetScene", e); }
        }

        const string DivineDescription = "A radiant orb of divine power. Use it on a rare item with all six properties: the item gains a seventh, divine property shown in red. Another orb changes it.\n\nThe divine property stays through upgrades and repairs; it fades only when the item is rerolled at the Runic Anvil.";
        const string MirrorDescription = "An ancient mirror that remembers everything it has ever shown. Use it on a weapon, armour piece, shield, ring or belt: a perfect copy appears in your inventory, with all its properties, sockets, sigils and its divine property.\n\nThe copy is Mirrored: it can no longer be modified by runes, the Runic Anvil, enchanting or a Divine Orb, and it cannot be mirrored again. The original stays as it was. Corrupted items can still be mirrored; the copy stays corrupted.";
        const string CorruptDescription = "A divine orb steeped in blood. Use it on a rare item with all six properties: one of them, chosen at random, doubles and turns red, and the item becomes Corrupted.\n\nA corrupted item can no longer be changed by runes, the Runic Anvil, enchanting, a Divine Orb or the Mirror Well. Only a Mirror of Kalandra can still copy it.";

        static void EnsurePrefabs(GameObject src)
        {
            if (prefab != null && mirrorPrefab != null && corruptPrefab != null) return;
            // Auf dem Server ist ObjectDB beim ersten Awake noch leer; die Items entstehen beim naechsten Aufruf (kein Fehler).
            if (src == null) { if (warned.Add("src")) log.LogInfo("Vorlage " + SourcePrefab + " noch nicht geladen, die Items werden gleich angelegt."); return; }
            if (holder == null)
            {
                holder = new GameObject("SenfDivineOrbPrefabs");
                holder.SetActive(false);
                UnityEngine.Object.DontDestroyOnLoad(holder);
            }
            if (prefab == null)
            {
                prefab = MakeItem(src, PrefabName, cfgName.Value, DivineDescription, IconResource, ref icon, cfgStack.Value,
                    new Color(1f, 0.55f, 0.35f, 1f), new Color(0.9f, 0.25f, 0.15f, 1f));
                if (prefab != null) log.LogInfo("Divine Orb angelegt (" + PrefabName + ", Vorlage " + SourcePrefab + ").");
            }
            if (mirrorPrefab == null)
            {
                mirrorPrefab = MakeItem(src, MirrorName, cfgMirrorName.Value, MirrorDescription, MirrorIconResource, ref mirrorIcon, cfgMirrorStack.Value,
                    new Color(0.78f, 0.88f, 1f, 1f), new Color(0.35f, 0.6f, 0.95f, 1f));
                if (mirrorPrefab != null) log.LogInfo("Mirror of Kalandra angelegt (" + MirrorName + ", Vorlage " + SourcePrefab + ").");
            }
            if (corruptPrefab == null)
            {
                corruptPrefab = MakeItem(src, CorruptName, cfgCorruptName.Value, CorruptDescription, CorruptIconResource, ref corruptIcon, cfgCorruptStack.Value,
                    new Color(0.85f, 0.12f, 0.12f, 1f), new Color(0.75f, 0.04f, 0.04f, 1f));
                if (corruptPrefab != null) log.LogInfo("Corrupted Divine Orb angelegt (" + CorruptName + ", Vorlage " + SourcePrefab + ").");
            }
        }

        static GameObject MakeItem(GameObject src, string prefabName, string name, string description, string iconResource, ref Sprite iconCache,
            int stack, Color tint, Color glow)
        {
            GameObject p = UnityEngine.Object.Instantiate(src, holder.transform, false);
            p.name = prefabName;
            ItemDrop drop = p.GetComponent<ItemDrop>();
            if (drop == null) { UnityEngine.Object.Destroy(p); WarnOnce("nodrop", SourcePrefab + " hat kein ItemDrop."); return null; }
            ItemDrop.ItemData data = drop.m_itemData.Clone();
            var shared = (ItemDrop.ItemData.SharedData)AccessTools.Method(typeof(object), "MemberwiseClone").Invoke(drop.m_itemData.m_shared, null);
            shared.m_name = name;
            shared.m_description = description;
            Sprite s = LoadIcon(iconResource, ref iconCache);
            if (s != null) shared.m_icons = new[] { s };
            shared.m_maxStackSize = stack;
            shared.m_weight = 0.1f;
            shared.m_value = 0;
            shared.m_teleportable = true;
            shared.m_itemType = ItemDrop.ItemData.ItemType.Material;
            shared.m_questItem = false;
            data.m_shared = shared;
            data.m_dropPrefab = p;
            data.m_stack = 1;
            drop.m_itemData = data;
            Tint(p, tint, glow);
            return p;
        }

        static void Tint(GameObject p, Color tint, Color glow)
        {
            try
            {
                foreach (Renderer r in p.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] mats = r.sharedMaterials;
                    if (mats == null) continue;
                    var copy = new Material[mats.Length];
                    for (int i = 0; i < mats.Length; i++)
                    {
                        if (mats[i] == null) { copy[i] = null; continue; }
                        copy[i] = new Material(mats[i]);
                        if (copy[i].HasProperty("_Color")) copy[i].color = tint;
                        if (copy[i].HasProperty("_EmissionColor")) copy[i].SetColor("_EmissionColor", glow);
                    }
                    r.sharedMaterials = copy;
                }
            }
            catch (Exception e) { Fail("Tint", e); }
        }

        static Sprite LoadIcon(string resource, ref Sprite cache)
        {
            if (cache != null) return cache;
            try
            {
                using (System.IO.Stream st = typeof(PoVDivineOrbPlugin).Assembly.GetManifestResourceStream(resource))
                {
                    if (st == null) { WarnOnce("icon-" + resource, "Icon " + resource + " fehlt im Plugin."); return null; }
                    var bytes = new byte[st.Length];
                    int read = 0;
                    while (read < bytes.Length) { int n = st.Read(bytes, read, bytes.Length - read); if (n <= 0) break; read += n; }
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    // byte[]-Fassung per Reflection: die Span-Ueberladung kann csc 5 nicht aufloesen
                    MethodInfo load = typeof(ImageConversion).GetMethod("LoadImage", new[] { typeof(Texture2D), typeof(byte[]), typeof(bool) });
                    if (load == null || !(bool)load.Invoke(null, new object[] { tex, bytes, false })) { WarnOnce("icon-" + resource, "Icon " + resource + " nicht lesbar."); return null; }
                    tex.name = "senf_" + resource.Replace("icons.", "").Replace(".png", "").Replace('-', '_');
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.filterMode = FilterMode.Bilinear;
                    cache = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                    cache.name = tex.name;
                    return cache;
                }
            }
            catch (Exception e) { Fail("Icon", e); return null; }
        }

        static string UseHint(ItemDrop.ItemData item)
        {
            if (IsOrb(item))
                return "Right-click the orb, then click a rare item with all six properties: adds a red divine property, or changes the one it has";
            if (IsMirror(item))
                return "Right-click the mirror, then click a weapon, armour piece, shield, ring or belt: a Mirrored copy appears in your inventory";
            if (IsCorruptOrb(item))
                return "Right-click the orb, then click a rare item with all six properties: one random property doubles, and the item becomes Corrupted for good";
            return null;
        }

        static bool IsCorruptOrb(ItemDrop.ItemData item)
        {
            return item != null && item.m_dropPrefab != null && item.m_dropPrefab.name == CorruptName;
        }

        // Vom Corrupted Divine Orb korrumpiert (eigener Schluessel; PoVs "pt.corrupt" allein zaehlt hier nicht).
        public static bool IsOrbCorrupted(ItemDrop.ItemData item)
        {
            return item != null && item.m_customData != null && item.m_customData.ContainsKey(CorruptKey);
        }

        static bool IsMirror(ItemDrop.ItemData item)
        {
            return item != null && item.m_dropPrefab != null && item.m_dropPrefab.name == MirrorName;
        }

        static bool IsMirrored(ItemDrop.ItemData item)
        {
            return item != null && item.m_customData != null && item.m_customData.ContainsKey(MirrorKey);
        }

        // Von PoVs Tear of the Nameless gespiegelt (PoV 7). PoV sperrt seine eigenen Runen selbst; wir sperren unsere Items.
        public static bool IsPovReflected(ItemDrop.ItemData item)
        {
            return item != null && item.m_customData != null && item.m_customData.ContainsKey(PovReflectedKey);
        }

        static bool IsPending(ItemDrop.ItemData item)
        {
            return item != null && item.m_customData != null && item.m_customData.ContainsKey(PendingKey);
        }

        // Gesperrt = gespiegelt (Mirror, Spiegelbrunnen), mit offener Brunnen-Wahl oder vom Corrupted Orb korrumpiert (1.3.0).
        // Gilt fuer alle Runen (auch Aufstieg), den Runenamboss, das Verzaubern am Runentisch, Divine Orb, Corrupted Orb und
        // den Brunnen. Der Mirror prueft selbst (WhyNotMirror) und kopiert korrumpierte Items weiter.
        public static bool IsLocked(ItemDrop.ItemData item)
        {
            return IsMirrored(item) || IsPending(item) || IsOrbCorrupted(item);
        }

        static string LockText(ItemDrop.ItemData item)
        {
            if (IsPending(item)) return PendingText;
            if (IsOrbCorrupted(item)) return CorruptedText;
            return MirroredText;
        }

        static bool IsOrb(ItemDrop.ItemData item)
        {
            return item != null && item.m_dropPrefab != null && item.m_dropPrefab.name == PrefabName;
        }

        // ---------------------------------------------------------------- Pruefen, ob ein Item den Orb nimmt

        static Cat CategoryOf(ItemDrop.ItemData it)
        {
            if (it == null || it.m_shared == null) return Cat.None;
            List<string> tags = TagsOf(it);
            // Passivbaum-Juwele, Koecher, Fackeln, Trinkets, Wisplight/Wishbone und Werkzeuge nehmen keinen Divine
            if (tags.Contains("jewel") || tags.Contains("quiver") || tags.Contains("torch") || tags.Contains("trinket")) return Cat.None;
            try { if (mIsRing != null && (bool)mIsRing.Invoke(null, new object[] { it })) return Cat.Jewel; }
            catch (Exception e) { Fail("IsRing", e); }
            if (tags.Contains("ring") || tags.Contains("belt")) return Cat.Jewel;
            switch (it.m_shared.m_itemType)
            {
                case ItemDrop.ItemData.ItemType.OneHandedWeapon:
                case ItemDrop.ItemData.ItemType.TwoHandedWeapon:
                case ItemDrop.ItemData.ItemType.TwoHandedWeaponLeft:
                case ItemDrop.ItemData.ItemType.Bow:
                    return Cat.Weapon;
                case ItemDrop.ItemData.ItemType.Shield:
                    return Cat.Shield;
                case ItemDrop.ItemData.ItemType.Helmet:
                case ItemDrop.ItemData.ItemType.Chest:
                case ItemDrop.ItemData.ItemType.Legs:
                case ItemDrop.ItemData.ItemType.Shoulder:
                    return Cat.Armour;
            }
            return Cat.None;
        }

        // null = passt, sonst der Grund (englisch wie PoV)
        static string WhyNotDivine(ItemDrop.ItemData it)
        {
            if (it == null) return "Place the orb on an item";
            if (IsLocked(it)) return LockText(it);
            if (CategoryOf(it) == Cat.None) return "A Divine Orb only works on weapons, armour, shields, rings and belts";
            return WhyNotFullRare(it);
        }

        static string WhyNotFullRare(ItemDrop.ItemData it)
        {
            return WhyNotFullRare(it, "take a divine property");
        }

        // null = identifiziertes, nicht korrumpiertes Rare-Item mit allen 6 Eigenschaften. what = Satzende fuer die
        // Meldung ("take a divine property", Spiegelbrunnen: "be reflected").
        public static string WhyNotFullRare(ItemDrop.ItemData it, string what)
        {
            if (it == null) return "No item";
            if (IsPovReflected(it)) return PovReflectedText;
            try
            {
                if (!(bool)mIsIdentified.Invoke(null, new object[] { it })) return "Identify the item first";
                if ((bool)mIsCorrupted.Invoke(null, new object[] { it })) return "Corrupted items cannot be modified";
                int rarity = Convert.ToInt32(mRarityOf.Invoke(null, new object[] { it }));
                if (rarity >= 3) return "Unique items cannot " + what;
                if (rarity != 2) return "Only rare items with all six properties can " + what;
                int prefixes = 0, suffixes = 0;
                var list = mAffixesOf.Invoke(null, new object[] { it }) as IEnumerable;
                if (list != null)
                    foreach (object a in list)
                    {
                        int place = Convert.ToInt32(pAffixPlace.GetValue(a, null));
                        if (place == 0) prefixes++;
                        else if (place == 1) suffixes++;
                    }
                int maxP = Limit(0), maxS = Limit(1);
                if (prefixes < maxP || suffixes < maxS)
                    return string.Format(Inv, "The item needs all six properties first ({0}/{1} prefixes, {2}/{3} suffixes)", prefixes, maxP, suffixes, maxS);
            }
            catch (Exception e) { Fail("WhyNot", e); return "The item cannot be read"; }
            return null;
        }

        static int Limit(int place)
        {
            try
            {
                if (mAffixLimit != null)
                    return Convert.ToInt32(mAffixLimit.Invoke(null, new object[] { Enum.ToObject(tRarityEnum, 2), Enum.ToObject(tPlaceEnum, place) }));
            }
            catch (Exception e) { Fail("AffixLimit", e); }
            return 3;
        }

        // ---------------------------------------------------------------- Rune-Ablauf von PoV

        // Eigene Items pruefen selbst; jede andere Rune (PoV) prallt an gespiegelten Items ab.
        static string WhyNotAny(string rune, ItemDrop.ItemData it, out bool own)
        {
            own = true;
            if (rune == PrefabName) return WhyNotDivine(it);
            if (rune == MirrorName) return WhyNotMirror(it);
            if (rune == CorruptName) return WhyNotCorrupt(it);
            own = IsLocked(it);
            if (own && rune == PovTearName && IsMirrored(it)) return "Mirrored items cast no reflection";
            return own ? LockText(it) : null;
        }

        static bool CanTargetPrefix(string rune, ItemDrop.ItemData it, ref bool __result)
        {
            bool own;
            string why = WhyNotAny(rune, it, out own);
            if (!own) return true;
            __result = why == null;
            return false;
        }

        static bool WhyNotPrefix(string rune, ItemDrop.ItemData it, ref string __result)
        {
            bool own;
            string why = WhyNotAny(rune, it, out own);
            if (!own) return true;
            __result = why;
            return false;
        }

        static bool ApplyPrefix(string rune, ItemDrop.ItemData it, ref string why, ref string done, ref bool __result)
        {
            if (rune == MirrorName) return ApplyMirror(it, ref why, ref done, ref __result);
            if (rune == CorruptName) return ApplyCorrupt(it, ref why, ref done, ref __result);
            if (rune != PrefabName)
            {
                if (!IsLocked(it)) return true;
                why = LockText(it); done = null; __result = false;
                return false;
            }
            why = null; done = null; __result = false;
            try
            {
                if (fLastResult != null) fLastResult.SetValue(null, null);
                if (fLastTierUp != null) fLastTierUp.SetValue(null, false);
                why = WhyNotDivine(it);
                if (why != null) return false;
                Divine old = Read(it);
                Divine d = Roll(it, old != null ? old.Entry : null);
                if (d == null) { why = "No divine property fits this item"; return false; }
                if (it.m_customData == null) it.m_customData = new Dictionary<string, string>();
                it.m_customData[DataKey] = Encode(d);
                string text = TextOf(it.m_customData[DataKey]);
                done = (old != null ? "Divine property changed: " : "Divine property added: ") + text;
                __result = true;
                Recompute(it);
                log.LogInfo("Divine Orb auf " + it.m_shared.m_name + ": " + it.m_customData[DataKey] + (old != null ? " (vorher " + old.Entry + ")" : ""));
            }
            catch (Exception e) { Fail("Apply", e); why = "The orb failed; nothing was spent"; __result = false; }
            return false;
        }

        static void Recompute(ItemDrop.ItemData it)
        {
            try
            {
                if (mRecompute != null && Player.m_localPlayer != null) mRecompute.Invoke(null, new object[] { Player.m_localPlayer, it });
            }
            catch (Exception e) { Fail("Recompute", e); }
        }

        // ---------------------------------------------------------------- Corrupted Divine Orb (1.3.0)
        // Wie der Divine Orb nur auf vollen Rares (Waffe, Ruestung, Schild, Ring, Guertel). Verdoppelt wird eine zufaellige
        // Praefix-/Suffix-Eigenschaft mit bekannten Werten; Effekt-Affixe (PoVs GearEvaluator.OncePerFamily: More, Abklingzeit,
        // fester Wert) und "inerte" Zeilen (ItemTooltip.Inert, ohne Tooltip-Zeile) nicht, wie beim Spiegelbrunnen. Die
        // Divine-Zeile gehoert nicht zu den 6 und bleibt. Danach PoVs Korruption ("pt.corrupt") und der eigene Schluessel.

        static bool corruptApiOk;

        static void CheckCorruptApi(List<string> failed)
        {
            corruptApiOk = mEnvDecode != null && mEnvWrite != null && mGearOf != null && fEnvAffixes != null && fAffDef != null && fAffPlace != null
                && fAffMods != null && fRawValue != null && fRawRolled != null && mInert != null && mOncePerFamily != null;
            if (!corruptApiOk) failed.Add("Corrupted Orb (GearEnvelope/Inert/OncePerFamily)");
            if (mCorruptSet == null) WarnOnce("corrupt-set", "ItemCorruption.Set fehlt, der Corrupted Orb setzt \"pt.corrupt\" selbst.");
        }

        static string WhyNotCorrupt(ItemDrop.ItemData it)
        {
            if (it == null) return "Place the orb on an item";
            if (IsLocked(it)) return LockText(it);
            if (CategoryOf(it) == Cat.None) return "A Corrupted Divine Orb only works on weapons, armour, shields, rings and belts";
            string why = WhyNotFullRare(it, "be corrupted");
            if (why != null) return why;
            if (!corruptApiOk) return "The Corrupted Divine Orb does not work with this Path of Valheiman version";
            try { if (CorruptCandidates(it).Count == 0) return "No property of this item can be corrupted"; }
            catch (Exception e) { Fail("CorruptCandidates", e); return "The item cannot be read"; }
            return null;
        }

        // Indizes im Umschlag (pt.gear), die verdoppelt werden duerfen.
        static List<int> CorruptCandidates(ItemDrop.ItemData it)
        {
            var res = new List<int>();
            object env = mGearOf.Invoke(null, new object[] { it });
            IList affs = env != null ? fEnvAffixes.GetValue(env) as IList : null;
            if (affs == null) return res;
            for (int i = 0; i < affs.Count; i++)
            {
                object a = affs[i];
                int place = Convert.ToInt32(fAffPlace.GetValue(a));
                if (place != 0 && place != 1) continue;
                if ((bool)mInert.Invoke(null, new object[] { a })) continue;
                if (HiddenGrant(a)) continue;
                if ((bool)mOncePerFamily.Invoke(null, new object[] { a })) continue;
                IList mods = fAffMods.GetValue(a) as IList;
                if (mods == null || mods.Count == 0) continue;
                bool known = true;
                if (pRawKnown != null) foreach (object m in mods) if (!(bool)pRawKnown.GetValue(m, null)) { known = false; break; }
                if (known) res.Add(i);
            }
            return res;
        }

        static bool ApplyCorrupt(ItemDrop.ItemData it, ref string why, ref string done, ref bool __result)
        {
            why = null; done = null; __result = false;
            try
            {
                if (fLastResult != null) fLastResult.SetValue(null, null);
                if (fLastTierUp != null) fLastTierUp.SetValue(null, false);
                why = WhyNotCorrupt(it);
                if (why != null) return false;
                List<int> cand = CorruptCandidates(it);
                int idx = cand[rng.Next(cand.Count)];
                float f = cfgCorruptFactor.Value;
                string raw;
                if (!it.m_customData.TryGetValue("pt.gear", out raw) || string.IsNullOrEmpty(raw)) { why = "The item cannot be read"; return false; }
                // Frisch dekodiert (nicht PoVs Cache aus GearEnvelope.Of): scheitert etwas vor Write, bleibt das Item unveraendert.
                object env = mEnvDecode.Invoke(null, new object[] { raw });
                IList affs = env != null ? fEnvAffixes.GetValue(env) as IList : null;
                if (affs == null || idx >= affs.Count) { why = "The item cannot be read"; return false; }
                object a = affs[idx];
                string def = fAffDef.GetValue(a) as string;
                foreach (object m in (IList)fAffMods.GetValue(a))
                {
                    fRawValue.SetValue(m, (float)fRawValue.GetValue(m) * f);
                    fRawRolled.SetValue(m, (float)fRawRolled.GetValue(m) * f);
                }
                mEnvWrite.Invoke(env, new object[] { it });
                if (mCorruptSet != null) mCorruptSet.Invoke(null, new object[] { it });
                if (!it.m_customData.ContainsKey(PovCorruptKey)) it.m_customData[PovCorruptKey] = "1";
                it.m_customData[CorruptKey] = "1|" + idx.ToString(Inv) + "|" + def + "|" + f.ToString("R", Inv);
                InvalidateAffixes(it);
                Recompute(it);
                string line = AffixText(it, def);
                done = "Corrupted" + (line != null ? ": " + line : ": one property doubled");
                __result = true;
                log.LogInfo("Corrupted Divine Orb auf " + it.m_shared.m_name + ": Eigenschaft " + idx + " (" + def + ") mal " + f.ToString("0.##", Inv) +
                    ", aus " + cand.Count + " moeglichen; " + PovCorruptKey + " gesetzt.");
            }
            catch (Exception e) { Fail("Corrupt", e); why = "The orb failed; nothing was spent"; __result = false; }
            return false;
        }

        // PoV 7.1 (ItemTooltip.GearRows): Eigenschaften, die einen Gem gewaehren (ItemGrants.GrantingAffix), bekommen keine
        // Tooltip-Zeile. Sie zaehlen darum weder als Kandidat noch beim Abzaehlen der roten Zeile. Unter 7.0.2 gibt es die
        // Methode nicht (dort hat jede Eigenschaft ihre Zeile): false.
        static bool HiddenGrant(object affix)
        {
            if (mGrantingAffix == null || fAffDef == null || affix == null) return false;
            try { return (bool)mGrantingAffix.Invoke(null, new object[] { fAffDef.GetValue(affix) as string }); }
            catch (Exception e) { Fail("ItemGrants.GrantingAffix", e); return false; }
        }

        // Text der Eigenschaft def ueber Valheiman.Api.Items.Affixes (null, falls nicht gefunden).
        static string AffixText(ItemDrop.ItemData it, string def)
        {
            try
            {
                if (pAffixText == null || pAffixId == null) return null;
                var list = mAffixesOf.Invoke(null, new object[] { it }) as IEnumerable;
                if (list != null)
                    foreach (object a in list)
                        if ((pAffixId.GetValue(a, null) as string) == def) return pAffixText.GetValue(a, null) as string;
            }
            catch (Exception e) { Fail("AffixText", e); }
            return null;
        }

        // Index der roten Zeile oder -1.
        static int CorruptIndex(ItemDrop.ItemData it)
        {
            string raw;
            if (it == null || it.m_customData == null || !it.m_customData.TryGetValue(CorruptKey, out raw) || raw == null) return -1;
            string[] p = raw.Split('|');
            int i;
            if (p.Length < 2 || p[0] != "1" || !int.TryParse(p[1], NumberStyles.Integer, Inv, out i)) return -1;
            return i;
        }

        // PoVs Klick-Pruefung (Identify.RuneTarget.Prefix) laesst auf korrumpierten Items nur Insight, Wetzsteine,
        // Aufstieg und Sigille zu und bricht sonst vor RuneActions ab. Der Mirror of Kalandra soll sie weiter kopieren:
        // hinter dem Aufruf von ItemCorruption.Is(item) dieser Sperre steht ein Tor mit dem Runennamen (lokal 2).
        // 1.3.2: PoV 7.1 hat davor eine Legendary-Sperre mit einem eigenen ItemCorruption.Is (Rune of Corruption auf einem
        // schon korrumpierten Legendary). Gesucht wird darum das erste Is nach "ldloc.2; ldstr PT_RuneOfInsight", hinter dem
        // PoVs ItemCorruption.TellCannotModify folgt (PoV 7.0.2 und 7.1.2 gleich); sonst wird nichts geaendert.
        static int mirrorGateHooks;
        static int mirrorGateAt = -1;

        static void PatchMirrorOnCorrupted(Harmony h, List<string> failed)
        {
            try
            {
                Type tIdentify = AccessTools.TypeByName("PassiveTree.Identify");
                Type tTarget = tIdentify != null ? AccessTools.Inner(tIdentify, "RuneTarget") : null;
                MethodInfo target = tTarget != null ? AccessTools.Method(tTarget, "Prefix") : null;
                if (target == null) { failed.Add("Identify.RuneTarget.Prefix (Mirror auf Corrupted)"); return; }
                mirrorGateHooks = 0;
                h.Patch(target, null, null, new HarmonyMethod(AccessTools.Method(typeof(PoVDivineOrbPlugin), "RuneTargetTranspiler")));
                if (mirrorGateHooks == 1)
                    log.LogInfo("Mirror of Kalandra kopiert auch korrumpierte Items (Tor hinter ItemCorruption.Is der Korrumpiert-Sperre, IL-Stelle " + mirrorGateAt + ").");
                else failed.Add("Mirror auf Corrupted (Korrumpiert-Sperre mit Runenname und TellCannotModify " + mirrorGateHooks + "x gefunden)");
            }
            catch (Exception e) { failed.Add("Mirror auf Corrupted"); Fail("RuneTarget", e); }
        }

        static IEnumerable<CodeInstruction> RuneTargetTranspiler(IEnumerable<CodeInstruction> code)
        {
            MethodInfo gate = AccessTools.Method(typeof(PoVDivineOrbPlugin), "CorruptGate");
            var list = new List<CodeInstruction>(code);
            // je Lauf neu bestimmen: Harmony baut die Methode neu, wenn ein anderer Mod sie spaeter patcht
            mirrorGateHooks = 0;
            mirrorGateAt = -1;
            // Vorbedingung: lokal 2 ist der Runenname (ldloc.2; ldstr "PT_RuneOfInsight"; ...), sonst nichts aendern.
            int insight = -1;
            for (int i = 0; i + 1 < list.Count; i++)
                if (list[i].opcode == OpCodes.Ldloc_2 && list[i + 1].opcode == OpCodes.Ldstr && (list[i + 1].operand as string) == "PT_RuneOfInsight") { insight = i; break; }
            if (insight < 0) return list;
            int at = -1;
            for (int i = insight + 2; i < list.Count; i++)
                if (IsCorruptionCall(list[i], "Is"))
                {
                    if (TellsCannotModify(list, i)) at = i;
                    break;
                }
            if (at < 0) return list;
            // vorher: item -> Is -> bool; jetzt: item -> Is -> bool, name -> CorruptGate -> bool
            list.Insert(at + 1, new CodeInstruction(OpCodes.Ldloc_2));
            list.Insert(at + 2, new CodeInstruction(OpCodes.Call, gate));
            mirrorGateHooks = 1;
            mirrorGateAt = at;
            return list;
        }

        static bool IsCorruptionCall(CodeInstruction ci, string name)
        {
            MethodInfo m = ci.operand as MethodInfo;
            return (ci.opcode == OpCodes.Call || ci.opcode == OpCodes.Callvirt) && m != null && m.Name == name && m.DeclaringType != null
                && m.DeclaringType.FullName == "PassiveTree.ItemCorruption";
        }

        // Hinter dem Is: Sprung und gleich danach PoVs Meldung "Corrupted items cannot be modified" (TellCannotModify).
        static bool TellsCannotModify(List<CodeInstruction> list, int i)
        {
            for (int k = i + 1; k <= i + 3 && k < list.Count; k++)
                if (IsCorruptionCall(list[k], "TellCannotModify")) return true;
            return false;
        }

        static bool CorruptGate(bool corrupted, string rune)
        {
            if (corrupted && rune == MirrorName)
            {
                if (log != null) log.LogInfo("Mirror of Kalandra auf ein korrumpiertes Item: PoVs Korrumpiert-Sperre beim Runenklick uebersprungen, der Mirror prueft selbst.");
                return false;
            }
            return corrupted;
        }

        // ---------------------------------------------------------------- PoV 7: Werte beim Laden schuetzen (1.3.1)
        // PoV 7 (PassiveTree.Loot.AffixRefresh.Refresh, bei Inventory.Load und vor Inventory.AddItem) rechnet jedes Item
        // einmal je Katalog-Stempel (GearEnvelope.Extensions[1] gegen LootCatalog.Stamp) neu: Sprosse aus Rolled, geklemmt
        // auf die Spanne der Stufe, dann Normalwert fuer Rolled und Value. Unsere Faktoren (Corrupted Orb: eine Eigenschaft
        // mal Faktor; Spiegelbrunnen: verdoppelt/umgedreht je Zeile) gingen dabei verloren: verdoppelt -> Hoechstwert der
        // Spanne, umgedreht -> Mindestwert. Schutz: Prefix rechnet die Faktoren nur dann heraus, wenn PoV wirklich neu
        // rechnet (Stempel weicht ab); PoV ordnet die echte Sprosse den heutigen Spannen zu; Postfix rechnet sie wieder
        // hinein. Faktoren mehrerer Quellen je Eigenschaft werden multipliziert. Faktor 0 laesst sich nicht herausrechnen;
        // er wird nach PoV einfach wieder angewendet (Wert bleibt 0). Unter PoV 6 gibt es AffixRefresh nicht: kein Patch.
        static readonly List<Func<ItemDrop.ItemData, float[]>> refreshSources = new List<Func<ItemDrop.ItemData, float[]>>();
        static MethodInfo mCatalogStamp;
        static FieldInfo fEnvExtensions;
        static bool refreshGuardOn;

        // Fuer den Spiegelbrunnen: liefert je PoV-Eigenschaft den Faktor (1 = unveraendert) oder null, wenn das Item nicht
        // betroffen ist. Gefragt wird nur bei Items mit "senfdeckel.reflected" oder "senfdeckel.corrupted".
        public static void AddRefreshFactors(Func<ItemDrop.ItemData, float[]> source)
        {
            if (source != null && !refreshSources.Contains(source)) refreshSources.Add(source);
        }

        public static bool RefreshGuardActive { get { return refreshGuardOn; } }

        static void PatchRefreshGuard(Harmony h)
        {
            Type tRefresh = AccessTools.TypeByName("PassiveTree.Loot.AffixRefresh");
            if (tRefresh == null) { log.LogInfo("PoV ohne AffixRefresh (vor 7.0): Werte-Schutz nicht noetig."); return; }
            MethodInfo target = AccessTools.Method(tRefresh, "Refresh", new[] { typeof(ItemDrop.ItemData) });
            mCatalogStamp = tLootCatalog != null ? AccessTools.PropertyGetter(tLootCatalog, "Stamp") : null;
            fEnvExtensions = AccessTools.Field(tGearEnvelope, "Extensions");
            if (target == null || mCatalogStamp == null || fEnvExtensions == null || fEnvExtensions.FieldType != typeof(string[]) ||
                mEnvDecode == null || mEnvWrite == null || fEnvAffixes == null || fAffMods == null || fRawValue == null || fRawRolled == null)
            {
                log.LogWarning("PoV 7: Werte-Schutz nicht moeglich (AffixRefresh.Refresh, LootCatalog.Stamp oder GearEnvelope geaendert). " +
                               "Verdoppelte/umgedrehte Werte (Corrupted Orb, Spiegelbrunnen) fallen beim naechsten PoV-Katalogwechsel auf Normalwerte.");
                return;
            }
            try
            {
                h.Patch(target, new HarmonyMethod(typeof(PoVDivineOrbPlugin), "RefreshPrefix"),
                                new HarmonyMethod(typeof(PoVDivineOrbPlugin), "RefreshPostfix"));
                refreshGuardOn = true;
                log.LogInfo("PoV 7: Werte-Schutz an: Corrupted-Orb- und Spiegelbrunnen-Faktoren ueberstehen PoVs Neuberechnung beim Laden.");
            }
            catch (Exception e) { Fail("AffixRefresh.Refresh", e); }
        }

        // Faktor je Eigenschaft (Laenge = Anzahl Affixe) oder null, wenn nichts zu tun ist.
        static float[] RefreshFactors(ItemDrop.ItemData it, IList affs)
        {
            float[] f = null;
            string raw;
            if (it.m_customData.TryGetValue(CorruptKey, out raw) && !string.IsNullOrEmpty(raw))
            {
                // "1|<Affix-Index>|<Def>|<Faktor>"
                string[] p = raw.Split('|');
                int idx; float fac;
                if (p.Length >= 4 && p[0] == "1" && int.TryParse(p[1], NumberStyles.Integer, Inv, out idx) &&
                    float.TryParse(p[3], NumberStyles.Float, Inv, out fac) && idx >= 0 && idx < affs.Count &&
                    (fAffDef.GetValue(affs[idx]) as string) == p[2] && fac != 1f)
                {
                    f = Ones(affs.Count);
                    f[idx] *= fac;
                }
                else WarnOnce("refresh-corrupt", "Corrupted-Daten passen nicht zum Item (" + raw + "); Wert bleibt PoV ueberlassen.");
            }
            foreach (Func<ItemDrop.ItemData, float[]> src in refreshSources)
            {
                float[] g = null;
                try { g = src(it); }
                catch (Exception e) { Fail("Werte-Schutz-Quelle", e); }
                if (g == null) continue;
                if (g.Length != affs.Count) g = PadAppended(it, g, affs);
                if (g == null) continue;
                if (f == null) f = Ones(affs.Count);
                for (int i = 0; i < g.Length; i++) f[i] *= g[i];
            }
            if (f == null) return null;
            foreach (float x in f) if (x != 1f) return f;
            return null;
        }

        // 1.3.2 (PoV 7.1): Der Looking-Glass-Amboss macht aus einem Rare ein Legendary. Er klont das Rare samt aller
        // Item-Daten (also auch "senfdeckel.reflected") und haengt die vom Unique uebernommenen Eigenschaften mit Place
        // Reflected (2) hinten an (ReflectionRecipe.Forge). Die Faktoren gelten dann fuer die ersten Eigenschaften, die
        // angehaengten bleiben 1. Passt es anders nicht (kuerzer, oder dahinter keine Reflected-Eigenschaften): null.
        static float[] PadAppended(ItemDrop.ItemData it, float[] g, IList affs)
        {
            bool reflectedTail = g.Length < affs.Count && fAffPlace != null;
            if (reflectedTail)
                for (int i = g.Length; i < affs.Count; i++)
                    if (Convert.ToInt32(fAffPlace.GetValue(affs[i])) != ReflectedPlace) { reflectedTail = false; break; }
            if (!reflectedTail)
            {
                WarnOnce("refresh-len", "Faktoren passen nicht zur Zahl der Eigenschaften (" + g.Length + " statt " + affs.Count + "); Werte bleiben PoV ueberlassen.");
                return null;
            }
            float[] f = Ones(affs.Count);
            Array.Copy(g, f, g.Length);
            log.LogInfo("Werte-Schutz: " + (it.m_shared != null ? it.m_shared.m_name : "?") + " hat " + (affs.Count - g.Length) +
                        " uebernommene Eigenschaft(en) (Looking-Glass/Legendary); Faktoren fuer die ersten " + g.Length + " von " + affs.Count + ".");
            return f;
        }

        static float[] Ones(int n)
        {
            var f = new float[n];
            for (int i = 0; i < n; i++) f[i] = 1f;
            return f;
        }

        static void ScaleMods(object affix, float f)
        {
            foreach (object m in (IList)fAffMods.GetValue(affix))
            {
                fRawValue.SetValue(m, (float)fRawValue.GetValue(m) * f);
                fRawRolled.SetValue(m, (float)fRawRolled.GetValue(m) * f);
            }
        }

        static void RefreshPrefix(ItemDrop.ItemData item, out float[] __state)
        {
            __state = null;
            try
            {
                if (item == null || item.m_customData == null) return;
                if (!item.m_customData.ContainsKey(CorruptKey) && !item.m_customData.ContainsKey(ReflectedKey)) return;
                string raw;
                if (!item.m_customData.TryGetValue("pt.gear", out raw) || string.IsNullOrEmpty(raw)) return;
                string stamp = mCatalogStamp.Invoke(null, null) as string;
                if (string.IsNullOrEmpty(stamp)) return;                       // PoV rechnet dann nichts
                object env = mEnvDecode.Invoke(null, new object[] { raw });
                if (env == null) return;
                string[] ext = fEnvExtensions.GetValue(env) as string[];
                if (ext != null && ext.Length > 1 && ext[1] == stamp) return;  // schon auf heutigem Stand: PoV rechnet nichts
                IList affs = fEnvAffixes.GetValue(env) as IList;
                if (affs == null || affs.Count == 0) return;
                float[] f = RefreshFactors(item, affs);
                if (f == null) return;
                for (int i = 0; i < f.Length; i++)
                    if (f[i] != 1f && f[i] != 0f) ScaleMods(affs[i], 1f / f[i]);
                mEnvWrite.Invoke(env, new object[] { item });
                __state = f;
            }
            catch (Exception e) { Fail("Werte-Schutz (vor PoV)", e); __state = null; }
        }

        static void RefreshPostfix(ItemDrop.ItemData item, float[] __state)
        {
            if (__state == null) return;
            try
            {
                string raw;
                if (!item.m_customData.TryGetValue("pt.gear", out raw) || string.IsNullOrEmpty(raw)) return;
                object env = mEnvDecode.Invoke(null, new object[] { raw });
                IList affs = env != null ? fEnvAffixes.GetValue(env) as IList : null;
                if (affs == null || affs.Count != __state.Length)
                {
                    WarnOnce("refresh-post", "Nach PoVs Neuberechnung passt die Zahl der Eigenschaften nicht mehr; Faktoren nicht wieder angewendet.");
                    return;
                }
                for (int i = 0; i < __state.Length; i++)
                    if (__state[i] != 1f) ScaleMods(affs[i], __state[i]);
                mEnvWrite.Invoke(env, new object[] { item });
                InvalidateAffixes(item);
            }
            catch (Exception e) { Fail("Werte-Schutz (nach PoV)", e); }
        }

        // ---------------------------------------------------------------- Mirror of Kalandra

        static string WhyNotMirror(ItemDrop.ItemData it)
        {
            if (it == null) return "Place the mirror on an item";
            if (IsMirrored(it)) return "Mirrored items cannot be mirrored again";
            if (IsPovReflected(it)) return "Reflected items cannot be mirrored";
            if (IsPending(it)) return PendingText;
            if (IsLegendary(it)) return "Legendary items cannot be mirrored";
            if (CategoryOf(it) == Cat.None) return "The mirror only copies weapons, armour, shields, rings and belts";
            bool content;
            string key = BlockingKey(it, out content);
            if (key == null) return null;
            return content ? "This item holds contents or a unique id (" + key + ") and cannot be mirrored"
                           : "This item carries data of another mod (" + key + ") and cannot be mirrored";
        }

        // 1.3.2: Legendary (PoV 7.1, Looking-Glass-Amboss) gilt bei PoV als fertig; PoVs Runenklick sperrt dort jede Rune ausser
        // Wetzstein und Rune of Corruption. Der Mirror sagt es selbst (auch fuer die Zielmarkierung ueber CanTarget).
        static bool IsLegendary(ItemDrop.ItemData it)
        {
            try { return it != null && mRarityOf != null && Convert.ToInt32(mRarityOf.Invoke(null, new object[] { it })) >= LegendaryRarity; }
            catch (Exception e) { Fail("RarityOf", e); return false; }
        }

        // Erster Schluessel in m_customData, der das Spiegeln verhindert, sonst null. content: Inhalt/Einzelstueck (RefuseKeys).
        static string BlockingKey(ItemDrop.ItemData it, out bool content)
        {
            content = false;
            if (it.m_customData == null) return null;
            foreach (string k in it.m_customData.Keys)
            {
                if (KeyIn(k, DropKeys)) continue;
                if (KeyIn(k, RefuseKeys)) { content = true; return k; }
                if (KeyIn(k, CopyKeys)) continue;
                return k;
            }
            return null;
        }

        static bool KeyIn(string key, string[] list)
        {
            foreach (string e in list)
            {
                if (e.EndsWith(".", StringComparison.Ordinal))
                {
                    if (key.StartsWith(e, StringComparison.Ordinal)) return true;
                }
                else if (key == e || (key.Length > e.Length && key[e.Length] == '.' && key.StartsWith(e, StringComparison.Ordinal))) return true;
            }
            return false;
        }

        // Beyond macht beim eigenen Spiegeln dasselbe: PoVs Affix-Zwischenspeicher fuer das neue Item verwerfen.
        static void InvalidateAffixes(ItemDrop.ItemData it)
        {
            try { if (mInvalidateAffixes != null) mInvalidateAffixes.Invoke(null, new object[] { it }); }
            catch (Exception e) { Fail("ItemAffixes.Invalidate", e); }
        }

        // Kopie mit allen Daten (Clone kopiert auch m_customData) ins eigene Inventar, markiert als Mirrored.
        // Kein Platz: nichts passiert, der Spiegel bleibt (PoV verbraucht ihn nur bei Erfolg).
        static bool ApplyMirror(ItemDrop.ItemData it, ref string why, ref string done, ref bool __result)
        {
            why = null; done = null; __result = false;
            try
            {
                if (fLastResult != null) fLastResult.SetValue(null, null);
                if (fLastTierUp != null) fLastTierUp.SetValue(null, false);
                why = WhyNotMirror(it);
                if (why != null)
                {
                    log.LogInfo("Mirror of Kalandra abgelehnt" + (it != null && it.m_shared != null ? " (" + it.m_shared.m_name + ")" : "") + ": " + why);
                    return false;
                }
                Player pl = Player.m_localPlayer;
                Inventory inv = pl != null ? pl.GetInventory() : null;
                if (inv == null) { why = "No inventory for the copy"; return false; }
                if (!inv.HaveEmptySlot()) { why = "Make room in your inventory for the copy"; return false; }
                ItemDrop.ItemData copy = it.Clone();
                copy.m_equipped = false;
                copy.m_lastProjectile = null;
                copy.m_stack = 1;
                if (copy.m_customData == null) copy.m_customData = new Dictionary<string, string>();
                int dropped = 0;
                foreach (string k in new List<string>(copy.m_customData.Keys))
                    if (KeyIn(k, DropKeys)) { copy.m_customData.Remove(k); dropped++; }
                copy.m_customData[MirrorKey] = "1";
                InvalidateAffixes(copy);
                if (!inv.AddItem(copy)) { why = "Make room in your inventory for the copy"; return false; }
                done = "Mirrored copy created: " + Localize(it.m_shared.m_name);
                __result = true;
                log.LogInfo("Mirror of Kalandra auf " + it.m_shared.m_name + " (Stufe " + it.m_quality + ", " + (copy.m_customData.Count - 1) +
                            " Datenschluessel kopiert, " + dropped + " Zustandsschluessel weggelassen).");
            }
            catch (Exception e) { Fail("Mirror", e); why = "The mirror failed; nothing was spent"; __result = false; }
            return false;
        }

        // Valheims Localization liegt in assembly_guiutils (nicht referenziert), darum per Reflection.
        static string Localize(string token)
        {
            try
            {
                Type t = AccessTools.TypeByName("Localization");
                object inst = t != null ? AccessTools.Property(t, "instance").GetValue(null, null) : null;
                MethodInfo m = t != null ? AccessTools.Method(t, "Localize", new[] { typeof(string) }) : null;
                if (inst != null && m != null) return (string)m.Invoke(inst, new object[] { token });
            }
            catch (Exception e) { Fail("Localize", e); }
            return token;
        }

        // Runenamboss: gespiegelte Items lassen sich nicht bearbeiten (PoV zeigt den Grund und sperrt die Aktion).
        static void ValidatePostfix(object p, ref string __result)
        {
            try
            {
                if (p == null || fPlanItem == null) return;
                var it = fPlanItem.GetValue(p) as ItemDrop.ItemData;
                if (IsLocked(it)) __result = LockText(it);
            }
            catch (Exception e) { Fail("Validate", e); }
        }

        // Verzaubern am Runentisch (UI.EnchantWindow, laeuft nicht ueber Craft.Validate): Enchants.Apply fragt selbst
        // Enchants.Why, darum sperrt dieser Postfix Anzeige und Anwenden; Entfernen hat einen eigenen Prefix (1.2.0).
        static void EnchantWhyPostfix(ItemDrop.ItemData it, ref string __result)
        {
            try { if (IsLocked(it)) __result = LockText(it); }
            catch (Exception e) { Fail("Enchants.Why", e); }
        }

        static bool EnchantRemovePrefix(ItemDrop.ItemData it, ref string why, ref bool __result)
        {
            if (!IsLocked(it)) return true;
            why = LockText(it);
            __result = false;
            return false;
        }

        // ---------------------------------------------------------------- Wuerfeln, Speichern, Lesen

        static Divine Roll(ItemDrop.ItemData it, string avoid)
        {
            Cat cat = CategoryOf(it);
            var options = new List<Entry>();
            foreach (Entry e in Pool) if (e.Cat == cat && e.Id != avoid) options.Add(e);
            if (options.Count == 0) foreach (Entry e in Pool) if (e.Cat == cat) options.Add(e);
            if (options.Count == 0) return null;
            Entry pick = options[rng.Next(options.Count)];

            string stat = pick.Stat, form = pick.Form, chips = pick.Chips;
            if (pick.Variant == VarElement) chips = "Physical," + Elements[rng.Next(Elements.Length)];
            else if (pick.Variant == VarPool) stat = rng.Next(2) == 0 ? "MaxStaminaFlat" : "MaxEitrFlat";
            else if (pick.Variant == VarAttr || pick.Variant == VarSpeed)
            {
                List<string> tags = TagsOf(it);
                bool magic = tags.Contains("magical");
                bool ranged = tags.Contains("ranged") || it.m_shared.m_itemType == ItemDrop.ItemData.ItemType.Bow;
                if (pick.Variant == VarAttr) stat = magic ? "AttrSpirit" : ranged ? "AttrFinesse" : "AttrMight";
                else if (magic) { stat = "CastSpeedPct"; form = null; }
            }

            float scale = ScaleFor(it);
            int steps = Mathf.Max(0, Mathf.RoundToInt((pick.Max - pick.Min) / pick.Step));
            float baseShown = pick.Min + pick.Step * rng.Next(steps + 1);
            var d = new Divine();
            d.Entry = pick.Id;
            d.Stat = stat;
            d.Form = form ?? "native";
            d.Chips = chips ?? "";
            d.Shown = Snap(baseShown * scale, pick.Step);
            d.Lo = Snap(pick.Min * scale, pick.Step);
            d.Hi = Snap(pick.Max * scale, pick.Step);
            float sign = pick.Neg ? -1f : 1f;
            d.Value = d.Shown * (pick.Pct ? 0.01f : 1f) * sign;
            return d;
        }

        static float Snap(float v, float step)
        {
            float s = Mathf.Round(v / step) * step;
            if (s < step) s = step;
            return (float)Math.Round(s, 3);
        }

        static float ScaleFor(ItemDrop.ItemData it)
        {
            int level = 0;
            try { level = Convert.ToInt32(mItemLevel.Invoke(null, new object[] { it })); }
            catch (Exception e) { Fail("ItemLevel", e); }
            if (level >= 130) return cfgScaleHigh.Value;
            if (level >= 77) return cfgScaleMid.Value;
            return cfgScaleLow.Value;
        }

        static List<string> TagsOf(ItemDrop.ItemData it)
        {
            var result = new List<string>();
            try
            {
                var list = mTagsOf.Invoke(null, new object[] { it }) as IEnumerable;
                if (list != null) foreach (object o in list) if (o != null) result.Add(o.ToString());
            }
            catch (Exception e) { Fail("TagsOf", e); }
            return result;
        }

        static string Encode(Divine d)
        {
            return string.Join(";", new[] {
                "1", d.Entry, d.Stat, d.Form, d.Chips,
                d.Value.ToString("R", Inv), d.Shown.ToString("R", Inv), d.Lo.ToString("R", Inv), d.Hi.ToString("R", Inv) });
        }

        static bool HasDivine(ItemDrop.ItemData it)
        {
            return it != null && it.m_customData != null && it.m_customData.ContainsKey(DataKey);
        }

        static Divine Read(ItemDrop.ItemData it)
        {
            string raw;
            if (it == null || it.m_customData == null || !it.m_customData.TryGetValue(DataKey, out raw)) return null;
            return Parse(raw);
        }

        static Divine Parse(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            Divine d;
            if (parsed.TryGetValue(raw, out d)) return d;
            d = null;
            try
            {
                string[] p = raw.Split(';');
                if (p.Length >= 9 && p[0] == "1")
                {
                    var x = new Divine();
                    x.Entry = p[1]; x.Stat = p[2]; x.Form = p[3]; x.Chips = p[4];
                    x.Value = float.Parse(p[5], Inv); x.Shown = float.Parse(p[6], Inv);
                    x.Lo = float.Parse(p[7], Inv); x.Hi = float.Parse(p[8], Inv);
                    string why;
                    x.Mod = MakeMod(x.Stat, x.Form, x.Chips, x.Value, out why);
                    if (x.Mod == null) WarnOnce("parse-" + raw, "Divine-Eintrag nicht lesbar (" + why + "): " + raw);
                    else d = x;
                }
                else WarnOnce("format-" + raw, "Divine-Eintrag in unbekanntem Format: " + raw);
            }
            catch (Exception e) { Fail("Parse " + raw, e); }
            if (parsed.Count > 500) parsed.Clear();
            parsed[raw] = d;
            return d;
        }

        // 1.3.2: Attribut-Namen. PoV bis 7.1.0: AttrMight/AttrFinesse/AttrSpirit; ab 7.1.1 AttrStrength/AttrDexterity/
        // AttrIntelligence (gleiche Stat-Zahlen 246-248; 7.1.x liest die alten Namen ueber Attrs.OldNames weiter). Gespeichert
        // wird der alte Name (lesen beide Generationen). Kennt die laufende PoV-Version einen Namen nicht, gilt der Name der
        // anderen Generation (einmal je Name im Log).
        static readonly Dictionary<string, string> liveStat = new Dictionary<string, string>();

        static string AttrCounterpart(string stat)
        {
            switch (stat)
            {
                case "AttrMight": return "AttrStrength";
                case "AttrFinesse": return "AttrDexterity";
                case "AttrSpirit": return "AttrIntelligence";
                case "AttrStrength": return "AttrMight";
                case "AttrDexterity": return "AttrFinesse";
                case "AttrIntelligence": return "AttrSpirit";
            }
            return null;
        }

        static string LiveStat(string stat)
        {
            string other = AttrCounterpart(stat);
            if (other == null) return stat;
            string live;
            if (liveStat.TryGetValue(stat, out live)) return live;
            live = stat;
            if (!Parses(stat) && Parses(other))
            {
                live = other;
                log.LogInfo("Attribut-Name " + stat + " kennt diese PoV-Version nicht, gelesen als " + other + ".");
            }
            liveStat[stat] = live;
            return live;
        }

        static bool Parses(string stat)
        {
            try
            {
                object row = Activator.CreateInstance(tAttributeRow);
                fRowAttribute.SetValue(row, stat);
                fRowValue.SetValue(row, 1f);
                fRowForm.SetValue(row, "flat");
                object[] args = { row, null, null };
                return (bool)mParse.Invoke(null, args);
            }
            catch (Exception e) { Fail("Parse " + stat, e); return false; }
        }

        static object NewRow(string stat, string form, string chips, float value)
        {
            object row = Activator.CreateInstance(tAttributeRow);
            fRowAttribute.SetValue(row, LiveStat(stat));
            fRowValue.SetValue(row, value);
            fRowForm.SetValue(row, form == "native" ? null : form);
            var list = fRowChips.GetValue(row) as List<string>;
            if (list == null) { list = new List<string>(); fRowChips.SetValue(row, list); }
            list.Clear();
            if (!string.IsNullOrEmpty(chips)) foreach (string c in chips.Split(',')) if (c.Length > 0) list.Add(c);
            return row;
        }

        static object MakeMod(string stat, string form, string chips, float value, out string why)
        {
            why = null;
            object row = NewRow(stat, form, chips, value);
            object[] args = { row, null, null };
            bool ok = (bool)mParse.Invoke(null, args);
            if (!ok) { why = args[2] as string; return null; }
            return args[1];
        }

        // ---------------------------------------------------------------- Schnittstelle fuer PoV Mirror Well (1.2.0)

        public static bool IsRing(ItemDrop.ItemData it)
        {
            if (it == null || it.m_shared == null) return false;
            try { if (mIsRing != null) return (bool)mIsRing.Invoke(null, new object[] { it }); }
            catch (Exception e) { Fail("IsRing", e); }
            return TagsOf(it).Contains("ring");
        }

        public static bool HasDivineLine(ItemDrop.ItemData it)
        {
            return Read(it) != null;
        }

        // Text der Divine-Zeile mit dem Wert mal factor (1 = wie gespeichert); null ohne Divine-Zeile.
        public static string DivineLineText(ItemDrop.ItemData it, float factor)
        {
            Divine d = Read(it);
            if (d == null) return null;
            try
            {
                string t = mDescribe.Invoke(null, new object[] { NewRow(d.Stat, d.Form, d.Chips, d.Value * factor) }) as string;
                if (!string.IsNullOrEmpty(t)) return t;
            }
            catch (Exception e) { Fail("Describe", e); }
            return d.Stat + " " + (d.Shown * factor).ToString("0.##", Inv);
        }

        // Divine-Wert dauerhaft mal factor (Spiegelbrunnen: 2 = verdoppelt, -1 = umgedreht). Lo/Hi bleiben als Bereich.
        public static bool ScaleDivineLine(ItemDrop.ItemData it, float factor)
        {
            Divine d = Read(it);
            if (d == null) return false;
            var x = new Divine();
            x.Entry = d.Entry; x.Stat = d.Stat; x.Form = d.Form; x.Chips = d.Chips;
            x.Value = d.Value * factor; x.Shown = d.Shown * factor; x.Lo = d.Lo; x.Hi = d.Hi;
            it.m_customData[DataKey] = Encode(x);
            return Read(it) != null;
        }

        static string TextOf(string raw)
        {
            Divine d = Parse(raw);
            if (d == null) return "Unknown divine property";
            if (d.Text != null) return d.Text;
            try
            {
                d.Text = mDescribe.Invoke(null, new object[] { NewRow(d.Stat, d.Form, d.Chips, d.Value) }) as string;
            }
            catch (Exception e) { Fail("Describe", e); }
            if (string.IsNullOrEmpty(d.Text)) d.Text = d.Stat + " " + d.Shown.ToString("0.##", Inv);
            return d.Text;
        }

        // ---------------------------------------------------------------- Werte einrechnen

        static IList modList;

        static void AddStatsPostfix(object target, Player player)
        {
            try
            {
                if (target == null || player == null) return;
                Inventory inv = player.GetInventory();
                if (inv == null) return;
                var items = new HashSet<ItemDrop.ItemData>();
                var worn = mWorn.Invoke(null, new object[] { inv }) as IEnumerable;
                if (worn != null) foreach (object o in worn) { var i = o as ItemDrop.ItemData; if (i != null) items.Add(i); }
                var rings = mRings.Invoke(null, new object[] { player }) as IEnumerable;
                if (rings != null) foreach (object o in rings) { var i = o as ItemDrop.ItemData; if (i != null) items.Add(i); }
                if (items.Count == 0) return;
                object before = fStampItem.GetValue(target);
                foreach (ItemDrop.ItemData it in items)
                {
                    Divine d = Read(it);
                    if (d == null || d.Mod == null) continue;
                    if (modList == null) modList = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(tMod));
                    modList.Clear();
                    object box = d.Mod;
                    float effect = 1f;
                    if (mEffect != null) { try { effect = (float)mEffect.Invoke(null, new object[] { it }); } catch (Exception e) { Fail("Effect", e); } }
                    if (Mathf.Abs(effect - 1f) > 0.0001f)
                    {
                        box = CopyMod(d.Mod);
                        fModValue.SetValue(box, d.Value * effect);
                    }
                    modList.Add(box);
                    fStampItem.SetValue(target, it);
                    mAddAll.Invoke(target, new object[] { modList });
                }
                fStampItem.SetValue(target, before);
            }
            catch (Exception e) { Fail("AddStats", e); }
        }

        static object CopyMod(object boxed)
        {
            // Struct-Kopie: Unboxen/Boxen ueber ein Array des Typs
            Array a = Array.CreateInstance(tMod, 1);
            a.SetValue(boxed, 0);
            return a.GetValue(0);
        }

        static void HasCharacterPostfix(ItemDrop.ItemData item, ref bool __result)
        {
            if (!__result && HasDivine(item) && Read(item) != null) __result = true;
        }

        // ---------------------------------------------------------------- Tooltip

        // Zeilen vor GearRows merken: PoV haengt danach je Praefix, dann je Suffix (Reihenfolge des Umschlags, ohne inerte)
        // eine Zeile an Model.Affixes an. So findet der Postfix die verdoppelte Zeile des Corrupted Orbs (1.3.0).
        static void GearRowsPrefix(object m, out int __state)
        {
            __state = -1;
            try
            {
                var list = m != null && fModelAffixes != null ? fModelAffixes.GetValue(m) as IList : null;
                if (list != null) __state = list.Count;
            }
            catch (Exception e) { Fail("GearRowsPrefix", e); }
        }

        static void MarkCorruptRow(IList rows, int start, ItemDrop.ItemData item)
        {
            if (start < 0) return;
            int offset = CorruptRowOffset(item);
            if (offset < 0 || start + offset >= rows.Count) return;
            object r = rows[start + offset];
            string hex = Red.LightHex;
            Color col;
            ColorUtility.TryParseHtmlString(hex, out col);
            string name = fTipName.GetValue(r) as string;
            if (name != null && !name.StartsWith("<color=" + hex, StringComparison.Ordinal)) fTipName.SetValue(r, "<color=" + hex + ">" + name + "</color>");
            if (fTipTint != null) fTipTint.SetValue(r, col);
            if (fTipAccent != null) fTipAccent.SetValue(r, col);
            if (fTipWarn != null) fTipWarn.SetValue(r, true);
        }

        // Zeile der verdoppelten Eigenschaft unter PoVs Eigenschaftszeilen (0 = erste), -1 = keine. Zaehlt wie GearRows:
        // erst Praefixe, dann Suffixe, ohne inerte und (PoV 7.1) ohne Gem gewaehrende Eigenschaften.
        static int CorruptRowOffset(ItemDrop.ItemData item)
        {
            int idx = CorruptIndex(item);
            if (idx < 0 || !corruptApiOk) return -1;
            object env = mGearOf.Invoke(null, new object[] { item });
            IList affs = env != null ? fEnvAffixes.GetValue(env) as IList : null;
            if (affs == null || idx >= affs.Count) return -1;
            int row = 0;
            for (int place = 0; place <= 1; place++)
                for (int i = 0; i < affs.Count; i++)
                {
                    object a = affs[i];
                    if (Convert.ToInt32(fAffPlace.GetValue(a)) != place || (bool)mInert.Invoke(null, new object[] { a }) || HiddenGrant(a)) continue;
                    if (i == idx) return row;
                    row++;
                }
            return -1;
        }

        static void GearRowsPostfix(object m, ItemDrop.ItemData item, int __state)
        {
            try
            {
                if (m == null || tTipAffix == null || fModelAffixes == null || fTipName == null) return;
                if (IsOrbCorrupted(item))
                {
                    var rows = fModelAffixes.GetValue(m) as IList;
                    if (rows != null)
                    {
                        try { MarkCorruptRow(rows, __state, item); }
                        catch (Exception e) { Fail("CorruptRow", e); }
                    }
                }
                Divine d = Read(item);
                bool mirrored = IsMirrored(item);
                bool pending = IsPending(item);
                if (d == null && !mirrored && !pending) return;
                var list = fModelAffixes.GetValue(m) as IList;
                if (list == null) return;
                if (d != null)
                {
                    string hex = HexOr(cfgColor.Value, "#FF4A3A");
                    string text = TextOf(item.m_customData[DataKey]);
                    bool details = false;
                    try { if (mDetails != null) details = (bool)mDetails.Invoke(null, null); } catch (Exception e) { Fail("Details", e); }
                    string name = "<color=" + hex + ">" + text;
                    if (details) name += "  (" + Num(d.Lo) + "-" + Num(d.Hi) + ")  Divine";
                    name += "</color>";
                    list.Add(TipRow(name, "D", hex));
                }
                if (mirrored)
                {
                    // Seit 1.1.2 im selben Rot wie der Divine-Enchant (Wunsch des Nutzers; vorher eigenes Hellblau).
                    string hex = HexOr(cfgColor.Value, "#FF4A3A");
                    list.Add(TipRow("<color=" + hex + ">Mirrored</color>", "M", hex));
                }
                if (pending)
                {
                    // Offene Wahl am Spiegelbrunnen (1.2.0): lila wie gespiegelte Ringe.
                    const string lilac = "#C99BFF";
                    list.Add(TipRow("<color=" + lilac + ">Two reflections wait at the Mirror Well</color>", "W", lilac));
                }
            }
            catch (Exception e) { Fail("Tooltip", e); }
        }

        static string HexOr(string hex, string fallback)
        {
            Color col;
            return ColorUtility.TryParseHtmlString(hex, out col) ? hex : fallback;
        }

        static object TipRow(string name, string kind, string hex)
        {
            Color col;
            ColorUtility.TryParseHtmlString(hex, out col);
            object row = Activator.CreateInstance(tTipAffix);
            fTipName.SetValue(row, name);
            if (fTipEffect != null) fTipEffect.SetValue(row, "");
            if (fTipKind != null) fTipKind.SetValue(row, kind);
            if (fTipTint != null) fTipTint.SetValue(row, col);
            if (fTipAccent != null) fTipAccent.SetValue(row, col);
            if (fTipWarn != null) fTipWarn.SetValue(row, true);
            if (fTipModified != null) fTipModified.SetValue(row, false);
            return row;
        }

        static string Num(float v)
        {
            return Mathf.Abs(v - Mathf.Round(v)) < 0.001f ? Mathf.RoundToInt(v).ToString(Inv) : v.ToString("0.0#", Inv);
        }

        // ---------------------------------------------------------------- Runenamboss: neu rollen entfernt den Enchant

        static void AnvilPrefix(ItemDrop.ItemData it, out string __state)
        {
            __state = null;
            try { if (HasDivine(it)) __state = AffixSig(it); }
            catch (Exception e) { Fail("Anvil", e); }
        }

        static void AnvilPostfix(ItemDrop.ItemData it, string __state)
        {
            try
            {
                if (__state == null || !HasDivine(it)) return;
                if (AffixSig(it) == __state) return;
                string raw = it.m_customData[DataKey];
                it.m_customData.Remove(DataKey);
                log.LogInfo("Divine-Enchant entfernt (am Runenamboss neu gerollt): " + it.m_shared.m_name + " " + raw);
                if (Player.m_localPlayer != null)
                    Player.m_localPlayer.Message(MessageHud.MessageType.Center, "The divine property faded");
            }
            catch (Exception e) { Fail("Anvil", e); }
        }

        // Eigenschaften des Items (Definition, Stufe, gewuerfelte Werte), ohne Item-Stufe und sonstige Daten
        static string AffixSig(ItemDrop.ItemData it)
        {
            if (mGearOf == null || fEnvAffixes == null || fAffDef == null || fAffTier == null || fAffMods == null || fRawRolled == null)
            {
                string raw;
                return it.m_customData != null && it.m_customData.TryGetValue("pt.gear", out raw) ? raw : "";
            }
            object env = mGearOf.Invoke(null, new object[] { it });
            if (env == null) return "";
            var affs = fEnvAffixes.GetValue(env) as IEnumerable;
            var sb = new StringBuilder();
            if (affs != null)
                foreach (object a in affs)
                {
                    sb.Append(fAffDef.GetValue(a)).Append('/').Append(fAffTier.GetValue(a)).Append('/');
                    var mods = fAffMods.GetValue(a) as IEnumerable;
                    if (mods != null) foreach (object rm in mods) sb.Append(((float)fRawRolled.GetValue(rm)).ToString("R", Inv)).Append(',');
                    sb.Append(';');
                }
            return sb.ToString();
        }

        // ---------------------------------------------------------------- Drops

        static void CatalogLoadPostfix()
        {
            try { AddCurrency(); }
            catch (Exception e) { Fail("Currency", e); }
            try { AddBossTables(); }
            catch (Exception e) { Fail("Boss", e); }
        }

        // Boss-Drop nach dem Vorbild der Unique-Gems: jede Boss-Tabelle von PoV, die nur Unique-Gems (PT_Jewel_*) enthaelt,
        // bekommt Schwester-Tabellen mit dem Orb (gleiche Chance) und dem Spiegel (Chance mal Faktor, Standard 1/10).
        // Chance, Versuche und Seltenheitsfaktor kommen aus der PoV-Tabelle, damit die Items auch nach PoV-Updates im
        // selben Verhaeltnis bleiben. Ohne Boss (Ereignis-Tabellen) und mit Chance ueber 50 % (keine Unique-Gem-Tabelle)
        // wird nichts kopiert. Den einmaligen Erstfund-Bonus von PoV bekommen die Items nicht.
        static void AddBossTables()
        {
            if (fTables == null || tTableDef == null || tEntryDef == null) return;
            var tables = fTables.GetValue(null) as IList;
            if (tables == null) return;
            var have = new HashSet<string>();
            var sources = new List<object>();
            foreach (object t in tables)
            {
                string id = TGet(t, "Id") as string;
                if (id == null) continue;
                if (id.StartsWith(BossTablePrefix, StringComparison.Ordinal) || id.StartsWith(MirrorTablePrefix, StringComparison.Ordinal)
                    || id.StartsWith(CorruptTablePrefix, StringComparison.Ordinal)) { have.Add(id); continue; }
                var creatures = TGet(t, "Creatures") as string[];
                var entries = TGet(t, "Entries") as IList;
                if (creatures == null || creatures.Length == 0 || entries == null || entries.Count == 0) continue;
                bool gems = true;
                foreach (object e in entries)
                {
                    string eid = TGet(e, "Id") as string;
                    if (eid == null || !eid.StartsWith(UniqueGemPrefix, StringComparison.Ordinal)) { gems = false; break; }
                }
                if (!gems) continue;
                if (Convert.ToSingle(TGet(t, "Chance"), Inv) > 0.5f) { WarnOnce("boss-" + id, "PoV-Tabelle " + id + " hat eine hohe Chance, dort kein Boss-Drop."); continue; }
                sources.Add(t);
            }
            if (sources.Count == 0 && have.Count == 0)
            {
                WarnOnce("boss-none", "Keine Unique-Gem-Tabelle bei Bossen gefunden, Orb und Spiegel droppen nicht von Bossen.");
                return;
            }
            if (cfgBoss.Value)
                AddBossCopies(tables, sources, have, BossTablePrefix, PrefabName, 1f, "Divine Orb als Boss-Drop wie die Unique-Gems");
            if (cfgMirrorBoss.Value > 0f)
                AddBossCopies(tables, sources, have, MirrorTablePrefix, MirrorName, cfgMirrorBoss.Value,
                    "Mirror of Kalandra als Boss-Drop (" + cfgMirrorBoss.Value.ToString("0.###", Inv) + " der Unique-Gem-Chance)");
            if (cfgCorruptBoss.Value)
                AddBossCopies(tables, sources, have, CorruptTablePrefix, CorruptName, 1f, "Corrupted Divine Orb als Boss-Drop wie die Unique-Gems");
        }

        static void AddBossCopies(IList tables, List<object> sources, HashSet<string> have, string prefix, string itemId, float factor, string what)
        {
            var parts = new List<string>();
            foreach (object src in sources)
            {
                string nid = prefix + (string)TGet(src, "Id");
                if (have.Contains(nid)) continue;
                object t = Activator.CreateInstance(tTableDef);
                TSet(t, "Id", nid);
                TSet(t, "Creatures", ((string[])TGet(src, "Creatures")).Clone());
                foreach (string f in new[] { "Attempts", "Chance", "QuantityAttempts", "RarityChance", "BossMultiplier", "Family" })
                    TSet(t, f, TGet(src, f));
                float chance = Convert.ToSingle(TGet(src, "Chance"), Inv) * factor;
                TSet(t, "Chance", chance);
                object entry = Activator.CreateInstance(tEntryDef);
                TSet(entry, "Id", itemId);
                TSet(entry, "StackMin", 1);
                TSet(entry, "StackMax", 1);
                var list = TGet(t, "Entries") as IList;
                if (list == null) { WarnOnce("boss-entries", "TableDef.Entries fehlt, kein Boss-Drop."); return; }
                list.Add(entry);
                tables.Add(t);
                have.Add(nid);
                parts.Add(string.Join("/", (string[])TGet(t, "Creatures")) + " " + (chance * 100f).ToString("0.##", Inv) + " %");
            }
            if (parts.Count > 0)
                log.LogInfo(what + ": " + parts.Count + " Bosse (" + string.Join(", ", parts.ToArray()) + ").");
        }

        static object TGet(object o, string field)
        {
            FieldInfo f = AccessTools.Field(o.GetType(), field);
            return f != null ? f.GetValue(o) : null;
        }

        static void TSet(object o, string field, object value)
        {
            FieldInfo f = AccessTools.Field(o.GetType(), field);
            if (f != null) f.SetValue(o, value);
            else WarnOnce("field-" + o.GetType().Name + "." + field, o.GetType().Name + "." + field + " fehlt.");
        }

        // In den Orb-Tabellen folgt der Orb dem PoV-Schalter fuer Uniques von Bossen, wie die Unique-Gems (sonst galt der
        // Waehrungs-Schalter). TableAllows wird nur fuer Tabellen-Eintraege gerufen; der Orb steht nur in den eigenen.
        static bool TableAllowsPrefix(object ctx, string id, ref bool __result)
        {
            if ((id != PrefabName && id != MirrorName && id != CorruptName) || ctx == null || mLootAllows == null || groupUniques == null || fCtxSource == null) return true;
            try
            {
                __result = (bool)mLootAllows.Invoke(null, new object[] { groupUniques, fCtxSource.GetValue(ctx) });
                return false;
            }
            catch (Exception e) { Fail("TableAllows", e); return true; }
        }

        static void AddCurrency()
        {
            AddCurrency(PrefabName, "Divine Orb", cfgWeight.Value, cfgFromLevel.Value);
            AddCurrency(CorruptName, "Corrupted Divine Orb", cfgCorruptWeight.Value, cfgCorruptFromLevel.Value);
        }

        static void AddCurrency(string id, string what, float weight, int fromLevel)
        {
            if (fCurrency == null || tCurrencyDef == null) return;
            if (weight <= 0f) return;
            var list = fCurrency.GetValue(null) as IList;
            if (list == null) return;
            FieldInfo fId = AccessTools.Field(tCurrencyDef, "Id");
            foreach (object c in list) if ((string)fId.GetValue(c) == id) return;
            object def = Activator.CreateInstance(tCurrencyDef);
            fId.SetValue(def, id);
            Set(def, "Family", "runes");
            Set(def, "Tier", 6);
            Set(def, "MinLevel", fromLevel);
            Set(def, "FromLevel", fromLevel);
            Set(def, "Weight", weight);
            Set(def, "StackMin", 1);
            Set(def, "StackMax", 1);
            list.Add(def);
            log.LogInfo(string.Format(Inv, "{0} im PoV-Waehrungsdrop: Gewicht {1}, ab Stufe {2}.", what, weight, fromLevel));
        }

        static void Set(object o, string field, object value)
        {
            FieldInfo f = AccessTools.Field(o.GetType(), field);
            if (f != null) f.SetValue(o, value);
            else WarnOnce("field-" + field, "CurrencyDef." + field + " fehlt.");
        }

        static void OnDeathPostfix(CharacterDrop __instance)
        {
            try
            {
                if (__instance == null || (prefab == null && mirrorPrefab == null && corruptPrefab == null)) return;
                if (cfgBlue.Value <= 0f && cfgGold.Value <= 0f && cfgMirrorGold.Value <= 0f && cfgCorruptBlue.Value <= 0f && cfgCorruptGold.Value <= 0f) return;
                Character c = __instance.GetComponent<Character>();
                if (c == null || c.IsPlayer() || c.IsTamed()) return;
                ZNetView nv = c.GetComponent<ZNetView>();
                if (nv == null || !nv.IsValid() || !nv.IsOwner()) return;
                ZDO zdo = nv.GetZDO();
                if (zdo == null || zdo.GetBool(DropFlag, false)) return;
                zdo.Set(DropFlag, true);
                if (mLootDisabled != null && (bool)mLootDisabled.Invoke(null, null)) return;
                int rarity = mCreatureRarity != null ? Convert.ToInt32(mCreatureRarity.Invoke(null, new object[] { c })) : 0;
                float chance = rarity == 1 ? cfgBlue.Value : rarity >= 2 ? cfgGold.Value : 0f;
                float mirrorChance = rarity >= 2 ? cfgMirrorGold.Value : 0f;
                float corruptChance = rarity == 1 ? cfgCorruptBlue.Value : rarity >= 2 ? cfgCorruptGold.Value : 0f;
                if (chance <= 0f && mirrorChance <= 0f && corruptChance <= 0f) return;
                if (cfgEliteLevel.Value > 0 && mCreatureLevel != null && Convert.ToInt32(mCreatureLevel.Invoke(null, new object[] { c })) < cfgEliteLevel.Value) return;
                if (mOfKill != null && mOfKill.Invoke(null, new object[] { c }) == null) return;
                string kind = rarity == 1 ? " (blau)" : " (gold)";
                if (prefab != null && chance > 0f && UnityEngine.Random.value < chance)
                {
                    Spawn(prefab, c);
                    log.LogInfo("Divine Orb gedroppt von " + c.m_name + kind + ".");
                }
                if (mirrorPrefab != null && mirrorChance > 0f && UnityEngine.Random.value < mirrorChance)
                {
                    Spawn(mirrorPrefab, c);
                    log.LogInfo("Mirror of Kalandra gedroppt von " + c.m_name + kind + ".");
                }
                if (corruptPrefab != null && corruptChance > 0f && UnityEngine.Random.value < corruptChance)
                {
                    Spawn(corruptPrefab, c);
                    log.LogInfo("Corrupted Divine Orb gedroppt von " + c.m_name + kind + ".");
                }
            }
            catch (Exception e) { Fail("OnDeath", e); }
        }

        static void Spawn(GameObject p, Character c)
        {
            Vector3 at = c.transform.position + Vector3.up * 0.75f + UnityEngine.Random.insideUnitSphere * 0.3f;
            GameObject go = UnityEngine.Object.Instantiate(p, at, Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f));
            Rigidbody body = go.GetComponent<Rigidbody>();
            if (body != null) body.linearVelocity = (Vector3.up + UnityEngine.Random.insideUnitSphere * 0.4f) * 4f;
        }

        // ---------------------------------------------------------------- Selbstpruefung der Liste beim Start

        static void SelfCheck()
        {
            if (selfChecked) return;
            selfChecked = true;
            int ok = 0, bad = 0;
            foreach (Entry e in Pool)
            {
                var variants = new List<string[]>();
                if (e.Variant == VarElement) foreach (string el in Elements) variants.Add(new[] { e.Stat, e.Form, "Physical," + el });
                else if (e.Variant == VarPool) { variants.Add(new[] { "MaxStaminaFlat", e.Form, e.Chips }); variants.Add(new[] { "MaxEitrFlat", e.Form, e.Chips }); }
                else if (e.Variant == VarAttr) foreach (string a in new[] { "AttrMight", "AttrFinesse", "AttrSpirit" }) variants.Add(new[] { a, e.Form, e.Chips });
                else if (e.Variant == VarSpeed) { variants.Add(new[] { e.Stat, e.Form, e.Chips }); variants.Add(new[] { "CastSpeedPct", null, e.Chips }); }
                else variants.Add(new[] { e.Stat, e.Form, e.Chips });
                foreach (string[] v in variants)
                {
                    float sign = e.Neg ? -1f : 1f;
                    float value = e.Max * (e.Pct ? 0.01f : 1f) * sign;
                    string why;
                    string form = v[1] ?? "native";
                    object mod = null;
                    try { mod = MakeMod(v[0], form, v[2], value, out why); }
                    catch (Exception x) { why = x.Message; }
                    if (mod == null) { bad++; log.LogError("Divine-Liste: " + e.Id + " (" + v[0] + ") ungueltig: " + why); continue; }
                    ok++;
                    if (cfgLogPool.Value)
                    {
                        string text = null;
                        try { text = mDescribe.Invoke(null, new object[] { NewRow(v[0], form, v[2], value) }) as string; }
                        catch (Exception x) { text = "(Text fehlt: " + x.Message + ")"; }
                        log.LogInfo("Divine-Liste " + e.Id + " max: " + text);
                    }
                }
            }
            if (bad == 0) log.LogInfo("Divine-Liste geprueft: " + ok + " Zeilen gueltig.");
            else log.LogWarning("Divine-Liste: " + ok + " gueltig, " + bad + " ungueltig.");
            try
            {
                Type tStat = AccessTools.TypeByName("PassiveTree.Stat");
                bool renamed = tStat != null && tStat.IsEnum && Enum.IsDefined(tStat, "AttrStrength");
                log.LogInfo("Attribute im Divine-Pool: gespeichert als AttrMight/AttrFinesse/AttrSpirit, " + (renamed
                    ? "diese PoV-Version heisst sie AttrStrength/AttrDexterity/AttrIntelligence (gelesen als " + LiveStat("AttrMight") + "/" + LiveStat("AttrFinesse") + "/" + LiveStat("AttrSpirit") + ")."
                    : "PoV kennt die Namen direkt."));
            }
            catch (Exception e) { Fail("Attribut-Namen", e); }
        }

        // ---------------------------------------------------------------- Rotes Aussehen (1.3.0)
        // Nur Anzeige fuer Items mit "senfdeckel.corrupted" (vom Corrupted Orb, auch gespiegelte Kopien); PoVs Seltenheit
        // bleibt Rare. Wie beim Spiegelbrunnen (PoV Mirror Well, Purple.cs), mit Mono.Cecil in PoV 6.0.16 nachgesehen:
        // - Inventarfeld: Postfix auf InventorySlotSkin.Dress faerbt RaritySlotFx (fill, frame, glow) rot.
        // - Tooltip: ItemTooltip.Crest nimmt Name, Label, Rail (Rahmenlinie), RailLow und Wash aus Rarity.All[2]; der Prefix
        //   tauscht sie fuer die Dauer von Crest gegen Rot (Finalizer stellt zurueck), dazu der Kopf-Nebel (Sheet.ArtBox).
        //   Die goldenen Zierleisten im Kopf sind Texturen und bleiben. "Corrupted" unten zeigt PoV selbst (pt.corrupt).
        // Gespiegelte Brunnen-Ringe (lila) koennen nicht korrumpiert werden und umgekehrt; fuer den Fall bleibt Lila.
        // 1.3.4, PoV 7.4.0 (IL mit Mono.Cecil gelesen): ItemTooltip.Show ruft an Stelle 4 CardHeading (Stil "PoV 2.0",
        //   get_CardsV2) und an Stelle 8 ClassicCrest (Stil "PoV"); ClassicCrest ist IL-gleich mit Crest aus 7.3.0, Crest
        //   selbst nur noch eine Huelle ohne Aufrufer. Der Tausch sitzt deshalb auf beiden (HeadTargets), bis 7.3.0 weiter auf
        //   Crest. CardHeading nimmt aus dem Stil Name (Titel, Trennlinie, Siegel), Label (Zeile "Rare ...") und Rail
        //   (Sheet.HeaderEdge = Lerp(Rail, Name, 0,65), daraus toent CardSurface danach Karte und Metallrahmen); Wash,
        //   RailLow und der Kopf-Nebel kommen dort nicht vor. Stil "Vanilla": PoV zeichnet keinen Kopf (Render bricht bei
        //   !Wanted ab), dort gibt es wie bisher keine rote Kopfzeile.
        // 1.3.5, PoV 7.5.0 (IL mit Mono.Cecil gelesen): ClassicCrest, GemCrest und Sheet.ClassicSurface sind entfernt,
        //   ItemTooltip.Show ruft an Stelle 2 nur noch CardHeading (Crest ist eine Huelle darum, ohne Aufrufer). CardHeading
        //   nimmt weiter Name, Label und Rail (HeaderEdge), dazu neu Sheet.CardRarity = Style.Kind (nur Eckzier bei Unique
        //   und Legendary). Sheet.ArtBox hat in 7.5.0 keinen Aufrufer mehr. Fehlt ClassicCrest, gibt es den klassischen Stil
        //   nicht: nichts zu faerben, keine Meldung.
        static class Red
        {
            internal static string[] HeadHooks = new string[0];   // Namen der eingehakten Kopf-Methoden (Log, Tests)
            internal static bool ArtHooked;                        // Sheet.ArtBox eingehakt (nur mit klassischem Kopf; Tests)

            // Kopf-Methoden dieser PoV-Fassung, alle mit (Sheet s, Model m): ab 7.5.0 nur CardHeading, unter 7.4.0 dazu
            // ClassicCrest, bis 7.3.0 Crest. Fehlt CardHeading neben ClassicCrest, steht es in missing; fehlen alle, ist die
            // Liste leer und der Aufrufer laesst den Kopf in PoVs Farbe.
            internal static List<MethodInfo> HeadTargets(Type tTip, Type tSheet, Type tModel, List<string> missing)
            {
                var list = new List<MethodInfo>();
                if (tTip == null || tSheet == null || tModel == null) return list;
                MethodInfo card = HeadMethod(tTip, "CardHeading", tSheet, tModel);
                MethodInfo classic = HeadMethod(tTip, "ClassicCrest", tSheet, tModel);   // nur PoV 7.4.0
                if (card == null && classic == null)
                {
                    MethodInfo crest = HeadMethod(tTip, "Crest", tSheet, tModel);   // bis PoV 7.3.0
                    if (crest != null) list.Add(crest);
                    return list;
                }
                if (card != null) list.Add(card); else if (missing != null) missing.Add("CardHeading fehlt, Stil PoV 2.0 ohne Rot");
                if (classic != null) list.Add(classic);
                return list;
            }

            // Klassischer Kopf (PoV bis 7.4.0): nur er nimmt RailLow und Wash und zeichnet den Kopf-Nebel ueber Sheet.ArtBox.
            internal static bool IsClassicHead(string name) { return name == "ClassicCrest" || name == "Crest"; }

            // Ohne AccessTools: eine Methode, die es in dieser PoV-Fassung nicht gibt, soll keine Harmony-Warnung schreiben.
            static MethodInfo HeadMethod(Type t, string name, Type tSheet, Type tModel)
            {
                const BindingFlags f = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                return t.GetMethod(name, f, null, new[] { tSheet, tModel }, null);
            }

            const int RareKind = 2;
            static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, object> marked =
                new System.Runtime.CompilerServices.ConditionalWeakTable<object, object>();
            static readonly object Mark = new object();
            static Type tFx;
            static FieldInfo fFill, fFrame, fGlow, fAll, fName, fLabel, fRail, fRailLow, fWash, fModelRare;
            static bool active;
            static Color sName, sLabel, sRail, sRailLow, sWash;

            public static string MainHex { get { return HexOr(cfgCorruptColor.Value, "#C8202E"); } }
            public static string LightHex { get { return HexOr(cfgCorruptLight.Value, "#EB3B42"); } }
            static Color Main { get { Color c; ColorUtility.TryParseHtmlString(MainHex, out c); return c; } }
            static Color Light { get { Color c; ColorUtility.TryParseHtmlString(LightHex, out c); return c; } }

            static bool Wants(ItemDrop.ItemData item)
            {
                return IsOrbCorrupted(item) && (item.m_customData == null || !item.m_customData.ContainsKey(ReflectedKey));
            }

            public static void Patch(Harmony h, List<string> failed)
            {
                try
                {
                    Type tSkin = AccessTools.TypeByName("PassiveTree.UI.InventorySlotSkin");
                    tFx = AccessTools.TypeByName("PassiveTree.UI.RaritySlotFx");
                    MethodInfo dress = tSkin != null ? AccessTools.Method(tSkin, "Dress", new[] { typeof(InventoryElement), typeof(ItemDrop.ItemData) }) : null;
                    if (tFx != null)
                    {
                        fFill = AccessTools.Field(tFx, "fill");
                        fFrame = AccessTools.Field(tFx, "frame");
                        fGlow = AccessTools.Field(tFx, "glow");
                    }
                    if (dress != null && fFill != null && fFrame != null && fGlow != null)
                        h.Patch(dress, null, new HarmonyMethod(AccessTools.Method(typeof(Red), "DressPostfix")));
                    else failed.Add("Rot im Inventarfeld (InventorySlotSkin.Dress/RaritySlotFx)");

                    Type tSheet = AccessTools.Inner(tItemTooltip, "Sheet");
                    Type tRarity = AccessTools.TypeByName("PassiveTree.Rarity");
                    Type tStyle = tRarity != null ? AccessTools.Inner(tRarity, "Style") : null;
                    if (tStyle != null)
                    {
                        fAll = AccessTools.Field(tRarity, "All");
                        fName = AccessTools.Field(tStyle, "Name");
                        fLabel = AccessTools.Field(tStyle, "Label");
                        fRail = AccessTools.Field(tStyle, "Rail");
                        fRailLow = AccessTools.Field(tStyle, "RailLow");
                        fWash = AccessTools.Field(tStyle, "Wash");
                    }
                    if (tTipModel != null) fModelRare = AccessTools.Field(tTipModel, "Rare");
                    MethodInfo head = AccessTools.Method(tItemTooltip, "Head");
                    var missing = new List<string>();
                    List<MethodInfo> crests = HeadTargets(tItemTooltip, tSheet, tTipModel, missing);
                    // RailLow und Wash nimmt nur der klassische Kopf: fehlen sie, bleibt der Rest eingehakt (1.3.5).
                    if (head != null && crests.Count > 0 && fAll != null && fName != null && fLabel != null && fRail != null && fModelRare != null)
                    {
                        h.Patch(head, null, new HarmonyMethod(AccessTools.Method(typeof(Red), "HeadPostfix")));
                        var hooked = new List<string>();
                        foreach (MethodInfo crest in crests)
                        {
                            // je Ziel einzeln: scheitert eines, behaelt der andere Stil seinen roten Kopf
                            try
                            {
                                h.Patch(crest, prefix: new HarmonyMethod(AccessTools.Method(typeof(Red), "CrestPrefix")),
                                    finalizer: new HarmonyMethod(AccessTools.Method(typeof(Red), "CrestFinalizer")));
                                hooked.Add(crest.Name);
                            }
                            catch (Exception e) { missing.Add(crest.Name + " nicht eingehakt"); Fail("RedHead " + crest.Name, e); }
                        }
                        HeadHooks = hooked.ToArray();
                        // Kopf-Nebel: nur mit klassischem Kopf (unter 7.5.0 ruft niemand mehr Sheet.ArtBox).
                        bool classicHead = false;
                        foreach (string name in hooked) if (IsClassicHead(name)) classicHead = true;
                        MethodInfo art = classicHead && tSheet != null ? AccessTools.Method(tSheet, "ArtBox") : null;
                        if (art != null) h.Patch(art, new HarmonyMethod(AccessTools.Method(typeof(Red), "ArtBoxPrefix")));
                        ArtHooked = art != null;
                        if (hooked.Count > 0) log.LogInfo("Roter Tooltip-Kopf eingehakt: ItemTooltip." + string.Join(", ItemTooltip.", HeadHooks) + ".");
                        if (missing.Count > 0) failed.Add("Rot im Tooltip-Kopf (" + string.Join("; ", missing.ToArray()) + ")");
                    }
                    else failed.Add("Rot im Tooltip (ItemTooltip.Head, Kopf CardHeading/ClassicCrest/Crest, Rarity.Style): Kopfzeile bleibt in PoVs Farbe");
                }
                catch (Exception e) { failed.Add("Rot"); Fail("Red", e); }
            }

            static void DressPostfix(InventoryElement element, ItemDrop.ItemData item)
            {
                try
                {
                    if (element == null || element.m_button == null || !Wants(item)) return;
                    Component fx = element.m_button.gameObject.GetComponent(tFx);
                    if (fx == null) return;
                    Tint(fFill.GetValue(fx) as UnityEngine.UI.Graphic, Main);
                    Tint(fFrame.GetValue(fx) as UnityEngine.UI.Graphic, Light);
                    Tint(fGlow.GetValue(fx) as UnityEngine.UI.Graphic, Light);
                }
                catch (Exception e) { Fail("RedSlot", e); }
            }

            static void Tint(UnityEngine.UI.Graphic g, Color c)
            {
                if (g != null) g.color = new Color(c.r, c.g, c.b, g.color.a);
            }

            static void HeadPostfix(object m, ItemDrop.ItemData item)
            {
                if (m == null || !Wants(item)) return;
                object o;
                if (!marked.TryGetValue(m, out o)) marked.Add(m, Mark);
            }

            static void CrestPrefix(object m, out bool __state)
            {
                __state = false;
                try
                {
                    object o;
                    if (active || m == null || !marked.TryGetValue(m, out o) || Convert.ToInt32(fModelRare.GetValue(m)) != RareKind) return;
                    object style = RareStyle();
                    if (style == null) return;
                    sName = (Color)fName.GetValue(style);
                    sLabel = (Color)fLabel.GetValue(style);
                    sRail = (Color)fRail.GetValue(style);
                    if (fRailLow != null) sRailLow = (Color)fRailLow.GetValue(style);
                    if (fWash != null) sWash = (Color)fWash.GetValue(style);
                    fName.SetValue(style, Light);
                    fLabel.SetValue(style, Light);
                    fRail.SetValue(style, Main);
                    if (fRailLow != null) fRailLow.SetValue(style, Color.Lerp(Main, Color.black, 0.55f));
                    if (fWash != null) fWash.SetValue(style, new Color(Main.r, Main.g, Main.b, sWash.a));
                    active = true;
                    __state = true;
                }
                catch (Exception e) { Fail("RedCrest", e); }
            }

            static Exception CrestFinalizer(bool __state, Exception __exception)
            {
                if (__state)
                {
                    try
                    {
                        object style = RareStyle();
                        if (style != null)
                        {
                            fName.SetValue(style, sName);
                            fLabel.SetValue(style, sLabel);
                            fRail.SetValue(style, sRail);
                            if (fRailLow != null) fRailLow.SetValue(style, sRailLow);
                            if (fWash != null) fWash.SetValue(style, sWash);
                        }
                    }
                    catch (Exception e) { log.LogError("Rare-Stil nicht zurueckgesetzt: " + e); }
                    active = false;
                }
                return __exception;
            }

            static void ArtBoxPrefix(string name, ref Color c)
            {
                if (!active || name == null || !name.StartsWith("header-fog", StringComparison.Ordinal)) return;
                c = new Color(Main.r, Main.g, Main.b, c.a);
            }

            static object RareStyle()
            {
                IList all = fAll.GetValue(null) as IList;
                return all != null && all.Count > RareKind ? all[RareKind] : null;
            }
        }

        // ---------------------------------------------------------------- Looking-Glass-Sperre (1.3.3)
        // PoV 7.1+ (PassiveTree.Encounters.Mirror, mit Mono.Cecil in 7.1.2 und 7.2.1 gelesen, gleiches IL): Der grosse
        // Spiegel-Amboss liest sein Fach ueber ReflectionRecipe.Read(Inventory) -> Read(List<ItemData>): Base = das Rare,
        // Donor = das Unique; findet Read einen Fehler, steht er in recipe.Error (PoV sperrt so seine "pt.reflected"-Kopien:
        // Error = ItemLock.Why). GreatAnvilWindow.Draw zeigt Error im Fenster, MirrorEncounter.Strike ruft Forge, und Forge gibt
        // bei gesetztem Error null zurueck: dann wird nichts verbraucht und die Items bleiben im Fach. Unsere Items (Mirrored,
        // Brunnen-Ring, Divine-Zeile, offene Brunnen-Wahl) bekommen hier denselben Weg, als Rare und als Unique.
        // Diagnosezeile einmal je Sperre (gleiche Items und Grund nur erneut, wenn Read 5 s nicht mehr damit lief, z. B. Fenster
        // wieder geoeffnet); Read laeuft im Fenster jedes Bild.
        internal static class Glass
        {
            const string RecipeType = "PassiveTree.Encounters.Mirror.ReflectionRecipe";
            public const string MirroredWhy = "The anvil takes no mirrored items";
            public const string DivineWhy = "The anvil takes no items with a divine property";
            static FieldInfo fBase, fDonor, fError;
            static object lastBase, lastDonor;
            static string lastWhy;
            static int lastSeen;
            public static bool Active;
            public static int Hooks;

            public static void Patch(Harmony h, List<string> failed)
            {
                try
                {
                    Type t = AccessTools.TypeByName(RecipeType);
                    if (t == null)
                    {
                        log.LogInfo("Looking-Glass-Sperre: diese PoV-Version hat keinen Looking-Glass-Amboss (ReflectionRecipe fehlt), nichts zu sperren.");
                        return;
                    }
                    MethodInfo read = AccessTools.Method(t, "Read", new[] { typeof(List<ItemDrop.ItemData>) });
                    fBase = AccessTools.Field(t, "Base");
                    fDonor = AccessTools.Field(t, "Donor");
                    fError = AccessTools.Field(t, "Error");
                    if (read == null || read.ReturnType != t || fBase == null || fDonor == null || fError == null ||
                        fBase.FieldType != typeof(ItemDrop.ItemData) || fDonor.FieldType != typeof(ItemDrop.ItemData) || fError.FieldType != typeof(string))
                    {
                        failed.Add("Looking-Glass-Sperre (ReflectionRecipe.Read/Base/Donor/Error)");
                        log.LogWarning("Looking-Glass-Sperre nicht moeglich: ReflectionRecipe.Read, Base, Donor oder Error geaendert. Mirrored-/Divine-Items sind im Amboss NICHT gesperrt.");
                        return;
                    }
                    h.Patch(read, postfix: new HarmonyMethod(AccessTools.Method(typeof(Glass), "ReadPostfix")));
                    Active = true;
                    Hooks++;
                    log.LogInfo("Looking-Glass-Sperre an: Mirrored-, Divine- und Brunnen-Items (auch offene Wahl) nimmt der Looking-Glass-Amboss nicht (ReflectionRecipe.Read).");
                }
                catch (Exception e) { failed.Add("Looking-Glass-Sperre"); Fail("Looking-Glass", e); }
            }

            // Grund, warum der Amboss das Item nicht nimmt, oder null.
            public static string Why(ItemDrop.ItemData it)
            {
                if (it == null || it.m_customData == null) return null;
                Dictionary<string, string> cd = it.m_customData;
                if (cd.ContainsKey(PendingKey)) return PendingText;
                if (cd.ContainsKey(MirrorKey) || cd.ContainsKey(ReflectedKey)) return MirroredWhy;
                if (cd.ContainsKey(DataKey)) return DivineWhy;
                return null;
            }

            static void ReadPostfix(object __result)
            {
                try
                {
                    if (__result == null) return;
                    var b = fBase.GetValue(__result) as ItemDrop.ItemData;
                    var d = fDonor.GetValue(__result) as ItemDrop.ItemData;
                    string why = Why(b);
                    bool rare = why != null;
                    if (!rare) why = Why(d);
                    if (why == null) return;
                    string before = fError.GetValue(__result) as string;
                    fError.SetValue(__result, why);
                    Note(b, d, rare, why, before);
                }
                catch (Exception e) { Fail("Looking-Glass (Read)", e); }
            }

            static void Note(ItemDrop.ItemData b, ItemDrop.ItemData d, bool rare, string why, string before)
            {
                int now = Environment.TickCount;
                bool same = ReferenceEquals(b, lastBase) && ReferenceEquals(d, lastDonor) && why == lastWhy && unchecked(now - lastSeen) < 5000;
                lastBase = b; lastDonor = d; lastWhy = why; lastSeen = now;
                if (same) return;
                ItemDrop.ItemData it = rare ? b : d;
                log.LogInfo("Looking-Glass-Sperre: " + (it.m_shared != null ? it.m_shared.m_name : "?") + " (" + (rare ? "Rare" : "Unique") +
                            ") nicht angenommen: \"" + why + "\"" + (string.IsNullOrEmpty(before) ? "" : " (PoV meldete sonst: \"" + before + "\")") +
                            "; nichts verbraucht, die Items bleiben im Amboss-Fach.");
            }
        }
    }
}
