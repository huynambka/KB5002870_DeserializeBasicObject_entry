using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Portal;

internal class CommunityNotificationsEventHandler : BaseCommunityEventHandler
{
	internal override Guid[] RequiredFields => new Guid[2]
	{
		SPBuiltInFieldId.ParentFolderId,
		SPBuiltInFieldId.Body
	};

	internal override int HandledTemplateType => 108;

	internal override void HandleEvent(SPItemEventProperties properties, EventChangeRecord record)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Update Community Notifications", TaggingUtilities.ReserveTag(5247170u), TaggingUtilities.ReserveTag(5247172u), TaggingUtilities.ReserveTag(5247173u), (SPLogType)0);
		try
		{
			SPList list = record.GetList("properties");
			if ((int)record.EventType == 10001)
			{
				int num = BaseCommunityEventHandler.ParseAsInt(BaseCommunityEventHandler.GetSignificantValue(record[SPBuiltInFieldId.ParentFolderId]));
				bool flag = num == 0;
				SPListItem listItem = record.GetListItem(list, properties.ListItemId);
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
				{
					ULS.SendTraceTag(9237830u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityNotificationsEventHandler.HandleEvent: parsing data for @mention");
				}
				CommunityPostFeedData communityPostFeedData = CommunityPostFeedData.ParseFromHtml(properties.Site, BaseCommunityEventHandler.GetSignificantValue(record[SPBuiltInFieldId.Body]) as string);
				communityPostFeedData.UpdateTagsField(listItem);
				record.SocialPostCreationData = communityPostFeedData.CreateSocialPost(record.Web, listItem, !flag);
				if (!flag)
				{
					SPListItem listItem2 = record.GetListItem(list, num);
					FeedNotificationUtils.SendEmailNotificationOnReply(record.Web, listItem2, listItem);
				}
				sPReliabilityMonitor.Success();
			}
			else if ((int)record.EventType == 10002)
			{
				int num2 = BaseCommunityEventHandler.ParseAsInt(BaseCommunityEventHandler.GetSignificantValue(record[SPBuiltInFieldId.ParentFolderId]));
				bool flag2 = num2 == 0;
				NGenKeyValuePair<int, int> nGenKeyValuePair = BaseCommunityEventHandler.ParseAsInt(record[SPBuiltInFieldId.BestAnswerId]);
				bool flag3 = nGenKeyValuePair.Value != 0 && nGenKeyValuePair.Key != nGenKeyValuePair.Value;
				if (flag2 && flag3)
				{
					SPListItem author = BaseCommunityEventHandler.GetAuthor(record, list, nGenKeyValuePair.Value, addMember: false);
					if (author == null)
					{
						ULS.SendTraceTag(2209877u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityNotificationsEventHandler.HandleEvent: unexpected Member item for the user (none provided).");
					}
					FeedNotificationUtils.AddCommunityBestReplyNotification(record.Web, record.GetListItem(list, properties.ListItemId), author);
				}
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5247171u), "Expected failure. Invalid record event type.");
				ULS.SendTraceTag(3465295u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityNotificationsEventHandler.HandleEvent: Invalid record event type");
			}
		}
		catch (Exception ex)
		{
			string text = "Unexpected exception when updating community notifications: " + ex.Message;
			sPReliabilityMonitor.UnexpectedFailure(text);
			ULS.SendTraceTag(5247174u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, text);
			throw;
		}
	}
}
