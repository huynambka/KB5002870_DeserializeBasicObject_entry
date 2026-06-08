using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("B774C036-42F2-4348-AB22-EDD74067956A")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ApprovalJobDefinition : SchedulingJobDefinition
{
	private const string CommentNodeName = "comment";

	private const string ValueAttributeName = "value";

	internal static Guid ApprovalWorkItemGuid => new Guid("BCB9459B-83A8-4564-B1D3-E9E198478F4E");

	internal static string DefaultTimerJobName => "SchedulingApproval";

	public override string DisplayName => Resources.GetString("TimerApprovalJobTitle");

	public override string Description => Resources.GetString("ApprovalTimerJobDescription");

	public ApprovalJobDefinition()
	{
	}

	public ApprovalJobDefinition(SPWebApplication webApp)
		: base(webApp, DefaultTimerJobName)
	{
	}

	public override Guid WorkItemType()
	{
		return ApprovalWorkItemGuid;
	}

	internal override void ProcessWebWorkItem(SPWorkItem workItem, WorkItemTimerJobState timerJobState)
	{
		SPSite site = timerJobState.Site;
		SPWeb web = timerJobState.Web;
		Guid siteId = site.ID;
		Guid webId = web.ID;
		ULS.SendWatsonOnExceptionTag(946305643u, ULSCat.msoulscat_CMS_Publishing, "ApprovalJobDefinition.ProcessWebWorkItem() error occurred while approving scheduled items", fRethrowException: false, delegate
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Invalid comparison between Unknown and I4
			SPFile file = web.GetFile(workItem.ItemGuid);
			if (file == null || !file.Exists)
			{
				ULSEvent.eventCmsSchedulingApprovalSkippedUnknownFile_s.Send(workItem.ItemGuid.ToString());
				ULS.SendTraceTag(959997283u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled approval skipped because file does not exist, Id: '{0}' SiteId: '{1}' WebId: '{2}'", workItem.ItemGuid.ToString(), siteId.ToString(), webId.ToString());
			}
			else if (file.Item.ListItems.List.EnableModeration && (int)file.Item.ModerationInformation.Status == 4)
			{
				ScheduledItem scheduledItem = ScheduledItem.GetScheduledItem(file.Item);
				if (scheduledItem.StartDate <= workItem.DeliveryDate && scheduledItem.EndDate > workItem.DeliveryDate)
				{
					ULS.SendTraceTag(913322856u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Start date and delivery date match.  Attempt to approve file: '{0}'.", file.ServerRelativeUrl);
					scheduledItem.ApproveAndScheduleUnpublish(GetApprovalCommentsFromWorkItem(workItem));
				}
				else
				{
					ULSEvent.eventCmsSchedulingApprovalSkippedBadStartDate_s.Send(file.ServerRelativeUrl);
					ULS.SendTraceTag(947549306u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled approval skipped for file: '{0}' due to mismatched start date.  Start date: '{1} {2}', Expected: less than '{3} {4}'", file.ServerRelativeUrl, scheduledItem.StartDate.ToShortDateString(), scheduledItem.StartDate.ToShortTimeString(), workItem.DeliveryDate.ToShortDateString(), workItem.DeliveryDate.ToShortTimeString());
				}
			}
			else
			{
				ULSEvent.eventCmsSchedulingApprovalSkippedInvalidState_s.Send(file.ServerRelativeUrl);
				ULS.SendTraceTag(913322859u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Scheduled approval skipped for file: '{0}' due to unexpected file status or list state.", file.ServerRelativeUrl);
			}
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(946305644u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "An unexpected exception occurred during scheduled approval of a file in site '{0}'.  Attempts will be made to continue scheduled approval of remaining files in the site.  Exception {1}", web.ServerRelativeUrl, ex.Message);
			ULSEvent.eventCmsSchedulingApprovalFailedUnexpectedly_s.Send(web.ServerRelativeUrl);
		}, null);
	}

	private static string GetApprovalCommentsFromWorkItem(SPWorkItem workItem)
	{
		string result = string.Empty;
		XmlDocument xmlDocument = new XmlDocument();
		string textPayload = workItem.TextPayload;
		if (!string.IsNullOrEmpty(textPayload))
		{
			CommonUtilities.LoadXmlString(xmlDocument, textPayload);
			XmlNode documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = CommonUtilities.FindChildXmlNodeByName(documentElement, "comment");
			result = xmlNode.Attributes["value"].Value;
		}
		return result;
	}
}
