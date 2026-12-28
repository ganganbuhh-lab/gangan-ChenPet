param(
    [switch]$Test,
    [switch]$Release
)

# Use the compiler shipped with the 64-bit .NET Framework, including on PowerShell 7.
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    $compiler = Join-Path $framework 'csc.exe'
    if (!(Test-Path -LiteralPath $compiler)) { throw 'The 64-bit .NET Framework 4.8 compiler is required.' }
    $common = @('/nologo', '/optimize+', '/platform:anycpu', '/codepage:65001',
        "/lib:$framework\WPF", '/r:WindowsBase.dll', '/r:PresentationCore.dll',
        '/r:PresentationFramework.dll', '/r:System.Xaml.dll', '/r:System.Drawing.dll',
        '/r:System.Windows.Forms.dll')

    $null = New-Item -ItemType Directory -Path dist -Force
    & $compiler @common /target:winexe /win32icon:assets\Chen.ico /out:dist\ChenPet.exe 'src\*.cs'
    if ($LASTEXITCODE) { throw 'Desktop build failed.' }
    $app = Get-Item -LiteralPath 'dist\ChenPet.exe'
    $version = $app.VersionInfo.ProductVersion
    if ($version -notmatch '^v\d+\.\d+\.\d+$') { throw 'Check VersionInfo in src\App.cs.' }
    Write-Host "Built $($app.Name) $version ($($app.Length) bytes)"

    if ($Test -or $Release) {
        $null = New-Item -ItemType Directory -Path obj -Force
    }
    if ($Test -or $Release) {
        & $compiler @common /define:CHEN_TEST /target:exe /main:Checks /out:obj\Checks.exe 'src\*.cs' 'tests\*.cs'
        if ($LASTEXITCODE) { throw 'Test compilation failed.' }
        & .\obj\Checks.exe
        if ($LASTEXITCODE) { throw 'Tests failed.' }
    }
    if ($Release) {
        $folder = "dist\$version"
        if (Test-Path -LiteralPath $folder) { throw "Already packaged $folder. Archive it before rebuilding." }
        $null = New-Item -ItemType Directory -Path $folder
        $bundle = "$folder\ChenPet-$version-Windows.zip"
        Compress-Archive -LiteralPath $app.FullName,'docs\INSTALL.md' -DestinationPath $bundle
        Get-FileHash -LiteralPath $bundle -Algorithm SHA256 |
            ForEach-Object { '{0}  {1}' -f $_.Hash, (Split-Path -Leaf $_.Path) } |
            Set-Content -LiteralPath "$folder\SHA256SUMS.txt" -Encoding ASCII
        Write-Host "Release assets in $folder"
    }
}
finally {
    Pop-Location
}
