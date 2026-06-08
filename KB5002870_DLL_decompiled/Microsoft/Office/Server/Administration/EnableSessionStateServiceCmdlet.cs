using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Enable", "SPSessionStateService", SupportsShouldProcess = true, DefaultParameterSetName = "AdvancedProvision")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class EnableSessionStateServiceCmdlet : ChangeSessionStateServiceCmdlet
{
	private SwitchParameter _defaultProvision;

	[Parameter(Mandatory = true, ParameterSetName = "DefaultProvision")]
	public SwitchParameter DefaultProvision
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _defaultProvision;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_defaultProvision = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "AdvancedProvision")]
	public string DatabaseServer
	{
		get
		{
			return _server;
		}
		set
		{
			_server = value;
		}
	}

	[Parameter(Mandatory = true, ParameterSetName = "AdvancedProvision")]
	public string DatabaseName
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

	protected override void UpdateDataObject()
	{
		((SPSetCmdletBase<SessionStateService>)this).DataObject = SessionStateService.GetService(SPFarm.Local);
		((SPSetCmdletBase<SessionStateService>)this).DataObject.SetDatabaseParameters(CreateDatabaseParameters());
		((SPSetCmdletBase<SessionStateService>)this).DataObject.SessionStateEnabled = true;
		if (base.SessionTimeout.HasValue)
		{
			((SPSetCmdletBase<SessionStateService>)this).DataObject.Timeout = new TimeSpan(0, base.SessionTimeout.Value, 0);
		}
		((SPPersistedObject)((SPSetCmdletBase<SessionStateService>)this).DataObject).Update();
	}

	protected override void InternalValidate()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (_server == null)
		{
			_server = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
		}
		if (_name == null)
		{
			_name = "SessionStateService";
			_options = (SPDatabaseParameterOptions)1;
		}
		((SPCmdlet)this).InternalValidate();
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}
}
