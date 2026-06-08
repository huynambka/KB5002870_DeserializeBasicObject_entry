using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001222 RID: 4642
	[Guid("CFE7D380-2B9F-40B8-AC3B-F7A4AF4E74F7")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPSolutionResourceUsageAggregator
	{
		// Token: 0x0600B840 RID: 47168
		public abstract void AggregateRecord(SPSolutionResourceUsageRecord record);

		// Token: 0x0600B841 RID: 47169
		public abstract SPSolutionResourceUsageRecord GetAggregatedRecord();
	}
}
