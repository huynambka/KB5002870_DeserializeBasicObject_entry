using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Disable", "SPSessionStateService", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class DisableSessionStateServiceCmdlet : SPSetCmdletBase<SessionStateService>
{
	protected override void UpdateDataObject()
	{
		base.DataObject = SessionStateService.GetService(SPFarm.Local);
		base.DataObject.SessionStateEnabled = false;
		((SPPersistedObject)base.DataObject).Update();
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}
}
