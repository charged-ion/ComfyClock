# Writes publicized copies of the game's assemblies, which the mod compiles against, into
# <game>\valheim_Data\Managed\publicized_assemblies. Run it again after every game update:
#   powershell -NoProfile -File publicize.ps1
param(
  [string] $GamePath = 'D:\SteamLibrary\steamapps\common\Valheim',
  [string] $BepInExPath = "$env:APPDATA\r2modmanPlus-local\Valheim\profiles\ModDev\BepInEx",
  [string[]] $Assemblies = @('assembly_valheim', 'assembly_utils', 'assembly_guiutils', 'gui_framework',
      'Unity.TextMeshPro')
)

$ErrorActionPreference = 'Stop'
Add-Type -Path (Join-Path $BepInExPath 'core\Mono.Cecil.dll')

$managed = Join-Path $GamePath 'valheim_Data\Managed'
$output = Join-Path $managed 'publicized_assemblies'
New-Item -ItemType Directory -Force $output | Out-Null

function Publish-Type($type) {
  if ($type.IsNested) { $type.IsNestedPublic = $true } else { $type.IsPublic = $true }

  # A field that shares its name with an event stays as it is: public, it would make the name ambiguous.
  $eventNames = @{}
  foreach ($event in $type.Events) { $eventNames[$event.Name] = $true }

  foreach ($method in $type.Methods) { $method.IsPublic = $true }
  foreach ($field in $type.Fields) {
    if (-not $eventNames.ContainsKey($field.Name)) { $field.IsPublic = $true }
  }
  foreach ($nested in $type.NestedTypes) { Publish-Type $nested }
}

foreach ($name in $Assemblies) {
  # Writing looks up the Unity assemblies the game refers to, so the resolver is told where they are.
  $resolver = New-Object Mono.Cecil.DefaultAssemblyResolver
  $resolver.AddSearchDirectory($managed)
  $parameters = New-Object Mono.Cecil.ReaderParameters
  $parameters.AssemblyResolver = $resolver
  $assembly = [Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $managed "$name.dll"), $parameters)
  foreach ($type in $assembly.MainModule.Types) { Publish-Type $type }
  $target = Join-Path $output "${name}_publicized.dll"
  $assembly.Write($target)
  $assembly.Dispose()
  Write-Output "Wrote $target"
}
