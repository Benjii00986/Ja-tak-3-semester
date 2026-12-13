$ErrorActionPreference = 'Stop'
$outDir = 'C:\Users\andre\source\repos\Ja-tak-3-semester'
$outPath = Join-Path $outDir 'Sprint4_Review_JaTak_2026-12-11.pptx'
if (Test-Path -LiteralPath $outPath) {
  $outPath = Join-Path $outDir 'Sprint4_Review_JaTak_2026-12-11_v2.pptx'
}
$chartPath = 'C:\Users\andre\AppData\Local\Temp\codex-clipboard-7e7b4ff3-c6e6-46e4-b9e0-2d3ec9fe5e04.png'

function RGB([int]$r,[int]$g,[int]$b) { return ($r + ($g -shl 8) + ($b -shl 16)) }
$navy = RGB 18 42 65
$green = RGB 0 102 68
$greenDark = RGB 0 79 56
$greenLight = RGB 224 244 236
$blueLight = RGB 232 242 252
$orange = RGB 232 132 48
$red = RGB 178 45 45
$gray = RGB 92 103 112
$grayLight = RGB 242 245 247
$white = RGB 255 255 255
$line = RGB 205 214 219

$ppt = New-Object -ComObject PowerPoint.Application
$ppt.Visible = $false
$pres = $ppt.Presentations.Add()
$pres.PageSetup.SlideWidth = 960
$pres.PageSetup.SlideHeight = 540

function Add-Rect($slide,$x,$y,$w,$h,$fill,$lineColor=$fill,$radius=$false) {
  $type = if ($radius) { 5 } else { 1 }
  $s = $slide.Shapes.AddShape($type,$x,$y,$w,$h)
  $s.Fill.ForeColor.RGB = $fill
  $s.Line.ForeColor.RGB = $lineColor
  $s.Line.Weight = 1
  return $s
}
function Add-Line($slide,$x1,$y1,$x2,$y2,$color,$weight=1) {
  $s = $slide.Shapes.AddLine($x1,$y1,$x2,$y2)
  $s.Line.ForeColor.RGB = $color
  $s.Line.Weight = $weight
  return $s
}
function Add-Text($slide,[string]$text,$x,$y,$w,$h,[float]$size,$color=$navy,$bold=$false,$align=1) {
  $tb = $slide.Shapes.AddTextbox(1,$x,$y,$w,$h)
  $tb.Fill.Visible = 0
  $tb.Line.Visible = 0
  $tb.TextFrame.MarginLeft = 0
  $tb.TextFrame.MarginRight = 0
  $tb.TextFrame.MarginTop = 0
  $tb.TextFrame.MarginBottom = 0
  $tb.TextFrame.WordWrap = -1
  $tb.TextFrame.VerticalAnchor = 1
  $tb.TextFrame.TextRange.Text = $text
  $font = $tb.TextFrame.TextRange.Font
  $font.Name = 'Aptos'
  $font.Size = $size
  $font.Bold = [int]$bold
  $font.Color.RGB = $color
  $tb.TextFrame.TextRange.ParagraphFormat.Alignment = $align
  return $tb
}
function Add-BulletText($slide,[string[]]$items,$x,$y,$w,$h,[float]$size=18,$color=$navy) {
  $tb = $slide.Shapes.AddTextbox(1,$x,$y,$w,$h)
  $tb.Fill.Visible = 0
  $tb.Line.Visible = 0
  $tb.TextFrame.MarginLeft = 0
  $tb.TextFrame.MarginRight = 0
  $tb.TextFrame.MarginTop = 0
  $tb.TextFrame.MarginBottom = 0
  $tb.TextFrame.WordWrap = -1
  $tb.TextFrame.VerticalAnchor = 1
  $tb.TextFrame.TextRange.Text = ($items -join [Environment]::NewLine)
  $font = $tb.TextFrame.TextRange.Font
  $font.Name = 'Aptos'
  $font.Size = $size
  $font.Color.RGB = $color
  $p = $tb.TextFrame.TextRange.ParagraphFormat
  $p.Bullet.Visible = -1
  $p.Bullet.Character = 8226
  $p.LeftIndent = 18
  $p.FirstLineIndent = -9
  return $tb
}
function Add-Header($slide,[string]$kicker,[string]$title,[string]$subtitle='') {
  Add-Text $slide $kicker.ToUpper() 48 30 860 20 11 $green $true 1 | Out-Null
  Add-Text $slide $title 48 55 860 42 28 $navy $true 1 | Out-Null
  if ($subtitle -ne '') { Add-Text $slide $subtitle 48 101 860 25 13 $gray $false 1 | Out-Null }
  Add-Line $slide 48 132 912 132 $line 1 | Out-Null
}
function Add-Footer($slide,[int]$n) {
  Add-Line $slide 48 512 912 512 $line 1 | Out-Null
  Add-Text $slide 'JaTak · Sprint 4 review' 48 518 300 14 9 $gray $false 1 | Out-Null
  Add-Text $slide ([string]$n) 888 518 24 14 9 $gray $false 3 | Out-Null
}
function Add-Card($slide,$x,$y,$w,$h,[string]$label,[string]$body,$fill=$white) {
  Add-Rect $slide $x $y $w $h $fill $line $true | Out-Null
  Add-Text $slide $label $($x+16) $($y+14) $($w-32) 24 15 $greenDark $true 1 | Out-Null
  Add-Text $slide $body $($x+16) $($y+47) $($w-32) $($h-60) 12 $navy $false 1 | Out-Null
}

