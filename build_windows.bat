@echo off
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (echo Install .NET Framework 4.8 & pause & exit /b 1)
"%CSC%" /nologo /target:library /out:app\Agency.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Data.dll /r:System.Core.dll /r:app\Mono.Data.Sqlite.dll /r:System.IO.Compression.dll src\Core.cs src\Catalog.cs src\Reports.cs src\Support.cs
if errorlevel 1 exit /b 1
for %%M in (References Operations Reports Settings Help) do (
 "%CSC%" /nologo /target:library /out:app\Agency.%%M.dll /r:app\Agency.Core.dll /r:System.Windows.Forms.dll src\Agency.%%M.cs
 if errorlevel 1 exit /b 1
)
"%CSC%" /nologo /target:winexe /platform:x64 /out:app\Agency.exe /r:app\Agency.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Data.dll /r:System.Core.dll src\Program.cs
pause
