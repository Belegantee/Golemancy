# PREVIEW ONLY - not a final asset. Cuts the 5 houses out of the ChatGPT concept sheet
# (magenta background), reduces each to 48 px wide by area averaging and quantizes the
# colors with a small k-means, so the result looks like pixel art at game size.
param([string]$Src, [string]$OutDir, [int]$Width = 48, [int]$Colors = 20)
Add-Type -AssemblyName System.Drawing
$b = [System.Drawing.Bitmap]::FromFile($Src)
function Test-Bg($c) { return ($c.R -gt 180 -and $c.B -gt 180 -and $c.G -lt 110) }

# find column spans that contain non-background pixels (the 5 houses)
$colHas = New-Object bool[] $b.Width
for ($x = 0; $x -lt $b.Width; $x++) { for ($y = 0; $y -lt $b.Height; $y += 2) { if (-not (Test-Bg $b.GetPixel($x, $y))) { $colHas[$x] = $true; break } } }
$spans = @(); $in = $false; $start = 0
for ($x = 0; $x -lt $b.Width; $x++) { if ($colHas[$x] -and -not $in) { $in = $true; $start = $x } elseif (-not $colHas[$x] -and $in) { $in = $false; if ($x - $start -gt 50) { $spans += ,@($start, ($x - 1)) } } }
if ($in) { $spans += ,@($start, ($b.Width - 1)) }

$names = "stone", "copper", "iron", "gold", "iridium"; $i = 0
foreach ($sp in $spans) {
  $x0 = $sp[0]; $x1 = $sp[1]; $y0 = $b.Height; $y1 = 0
  for ($y = 0; $y -lt $b.Height; $y++) { for ($x = $x0; $x -le $x1; $x += 2) { if (-not (Test-Bg $b.GetPixel($x, $y))) { if ($y -lt $y0) { $y0 = $y }; if ($y -gt $y1) { $y1 = $y } } } }
  $bw = $x1 - $x0 + 1; $bh = $y1 - $y0 + 1
  $tw = $Width; $th = [int][Math]::Round($bh * $Width / $bw)
  # area average per target pixel
  $px = New-Object 'object[,]' $tw, $th
  for ($ty = 0; $ty -lt $th; $ty++) { for ($tx = 0; $tx -lt $tw; $tx++) {
    $sx0 = $x0 + [int][Math]::Floor($tx * $bw / $tw); $sx1 = $x0 + [int][Math]::Floor(($tx + 1) * $bw / $tw) - 1
    $sy0 = $y0 + [int][Math]::Floor($ty * $bh / $th); $sy1 = $y0 + [int][Math]::Floor(($ty + 1) * $bh / $th) - 1
    $r = 0; $g = 0; $bl = 0; $n = 0; $t = 0
    for ($y = $sy0; $y -le $sy1; $y += 2) { for ($x = $sx0; $x -le $sx1; $x += 2) { $t++; $c = $b.GetPixel($x, $y); if (-not (Test-Bg $c)) { $r += $c.R; $g += $c.G; $bl += $c.B; $n++ } } }
    if ($n * 2 -ge $t -and $n -gt 0) { $px[$tx, $ty] = @(($r / $n), ($g / $n), ($bl / $n)) } else { $px[$tx, $ty] = $null }
  } }
  # k-means color quantization
  $pts = @(); for ($ty = 0; $ty -lt $th; $ty++) { for ($tx = 0; $tx -lt $tw; $tx++) { if ($px[$tx, $ty]) { $pts += ,$px[$tx, $ty] } } }
  $k = [Math]::Min($Colors, $pts.Count); $cent = @(); for ($j = 0; $j -lt $k; $j++) { $cent += ,@($pts[[int]($j * $pts.Count / $k)]) }
  for ($it = 0; $it -lt 8; $it++) {
    $sum = @(); for ($j = 0; $j -lt $k; $j++) { $sum += ,@(0.0, 0.0, 0.0, 0) }
    foreach ($p in $pts) { $bj = 0; $bd = 1e18; for ($j = 0; $j -lt $k; $j++) { $c = $cent[$j]; $d = ($p[0]-$c[0])*($p[0]-$c[0]) + ($p[1]-$c[1])*($p[1]-$c[1]) + ($p[2]-$c[2])*($p[2]-$c[2]); if ($d -lt $bd) { $bd = $d; $bj = $j } }
      $s = $sum[$bj]; $s[0] += $p[0]; $s[1] += $p[1]; $s[2] += $p[2]; $s[3]++ }
    for ($j = 0; $j -lt $k; $j++) { $s = $sum[$j]; if ($s[3] -gt 0) { $cent[$j] = @(($s[0] / $s[3]), ($s[1] / $s[3]), ($s[2] / $s[3])) } }
  }
  $dst = New-Object System.Drawing.Bitmap $tw, $th
  for ($ty = 0; $ty -lt $th; $ty++) { for ($tx = 0; $tx -lt $tw; $tx++) { $p = $px[$tx, $ty]; if ($p) {
    $bj = 0; $bd = 1e18; for ($j = 0; $j -lt $k; $j++) { $c = $cent[$j]; $d = ($p[0]-$c[0])*($p[0]-$c[0]) + ($p[1]-$c[1])*($p[1]-$c[1]) + ($p[2]-$c[2])*($p[2]-$c[2]); if ($d -lt $bd) { $bd = $d; $bj = $j } }
    $c = $cent[$bj]; $dst.SetPixel($tx, $ty, [System.Drawing.Color]::FromArgb(255, [int]$c[0], [int]$c[1], [int]$c[2])) } } }
  $name = $names[$i]; $dst.Save((Join-Path $OutDir "previa_golem-house_$($name)_$($tw)x$($th).png"), [System.Drawing.Imaging.ImageFormat]::Png); $dst.Dispose()
  "{0}: recorte {1}x{2} -> {3}x{4}" -f $name, $bw, $bh, $tw, $th; $i++
}
$b.Dispose()
