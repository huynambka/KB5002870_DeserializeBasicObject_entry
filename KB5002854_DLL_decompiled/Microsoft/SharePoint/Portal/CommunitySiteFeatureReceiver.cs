using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CommunitySiteFeatureReceiver : SPFeatureReceiver
{
	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(139298u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureActivated: begin");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		bool allowUnsafeUpdates = val.AllowUnsafeUpdates;
		try
		{
			ULS.SendTraceTag(139299u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureActivated: begin list update");
			val.AllowUnsafeUpdates = true;
			if (!val.IsRootWeb && ((SPSecurableObject)val).HasUniqueRoleAssignments)
			{
				val.AssociatedVisitorGroup = null;
				val.Update();
			}
			CommunityUtils.CreateDefaultAssociatedGroups(val);
			FunctionalityEnablers.SetupWebIndexedProperties(val);
			SPList val2 = FunctionalityEnablers.EnsureCommunityList(val, FunctionalityEnablers.CommunityListType.DiscussionsList);
			SPContentType val3 = val2.ContentTypes[val2.ContentTypes.BestMatch(SPBuiltInContentTypeId.Discussion)];
			SPContentType val4 = val2.ContentTypes[val2.ContentTypes.BestMatch(SPBuiltInContentTypeId.Message)];
			FunctionalityEnablers.GetDiscussionListViews(val2, out var subjectView, out var flatView, out var threadedView, out var repliesView, out var featuredView);
			SPView val5 = subjectView.Clone("$Resources:spscore,Communities_DiscussionViewCategory;", subjectView.RowLimit, subjectView.Paged, false);
			val5.Hidden = true;
			val5.ParameterBindings += "<ParameterBinding Name=\"CategoryID\" Location=\"QueryString(CategoryID)\" DefaultValue=\"\"/>";
			val2.RootFolder.Properties[CommunitiesConstants.CommunityDiscussionViewCategoryGuid] = val5.ID.ToString();
			SPView val6 = featuredView.Clone("$Resources:spscore,Communities_DiscussionViewCategoryFeaturedFull;", featuredView.RowLimit, featuredView.Paged, false);
			val6.Hidden = true;
			val6.ParameterBindings += "<ParameterBinding Name=\"CategoryID\" Location=\"QueryString(CategoryID)\" DefaultValue=\"\"/>";
			SPView val7 = val6.Clone("$Resources:spscore,Communities_DiscussionViewCategoryFeaturedPreview;", 3u, false, false);
			val2.RootFolder.Properties[CommunitiesConstants.CommunityDiscussionViewCategoryFeaturedPreviewGuid] = val7.ID.ToString();
			SPContentType[] contentTypes = (SPContentType[])(object)new SPContentType[2] { val3, val4 };
			SPView[] array = (SPView[])(object)new SPView[8] { subjectView, flatView, threadedView, repliesView, val5, featuredView, val6, val7 };
			FunctionalityEnablers.AddTopicPageUrlField(val2, contentTypes);
			SPList val8 = FunctionalityEnablers.EnsureCommunityList(val, FunctionalityEnablers.CommunityListType.CategoriesList);
			CommunityUtils.SetupPermissionsForList(val, val8);
			FunctionalityEnablers.AddCategoriesFields(val2, (SPContentType[])(object)new SPContentType[1] { val3 }, array, val8, out var categoriesField);
			SPView viewByBaseViewId = val2.Views.GetViewByBaseViewId("5".ToString());
			if (viewByBaseViewId != null)
			{
				FunctionalityEnablers.AddFieldToView(viewByBaseViewId, (SPField)(object)categoriesField, 0);
			}
			FunctionalityEnablers.SetupCategoriesListProperties(val, val8);
			SPList val9 = FunctionalityEnablers.EnsureCommunityList(val, FunctionalityEnablers.CommunityListType.MembersList);
			CustomizeMembersListForCommunity(val, val9);
			FunctionalityEnablers.AddMembersFields(val2, contentTypes, val9);
			SPList abuseReportsList = FunctionalityEnablers.EnsureCommunityList(val, FunctionalityEnablers.CommunityListType.AbuseReportsList);
			FunctionalityEnablers.AddAbuseReportsFields(val2, contentTypes, abuseReportsList);
			SPList val10 = FunctionalityEnablers.EnsureCommunityList(val, FunctionalityEnablers.CommunityListType.BadgesList);
			CommunityUtils.SetupPermissionsForList(val, val10);
			FunctionalityEnablers.AddBadgesFields(val9, val10);
			FunctionalityEnablers.AddCommunityContentReputationFields(val2, (SPContentType[])(object)new SPContentType[1] { val3 }, array);
			FunctionalityEnablers.AddCommunityAuthorReputationLookupFields(val2, (SPContentType[])(object)new SPContentType[1] { val3 }, array);
			FunctionalityEnablers.AddCommonContentReputationFields(val2, contentTypes, array);
			FunctionalityEnablers.EnsureContentReputationCustomProperties(val2);
			FunctionalityEnablers.EnsureContentReputationCustomProperties(val9);
			ReputationHelper.SetExperience(val2, "Likes", skipIfExists: true);
			FunctionalityEnablers.EnsureEventReceivers(val2);
			FunctionalityEnablers.EnsureEventReceivers(val9);
			FunctionalityEnablers.EnsureEventReceivers(val10);
			FunctionalityEnablers.EnsureMembersListPreEventReceiver(val9);
			FunctionalityEnablers.EnableSearchRedirection(val4);
			FunctionalityEnablers.EnsureDefaultCategories(val8, val);
			FunctionalityEnablers.EnsureDefaultBadges(val10, val);
			FunctionalityEnablers.SetExplicitForViewFields((SPView[])(object)new SPView[4] { subjectView, flatView, threadedView, repliesView }, new string[8]
			{
				CommunitiesConstants.AuthorReputationLookupFieldName,
				CommunitiesConstants.AuthorNumOfRepliesLookupFieldName,
				CommunitiesConstants.AuthorNumOfPostsLookupFieldName,
				CommunitiesConstants.AuthorNumOfBestResponsesLookupFieldName,
				CommunitiesConstants.AuthorLastActivityLookupFieldName,
				CommunitiesConstants.AuthorMemberStatusIntLookupFieldName,
				RatingsFeatureConstants.RatingsFieldName_RatedBy,
				RatingsFeatureConstants.RatingsFieldName_Ratings
			}, explicitValue: true);
			val3.Update();
			val4.Update();
			Guid categoryRecentIndex = FunctionalityEnablers.AddDiscussionListIndex(val2, CommunitiesConstants.Categories_CategoriesLookup_FieldId, SPBuiltInFieldId.DiscussionLastUpdated);
			Guid categoryFeaturedIndex = FunctionalityEnablers.AddDiscussionListIndex(val2, CommunitiesConstants.Categories_CategoriesLookup_FieldId, SPBuiltInFieldId.IsFeatured);
			FunctionalityEnablers.AddDiscussionListIndex(val2, CommunitiesConstants.Categories_CategoriesLookup_FieldId, CommunitiesConstants.ContentReputation_Popularity_FieldId);
			FunctionalityEnablers.AddDiscussionListIndex(val2, CommunitiesConstants.Categories_CategoriesLookup_FieldId, SPBuiltInFieldId.Author);
			FunctionalityEnablers.AddDiscussionListIndex(val2, CommunitiesConstants.Categories_CategoriesLookup_FieldId, SPBuiltInFieldId.IsAnswered);
			FunctionalityEnablers.UpdateDiscussionCategoryViewQueries(val5, val6, val7, categoryRecentIndex, categoryFeaturedIndex);
			FunctionalityEnablers.EnsureCommunityPageNameProperties(val, val2, val9);
			val2.AllowDeletion = false;
			val2.FetchPropertyBagForListView = true;
			val9.FetchPropertyBagForListView = true;
			CommunityUtils.RemoveEventReceiver(val2, "Microsoft.SharePoint.DiscussionListEventReceiver");
			FunctionalityEnablers.AddFeedIntegrationFields(val2);
			val2.Update();
			val9.Update();
			SPView[] array2 = array;
			foreach (SPView val11 in array2)
			{
				val11.Update();
			}
			FunctionalityEnablers.EnableCommunityDiscussionListJsLink(val);
			FunctionalityEnablers.FixUpLikesFieldJSLink(val);
			ProvisionCommunitySitePages(val);
			CustomizeQuickLaunch(val);
			EnsureIndexesOnMembersList(val9);
			UpdateQueryAndPageLimitInViews(val9);
			ToggleListsAllowDeletion(val, allowDeletion: false);
			ULS.SendTraceTag(139328u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureActivated: end list update");
		}
		finally
		{
			val.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		ULS.SendTraceTag(139329u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureActivated: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1115785u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureDeactivating: begin");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		CleanupQuickLaunch(val);
		ToggleListsAllowDeletion(val, allowDeletion: true);
		DeactivateDependentFeatures(val);
		ULS.SendTraceTag(1115786u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureDeactivating: end");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1622557u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureUpgrading: begin");
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)8099));
		}
		if (string.Equals(upgradeActionName, "AddStatusIntField", StringComparison.Ordinal))
		{
			Log.InfoTag(2467796u, "Begin B2BUpgrade_AddStatusIntField() [SPSite Url=" + val.Url + "]");
			B2BUpgrade_AddStatusIntField(val);
			Log.InfoTag(2467797u, "End B2BUpgrade_AddStatusIntField() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "FixupQLHomePageUrl", StringComparison.Ordinal))
		{
			Log.InfoTag(2467798u, "Begin B2BUpgrade_FixupQLHomePageUrl() [SPSite Url=" + val.Url + "]");
			B2BUpgrade_FixupQLHomePageUrl(val);
			Log.InfoTag(2467799u, "End B2BUpgrade_FixupQLHomePageUrl() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "AddMembersListPreEventReceiver", StringComparison.Ordinal))
		{
			Log.InfoTag(2467800u, "Begin AddMembersListPreEventReceiver() [SPSite Url=" + val.Url + "]");
			AddMembersListPreEventReceiver(val);
			Log.InfoTag(2467801u, "End AddMembersListPreEventReceiver() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "RemoveDiscussionListEventReceivers", StringComparison.Ordinal))
		{
			Log.InfoTag(2467802u, "Begin RemoveDiscussionListEventReceivers() [SPSite Url=" + val.Url + "]");
			RemoveDiscussionListEventReceivers(val);
			Log.InfoTag(2467803u, "End RemoveDiscussionListEventReceivers() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "RemoveTileViewDependency", StringComparison.Ordinal))
		{
			Log.InfoTag(2467804u, "Begin RemoveTileViewDependency() [SPSite Url=" + val.Url + "]");
			RemoveTileViewDependency(val);
			Log.InfoTag(2467805u, "End RemoveTileViewDependency() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "AddTopicPageUrlField", StringComparison.Ordinal))
		{
			Log.InfoTag(2467806u, "Begin AddTopicPageUrlField() [SPSite Url=" + val.Url + "]");
			SPList communityList = FunctionalityEnablers.GetCommunityList(val, FunctionalityEnablers.CommunityListType.DiscussionsList);
			SPContentType val2 = communityList.ContentTypes[communityList.ContentTypes.BestMatch(SPBuiltInContentTypeId.Discussion)];
			SPContentType val3 = communityList.ContentTypes[communityList.ContentTypes.BestMatch(SPBuiltInContentTypeId.Message)];
			SPContentType[] contentTypes = (SPContentType[])(object)new SPContentType[2] { val2, val3 };
			FunctionalityEnablers.AddTopicPageUrlField(communityList, contentTypes);
			Log.InfoTag(2467807u, "End AddTopicPageUrlField() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "EnsureWebIndexedProperties", StringComparison.Ordinal))
		{
			Log.InfoTag(2467810u, "Begin EnsureWebIndexedProperties() [SPSite Url=" + val.Url + "]");
			FunctionalityEnablers.SetupWebIndexedProperties(val);
			Log.InfoTag(2467811u, "End EnsureWebIndexedProperties() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "UpdateFeedIntegrationFields", StringComparison.Ordinal))
		{
			Log.InfoTag(2476120u, "Begin B2BUpgrade_UpdateFeedIntegrationFields() [SPSite Url=" + val.Url + "]");
			AddFeedIntegrationFields(val);
			Log.InfoTag(2476121u, "End B2BUpgrade_UpdateFeedIntegrationFields() [SPSite Url=" + val.Url + "]");
		}
		if (string.Equals(upgradeActionName, "UpdateMembersList", StringComparison.Ordinal))
		{
			Log.InfoTag(2889691u, "Begin B2BUpgrade_UpdateMembersList() [SPSite Url=" + val.Url + "]");
			UpdateMembersList(val);
			Log.InfoTag(2889692u, "End B2BUpgrade_UpdateMembersList() [SPSite Url=" + val.Url + "]");
		}
		ULS.SendTraceTag(1622561u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureUpgrading: end");
	}

	private static void B2BUpgrade_AddStatusIntField(SPWeb web)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		SPField val = FunctionalityEnablers.TryGetField(web.AvailableFields, CommunitiesConstants.CommunityMembership_MemberStatusInt_FieldId);
		if (val != null)
		{
			SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.MembersList);
			if (communityList != null)
			{
				if (!communityList.Fields.ContainsField("MemberStatusInt"))
				{
					communityList.Fields.Add(val);
					ULS.SendTraceTag(1622558u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.FeatureUpgrading: Added MemberStatusInt field to the Members list for web: {0}", web.Url);
				}
				UpdateMemberStatusInListItems(web, communityList);
				bool flag = false;
				foreach (SPFieldIndex item in (SPBaseCollection)communityList.FieldIndexes)
				{
					SPFieldIndex val2 = item;
					if (val2.FieldCount == 1 && val2.GetField(0).Equals(val.Id))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					communityList.FieldIndexes.Add(val);
					communityList.Update();
				}
				UpdateListViews(communityList, val);
			}
			else
			{
				ULS.SendTraceTag(1622559u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunitySiteFeatureReceiver.FeatureUpgrading: Members list is not available at the web: {0}", web.Url);
			}
		}
		else
		{
			ULS.SendTraceTag(1622560u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunitySiteFeatureReceiver.FeatureUpgrading: MemberStatusInt field is not available at the web: {0}", web.Url);
		}
	}

	private static void B2BUpgrade_FixupQLHomePageUrl(SPWeb web)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		SPList val = web.Lists.EnsureSitePagesLibrary();
		string strB = val.RootFolder.Url + "/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8168, web.UICulture) + ".aspx";
		string url = web.Url;
		if (!CommunityUtils.IsCommunitySite(web) || quickLaunch == null)
		{
			return;
		}
		foreach (SPNavigationNode item in (SPBaseCollection)quickLaunch)
		{
			SPNavigationNode val2 = item;
			if (string.CompareOrdinal(val2.Url, strB) == 0)
			{
				val2.Url = url;
				val2.Update();
				break;
			}
		}
	}

	private static void UpdateListViews(SPList membersList, SPField memberStatusIntField)
	{
		SPView viewByBaseViewID = CommunityUtils.GetViewByBaseViewID(membersList, "1");
		if (viewByBaseViewID != null)
		{
			viewByBaseViewID.Query = "<Where><Eq><FieldRef Name=\"MemberStatusInt\" Ascending=\"FALSE\"/><Value Type=\"Integer\">1</Value></Eq></Where>";
			viewByBaseViewID.Update();
		}
		SPView viewByBaseViewID2 = CommunityUtils.GetViewByBaseViewID(membersList, "2");
		if (viewByBaseViewID2 != null)
		{
			viewByBaseViewID2.Query = "<Where><Eq><FieldRef Name=\"MemberStatusInt\" Ascending=\"FALSE\"/><Value Type=\"Integer\">1</Value></Eq></Where><OrderBy><FieldRef Name=\"ReputationScore\" Ascending=\"FALSE\"/></OrderBy>";
			viewByBaseViewID2.Update();
		}
		SPView viewByBaseViewID3 = CommunityUtils.GetViewByBaseViewID(membersList, "3");
		if (viewByBaseViewID3 != null)
		{
			viewByBaseViewID3.Query = "<Where><Eq><FieldRef Name=\"MemberStatusInt\" Ascending=\"FALSE\"/><Value Type=\"Integer\">1</Value></Eq></Where><OrderBy><FieldRef Name=\"Created\" Ascending=\"FALSE\"/></OrderBy>";
			viewByBaseViewID3.Update();
		}
		SPView val = CommunityUtils.GetViewByBaseViewID(membersList, "4");
		if (val == null)
		{
			SPView uncustomizedViewByBaseViewId = membersList.GetUncustomizedViewByBaseViewId(int.Parse("4", CultureInfo.InvariantCulture));
			val = uncustomizedViewByBaseViewId.Clone("$Resources:spscore,MembersViewAdmin;", uncustomizedViewByBaseViewId.RowLimit, uncustomizedViewByBaseViewId.Paged, uncustomizedViewByBaseViewId.DefaultView);
		}
		else
		{
			val.ViewFields.Add(memberStatusIntField);
			val.ViewFields.Delete("MemberStatus");
		}
		val.Update();
		SPView viewByBaseViewID4 = CommunityUtils.GetViewByBaseViewID(membersList, "5");
		if (viewByBaseViewID4 == null)
		{
			SPView uncustomizedViewByBaseViewId2 = membersList.GetUncustomizedViewByBaseViewId(int.Parse("5", CultureInfo.InvariantCulture));
			viewByBaseViewID4 = uncustomizedViewByBaseViewId2.Clone("$Resources:spscore,SingleMemberView;", uncustomizedViewByBaseViewId2.RowLimit, uncustomizedViewByBaseViewId2.Paged, uncustomizedViewByBaseViewId2.DefaultView);
			viewByBaseViewID4.Update();
		}
	}

	private static void UpdateMemberStatusInListItems(SPWeb web, SPList membersList)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		SPListItemCollection items = membersList.GetItems(new string[0]);
		StringBuilder stringBuilder = new StringBuilder();
		string format = "<Method>\r\n                                                            <SetList Scope=\"Request\">{0}</SetList>\r\n                                                            <SetVar Name=\"ID\">{1}</SetVar>\r\n                                                            <SetVar Name=\"Cmd\">Save</SetVar>\r\n                                                            <SetVar Name=\"urn:schemas-microsoft-com:office:office#MemberStatusInt\">1</SetVar>\r\n                                                          </Method>";
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val = item;
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				membersList.ID,
				((SPItem)val).ID.ToString(CultureInfo.InvariantCulture)
			}));
		}
		string command = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch>{0}</Batch>", new object[1] { stringBuilder.ToString() });
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val2 = new SPSite(web.Site.ID);
			try
			{
				SPWeb val3 = val2.OpenWeb(web.ID);
				try
				{
					val3.ProcessBatchData(command);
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
		});
	}

	private static void AddMembersListPreEventReceiver(SPWeb web)
	{
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.MembersList);
		if (communityList != null)
		{
			FunctionalityEnablers.EnsureMembersListPreEventReceiver(communityList);
			return;
		}
		ULS.SendTraceTag(2889693u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunitySiteFeatureReceiver.FeatureUpgrading: Members list is not available at the web: {0}", web.Url);
	}

	private static void RemoveDiscussionListEventReceivers(SPWeb web)
	{
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.DiscussionsList);
		if (communityList != null)
		{
			CommunityUtils.RemoveEventReceiver(communityList, "Microsoft.SharePoint.DiscussionListEventReceiver");
		}
	}

	private static void RemoveTileViewDependency(SPWeb web)
	{
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.MembersList);
		if (communityList != null)
		{
			for (int i = 1; i <= 5; i = checked(i + 1))
			{
				SPView viewByBaseViewId = communityList.Views.GetViewByBaseViewId(i.ToString(CultureInfo.InvariantCulture));
				if (viewByBaseViewId != null)
				{
					RemoveTileViewJSLink(viewByBaseViewId);
				}
			}
		}
		SPList communityList2 = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.CategoriesList);
		if (communityList2 != null)
		{
			SPView viewByBaseViewId2 = communityList2.Views.GetViewByBaseViewId("3");
			if (viewByBaseViewId2 != null)
			{
				RemoveTileViewJSLink(viewByBaseViewId2);
			}
		}
	}

	private static void RemoveTileViewJSLink(SPView view)
	{
		if (!string.IsNullOrEmpty(view.JSLink))
		{
			string text = view.JSLink.ToUpperInvariant();
			if (text.Contains("|SP.UI.TILEVIEW.JS"))
			{
				view.JSLink = text.Replace("|SP.UI.TILEVIEW.JS", string.Empty);
				view.Update();
			}
		}
	}

	private static void AddFeedIntegrationFields(SPWeb web)
	{
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.DiscussionsList);
		if (communityList != null)
		{
			FunctionalityEnablers.AddFeedIntegrationFields(communityList);
			communityList.Update();
		}
		else
		{
			ULS.SendTraceTag(2418120u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunitySiteFeatureReceiver.AddFeedIntegrationFields: Discussion list is not available at the web: {0}", web.Url);
		}
	}

	private static void EnsureIndexesOnMembersList(SPList membersList)
	{
		EnsureIndex(membersList, CommunitiesConstants.CommunityMembership_ReputationScore_FieldId);
		EnsureIndex(membersList, SPBuiltInFieldId.Title);
		EnsureIndex(membersList, SPBuiltInFieldId.Created);
	}

	private static void UpdateMembersList(SPWeb web)
	{
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.MembersList);
		if (communityList != null)
		{
			UpdateReputationScoreForInactiveMembers(communityList);
			EnsureIndexesOnMembersList(communityList);
			UpdateQueryAndPageLimitInViews(communityList);
		}
	}

	private static void UpdateReputationScoreForInactiveMembers(SPList membersList)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = "<Where><Eq><FieldRef Name='" + CommunitiesConstants.StatusIntFieldName + "'/><Value Type='Integer'>" + CommunitiesConstants.MemberStatusInt_Inactive + "</Value></Eq></Where>";
		SPListItemCollection items = membersList.GetItems(val);
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			int num = BaseCommunityEventHandler.ParseAsInt(val2[CommunitiesConstants.CommunityMembership_ReputationScore_FieldId]);
			if (num >= 0)
			{
				val2[CommunitiesConstants.CommunityMembership_ReputationScore_FieldId] = CommunityUtils.GetReputationScoreForStatusChange(CommunitiesConstants.MemberStatusInt_Inactive, num);
				((SPItem)val2).Update();
			}
		}
	}

	private static void EnsureIndex(SPList membersList, Guid fieldId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SPField val = membersList.Fields[fieldId];
		if (val == null)
		{
			return;
		}
		bool flag = false;
		foreach (SPFieldIndex item in (SPBaseCollection)membersList.FieldIndexes)
		{
			SPFieldIndex val2 = item;
			if (val2.FieldCount == 1 && val2.GetField(0).Equals(val.Id))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(2889694u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.UpdateMembersList: Adding index for {0} field", val.InternalName);
			membersList.FieldIndexes.Add(val);
			membersList.Update();
		}
	}

	private static void UpdateQueryAndPageLimitInViews(SPList membersList)
	{
		//IL_00bf: Expected O, but got Unknown
		for (int i = 0; i < ((SPBaseCollection)membersList.Views).Count; i = checked(i + 1))
		{
			SPView val = membersList.Views[i];
			try
			{
				if (val.BaseViewID == "1")
				{
					ULS.SendTraceTag(2889695u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.UpdateMembersList: Updating view at: {0}", val.Url);
					val.Paged = true;
					val.RowLimit = 20u;
					val.Query = "<Where><Geq><FieldRef Name=\"ReputationScore\" /><Value Type=\"Number\">0</Value></Geq></Where><OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\" />";
					val.Update();
				}
				else if (val.BaseViewID == "2")
				{
					ULS.SendTraceTag(2889696u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunitySiteFeatureReceiver.UpdateMembersList: Updating view at: {0}", val.Url);
					val.Query = "<Where><Geq><FieldRef Name=\"ReputationScore\" /><Value Type=\"Number\">0</Value></Geq></Where><OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\" />";
					val.Update();
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(2889697u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunitySiteFeatureReceiver.UpdateMembersList: Unable to update view at: {0} because of exception: {1}", val.Url, ex2);
			}
		}
	}

	private static void CustomizeMembersListForCommunity(SPWeb web, SPList membersList)
	{
		CommunityUtils.SetupPermissionsForList(web, membersList);
		AddOwnerToMembersList(web);
		membersList.Update();
	}

	private static void AddOwnerToMembersList(SPWeb web)
	{
		if (((SPMember)web.Site.SystemAccount).ID != ((SPMember)web.CurrentUser).ID)
		{
			EventChangeRecord eventChangeRecord = new EventChangeRecord(web);
			CommunityUtils.EnsureUserInMembersList(eventChangeRecord, web.CurrentUser);
			eventChangeRecord.UpdateDirtyItems();
		}
	}

	private static void ProvisionCommunitySitePages(SPWeb web)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		SPListCollection lists = web.Lists;
		SPList val = null;
		SPList val2 = null;
		if (lists != null)
		{
			val = lists.EnsureSitePagesLibrary();
			val2 = lists.EnsureSiteAssetsLibrary();
		}
		if (val == null || val2 == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ListGone", new object[0]));
		}
		if ((int)val.BaseTemplate != 119)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "OnlyInWikiLibraries", new object[0]));
		}
		CommunityUtils.SetupPermissionsForList(web, val);
		ProvisionCommunityHomePage(web, val);
		ProvisionCommunityAboutUsPage(web, val);
		ProvisionCommunityPages(web, val);
	}

	private static void ProvisionCommunityAboutUsPage(SPWeb web, SPList wikiList)
	{
		string text = wikiList.RootFolder.Url + "/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8135, web.UICulture) + ".aspx";
		SPFile file = web.GetFile(text);
		if (!file.Exists)
		{
			file = SPUtility.CreateNewWikiPage(wikiList, text);
			using WikiPageBuilder wikiPageBuilder = new WikiPageBuilder(file);
			wikiPageBuilder.Init();
			wikiPageBuilder.StartColumn("width: 66.6%");
			wikiPageBuilder.Write(CommunitiesConstants.AboutUsRulesHeadingHtmlFormat, SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8127, web.UICulture)));
			AboutUsWebPart aboutUsWebPart = new AboutUsWebPart();
			((Part)(object)aboutUsWebPart).ChromeType = PartChromeType.None;
			((Part)(object)aboutUsWebPart).Title = "$Resources:spscore,AboutUs_WebPart_Title";
			wikiPageBuilder.AddWebPart((WebPart)(object)aboutUsWebPart);
			wikiPageBuilder.Write(CommunitiesConstants.AboutUsDescriptionFormat, SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8128, web.UICulture)));
			wikiPageBuilder.Write(CommunitiesConstants.AboutUsRulesHtmlFormat, SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8129, web.UICulture)), SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8130, web.UICulture)), SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8131, web.UICulture)), SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8132, web.UICulture)), SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8133, web.UICulture)), SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8134, web.UICulture)));
			wikiPageBuilder.CloseColumn();
			RenderRightColumn(web, wikiPageBuilder, RightColumnWebPartOptions.Dashboard | RightColumnWebPartOptions.AdminTools | RightColumnWebPartOptions.Members | RightColumnWebPartOptions.Join | RightColumnWebPartOptions.Links, "2");
			wikiPageBuilder.Save();
		}
	}

	private static void ProvisionCommunityHomePage(SPWeb web, SPList wikiList)
	{
		string text = wikiList.RootFolder.Url + "/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8168, web.UICulture) + ".aspx";
		SPFile file = web.GetFile(text);
		if (!file.Exists)
		{
			file = SPUtility.CreateNewWikiPage(wikiList, text);
			using WikiPageBuilder wikiPageBuilder = new WikiPageBuilder(file);
			wikiPageBuilder.Init();
			wikiPageBuilder.StartColumn("width: 66.6%");
			wikiPageBuilder.Write(CommunitiesConstants.WikiPageHtmlDivFormat, CommunitiesConstants.HomePageWelcomeDivClass, SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8125, web.UICulture)));
			SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.DiscussionsList);
			if (communityList != null)
			{
				wikiPageBuilder.AddListViewWebPart(communityList, communityList.DefaultView);
			}
			wikiPageBuilder.CloseColumn();
			RenderRightColumn(web, wikiPageBuilder, RightColumnWebPartOptions.Dashboard | RightColumnWebPartOptions.AdminTools | RightColumnWebPartOptions.Members | RightColumnWebPartOptions.Join, "2");
			wikiPageBuilder.Save();
		}
		if (CommunityUtils.IsCommunitySite(web))
		{
			SPFolder rootFolder = web.RootFolder;
			rootFolder.WelcomePage = text;
			rootFolder.Update();
		}
	}

	private static void ProvisionCommunityPage(SPWeb web, SPList wikiList, string pageName, SPList[] list, SPView[] view, RightColumnWebPartOptions rightColumnWebPartOptions, string membersListBaseViewId, string[] webPartName = null, string welcomeContent = null)
	{
		string text = wikiList.RootFolder.Url + "/" + pageName + ".aspx";
		SPFile file = web.GetFile(text);
		if (file.Exists)
		{
			return;
		}
		file = SPUtility.CreateNewWikiPage(wikiList, text);
		using WikiPageBuilder wikiPageBuilder = new WikiPageBuilder(file);
		wikiPageBuilder.Init();
		wikiPageBuilder.StartColumn("width: 66.6%");
		if (!string.IsNullOrEmpty(welcomeContent))
		{
			wikiPageBuilder.Write(welcomeContent);
		}
		for (int i = 0; i < list.Length; i = checked(i + 1))
		{
			if (webPartName != null)
			{
				wikiPageBuilder.AddListViewWebPart(list[i], view[i], webPartName[i]);
			}
			else
			{
				wikiPageBuilder.AddListViewWebPart(list[i], view[i]);
			}
		}
		wikiPageBuilder.AddNewParagraph();
		wikiPageBuilder.CloseColumn();
		RenderRightColumn(web, wikiPageBuilder, rightColumnWebPartOptions, membersListBaseViewId);
		wikiPageBuilder.Save();
	}

	private static void ProvisionCommunityPages(SPWeb web, SPList wikiList)
	{
		SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.DiscussionsList);
		SPList communityList2 = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.CategoriesList);
		SPList communityList3 = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.MembersList);
		SPView viewByBaseViewID = CommunityUtils.GetViewByBaseViewID(communityList, "2");
		SPView viewByBaseViewID2 = CommunityUtils.GetViewByBaseViewID(communityList2, "4");
		SPView viewByBaseViewID3 = CommunityUtils.GetViewByBaseViewID(communityList2, "3");
		SPView viewFromListPropertiesByGuid = CommunityUtils.GetViewFromListPropertiesByGuid(communityList, CommunitiesConstants.CommunityDiscussionViewCategoryGuid);
		SPView viewFromListPropertiesByGuid2 = CommunityUtils.GetViewFromListPropertiesByGuid(communityList, CommunitiesConstants.CommunityDiscussionViewCategoryFeaturedPreviewGuid);
		string welcomeContent = string.Format(CultureInfo.CurrentCulture, CommunitiesConstants.WikiPageHtmlDivFormat, new object[2]
		{
			CommunitiesConstants.HomePageWelcomeDivClass,
			SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8126, web.UICulture))
		});
		ProvisionCommunityPage(web, wikiList, StringResourceManager.GetStringWithCultureInfo((LocStringId)8164, web.UICulture), (SPList[])(object)new SPList[1] { communityList }, (SPView[])(object)new SPView[1] { viewByBaseViewID }, RightColumnWebPartOptions.AdminTools, null);
		ProvisionCommunityPage(web, wikiList, StringResourceManager.GetStringWithCultureInfo((LocStringId)8165, web.UICulture), (SPList[])(object)new SPList[3] { communityList2, communityList, communityList }, (SPView[])(object)new SPView[3] { viewByBaseViewID3, viewFromListPropertiesByGuid2, viewFromListPropertiesByGuid }, RightColumnWebPartOptions.AdminTools | RightColumnWebPartOptions.Members, "2", new string[3] { null, "$Resources:spscore,Communities_FeaturedDiscussions_WebPart_Title;", null });
		ProvisionCommunityPage(web, wikiList, StringResourceManager.GetStringWithCultureInfo((LocStringId)8166, web.UICulture), (SPList[])(object)new SPList[1] { communityList2 }, (SPView[])(object)new SPView[1] { viewByBaseViewID2 }, RightColumnWebPartOptions.Dashboard | RightColumnWebPartOptions.AdminTools | RightColumnWebPartOptions.Members, "2", null, welcomeContent);
		ProvisionCommunityPage(web, wikiList, StringResourceManager.GetStringWithCultureInfo((LocStringId)8167, web.UICulture), (SPList[])(object)new SPList[1] { communityList3 }, (SPView[])(object)new SPView[1] { CommunityUtils.GetViewByBaseViewID(communityList3, "1") }, RightColumnWebPartOptions.MyMembership | RightColumnWebPartOptions.AdminTools | RightColumnWebPartOptions.Join, null);
	}

	private static void RenderRightColumn(SPWeb web, WikiPageBuilder builder, RightColumnWebPartOptions rightColumnWebpartOptions, string membersListBaseViewId)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		builder.StartColumn("width: 33.3%");
		if (rightColumnWebpartOptions.HasFlag(RightColumnWebPartOptions.AdminTools))
		{
			CommunityAdminWebPart communityAdminWebPart = new CommunityAdminWebPart();
			((Part)(object)communityAdminWebPart).ChromeType = PartChromeType.None;
			((Part)(object)communityAdminWebPart).Title = "$Resources:spscore,CommunityAdmin_WebPart_Title";
			builder.AddWebPart((WebPart)(object)communityAdminWebPart);
		}
		if (rightColumnWebpartOptions.HasFlag(RightColumnWebPartOptions.Join))
		{
			CommunityJoinWebPart communityJoinWebPart = new CommunityJoinWebPart();
			((Part)(object)communityJoinWebPart).ChromeType = PartChromeType.None;
			((Part)(object)communityJoinWebPart).Title = "$Resources:spscore,CommunityJoin_WebPart_Title";
			builder.AddWebPart((WebPart)(object)communityJoinWebPart);
		}
		if (rightColumnWebpartOptions.HasFlag(RightColumnWebPartOptions.Dashboard))
		{
			DashboardWebPart dashboardWebPart = new DashboardWebPart();
			((Part)(object)dashboardWebPart).ChromeType = PartChromeType.None;
			((Part)(object)dashboardWebPart).Title = "$Resources:spscore,Dashboard_WebPart_Title";
			builder.AddWebPart((WebPart)(object)dashboardWebPart);
		}
		if (rightColumnWebpartOptions.HasFlag(RightColumnWebPartOptions.MyMembership))
		{
			MyMembershipWebPart myMembershipWebPart = new MyMembershipWebPart();
			((Part)(object)myMembershipWebPart).ChromeType = PartChromeType.None;
			((Part)(object)myMembershipWebPart).Title = "$Resources:spscore,MyMembership_WebPart_Title";
			builder.AddWebPart((WebPart)(object)myMembershipWebPart);
		}
		if (rightColumnWebpartOptions.HasFlag(RightColumnWebPartOptions.Members))
		{
			SPList communityList = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.MembersList);
			if (communityList != null)
			{
				SPView viewByBaseViewID = CommunityUtils.GetViewByBaseViewID(communityList, membersListBaseViewId);
				if (viewByBaseViewID != null)
				{
					builder.AddListViewWebPart(communityList, viewByBaseViewID, null, true);
				}
			}
		}
		if (rightColumnWebpartOptions.HasFlag(RightColumnWebPartOptions.Links))
		{
			BlogLinksWebPart val = new BlogLinksWebPart();
			((Part)(object)val).ChromeType = PartChromeType.None;
			SPList communityList2 = FunctionalityEnablers.GetCommunityList(web, FunctionalityEnablers.CommunityListType.DiscussionsList);
			if (communityList2 != null)
			{
				val.ListId = communityList2.ID;
				val.HideAlertMeLink = true;
				builder.AddWebPart((WebPart)(object)val);
			}
		}
		builder.CloseColumn();
	}

	private static void CustomizeQuickLaunch(SPWeb web)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		SPNavigationNodeCollection val = web.Navigation.QuickLaunch;
		SPList val2 = web.Lists.EnsureSitePagesLibrary();
		checked
		{
			if (CommunityUtils.IsCommunitySite(web))
			{
				if (val != null)
				{
					for (int num = ((SPBaseCollection)val).Count - 1; num >= 0; num--)
					{
						if (val[num] != null)
						{
							val[num].Delete();
						}
					}
				}
			}
			else
			{
				SPNavigationNode val3 = val.AddAsLast(new SPNavigationNode("$Resources:spscore,Community_QuickLaunch", string.Empty));
				val = val3.Children;
			}
			string text = val2.RootFolder.Url + "/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8168, web.UICulture) + ".aspx";
			val.AddAsLast(new SPNavigationNode("$Resources:spscore,Home_QuickLaunch", text));
			string text2 = val2.RootFolder.Url + "/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8166, web.UICulture) + ".aspx";
			val.AddAsLast(new SPNavigationNode("$Resources:spscore,Categories_QuickLaunch", text2));
			string text3 = val2.RootFolder.Url + "/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8167, web.UICulture) + ".aspx";
			val.AddAsLast(new SPNavigationNode("$Resources:spscore,Members_QuickLaunch", text3));
			string text4 = val2.RootFolder.Url + "/" + StringResourceManager.GetStringWithCultureInfo((LocStringId)8135, web.UICulture) + ".aspx";
			val.AddAsLast(new SPNavigationNode("$Resources:spscore,About_QuickLaunch", text4));
		}
	}

	private static void CleanupQuickLaunch(SPWeb web)
	{
		if (CommunityUtils.IsCommunitySite(web))
		{
			return;
		}
		SPNavigationNodeCollection quickLaunch = web.Navigation.QuickLaunch;
		if (quickLaunch == null)
		{
			return;
		}
		checked
		{
			for (int num = ((SPBaseCollection)quickLaunch).Count - 1; num >= 0; num--)
			{
				if (quickLaunch[num] != null && quickLaunch[num].Title.Equals(SPUtility.GetLocalizedString("$Resources:spscore,Community_QuickLaunch", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), StringComparison.CurrentCulture))
				{
					quickLaunch[num].Delete();
					break;
				}
			}
		}
	}

	private void ToggleListsAllowDeletion(SPWeb web, bool allowDeletion)
	{
		FunctionalityEnablers.CommunityListType[] array = new FunctionalityEnablers.CommunityListType[5]
		{
			FunctionalityEnablers.CommunityListType.DiscussionsList,
			FunctionalityEnablers.CommunityListType.MembersList,
			FunctionalityEnablers.CommunityListType.CategoriesList,
			FunctionalityEnablers.CommunityListType.BadgesList,
			FunctionalityEnablers.CommunityListType.AbuseReportsList
		};
		foreach (FunctionalityEnablers.CommunityListType communityListType in array)
		{
			SPList communityList = FunctionalityEnablers.GetCommunityList(web, communityListType);
			ToggleListAllowDeletion(communityList, allowDeletion);
			if (communityListType == FunctionalityEnablers.CommunityListType.DiscussionsList)
			{
				FunctionalityEnablers.UpdateMemberField(communityList, required: false);
			}
		}
	}

	private static void ToggleListAllowDeletion(SPList list, bool allowDeletion)
	{
		if (list != null && list.AllowDeletion != allowDeletion)
		{
			list.AllowDeletion = allowDeletion;
			list.Update();
		}
	}

	private static void DeactivateDependentFeatures(SPWeb web)
	{
		Guid[] array = new Guid[4]
		{
			CommunitiesConstants.DiscussionBoardList_FeatureId,
			CommunitiesConstants.MembersList_FeatureId,
			CommunitiesConstants.CategoriesList_FeatureId,
			CommunitiesConstants.AbuseReportsList_FeatureId
		};
		Guid[] array2 = array;
		foreach (Guid guid in array2)
		{
			try
			{
				web.Features.Remove(guid, true);
			}
			catch (InvalidOperationException)
			{
			}
		}
	}
}
