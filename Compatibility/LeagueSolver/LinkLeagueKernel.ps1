param([string]$UpstreamProject,[string]$Linker,[string]$Adapter,[string]$Kernel,[string]$GameDir,[string]$Output)
$ErrorActionPreference='Stop'
$runtime=dotnet --list-runtimes | Where-Object {$_ -match '^Microsoft.NETCore.App 9\.'} | Select-Object -Last 1
if($runtime -notmatch '^Microsoft.NETCore.App ([\d.]+) \[(.+)\]'){throw '构建求解器需要 .NET 9 运行时'}
$runtimeDir=Join-Path $Matches[2] $Matches[1]
$steamRoot=Split-Path (Split-Path (Split-Path $GameDir))
$properties=dotnet msbuild $UpstreamProject -nologo -getProperty:RitsuLibDir,RitsuWorkshopRoot "-p:SteamRoot=$steamRoot" "-p:Sts2Dir=$GameDir"
if($LASTEXITCODE){throw '无法读取上游求解器使用的 RitsuLib 目录。'}
$ritsu=($properties -join [Environment]::NewLine | ConvertFrom-Json).Properties
$work=Join-Path (Split-Path $Kernel) 'linked'
# 实际类型由游戏和其他模组提供。保留原有类型检查、虚方法和运行时代码分支，只裁剪未使用的成员。
dotnet $Linker -a $Adapter all -reference $Kernel -d "$GameDir/data_sts2_windows_x86_64" -d $runtimeDir -d "$($ritsu.RitsuWorkshopRoot)/shared" -d "$($ritsu.RitsuLibDir)" -x "$PSScriptRoot/KernelRoots.xml" --substitutions "$PSScriptRoot/KernelSubstitutions.xml" --action skip --action copy NationalSpire.LeagueSolver --action link NationalSpire.CombatKernel --disable-opt unreachablebodies --disable-opt unusedtypechecks --disable-opt unusedinterfaces --disable-opt overrideremoval --disable-opt sealer --disable-opt ipconstprop --deterministic -out $work *> "$Kernel.link.log"
if($LASTEXITCODE){Get-Content "$Kernel.link.log" -Tail 15;throw '生成对决计算组件失败'}
# 检查实际发布文件。上游以后新增原生接口时，构建立即给出具体方法名。
Add-Type -Path (Join-Path (Split-Path $Linker) 'Mono.Cecil.dll')
$linked=[Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $work 'NationalSpire.CombatKernel.dll'))
try {
    foreach($member in $linked.GetMemberReferences()){
        $owner=$member.DeclaringType.FullName
        $name=$member.Name
        if(($owner -eq 'System.Diagnostics.Process' -and $name -in 'Start','Kill') -or
           ($owner -eq 'System.Reflection.Assembly' -and $name -in 'Load','LoadFrom','LoadFile') -or
           ($owner -eq 'System.Runtime.Loader.AssemblyLoadContext' -and $name -like 'LoadFrom*') -or
           $owner -in 'System.Runtime.InteropServices.NativeLibrary','System.Reflection.Emit.DynamicMethod','System.Reflection.Emit.AssemblyBuilder','System.Reflection.Emit.TypeBuilder','MonoMod.Utils.DynamicMethodDefinition' -or
           ($owner -like 'System.Linq.Expressions.*' -and $name -eq 'Compile' -and $member.Parameters.Count -eq 0)){
            throw "计算组件包含工坊限制的调用 $($member.FullName)"
        }
    }
    foreach($type in $linked.GetTypes()){
        foreach($method in $type.Methods){
            if($method.IsPInvokeImpl){throw "计算组件包含原生调用 $($method.FullName)"}
        }
    }
} finally {$linked.Dispose()}
Copy-Item (Join-Path $work 'NationalSpire.CombatKernel.dll') $Output