$s = $pres.Slides.Add(1,12); $s.FollowMasterBackground = $false; $s.Background.Fill.ForeColor.RGB = $white
Add-Rect $s 0 0 960 540 $greenDark $greenDark | Out-Null
Add-Rect $s 0 0 22 540 $orange $orange | Out-Null
Add-Text $s 'JaTak' 68 70 500 58 34 $white $true 1 | Out-Null
Add-Text $s 'Sprint 4 Review' 68 160 800 70 42 $white $true 1 | Out-Null
Add-Text $s 'Fra sprint backlog til kørende increment' 72 240 700 34 21 (RGB 220 242 231) $false 1 | Out-Null
Add-Text $s '8.–11. december 2026' 72 302 500 28 16 $white $true 1 | Out-Null
Add-Rect $s 72 394 280 44 $white $white $true | Out-Null
Add-Text $s 'Fokus: navigation · butikker · responsivt design' 88 407 250 20 11 $greenDark $true 1 | Out-Null
Add-Text $s 'Sprint review · 30 min' 72 478 300 18 11 (RGB 215 240 228) $false 1 | Out-Null
Add-Text $s '01' 875 478 40 20 11 $white $true 3 | Out-Null

$s = $pres.Slides.Add(2,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '01 · Projektet' 'Kort refresher af JaTak' 'En platform der forbinder kunder med butikkers overskudstilbud.'
Add-Card $s 48 165 260 155 'Brugeroplevelse' 'Kunder kan vælge by, finde butikker, se tilbud i sektioner og reservere varer.' $greenLight
Add-Card $s 350 165 260 155 'Teknisk flow' 'MVC-webapp → Web API → Business Logic → DataAccess → SQL Server' $blueLight
Add-Card $s 652 165 260 155 'Sikkerhed' 'Keycloak/OIDC til web, JWT til API og rolle-/adgangskontrol som centralt fokus.' $grayLight
Add-Rect $s 110 374 740 58 $green $green $true | Out-Null
Add-Text $s 'Sprint 4 leverer især bedre discovery: hvad findes, hvor findes det, og hvordan navigerer brugeren?' 130 391 700 25 16 $white $true 2 | Out-Null
Add-Footer $s 2

$s = $pres.Slides.Add(3,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '02 · Sprint backlog' 'User stories og acceptkriterier' 'Alle seks stories er markeret som færdige i sprintet.'
$rows = @(
  @('US-20','See category on offers','Kategori er synlig og kan bruges til at forstå tilbuddet.'),
  @('US-21','Navigate through Ja Tak offer sections','Brugeren kan navigere mellem tilbudssektioner.'),
  @('US-22','View Stores and Their Offers','Butikker vises med deres relevante tilbud.'),
  @('US-23','Browse Offers in Separate Sections','Tilbud opdeles i tydelige sektioner.'),
  @('US-24','Choose my city','Byvalg filtrerer indholdet til relevant område.'),
  @('US-25','Responsive Web Design','Layout og navigation fungerer på forskellige skærmstørrelser.')
)
$y=150
foreach($r in $rows) {
  $fill = if (($y/45) % 2 -eq 0) { $grayLight } else { $white }
  Add-Rect $s 48 $y 95 43 $green $green | Out-Null
  Add-Text $s $r[0] 60 ($y+12) 70 16 11 $white $true 1 | Out-Null
  Add-Rect $s 143 $y 330 43 $fill $line | Out-Null
  Add-Text $s $r[1] 157 ($y+10) 305 20 12 $navy $true 1 | Out-Null
  Add-Rect $s 473 $y 439 43 $fill $line | Out-Null
  Add-Text $s $r[2] 487 ($y+10) 410 21 11 $gray $false 1 | Out-Null
  $y += 48
}
Add-Text $s 'Status: FÆRDIG' 720 445 178 24 13 $greenDark $true 3 | Out-Null
Add-Footer $s 3

$s = $pres.Slides.Add(4,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '03 · Sprint data' 'Burndown: færdiggjort arbejde og ændret scope' '10 kort · enhed: timer · 8.–11. december 2026'
Add-Rect $s 48 150 420 330 $grayLight $line $true | Out-Null
if (Test-Path -LiteralPath $chartPath) { $pic = $s.Shapes.AddPicture($chartPath,$false,$true,68,162,380,304) }
Add-Text $s 'Læsning af chartet' 520 163 350 24 17 $greenDark $true 1 | Out-Null
Add-BulletText $s @('Hours left ender tæt på nul ved sprintets afslutning.','Planned-linjen går fra ca. 21 timer til 0.','Total scope stiger undervejs til ca. 28 timer.','Konklusion: leverancen blev færdig, men estimat/scope blev justeret under sprintet.') 520 205 385 185 15 $navy | Out-Null
Add-Rect $s 520 410 380 55 $greenLight $greenLight $true | Out-Null
Add-Text $s 'Talepunkt: Forklar scope-stigningen som re-estimering eller ny forståelse af opgaver – ikke som manglende afslutning.' 536 421 348 33 12 $greenDark $true 1 | Out-Null
Add-Footer $s 4

$s = $pres.Slides.Add(5,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '04 · Sprint increment' 'Demo-flow: fra byvalg til relevant tilbud' 'Vis de completed user stories i samme brugerrejse.'
$steps = @(@('1','Vælg by','US-24'),@('2','Find butik','US-22'),@('3','Åbn sektion','US-21 + US-23'),@('4','Læs kategori','US-20'),@('5','Brug på mobil','US-25'))
$x=48
foreach($st in $steps) {
  Add-Rect $s $x 195 150 150 $greenLight $green $true | Out-Null
  Add-Rect $s ($x+18) 212 36 36 $green $green $true | Out-Null
  Add-Text $s $st[0] ($x+18) 222 36 18 12 $white $true 2 | Out-Null
  Add-Text $s $st[1] ($x+14) 268 122 22 15 $navy $true 2 | Out-Null
  Add-Text $s $st[2] ($x+14) 302 122 18 11 $gray $false 2 | Out-Null
  if ($x -lt 648) { Add-Text $s '→' ($x+154) 253 28 26 24 22 $orange $true 2 | Out-Null }
  $x += 178
}
Add-Text $s 'Demo acceptance check' 48 395 260 22 16 $greenDark $true 1 | Out-Null
Add-BulletText $s @('Brugeren kan altid se, hvor i flowet han/hun er.','Filtreringen ændrer indholdet uden at gøre navigationen uklar.','Samme funktionalitet kan bruges på desktop og mindre skærme.') 48 428 820 58 12 $navy | Out-Null
Add-Footer $s 5

$s = $pres.Slides.Add(6,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '05 · Sprint increment' 'Butikker og separate tilbudssektioner' 'US-22 og US-23 gør indholdet lettere at opdage.'
Add-Rect $s 48 165 260 245 $greenDark $greenDark $true | Out-Null
Add-Text $s 'BUTIKKER' 70 192 180 20 12 (RGB 190 235 214) $true 1 | Out-Null
Add-Text $s 'Test Butik' 70 232 190 32 24 $white $true 1 | Out-Null
Add-Text $s 'Se butikkens aktuelle tilbud samlet ét sted.' 70 282 190 70 15 (RGB 230 246 237) $false 1 | Out-Null
Add-Rect $s 70 360 150 28 $white $white $true | Out-Null
Add-Text $s 'Åbn butik →' 84 368 120 14 11 $greenDark $true 1 | Out-Null
$cards = @(@('Populære tilbud',$greenLight),@('Nye tilbud',$blueLight),@('Snart udsolgt',$grayLight))
$x=350
foreach($c in $cards) {
  Add-Rect $s $x 178 160 190 $c[1] $line $true | Out-Null
  Add-Text $s $c[0] ($x+14) 200 132 38 16 $navy $true 1 | Out-Null
  Add-Line $s ($x+14) 252 ($x+146) 252 $line 1 | Out-Null
  Add-Text $s 'Tilbudskort' ($x+14) 276 120 20 14 $gray $false 1 | Out-Null
  Add-Text $s 'Kategori · pris · butik' ($x+14) 307 132 30 11 $greenDark $true 1 | Out-Null
  $x += 188
}
Add-Text $s 'Demo: vis også back-navigation fra butik til butikoversigt.' 350 405 520 24 14 $orange $true 1 | Out-Null
Add-Footer $s 6

$s = $pres.Slides.Add(7,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '06 · Sprint increment' 'Responsive Web Design' 'US-25: samme kerneflow, tilpasset forskellige skærmbredder.'
Add-Rect $s 72 170 260 210 $navy $navy $true | Out-Null
Add-Rect $s 88 188 228 154 $white $white | Out-Null
Add-Rect $s 118 360 168 12 $navy $navy $true | Out-Null
Add-Text $s 'DESKTOP' 132 206 140 18 12 $greenDark $true 2 | Out-Null
Add-Rect $s 112 238 78 15 $greenLight $greenLight | Out-Null
Add-Rect $s 198 238 84 15 $blueLight $blueLight | Out-Null
Add-Rect $s 112 267 170 15 $grayLight $grayLight | Out-Null
Add-Rect $s 112 296 170 15 $grayLight $grayLight | Out-Null
Add-Rect $s 400 155 140 265 $navy $navy $true | Out-Null
Add-Rect $s 412 177 116 210 $white $white | Out-Null
Add-Text $s 'MOBIL' 429 198 82 18 12 $greenDark $true 2 | Out-Null
Add-Rect $s 427 230 86 13 $greenLight $greenLight | Out-Null
Add-Rect $s 427 254 86 13 $blueLight $blueLight | Out-Null
Add-Rect $s 427 278 86 13 $grayLight $grayLight | Out-Null
Add-Rect $s 427 302 86 13 $grayLight $grayLight | Out-Null
Add-Rect $s 650 174 230 220 $greenLight $green $true | Out-Null
Add-Text $s 'Acceptkriterier' 670 194 180 22 17 $greenDark $true 1 | Out-Null
Add-BulletText $s @('Ingen vandret scrolling','Kort og knapper er læsbare','Navigation bevarer hierarkiet','Tilbud kan stadig reserveres') 670 235 182 120 14 $navy | Out-Null
Add-Footer $s 7

$s = $pres.Slides.Add(8,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '07 · Sikkerhed' 'Sikkerhedssituation: hvor skal vi beskytte?' 'Sprintet har primært leveret funktionalitet; her er de vigtigste sikkerhedszoner.'
$nodes = @(@('Browser','OIDC-login + cookie',$blueLight),@('MVC','Antiforgery + authorization',$greenLight),@('API','JWT + endpoint policies',$grayLight),@('SQL Server','Parametrized queries',$grayLight))
$x=55
foreach($n in $nodes) {
  Add-Rect $s $x 205 190 110 $n[2] $line $true | Out-Null
  Add-Text $s $n[0] ($x+14) 225 160 22 17 $navy $true 1 | Out-Null
  Add-Text $s $n[1] ($x+14) 263 160 38 12 $gray $false 1 | Out-Null
  if ($x -lt 630) { Add-Text $s '→' ($x+196) 245 24 25 22 18 $orange $true 2 | Out-Null }
  $x += 220
}
Add-Rect $s 110 370 740 66 $grayLight $line $true | Out-Null
Add-Text $s 'Vigtig observation' 130 385 180 20 15 $red $true 1 | Out-Null
Add-Text $s 'Offer-skriveendpoints i API’et bør være beskyttet med [Authorize] og rolle/policy – ikke kun login på MVC-siden.' 315 383 500 34 14 $navy $true 1 | Out-Null
Add-Footer $s 8

$s = $pres.Slides.Add(9,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '08 · Sikkerhed' 'Hvad har vi nået – og hvad er næste skridt?' 'En kort refleksion til spørgsmålene fra underviser/klasse.'
Add-Card $s 48 165 400 250 'Nået indtil videre' '• Keycloak/OIDC og JWT er integreret
• Beskyttede reservations- og brugerflows
• MVC-antiforgery på relevante POST-flows
• Parameteriserede SQL-forespørgsler' $greenLight
Add-Card $s 512 165 400 250 'Senere sprints' '• Rollebaseret adgang på alle API-skriveendpoints
• Strammere uploadvalidering: størrelse, MIME og indhold
• Fjern hardcodede credentials og standard-adgangskoder
• HTTPS og sikre secrets i deployment' $blueLight
Add-Footer $s 9

$s = $pres.Slides.Add(10,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '09 · Concurrency' 'Anomalien: overselling ved sidste enhed' 'To brugere kan læse samme lagerstatus næsten samtidig.'
Add-Rect $s 80 185 210 98 $blueLight $line $true | Out-Null
Add-Text $s 'Bruger A' 100 202 170 20 16 $navy $true 1 | Out-Null
Add-Text $s 'Læser QuantityLeft = 1' 100 238 170 18 13 $gray $false 1 | Out-Null
Add-Rect $s 670 185 210 98 $blueLight $line $true | Out-Null
Add-Text $s 'Bruger B' 690 202 170 20 16 $navy $true 1 | Out-Null
Add-Text $s 'Læser QuantityLeft = 1' 690 238 170 18 13 $gray $false 1 | Out-Null
Add-Text $s '↘' 320 214 35 35 26 $orange $true 2 | Out-Null
Add-Text $s '↙' 605 214 35 35 26 $orange $true 2 | Out-Null
Add-Rect $s 330 320 300 92 $greenLight $green $true | Out-Null
Add-Text $s 'Databasen skal afgøre' 350 338 260 22 17 $greenDark $true 2 | Out-Null
Add-Text $s 'Hvem får den sidste enhed?' 350 371 260 20 15 $navy $true 2 | Out-Null
Add-Text $s 'Navn på anomalien: race condition / TOCTOU, med risiko for overselling.' 140 455 680 24 14 $red $true 2 | Out-Null
Add-Footer $s 10

$s = $pres.Slides.Add(11,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '10 · Concurrency' 'OCC, PCC og valgt isolation' 'Den nuværende løsning beskytter lageret i selve update-operationen.'
Add-Card $s 48 165 260 210 'OCC' 'Læs version/rowversion
→ opdater kun hvis versionen matcher
→ konflikt giver 0 rækker / 409 Conflict' $blueLight
Add-Card $s 350 165 260 210 'PCC' 'Lås eller atomisk betinget update
→ kun én transaktion får sidste enhed
→ passer til reservationer med lagertræk' $greenLight
Add-Card $s 652 165 260 210 'JaTak nu' 'Transaction +
QuantityLeft = QuantityLeft - @Quantity
WHERE QuantityLeft >= @Quantity
→ rowsAffected = 0 afviser reservationen' $grayLight
Add-Rect $s 48 405 864 55 $green $green $true | Out-Null
Add-Text $s 'Isolation: READ COMMITTED er tilstrækkelig for den atomiske update. Ved separat read→write: UPDLOCK/HOLDLOCK eller SERIALIZABLE.' 70 420 820 24 13 $white $true 2 | Out-Null
Add-Footer $s 11

$s = $pres.Slides.Add(12,12); $s.Background.Fill.ForeColor.RGB=$white
Add-Header $s '11 · Afrunding' 'Sprint 4: hvad tager vi med?' 'En kort konklusion før spørgsmål.'
Add-Rect $s 48 170 260 190 $greenDark $greenDark $true | Out-Null
Add-Text $s 'LEVERET' 72 196 180 20 12 (RGB 195 238 216) $true 1 | Out-Null
Add-Text $s '6 user stories' 72 237 180 28 24 $white $true 1 | Out-Null
Add-Text $s 'Navigation, butikker, byvalg, sektioner og responsivt design.' 72 282 190 54 14 (RGB 232 248 239) $false 1 | Out-Null
Add-Rect $s 350 170 260 190 $blueLight $line $true | Out-Null
Add-Text $s 'LÆRT' 374 196 180 20 12 $greenDark $true 1 | Out-Null
Add-Text $s 'Concurrency' 374 237 200 28 24 $navy $true 1 | Out-Null
Add-Text $s 'Atomiske lageropdateringer og tydelig håndtering af konflikter er afgørende.' 374 282 200 54 14 $gray $false 1 | Out-Null
Add-Rect $s 652 170 260 190 $grayLight $line $true | Out-Null
Add-Text $s 'NÆSTE' 676 196 180 20 12 $red $true 1 | Out-Null
Add-Text $s 'Sikkerhed' 676 237 200 28 24 $navy $true 1 | Out-Null
Add-Text $s 'Luk API-skrivehuller, fjern hardcodede secrets og styrk uploadvalideringen.' 676 282 200 54 14 $gray $false 1 | Out-Null
Add-Rect $s 250 415 460 55 $orange $orange $true | Out-Null
Add-Text $s 'Spørgsmål?' 250 428 460 28 22 $white $true 2 | Out-Null
Add-Footer $s 12

$pres.SaveAs($outPath)
$pres.Close()
$ppt.Quit()
[System.Runtime.InteropServices.Marshal]::ReleaseComObject($pres) | Out-Null
[System.Runtime.InteropServices.Marshal]::ReleaseComObject($ppt) | Out-Null
Write-Output $outPath
