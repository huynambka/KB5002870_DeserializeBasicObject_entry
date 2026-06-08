using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Set", "SPSecureStoreDefaultProvider")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPSetSPSecureStoreDefaultProvider : SPCmdlet
{
	private Type privateType;

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public Type Type
	{
		get
		{
			return privateType;
		}
		set
		{
			privateType = value;
		}
	}

	protected override void InternalValidate()
	{
	}

	protected override void InternalProcessRecord()
	{
		SecureStoreProviderFactory.SetDefaultSecureStoreProvider(privateType.AssemblyQualifiedName);
	}
}
