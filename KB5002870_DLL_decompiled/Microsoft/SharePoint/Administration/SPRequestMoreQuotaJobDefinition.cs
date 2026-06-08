using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPRequestMoreQuotaJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-quota-requestmore";

	internal static readonly Guid RequestMoreQuotaWorkItemType = new Guid("CC68E6AF-6BD4-43AA-8B41-874A95C009DE");

	public override string DisplayName => SPResource.GetString("TimerJobTitleRequestMoreQuota");

	public override string Description => SPResource.GetString("TimerJobDescriptionRequestMoreQuota");

	public override bool AutoDeleteWorkItemWhenException => false;

	public override bool EnableBackup => true;

	public SPRequestMoreQuotaJobDefinition()
	{
	}

	public SPRequestMoreQuotaJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return RequestMoreQuotaWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		workItems.DeleteWorkItem(workItem.SiteId, workItem.Id);
		string textPayload = workItem.TextPayload;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SendQuotaRequest", TaggingUtilities.ReserveTag(6387803u), TaggingUtilities.ReserveTag(6387804u), TaggingUtilities.ReserveTag(6387805u), SPLogType.Diagnostic))
		{
			using SPSite site = new SPSite(workItem.SiteId);
			try
			{
				SPQuotaEmail.SendQuotaRequestToSPOAdmin(site, textPayload);
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6387806u), ex);
			}
		}
		return true;
	}
}
