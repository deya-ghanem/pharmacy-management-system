# Dependencies and Environment

| Item | Verified value | Source |
|---|---|---|
| Project SDK | Microsoft.NET.Sdk | Supplied `.csproj` |
| Output type | WinExe | Supplied `.csproj` |
| Target | `net11.0-windows` | Supplied `.csproj` |
| UI | WPF | `UseWPF=true` |
| Nullable | Enabled | Supplied `.csproj` |
| Implicit usings | Enabled | Supplied `.csproj` |
| NuGet package | `Microsoft.Data.Sqlite` 11.0.0 | Supplied `.csproj` |
| Installed SDKs | 9.0.321 and 11.0.100 | `dotnet --list-sdks` output |

The .NET 11 SDK and Windows Desktop runtime 11.0.0 are installed and match the project's target framework. The exact Windows build and Visual Studio version were not recorded.

The runtime inventory reported:
- `Microsoft.NETCore.App`: 6.0.16; 8.0.17, 8.0.19, 8.0.21, 8.0.34; 9.0.7, 9.0.23; 10.0.1, 10.0.5, 10.0.7, 10.0.8, 10.0.10, 10.0.15; 11.0.0.
- `Microsoft.WindowsDesktop.App`: 8.0.17, 8.0.19, 8.0.34; 9.0.7, 9.0.23; 10.0.1, 10.0.5, 10.0.7, 10.0.8, 10.0.10, 10.0.15; 11.0.0.
- `Microsoft.AspNetCore.App`: 8.0.34; 9.0.23; 10.0.15; 11.0.0.

Database: SQLite file at `%LOCALAPPDATA%\\PharmacyManagementSystem\\pharmacy.db`. The application initializes the database and creates its tables.
