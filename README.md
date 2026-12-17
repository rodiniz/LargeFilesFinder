# Large Files Finder

## Desktop packages

Download the latest packages from the repository's [Releases](../../releases) page:

- A self-contained Windows x64 executable and an Inno Setup installer.
- A self-contained Ubuntu 24.04 x64 `.deb` installer and portable `.tar.gz` archive.

The packages do not require a separate .NET runtime installation. To install the Ubuntu package and its system dependencies, run `sudo apt install ./LargeFilesFinder-linux-x64.deb`. The portable Linux archive requires those system dependencies to be installed separately. The Windows installer installs for the current user and is unsigned, so security warnings may apply.

The **Build desktop packages** GitHub Actions workflow runs manually or when a `v*` tag is pushed. Builds from a `v*` tag use the tag version without the leading `v` (for example, `v1.2.3` becomes `1.2.3`) and publish their packages to a GitHub Release. Manual builds from a branch use the workflow's version input, which defaults to `1.0.0`, and provide workflow artifacts only. Manual builds from other tags use the tag name as the version and provide workflow artifacts only.
