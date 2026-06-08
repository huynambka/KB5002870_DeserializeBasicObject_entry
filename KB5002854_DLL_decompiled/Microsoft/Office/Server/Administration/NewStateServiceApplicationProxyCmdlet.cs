using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("New", "SPStateServiceApplicationProxy")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewStateServiceApplicationProxyCmdlet : SPNewCmdletBase<StateServiceApplicationProxy>
{
	private string _name;

	private SPStateServiceApplicationPipeBind _app;

	private SwitchParameter _defaultProxy;

	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public SPStateServiceApplicationPipeBind ServiceApplication
	{
		get
		{
			return _app;
		}
		set
		{
			_app = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DefaultProxyGroup
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _defaultProxy;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_defaultProxy = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override StateServiceApplicationProxy CreateDataObject()
	{
		StateService service = StateService.GetService(SPFarm.Local);
		StateServiceApplication stateServiceApplication = ((SPCmdletPipeBind<StateServiceApplication>)ServiceApplication).Read();
		string errorMessage = null;
		if ((SPPersistedObject)(object)stateServiceApplication == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ObjectNotFound"), "ServiceApplication"), (ErrorCategory)5, (object)this);
		}
		if (Name == null)
		{
			Name = ((SPPersistedObject)stateServiceApplication).Name;
		}
		if (!StateServiceProxy.GetServiceProxy(SPFarm.Local).ValidateNewServiceApplicationProxyName(Name, ref errorMessage))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(errorMessage, "Name"), (ErrorCategory)5, (object)this);
		}
		StateServiceApplicationProxy stateServiceApplicationProxy = (StateServiceApplicationProxy)(object)((IServiceAdministration)service).CreateProxy(Name, (SPServiceApplication)(object)stateServiceApplication, (SPServiceProvisioningContext)null);
		((SPPersistedObject)stateServiceApplicationProxy).Provision();
		if (((SwitchParameter)(ref _defaultProxy)).IsPresent)
		{
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)stateServiceApplicationProxy);
			((SPPersistedObject)val).Update();
		}
		return stateServiceApplicationProxy;
	}
}
