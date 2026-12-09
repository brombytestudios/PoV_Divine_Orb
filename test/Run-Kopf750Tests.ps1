<#
.SYNOPSIS
Baut und faehrt die Offline-Suiten von PoV Divine Orb und PoV Mirror Well gegen PoV 7.5.0, 7.4.0 oder 7.3.0 (startet kein Spiel).

.DESCRIPTION
Stand 08.12.2026 (Docs\DivineOrb-MirrorWell-PoV750.md; Nachfolger von Run-Kopf740Tests.ps1). Baut die Test-Exes aus Tools\PoVDivineOrb\test und
Tools\PoVMirrorWell\test nach <Work>\bin und faehrt sie streng nacheinander:
  Divine Orb:  Pov712Test, TierTest721, CorruptTest, BeamTest, ReflectedTest
  Mirror Well: MwGuardTest, MwTierTest721
  beide:       KopfTest750, FlipTest750 und DuoGlassTest721, je dreimal (beide Plugins, Divine Orb allein, Mirror Well allein)
Jeder Testprozess laedt die PoV-DLL (rund 300 MB). Vor jedem Lauf wird der freie Arbeitsspeicher gelesen; unter -MinFreeGB
wartet das Skript 20 s und liest neu, nach drei Versuchen bricht es ab.
Liest nur: PoV 7.5.0 aus _vorabpruefung\pov750\ (7.4.0 und 7.3.0 aus downloads\), BepInEx-Kern aus downloads\ (Version laut Tools\mods.json), Valheim-Managed aus server\,
Jotunn und SeneaL API aus downloads\, dazu managed-patched und probe.fch (Kopie einer Charakterdatei) aus
logs\pov730-check-20261207\loot (neu erzeugen: Tools\PoVMirrorWell\test\Patch-ManagedForTests.ps1). Schreibt nur nach <Work>.

.EXAMPLE
.\Tools\PoVDivineOrb\test\Run-Kopf750Tests.ps1                 # 1.3.5 und 1.2.4 gegen PoV 7.5.0
  # -PoV 751 (seit 09.12.2026, pov751-suiten): PoV 7.5.1 aus downloads\treextr-PathOfValheiman-7.5.1
.\Tools\PoVDivineOrb\test\Run-Kopf750Tests.ps1 -PoV 740        # Rueckweg: dieselben DLLs gegen PoV 7.4.0 (ebenso 730)
.\Tools\PoVDivineOrb\test\Run-Kopf750Tests.ps1 -Tag ausgang -Ausgang -Orb <1.3.4-DLL> -Well <1.2.3-DLL>   # Ausgangsbefund: alte Suiten, alte DLLs
.\Tools\PoVDivineOrb\test\Run-Kopf750Tests.ps1 -Tag alt -Only Kopf -Orb <1.3.4-DLL> -Well <1.2.3-DLL>      # Gegenprobe: neue Kopf-Pruefung, alte DLLs
#>
[CmdletBinding()]
param(
    [ValidateSet('751', '750', '740', '730')][string]$PoV = '750',
    [string]$Orb = '',
    [string]$Well = '',
    [string]$Work = '',
    [string]$Only = '',
    [string]$Tag = '',
    [switch]$Ausgang,
    [double]$MinFreeGB = 3.0
)
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$R = Split-Path -Parent (Split-Path -Parent (Split-Path -Parent $here))
if (-not $Orb) { $Orb = Join-Path $R 'Tools\PoVDivineOrb\dist-1.3.5\Senfdeckel-PoVDivineOrb\PoVDivineOrb.dll' }
if (-not $Well) { $Well = Join-Path $R 'Tools\PoVMirrorWell\dist-1.2.4\Senfdeckel-PoVMirrorWell\PoVMirrorWell.dll' }
if (-not $Work) { $Work = Join-Path $R 'logs\pov750-orb-well-20261208' }
$mwTest = Join-Path $R 'Tools\PoVMirrorWell\test'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$mods = Get-Content (Join-Path $R 'Tools\mods.json') -Raw | ConvertFrom-Json
$bep = $mods.packages | Where-Object { $_.kind -eq 'bepinex' } | Select-Object -First 1
$CORE = Join-Path $R ("downloads\{0}-{1}-{2}\extracted\BepInExPack_Valheim\BepInEx\core" -f $bep.namespace, $bep.name, $bep.version)
$MAN = Join-Path $R 'server\valheim_server_Data\Managed'
$JOT = Join-Path $R 'downloads\ValheimModding-Jotunn-2.30.3\extracted\plugins'
$SAPI = Join-Path $R 'downloads\seneaL-SeneaL_API-1.2.0\extracted\plugins\SeneaL-API'
$S = Join-Path $R 'logs\pov730-check-20261207\loot'
$MP = Join-Path $S 'managed-patched'
$FCH = Join-Path $S 'probe.fch'
$ver = @{ '751' = '7.5.1'; '750' = '7.5.0'; '740' = '7.4.0'; '730' = '7.3.0' }[$PoV]
$PD = if ($PoV -eq '750') { Join-Path $R '_vorabpruefung\pov750\plugins\PathOfValheiman' } else { Join-Path $R "downloads\treextr-PathOfValheiman-$ver\extracted\plugins\PathOfValheiman" }
$P = Join-Path $PD 'PathOfValheiman.dll'
foreach ($x in $csc, $CORE, $MAN, $JOT, $SAPI, $MP, $FCH, $P, $Orb, $Well) { if (-not (Test-Path $x)) { throw "$x fehlt." } }

