function Open-WordApp {
    $word = New-Object -ComObject Word.Application
    $word.Visible = $false
    $word.DisplayAlerts = 0
    return $word
}

function New-CleanDocument($word) {
    $doc = $word.Documents.Add()
    $doc.PageSetup.TopMargin = 56.7
    $doc.PageSetup.BottomMargin = 56.7
    $doc.PageSetup.LeftMargin = 70.9
    $doc.PageSetup.RightMargin = 42.5

    $normal = $doc.Styles.Item(-1)
    $normal.Font.Name = "Times New Roman"
    $normal.Font.Size = 13
    $normal.ParagraphFormat.LineSpacingRule = 1 # 1.5 lines
    $normal.ParagraphFormat.SpaceAfter = 6

    foreach ($lvl in @(-2, -3, -4)) {
        $st = $doc.Styles.Item($lvl)
        $st.Font.Name = "Times New Roman"
        $st.Font.Bold = $true
        $st.Font.Color = 0x5A361A # dark navy (BGR in Word COM)
        $st.ParagraphFormat.KeepWithNext = $true
    }
    $doc.Styles.Item(-2).Font.Size = 16
    $doc.Styles.Item(-3).Font.Size = 14
    $doc.Styles.Item(-4).Font.Size = 13
    return $doc
}

function Add-Heading($doc, [int]$level, [string]$text) {
    $p = $doc.Paragraphs.Add()
    $styleId = switch ($level) { 1 { -2 } 2 { -3 } default { -4 } }
    $p.Style = $doc.Styles.Item($styleId)
    $p.Range.Text = $text
    $p.Range.ParagraphFormat.SpaceBefore = if ($level -eq 1) { 14 } else { 10 }
    $p.Range.ParagraphFormat.SpaceAfter = 6
    $p.Range.InsertParagraphAfter()
}

function Add-Para($doc, [string]$text, [bool]$bold = $false, [bool]$italic = $false) {
    $p = $doc.Paragraphs.Add()
    $p.Style = $doc.Styles.Item(-1)
    $p.Range.Text = $text
    $p.Range.Font.Bold = $bold
    $p.Range.Font.Italic = $italic
    $p.Range.ParagraphFormat.Alignment = 3 # wdAlignParagraphJustify
    $p.Range.ParagraphFormat.FirstLineIndent = 0
    $p.Range.ParagraphFormat.SpaceAfter = 6
    $p.Range.InsertParagraphAfter()
}

function Add-BulletList($doc, [string[]]$items, [bool]$numbered = $false) {
    $i = 1
    foreach ($item in $items) {
        $p = $doc.Paragraphs.Add()
        $p.Style = $doc.Styles.Item(-1)
        $prefix = if ($numbered) { "$i. " } else { "• " }
        $p.Range.Text = "$prefix$item"
        $p.Range.Font.Bold = $false
        $p.Range.Font.Italic = $false
        $p.Range.ParagraphFormat.LeftIndent = 18
        $p.Range.ParagraphFormat.FirstLineIndent = -12
        $p.Range.ParagraphFormat.Alignment = 3
        $p.Range.ParagraphFormat.SpaceAfter = 3
        $p.Range.InsertParagraphAfter()
        $i++
    }
}

function Add-TableCaption($doc, [string]$caption) {
    $p = $doc.Paragraphs.Add()
    $p.Style = $doc.Styles.Item(-1)
    $p.Range.Text = $caption
    $p.Range.Font.Bold = $true
    $p.Range.Font.Italic = $false
    $p.Range.ParagraphFormat.Alignment = 0
    $p.Range.ParagraphFormat.KeepWithNext = $true
    $p.Range.ParagraphFormat.SpaceBefore = 8
    $p.Range.ParagraphFormat.SpaceAfter = 4
    $p.Range.InsertParagraphAfter()
}

function Add-StyledTable($doc, [string[]]$headers, [object[]]$rows, [float[]]$colWidths = $null) {
    $rng = $doc.Bookmarks.Item("\EndOfDoc").Range
    $tbl = $doc.Tables.Add($rng, $rows.Count + 1, $headers.Count)
    $tbl.Borders.Enable = 1
    $tbl.Borders.OutsideColor = 0xB0A090
    $tbl.Borders.InsideColor = 0xD0C8C0
    $tbl.Range.Font.Name = "Times New Roman"
    $tbl.Range.Font.Size = 11
    $tbl.Range.ParagraphFormat.LineSpacingRule = 0 # single
    $tbl.Range.ParagraphFormat.SpaceAfter = 2
    $tbl.Range.ParagraphFormat.Alignment = 0

    for ($c = 0; $c -lt $headers.Count; $c++) {
        $cell = $tbl.Cell(1, $c + 1)
        $cell.Shading.BackgroundPatternColor = 0x794E1E # dark navy (BGR)
        $cell.Range.Text = $headers[$c]
        $cell.Range.Font.Bold = $true
        $cell.Range.Font.Color = 0xFFFFFF
        if ($colWidths -and $c -lt $colWidths.Count) { $cell.Width = $colWidths[$c] }
    }
    $tbl.Rows.Item(1).HeadingFormat = -1

    for ($r = 0; $r -lt $rows.Count; $r++) {
        $rowArr = $rows[$r]
        for ($c = 0; $c -lt $headers.Count; $c++) {
            $cell = $tbl.Cell($r + 2, $c + 1)
            if ($r % 2 -eq 1) { $cell.Shading.BackgroundPatternColor = 0xFAF6F2 }
            $val = if ($c -lt $rowArr.Count) { [string]$rowArr[$c] } else { "" }
            $cell.Range.Text = $val
            $cell.Range.Font.Bold = $false
            $cell.Range.Font.Color = 0x000000
            if ($colWidths -and $c -lt $colWidths.Count) { $cell.Width = $colWidths[$c] }
        }
    }

    $pAfter = $doc.Paragraphs.Add()
    $pAfter.Range.Text = ""
    $pAfter.Range.ParagraphFormat.SpaceAfter = 4
    $pAfter.Range.InsertParagraphAfter()
}

