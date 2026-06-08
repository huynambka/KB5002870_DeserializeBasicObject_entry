using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPOverQuotaSingleMessageJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-quota-singlemessage";

	internal static readonly Guid OverQuotaWorkItemType = new Guid("336A6AFF-2DDA-445C-AF32-062B104C512F");

	internal static readonly TimeSpan OverQuotaExpirationSpan = new TimeSpan(5, 0, 0, 0, 0);

	internal static readonly string EmailSentTextPayLoad = "sent";

	internal static readonly char TextPayLoadDelimiter = '#';

	public override string DisplayName => SPResource.GetString("TimerJobTitleOverQuotaSingleMessage");

	public override string Description => SPResource.GetString("TimerJobDescriptionOverQuotaSingleMessage");

	public override bool AutoDeleteWorkItemWhenException => false;

	public override bool EnableBackup => true;

	public SPOverQuotaSingleMessageJobDefinition()
	{
	}

	public SPOverQuotaSingleMessageJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return OverQuotaWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("OverQuotaNotifyTask", TaggingUtilities.ReserveTag(7341837u), TaggingUtilities.ReserveTag(7341838u), TaggingUtilities.ReserveTag(7341839u), SPLogType.Diagnostic);
		if (workItem.TextPayload.Equals(EmailSentTextPayLoad, StringComparison.OrdinalIgnoreCase))
		{
			sPReliabilityMonitor.Success();
			return true;
		}
		if (DateTime.Compare(DateTime.UtcNow, workItem.DeliveryDate.Add(OverQuotaExpirationSpan)) > 0)
		{
			workItems.DeleteWorkItem(workItem.SiteId, workItem.Id);
			sPReliabilityMonitor.Success();
			return true;
		}
		try
		{
			SPQuotaEmail.SendOverQuotaEmail(workItem.SiteId);
			workItems.UpdateWorkItem(workItem.Id, workItem.DeliveryDate, null, EmailSentTextPayLoad);
			ULS.SendTraceTag(5837344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "One time over quota email sent for site: {0}", workItem.SiteId);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7341840u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Could not send initial (one time) over quota email to site {0}. Exception: {1}; Message: {2}; Stack {3}", workItem.SiteId, ex.GetType(), ex.Message, ex.StackTrace);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341841u), ex);
		}
		return true;
	}
}
