# PROTOTYPE - NOT FOR PRODUCTION
param([Parameter(Mandatory)][string]$PastaPrivada,[Parameter(Mandatory)][string]$IdDaCopia,
    [string]$Stardew='D:/SteamLibrary/steamapps/common/Stardew Valley')
$ErrorActionPreference='Stop'
$slot=(Resolve-Path -LiteralPath $PastaPrivada).Path
[xml]$world=Get-Content -Raw -LiteralPath (Join-Path $slot $IdDaCopia)
$brain=Get-Content -Raw -LiteralPath (Join-Path $slot "$IdDaCopia.json") | ConvertFrom-Json
$game=$world.DocumentElement
if ($game.dayOfMonth -ne '6' -or $game.currentSeason -ne 'spring' -or $game.whichFarm -ne '0') { throw 'Cópia inesperada.' }
$farm=$game.SelectSingleNode("locations/GameLocation[name='Farm']")
$area=[Collections.Generic.HashSet[string]]::new([string[]]$brain.AreaTiles)
$beans=@($farm.SelectNodes('terrainFeatures/item[value/TerrainFeature/crop/seedIndex="473" and value/TerrainFeature/crop/indexOfHarvest="188"]'))
if ($beans.Count -ne 20) { throw 'A cópia não contém as 20 vagens esperadas.' }
foreach ($plant in $beans) {
    $crop=$plant.value.TerrainFeature.crop
    if ($crop.fullGrown -ne 'true' -or $crop.dead -eq 'true' -or [int]$crop.dayOfCurrentPhase -le 0) { throw 'Estado de rebrota inesperado.' }
    $crop.dayOfCurrentPhase='0'
}
Add-Type -TypeDefinition @"
using System;
using System.IO;
using System.Runtime.Loader;
public static class ReplayMapResolver
{
    public static void Start(string root)
    {
        AssemblyLoadContext.Default.Resolving += (context, name) => {
            string candidate = Path.Combine(root, name.Name + ".dll");
            return File.Exists(candidate) ? context.LoadFromAssemblyPath(candidate) : null;
        };
    }
}
"@
$root=(Resolve-Path -LiteralPath $Stardew).Path
[ReplayMapResolver]::Start($root)
[void][Reflection.Assembly]::LoadFrom((Join-Path $root 'MonoGame.Framework.dll'))
[void][Reflection.Assembly]::LoadFrom((Join-Path $root 'xTile.dll'))
$content=[Microsoft.Xna.Framework.Content.ContentManager]::new([Microsoft.Xna.Framework.GameServiceContainer]::new(),(Join-Path $root 'Content'))
$map=$content.Load[xTile.Map]('Maps/Farm')
$back=$map.GetLayer('Back')
$buildings=$map.GetLayer('Buildings')
$tiles=[char[,]]::new($back.LayerWidth,$back.LayerHeight)
function Has-TileFlag($tile, [string]$key) {
    return $null -ne $tile -and ($tile.Properties.ContainsKey($key) -or $tile.TileSheet.TileIndexProperties[$tile.TileIndex].ContainsKey($key))
}
for ($y=0;$y -lt $back.LayerHeight;$y++) {
    for ($x=0;$x -lt $back.LayerWidth;$x++) {
        $ground=$back.Tiles[$x,$y]
        $structure=$buildings.Tiles[$x,$y]
        $tiles[$x,$y]=if (Has-TileFlag $ground 'Water') {'~'} elseif (
            $null -eq $ground -or ($null -ne $structure -and -not (Has-TileFlag $structure 'Passable'))
        ) {'#'} else {'.'}
    }
}
function Block-Tile([int]$x, [int]$y) {
    if ($x -ge 0 -and $x -lt $back.LayerWidth -and $y -ge 0 -and $y -lt $back.LayerHeight -and $tiles[$x,$y] -ne '~') { $tiles[$x,$y]='#' }
}
function Block-Rectangle([int]$startX, [int]$startY, [int]$width, [int]$height) {
    for ($y=$startY;$y -lt $startY+$height;$y++) {
        for ($x=$startX;$x -lt $startX+$width;$x++) { Block-Tile $x $y }
    }
}
$soil=@(foreach ($item in $farm.SelectNodes('terrainFeatures/item')) {
    $x=[int]$item.key.Vector2.X
    $y=[int]$item.key.Vector2.Y
    $feature=$item.value.TerrainFeature
    $kind=$feature.GetAttribute('type','http://www.w3.org/2001/XMLSchema-instance')
    if ($kind -in 'Tree','FruitTree') { Block-Tile $x $y }
    if ($kind -eq 'Flooring' -and $tiles[$x,$y] -eq '.') { $tiles[$x,$y]='=' }
    if ($kind -ne 'HoeDirt') { continue }
    $crop=$feature.crop
    $hasCrop=$null -ne $crop
    if ($hasCrop -and $crop.raisedSeeds -eq 'true' -and $crop.dead -ne 'true') { Block-Tile $x $y }
    if (-not $area.Contains("$x,$y")) { continue }
    $ripe=$hasCrop -and $crop.dead -ne 'true' -and [int]$crop.currentPhase -ge (@($crop.phaseDays.int).Count - 1) -and ($crop.fullGrown -ne 'true' -or [int]$crop.dayOfCurrentPhase -le 0)
    [pscustomobject]@{X=$x;Y=$y;Dry=($feature.state -ne '1');Ripe=$ripe;HasCrop=$hasCrop}
})
$chests=@(foreach ($item in $farm.SelectNodes('objects/item')) {
    $x=[int]$item.key.Vector2.X
    $y=[int]$item.key.Vector2.Y
    $obj=$item.value.Object
    Block-Tile $x $y
    if ($obj.playerChest -eq 'true' -and $obj.specialChestType -eq 'None') { [pscustomobject]@{X=$x;Y=$y} }
})
foreach ($r in $farm.SelectNodes('resourceClumps/ResourceClump')) { Block-Rectangle $r.tile.X $r.tile.Y $r.width $r.height }
foreach ($b in $farm.SelectNodes('buildings/Building')) { Block-Rectangle $b.tileX $b.tileY $b.tilesWide $b.tilesHigh }
$house=$farm.SelectSingleNode("buildings/Building[buildingType='Golemancy.ApprenticePrototype_GolemHouse']")
if (-not $house) { throw 'Casinha não encontrada.' }
$startX=[int]$house.tileX+1
$startY=[int]$house.tileY+[int]$house.tilesHigh
$lines=@(for($y=0;$y -lt $back.LayerHeight;$y++) {
    -join $(for($x=0;$x -lt $back.LayerWidth;$x++) { $tiles[$x,$y] })
})
$ripeCount=@($soil | Where-Object Ripe).Count
if ($ripeCount -ne 20) { throw "Esperava 20 colheitas maduras na área. Achei $ripeCount." }
$inputFile=Join-Path $slot 'cenario-maduro.json'
$variant=Join-Path $slot 'dia6-vagens-maduras.xml'
foreach ($file in $inputFile,$variant) { if (Test-Path -LiteralPath $file) { throw "Saída existente: $file" } }
$scenario=@{StartX=$startX;StartY=$startY;Map=$lines;Soil=$soil;Chests=$chests}
[IO.File]::WriteAllText($inputFile,($scenario | ConvertTo-Json -Depth 6))
$world.Save($variant)
$dryCount=@($soil | Where-Object Dry).Count
"Vagens maduras: $ripeCount | solo seco: $dryCount | baús: $($chests.Count) | mapa: $($back.LayerWidth)×$($back.LayerHeight)"
