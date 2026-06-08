using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Set", "SPSecureStoreApplication", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPSetSPSecureStoreApplication : SPSetCmdletBase<SPSecureStoreApplication>
{
	private bool administratorSpecified;

	private bool fieldsSpecified;

	private bool groupSpecified;

	private SPClaim[] privateAdministrator;

	private SPClaim[] privateCredentialsOwnerGroup;

	private TargetApplicationField[] privateFields;

	private SPSecureStoreApplication privateIdentity;

	private TargetApplication privateTargetApplication;

	private SPClaim[] privateTicketRedeemer;

	private bool ticketRedeemerSpecified;

	[Parameter(Mandatory = false)]
	public SPClaim[] Administrator
	{
		get
		{
			return privateAdministrator;
		}
		set
		{
			privateAdministrator = value;
			administratorSpecified = true;
		}
	}

	[Parameter(Mandatory = false)]
	public SPClaim[] CredentialsOwnerGroup
	{
		get
		{
			return privateCredentialsOwnerGroup;
		}
		set
		{
			privateCredentialsOwnerGroup = value;
			groupSpecified = true;
		}
	}

	[Parameter(Mandatory = false)]
	public TargetApplicationField[] Fields
	{
		get
		{
			return privateFields;
		}
		set
		{
			privateFields = value;
			fieldsSpecified = true;
		}
	}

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

	[Parameter(Mandatory = false)]
	public TargetApplication TargetApplication
	{
		get
		{
			return privateTargetApplication;
		}
		set
		{
			privateTargetApplication = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SPClaim[] TicketRedeemer
	{
		get
		{
			return privateTicketRedeemer;
		}
		set
		{
			privateTicketRedeemer = value;
			ticketRedeemerSpecified = true;
		}
	}

	protected override void InternalValidate()
	{
	}

	protected override void UpdateDataObject()
	{
		if (BcsPowershellHelper.ShouldProcess((Cmdlet)(object)this, Resources.ResourceManager.GetString("SetSecureStoreApplicationConfirmationMessage")))
		{
			Identity.Update(administratorSpecified, Administrator, ticketRedeemerSpecified, TicketRedeemer, groupSpecified, CredentialsOwnerGroup, TargetApplication, fieldsSpecified, Fields);
		}
	}
}
