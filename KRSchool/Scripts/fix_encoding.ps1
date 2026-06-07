param([string]$path)
$text = [System.IO.File]::ReadAllText($path)
if ($text -match 'Р') {
    $bytes = [System.Text.Encoding]::GetEncoding(1251).GetBytes($text)
    try {
        $fixedText = [System.Text.Encoding]::UTF8.GetString($bytes)
        if ($fixedText -match '[А-Яа-яЄєІіЇїҐґ]') {
            [System.IO.File]::WriteAllText($path, $fixedText, [System.Text.Encoding]::UTF8)
            Write-Host "Fixed: $path"
        }
    } catch {
        Write-Host "Failed to decode: $path"
    }
}
