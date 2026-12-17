# Large Files Finder

## Desktop packages

The **Build desktop packages** GitHub Actions workflow runs manually or when a `v*` tag is pushed. Download its workflow artifacts to obtain:

- A self-contained Windows x64 executable and an Inno Setup installer.
- Separate macOS Apple Silicon and Intel `.pkg` installers, which install the app in `/Applications`.
- A self-contained Ubuntu 24.04 x64 `.deb` installer, with system dependencies installed by the package manager.

The packages do not require a separate .NET runtime installation. To install the Ubuntu package, run `sudo apt install ./LargeFilesFinder-linux-x64.deb`. The Windows installer installs for the current user. The macOS and Windows packages are unsigned; macOS packages are not notarized, so platform security warnings or restrictions apply.

Set `APP_VERSION` in `.github/workflows/packages.yml` before building a new version. Tag pushes start the workflow but do not automatically create a GitHub Release or attach assets to one.
