# ContractAnalyzer

The analyzer checks the public contract between `Contracts` and `Implementation`.
It looks for these directories below the project root. If both names occur
in a path, the directory closest to the file determines its role. For linked
files outside the project, the analyzer uses the physical source path.
For all supported partial members, Roslyn matches the signatures.

- CT001 requires every public method in `Implementation` to have a matching
  partial declaration in `Contracts`.
- CT002 requires every public property and indexer in `Implementation` to have a
  matching partial declaration in `Contracts`.
- CT003 requires every explicitly declared public instance constructor in
  `Implementation` to have a matching partial declaration in `Contracts`.
- CT004 requires public classes, structs, interfaces and records in
  `Implementation` to have a matching partial declaration in `Contracts`.
  Public enums and delegates belong only in `Contracts`. Non-public enums
  and delegates are allowed in `Implementation`.
- CT005 rejects primary constructors in `Implementation`, including on
  non-public types. Primary constructors in `Contracts` are allowed.

Private helpers are allowed. Members and types declared only in `Contracts` do
not require an implementation. Public fields and events are outside the current
scope. Use C# 14 or later to compile all supported syntax, including partial
constructors.

## Install

Add the feed to the application's `NuGet.Config`. Keep nuget.org for other packages.

```xml
<configuration>
  <packageSources>
    <clear />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
    <add key="contracts" value="https://alexfrick-dev.github.io/contract-analyzer/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="contracts"><package pattern="AlexFrick.ContractAnalyzer" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
```

In the consuming project, add this item inside an `ItemGroup`.

```xml
<PackageReference Include="AlexFrick.ContractAnalyzer" Version="0.1.0" PrivateAssets="all" />
```

See [the declaration](tests/Consumer/Contracts/Person.cs) and
[its implementation](tests/Consumer/Implementation/Person.cs).

## Verify the local analyzer

The Consumer project uses the analyzer project from this repository by default.
With the .NET 10 SDK, run the full local and published-package verification from
the repository root:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/verify-contracts.ps1
```

The script builds the valid Consumer and checks scenarios for CT001–CT005,
including the case where a public primary constructor without a contract
reports both CT004 and CT005.

## Verify the published package

Set `UsePublishedPackage=true` to make Consumer use the feed package instead of
the local analyzer project. The default package version is `0.1.0`; override it
with `AnalyzerVersion` when needed. The second build is expected to fail with
CT001 on `Delete`.

```sh
dotnet build tests/Consumer -p:UsePublishedPackage=true
dotnet build tests/Consumer --no-restore -p:UsePublishedPackage=true -p:BreakContract=true
```

## Publish

Push a tag such as `v0.1.0`. The workflow packs the tag version, checks both
builds, and stores the package in a GitHub Release. Sleet rebuilds the public
feed from all published release packages on each deployment. Keep older
release assets available to preserve earlier package versions.
