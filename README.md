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
- CT005 rejects primary constructors on publicly accessible types in
  `Implementation`. The type and every containing type must be public.
  Primary constructors in non-public types, in public nested types inside
  non-public types, and in `Contracts` are allowed.
- CT006 requires every public event in `Implementation` to have a matching
  partial declaration in `Contracts`.
- CT007 rejects base lists on public classes, structs, records and interfaces
  in `Implementation` when all containing types are public. This includes
  record structs. Declare class bases and implemented or inherited interfaces
  in `Contracts`; an identical base list there does not suppress CT007.

Private helpers are allowed. Members and types declared only in `Contracts` do
not require an implementation. Public fields are outside the current scope.
CT007 does not restrict member types, generic `where` constraints, explicit
interface member implementations, or base constructor initializers. Non-public
types and public nested types inside non-public types are allowed.
Use C# 14 or later to compile all supported syntax, including partial
constructors and events.

## Upgrade to 0.3.0

Version `0.3.0` adds two rules that can break existing builds. To fix CT006,
declare public events as partial events in `Contracts` and implement their
`add` and `remove` accessors in `Implementation`. To fix CT007, move base
lists on publicly accessible types to `Contracts`.

CT005 now checks primary constructors only when the type and all its
containing types are public.

To try the new rules with the .NET 10 SDK, run these builds from the
repository root.

```sh
dotnet build tests/Consumer
dotnet build tests/Consumer -p:ContractScenario=CT006FieldLike
dotnet build tests/Consumer -p:ContractScenario=CT007
```

The first build should pass. The second should report CT006 on
`MissingFieldLike`. The third should report eight CT007 errors.
To use the local analyzer in your own project, copy
the analyzer `ProjectReference` from [Consumer.csproj](tests/Consumer/Consumer.csproj)
and adjust its path to your checkout.

## Install NuGet package 0.3.0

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
<PackageReference Include="AlexFrick.ContractAnalyzer" Version="0.3.0" PrivateAssets="all" />
```

See [the declaration](tests/Consumer/Contracts/Person.cs) and
[its implementation](tests/Consumer/Implementation/Person.cs).

## Verify the local analyzer

The Consumer project uses the analyzer project from this repository by default.
Run the verification script from the repository root with the .NET 10 SDK.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/verify-contracts.ps1
```

The script checks CT001–CT007 against the local analyzer. It then verifies
that the published package accepts the valid Consumer and reports CT001 on
`Delete`.

## Verify the published package

Set `UsePublishedPackage=true` to make Consumer use the feed package instead of
the local analyzer project. The default package version is `0.3.0`. Override it
with `AnalyzerVersion` when needed. The second build is expected to fail with
CT001 on `Delete`.

```sh
dotnet build tests/Consumer -p:UsePublishedPackage=true
dotnet build tests/Consumer --no-restore -p:UsePublishedPackage=true -p:BreakContract=true
```

## Publish

After merging the release changes, tag a commit on `main` and push the tag
(for example, `v0.3.0`). The workflow stops before packaging if the tagged
commit is outside the history of `origin/main`. After a squash or rebase
merge, tag the resulting commit on `main`.

The workflow packs the tag version, checks both builds, and stores the
package in a GitHub Release. Sleet rebuilds the public
feed from all published release packages on each deployment. Keep older
release assets available to preserve earlier package versions.
