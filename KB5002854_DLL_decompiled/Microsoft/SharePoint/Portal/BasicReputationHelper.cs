using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal;

internal static class BasicReputationHelper
{
	private const int ERROR_CHECKOUT_REQUIRED = -2147024738;

	private const int ERROR_DOCUMENTLOCKED = -2130575306;

	private const int ERROR_CHECKED_OUT = -2130245362;

	internal static bool EnsureReputation(SPListItem item)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool upgradePerformed = false;
		SPList list = item.ParentList;
		string experience = GetExperience(list, addProperty: false);
		if (string.IsNullOrEmpty(experience))
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Expected O, but got Unknown
					SPSite val2 = new SPSite(list.ParentWeb.Url);
					try
					{
						SPWeb val3 = val2.OpenWeb();
						try
						{
							SPList list2 = val3.Lists[list.ID];
							EnableReputation(list2, "Ratings", upgrade: true);
							upgradePerformed = true;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		return upgradePerformed;
	}

	internal static void EnableReputation(SPList list, string experience, bool upgrade = false)
	{
		//IL_0326: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Invalid comparison between Unknown and I4
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Invalid comparison between Unknown and I4
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Invalid comparison between Unknown and I4
		List<SPField> list2 = new List<SPField>();
		SPField val = null;
		string empty = string.Empty;
		foreach (NGenKeyValuePair<Guid, string> reputationAllField in RatingsFeatureConstants.reputationAllFields)
		{
			bool flag = false;
			empty = EnsureField(list, reputationAllField.Key);
			val = list.Fields.GetFieldByInternalName(empty);
			if (val != null)
			{
				if (reputationAllField.Value == experience && reputationAllField.Key != RatingsFeatureConstants.RatingsFieldGuid_RatingCount)
				{
					list2.Add(val);
				}
				if ((reputationAllField.Key == CommunitiesConstants.ContentReputation_LikesCount_FieldId || reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_AverageRating) && string.IsNullOrEmpty(val.JSLink))
				{
					val.JSLink = "sp.ui.reputation.js";
					flag = true;
				}
				if ((experience == "Likes" && reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_AverageRating) || (experience == "Ratings" && reputationAllField.Key == CommunitiesConstants.ContentReputation_LikesCount_FieldId))
				{
					val.ShowInDisplayForm = false;
					flag = true;
				}
				else if ((experience == "Likes" && reputationAllField.Key == CommunitiesConstants.ContentReputation_LikesCount_FieldId) || (experience == "Ratings" && reputationAllField.Key == RatingsFeatureConstants.RatingsFieldGuid_AverageRating))
				{
					val.ShowInDisplayForm = true;
					flag = true;
				}
				if (upgrade)
				{
					flag = UpgradeField(val);
				}
				if (flag)
				{
					val.Update();
				}
			}
		}
		List<SPView> list3 = new List<SPView>();
		if ((int)list.BaseTemplate == 108 || (int)list.BaseTemplate == 301)
		{
			foreach (SPView item in (SPBaseCollection)list.Views)
			{
				SPView val2 = item;
				if ((int)list.BaseTemplate != 108 || !(val2.BaseViewID == "1"))
				{
					list3.Add(val2);
				}
			}
		}
		else
		{
			list3.Add(list.Views[list.DefaultView.ID]);
		}
		foreach (SPView item2 in list3)
		{
			bool flag2 = false;
			List<string> list4 = new List<string>();
			foreach (SPField item3 in list2)
			{
				if (!item2.ViewFields.Exists(item3.InternalName))
				{
					item2.ViewFields.Add(item3.InternalName);
					flag2 = true;
				}
				if (item3.Id == CommunitiesConstants.ContentReputation_LikedBy_FieldId || item3.Id == RatingsFeatureConstants.RatingsFieldGuid_RatedBy || item3.Id == RatingsFeatureConstants.RatingsFieldGuid_Ratings)
				{
					list4.Add(item3.InternalName);
				}
			}
			try
			{
				if (flag2)
				{
					item2.Update();
					flag2 = false;
				}
				if (list4.Count > 0)
				{
					SetViewFieldAttribute(item2, list4.ToArray(), "Explicit", bool.TrueString.ToUpperInvariant());
					item2.Update();
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (ex2.ErrorCode == -2147024738 || ex2.ErrorCode == -2130575306 || ex2.ErrorCode == -2130245362)
				{
					ULS.SendTraceTag(2742028u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "BasicReputationHelper.EnableReputation: Skipping adding Rating fields to view: {0} because of exception: {1}", item2.Url, ex2);
					continue;
				}
				throw;
			}
		}
		SetExperience(list, experience);
	}

	internal static string GetExperience(SPList list, bool addProperty)
	{
		string text = string.Empty;
		if (list.RootFolder.Properties.ContainsKey("Ratings_VotingExperience"))
		{
			text = list.RootFolder.Properties["Ratings_VotingExperience"].ToString();
		}
		else if (addProperty)
		{
			list.RootFolder.Properties.Add("Ratings_VotingExperience", text);
		}
		return text;
	}

	internal static void SetExperience(SPList list, string experience, bool skipIfExists = false)
	{
		string experience2 = GetExperience(list, addProperty: true);
		if ((!skipIfExists || string.IsNullOrEmpty(experience2)) && experience != experience2)
		{
			bool allowUnsafeUpdates = list.ParentWeb.AllowUnsafeUpdates;
			list.ParentWeb.AllowUnsafeUpdates = true;
			try
			{
				list.RootFolder.Properties["Ratings_VotingExperience"] = experience;
				list.RootFolder.Update();
			}
			finally
			{
				list.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	internal static void SetViewFieldAttribute(SPView view, string[] fieldNames, string attributeName, string attributeValue)
	{
		string text = string.Empty;
		if (view != null)
		{
			text = view.GetViewXml();
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
			xmlTextReader.DtdProcessing = DtdProcessing.Parse;
			xmlDocument.Load(xmlTextReader);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(2495170u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "ReputationHelper.SetViewFieldAttribute: View xml parse error: " + ex.Message);
		}
		foreach (string text2 in fieldNames)
		{
			XmlNode xmlNode = xmlDocument.SelectSingleNode("View/ViewFields/FieldRef[@Name=\"" + text2 + "\"]");
			if (xmlNode != null)
			{
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(attributeName);
				xmlAttribute.Value = attributeValue;
				xmlNode.Attributes.SetNamedItem(xmlAttribute);
			}
		}
		view.SetViewXml(xmlDocument.OuterXml);
	}

	private static string EnsureField(SPList list, Guid fieldID)
	{
		SPFieldCollection fields = list.Fields;
		SPFieldCollection availableFields = list.ParentWeb.AvailableFields;
		SPField val = null;
		string empty = string.Empty;
		val = availableFields[fieldID];
		if (!fields.Contains(fieldID))
		{
			return fields.AddFieldAsXml(val.SchemaXmlWithResourceTokens, false, (SPAddFieldOptions)12);
		}
		return val.InternalName;
	}

	private static bool UpgradeField(SPField field)
	{
		bool result = false;
		if (field.Id == RatingsFeatureConstants.RatingsFieldGuid_AverageRating || field.Id == RatingsFeatureConstants.RatingsFieldGuid_RatingCount || field.Id == CommunitiesConstants.ContentReputation_LikesCount_FieldId)
		{
			if (field.ShowInEditForm == true)
			{
				field.ShowInEditForm = false;
			}
			if (field.ShowInDisplayForm == true)
			{
				field.ShowInDisplayForm = false;
			}
			string text = "$Resources:spscore,Ratings_FieldsGroup_15";
			if (string.Compare(field.Group, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				field.Group = text;
			}
			if (field.Id == CommunitiesConstants.ContentReputation_LikesCount_FieldId)
			{
				if (field.ReadOnlyField)
				{
					field.ReadOnlyField = false;
				}
				if (field.Hidden)
				{
					field.Hidden = false;
				}
				if (field.ShowInNewForm == true)
				{
					field.ShowInNewForm = false;
				}
			}
			result = true;
		}
		return result;
	}
}
