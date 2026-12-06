<#
.SYNOPSIS
Baut das Plugin "PoV Divine Orb" (Divine Orb und Mirror of Kalandra) nach Tools\PoVDivineOrb\dist\Senfdeckel-PoVDivineOrb\.

.DESCRIPTION
- Kompiliert mit dem in Windows enthaltenen csc.exe (.NET Framework 4, C# 5), wie die anderen Senfdeckel-Plugins.
- Referenzen: BepInEx.dll und 0Harmony.dll aus dem BepInExPack in downloads\ (Version laut Tools\mods.json),
  assembly_valheim.dll und UnityEngine-Dateien aus server\valheim_server_Data\Managed.
  Path of Valheiman wird nicht referenziert, das Plugin spricht es zur Laufzeit per Reflection an.
- Bettet icons\png\divine-orb.png und mirror.png ein (eigene Grafiken aus Tools\PoVIconForge\Make-Icons.ps1 -Install).
- Ergebnis: dist\Senfdeckel-PoVDivineOrb\PoVDivineOrb.dll und dist\Senfdeckel-PoVDivineOrb.sha256.txt.
  Gehoert nach BepInEx\plugins\Senfdeckel-PoVDivineOrb\ bei allen Spielern und auf dem Server.

- -Line pov712 (seit 1.3.2, 05.12.2026): baut aus src-pov712\ nach dist-pov712\ (Anpassung an PoV 7.1.2, laeuft auch
  unter 7.0.2). Ohne Parameter wie bisher src\ -> dist\.

.EXAMPLE
.\Tools\PoVDivineOrb\Build-PoVDivineOrb.ps1
.\Tools\PoVDivineOrb\Build-PoVDivineOrb.ps1 -Line pov712
#>
[CmdletBinding()]
param([ValidateSet('', 'pov712')][string]$Line = '')
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$root = Split-Path -Parent (Split-Path -Parent $here)
$suffix = if ($Line) { '-' + $Line } else { '' }
$src = Join-Path $here ('src' + $suffix)
$distDir = Join-Path $here ('dist' + $suffix)
$out = Join-Path $distDir 'Senfdeckel-PoVDivineOrb'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { throw 'csc.exe (.NET Framework 4) nicht gefunden.' }

$mods = Get-Content (Join-Path $root 'Tools\mods.json') -Raw | ConvertFrom-Json
$bep = $mods.packages | Where-Object { $_.kind -eq 'bepinex' } | Select-Object -First 1
$core = Join-Path $root ("downloads\{0}-{1}-{2}\extracted\BepInExPack_Valheim\BepInEx\core" -f $bep.namespace, $bep.name, $bep.version)
foreach ($n in 'BepInEx.dll', '0Harmony.dll') { if (-not (Test-Path (Join-Path $core $n))) { throw "$n fehlt in $core. Erst Tools\Install-Mods.ps1 -DownloadOnly." } }
$managed = Join-Path $root 'server\valheim_server_Data\Managed'
$gameRefs = @('assembly_valheim.dll', 'assembly_utils.dll', 'UnityEngine.dll', 'UnityEngine.CoreModule.dll', 'UnityEngine.ImageConversionModule.dll',
              'UnityEngine.PhysicsModule.dll', 'UnityEngine.UI.dll', 'UnityEngine.UIModule.dll', 'SoftReferenceableAssets.dll', 'netstandard.dll') | ForEach-Object { Join-Path $managed $_ } | Where-Object { Test-Path $_ }
foreach ($n in 'assembly_valheim.dll', 'UnityEngine.CoreModule.dll', 'UnityEngine.PhysicsModule.dll') { if (-not ($gameRefs | Where-Object { $_ -like "*\$n" })) { throw "$n fehlt in $managed." } }

$icon = Join-Path $here 'icons\png\divine-orb.png'
$mirrorIcon = Join-Path $here 'icons\png\mirror.png'
$corruptIcon = Join-Path $here 'icons\png\corrupted-orb.png'
foreach ($f in $icon, $mirrorIcon, $corruptIcon) { if (-not (Test-Path $f)) { throw "$f fehlt. Erst Tools\PoVIconForge\Make-Icons.ps1 -Install." } }

if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $out | Out-Null

$dll = Join-Path $out 'PoVDivineOrb.dll'
$refArgs = @(("/r:" + (Join-Path $core 'BepInEx.dll')), ("/r:" + (Join-Path $core '0Harmony.dll')), '/r:System.dll', '/r:System.Core.dll') +
           ($gameRefs | ForEach-Object { "/r:$_" })
& $csc /nologo /target:library /platform:anycpu /optimize+ /codepage:65001 /warnaserror+ ("/out:" + $dll) @refArgs `
    ("/resource:" + $icon + ",icons.divine-orb.png") ("/resource:" + $mirrorIcon + ",icons.mirror.png") ("/resource:" + $corruptIcon + ",icons.corrupted-orb.png") (Join-Path $src 'PoVDivineOrb.cs')
if ($LASTEXITCODE -ne 0) { throw 'Kompilieren fehlgeschlagen.' }

$lines = foreach ($f in Get-ChildItem $out -File) { '{0}  {1}  {2} Byte' -f (Get-FileHash $f.FullName -Algorithm SHA256).Hash, $f.Name, $f.Length }
$lines | Set-Content (Join-Path $distDir 'Senfdeckel-PoVDivineOrb.sha256.txt') -Encoding ASCII
$lines | ForEach-Object { Write-Host $_ }
Write-Host "Gebaut: $out (gegen BepInEx aus $($bep.name) $($bep.version), Valheim aus server\)"
