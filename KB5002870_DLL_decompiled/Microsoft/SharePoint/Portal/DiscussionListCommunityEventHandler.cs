using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

internal class DiscussionListCommunityEventHandler : BaseCommunityEventHandler
{
	internal override Guid[] RequiredFields => new Guid[7]
	{
		CommunitiesConstants.ContentReputation_LikesCount_FieldId,
		RatingsFeatureConstants.RatingsFieldGuid_RatingCount,
		SPBuiltInFieldId.ParentFolderId,
		SPBuiltInFieldId.ID,
		SPBuiltInFieldId.Created,
		SPBuiltInFieldId.Author,
		SPBuiltInFieldId.BestAnswerId
	};

	internal override int HandledTemplateType => 108;

	internal override void HandleEvent(SPItemEventProperties properties, EventChangeRecord record)
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Invalid comparison between Unknown and I4
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Invalid comparison between Unknown and I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Invalid comparison between Unknown and I4
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Invalid comparison between Unknown and I4
		checked
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Update Discussion List", TaggingUtilities.ReserveTag(5247138u), TaggingUtilities.ReserveTag(5247139u), TaggingUtilities.ReserveTag(5247168u), (SPLogType)0);
			try
			{
				SPList list = record.GetList("properties");
				NGenKeyValuePair<int, int> nGenKeyValuePair = BaseCommunityEventHandler.ParseAsInt(record[CommunitiesConstants.ContentReputation_LikesCount_FieldId]);
				int num = nGenKeyValuePair.Value - nGenKeyValuePair.Key;
				NGenKeyValuePair<int, int> nGenKeyValuePair2 = BaseCommunityEventHandler.ParseAsInt(record[RatingsFeatureConstants.RatingsFieldGuid_RatingCount]);
				int num2 = nGenKeyValuePair2.Value - nGenKeyValuePair2.Key;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				bool flag5 = false;
				bool flag6 = false;
				bool flag7 = num != 0 || num2 != 0;
				string text = null;
				int num3 = BaseCommunityEventHandler.ParseAsInt(BaseCommunityEventHandler.GetSignificantValue(record[SPBuiltInFieldId.ParentFolderId]));
				int num4 = BaseCommunityEventHandler.ParseAsInt(BaseCommunityEventHandler.GetSignificantValue(record[SPBuiltInFieldId.ID]));
				unchecked
				{
					if (num3 == 0)
					{
						ULS.SendTraceTag(137442u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListCommunityEventHandler.HandleEvent: handling topic");
						if (num4 != 0)
						{
							num3 = num4;
						}
						if ((int)record.EventType == 10002)
						{
							flag4 = true;
						}
						else if ((int)record.EventType == 10001)
						{
							flag3 = true;
							flag6 = true;
						}
						else if ((int)record.EventType == 10003)
						{
							flag5 = true;
						}
					}
					else
					{
						ULS.SendTraceTag(137443u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "DiscussionListCommunityEventHandler.HandleEvent: handling reply");
						if ((int)record.EventType == 10001)
						{
							flag = true;
							flag6 = true;
							flag7 = true;
							text = record[SPBuiltInFieldId.Author].Value as string;
							if (string.IsNullOrEmpty(text))
							{
								ULS.SendTraceTag(139265u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "DiscussionListCommunityEventHandler.HandleEvent: unexpected author for the newly created item (none provided).");
								flag = false;
							}
						}
						else if ((int)record.EventType == 10003)
						{
							flag2 = true;
							flag7 = true;
						}
					}
				}
				if ((num3 != 0 && !flag5 && num != 0) || num2 != 0 || flag6 || flag2 || flag4)
				{
					SPListItem listItem = record.GetListItem(list, num3);
					if (num != 0)
					{
						int num5 = BaseCommunityEventHandler.ParseAsInt(listItem[CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId]);
						listItem[CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId] = num5 + num;
					}
					if (num2 != 0)
					{
						int num6 = BaseCommunityEventHandler.ParseAsInt(listItem[CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId]);
						listItem[CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId] = num6 + num2;
					}
					if (flag7)
					{
						listItem[CommunitiesConstants.ContentReputation_Popularity_FieldId] = ReputationHelper.CalculatePopularity(listItem);
					}
					if (flag)
					{
						listItem[SPBuiltInFieldId.DiscussionLastUpdated] = BaseCommunityEventHandler.GetSignificantValue(record[SPBuiltInFieldId.Created]);
						if (((SPItem)listItem).Fields.Contains(SPBuiltInFieldId.LastReplyBy))
						{
							try
							{
								listItem[SPBuiltInFieldId.LastReplyBy] = BaseCommunityEventHandler.GetSignificantValue(record[SPBuiltInFieldId.Author]);
							}
							catch (ArgumentException ex)
							{
								ULS.SendTraceTag(1107992u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "DiscussionListCommunityEventHandler.HandleEvent: Cannot find or update LastReplyBy field of the parent item: " + ex.Message);
							}
						}
					}
					if (flag3 || flag4)
					{
						HandleTopicAddedOrUpdated(listItem, flag3);
					}
					if (flag2)
					{
						HandleReplyDeleted(listItem, num4);
					}
					record.AddDirtyItem(listItem, incrementListItemVersion: false);
					if (flag6)
					{
						CommunityUtils.UpdateWebIndexedPropertyBag(record.Web, list, flag);
					}
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex2)
			{
				string text2 = "Unexpected exception when updating discussion list: " + ex2.Message;
				sPReliabilityMonitor.UnexpectedFailure(text2);
				ULS.SendTraceTag(5247169u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, text2);
				throw;
			}
		}
	}

