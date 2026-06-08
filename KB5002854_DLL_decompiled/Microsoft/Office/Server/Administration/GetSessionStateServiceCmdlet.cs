using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Get", "SPSessionStateService")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class GetSessionStateServiceCmdlet : SPGetCmdletBase<SessionStateService>
{
	protected override IEnumerable<SessionStateService> RetrieveDataObjects()
	{
		base.DataObject = SessionStateService.GetService(SPFarm.Local);
		return new SessionStateService[1] { base.DataObject };
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}
}
