param([Parameter(Mandatory)][string]$GameDir,[Parameter(Mandatory)][string]$Source,[Parameter(Mandatory)][string]$Kernel)
$ErrorActionPreference='Stop'
# 上游计算组件只在开发机编译。游戏通过清单装入编译结果。
$folder=Join-Path $Source 'src/HotKernel/Import'
$file=Join-Path $folder 'HotImportSupport.cs'
$text=[IO.File]::ReadAllText($file)
$pattern='(Expression\.Lambda<Func<MonsterModel,[^\r\n]+?\))\.Compile\(\)'
if([regex]::Matches($text,$pattern).Count -eq 3){
    [IO.File]::WriteAllText($file,[regex]::Replace($text,$pattern,'$1.Compile(preferInterpretation: true)'))
}elseif(([regex]::Matches($text,'Compile\(preferInterpretation: true\)').Count -ne 3) -and $text.Contains('.Compile()')){
    throw '请核对新版怪物字段读取方式。'
}
$steamapps=Split-Path (Split-Path $GameDir)
dotnet build (Join-Path $Source 'CombatSolver.csproj') -c Release "-p:SteamRoot=$(Split-Path $steamapps)" "-p:Sts2Dir=$GameDir" -p:CopyModOnBuild=false -p:AssemblyName=NationalSpire.CombatKernel -p:NuGetAudit=false -v:q
if($LASTEXITCODE){throw '上游计算组件构建失败'}
Copy-Item (Join-Path $Source '.godot/mono/temp/bin/Release/NationalSpire.CombatKernel.dll') $Kernel
