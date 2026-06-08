param(
  [string]$Dll = 'C:\tmp\Codex.SharePoint.DeserializeGadget.dll',
  [string]$WebAppPool = 'SharePoint - 80'
)
[void][Reflection.Assembly]::Load('System.EnterpriseServices, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a')
$pub = New-Object System.EnterpriseServices.Internal.Publish
$pub.GacInstall($Dll)
[Reflection.AssemblyName]::GetAssemblyName($Dll).FullName
Import-Module WebAdministration
Restart-WebAppPool $WebAppPool
Start-Sleep -Seconds 3
(Get-WebAppPoolState $WebAppPool).Value
