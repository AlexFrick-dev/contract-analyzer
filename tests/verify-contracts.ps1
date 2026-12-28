param(
    [string]$AnalyzerVersion = '0.2.0'
)

$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$consumerProject = Join-Path $repoRoot 'tests\Consumer\Consumer.csproj'

function Invoke-ConsumerBuild {
    param([string[]]$BuildArguments)

    # Keep one line per error. The default MSBuild summary repeats diagnostics.
    $output = & dotnet @BuildArguments -tl:off -clp:ErrorsOnly 2>&1
    $exitCode = $LASTEXITCODE
    [pscustomobject]@{
        ExitCode = $exitCode
        Output = (($output | ForEach-Object { "$_" }) -join [Environment]::NewLine)
    }
}

function Assert-BuildPasses {
    param(
        [string]$Label,
        [pscustomobject]$Result
    )

    if ($Result.ExitCode -ne 0 -or $Result.Output -match '\bCT00[1-7]\b') {
        throw "${Label} failed.`n$($Result.Output)"
    }

    Write-Host "PASS ${Label}"
}

function Assert-Diagnostics {
    param(
        [string]$Label,
        [string[]]$ExpectedIds,
        [pscustomobject]$Result
    )

    $actualIds = @(
        [regex]::Matches($Result.Output, '(?im):\s*error(?:[ \t]+([^\s:]+))?[ \t]*:') |
            ForEach-Object { if ($_.Groups[1].Success) { $_.Groups[1].Value } else { '<no code>' } } |
            Sort-Object
    )
    $expected = @($ExpectedIds | Sort-Object)
    if ($Result.ExitCode -eq 0 -or ($actualIds -join ',') -ne ($expected -join ',')) {
        throw "${Label} expected diagnostics [$($expected -join ',')], got [$($actualIds -join ',')].`n$($Result.Output)"
    }

    Write-Host "PASS ${Label}: $($actualIds -join ',')"
}

$localBuild = Invoke-ConsumerBuild @(
    'build', $consumerProject, '--no-incremental', '--nologo', '-p:UsePublishedPackage=false'
)
Assert-BuildPasses 'local consumer baseline' $localBuild

$scenarios = @(
    @{ Name = 'CT001'; Expected = @('CT001') },
    @{ Name = 'CT002Property'; Expected = @('CT002') },
    @{ Name = 'CT002Indexer'; Expected = @('CT002') },
    @{ Name = 'CT003'; Expected = @('CT003') },
    @{ Name = 'CT004Class'; Expected = @('CT004') },
    @{ Name = 'CT004Struct'; Expected = @('CT004') },
    @{ Name = 'CT004Interface'; Expected = @('CT004') },
    @{ Name = 'CT004Record'; Expected = @('CT004') },
    @{ Name = 'CT004RecordStruct'; Expected = @('CT004', 'CT005') },
    @{ Name = 'CT004Enum'; Expected = @('CT004') },
    @{ Name = 'CT004Delegate'; Expected = @('CT004') },
    @{ Name = 'CT005'; Expected = @('CT005', 'CT005', 'CT005', 'CT005', 'CT005') },
    @{ Name = 'CT005Internal'; Expected = @() },
    @{ Name = 'CT005Nested'; Expected = @('CT005') },
    @{ Name = 'CT005Inaccessible'; Expected = @('CT004') },
    @{ Name = 'CT004AndCT005'; Expected = @('CT004', 'CT005') },
    @{ Name = 'CT006FieldLike'; Expected = @('CT006') },
    @{ Name = 'CT006Custom'; Expected = @('CT006') },
    @{ Name = 'CT007'; Expected = @('CT007', 'CT007', 'CT007', 'CT007', 'CT007', 'CT007', 'CT007', 'CT007') },
    @{ Name = 'CT007Exemptions'; Expected = @() }
)

foreach ($scenario in $scenarios) {
    $result = Invoke-ConsumerBuild @(
        'build', $consumerProject, '--no-restore', '--no-incremental', '--nologo',
        '-p:UsePublishedPackage=false', "-p:ContractScenario=$($scenario.Name)"
    )
    if ($scenario.Expected.Count -eq 0) {
        Assert-BuildPasses $scenario.Name $result
    }
    else {
        Assert-Diagnostics $scenario.Name $scenario.Expected $result
    }
}

$publishedBuild = Invoke-ConsumerBuild @(
    'build', $consumerProject, '--no-incremental', '--nologo',
    '-p:UsePublishedPackage=true', "-p:AnalyzerVersion=$AnalyzerVersion"
)
Assert-BuildPasses "published package baseline ($AnalyzerVersion)" $publishedBuild

$publishedViolation = Invoke-ConsumerBuild @(
    'build', $consumerProject, '--no-restore', '--no-incremental', '--nologo',
    '-p:UsePublishedPackage=true', "-p:AnalyzerVersion=$AnalyzerVersion", '-p:BreakContract=true'
)
Assert-Diagnostics 'published package CT001' @('CT001') $publishedViolation