function Add-CodeBlock($doc, [string]$code) {
    $rng = $doc.Bookmarks.Item("\EndOfDoc").Range
    $tbl = $doc.Tables.Add($rng, 1, 1)
    $tbl.Borders.Enable = 1
    $tbl.Borders.OutsideColor = 0xD5CFC8
    $cell = $tbl.Cell(1, 1)
    $cell.Width = 480
    $cell.Shading.BackgroundPatternColor = 0xF7F5F3
    $cell.TopPadding = 6
    $cell.BottomPadding = 6
    $cell.LeftPadding = 8
    $cell.RightPadding = 8
    $cell.Range.Text = $code.TrimEnd()
    $cell.Range.Font.Name = "Consolas"
    $cell.Range.Font.Size = 9.5
    $cell.Range.Font.Color = 0x202020
    $cell.Range.ParagraphFormat.LineSpacingRule = 0
    $cell.Range.ParagraphFormat.SpaceAfter = 0
    $cell.Range.ParagraphFormat.Alignment = 0

    $pAfter = $doc.Paragraphs.Add()
    $pAfter.Range.Text = ""
    $pAfter.Range.ParagraphFormat.SpaceAfter = 4
    $pAfter.Range.InsertParagraphAfter()
}

function Add-ImageWithCaption($doc, [string]$imgPath, [string]$caption, [float]$maxWidth = 465) {
    if (-not (Test-Path $imgPath)) { throw "Image not found: $imgPath" }
    $pImg = $doc.Paragraphs.Add()
    $pImg.Range.ParagraphFormat.Alignment = 1 # center
    $pImg.Range.ParagraphFormat.KeepWithNext = $true
    $pImg.Range.ParagraphFormat.SpaceBefore = 6
    $pImg.Range.ParagraphFormat.SpaceAfter = 3
    $shape = $pImg.Range.InlineShapes.AddPicture($imgPath)
    $shape.LockAspectRatio = -1
    if ($shape.Width -gt $maxWidth) { $shape.Width = $maxWidth }
    $pImg.Range.InsertParagraphAfter()

    $pCap = $doc.Paragraphs.Add()
    $pCap.Style = $doc.Styles.Item(-1)
    $pCap.Range.Text = $caption
    $pCap.Range.Font.Italic = $true
    $pCap.Range.Font.Size = 11.5
    $pCap.Range.ParagraphFormat.Alignment = 1
    $pCap.Range.ParagraphFormat.SpaceAfter = 8
    $pCap.Range.InsertParagraphAfter()
}

function Add-ScreenshotPlaceholder($doc, [string]$title, [string]$instruction) {
    $rng = $doc.Bookmarks.Item("\EndOfDoc").Range
    $tbl = $doc.Tables.Add($rng, 1, 1)
    $tbl.Borders.Enable = 1
    $tbl.Borders.OutsideColor = 0x8090A0
    $cell = $tbl.Cell(1, 1)
    $cell.Width = 480
    $cell.Shading.BackgroundPatternColor = 0xFFF9EC
    $cell.TopPadding = 8
    $cell.BottomPadding = 8
    $cell.LeftPadding = 10
    $cell.RightPadding = 10
    $cell.Range.Text = "$title`n$instruction"
    $cell.Range.Font.Name = "Times New Roman"
    $cell.Range.Font.Size = 11
    $cell.Range.Font.Italic = $true
    $cell.Range.Font.Color = 0x404040
    $cell.Range.ParagraphFormat.LineSpacingRule = 0
    $cell.Range.ParagraphFormat.Alignment = 1

    $pAfter = $doc.Paragraphs.Add()
    $pAfter.Range.Text = ""
    $pAfter.Range.ParagraphFormat.SpaceAfter = 6
    $pAfter.Range.InsertParagraphAfter()
}

function Save-CleanDoc($doc, [string]$path) {
    $dir = [System.IO.Path]::GetDirectoryName($path)
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    $doc.SaveAs([ref]$path, [ref]16) # wdFormatDocumentDefault (.docx)
    $doc.Close($false)
}
