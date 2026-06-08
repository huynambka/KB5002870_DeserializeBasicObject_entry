using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("New", "SPSecureStoreApplication")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPNewSPNewSPSecureStoreApplication : SPNewCmdletBase<SPSecureStoreApplication>
{
	private SPClaim[] privateAdministrator;

	private SPClaim[] privateCredentialsOwnerGroup;

	private TargetApplicationField[] privateFields;

	private SPServiceContextPipeBind privateServiceContext;

	private TargetApplication privateTargetApplication;

	private SPClaim[] privateTicketRedeemer;

	private ISecureStore ssoProxy;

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
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public TargetApplicationField[] Fields
	{
		get
		{
			return privateFields;
		}
		set
		{
			privateFields = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public SPServiceContextPipeBind ServiceContext
	{
		get
		{
			return privateServiceContext;
		}
		set
		{
			privateServiceContext = value;
		}
	}

	[Parameter(Mandatory = true)]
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
		}
	}

	protected override SPSecureStoreApplication CreateDataObject()
	{
		IList<TargetApplicationField> appFields = new List<TargetApplicationField>(Fields);
		return SPSecureStoreApplication.CreateApplication(TargetApplication, appFields, Administrator, TicketRedeemer, CredentialsOwnerGroup, ssoProxy);
	}

	protected override void InternalValidate()
	{
		SPServiceContext context = ServiceContext.Read();
		SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreServiceProxy>();
		ssoProxy = value.GetSecureStore(context);
	}
}
