# CLAUDE.md - Hive.NET Development Guide

## Project Overview

Hive.NET is a .NET library for interacting with the Hive blockchain. It provides APIs for:
- Communicating with hived nodes (blockchain operations)
- Communicating with cli_wallet instances (wallet operations)
- Creating, signing, and broadcasting transactions
- Querying blockchain data

Available in three formats: C#.NET (netstandard2.0), VB.NET (.NET Framework 4.8), and COM library.

## Tech Stack

- **Languages:** C# (netstandard2.0), VB.NET (.NET Framework 4.8)
- **Build System:** MSBuild / Visual Studio
- **Dependencies:**
  - `Newtonsoft.Json.dll` (v6.0+) - JSON serialization
  - `Cryptography.ECDSA.dll` (v1.1.3+) - SECP256K1 signing, SHA256, RIPEMD160

All dependencies are pre-built and bundled in `Libraries/` (no NuGet restore needed).

## Directory Structure

```
hive-net/
├── HiveAPI.CS/           # C# implementation
│   ├── CHiveAPI.cs       # Base JSON-RPC communication
│   ├── CHived.cs         # Hived blockchain API
│   ├── CHiveWallet.cs    # CLI wallet API
│   ├── COperations.cs    # Transaction operation types
│   ├── CSerializer.cs    # Binary serialization
│   └── CBase58.cs        # Base58/WIF encoding
├── HiveAPI.VB/           # VB.NET parallel implementation (same structure)
├── Libraries/            # Pre-built dependency DLLs
├── HiveAPI.sln           # Visual Studio solution
└── README.md
```

## Development Commands

Build using Visual Studio or MSBuild:

```bash
# Build entire solution
msbuild HiveAPI.sln /p:Configuration=Release /p:Platform="Any CPU"

# Build C# only
msbuild HiveAPI.CS/HiveAPI.CS.csproj /p:Configuration=Release

# Build VB.NET only
msbuild HiveAPI.VB/HiveAPI.VB.vbproj /p:Configuration=Release
```

No test suite or linting configured.

## Key Files

| File | Purpose |
|------|---------|
| `HiveAPI.sln` | Visual Studio solution file |
| `HiveAPI.CS/CHived.cs` | Main blockchain API (transaction creation, signing, broadcasting) |
| `HiveAPI.CS/CHiveWallet.cs` | Wallet operations (40+ methods) |
| `HiveAPI.CS/COperations.cs` | 50+ blockchain operation types |
| `HiveAPI.CS/CSerializer.cs` | Binary transaction serialization |
| `Libraries/*.dll` | Pre-built dependencies |

## Coding Conventions

**Naming:**
- Classes: PascalCase with `C` prefix (`CHiveAPI`, `CSerializer`)
- Variables: Hungarian notation (`m_oHttpClient`, `strURL`, `arrParams`)
- Parameters: Type prefix + camelCase (`strMethod`, `oHttpClient`)

**Code Organization:**
```csharp
#region Constants
#region Variables
#region Constructors
#region Private Methods
#region Protected Methods
#region Public Methods
```

**Patterns:**
- JSON-RPC 2.0 for all API communication
- Custom binary serialization for blockchain transactions
- `OptionalField` attribute for nullable transaction fields
- Assets serialized as STEEM/SBD internally (Hive blockchain compatibility)

**Key Constants:**
- Chain ID: `beeab0de00000000000000000000000000000000000000000000000000000000`
- Default wallet endpoint: `127.0.0.1:8091`
- Transaction expiration: 30 seconds

## CI/CD Notes

No CI/CD pipeline configured. Build and test manually with Visual Studio.

## License

MIT License (2020-2021 Arcange)
