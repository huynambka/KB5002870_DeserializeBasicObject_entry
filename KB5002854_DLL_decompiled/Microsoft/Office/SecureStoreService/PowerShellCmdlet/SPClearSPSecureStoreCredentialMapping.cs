using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPClearSPSecureStoreCredentialMapping : SPCmdlet
{
	private const string AllApplications = "AllApplications";

	private const string OneApplication = "OneApplication";

	private SwitchParameter privateAll;

	private SPSecureStoreApplication privateIdentity;

	private SPClaim privatePrincipal;

	private SPServiceContextPipeBind privateServiceContext;

	private ISecureStore ssoProxy;

	[Parameter(Mandatory = true, ParameterSetName = "AllApplications")]
	public SwitchParameter All
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return privateAll;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			privateAll = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "OneApplication")]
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

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public SPClaim Principal
	{
		get
		{
			return privatePrincipal;
		}
		set
		{
			privatePrincipal = value;
		}
	}

	[Parameter(Mandatory = true, ParameterSetName = "AllApplications")]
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

	protected override void InternalProcessRecord()
	{
		if (BcsPowershellHelper.ShouldProcess((Cmdlet)(object)this, Resources.ResourceManager.GetString("ClearSSOCredentialMappingWarning")))
		{
			switch (((PSCmdlet)this).ParameterSetName)
			{
			case "OneApplication":
				Identity.Proxy.DeleteUserCredentials(Identity.TargetApplication.ApplicationId, new SecureStoreServiceClaim(Principal));
				break;
			case "AllApplications":
				ssoProxy.DeleteAllUserCredentials(new SecureStoreServiceClaim(Principal));
				break;
			default:
				throw new ArgumentException(Resources.ResourceManager.GetString("UnrecognizedParameterSetName"));
			}
		}
	}

	protected override void InternalValidate()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!(((PSCmdlet)this).ParameterSetName == "OneApplication") && ((PSCmdlet)this).ParameterSetName == "AllApplications")
		{
			SwitchParameter all = All;
			if (!((SwitchParameter)(ref all)).ToBool())
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("DashAllNeverFalse"));
			}
			SPServiceContext context = ServiceContext.Read();
			SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreServiceProxy>();
			ssoProxy = value.GetSecureStore(context);
		}
	}
}
