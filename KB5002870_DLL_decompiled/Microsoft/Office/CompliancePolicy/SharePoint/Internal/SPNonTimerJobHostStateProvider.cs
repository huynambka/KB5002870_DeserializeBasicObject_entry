using System.Security.Permissions;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPNonTimerJobHostStateProvider : HostStateProvider
{
	public override bool IsShuttingDown()
	{
		return false;
	}
}
