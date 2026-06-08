using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPRemoveSPSecureStoreApplication : SPRemoveCmdletBase<SPSecureStoreApplication>
{
	private SPSecureStoreApplication privateIdentity;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPSecureStoreApplication Identity
	{
		get
		{
			return privateIdentity;
		}
		set
		{
			privateIdentity = value;
		}
	}

	protected override void DeleteDataObject()
	{
		if (BcsPowershellHelper.ShouldProcess((Cmdlet)(object)this, Resources.ResourceManager.GetString("RemoveSSOApplicationWarning")))
		{
			Identity.DeleteApplication();
		}
	}

	protected override void InternalValidate()
	{
	}
}
