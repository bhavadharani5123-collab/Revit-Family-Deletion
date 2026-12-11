; Family Deletion Revit Add-in Inno Setup Script
; This installer copies files to %USERPROFILE%\AppData\Roaming\Autodesk\Revit\Addins\2024, 2025, 2026, 2027 (no admin required)
; Includes domain check for "JSE" (case insensitive)
; Installs all files to Family_Deletion subfolder for Revit versions and copies the .addin files

#define BuildType "Release"

[Setup]
AppName=Family_Deletion_AddIn
AppVersion=1.0
DefaultDirName={userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=.
OutputBaseFilename=Family_Deletion_Installer
Compression=lzma
SolidCompression=yes
CreateUninstallRegKey=no
UpdateUninstallLogAppName=no

[Code]
function InitializeSetup(): Boolean;
var
  DomainName: String;
begin
  Result := False;
  // Get the domain name from environment variable
  DomainName := UpperCase(GetEnv('USERDOMAIN'));
  // Check if domain contains "JSE" or "JSE24" (case insensitive)
  if (Pos('JSE', DomainName) > 0) or (Pos('JSE24', DomainName) > 0) then
  begin
    Result := True;
  end
  else
  begin
    MsgBox('Installation Error: This add-in can only be installed on authorized domain computers (JSE). Please contact admin@jseeng.in for assistance.', mbError, MB_OK);
    Result := False;
  end;
end;

[Files]
; === REVIT 2024 FILES ===
; Main DLL for Revit 2024
Source: "Family_Deletion\bin\{#BuildType}.R24\Family_Deletion.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion

; Dependency DLLs for Revit 2024
Source: "Family_Deletion\bin\{#BuildType}.R24\CommunityToolkit.Mvvm.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\JetBrains.Annotations.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\Microsoft.Bcl.AsyncInterfaces.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\Nice3point.Revit.Extensions.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\Nice3point.Revit.Toolkit.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\System.Buffers.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\System.ComponentModel.Annotations.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\System.Memory.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\System.Numerics.Vectors.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\System.Runtime.CompilerServices.Unsafe.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R24\System.Threading.Tasks.Extensions.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024\Family_Deletion"; Flags: ignoreversion

; === REVIT 2025 FILES ===
; Main DLL and config files for Revit 2025
Source: "Family_Deletion\bin\{#BuildType}.R25\Family_Deletion.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R25\Family_Deletion.deps.json"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R25\Family_Deletion.runtimeconfig.json"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025\Family_Deletion"; Flags: ignoreversion

; Dependency DLLs for Revit 2025
Source: "Family_Deletion\bin\{#BuildType}.R25\CommunityToolkit.Mvvm.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R25\JetBrains.Annotations.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R25\Nice3point.Revit.Extensions.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R25\Nice3point.Revit.Toolkit.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025\Family_Deletion"; Flags: ignoreversion

; === REVIT 2026 FILES ===
; Main DLL and config files for Revit 2026
Source: "Family_Deletion\bin\{#BuildType}.R26\Family_Deletion.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R26\Family_Deletion.deps.json"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R26\Family_Deletion.runtimeconfig.json"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026\Family_Deletion"; Flags: ignoreversion

; Dependency DLLs for Revit 2026
Source: "Family_Deletion\bin\{#BuildType}.R26\CommunityToolkit.Mvvm.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R26\JetBrains.Annotations.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R26\Nice3point.Revit.Extensions.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R26\Nice3point.Revit.Toolkit.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026\Family_Deletion"; Flags: ignoreversion

; === REVIT 2027 FILES ===
; Main DLL and config files for Revit 2027
Source: "Family_Deletion\bin\{#BuildType}.R27\Family_Deletion.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R27\Family_Deletion.deps.json"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R27\Family_Deletion.runtimeconfig.json"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027\Family_Deletion"; Flags: ignoreversion

; Dependency DLLs for Revit 2027
Source: "Family_Deletion\bin\{#BuildType}.R27\CommunityToolkit.Mvvm.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R27\JetBrains.Annotations.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R27\Nice3point.Revit.Extensions.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027\Family_Deletion"; Flags: ignoreversion
Source: "Family_Deletion\bin\{#BuildType}.R27\Nice3point.Revit.Toolkit.dll"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027\Family_Deletion"; Flags: ignoreversion

; === .ADDIN FILES ===
; The .addin files for all versions
Source: "Family_Deletion\Family_Deletion.addin"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2024"; Flags: ignoreversion
Source: "Family_Deletion\Family_Deletion.addin"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2025"; Flags: ignoreversion
Source: "Family_Deletion\Family_Deletion.addin"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2026"; Flags: ignoreversion
Source: "Family_Deletion\Family_Deletion.addin"; DestDir: "{userappdata}\Autodesk\Revit\Addins\2027"; Flags: ignoreversion

[Icons]
; No Start Menu or Desktop icons

[Run]
; No post-install actions

[Code]
procedure CurStepChanged(CurStep: TSetupStep);
var
  guardFile: String;
  logFile: String;
begin
  if CurStep = ssPostInstall then
  begin
    guardFile := ExpandConstant('{tmp}\Family_Deletion_addin_updated.flag');
    logFile := ExpandConstant('{tmp}\Family_Deletion_installer.log');
    try
      SaveStringToFile(logFile, 'CurStepChanged invoked'#13#10, True);
    except
    end;
    if not FileExists(guardFile) then
    begin
      try
        SaveStringToFile(guardFile, 'done', False);
      except
      end;
    end;
  end;
end;
