using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Clear", "SPSecureStoreDefaultProvider")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPClearSPSecureStoreDefaultProvider : SPCmdlet
{
	protected override void InternalValidate()
	{
	}

	protected override void InternalProcessRecord()
	{
		SecureStoreProviderFactory.ClearDefaultSecureStoreProvider();
	}
}
