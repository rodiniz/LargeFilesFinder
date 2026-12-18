# Large Files Finder

**Find the files taking up space. Reclaim your disk, one folder at a time.**

Large Files Finder is a lightweight desktop utility for finding oversized files without digging through folders by hand. Choose a folder, set a minimum file size, and get a largest-first list with each file's location and last-modified date. Select what you no longer need and confirm before deleting.

## What you can do

- Scan a folder and its subfolders recursively.
- Find files at least 100 MB, 500 MB, or 1,000 MB in size.
- See file name, location, size, and last-modified date, with the largest files first.
- Track scan progress or cancel a scan in progress.
- Select individual files or select all, then review the selection before confirming deletion.
- Skip inaccessible files and avoid following directory links during a scan.

> **Before deleting:** Files are deleted directly, not moved to the Recycle Bin or Trash. Double-check your selection before confirming.

## Download

Get the latest release from [GitHub Releases](../../releases/latest).

| Platform | Downloads | Notes |
| --- | --- | --- |
| Windows x64 | `LargeFilesFinder.exe` or `LargeFilesFinder-Setup-win-x64.exe` | The installer installs for the current user. The executable is currently unsigned, so Windows security warnings may appear. |
| Ubuntu 24.04 x64 | `LargeFilesFinder-linux-x64.deb` or `LargeFilesFinder-linux-x64.tar.gz` | Install the `.deb` with `sudo apt install ./LargeFilesFinder-linux-x64.deb`. The portable archive requires the listed system dependencies to be installed separately. |

All published packages are self-contained and do not require a separate .NET runtime installation. The Ubuntu `.deb` declares its system dependencies so `apt` can install them along with the app.


## Use the app

1. Open Large Files Finder and browse to the folder you want to inspect.
2. Choose a minimum file size and select **Scan files**.
3. Review the results, which are sorted from largest to smallest.
4. Select the files you want to remove and choose **Delete selected files**.
5. Confirm the deletion when prompted.

The scanner skips files it cannot access and skips directory links. Cancelling a scan stops the current search; results are shown after a scan completes.

## Build from source

The app is built with .NET 10 and Avalonia. To run it from a development environment with the .NET 10 SDK installed:

```bash
dotnet run --project LargeFilesFinder.csproj
```

The release workflow builds self-contained packages for Windows x64 and Ubuntu 24.04 x64. Windows installer creation also uses Inno Setup 6.

## Releases

The **Build desktop packages** GitHub Actions workflow runs manually or when a `v*` tag is pushed. A tag such as `v1.2.3` produces version `1.2.3` and publishes the packages to a GitHub Release. Manual runs from a branch use the version input (default `1.0.0`) and provide workflow artifacts.
