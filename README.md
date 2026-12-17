# Large Files Finder

## Desktop packages

The **Build desktop packages** GitHub Actions workflow runs manually or when a `v*` tag is pushed. Download its workflow artifacts to obtain:

- A self-contained Windows x64 executable and an Inno Setup installer.
- A self-contained Ubuntu 24.04 x64 `.deb` installer, with system dependencies installed by the package manager.

The packages do not require a separate .NET runtime installation. To install the Ubuntu package, run `sudo apt install ./LargeFilesFinder-linux-x64.deb`. The Windows installer installs for the current user and is unsigned, so security warnings may apply.

Tag builds use the tag version without the leading `v` (for example, `v1.2.3` becomes `1.2.3`). Manual builds from a branch use the workflow's version input, which defaults to `1.0.0`; manual builds from a tag use the tag version. Tag pushes start the workflow but do not automatically create a GitHub Release or attach assets to one.
