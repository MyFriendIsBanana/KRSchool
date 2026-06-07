$connString = "Server=Toshik\SQLEXPRESS;Database=SchoolDB_v2;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True"
$conn = New-Object System.Data.SqlClient.SqlConnection($connString)
$conn.Open()

function Exec-SQL($sql, $params = @{}) {
    $cmd = New-Object System.Data.SqlClient.SqlCommand($sql, $conn)
    foreach ($p in $params.Keys) {
        $cmd.Parameters.AddWithValue($p, $params[$p]) | Out-Null
    }
    $cmd.ExecuteNonQuery() | Out-Null
}

function Get-Hash($pwd) {
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($pwd)
    $sha256 = [System.Security.Cryptography.SHA256]::Create()
    $hash = $sha256.ComputeHash($bytes)
    return [System.BitConverter]::ToString($hash).Replace("-", "").ToLower()
}

Write-Host "Cleaning up tables..."
Exec-SQL "DELETE FROM StudentAchievements; DELETE FROM Achievements; DELETE FROM StudentTestResults; DELETE FROM TestOptions; DELETE FROM TestQuestions; DELETE FROM Tests; DELETE FROM ChatMessages; DELETE FROM StudentClubs; DELETE FROM Clubs; DELETE FROM Attendance; DELETE FROM Grades; DELETE FROM Schedule; DELETE FROM TeacherSubjects; DELETE FROM Subjects; DELETE FROM Students; DELETE FROM Classes; DELETE FROM Teachers; DELETE FROM Users; DELETE FROM Roles;"

Write-Host "Inserting Roles..."
Exec-SQL "INSERT INTO Roles (RoleName) VALUES (CAST(0x100434043C0456043D045604410442044004300442043E044004 AS NVARCHAR(MAX))), (CAST(0x120447043804420435043B044C04 AS NVARCHAR(MAX))), (CAST(0x2304470435043D044C04 AS NVARCHAR(MAX))), (CAST(0x1104300442044C043A043804 AS NVARCHAR(MAX)));"

Write-Host "Inserting Users..."
$adminHash = Get-Hash "12345"
Exec-SQL "INSERT INTO Users (Username, PasswordHash, RoleID) VALUES ('superadmin', @hash, 1)" @{hash=$adminHash}
Exec-SQL "INSERT INTO Users (Username, PasswordHash, RoleID) VALUES ('admin', @hash, 1)" @{hash=$adminHash}
Exec-SQL "INSERT INTO Users (Username, PasswordHash, RoleID) VALUES ('teacher1', @hash, 2)" @{hash=$adminHash}

Write-Host "Inserting Teachers..."
Exec-SQL "INSERT INTO Teachers (UserID, FirstName, LastName) VALUES (1, CAST(0x13043E043B043E0432043D0438043904 AS NVARCHAR(MAX)), CAST(0x100434043C0456043D045604410442044004300442043E044004 AS NVARCHAR(MAX))), (3, CAST(0x1604320430043D04 AS NVARCHAR(MAX)), CAST(0x1F0435044204400435043D043A043E04 AS NVARCHAR(MAX)));"

Write-Host "Inserting Subjects..."
Exec-SQL "INSERT INTO Subjects (SubjectName) VALUES (CAST(0x1C043004420435043C043004420438043A043004 AS NVARCHAR(MAX))), (CAST(0x24045604370438043A043004 AS NVARCHAR(MAX))), (CAST(0x16043D0444043E0440043C043004420438043A043004 AS NVARCHAR(MAX)));"

$conn.Close()
Write-Host "Done!"
