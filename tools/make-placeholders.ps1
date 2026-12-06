<#
.SYNOPSIS
  Draws placeholder sprite sheets from tools/placeholders.json.

.DESCRIPTION
  Each sprite becomes a tinted box with a 1px border and its name, at the exact
  position and size the game data expects. Use it to get a feature to "Testable"
  before the real art is painted.

  By default it SKIPS sheets that already exist, so it never overwrites your art.
  Pass -Force to regenerate everything (only do that before real art exists).

.EXAMPLE
  pwsh tools/make-placeholders.ps1
  pwsh tools/make-placeholders.ps1 -Force
#>
param([switch]$Force)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$repo = Split-Path -Parent $PSScriptRoot
$layout = Get-Content -Raw (Join-Path $PSScriptRoot 'placeholders.json') | ConvertFrom-Json
$T = 16

foreach ($sheet in $layout.sheets) {
    $path = Join-Path $repo $sheet.file
    if ((Test-Path -LiteralPath $path) -and -not $Force) {
        Write-Host "skip (exists): $($sheet.file)"
        continue
    }

    $bmp = New-Object System.Drawing.Bitmap ($sheet.widthTiles * $T), ($sheet.heightTiles * $T), ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::Transparent)
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::SingleBitPerPixelGridFit
    $font = New-Object System.Drawing.Font 'Arial', 6

    foreach ($s in $sheet.sprites) {
        $c = [System.Drawing.ColorTranslator]::FromHtml($s.color)
        $rect = New-Object System.Drawing.Rectangle ($s.x * $T), ($s.y * $T), ($s.w * $T), ($s.h * $T)
        $fill = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb($(if ($null -ne $s.alpha) { [int]$s.alpha } else { 200 }), $c))
        $g.FillRectangle($fill, $rect)
        $g.DrawRectangle([System.Drawing.Pens]::Black, $rect.X, $rect.Y, $rect.Width - 1, $rect.Height - 1)
        $text = New-Object System.Drawing.RectangleF ($rect.X + 1), ($rect.Y + 1), ($rect.Width - 2), ($rect.Height - 2)
        $g.DrawString($s.name, $font, [System.Drawing.Brushes]::Black, $text)
        $fill.Dispose()
    }

    New-Item -ItemType Directory -Force (Split-Path -Parent $path) | Out-Null
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose(); $font.Dispose()
    Write-Host "wrote: $($sheet.file)"
}