$bin = Join-Path $Work 'bin'
$out = Join-Path $Work ("run-$PoV" + $(if ($Tag) { "-$Tag" } else { '' }))
New-Item -ItemType Directory -Force $bin, $out, (Join-Path $out 'duo') | Out-Null

$base = @("-r:$CORE\BepInEx.dll", "-r:$MAN\assembly_valheim.dll", "-r:$MAN\UnityEngine.CoreModule.dll", "-r:$MAN\netstandard.dll")
$harm = @("-r:$CORE\0Harmony.dll")
$d4 = "$CORE;$MP;$MAN;$PD"
$d6 = "$CORE;$MP;$MAN;$PD;$JOT;$SAPI"
$duoDir = Join-Path $out 'duo'
$runs = @(
    @{ N = 'Pov712Test';         Exe = 'Pov712Test';      Src = "$here\Pov712Test.cs";        Refs = $base + $harm; A = @($d4, $P, $Orb, $FCH) },
    @{ N = 'TierTest721';        Exe = 'TierTest721';     Src = "$here\TierTest721.cs";       Refs = $base + $harm; A = @($d4, $P, $Orb, $FCH) },
    @{ N = 'CorruptTest';        Exe = 'CorruptTest';     Src = "$here\CorruptTest.cs";       Refs = $base + $harm; A = @($d4, $P, $Orb, $FCH) },
    @{ N = 'BeamTest';           Exe = 'BeamTest';        Src = "$here\BeamTest.cs";          Refs = @("-r:$CORE\BepInEx.dll") + $harm; A = @("$CORE;$MAN;$PD", $P, $Orb) },
    @{ N = 'ReflectedTest';      Exe = 'ReflectedTest';   Src = "$here\ReflectedTest.cs";     Refs = $base + $harm + @("-r:$Orb"); A = @("$CORE;$MAN", $Orb) },
    @{ N = 'KopfTest750-beide';  Exe = 'KopfTest750';     Src = "$here\KopfTest750.cs";       Refs = $base + $harm; A = @($d6, $P, $Orb, $Well) },
    @{ N = 'KopfTest750-orb';    Exe = 'KopfTest750';     Src = "$here\KopfTest750.cs";       Refs = $base + $harm; A = @($d6, $P, $Orb, '-') },
    @{ N = 'KopfTest750-well';   Exe = 'KopfTest750';     Src = "$here\KopfTest750.cs";       Refs = $base + $harm; A = @($d6, $P, '-', $Well) },
    @{ N = 'FlipTest750-beide';  Exe = 'FlipTest750';     Src = "$here\FlipTest750.cs";       Refs = $base + $harm; A = @($d6, $P, $Orb, $Well, $FCH) },
    @{ N = 'FlipTest750-orb';    Exe = 'FlipTest750';     Src = "$here\FlipTest750.cs";       Refs = $base + $harm; A = @($d6, $P, $Orb, '-', $FCH) },
    @{ N = 'FlipTest750-well';   Exe = 'FlipTest750';     Src = "$here\FlipTest750.cs";       Refs = $base + $harm; A = @($d6, $P, '-', $Well, $FCH) },
    @{ N = 'MwGuardTest';        Exe = 'MwGuardTest';     Src = "$mwTest\MwGuardTest.cs";     Refs = $base; A = @($d6, $P, $Well, $FCH) },
    @{ N = 'MwTierTest721';      Exe = 'MwTierTest721';   Src = "$mwTest\MwTierTest721.cs";   Refs = $base; A = @($d6, $P, $Well, $FCH) },
    @{ N = 'DuoGlass-beide';     Exe = 'DuoGlassTest721'; Src = "$mwTest\DuoGlassTest721.cs"; Refs = $base + $harm + @("-r:$MAN\assembly_utils.dll"); A = @($d6, $P, $Orb, $Well, $FCH, $duoDir) },
    @{ N = 'DuoGlass-orb';       Exe = 'DuoGlassTest721'; Src = "$mwTest\DuoGlassTest721.cs"; Refs = $base + $harm + @("-r:$MAN\assembly_utils.dll"); A = @($d6, $P, $Orb, '-', $FCH, $duoDir) },
    @{ N = 'DuoGlass-well';      Exe = 'DuoGlassTest721'; Src = "$mwTest\DuoGlassTest721.cs"; Refs = $base + $harm + @("-r:$MAN\assembly_utils.dll"); A = @($d6, $P, '-', $Well, $FCH, $duoDir) }
)
# -Ausgang: die Suiten im Stand vor 1.3.5/1.2.4 (KopfTest740 statt KopfTest750, ohne FlipTest750), fuer den Ausgangsbefund.
if ($Ausgang) {
    $runs = @($runs | Where-Object { $_.N -notlike 'FlipTest750*' })
    foreach ($t in $runs) { if ($t.Exe -eq 'KopfTest750') { $t.N = $t.N -replace '750', '740'; $t.Exe = 'KopfTest740'; $t.Src = Join-Path $here 'KopfTest740.cs' } }
}
if ($Only) { $runs = @($runs | Where-Object { $_.N -like "*$Only*" }) }

