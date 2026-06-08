using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal static class FunctionalityEnablers
{
	public enum CommunityListType
	{
		None,
		DiscussionsList,
		CategoriesList,
		MembersList,
		BadgesList,
		AbuseReportsList
	}

	public static CommunityListType GetCommunityListType(SPListItem item)
	{
		CommunityListType result = CommunityListType.None;
		if (item.ParentList.TemplateFeatureId == CommunitiesConstants.DiscussionBoardList_FeatureId)
		{
			result = CommunityListType.DiscussionsList;
		}
		else if (item.ParentList.TemplateFeatureId == CommunitiesConstants.CategoriesList_FeatureId)
		{
			result = CommunityListType.CategoriesList;
		}
		else if (item.ParentList.TemplateFeatureId == CommunitiesConstants.MembersList_FeatureId)
		{
			result = CommunityListType.MembersList;
		}
		else if (item.ParentList.TemplateFeatureId == CommunitiesConstants.CustomList_FeatureId)
		{
			result = CommunityListType.BadgesList;
		}
		else if (item.ParentList.TemplateFeatureId == CommunitiesConstants.AbuseReportsList_FeatureId)
		{
			result = CommunityListType.AbuseReportsList;
		}
		return result;
	}

	public static SPList GetCommunityList(SPWeb parentWeb, CommunityListType listType, bool bLogError = true)
	{
		return GetKnownList(parentWeb, GetCommunityListPath(parentWeb, listType), bLogError);
	}

	public static string GetCommunityListRelativePath(SPWeb parentWeb, CommunityListType listType)
	{
		return GetKnownListRelativePath(parentWeb, GetCommunityListPath(parentWeb, listType));
	}

	private static SPList GetKnownList(SPWeb parentWeb, string listPath, bool bLogError = true)
	{
		SPList val = null;
		string knownListRelativePath = GetKnownListRelativePath(parentWeb, listPath);
		string text = SPUrlUtility.CombineUrl(parentWeb.Url, knownListRelativePath);
		val = TryGetList(parentWeb, text);
		if (bLogError && val == null)
		{
			ULS.SendTraceTag(1598744u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, "CommunitySiteFeatureReceiver.GetKnownList failed to find list at: {0}", text);
		}
		return val;
	}

	private static string GetCommunityListPath(SPWeb parentWeb, CommunityListType listType)
	{
		string text = string.Empty;
		switch (listType)
		{
		case CommunityListType.DiscussionsList:
			text = "$Resources:spscore,communityDiscussions_Folder";
			break;
		case CommunityListType.MembersList:
			text = "$Resources:spscore,members_Folder";
			break;
		case CommunityListType.CategoriesList:
			text = "$Resources:spscore,categories_Folder";
			break;
		case CommunityListType.BadgesList:
			text = "$Resources:spscore,badges_Folder";
			break;
		case CommunityListType.AbuseReportsList:
			text = "$Resources:spscore,abuseReports_Folder";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			return SPUtility.GetLocalizedString(text, (string)null, parentWeb.Language);
		}
		return null;
	}

	private static string GetKnownListRelativePath(SPWeb parentWeb, string listPath)
	{
		return SPUrlUtility.CombineUrl(SPUtility.GetLocalizedString("$Resources:core,lists_Folder", (string)null, parentWeb.Language), listPath);
	}

	public static SPList EnsureCommunityList(SPWeb parentWeb, CommunityListType listType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Guid guid = Guid.Empty;
		LocStringId val = (LocStringId)0;
		SPList communityList = GetCommunityList(parentWeb, listType, bLogError: false);
		if (communityList == null)
		{
			switch (listType)
			{
			case CommunityListType.DiscussionsList:
				guid = CommunitiesConstants.DiscussionBoardList_FeatureId;
				val = (LocStringId)8100;
				break;
			case CommunityListType.MembersList:
				guid = CommunitiesConstants.MembersList_FeatureId;
				val = (LocStringId)8105;
				break;
			case CommunityListType.CategoriesList:
				return CreateCategoryList(parentWeb);
			case CommunityListType.AbuseReportsList:
				guid = CommunitiesConstants.AbuseReportsList_FeatureId;
				val = (LocStringId)8106;
				break;
			case CommunityListType.BadgesList:
				return CreateBadgesList(parentWeb);
			}
			if (Guid.Empty != guid)
			{
				try
				{
					if (parentWeb.Features[guid] != null)
					{
						parentWeb.Features.Remove(guid, true);
					}
					parentWeb.Features.Add(guid, true);
				}
				catch (InvalidOperationException)
				{
				}
				communityList = GetCommunityList(parentWeb, listType);
				if (communityList == null)
				{
					ULS.SendTraceTag(4456655u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, "FunctionalityEnablers.EnsureCommunityList failed to ensure list: {0}", Enum.GetName(typeof(CommunityListType), listType));
					throw new SPException(StringResourceManager.GetString(val));
				}
			}
		}
		return communityList;
	}

	private static SPList CreateCategoryList(SPWeb parentWeb)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		SPFeature val = parentWeb.Features[CommunitiesConstants.CategoriesList_FeatureId];
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8102));
		}
		Guid guid = parentWeb.Lists.Add("$Resources:spscore,CategoriesListInstance_Title", "$Resources:spscore,CategoriesListInstance_Desc", GetCommunityListRelativePath(parentWeb, CommunityListType.CategoriesList), CommunitiesConstants.CategoriesList_FeatureId.ToString(), CommunitiesConstants.CategoriesList_TemplateType, "100", (QuickLaunchOptions)0);
		SPList val2 = parentWeb.Lists[guid];
		SPField val3 = TryGetField(val2.Fields, SPBuiltInFieldId.Title);
		SPField val4 = TryGetField(val2.Fields, CommunitiesConstants.CategoriesList_Desc_FieldId);
		SPField val5 = TryGetField(val2.Fields, CommunitiesConstants.CategoriesList_Image_FieldId);
		if (val3 == null || val4 == null || val5 == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8103));
		}
		val3.Title = "$Resources:spscore,CategoriesList_TitleFieldName";
		val3.Description = "$Resources:spscore,CategoriesList_TitleFieldDescription";
		val4.Description = "$Resources:spscore,CategoriesList_DescFieldDescription";
		val5.Description = "$Resources:spscore,CategoriesList_ImageFieldDescription";
		val3.Update();
		val4.Update();
		val5.Update();
		ULS.SendTraceTag(139330u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FunctionalityEnablers.CreateCategoryList: Categories List Created");
		return val2;
	}

	public static void EnableCommunityDiscussionListJsLink(SPWeb web)
	{
		SPList communityList = GetCommunityList(web, CommunityListType.DiscussionsList);
		SPViewCollection views = communityList.Views;
		for (int i = 0; i < ((SPBaseCollection)views).Count; i = checked(i + 1))
		{
			SPView val = views[i];
			if (!string.IsNullOrEmpty(val.JSLink))
			{
				val.JSLink += "|sp.ui.communities.js";
				val.Update();
			}
		}
	}

	public static void AddCategoriesFields(SPList parentList, SPContentType[] contentTypes, SPView[] views, SPList categoriesList, out SPFieldLookup categoriesField)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPFieldCollection availableFields = parentWeb.AvailableFields;
		SPField val = TryGetField(availableFields, CommunitiesConstants.Categories_CategoriesLookup_FieldId);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		categoriesField = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
		if (categoriesField == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8104));
		}
		if (!parentList.Fields.Contains(((SPField)categoriesField).Id))
		{
			categoriesField.LookupList = categoriesList.ID.ToString();
			((SPField)categoriesField).Required = true;
			parentList.Fields.Add((SPField)(object)categoriesField);
		}
		AddFieldToContentTypes(contentTypes, (SPField)(object)categoriesField);
		AddFieldToViews(views, (SPField)(object)categoriesField);
	}

	public static void SetupCategoriesListProperties(SPWeb web, SPList categoriesList)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Hashtable properties = categoriesList.RootFolder.Properties;
		if (properties == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ItemGone", new object[0]));
		}
		properties["CategoryPageName"] = StringResourceManager.GetStringWithCultureInfo((LocStringId)8165, web.UICulture);
		categoriesList.FetchPropertyBagForListView = true;
		categoriesList.RootFolder.Update();
		categoriesList.Update();
	}

	public static void AddTopicPageUrlField(SPList parentList, SPContentType[] contentTypes)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPField val = TryGetField(parentWeb.AvailableFields, new Guid("F841E7C6-0491-449f-86DF-9DAE475E2132"));
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		if (val != null)
		{
			if (!parentList.Fields.Contains(val.Id))
			{
				string text = parentList.Fields.Add(val);
				val = parentList.Fields.GetFieldByInternalName(text);
			}
			AddFieldToContentTypes(contentTypes, val);
		}
	}

	public static Guid AddDiscussionListIndex(SPList parentList, Guid primaryFieldID, Guid secondaryFieldID)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SPFieldCollection fields = parentList.Fields;
		SPField val = TryGetField(fields, primaryFieldID);
		SPField val2 = TryGetField(fields, secondaryFieldID);
		if (val == null || val2 == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		return EnsureCompositeIndex(parentList, val, val2);
	}

	public static void EnsureCommunityPageNameProperties(SPWeb web, SPList discussionList, SPList membersList)
	{
		discussionList.RootFolder.Properties["CategoryPage"] = StringResourceManager.GetStringWithCultureInfo((LocStringId)8165, web.UICulture);
		discussionList.RootFolder.Properties["HomePage"] = StringResourceManager.GetStringWithCultureInfo((LocStringId)8168, web.UICulture);
		discussionList.RootFolder.Properties["TopicPage"] = StringResourceManager.GetStringWithCultureInfo((LocStringId)8164, web.UICulture);
		membersList.RootFolder.Properties["MembersPage"] = StringResourceManager.GetStringWithCultureInfo((LocStringId)8167, web.UICulture);
	}

	public static void AddMembersFields(SPList parentList, SPContentType[] contentTypes, SPList membersList)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPFieldCollection availableFields = parentWeb.AvailableFields;
		SPField val = TryGetField(availableFields, CommunitiesConstants.Members_MemberLookup_FieldId);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
		if (!parentList.Fields.Contains(((SPField)val2).Id))
		{
			val2.LookupList = membersList.ID.ToString();
			((SPField)val2).Indexed = true;
			val2.RelationshipDeleteBehavior = (SPRelationshipDeleteBehavior)2;
			parentList.Fields.Add((SPField)(object)val2);
		}
		else
		{
			UpdateMemberField(parentList, required: true);
		}
		AddFieldToContentTypes(contentTypes, (SPField)(object)val2);
	}

	public static void UpdateMemberField(SPList parentList, bool required)
	{
		SPField val = parentList.Fields[CommunitiesConstants.Members_MemberLookup_FieldId];
		if (val != null)
		{
			SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
			val2.RelationshipDeleteBehavior = (SPRelationshipDeleteBehavior)(required ? 2 : 0);
			val.Update();
		}
	}

	public static void AddAbuseReportsFields(SPList parentList, SPContentType[] contentTypes, SPList abuseReportsList)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPFieldCollection availableFields = parentWeb.AvailableFields;
		SPField val = TryGetField(availableFields, CommunitiesConstants.AbuseReports_TitleOrBody_FieldId);
		if (!parentList.Fields.Contains(val.Id))
		{
			parentList.Fields.Add(val);
		}
		AddFieldToContentTypes(contentTypes, val);
		SPField val2 = TryGetField(availableFields, CommunitiesConstants.AbuseReports_Count_FieldId);
		if (!parentList.Fields.Contains(val.Id))
		{
			parentList.Fields.Add(val2);
		}
		AddFieldToContentTypes(contentTypes, val2);
		SPField val3 = TryGetField(availableFields, CommunitiesConstants.AbuseReports_Lookup_FieldId);
		if (val3 == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		SPFieldLookup val4 = (SPFieldLookup)(object)((val3 is SPFieldLookup) ? val3 : null);
		if (!parentList.Fields.Contains(((SPField)val4).Id))
		{
			val4.LookupList = abuseReportsList.ID.ToString();
			parentList.Fields.Add((SPField)(object)val4);
		}
		AddFieldToContentTypes(contentTypes, (SPField)(object)val4);
		FixUpSecondaryLookupToLookupList(parentList, abuseReportsList, CommunitiesConstants.AbuseReports_Comments_FieldId, CommunitiesConstants.AbuseReportsCommentsLookupFieldName, CommunitiesConstants.AbuseReports_Lookup_FieldId, contentTypes);
		FixUpSecondaryLookupToLookupList(parentList, abuseReportsList, CommunitiesConstants.AbuseReports_Reporter_FieldId, CommunitiesConstants.AbuseReportsReporterLookupFieldName, CommunitiesConstants.AbuseReports_Lookup_FieldId, contentTypes);
	}

	private static void FixUpSecondaryLookupToLookupList(SPList parentList, SPList lookupList, Guid lookupFieldId, string secondaryFieldName, Guid primaryFieldId, SPContentType[] contentTypes)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		string text = parentList.Fields.AddDependentLookup(secondaryFieldName, primaryFieldId);
		SPField fieldByInternalName = parentList.Fields.GetFieldByInternalName(text);
		SPFieldLookup val = (SPFieldLookup)(object)((fieldByInternalName is SPFieldLookup) ? fieldByInternalName : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		SPField val2 = TryGetField(lookupList.Fields, lookupFieldId);
		if (val2 == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		((SPField)val).AllowDeletion = false;
		val.LookupField = val2.InternalName;
		((SPField)val).Hidden = true;
		((SPField)val).Update();
		AddFieldToContentTypes(contentTypes, (SPField)(object)val);
	}

	public static void EnableDisableAbuseReports(SPWeb web, bool bEnable)
	{
		SPList communityList = GetCommunityList(web, CommunityListType.DiscussionsList);
		SPViewCollection views = communityList.Views;
		SPField[] fields = (SPField[])(object)new SPField[4]
		{
			communityList.Fields.GetFieldByInternalName(CommunitiesConstants.AbuseReportsCountFieldName),
			communityList.Fields.GetFieldByInternalName(CommunitiesConstants.AbuseReportsLookupFieldName),
			communityList.Fields.GetFieldByInternalName(CommunitiesConstants.AbuseReportsReporterLookupFieldName),
			communityList.Fields.GetFieldByInternalName(CommunitiesConstants.AbuseReportsCommentsLookupFieldName)
		};
		string[] baseViewIds = new string[4] { "3", "2", "1", "4" };
		SPView abuseReportsView = CommunityUtils.GetAbuseReportsView(communityList);
		if (bEnable)
		{
			AddFieldsToViews(views, fields, baseViewIds);
			if (abuseReportsView == null)
			{
				SPView viewByBaseViewID = CommunityUtils.GetViewByBaseViewID(communityList, "6");
				abuseReportsView = viewByBaseViewID.Clone("$Resources:spscore,Communities_AbuseReportsViewName", viewByBaseViewID.RowLimit, viewByBaseViewID.Paged, false);
				SPView obj = abuseReportsView;
				obj.Query += "<Where><Gt><FieldRef Name=\"AbuseReportsCount\"/><Value Type=\"Number\">0</Value></Gt></Where><OrderBy UseIndexForOrderBy=\"TRUE\"><FieldRef Name=\"AbuseReportsCount\" Ascending=\"FALSE\"/></OrderBy>";
				abuseReportsView.ViewFields.Add(CommunitiesConstants.DiscussionTitleOrBodyFieldName);
				abuseReportsView.ViewFields.Add(CommunitiesConstants.AbuseReportsCountFieldName);
				abuseReportsView.JSLink = "core.js|sp.js|sp.ui.discussions.js|sp.ui.communities.js";
				abuseReportsView.Update();
				web.AllProperties[CommunitiesConstants.CommunityAbuseReportsViewGuid] = abuseReportsView.ID.ToString();
			}
			UpdateAbuseReportsCustomAction(web, bAdd: true);
		}
		else
		{
			RemoveFieldsFromViews(views, fields, baseViewIds);
			if (abuseReportsView != null)
			{
				communityList.Views.Delete(abuseReportsView.ID);
				communityList.Update();
				web.AllProperties[CommunitiesConstants.CommunityAbuseReportsViewGuid] = string.Empty;
			}
			UpdateAbuseReportsCustomAction(web, bAdd: false);
		}
	}

	private static void UpdateAbuseReportsCustomAction(SPWeb web, bool bAdd)
	{
		checked
		{
			if (bAdd)
			{
				if (!web.AllProperties.ContainsKey(CommunitiesConstants.CommunityReportAbuseCustomActionGuidKey))
				{
					SPUserCustomAction val = web.UserCustomActions.Add();
					val.Location = "Microsoft.SharePoint.SiteSettings";
					val.Group = "CommunitySettings";
					val.Sequence = 12;
					val.Title = SPUtility.GetLocalizedString("$Resources:spscore,SiteSettings_ManageReportedContent_Title;", "core", (uint)web.UICulture.LCID);
					val.Description = SPUtility.GetLocalizedString("$Resources:spscore,SiteSettings_ManageReportedContent_Tooltip;", "core", (uint)web.UICulture.LCID);
					val.Url = CommunityUtils.GetMonitorReportedContentUrl(web);
					val.Update();
					web.AllProperties[CommunitiesConstants.CommunityReportAbuseCustomActionGuidKey] = val.Id.ToString();
				}
			}
			else
			{
				if (!web.AllProperties.ContainsKey(CommunitiesConstants.CommunityReportAbuseCustomActionGuidKey))
				{
					return;
				}
				string text = web.AllProperties[CommunitiesConstants.CommunityReportAbuseCustomActionGuidKey].ToString();
				if (!string.IsNullOrEmpty(text))
				{
					SPUserCustomAction val2 = web.UserCustomActions[new Guid(text)];
					if (val2 != null)
					{
						val2.Delete();
						web.AllProperties.Remove(CommunitiesConstants.CommunityReportAbuseCustomActionGuidKey);
					}
				}
			}
		}
	}

	private static SPList CreateBadgesList(SPWeb parentWeb)
	{
		Guid guid = parentWeb.Lists.Add("$Resources:spscore,BadgesListInstance_Title", "$Resources:spscore,BadgesListInstance_Desc", GetCommunityListRelativePath(parentWeb, CommunityListType.BadgesList), CommunitiesConstants.CustomList_FeatureId.ToString(), 100, "100", (QuickLaunchOptions)0);
		SPList val = parentWeb.Lists[guid];
		val.AllowDeletion = false;
		val.Hidden = true;
		SPField val2 = TryGetField(val.Fields, SPBuiltInFieldId.Title);
		val2.Title = "$Resources:spscore,BadgesList_TitleFieldName";
		val2.Update();
		val.Update();
		ULS.SendTraceTag(919181u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FunctionalityEnablers.EnsureBadgesList: Badges List Created");
		return val;
	}

	public static void AddBadgesFields(SPList membersList, SPList badgesList)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		SPFieldCollection availableFields = membersList.ParentWeb.AvailableFields;
		SPField val = TryGetField(availableFields, CommunitiesConstants.CommunityMembership_GiftedBadgeLookup_FieldId);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8107));
		}
		SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
		if (!membersList.Fields.Contains(((SPField)val2).Id))
		{
			val2.LookupList = badgesList.ID.ToString();
			((SPField)val2).Indexed = true;
			membersList.Fields.Add((SPField)(object)val2);
		}
		SPField val3 = TryGetField(availableFields, CommunitiesConstants.CommunityMembership_GiftedBadgeText_FieldId);
		if (val3 == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8107));
		}
		SPFieldText val4 = (SPFieldText)(object)((val3 is SPFieldText) ? val3 : null);
		if (!membersList.Fields.Contains(((SPField)val4).Id))
		{
			membersList.Fields.Add((SPField)(object)val4);
		}
		SPContentType val5 = membersList.ContentTypes[membersList.ContentTypes.BestMatch(new SPContentTypeId(CommunitiesConstants.CommunityMember_ContentTypeId))];
		SPContentType[] contentTypes = (SPContentType[])(object)new SPContentType[1] { val5 };
		AddFieldToContentTypes(contentTypes, (SPField)(object)val2);
		AddFieldToContentTypes(contentTypes, (SPField)(object)val4);
		val5.Update();
		for (int i = 0; i < ((SPBaseCollection)membersList.Views).Count; i = checked(i + 1))
		{
			SPView val6 = membersList.Views[i];
			if (val6.BaseViewID == "4")
			{
				AddFieldToViews((SPView[])(object)new SPView[1] { val6 }, (SPField)(object)val2);
			}
			else
			{
				AddFieldToViews((SPView[])(object)new SPView[1] { val6 }, (SPField)(object)val4);
			}
			val6.Update();
		}
	}

	public static void AddCommunityContentReputationFields(SPList parentList, SPContentType[] contentTypes, SPView[] views)
	{
		AddFields(new Guid[3]
		{
			CommunitiesConstants.ContentReputation_Popularity_FieldId,
			CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId,
			CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId
		}, parentList, contentTypes, views);
		AddFields(new Guid[1] { CommunitiesConstants.ContentReputation_LastRatedOrLikedBy_FieldId }, parentList, null);
		SPField val = TryGetField(parentList.Fields, CommunitiesConstants.ContentReputation_DescendantLikesCount_FieldId);
		SPView viewByBaseViewId = parentList.Views.GetViewByBaseViewId("5".ToString());
		if (val != null && viewByBaseViewId != null)
		{
			int index = ((((SPBaseCollection)viewByBaseViewId.ViewFields).Count >= 2) ? checked(((SPBaseCollection)viewByBaseViewId.ViewFields).Count - 2) : 0);
			AddFieldToView(viewByBaseViewId, val, index);
		}
	}

	public static void AddCommunityAuthorReputationLookupFields(SPList parentList, SPContentType[] contentTypes, SPView[] views)
	{
		FixupReputationSecondaryLookups(parentList, contentTypes, views);
	}

	public static void AddCommonContentReputationFields(SPList parentList, SPContentType[] contentTypes, SPView[] views)
	{
		SPView[] views2 = null;
		SPView[] views3 = null;
		string experience = ReputationHelper.GetExperience(parentList, addProperty: true);
		if (string.Compare(experience, "Ratings", StringComparison.OrdinalIgnoreCase) == 0)
		{
			views3 = views;
		}
		else
		{
			views2 = views;
		}
		AddFields(new Guid[2]
		{
			CommunitiesConstants.ContentReputation_LikesCount_FieldId,
			CommunitiesConstants.ContentReputation_LikedBy_FieldId
		}, parentList, contentTypes, views2);
		AddFields(new Guid[4]
		{
			RatingsFeatureConstants.RatingsFieldGuid_AverageRating,
			RatingsFeatureConstants.RatingsFieldGuid_RatingCount,
			RatingsFeatureConstants.RatingsFieldGuid_RatedBy,
			RatingsFeatureConstants.RatingsFieldGuid_Ratings
		}, parentList, contentTypes, views3);
	}

	internal static void AddFeedIntegrationFields(SPList parentList)
	{
		if (!parentList.Fields.Contains(CommunityUtils.HashTagsFieldGuid))
		{
			parentList.Fields.AddFieldAsXml(CreateFieldXml("HashTags", string.Empty, CommunityUtils.HashTagsFieldInternalName, CommunityUtils.HashTagsFieldInternalName, CommunityUtils.HashTagsFieldGuid.ToString(), "TaxonomyFieldTypeMulti", hidden: true));
			if (parentList.Fields.GetFieldByInternalName(CommunityUtils.HashTagsFieldInternalName) is TaxonomyField taxonomyField)
			{
				taxonomyField.TermSetId = CommunityUtils.HashTagsTermSetId;
				((SPFieldLookup)taxonomyField).AllowMultipleValues = true;
				((SPField)taxonomyField).ShowInDisplayForm = false;
				((SPField)taxonomyField).ShowInNewForm = false;
				((SPField)taxonomyField).ShowInEditForm = false;
				((SPField)taxonomyField).ShowInViewForms = false;
				((SPField)taxonomyField).Hidden = true;
				((SPField)taxonomyField).Update();
			}
			else
			{
				ULS.SendTraceTag(2476122u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "FunctionalityEnablers.AddFeedIntegrationFields: Failed to create the hashtag field");
			}
		}
	}

	private static string CreateFieldXml(string displayName, string description, string staticName, string internalName, string fieldGuid, string type, bool hidden)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("Type", type);
		xmlElement.SetAttribute("DisplayName", displayName);
		xmlElement.SetAttribute("StaticName", staticName);
		xmlElement.SetAttribute("Name", internalName);
		xmlElement.SetAttribute("ID", fieldGuid);
		xmlElement.SetAttribute("Description", description);
		xmlElement.SetAttribute("CanToggleHidden", "TRUE");
		xmlElement.SetAttribute("Hidden", hidden ? "TRUE" : "FALSE");
		return xmlElement.OuterXml;
	}

	private static List<NGenKeyValuePair<string, string>> GetReputationCustomPropertiesDefaults(uint lcid)
	{
		List<NGenKeyValuePair<string, string>> list = new List<NGenKeyValuePair<string, string>>();
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.achievementPointsEnabled, bool.TrueString));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.displayAchievementAsImage, bool.TrueString));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.achievementPoints, ReputationConstants.PeopleReputationScores.NewPost + ";" + ReputationConstants.PeopleReputationScores.Reply + ";" + ReputationConstants.PeopleReputationScores.Like + ";" + ReputationConstants.PeopleReputationScores.BestResponse));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.levelThresholds, CommunitiesConstants.PeopleReputation_Level1 + ";" + CommunitiesConstants.PeopleReputation_Level2 + ";" + CommunitiesConstants.PeopleReputation_Level3 + ";" + CommunitiesConstants.PeopleReputation_Level4 + ";" + CommunitiesConstants.PeopleReputation_Level5));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.level1Text, SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level1Text", (string)null, lcid)));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.level2Text, SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level2Text", (string)null, lcid)));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.level3Text, SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level3Text", (string)null, lcid)));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.level4Text, SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level4Text", (string)null, lcid)));
		list.Add(new NGenKeyValuePair<string, string>(CommunitiesConstants.level5Text, SPUtility.GetLocalizedString("$Resources:spscore,PeopleReputation_Level5Text", (string)null, lcid)));
		return list;
	}

	public static void EnsureContentReputationCustomProperties(SPList parentList)
	{
		bool flag = false;
		Hashtable properties = parentList.RootFolder.Properties;
		foreach (NGenKeyValuePair<string, string> reputationCustomPropertiesDefault in GetReputationCustomPropertiesDefaults(checked((uint)parentList.ParentWeb.UICulture.LCID)))
		{
			if (!properties.ContainsKey(reputationCustomPropertiesDefault.Key))
			{
				properties.Add(reputationCustomPropertiesDefault.Key, reputationCustomPropertiesDefault.Value);
				flag = true;
			}
		}
		if (flag)
		{
			parentList.RootFolder.Update();
		}
	}

	public static void EnsureEventReceivers(SPList parentList)
	{
		string fullName = Assembly.GetExecutingAssembly().FullName;
		string fullName2 = typeof(CommunityEventReceiver).FullName;
		AddEventReceiver(parentList, (SPEventReceiverType)1, fullName, fullName2);
		AddEventReceiver(parentList, (SPEventReceiverType)2, fullName, fullName2);
		AddEventReceiver(parentList, (SPEventReceiverType)3, fullName, fullName2);
		AddEventReceiver(parentList, (SPEventReceiverType)10001, fullName, fullName2);
		AddEventReceiver(parentList, (SPEventReceiverType)10002, fullName, fullName2);
		AddEventReceiver(parentList, (SPEventReceiverType)10003, fullName, fullName2);
	}

	public static void EnsureMembersListPreEventReceiver(SPList membersList)
	{
		string fullName = Assembly.GetExecutingAssembly().FullName;
		string fullName2 = typeof(MembersListPreEventReceiver).FullName;
		AddEventReceiver(membersList, (SPEventReceiverType)2, fullName, fullName2);
	}

	public static void EnableSearchRedirection(SPContentType messageContentType)
	{
		messageContentType.DisplayFormUrl = SPUtility.ContextLayoutsFolder + "/CommunitySearchRedirector.aspx";
	}

	public static void EnsureDefaultCategories(SPList categoriesList, SPWeb web)
	{
		if (categoriesList == null)
		{
			throw new ArgumentNullException("categoriesList");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (((SPBaseCollection)categoriesList.Items).Count == 0)
		{
			SPListItem val = categoriesList.AddItem();
			val[SPBuiltInFieldId.Title] = SPUtility.GetLocalizedString("$Resources:spscore,CategoriesList_DefaultCategory_Title", (string)null, web.Language);
			val[CommunitiesConstants.CategoriesList_Desc_FieldId] = SPUtility.GetLocalizedString("$Resources:spscore,CategoriesList_DefaultCategory_Desc", (string)null, web.Language);
			((SPItem)val).Update();
			ULS.SendTraceTag(2369361u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FunctionalityEnablers.EnsureDefaultCategories: Default categories created");
		}
		else
		{
			ULS.SendTraceTag(2369362u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FunctionalityEnablers.EnsureDefaultCategories: Existing categories present. No default category created.");
		}
	}

	public static void EnsureDefaultBadges(SPList badgesList, SPWeb web)
	{
		if (badgesList == null)
		{
			throw new ArgumentNullException("badgesList");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (((SPBaseCollection)badgesList.Items).Count == 0)
		{
			SPListItem val = badgesList.AddItem();
			SPListItem val2 = badgesList.AddItem();
			val[SPBuiltInFieldId.Title] = SPUtility.GetLocalizedString("$Resources:spscore,BadgesList_DefaultBadge1", (string)null, web.Language);
			val2[SPBuiltInFieldId.Title] = SPUtility.GetLocalizedString("$Resources:spscore,BadgesList_DefaultBadge2", (string)null, web.Language);
			((SPItem)val).Update();
			((SPItem)val2).Update();
			ULS.SendTraceTag(2369363u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FunctionalityEnablers.EnsureDefaultBadges: Default badges created");
		}
		else
		{
			ULS.SendTraceTag(2369364u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "FunctionalityEnablers.EnsureDefaultBadges: Existing badges present. No default badges created.");
		}
	}

	private static void AddFields(Guid[] fields, SPList parentList, SPContentType[] contentTypes, SPView[] views = null)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPFieldCollection availableFields = parentWeb.AvailableFields;
		foreach (Guid fieldId in fields)
		{
			SPField val = TryGetField(availableFields, fieldId);
			if (val == null)
			{
				throw new SPException(StringResourceManager.GetString((LocStringId)8101));
			}
			if (!parentList.Fields.Contains(val.Id))
			{
				parentList.Fields.Add(val);
			}
			AddFieldToContentTypes(contentTypes, val);
			if (views != null)
			{
				AddFieldToViews(views, val);
			}
		}
	}

	internal static void AddFields(Guid[] fields, SPList parentList, SPContentType[] contentTypes, IEnumerable<SPView> views)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPFieldCollection availableFields = parentWeb.AvailableFields;
		foreach (Guid fieldId in fields)
		{
			SPField val = TryGetField(availableFields, fieldId);
			if (val == null)
			{
				throw new SPException(StringResourceManager.GetString((LocStringId)8101));
			}
			if (!parentList.Fields.Contains(val.Id))
			{
				parentList.Fields.Add(val);
			}
			AddFieldToContentTypes(contentTypes, val);
			if (views != null)
			{
				AddFieldToViews(views, val);
			}
		}
	}

	private static void AddEventReceiver(SPList parentList, SPEventReceiverType receiverType, string assembly, string className)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)parentList.EventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Type == receiverType && val.Assembly == assembly && val.Class == className)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			parentList.EventReceivers.Add(receiverType, assembly, className);
		}
	}

	private static void AddFieldToContentTypes(SPContentType[] contentTypes, SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPFieldLink val = new SPFieldLink(field);
		if (contentTypes == null)
		{
			return;
		}
		foreach (SPContentType val2 in contentTypes)
		{
			if (val2.FieldLinks[field.Id] == null)
			{
				val2.FieldLinks.Add(val);
			}
		}
	}

	private static void AddFieldToViews(SPView[] views, SPField field)
	{
		foreach (SPView val in views)
		{
			if (val != null && !val.ViewFields.Exists(field.InternalName))
			{
				val.ViewFields.Add(field);
			}
		}
	}

	private static void AddFieldToViews(IEnumerable<SPView> views, SPField field)
	{
		foreach (SPView view in views)
		{
			if (view != null && !view.ViewFields.Exists(field.InternalName))
			{
				view.ViewFields.Add(field);
			}
		}
	}

	internal static void AddFieldToView(SPView view, SPField field, int index)
	{
		if (!view.ViewFields.Exists(field.InternalName))
		{
			view.ViewFields.Add(field);
			if (index > -1 || index < ((SPBaseCollection)view.ViewFields).Count)
			{
				view.ViewFields.MoveFieldTo(field.StaticName, index);
			}
			view.Update();
		}
	}

	internal static void AddFieldsToViews(SPViewCollection views, SPField[] fields, string[] baseViewIds)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		List<SPView> list = new List<SPView>();
		foreach (SPView item in (SPBaseCollection)views)
		{
			SPView val = item;
			if (val == null || Array.IndexOf(baseViewIds, val.BaseViewID) == -1)
			{
				continue;
			}
			bool flag = false;
			foreach (SPField val2 in fields)
			{
				if (!val.ViewFields.Exists(val2.InternalName))
				{
					val.ViewFields.Add(val2);
					flag = true;
				}
			}
			if (flag)
			{
				list.Add(val);
			}
		}
		foreach (SPView item2 in list)
		{
			item2.Update();
		}
	}

	private static void RemoveFieldsFromViews(SPViewCollection views, SPField[] fields, string[] baseViewIds)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		List<SPView> list = new List<SPView>();
		foreach (SPView item in (SPBaseCollection)views)
		{
			SPView val = item;
			if (val == null || Array.IndexOf(baseViewIds, val.BaseViewID) == -1)
			{
				continue;
			}
			bool flag = false;
			foreach (SPField val2 in fields)
			{
				if (val.ViewFields.Exists(val2.InternalName))
				{
					val.ViewFields.Delete(val2);
					flag = true;
				}
			}
			if (flag)
			{
				list.Add(val);
			}
		}
		foreach (SPView item2 in list)
		{
			item2.Update();
		}
	}

	private static Guid EnsureCompositeIndex(SPList parentList, SPField primaryField, SPField secondaryField)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Guid result = Guid.Empty;
		bool flag = false;
		foreach (SPFieldIndex item in (SPBaseCollection)parentList.FieldIndexes)
		{
			SPFieldIndex val = item;
			if (val.FieldCount == 2 && val.GetField(0).Equals(primaryField.Id) && val.GetField(1).Equals(secondaryField.Id))
			{
				result = val.Id;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			result = parentList.FieldIndexes.Add(primaryField, secondaryField);
			string key = "Index:" + primaryField.InternalName + "|" + secondaryField.InternalName;
			parentList.RootFolder.Properties[key] = result.ToString();
		}
		return result;
	}

	private static void FixupReputationSecondaryLookups(SPList parentList, SPContentType[] contentTypes, SPView[] views)
	{
		List<NGenKeyValuePair<Guid, string>> list = new List<NGenKeyValuePair<Guid, string>>();
		list.Add(new NGenKeyValuePair<Guid, string>(CommunitiesConstants.CommunityMembership_ReputationScore_FieldId, CommunitiesConstants.AuthorReputationLookupFieldName));
		list.Add(new NGenKeyValuePair<Guid, string>(CommunitiesConstants.CommunityMembership_NumReplies_FieldId, CommunitiesConstants.AuthorNumOfRepliesLookupFieldName));
		list.Add(new NGenKeyValuePair<Guid, string>(CommunitiesConstants.CommunityMembership_NumDiscussions_FieldId, CommunitiesConstants.AuthorNumOfPostsLookupFieldName));
		list.Add(new NGenKeyValuePair<Guid, string>(CommunitiesConstants.CommunityMembership_NumBestResponses_FieldId, CommunitiesConstants.AuthorNumOfBestResponsesLookupFieldName));
		list.Add(new NGenKeyValuePair<Guid, string>(CommunitiesConstants.CommunityMembership_LastActivity_FieldId, CommunitiesConstants.AuthorLastActivityLookupFieldName));
		list.Add(new NGenKeyValuePair<Guid, string>(SPBuiltInFieldId.Created, CommunitiesConstants.AuthorMemberSinceLookupFieldName));
		list.Add(new NGenKeyValuePair<Guid, string>(CommunitiesConstants.SiteMembership_StatusInt_FieldId, CommunitiesConstants.AuthorMemberStatusIntLookupFieldName));
		list.Add(new NGenKeyValuePair<Guid, string>(CommunitiesConstants.CommunityMembership_GiftedBadgeText_FieldId, CommunitiesConstants.AuthorGiftedBadgeLookupFieldName));
		foreach (NGenKeyValuePair<Guid, string> item in list)
		{
			FixUpSecondaryLookup(parentList, item.Key, item.Value, CommunitiesConstants.Members_MemberLookup_FieldId, contentTypes, views);
		}
	}

	private static void FixUpSecondaryLookup(SPList parentList, Guid lookupFieldId, string secondaryFieldName, Guid primaryFieldId, SPContentType[] contentTypes, SPView[] views)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		string text = parentList.Fields.AddDependentLookup(secondaryFieldName, primaryFieldId);
		SPField fieldByInternalName = parentList.Fields.GetFieldByInternalName(text);
		SPFieldLookup val = (SPFieldLookup)(object)((fieldByInternalName is SPFieldLookup) ? fieldByInternalName : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		SPList communityList = GetCommunityList(parentList.ParentWeb, CommunityListType.MembersList);
		SPField val2 = TryGetField(communityList.Fields, lookupFieldId);
		if (val2 == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8101));
		}
		val.LookupField = val2.InternalName;
		((SPField)val).AllowDeletion = false;
		((SPField)val).Hidden = true;
		((SPField)val).Update();
		AddFieldToContentTypes(contentTypes, (SPField)(object)val);
		AddFieldToViews(views, (SPField)(object)val);
	}

	internal static void FixUpLikesFieldJSLink(SPWeb web)
	{
		SPList communityList = GetCommunityList(web, CommunityListType.DiscussionsList);
		SPField val = TryGetField(communityList.Fields, CommunitiesConstants.ContentReputation_LikesCount_FieldId);
		val.JSLink = "sp.ui.reputation.js";
		val.Update();
	}

	internal static void GetDiscussionListViews(SPList discussionList, out SPView subjectView, out SPView flatView, out SPView threadedView, out SPView repliesView, out SPView featuredView)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		subjectView = null;
		flatView = null;
		threadedView = null;
		repliesView = null;
		featuredView = null;
		foreach (SPView item in (SPBaseCollection)discussionList.Views)
		{
			SPView val = item;
			switch (val.BaseViewID)
			{
			case "3":
				subjectView = val;
				break;
			case "2":
				flatView = val;
				break;
			case "1":
				threadedView = val;
				break;
			case "4":
				repliesView = val;
				break;
			case "7":
				featuredView = val;
				break;
			}
		}
	}

	internal static void RemoveFieldsFromViews(Guid[] fields, SPList parentList, SPView[] views)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPFieldCollection availableFields = parentWeb.AvailableFields;
		foreach (Guid fieldId in fields)
		{
			SPField val = TryGetField(availableFields, fieldId);
			if (val == null)
			{
				throw new SPException(StringResourceManager.GetString((LocStringId)8101));
			}
			foreach (SPView val2 in views)
			{
				if (val2 != null && val2.ViewFields.Exists(val.InternalName))
				{
					val2.ViewFields.Delete(val);
				}
			}
		}
	}

	internal static void RemoveFieldsFromViews(Guid[] fields, SPList parentList, IEnumerable<SPView> views)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = parentList.ParentWeb;
		SPFieldCollection availableFields = parentWeb.AvailableFields;
		foreach (Guid fieldId in fields)
		{
			SPField val = TryGetField(availableFields, fieldId);
			if (val == null)
			{
				throw new SPException(StringResourceManager.GetString((LocStringId)8101));
			}
			foreach (SPView view in views)
			{
				if (view != null && view.ViewFields.Exists(val.InternalName))
				{
					view.ViewFields.Delete(val);
				}
			}
		}
	}

	internal static void SetExplicitForViewFields(SPView[] views, string[] fieldNames, bool explicitValue)
	{
		foreach (SPView val in views)
		{
			if (val != null)
			{
				ReputationHelper.SetViewFieldAttribute(val, fieldNames, "Explicit", explicitValue.ToString().ToUpperInvariant());
			}
		}
	}

	internal static SPField TryGetField(SPFieldCollection fieldCollection, Guid fieldId)
	{
		SPField result = null;
		Exception ex = null;
		try
		{
			result = fieldCollection[fieldId];
		}
		catch (ArgumentException ex2)
		{
			ex = ex2;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(139331u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FunctionalityEnablers.TryGetField failed: {0}", ex.ToString());
			result = null;
		}
		return result;
	}

	internal static SPList TryGetList(SPWeb parentWeb, string url)
	{
		SPList result = null;
		Exception ex = null;
		try
		{
			result = parentWeb.GetList(url);
		}
		catch (DirectoryNotFoundException ex2)
		{
			ex = ex2;
		}
		catch (FileNotFoundException ex3)
		{
			ex = ex3;
		}
		catch (ArgumentException ex4)
		{
			ex = ex4;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(139332u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunitySiteFeatureReceiver.TryGetList failed: {0}", ex.ToString());
			result = null;
		}
		return result;
	}

	internal static void UpdateDiscussionCategoryViewQueries(SPView discussionsByCategoryView, SPView categoryFeaturedFull, SPView categoryFeaturedPreview, Guid categoryRecentIndex, Guid categoryFeaturedIndex)
	{
		discussionsByCategoryView.Query = string.Format(CultureInfo.InvariantCulture, "<OrderBy Override=\"TRUE\" UseIndexForOrderBy=\"TRUE\" /><WithIndex ID=\"{0}\"><And>{1}{2}</And></WithIndex>", new object[3] { categoryRecentIndex, "<Eq><FieldRef LookupId=\"TRUE\" Name=\"CategoriesLookup\"/><Value Type=\"Number\">{CategoryID}</Value></Eq>", "<Geq><FieldRef Name=\"DiscussionLastUpdated\"/><Value Type=\"DateTime\" StorageTZ=\"TRUE\">1900-01-01T00:00:00Z</Value></Geq>" });
		categoryFeaturedFull.Query = string.Format(CultureInfo.InvariantCulture, "<OrderBy Override=\"TRUE\" UseIndexForOrderBy=\"TRUE\" /><WithIndex ID=\"{0}\"><And>{1}{2}</And></WithIndex>", new object[3] { categoryFeaturedIndex, "<Eq><FieldRef LookupId=\"TRUE\" Name=\"CategoriesLookup\"/><Value Type=\"Number\">{CategoryID}</Value></Eq>", "<Eq><FieldRef Name=\"IsFeatured\"></FieldRef><Value Type=\"Integer\">1</Value></Eq>" });
		categoryFeaturedPreview.Query = categoryFeaturedFull.Query;
	}

	internal static void SetupWebIndexedProperties(SPWeb web)
	{
		SPList communityList = GetCommunityList(web, CommunityListType.DiscussionsList);
		SPList communityList2 = GetCommunityList(web, CommunityListType.MembersList);
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityTimeUpdate))
		{
			web.AllProperties["Community_TopicsCount"] = communityList.RootFolder.ItemCount.ToString(CultureInfo.InvariantCulture);
			if (!web.IndexedPropertyKeys.Contains("Community_TopicsCount"))
			{
				web.IndexedPropertyKeys.Add("Community_TopicsCount");
			}
			int num = checked(communityList.ItemCount - communityList.RootFolder.ItemCount);
			web.AllProperties["Community_RepliesCount"] = num.ToString(CultureInfo.InvariantCulture);
			if (!web.IndexedPropertyKeys.Contains("Community_RepliesCount"))
			{
				web.IndexedPropertyKeys.Add("Community_RepliesCount");
			}
		}
		web.AllProperties["Community_MembersCount"] = communityList2.ItemCount.ToString(CultureInfo.InvariantCulture);
		if (!web.IndexedPropertyKeys.Contains("Community_MembersCount"))
		{
			web.IndexedPropertyKeys.Add("Community_MembersCount");
		}
		web.Update();
	}
}
