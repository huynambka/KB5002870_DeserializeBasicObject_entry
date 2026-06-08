using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Guid("0B43FB05-E397-4E1F-A15F-585A1A567BA2")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class UnifiedPolicySyncStatusUpdateTimerJob : SyncTimerJobBase
{
	public const string JobName = "UnifiedPolicySyncStatusUpdateJob";

	public static readonly Guid WorkItemGuidType = new Guid("34CFBDDB-C739-4AE7-AEA8-3819879FC515");

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedPolicySyncStatusUpdateJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedPolicySyncStatusUpdateJobDescription);

	public override int BatchFetchLimit => base.Configuration.StatusUpdateJobBatchFetchLimit;

	protected override int WorkItemsPerJob => base.Configuration.MaxPublishWorkItemsPerJob;

	public UnifiedPolicySyncStatusUpdateTimerJob()
	{
	}

	public UnifiedPolicySyncStatusUpdateTimerJob(SPWebApplication webApp, SPSyncAgentConfiguration configuration)
		: base("UnifiedPolicySyncStatusUpdateJob", webApp, configuration)
	{
	}

	public override Guid WorkItemType()
	{
		return WorkItemGuidType;
	}
}
