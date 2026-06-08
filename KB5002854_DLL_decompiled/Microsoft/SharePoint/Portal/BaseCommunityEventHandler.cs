using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal;

internal abstract class BaseCommunityEventHandler
{
	internal static readonly int HandleAllTemplateTypes = -1;

	internal abstract Guid[] RequiredFields { get; }

	internal abstract int HandledTemplateType { get; }

	internal abstract void HandleEvent(SPItemEventProperties properties, EventChangeRecord record);

	internal virtual void HandlePreEvent(EventChangeRecord record, SPItemEventProperties properties)
	{
	}

	public static SPListItem GetAuthor(EventChangeRecord record, SPList list, int itemId, bool addMember)
	{
		SPListItem result = null;
		if (itemId != 0)
		{
			SPListItem listItem = record.GetListItem(list, itemId);
			if (listItem != null)
			{
				string author = listItem[SPBuiltInFieldId.Author].ToString();
				result = GetAuthor(record, author, addMember);
			}
		}
		return result;
	}

	public static SPListItem GetAuthor(EventChangeRecord record, string author, bool addMember)
	{
		SPListItem result = null;
		if (!string.IsNullOrEmpty(author))
		{
			string text = author;
			int result2 = -1;
			int num = text.IndexOf(';');
			if (num > 0)
			{
				text = author.Substring(0, num);
			}
			if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
			{
				SPFieldUserValue user = record.GetUser(author);
				if (user != null && user.User != null)
				{
					result2 = ((SPMember)user.User).ID;
				}
			}
			if (result2 != -1)
			{
				result = ((!addMember) ? CommunityUtils.GetMembersListItemForUser(record, result2) : CommunityUtils.EnsureUserInMembersList(record, result2));
			}
		}
		return result;
	}

	public static object GetSignificantValue(NGenKeyValuePair<object, object> pair)
	{
		object result = pair.Key;
		if (pair.Value != null && (!(pair.Value is string value) || !string.IsNullOrEmpty(value)))
		{
			result = pair.Value;
		}
		return result;
	}

	public static void HandleBestResponseChange(EventChangeRecord record, SPList list)
	{
		NGenKeyValuePair<int, int> nGenKeyValuePair = ParseAsInt(record[SPBuiltInFieldId.BestAnswerId]);
		int num = 0;
		bool flag = false;
		int num2 = 0;
		int num3 = ParseAsInt(GetSignificantValue(record[SPBuiltInFieldId.ID]));
		if (nGenKeyValuePair.Key == 0 && nGenKeyValuePair.Value != 0)
		{
			num = 1;
			num2 = nGenKeyValuePair.Value;
		}
		else if (nGenKeyValuePair.Key != 0 && nGenKeyValuePair.Value == 0)
		{
			num = -1;
			num2 = nGenKeyValuePair.Key;
		}
		else if (nGenKeyValuePair.Key != 0 && nGenKeyValuePair.Value != 0 && nGenKeyValuePair.Key != nGenKeyValuePair.Value)
		{
			num = 1;
			flag = true;
			num2 = nGenKeyValuePair.Value;
		}
		if (num == 0)
		{
			return;
		}
		SPListItem author = GetAuthor(record, list, num2, addMember: false);
		checked
		{
			if (author == null)
			{
				ULS.SendTraceTag(292110u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "ReputationCommunityEventHandler.HandleEvent: unexpected Member item for the user (none provided).");
			}
			else
			{
				SPListItem val = author;
				int num4 = ParseAsInt(val[CommunitiesConstants.CommunityMembership_NumBestResponses_FieldId]);
				val[CommunitiesConstants.CommunityMembership_NumBestResponses_FieldId] = num4 + num;
				if (!ReputationHelper.ItemsCreatedBySameUser(record, record.GetListItem(list, num2), record.GetListItem(list, num3)) && CommunityReputationConstants.GetAchievementPointSystemEnabled(list))
				{
					AdjustReputationScore(val, num * CommunityReputationConstants.GetPeopleReputationScores(list).Bested);
				}
				record.AddDirtyItem(val);
				if (flag)
				{
					SPListItem author2 = GetAuthor(record, list, nGenKeyValuePair.Key, addMember: false);
					if (author2 != null)
					{
						SPListItem val2 = author2;
						int num5 = ParseAsInt(val2[CommunitiesConstants.CommunityMembership_NumBestResponses_FieldId]);
						val2[CommunitiesConstants.CommunityMembership_NumBestResponses_FieldId] = --num5;
						if (!ReputationHelper.ItemsCreatedBySameUser(record, record.GetListItem(list, nGenKeyValuePair.Key), record.GetListItem(list, num3)) && CommunityReputationConstants.GetAchievementPointSystemEnabled(list))
						{
							AdjustReputationScore(val2, -CommunityReputationConstants.GetPeopleReputationScores(list).Bested);
						}
						record.AddDirtyItem(val2);
					}
				}
			}
			if (num3 == 0)
			{
				ULS.SendTraceTag(139273u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "ReputationCommunityEventHandler.HandleEvent: unexpected item (none provided).");
				return;
			}
			SPListItem listItem = record.GetListItem(list, num3);
			if (listItem == null)
			{
				ULS.SendTraceTag(139274u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "ReputationCommunityEventHandler.HandleEvent: unexpected item (none provided).");
				return;
			}
			SPListItem val3 = listItem;
			val3[CommunitiesConstants.ContentReputation_Popularity_FieldId] = ReputationHelper.CalculatePopularity(val3);
			record.AddDirtyItem(val3);
		}
	}

