using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPO365GetLinkSettings : SPCmdlet
{
	protected override void InternalProcessRecord()
	{
	}
}
