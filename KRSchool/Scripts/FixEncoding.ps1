$connString = "Server=Toshik\SQLEXPRESS;Database=SchoolDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True"
$tables = @("Students", "Teachers", "Parents")

foreach ($table in $tables) {
    Write-Host "Fixing $table..."
    $idCol = if ($table -eq "Students") { "StudentID" } elseif ($table -eq "Teachers") { "TeacherID" } else { "ParentId" }
    
    $query = "SELECT $idCol, FirstName, LastName FROM $table"
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($query, $connString)
    $dt = New-Object System.Data.DataTable
    $adapter.Fill($dt) | Out-Null

    foreach ($row in $dt.Rows) {
        $id = $row[$idCol]
        $fn = $row["FirstName"]
        $ln = $row["LastName"]

        function Fix-Mojibake($str) {
            if ([string]::IsNullOrEmpty($str)) { return $str }
            try {
                # Try to interpret the chars as bytes and decode as UTF8
                $bytes = [System.Text.Encoding]::GetEncoding("Windows-1251").GetBytes($str)
                $fixed = [System.Text.Encoding]::UTF8.GetString($bytes)
                if ($fixed -match "[\u0400-\u04FF]") { return $fixed }
            } catch {}
            return $str
        }

        $newFn = Fix-Mojibake $fn
        $newLn = Fix-Mojibake $ln

        if ($newFn -ne $fn -or $newLn -ne $ln) {
            $updateCmd = "UPDATE $table SET FirstName = @fn, LastName = @ln WHERE $idCol = @id"
            $conn = New-Object System.Data.SqlClient.SqlConnection($connString)
            $conn.Open()
            $cmd = New-Object System.Data.SqlClient.SqlCommand($updateCmd, $conn)
            $cmd.Parameters.AddWithValue("@fn", $newFn) | Out-Null
            $cmd.Parameters.AddWithValue("@ln", $newLn) | Out-Null
            $cmd.Parameters.AddWithValue("@id", $id) | Out-Null
            $cmd.ExecuteNonQuery() | Out-Null
            $conn.Close()
            Write-Host "  Fixed ID $($id): $newLn"
        }
    }
}
Write-Host "Done!"