function Wait-Memory([double]$min) {
    for ($i = 1; $i -le 3; $i++) {
        $free = (Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory / 1MB
        if ($free -ge $min) { return [math]::Round($free, 1) }
        Write-Host ("  frei {0:N1} GB < {1:N1} GB, Versuch {2}/3, warte 20 s" -f $free, $min, $i)
        if ($i -lt 3) { Start-Sleep -Seconds 20 }
    }
    throw ("Zu wenig freier Arbeitsspeicher ({0:N1} GB, Grenze {1:N1} GB) nach drei Versuchen." -f $free, $min)
}

$built = @{}
$lines = @("== PoV $ver, Divine Orb $((Get-FileHash $Orb -Algorithm SHA256).Hash.Substring(0, 8)), Mirror Well $((Get-FileHash $Well -Algorithm SHA256).Hash.Substring(0, 8)), $(Get-Date -Format 'yyyy-MM-dd HH:mm')")
$failed = 0
foreach ($t in $runs) {
    $exe = Join-Path $bin ($t.Exe + '.exe')
    if (-not $built.ContainsKey($t.Exe)) {
        $o = & $csc -nologo -target:exe -platform:x64 -optimize+ -codepage:65001 ("-out:" + $exe) @($t.Refs) $t.Src 2>&1
        if ($LASTEXITCODE -ne 0) { $o | ForEach-Object { Write-Host $_ }; throw "Bau von $($t.Exe) fehlgeschlagen." }
        $built[$t.Exe] = $true
    }
    $free = Wait-Memory $MinFreeGB
    $log = Join-Path $out ($t.N + '.log')
    $sw = [Diagnostics.Stopwatch]::StartNew()
    Push-Location $out
    # PowerShell 5.1 macht aus stderr-Zeilen nativer Programme Fehler; hier zaehlt nur der Exit-Code.
    $ErrorActionPreference = 'Continue'
    & $exe @($t.A) *> $log
    $rc = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    Pop-Location
    $last = Get-Content $log | Where-Object { $_ -match 'PRUEFUNGEN|FEHLER \(|ABBRUCH|bestanden|\bok\b|OK' } | Select-Object -Last 1
    if ($rc -ne 0) { $failed++ }
    $line = '{0,-18} rc={1} {2,3} s  frei {3,4} GB  {4}' -f $t.N, $rc, [int]$sw.Elapsed.TotalSeconds, $free, $last
    $lines += $line
    Write-Host $line
}
$lines | Set-Content (Join-Path $out 'ergebnis.txt') -Encoding ASCII
Write-Host ("Logs: $out; " + $(if ($failed -eq 0) { 'alle Laeufe mit Exit 0' } else { "$failed Laeufe mit Fehler" }))
if ($failed -ne 0) { exit 1 }