	private static void HandleTopicAddedOrUpdated(SPListItem folderItem, bool topicAdded)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		bool? flag = folderItem[SPBuiltInFieldId.IsQuestion] as bool?;
		int? num = folderItem[SPBuiltInFieldId.BestAnswerId] as int?;
		if (flag.HasValue && flag.Value && (int)((SPItem)folderItem).Fields[SPBuiltInFieldId.IsAnswered].Type == 8)
		{
			folderItem[SPBuiltInFieldId.IsAnswered] = num.HasValue;
		}
		else
		{
			folderItem[SPBuiltInFieldId.IsAnswered] = null;
		}
		if (topicAdded)
		{
			folderItem[CommunitiesConstants.ContentReputation_Popularity_FieldId] = 0;
			if (((SPItem)folderItem).Fields.Contains(CommunitiesConstants.Community_TopicPageUrl_FieldId))
			{
				folderItem[CommunitiesConstants.Community_TopicPageUrl_FieldId] = "SitePages/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8164, folderItem.Web.UICulture) + ".aspx?RootFolder=" + folderItem[SPBuiltInFieldId.FileRef];
			}
			ApplyDefaultCategory(folderItem.Web, folderItem);
		}
	}

	private static void HandleReplyDeleted(SPListItem folderItem, int? replyId)
	{
		if (((SPItem)folderItem).Fields.Contains(SPBuiltInFieldId.BestAnswerId) && folderItem[SPBuiltInFieldId.BestAnswerId] as int? == replyId)
		{
			folderItem[SPBuiltInFieldId.BestAnswerId] = null;
		}
	}

	private static void ApplyDefaultCategory(SPWeb web, SPListItem elevatedFolderItem)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		if (!CommunityUtils.IsCommunityDiscussionList(elevatedFolderItem.ParentList) || !((SPItem)elevatedFolderItem).Fields.Contains(CommunitiesConstants.Categories_CategoriesLookup_FieldId))
		{
			return;
		}
		string value = elevatedFolderItem[CommunitiesConstants.Categories_CategoriesLookup_FieldId] as string;
		if (!string.IsNullOrEmpty(value))
		{
			return;
		}
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.CategoriesList);
		try
		{
			SPListItem itemById = communityList.GetItemById(1);
			if (itemById != null)
			{
				SPFieldLookupValue val = new SPFieldLookupValue(((SPItem)itemById).ID, itemById[SPBuiltInFieldId.Title] as string);
				elevatedFolderItem[CommunitiesConstants.Categories_CategoriesLookup_FieldId] = val;
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(2376863u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "Default category does not exist");
		}
	}
}
