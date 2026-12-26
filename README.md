# ContractAnalyzer

CT001 fails the build when a public method in an `Implementation` directory
has no matching partial declaration in a `Contracts` directory. Roslyn matches
the signatures. Private helpers are allowed. The first release checks ordinary
methods only. Properties, constructors and new types are outside its scope.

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

## Verify the published package

With the .NET 10 SDK, the first build should pass. The second should report CT001 on Delete.

```sh
dotnet build tests/Consumer
dotnet build tests/Consumer --no-restore -p:BreakContract=true
```

## Publish

Push a tag such as `v0.1.0`. The workflow packs the tag version, checks both
builds, and stores the package in a GitHub Release. Sleet rebuilds the public
feed from all published release packages on each deployment. Keep older
release assets available to preserve earlier package versions.