	public static int ParseAsInt(object obj)
	{
		int num = 0;
		bool flag = false;
		try
		{
			num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			flag = true;
		}
		catch (FormatException)
		{
			num = 0;
		}
		catch (InvalidCastException)
		{
			num = 0;
		}
		catch (OverflowException)
		{
			num = 0;
		}
		if (!flag)
		{
			ULS.SendTraceTag(137439u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "BaseCommunityEventHandler.ParseAsInt: unexpected value to be converted: " + obj.ToString());
		}
		return num;
	}

	public static bool ParseAsDateTime(object obj, out DateTime convertedValue)
	{
		bool flag = false;
		convertedValue = DateTime.MinValue;
		try
		{
			convertedValue = Convert.ToDateTime(obj, CultureInfo.InvariantCulture);
			flag = true;
		}
		catch (FormatException)
		{
			convertedValue = DateTime.MinValue;
		}
		catch (InvalidCastException)
		{
			convertedValue = DateTime.MinValue;
		}
		if (!flag)
		{
			ULS.SendTraceTag(137440u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "BaseCommunityEventHandler.ParseAsDateTime: unexpected value to be converted: " + obj.ToString());
		}
		return flag;
	}

	public static string ParseAsString(object obj)
	{
		string empty = string.Empty;
		bool flag = false;
		try
		{
			empty = Convert.ToString(obj, CultureInfo.InvariantCulture);
			flag = true;
		}
		catch (FormatException)
		{
			empty = string.Empty;
		}
		catch (InvalidCastException)
		{
			empty = string.Empty;
		}
		catch (OverflowException)
		{
			empty = string.Empty;
		}
		if (!flag)
		{
			ULS.SendTraceTag(791060u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "BaseCommunityEventHandler.ParseAsString: unexpected value to be converted: " + obj.ToString());
		}
		return empty;
	}

	public static NGenKeyValuePair<int, int> ParseAsInt(NGenKeyValuePair<object, object> pair)
	{
		return new NGenKeyValuePair<int, int>(ParseAsInt(pair.Key), ParseAsInt(pair.Value));
	}

	protected static NGenKeyValuePair<string, string> ParseAsString(NGenKeyValuePair<object, object> pair)
	{
		return new NGenKeyValuePair<string, string>(Convert.ToString(pair.Key, CultureInfo.InvariantCulture), Convert.ToString(pair.Value, CultureInfo.InvariantCulture));
	}

	protected static void AddLevelChangeNotificationIfRequired(SPListItem memberItem, int oldScore, int newScore)
	{
		if (CommunityUtils.IsMemberActive(memberItem) && oldScore < newScore)
		{
			int reputationLevel = ReputationHelper.GetReputationLevel(memberItem.ParentList.RootFolder.Properties, oldScore);
			int reputationLevel2 = ReputationHelper.GetReputationLevel(memberItem.ParentList.RootFolder.Properties, newScore);
			if (reputationLevel < reputationLevel2)
			{
				FeedNotificationUtils.AddCommunityLevelChangeNotification(memberItem.ParentList.ParentWeb, memberItem, reputationLevel2);
			}
		}
	}

	internal static void AdjustReputationScore(SPListItem memberItem, int adjustment)
	{
		int num = Math.Abs(ParseAsInt(memberItem[CommunitiesConstants.CommunityMembership_ReputationScore_FieldId]));
		checked
		{
			int num2 = num + adjustment;
			num2 = ((!CommunityUtils.IsMemberActive(memberItem)) ? Math.Min(-1, -num2) : Math.Max(0, num2));
			memberItem[CommunitiesConstants.CommunityMembership_ReputationScore_FieldId] = num2;
			AddLevelChangeNotificationIfRequired(memberItem, num, num2);
		}
	}
}
