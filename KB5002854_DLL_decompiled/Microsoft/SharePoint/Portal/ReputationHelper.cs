using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal static class ReputationHelper
{
	internal static void DisableReputation(SPList list)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		HideAllReputationFields(list);
		SetExperience(list, string.Empty);
		if ((int)list.BaseTemplate != 108)
		{
			return;
		}
		List<SPView> list2 = new List<SPView>();
		foreach (SPView item2 in (SPBaseCollection)list.Views)
		{
			SPView item = item2;
			list2.Add(item);
		}
		FunctionalityEnablers.RemoveFieldsFromViews(new Guid[4]
		{
			CommunitiesConstants.ContentReputation_Popularity_FieldId,
			CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId,
			CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId,
			CommunitiesConstants.ContentReputation_LastRatedOrLikedBy_FieldId
		}, list, list2);
		CommunityUtils.RemoveEventReceiver(list, typeof(CommunityEventReceiver).FullName);
		foreach (SPView item3 in list2)
		{
			if (item3.JSLink != null)
			{
				item3.JSLink = item3.JSLink.Replace("|sp.ui.communities.js", "");
			}
			item3.Update();
		}
	}

	internal static bool ContainsFields(SPList list, List<NGenKeyValuePair<Guid, string>> fields)
	{
		bool result = true;
		SPField val = null;
		foreach (NGenKeyValuePair<Guid, string> field in fields)
		{
			val = FunctionalityEnablers.TryGetField(list.Fields, field.Key);
			if (val == null)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	internal static Control FindNestedControl(string controlID, Control rootControl)
	{
		if (rootControl.ID == controlID)
		{
			return rootControl;
		}
		foreach (Control control2 in rootControl.Controls)
		{
			Control control = FindNestedControl(controlID, control2);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	internal static void EnableReputation(SPList list, string experience, bool upgrade = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		BasicReputationHelper.EnableReputation(list, experience, upgrade);
		if ((int)list.BaseTemplate != 108)
		{
			return;
		}
		SPContentType val = list.ContentTypes[list.ContentTypes.BestMatch(SPBuiltInContentTypeId.Discussion)];
		List<SPView> list2 = new List<SPView>();
		SPView val2 = null;
		foreach (SPView item in (SPBaseCollection)list.Views)
		{
			SPView val3 = item;
			if (val3.BaseViewID == "1")
			{
				if (!string.IsNullOrEmpty(val3.JSLink))
				{
					val2 = val3;
				}
			}
			else
			{
				list2.Add(val3);
			}
		}
		if (val2 != null)
		{
			val2.JSLink = "";
			val2.Update();
		}
		FunctionalityEnablers.AddFields(new Guid[4]
		{
			CommunitiesConstants.ContentReputation_Popularity_FieldId,
			CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId,
			CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId,
			CommunitiesConstants.ContentReputation_LastRatedOrLikedBy_FieldId
		}, list, (SPContentType[])(object)new SPContentType[1] { val }, list2);
		FunctionalityEnablers.EnsureEventReceivers(list);
		foreach (SPView item2 in list2)
		{
			if (item2.JSLink != null)
			{
				item2.JSLink += "|sp.ui.communities.js";
			}
			else
			{
				item2.JSLink = "sp.ui.communities.js";
			}
			item2.Update();
		}
		val.Update();
	}

	internal static void SwitchReputation(SPList list, string newExperience, string oldExperience)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Invalid comparison between Unknown and I4
		List<SPView> list2 = new List<SPView>();
		if ((int)list.BaseTemplate == 108 || (int)list.BaseTemplate == 301)
		{
			foreach (SPView item in (SPBaseCollection)list.Views)
			{
				SPView val = item;
				if ((int)list.BaseTemplate != 108 || !(val.BaseViewID == "1"))
				{
					list2.Add(val);
				}
			}
		}
		else
		{
			list2.Add(list.Views[list.DefaultView.ID]);
		}
		SPField val2 = null;
		foreach (SPView item2 in list2)
		{
			bool flag = false;
			List<string> list3 = new List<string>();
			foreach (NGenKeyValuePair<Guid, string> reputationAllField in RatingsFeatureConstants.reputationAllFields)
			{
				bool flag2 = false;
				val2 = FunctionalityEnablers.TryGetField(list.Fields, reputationAllField.Key);
				if (val2 == null)
				{
					continue;
				}
				if (reputationAllField.Value == newExperience && (reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_AverageRating || reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_RatedBy || reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_Ratings || reputationAllField.Key == CommunitiesConstants.ContentReputation_LikesCount_FieldId || reputationAllField.Key == CommunitiesConstants.ContentReputation_LikedBy_FieldId) && !item2.ViewFields.Exists(val2.InternalName))
				{
					item2.ViewFields.Add(val2.InternalName);
					flag = true;
					if (reputationAllField.Key == CommunitiesConstants.ContentReputation_LikesCount_FieldId || reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_AverageRating)
					{
						if (string.IsNullOrEmpty(val2.JSLink))
						{
							val2.JSLink = "sp.ui.reputation.js";
							flag2 = true;
						}
						if (val2.ShowInDisplayForm == false)
						{
							val2.ShowInDisplayForm = true;
							flag2 = true;
						}
					}
					if (val2.Id == CommunitiesConstants.ContentReputation_LikedBy_FieldId || val2.Id == RatingsFeatureConstants.RatingsFieldGuid_RatedBy || val2.Id == RatingsFeatureConstants.RatingsFieldGuid_Ratings)
					{
						list3.Add(val2.InternalName);
					}
				}
				else if (reputationAllField.Value == oldExperience && item2.ViewFields.Exists(val2.InternalName))
				{
					if ((reputationAllField.Key == CommunitiesConstants.ContentReputation_LikesCount_FieldId || reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_AverageRating) && val2.ShowInDisplayForm == true)
					{
						val2.ShowInDisplayForm = false;
						flag2 = true;
					}
					item2.ViewFields.Delete(val2.InternalName);
					flag = true;
				}
				if (flag2)
				{
					val2.Update();
				}
			}
			if (flag)
			{
				item2.Update();
			}
			if (list3.Count > 0)
			{
				SetViewFieldAttribute(item2, list3.ToArray(), "Explicit", bool.TrueString.ToUpperInvariant());
				item2.Update();
			}
		}
		for (int i = 0; i < ((SPBaseCollection)list.Views).Count; i = checked(i + 1))
		{
			SPView val3 = list.Views[i];
			if ((int)list.BaseTemplate != 108 || !(val3.BaseViewID == "1"))
			{
				if (val3.JSLink != null)
				{
					val3.JSLink += "|sp.ui.communities.js";
				}
				val3.Update();
			}
		}
		SetExperience(list, newExperience);
	}

	internal static string GetExperience(SPList list, bool addProperty)
	{
		return BasicReputationHelper.GetExperience(list, addProperty);
	}

	internal static void SetExperience(SPList list, string experience, bool skipIfExists = false)
	{
		BasicReputationHelper.SetExperience(list, experience, skipIfExists);
	}

	internal static void SetViewFieldAttribute(SPView view, string[] fieldNames, string attributeName, string attributeValue)
	{
		BasicReputationHelper.SetViewFieldAttribute(view, fieldNames, attributeName, attributeValue);
	}

	internal static bool ItemCreatedByUser(EventChangeRecord record, SPListItem item, SPUser user)
	{
		bool result = false;
		if (user != null)
		{
			SPFieldUserValue user2 = record.GetUser(item[SPBuiltInFieldId.Author].ToString());
			if (user2 != null && user2.User != null)
			{
				result = ((SPMember)user).ID == ((SPMember)user2.User).ID;
			}
		}
		return result;
	}

	internal static bool ItemCreatedByUser(EventChangeRecord record, SPList list, int itemId, SPUser user)
	{
		bool result = false;
		if (itemId != 0)
		{
			SPListItem itemById = list.GetItemById(itemId);
			if (itemById != null)
			{
				result = ItemCreatedByUser(record, itemById, user);
			}
		}
		return result;
	}

	internal static bool ItemsCreatedBySameUser(EventChangeRecord record, SPListItem item1, SPListItem item2)
	{
		bool result = false;
		if (item1 != null && item2 != null)
		{
			SPFieldUserValue user = record.GetUser(item1[SPBuiltInFieldId.Author].ToString());
			SPFieldUserValue user2 = record.GetUser(item2[SPBuiltInFieldId.Author].ToString());
			if (user != null && user.User != null && user2 != null && user2.User != null)
			{
				result = ((SPMember)user.User).ID == ((SPMember)user2.User).ID;
			}
		}
		return result;
	}

	internal static bool ItemsCreatedBySameUser(EventChangeRecord record, string replyAuthor, SPListItem topic)
	{
		bool result = false;
		SPFieldUserValue user = record.GetUser(replyAuthor);
		if (user != null && user.User != null && topic != null)
		{
			SPFieldUserValue user2 = record.GetUser(topic[SPBuiltInFieldId.Author].ToString());
			if (user2 != null && user2.User != null)
			{
				result = ((SPMember)user.User).ID == ((SPMember)user2.User).ID;
			}
		}
		return result;
	}

	internal static double CalculatePopularity(SPListItem item)
	{
		int num = 0;
		if (((SPItem)item).Fields.Contains(CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId))
		{
			num = BaseCommunityEventHandler.ParseAsInt(item[CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId]);
		}
		int num2 = 0;
		if (((SPItem)item).Fields.Contains(CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId))
		{
			num2 = BaseCommunityEventHandler.ParseAsInt(item[CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId]);
		}
		int num3 = 0;
		if (item.Folder != null)
		{
			num3 = item.Folder.ItemCount;
		}
		double num4 = 1.0;
		if (((SPItem)item).Fields.Contains(SPBuiltInFieldId.Created) && BaseCommunityEventHandler.ParseAsDateTime(item[SPBuiltInFieldId.Created], out var convertedValue))
		{
			SPUser currentUser = item.Web.CurrentUser;
			SPTimeZone val = ((currentUser != null && currentUser.RegionalSettings != null) ? currentUser.RegionalSettings.TimeZone : item.Web.RegionalSettings.TimeZone);
			DateTime dateTime = ((val != null) ? val.LocalTimeToUTC(convertedValue) : convertedValue);
			DateTime dateTime2 = ((val != null) ? val.LocalTimeToUTC(item.Web.Created) : item.Web.Created);
			double totalDays = (dateTime - dateTime2).TotalDays;
			num4 = ((totalDays < 1.0) ? 1.0 : totalDays);
		}
		int num5 = checked(num + num2 + 5 * num3);
		return ((num5 > 0) ? Math.Log10(num5) : 0.0) + 0.05 * num4;
	}

	private static void HideAllReputationFields(SPList list)
	{
		bool flag = false;
		SPView val = null;
		for (int i = 0; i < ((SPBaseCollection)list.Views).Count; i = checked(i + 1))
		{
			val = list.Views[i];
			SPField val2 = null;
			foreach (NGenKeyValuePair<Guid, string> reputationAllField in RatingsFeatureConstants.reputationAllFields)
			{
				val2 = FunctionalityEnablers.TryGetField(list.Fields, reputationAllField.Key);
				if (val2 != null && val.ViewFields.Exists(val2.InternalName))
				{
					if ((reputationAllField.Key == CommunitiesConstants.ContentReputation_LikesCount_FieldId || reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_AverageRating) && val2.ShowInDisplayForm == true)
					{
						val2.ShowInDisplayForm = false;
						val2.Update();
					}
					val.ViewFields.Delete(val2.InternalName);
					flag = true;
				}
			}
			if (flag)
			{
				val.Update();
				flag = false;
			}
		}
	}

	private static int[] GetReputationLevels(Hashtable properties)
	{
		int[] array = new int[5]
		{
			CommunitiesConstants.PeopleReputation_Level1,
			CommunitiesConstants.PeopleReputation_Level2,
			CommunitiesConstants.PeopleReputation_Level3,
			CommunitiesConstants.PeopleReputation_Level4,
			CommunitiesConstants.PeopleReputation_Level5
		};
		if (properties != null && properties.ContainsKey(CommunitiesConstants.levelThresholds))
		{
			string text = properties[CommunitiesConstants.levelThresholds] as string;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(';');
				if (array2 != null && array2.Length == 5)
				{
					for (int i = 0; i < 5; i = checked(i + 1))
					{
						if (int.TryParse(array2[i], out var result))
						{
							array[i] = result;
						}
					}
				}
			}
		}
		return array;
	}

	internal static int GetReputationLevel(Hashtable properties, int reputation)
	{
		int result = 0;
		int[] reputationLevels = GetReputationLevels(properties);
		if (reputation > reputationLevels[4])
		{
			result = 5;
		}
		else if (reputation > reputationLevels[3])
		{
			result = 4;
		}
		else if (reputation > reputationLevels[2])
		{
			result = 3;
		}
		else if (reputation > reputationLevels[1])
		{
			result = 2;
		}
		else if (reputation > reputationLevels[0])
		{
			result = 1;
		}
		return result;
	}
}
