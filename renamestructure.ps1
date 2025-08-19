# Ensure script stops on error
$ErrorActionPreference = "Stop"

# Define old and new names
$oldName = "SurescriptsIntegration"
$newName = "Surescript"

Write-Host "Renaming folders..."
Get-ChildItem -Path . -Directory -Recurse | ForEach-Object {
    if ($_.Name -like "$oldName*") {
        $newFolderName = $_.Name -replace $oldName, $newName
        $newPath = Join-Path $_.Parent.FullName $newFolderName
        Rename-Item -Path $_.FullName -NewName $newFolderName
        Write-Host "Renamed folder: $($_.FullName) -> $newPath"
    }
}

Write-Host "Renaming .csproj files..."
Get-ChildItem -Recurse -Filter "$oldName*.csproj" | ForEach-Object {
    $newFileName = $_.Name -replace $oldName, $newName
    $newPath = Join-Path $_.DirectoryName $newFileName
    Rename-Item $_.FullName $newFileName
    Write-Host "Renamed file: $($_.Name) -> $newFileName"
}

Write-Host "Updating file contents (namespaces, assembly names, references)..."
Get-ChildItem -Recurse -Include *.cs,*.csproj,*.sln | ForEach-Object {
    (Get-Content $_.FullName) -replace $oldName, $newName | Set-Content $_.FullName
}

Write-Host "Renaming solution file..."
Get-ChildItem -Filter "$oldName.sln" | ForEach-Object {
    $newSlnName = $_.Name -replace $oldName, $newName
    Rename-Item $_.FullName $newSlnName
    Write-Host "Solution renamed to: $newSlnName"
}

Write-Host "Rename complete!"
