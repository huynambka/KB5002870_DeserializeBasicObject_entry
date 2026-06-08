using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Guid("CFE7D380-2B9F-40B8-AC3B-F7A4AF4E74F7")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSolutionResourceUsageAggregator
{
	public abstract void AggregateRecord(SPSolutionResourceUsageRecord record);

	public abstract SPSolutionResourceUsageRecord GetAggregatedRecord();
}
