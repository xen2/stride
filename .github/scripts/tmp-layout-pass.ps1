# Temporary (tmp/layout-timing): one build and test pass of the Windows game tests for a list of graphics APIs, as
# test-windows-game.yml runs them, with the time of each phase.
param(
  [Parameter(Mandatory)][string]$Apis,
  [Parameter(Mandatory)][string]$Label
)

$config = 'Debug'
$list = $Apis -split ';'
$target = 'sources/Stride.Tests.Game.GPU.slnf'
$backend = 'sources\engine\Stride.Graphics.Tests.Backend\Stride.Graphics.Tests.Backend.csproj'
$hasBackend = (Get-Content -Raw $target | ConvertFrom-Json).solution.projects -contains $backend
$common = @('-p:StrideTestRuntimeIdentifier=win-x64', '-p:StrideSkipAutoPack=true', '-nr:false', '-v:m',
  '-p:WarningLevel=0', "-p:Configuration=$config", '-p:StridePlatforms=Windows')
$env:StrideGraphicsApis = $Apis

$phases = [System.Collections.Generic.List[object]]::new()
function Measure-Phase([string]$Name, [scriptblock]$Block) {
  Write-Host "=== $Label`: $Name ==="
  $watch = [Diagnostics.Stopwatch]::StartNew()
  & $Block
  $code = $LASTEXITCODE
  $watch.Stop()
  $seconds = [int]$watch.Elapsed.TotalSeconds
  Write-Host "=== $Label`: $Name took $seconds s (exit $code) ==="
  $phases.Add([pscustomobject]@{ Name = $Name; Seconds = $seconds; Exit = $code })
}

Measure-Phase 'build' { dotnet build $target @common }
if ($hasBackend) {
  foreach ($api in $list | Select-Object -Skip 1) {
    Measure-Phase "build backend $api" { dotnet build $backend "-p:StrideGraphicsApisTest=$api" @common }
  }
}
foreach ($api in $list) {
  $env:STRIDE_GRAPHICS_API = $api
  $env:STRIDE_VULKAN_SYNC_VALIDATION = if ($api -eq 'Vulkan') { '1' } else { '' }
  Measure-Phase "test $api" {
    dotnet test $target --no-build `
      --logger:"trx;LogFilePrefix=$Label-$api" --results-directory "$env:RUNNER_TEMP/TestResults/$Label/$api" `
      --blame-hang-timeout 5m `
      -p:Configuration=$config "-p:StrideGraphicsApisTest=$api" '-m:2' `
      -- RunConfiguration.MaxCpuCount=1
  }
}

$build = ($phases | Where-Object Name -like 'build*' | Measure-Object Seconds -Sum).Sum
$test = ($phases | Where-Object Name -like 'test*' | Measure-Object Seconds -Sum).Sum
$failed = @($phases | Where-Object Exit -ne 0 | ForEach-Object Name)
$detail = ($phases | ForEach-Object { "$($_.Name) $($_.Seconds)s" }) -join ', '
Write-Host "::notice title=$($Label)::total $($build + $test)s, build $build s, test $test s ($detail)$(if ($failed) { "; FAILED: $($failed -join ', ')" })"
@(
  "### $Label ($Apis)"
  ''
  '| Phase | Seconds | Exit |'
  '|---|---|---|'
  $phases | ForEach-Object { "| $($_.Name) | $($_.Seconds) | $($_.Exit) |" }
  "| **total** | **$($build + $test)** | |"
  ''
) | Add-Content $env:GITHUB_STEP_SUMMARY
