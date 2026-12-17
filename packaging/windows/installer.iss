#ifndef AppVersion
  #error AppVersion must be supplied with /DAppVersion
#endif

[Setup]
AppId={{52F714B6-2DC7-48EF-96A7-6E2AE4A6B203}
AppName=Large Files Finder
AppVersion={#AppVersion}
DefaultDirName={autopf}\Large Files Finder
DefaultGroupName=Large Files Finder
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\..\artifacts
OutputBaseFilename=LargeFilesFinder-Setup-win-x64
Compression=lzma2
SolidCompression=yes

[Files]
Source: "..\..\publish\win-x64\LargeFilesFinder.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Large Files Finder"; Filename: "{app}\LargeFilesFinder.exe"
