using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPMicroblogUsageLogger
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal static void LogMicroblogUsage(Microsoft.Office.Server.Microfeed.SPMicroblogUsageEntry telemetryEntry)
	{
	}
}
