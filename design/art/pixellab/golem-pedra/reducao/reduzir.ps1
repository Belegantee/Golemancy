# Reduces a PixelLab golem frame to a target height and maps every pixel back to the
# source's own colors (so the result stays pixel art, without new blended colors).
# Usage: powershell -File reduzir.ps1 -Src <png> -Height <px> -Out <png> [-Method nearest|average]
param([string]$Src, [int]$Height, [string]$Out, [string]$Method = "average")
Add-Type -AssemblyName System.Drawing

$s = [System.Drawing.Bitmap]::FromFile($Src)
# visible box
$minx = 9999; $miny = 9999; $maxx = -1; $maxy = -1
for ($y = 0; $y -lt $s.Height; $y++) { for ($x = 0; $x -lt $s.Width; $x++) {
    if ($s.GetPixel($x, $y).A -gt 0) { if ($x -lt $minx) { $minx = $x }; if ($x -gt $maxx) { $maxx = $x }; if ($y -lt $miny) { $miny = $y }; if ($y -gt $maxy) { $maxy = $y } } } }
$bw = $maxx - $minx + 1; $bh = $maxy - $miny + 1
$tw = [int][Math]::Round($bw * $Height / $bh); $th = $Height

# source palette (opaque colors)
$pal = @{}
for ($y = $miny; $y -le $maxy; $y++) { for ($x = $minx; $x -le $maxx; $x++) { $c = $s.GetPixel($x, $y); if ($c.A -gt 200) { $pal[$c.ToArgb()] = $c } } }
$palList = @($pal.Values)

$dst = New-Object System.Drawing.Bitmap $tw, $th
for ($ty = 0; $ty -lt $th; $ty++) { for ($tx = 0; $tx -lt $tw; $tx++) {
    $x0 = $minx + [int][Math]::Floor($tx * $bw / $tw); $x1 = $minx + [int][Math]::Floor(($tx + 1) * $bw / $tw) - 1
    $y0 = $miny + [int][Math]::Floor($ty * $bh / $th); $y1 = $miny + [int][Math]::Floor(($ty + 1) * $bh / $th) - 1
    if ($x1 -lt $x0) { $x1 = $x0 }; if ($y1 -lt $y0) { $y1 = $y0 }
    if ($Method -eq "nearest") {
        $c = $s.GetPixel([int](($x0 + $x1) / 2), [int](($y0 + $y1) / 2))
        if ($c.A -gt 127) { $dst.SetPixel($tx, $ty, [System.Drawing.Color]::FromArgb(255, $c.R, $c.G, $c.B)) }
        continue
    }
    $r = 0; $g = 0; $b = 0; $n = 0; $tot = 0
    for ($y = $y0; $y -le $y1; $y++) { for ($x = $x0; $x -le $x1; $x++) { $tot++; $c = $s.GetPixel($x, $y); if ($c.A -gt 127) { $r += $c.R; $g += $c.G; $b += $c.B; $n++ } } }
    if ($n * 2 -lt $tot) { continue }   # mostly transparent -> transparent
    $r /= $n; $g /= $n; $b /= $n
    $best = $null; $bd = [double]::MaxValue
    foreach ($p in $palList) { $d = ($p.R - $r) * ($p.R - $r) + ($p.G - $g) * ($p.G - $g) + ($p.B - $b) * ($p.B - $b); if ($d -lt $bd) { $bd = $d; $best = $p } }
    $dst.SetPixel($tx, $ty, [System.Drawing.Color]::FromArgb(255, $best.R, $best.G, $best.B))
} }
$dst.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
$s.Dispose(); $dst.Dispose()
"{0}: {1}x{2} -> {3}x{4} ({5})" -f (Split-Path $Out -Leaf), $bw, $bh, $tw, $th, $Method
