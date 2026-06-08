using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Set", "SPSessionStateService", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetSessionStateServiceCmdlet : ChangeSessionStateServiceCmdlet
{
	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override void UpdateDataObject()
	{
		((SPSetCmdletBase<SessionStateService>)this).DataObject = SessionStateService.GetService(SPFarm.Local);
		if (!((SPSetCmdletBase<SessionStateService>)this).DataObject.SessionStateEnabled)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(StringResourceManager.GetString("SessionStateServiceNotEnabled")), (ErrorCategory)7, (object)this);
		}
		bool flag = false;
		if (_server == null)
		{
			_server = ((SPSetCmdletBase<SessionStateService>)this).DataObject.ServerName;
		}
		if (_name == null)
		{
			_name = ((SPSetCmdletBase<SessionStateService>)this).DataObject.CatalogName;
		}
		if (base.SessionTimeout.HasValue)
		{
			((SPSetCmdletBase<SessionStateService>)this).DataObject.Timeout = new TimeSpan(0, base.SessionTimeout.Value, 0);
			flag = true;
		}
		if (base.DatabaseCredentials != null)
		{
			((SPSetCmdletBase<SessionStateService>)this).DataObject.SetDatabaseParameters(CreateDatabaseParameters());
			flag = true;
		}
		if (flag)
		{
			((SPPersistedObject)((SPSetCmdletBase<SessionStateService>)this).DataObject).Update();
		}
	}
}
