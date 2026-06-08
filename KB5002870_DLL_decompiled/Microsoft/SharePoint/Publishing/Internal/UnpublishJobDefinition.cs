using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("E2C92319-CE1F-4dc4-B021-10CD69BDCF89")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class UnpublishJobDefinition : SchedulingJobDefinition
{
	internal static Guid UnpublishWorkItemGuid => new Guid("A04D7106-70C3-4ac4-9D2A-45692032EC62");

	internal static string DefaultTimerJobName => "SchedulingUnpublish";

	public override string DisplayName => Resources.GetString("TimerUnpublishJobTitle");

	public override bool EnableBackup => true;

	public override string Description => Resources.GetString("UnpublishTimerJobDescription");

	public UnpublishJobDefinition()
	{
	}

	public UnpublishJobDefinition(SPWebApplication webApp)
		: base(webApp, DefaultTimerJobName)
	{
	}

	public override Guid WorkItemType()
	{
		return UnpublishWorkItemGuid;
	}

	internal override void ProcessWebWorkItem(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		SPSite site = timerJobState.Site;
		SPWeb web = timerJobState.Web;
		Guid siteId = site.ID;
		Guid webId = web.ID;
		ULS.SendWatsonOnExceptionTag(946305645u, ULSCat.msoulscat_CMS_Publishing, "UnpublishJobDefinition.ProcessWebWorkItem() error occurred while unpublishing scheduled items", fRethrowException: false, delegate
		{
			SPFile file = web.GetFile(workItem.ItemGuid);
			if (file == null || !file.Exists)
			{
				ULSEvent.eventCmsSchedulingUnpublishSkippedUnknownFile_s.Send(workItem.ItemGuid.ToString());
				ULS.SendTraceTag(959997284u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled unpublish skipped because file does not exist, Id: '{0}' SiteId: '{1}' WebId: '{2}'", workItem.ItemGuid.ToString(), siteId.ToString(), webId.ToString());
			}
			else if (file.Item.ListItems.List.EnableModeration)
			{
				file.TakeOffline();
				ULS.SendTraceTag(913322862u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled unpublish completed for file: '{0}'", file.ServerRelativeUrl);
			}
			else
			{
				ULSEvent.eventCmsSchedulingUnpublishSkippedInvalidState_s.Send(file.ServerRelativeUrl);
				ULS.SendTraceTag(913846325u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled unpublish skipped for file: '{0}' due to unexpected list state.", file.ServerRelativeUrl);
			}
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(946305646u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "An unexpected exception occurred during scheduled unpublish of a file in site '{0}'.  Attempts will be made to continue scheduled unpublish of remaining files in the site. Exception {1}", web.ServerRelativeUrl, ex.Message);
			ULSEvent.eventCmsSchedulingUnpublishFailedUnexpectedly_s.Send(web.ServerRelativeUrl);
		}, null);
	}
}
