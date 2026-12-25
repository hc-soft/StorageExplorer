# Storage Explorer

A Windows desktop application (C#, WinForms, .NET 6) to browse and manage files in Azure Blob Storage.

I used this tool to replace Azure Storage Explorer specially for search features and opening LZ4 files...

## Features

- Several connections at once: connection string, shared key or SAS URL, with a read-only option
- Upload and download, including drag and drop with Windows Explorer
- Copy, rename, delete, create folders
- Search with filters, and a virtual list for containers with many files
- Blob versions: list and restore
- Create SAS URLs
- Open LZ4-compressed files directly
- Import and export of connections
- Azure Queue support (first part)

Connections are stored in the user settings, encrypted with Windows DPAPI. The machine scope is used, so other accounts on the same computer could decrypt them.

## Build

Windows and the .NET SDK (6 or later) are required.

```
dotnet build StorageExplorer.sln
dotnet run --project StorageExpolorerUI
```

| Folder | Content |
| --- | --- |
| `StorageExpolorerUI` | WinForms application |
| `StorageExplorerBusinessLayer` | Connections, containers, files, SAS |
| `Updater` | Small program that replaces the application with a new version |
| `Setup` | Inno Setup script |

## Configuration

No credential is stored in this repository.

- **Connections**: create them in the application. `Connections.json` is only an empty example.
- **Automatic update** is off by default. To use it, set `STORAGEEXPLORER_UPDATE_URL` to the SAS URL of a container with `StorageExplorer_<version>.zip`, and put the published `Updater` in `updater.zip` next to the application.
- **Azure sign-in** (database screen, experimental): set your own client ID in `AzureHelper.cs`, and the connection string of the database in `STORAGEEXPLORER_DATABASE`.

## Project status

Written in 2021 and 2022, published as is. Some dependencies are old: update them before relying on the application.

## License

[Apache 2.0](LICENSE)
