using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Get", "SPSecureStoreApplication", DefaultParameterSetName = "NameSet")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPGetSPSecureStoreApplication : SPGetCmdletBase<SPSecureStoreApplication>
{
	private const string allSet = "AllSet";

	private const string nameSet = "NameSet";

	private SwitchParameter privateAll;

	private string privateName;

	private SPServiceContextPipeBind privateServiceContext;

	private ISecureStore ssoProxy;

	[Parameter(Mandatory = true, ParameterSetName = "AllSet")]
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

	[Parameter(Mandatory = true, ParameterSetName = "NameSet")]
	public string Name
	{
		get
		{
			return privateName;
		}
		set
		{
			privateName = value;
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

	protected override void InternalValidate()
	{
		SPServiceContext context = ServiceContext.Read();
		SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreServiceProxy>();
		ssoProxy = value.GetSecureStore(context);
	}

	protected override IEnumerable<SPSecureStoreApplication> RetrieveDataObjects()
	{
		if (base.DataObject != null)
		{
			return new SPSecureStoreApplication[1] { base.DataObject };
		}
		switch (((PSCmdlet)this).ParameterSetName)
		{
		case "NameSet":
		{
			SPSecureStoreApplication application = SPSecureStoreApplication.GetApplication(Name, ssoProxy);
			return new SPSecureStoreApplication[1] { application };
		}
		case "AllSet":
			return SPSecureStoreApplication.GetAllApplications(ssoProxy);
		default:
			throw new ArgumentException(Resources.ResourceManager.GetString("UnrecognizedParameterSetName"));
		}
	}
}
