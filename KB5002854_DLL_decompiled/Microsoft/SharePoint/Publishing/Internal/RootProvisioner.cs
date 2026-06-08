using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Principal;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.FieldTypes;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class RootProvisioner
{
	[Flags]
	private enum RolePermissions : ulong
	{
		None = 0uL,
		Approver = 0x1B03C4313FFuL,
		HierarchyManager = 0x400001F07EE71BEFuL,
		Viewer = 0x30021uL
	}

	internal const string JobIdFieldDisplayName = "JobId";

	internal const string ItemUrlFieldDisplayName = "ItemUrl";

	internal const string ItemTypeFieldDisplayName = "ItemType";

	internal const string LROUserNameFieldDisplayName = "User Name";

	internal const string LROStatusFieldDisplayName = "Status";

	internal const string LROWaitMessageFieldDisplayName = "Wait Message";

	internal const string LROStatusDescriptionFieldDisplayName = "Status Description";

	internal const string LRONavigateWhenDoneUrlFieldDisplayName = "Url to Navigate To";

	internal const string LROGearsImageUrlFieldDisplayName = "Gears Image";

	internal const string LRORetryNavigateUrlFieldDisplayName = "Url to Retry";

	internal const string LROTotalOperationsToBePerformedFieldDisplayName = "Total number of Operations";

	internal const string LROOperationsPerformedFieldDisplayName = "Operations Performed";

	internal const string LROTimeStartedFieldDisplayName = "Time Started";

	internal const string LROTimeLastUpdatedFieldDisplayName = "Time Last Updated";

	internal const string LROErrorsEncounteredDisplayName = "Errors Encountered";

	internal const string LROSuccessesEncounteredDisplayName = "Sucesses Encountered";

	internal const string LROUserRequestedCancel = "User Requested Cancel";

	internal const string LROUserCanCancel = "User Can Cancel";

	internal const string LRORedirectWhenFinished = "Redirect When Finished";

	internal const string LRORetryInformation = "Retry Information";

	internal const string LROPreviousJobId = "Previous JobId";

	internal const string LROOriginalJobId = "Original JobId";

	internal const string LROJobType = "Type Of Job";

	internal const string LROJobTypeInternalName = "Type_x0020_Of_x0020_Job";

	internal const string RelationshipListGroupIDFieldDisplayName = "GroupID";

	internal const string RelationshipListObjectUrlFieldDisplayName = "ObjectID";

	internal const string RelationshipListParentUrlFieldDisplayName = "ParentAreaID";

	internal const string RelationshipListDeletedFieldDisplayName = "Deleted";

	internal const string RelationshipListGroupGuidFieldDisplayName = "GroupGuid";

	internal const string RelationshipListLastPropagatedSourcePageVersionFieldDisplayName = "LastPropagatedSourcePageVersion";

	internal const string RelationshipListEntryTypeFieldDisplayName = "EntryType";

	internal const string RelationshipListEntryStatusDisplayName = "Status";

	internal const string RelationshipListEntryLabelIdDisplayName = "Label";

	internal const string NotificationListUrlFieldDisplayName = "PageURL";

	internal const string NotificationListDeliveryDateFieldDisplayName = "DeliveryDate";

	internal const string VariationLabelLabelFieldInternalName = "Title";

	internal const string VariationLabelLabelFieldDisplayName = "Label";

	internal const string VariationLabelFlagControlDisplayNameFieldDisplayName = "Flag Control Display Name";

	internal const string VariationLabelLanguageFieldDisplayName = "Language";

	internal const string VariationLabelLocaleFieldDisplayName = "Locale";

	internal const string VariationLabelIsSourceFieldDisplayName = "Is Source";

	internal const string VariationLabelIsSourceFieldInternalName = "Is_x0020_Source";

	internal const string VariationLabelDescriptionFieldDisplayName = "Description";

	internal const string VariationLabelHierarchyCreationModeFieldDisplayName = "Hierarchy Creation Mode";

	internal const string VariationLabelHierarchyCreationModePublishingSitesAndAllPages = "Publishing Sites and All Pages";

	internal const string VariationLabelHierarchyCreationModeRootSitesOnly = "Root Sites Only";

	internal const string VariationLabelHierarchyCreationModePublishingSitesOnly = "Publishing Sites Only";

	internal const string VariationLabelHierarchyIsCreatedFieldDisplayName = "Hierarchy Is Created";

	internal const string VariationLabelTopWebUrlFieldDisplayName = "Top Web URL";

	internal const string VariationLabelNotificationModeDisplayName = "NotificationMode";

	internal const string VariationRootPageLayoutName = "VariationRootPageLayout.aspx";

	internal const string VariationRootPageName = "VariationRoot.aspx";

	internal const string LROStatusListName = "Long Running Operation Status";

	internal const string ReusableTextTypeFieldInternalName = "ContentCategory";

	internal const string ReusableTextAutomaticUpdateFieldInternalName = "AutomaticUpdate";

	internal const string ReusableShowInRibbonFieldInternalName = "ShowInRibbon";

	internal const string ReusableTextFieldInternalName = "ReusableText";

	internal const string ReusableHtmlFieldInternalName = "ReusableHtml";

	internal const string ReportsListBaseTypeFieldId = "{33254558-5F60-43a1-8C30-F02BEE20D03A}";

	internal const string ReportsListQueryXmlFieldId = "{0500C41A-0F80-4b01-9892-7C085EB461AB}";

	internal const string ReportsListTitleIdFieldId = "{8C4CFE39-587C-45b0-9754-71810A01C5E2}";

	internal const string ReportsListDescIdFieldId = "{9A0A9832-8BF1-4de4-A809-C97BD256FBE7}";

	internal const uint ViewRowLimit = 30u;

	private static readonly Guid LogAllUserNameValueKillSwitch = new Guid("9C95CC01-F3AF-4310-84B7-CCC41136117B");

	private SPWeb rootWeb;

	private bool allowRss = true;

	private ProvisioningHelper.VersioningSettings versioningOnDocuments;

	private ProvisioningHelper.VersioningSettings versioningOnImages;

	private ProvisioningHelper.VersioningSettings versioningOnReusableContent;

	private bool enableModerationOnDocuments = true;

	private bool enableModerationOnImages = true;

	private bool enableModerationOnReusableContent = true;

	private bool enableApprovalWorkflowOnDocuments;

	private bool enableApprovalWorkflowOnImages;

	private bool requireCheckoutOnDocuments = true;

	private bool requireCheckoutOnImages = true;

	private bool enableSchedulingOnDocuments;

	private bool enableSchedulingOnImages;

	private bool initialAllowAutoIndexing;

	private PublishingSite pubSite;

	private PageLayoutCollection pageLayoutCollection;

	internal static string ReusableTextListName => Resources.GetString(ResourceFileType.Templates, "ReusableTextListName");

	internal static string ReusableTextListUrlName => "ReusableContent";

	internal static string ReusableTextContentPreviewViewName => ProvisioningHelper.GetReusableListViewName("ReusableTextContentPreviewViewName");

	internal static string ReusableTextAutomaticUpdateEnabledViewName => ProvisioningHelper.GetReusableListViewName("ReusableTextAutomaticUpdateEnabledViewName");

	internal static string ReusableTextAutomaticUpdateDisabledViewName => ProvisioningHelper.GetReusableListViewName("ReusableTextAutomaticUpdateDisabledViewName");

	internal static string VariationLabelsListName => Resources.GetString(ResourceFileType.Templates, "VariationLabelsListName", useUICulture: false);

	internal static string VariationLabelsListDescription => Resources.GetString(ResourceFileType.Templates, "VariationLabelsListDescription");

	internal static string RelationshipsListName => Resources.GetString(ResourceFileType.Templates, "RelationshipsListName", useUICulture: false);

	internal static string RelationshipsListDescription => Resources.GetString(ResourceFileType.Templates, "RelationshipsListDescription");

	internal static string ReportsListName => Resources.GetString(ResourceFileType.Templates, "SmtReportsListName");

	internal static string ReportsListDescription => Resources.GetString(ResourceFileType.Templates, "SmtReportsListDescription");

	internal static string ReportsListQueryDisplayName => Resources.GetString(ResourceFileType.Templates, "SmtReportTitle");

	internal static string ReportsListQueryXml => Resources.GetString(ResourceFileType.Templates, "SmtCamlQuery");

	internal static string ReportsListBaseTypeXml => Resources.GetString(ResourceFileType.Templates, "SmtListType");

	internal static string ReportsListQueryDescription => Resources.GetString(ResourceFileType.Templates, "SmtReportsListDescriptionFieldName");

	internal static string PublishedLinksListName => Resources.GetString(ResourceFileType.Templates, "PublishedLinksListName");

	internal static string PublishedLinksListUrlName => "PublishedLinks";

	internal static Guid ReportsListBaseTypeXmlInternalName => new Guid("{33254558-5F60-43a1-8C30-F02BEE20D03A}");

	internal static Guid ReportsListQueryXmlInternalName => new Guid("{0500C41A-0F80-4b01-9892-7C085EB461AB}");

	internal static Guid ReportsListTitleIdInternalName => new Guid("{8C4CFE39-587C-45b0-9754-71810A01C5E2}");

	internal static Guid ReportsListDescIdInternalName => new Guid("{9A0A9832-8BF1-4de4-A809-C97BD256FBE7}");

	private PageLayoutCollection PageLayoutCollection => pageLayoutCollection;

	internal static bool SetDefaultPagingLimits(SPView view)
	{
		if (view != null)
		{
			bool result = !view.Paged || view.RowLimit != 30;
			view.RowLimit = 30u;
			view.Paged = true;
			return result;
		}
		return false;
	}

	internal RootProvisioner(SPSite site, bool allowRss, ProvisioningHelper.VersioningSettings versioningOnDocuments, ProvisioningHelper.VersioningSettings versioningOnImages, ProvisioningHelper.VersioningSettings versioningOnReusableContent, bool enableModerationOnDocuments, bool enableModerationOnImages, bool enableModerationOnReusableContent, bool enableApprovalWorkflowOnDocuments, bool enableApprovalWorkflowOnImages, bool requireCheckoutOnDocuments, bool requireCheckoutOnImages, bool enableSchedulingOnDocuments, bool enableSchedulingOnImages, bool initialAllowAutoIndexing)
	{
		pubSite = new PublishingSite(site);
		rootWeb = site.RootWeb;
		this.allowRss = allowRss;
		this.versioningOnDocuments = versioningOnDocuments;
		this.versioningOnImages = versioningOnImages;
		this.versioningOnReusableContent = versioningOnReusableContent;
		this.enableModerationOnDocuments = enableModerationOnDocuments;
		this.enableModerationOnImages = enableModerationOnImages;
		this.enableModerationOnReusableContent = enableModerationOnReusableContent;
		this.requireCheckoutOnDocuments = requireCheckoutOnDocuments;
		this.requireCheckoutOnImages = requireCheckoutOnImages;
		this.enableSchedulingOnDocuments = enableSchedulingOnDocuments;
		this.enableSchedulingOnImages = enableSchedulingOnImages;
		this.initialAllowAutoIndexing = initialAllowAutoIndexing;
		if (enableApprovalWorkflowOnDocuments || enableApprovalWorkflowOnImages)
		{
			ULS.SendTraceTag(947156336u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "ApprovalWorkflowCheck: PublishingResources feature is being activated on site {0} with enableApprovalWorkflowOnDocuments == {1} and enableApprovalWorkflowOnImages == {2}.  Checking to see if the required WSS features are activated.", site.Url, enableApprovalWorkflowOnDocuments.ToString(), enableApprovalWorkflowOnImages.ToString());
			if (!ProvisioningHelper.IsWorkflowActive(site))
			{
				ULS.SendTraceTag(947156337u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "ApprovalWorkflowCheck: PublishingResources feature is being activated on site {0} with enableApprovalWorkflowOnDocuments == {1} and enableApprovalWorkflowOnImages == {2}.  But the Workflow features are not active. Disabling approval workflow(s).", site.Url, enableApprovalWorkflowOnDocuments.ToString(), enableApprovalWorkflowOnImages.ToString());
			}
			else
			{
				ULS.SendTraceTag(947156338u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "ApprovalWorkflowCheck: PublishingResources feature is being activated on site {0} with enableApprovalWorkflowOnDocuments == {1} and enableApprovalWorkflowOnImages == {2}.  All the Workflow features are active. Enabling approval workflow(s).", site.Url, enableApprovalWorkflowOnDocuments.ToString(), enableApprovalWorkflowOnImages.ToString());
				this.enableApprovalWorkflowOnDocuments = enableApprovalWorkflowOnDocuments;
				this.enableApprovalWorkflowOnImages = enableApprovalWorkflowOnImages;
			}
		}
	}

	internal void Provision()
	{
		ULS.SendTraceTag(947156339u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RootProvisioner.Provision() called with with allowRss = '{0}', versioningOnDocuments = {1}, versioningOnImages = {2}, versioningOnReusableContent = {3}, enableModerationOnDocuments = {4}, enableModerationOnImages = {5}, enableModerationOnReusableContent = {6}, enableApprovalWorkflowOnDocuments = {7}, enableApprovalWorkflowOnImages = {8}, requireCheckoutOnDocuments = {9}, requireCheckoutOnImages = {10}, enableSchedulingOnDocuments = {11}, enableSchedulingOnImages = {12}.", allowRss.ToString(), versioningOnDocuments.ToString(), versioningOnImages.ToString(), versioningOnReusableContent.ToString(), enableModerationOnDocuments.ToString(), enableModerationOnImages.ToString(), enableModerationOnReusableContent.ToString(), enableApprovalWorkflowOnDocuments.ToString(), enableApprovalWorkflowOnImages.ToString(), requireCheckoutOnDocuments.ToString(), requireCheckoutOnImages.ToString(), enableSchedulingOnDocuments.ToString(), enableSchedulingOnImages.ToString());
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(rootWeb, delegate
		{
			SPList val = CreateCacheProfilesList();
			ConfigureMasterPageGallery(val);
			SPList styleLibrary = ProvisioningHelper.CreateStyleDocumentLibrary(rootWeb.Lists, createStyleSheetFolder: true);
			SPList quickDeployItemsLists = CreateQuickDeployItemsList();
			SPList approvalTaskList = ProvisioningHelper.CreateApprovalTaskList(rootWeb.Lists);
			CreateDocumentsDocumentLibrary(approvalTaskList);
			SPList imagesLibrary = CreateImagesDocumentLibrary(approvalTaskList);
			SPList publishedLinksList = CreatePublishedLinksList();
			SPList lroList = CreateLROList();
			CreateNotificationList();
			CreateReportsList();
			SPList variationRelationshipList = CreateRelationshipList();
			SPList variationLabelsList = CreateVariationLabelsList();
			CreateReusableTextList();
			CreateConsoleXmlFiles();
			AddSecuritySettings(rootWeb, styleLibraryOnly: false, styleLibrary, quickDeployItemsLists, val, lroList, variationRelationshipList, variationLabelsList, publishedLinksList, imagesLibrary);
			ProvisioningHelper.AddOrUpdateWebProperty(rootWeb.Url, rootWeb.AllProperties, "__CacheProfileListId", val.ID);
			rootWeb.AllowAutomaticASPXPageIndexing = initialAllowAutoIndexing;
			ProvisioningHelper.DisableSaveSiteAsTemplateOnWeb(rootWeb);
			rootWeb.Update();
			if (pubSite.Site.WebApplication.AllowDesigner)
			{
				pubSite.Site.AllowDesigner = true;
			}
			if (pubSite.Site.WebApplication.AllowMasterPageEditing)
			{
				pubSite.Site.AllowMasterPageEditing = true;
			}
			if (pubSite.Site.WebApplication.AllowRevertFromTemplate)
			{
				pubSite.Site.AllowRevertFromTemplate = true;
			}
			if (pubSite.Site.WebApplication.ShowURLStructure)
			{
				pubSite.Site.ShowURLStructure = true;
			}
		});
		pubSite.Site.SyndicationEnabled = allowRss;
		ULS.SendTraceTag(909259893u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root web updated.");
	}

	internal void Unprovision()
	{
		if (!ProvisioningHelper.DeleteDocLibIfEmpty(rootWeb, "SiteCollectionDocuments"))
		{
			ProvisioningHelper.DisableApprovalWorkflowOnSubmit(rootWeb, "SiteCollectionDocuments", "__PublishingSiteDocumentsApprovalWorkflowId");
		}
		if (!ProvisioningHelper.DeleteDocLibIfEmpty(rootWeb, "SiteCollectionImages"))
		{
			ProvisioningHelper.DisableApprovalWorkflowOnSubmit(rootWeb, "SiteCollectionImages", "__PublishingSiteImagesApprovalWorkflowId");
		}
		ProvisioningHelper.DeleteDocLibIfEmpty(rootWeb, "Style Library");
		ProvisioningHelper.DeleteListIfEmpty(rootWeb, "Quick Deploy Items");
		ProvisioningHelper.DeleteListIfEmpty(rootWeb, "Cache Profiles");
		ProvisioningHelper.DeleteListIfEmpty(rootWeb, "Notification Pages");
		ProvisioningHelper.DeleteListIfEmpty(rootWeb, "Reports List");
		ProvisioningHelper.DeleteListIfEmpty(rootWeb, "Relationships List");
		ProvisioningHelper.DeleteListIfEmpty(rootWeb, "Variation Labels");
		ProvisioningHelper.DeleteListIfEmpty(rootWeb, ReusableTextListUrlName);
		RemovePublishingSiteProperties();
		UnconfigureMasterPageGallery();
	}

	internal void RemovePublishingSiteProperties()
	{
		ProvisioningHelper.RemoveWebProperty(rootWeb.Url, rootWeb.AllProperties, "__CacheProfileListId");
		ProvisioningHelper.RemoveWebProperty(rootWeb.Url, rootWeb.AllProperties, "__SiteColDocumentsListId");
		ProvisioningHelper.RemoveWebProperty(rootWeb.Url, rootWeb.AllProperties, "__SiteColImagesListId");
		ProvisioningHelper.RemoveWebProperty(rootWeb.Url, rootWeb.AllProperties, "__PublishingSiteDocumentsApprovalWorkflowId");
		ProvisioningHelper.RemoveWebProperty(rootWeb.Url, rootWeb.AllProperties, "__PublishingSiteImagesApprovalWorkflowId");
	}

	internal static void AddSecuritySettings(SPWeb rootWeb, bool styleLibraryOnly, SPList styleLibrary, SPList quickDeployItemsLists, SPList cacheProfileList, SPList lroList, SPList variationRelationshipList, SPList variationLabelsList, SPList publishedLinksList, SPList imagesLibrary)
	{
		//IL_0612: Expected O, but got Unknown
		//IL_0680: Expected O, but got Unknown
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b8: Expected O, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected O, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		CommonUtilities.ConfirmNotNull(styleLibrary, "styleLibrary");
		if (!styleLibraryOnly)
		{
			CommonUtilities.ConfirmNotNull(quickDeployItemsLists, "quickDeployItemsLists");
			CommonUtilities.ConfirmNotNull(cacheProfileList, "cacheProfileList");
			CommonUtilities.ConfirmNotNull(lroList, "lroList");
			CommonUtilities.ConfirmNotNull(variationRelationshipList, "variationRelationshipList");
			CommonUtilities.ConfirmNotNull(variationLabelsList, "variationLabelsList");
			CommonUtilities.ConfirmNotNull(publishedLinksList, "publishedLinksList");
			CommonUtilities.ConfirmNotNull(imagesLibrary, "imagesLibrary");
		}
		SPGroup val = null;
		SPGroup val2 = null;
		SPGroup val3 = null;
		SPGroup val4 = null;
		SPGroup val5 = null;
		SPGroup val6 = null;
		if (!rootWeb.Provisioned)
		{
			ULS.SendTraceTag(959590522u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Creating the default SharePoint Site security groups.");
			SPUser owner = rootWeb.Site.Owner;
			SPUser secondaryContact = rootWeb.Site.SecondaryContact;
			string text = null;
			if (owner != null && !owner.IsDomainGroup)
			{
				text = ((SPPrincipal)owner).LoginName;
			}
			string text2 = null;
			if (secondaryContact != null && !secondaryContact.IsDomainGroup)
			{
				text2 = ((SPPrincipal)secondaryContact).LoginName;
			}
			rootWeb.CreateDefaultAssociatedGroups(text, text2, rootWeb.Title);
			ULS.SendTraceTag(959590753u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created the default SharePoint Site security groups.");
		}
		try
		{
			ULS.SendTraceTag(896492647u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Creating security groups.");
			SPGroupCollection siteGroups = rootWeb.SiteGroups;
			SPUser currentUser = rootWeb.CurrentUser;
			bool addOwnerToGroup = true;
			if (((SPMember)rootWeb.Site.SystemAccount).ID == ((SPMember)currentUser).ID)
			{
				addOwnerToGroup = false;
			}
			val = ProvisioningHelper.AddSecurityGroup(siteGroups, Resources.GetString("GroupNameRootWebMpg"), Resources.GetString("GroupDescriptionRootWebMpg15"), currentUser, addOwnerToGroup);
			val2 = ProvisioningHelper.AddSecurityGroup(siteGroups, Resources.GetString("GroupNameDesigners"), Resources.GetString("GroupDescriptionDesigners"), currentUser, addOwnerToGroup);
			val3 = ProvisioningHelper.AddSecurityGroup(siteGroups, Resources.GetString("GroupNameHierarchyManagers"), Resources.GetString("GroupDescriptionHierarchyManagers"), currentUser, addOwnerToGroup);
			val4 = ProvisioningHelper.AddSecurityGroup(siteGroups, Resources.GetString("GroupNameApprovers"), Resources.GetString("GroupDescriptionApprovers"), currentUser, addOwnerToGroup);
			val5 = ProvisioningHelper.AddSecurityGroup(siteGroups, Resources.GetString("GroupNameViewers"), Resources.GetString("GroupDescriptionViewers"), currentUser, addOwnerToGroup);
			val6 = ProvisioningHelper.AddSecurityGroup(siteGroups, Resources.GetString("GroupNameQuickDeployUsers"), Resources.GetString("GroupDescriptionQuickDeployUsers"), currentUser, addOwnerToGroup);
			ULS.SendTraceTag(876115313u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created security groups.");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235770u, ULSCat.msoulscat_CMS_Provisioning, ex, "AddSecuritySettings failed adding security groups.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningSecurityGroups"), ex);
		}
		SPRoleDefinition role = null;
		SPRoleDefinition role2 = null;
		SPRoleDefinition role3 = null;
		SPRoleDefinition val7 = null;
		SPRoleDefinition val8 = null;
		SPRoleDefinition val9 = null;
		try
		{
			SPRoleDefinitionCollection roleDefinitions = rootWeb.RoleDefinitions;
			bool flag = false;
			foreach (SPRoleDefinition item in (SPBaseCollection)roleDefinitions)
			{
				SPRoleDefinition val10 = item;
				if (val10.Order != int.MaxValue && val10.Order != 0)
				{
					ULS.SendTraceTag(947156340u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Found a role definition '{0}' on site '{1}' which has had an order set to '{2}'", ((object)val10.Type).ToString(), rootWeb.Url, val10.Order.ToString(CultureInfo.InvariantCulture));
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(947156341u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Setting the order of OOB WSS role definitions on site '{0}'", rootWeb.Url);
				val7 = ProvisioningHelper.SetRoleDefinitionOrder(rootWeb, (SPRoleType)3, 5);
				val8 = ProvisioningHelper.SetRoleDefinitionOrder(rootWeb, (SPRoleType)2, 6);
				val9 = ProvisioningHelper.SetRoleDefinitionOrder(rootWeb, (SPRoleType)4, 2);
				ProvisioningHelper.SetRoleDefinitionOrder(rootWeb, (SPRoleType)5, 1);
				ProvisioningHelper.SetRoleDefinitionOrder(rootWeb, (SPRoleType)1, 8);
			}
			else
			{
				val7 = roleDefinitions.GetByType((SPRoleType)3);
				val8 = roleDefinitions.GetByType((SPRoleType)2);
				val9 = roleDefinitions.GetByType((SPRoleType)4);
			}
			if (rootWeb.Site.CompatibilityLevel < 15)
			{
				role = ProvisioningHelper.AddRoleDefinition(roleDefinitions, Resources.GetString("RoleNameApprover"), Resources.GetString("RoleDescriptionApprover"), (SPBasePermissions)1856436900863L, flag ? int.MaxValue : 4);
				role2 = ProvisioningHelper.AddRoleDefinition(roleDefinitions, Resources.GetString("RoleNameHierarchyManager"), Resources.GetString("RoleDescriptionHierarchyManager"), (SPBasePermissions)4611688150860241903L, flag ? int.MaxValue : 3);
				role3 = ProvisioningHelper.AddRoleDefinition(roleDefinitions, Resources.GetString("RoleNameViewer"), Resources.GetString("RoleDescriptionViewer"), (SPBasePermissions)196641, flag ? int.MaxValue : 7);
			}
			else
			{
				using (new ThreadCultureScope(rootWeb))
				{
					role = ProvisioningHelper.AddRoleDefinition(roleDefinitions, "$Resources:cmscore,RoleNameApprover", "$Resources:cmscore,RoleDescriptionApprover", (SPBasePermissions)1856436900863L, flag ? int.MaxValue : 4);
					role2 = ProvisioningHelper.AddRoleDefinition(roleDefinitions, "$Resources:cmscore,RoleNameHierarchyManager", "$Resources:cmscore,RoleDescriptionHierarchyManager", (SPBasePermissions)4611688150860241903L, flag ? int.MaxValue : 3);
					role3 = ProvisioningHelper.AddRoleDefinition(roleDefinitions, "$Resources:cmscore,RoleNameViewer", "$Resources:cmscore,RoleDescriptionViewer", (SPBasePermissions)196641, flag ? int.MaxValue : 7);
				}
			}
			ULS.SendTraceTag(876115314u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created security role definitions.");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(946235952u, ULSCat.msoulscat_CMS_Provisioning, ex2, "AddSecuritySettings failed adding role definitions.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningSecurityRoles"), ex2);
		}
		if (rootWeb.Site.CompatibilityLevel >= 15)
		{
			ULS.SendTraceTag(1967267u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Activating ViewFormPagesLocakDown from Publishing feature. CompatibilityLevel:'{0}'", rootWeb.Site.CompatibilityLevel);
			if (rootWeb.Site.Features[FeatureIds.ViewFormPagesLockDown] == null)
			{
				rootWeb.Site.Features.Add(FeatureIds.ViewFormPagesLockDown);
			}
		}
		SPUser val11 = null;
		try
		{
			string text3 = null;
			text3 = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null).Translate(typeof(NTAccount)).Value;
			val11 = rootWeb.EnsureUser(text3);
			if (!SPKillSwitch.IsActivated(LogAllUserNameValueKillSwitch, "12/11/2017", "Log the value we get for the WellKnownSidType.AuthenticatedUserSid sid."))
			{
				ULS.SendTraceTag(34203288u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Got SPUser to add to MPG group. Name: '{0}'.", ((SPPrincipal)val11).LoginName);
			}
			val.AddUser(val11);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			val11 = null;
			ULS.SendTraceTag(930046325u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Monitorable, "Unable to add Windows-Auth-AllAuthenticatedUsers as an SPUser. This is normal in a non-Windows-Auth case. Exception: '{0}'", ((object)ex4).ToString());
		}
		try
		{
			if (rootWeb.Site.WebApplication.UseClaimsAuthentication)
			{
				SPClaim val12 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
				string text4 = SPClaimProviderManager.Local.EncodeClaim(val12);
				val11 = rootWeb.EnsureUser(text4);
				val.AddUser(val11);
			}
		}
		catch (SPException ex5)
		{
			SPException ex6 = ex5;
			val11 = null;
			ULS.SendTraceTag(1731294577u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Monitorable, "Unable to add AllAuthenticatedUsersSid as an SPUser. This is normal in a non-Claims-Auth case. Exception: '{0}'", ((object)ex6).ToString());
		}
		try
		{
			SPRoleAssignment val13 = new SPRoleAssignment((SPPrincipal)(object)val2);
			val13.RoleDefinitionBindings.Add(val9);
			((SPSecurableObject)styleLibrary).BreakRoleInheritance(true);
			SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)styleLibrary).RoleAssignments;
			roleAssignments.Add(val13);
			ProvisioningHelper.AddRoleAssignment(roleAssignments, (SPPrincipal)(object)val3, role3, addToCurrentScopeOnly: true);
			ProvisioningHelper.AddRoleAssignment(roleAssignments, (SPPrincipal)(object)val4, role3, addToCurrentScopeOnly: true);
			ProvisioningHelper.AddRoleAssignment(roleAssignments, (SPPrincipal)(object)val5, role3, addToCurrentScopeOnly: true);
			ProvisioningHelper.AddRoleAssignment(roleAssignments, (SPPrincipal)(object)val, role3, addToCurrentScopeOnly: true);
			if (!styleLibraryOnly)
			{
				SPList listByUrl = Store.GetListByUrl(rootWeb, "_catalogs/masterpage");
				SPList listByUrl2 = Store.GetListByUrl(rootWeb, "Notification Pages");
				((SPSecurableObject)listByUrl).BreakRoleInheritance(true);
				((SPSecurableObject)quickDeployItemsLists).BreakRoleInheritance(true);
				((SPSecurableObject)listByUrl2).BreakRoleInheritance(true);
				((SPSecurableObject)publishedLinksList).BreakRoleInheritance(true);
				((SPSecurableObject)imagesLibrary).BreakRoleInheritance(true);
				((SPSecurableObject)cacheProfileList).BreakRoleInheritance(true);
				((SPSecurableObject)lroList).BreakRoleInheritance(false);
				((SPSecurableObject)variationLabelsList).BreakRoleInheritance(true);
				((SPSecurableObject)variationRelationshipList).BreakRoleInheritance(true);
				SPRoleAssignmentCollection roleAssignments2 = ((SPSecurableObject)rootWeb).RoleAssignments;
				SPRoleAssignmentCollection roleAssignments3 = ((SPSecurableObject)listByUrl).RoleAssignments;
				SPRoleAssignmentCollection roleAssignments4 = ((SPSecurableObject)quickDeployItemsLists).RoleAssignments;
				SPRoleAssignmentCollection roleAssignments5 = ((SPSecurableObject)publishedLinksList).RoleAssignments;
				SPRoleAssignmentCollection roleAssignments6 = ((SPSecurableObject)imagesLibrary).RoleAssignments;
				SPRoleAssignmentCollection roleAssignments7 = ((SPSecurableObject)cacheProfileList).RoleAssignments;
				roleAssignments2.Add(val13);
				roleAssignments3.Add(val13);
				roleAssignments5.Add(val13);
				roleAssignments6.Add(val13);
				ProvisioningHelper.AddRoleAssignment(roleAssignments2, (SPPrincipal)(object)val3, role2, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments2, (SPPrincipal)(object)val4, role, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments2, (SPPrincipal)(object)val5, role3, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments3, (SPPrincipal)(object)val3, val8, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments3, (SPPrincipal)(object)val4, val8, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments3, (SPPrincipal)(object)val5, role3, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments3, (SPPrincipal)(object)val, role3, addToCurrentScopeOnly: false);
				ProvisioningHelper.AddRoleAssignment(roleAssignments4, (SPPrincipal)(object)val6, val7, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments4, (SPPrincipal)(object)val, role3, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments5, (SPPrincipal)(object)val3, val8, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments5, (SPPrincipal)(object)val4, val8, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments5, (SPPrincipal)(object)val5, role3, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments5, (SPPrincipal)(object)val, role3, addToCurrentScopeOnly: false);
				AddPublishedLinksListSecuritySettings(rootWeb, roleAssignments5, val8);
				ProvisioningHelper.AddRoleAssignment(roleAssignments6, (SPPrincipal)(object)val3, val8, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments6, (SPPrincipal)(object)val4, val8, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments6, (SPPrincipal)(object)val5, role3, addToCurrentScopeOnly: true);
				ProvisioningHelper.AddRoleAssignment(roleAssignments6, (SPPrincipal)(object)val, role3, addToCurrentScopeOnly: true);
				AddCacheProfileSecuritySettings(roleAssignments7, val8);
			}
			ULS.SendTraceTag(876115315u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Set permissions successfully.");
		}
		catch (Exception ex7)
		{
			ULS.SendExceptionTag(946235953u, ULSCat.msoulscat_CMS_Provisioning, ex7, "AddSecuritySettings failed adding role assignments.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningSecurityPermissions"), ex7);
		}
	}

	internal static void AddCacheProfileSecuritySettings(SPRoleAssignmentCollection cacheProfileRoleAssignments, SPRoleDefinition readerRole)
	{
		checked
		{
			for (int num = ((SPBaseCollection)cacheProfileRoleAssignments).Count - 1; num >= 0; num--)
			{
				SPPrincipal member = cacheProfileRoleAssignments[num].Member;
				cacheProfileRoleAssignments.Remove(num);
				ProvisioningHelper.AddRoleAssignment(cacheProfileRoleAssignments, member, readerRole, addToCurrentScopeOnly: true);
			}
		}
	}

	internal static void AddPublishedLinksListSecuritySettings(SPWeb rootWeb, SPRoleAssignmentCollection publishedLinksRoleAssignments, SPRoleDefinition readerRole)
	{
		CommonUtilities.ConfirmNotNull(rootWeb, "rootWeb");
		if (rootWeb.AssociatedMemberGroup != null)
		{
			try
			{
				publishedLinksRoleAssignments.GetAssignmentByPrincipal((SPPrincipal)(object)rootWeb.AssociatedMemberGroup);
				publishedLinksRoleAssignments.Remove((SPPrincipal)(object)rootWeb.AssociatedMemberGroup);
				ProvisioningHelper.AddRoleAssignment(publishedLinksRoleAssignments, (SPPrincipal)(object)rootWeb.AssociatedMemberGroup, readerRole, addToCurrentScopeOnly: true);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(124699u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Unable to find the web's members group in the published links list.");
			}
		}
	}

	internal static void ConfigureCacheProfileFieldsInMasterPageGallery(SPList masterPageList, SPList cacheProfilesList)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		SPContentType val = masterPageList.ContentTypes[masterPageList.ContentTypes.BestMatch(ContentTypeId.PageLayout)];
		string text = string.Concat("<Field Type=\"Lookup\" DisplayName=\"", Resources.GetString("AuthenticatedCacheProfileFieldName"), "\" Required=\"FALSE\" List=\"", cacheProfilesList.ID, "\" WebId=\"", cacheProfilesList.Lists.Web.ID, "\" ShowField=\"Title\" ID=\"", FieldId.AuthenticatedCacheProfile.ToString(), "\" Name=\"AuthenticatedCacheProfile\" StaticName=\"AuthenticatedCacheProfile\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" /> ");
		string text2 = string.Concat("<Field Type=\"Lookup\" DisplayName=\"", Resources.GetString("AnonymousCacheProfileFieldName"), "\" Required=\"FALSE\" List=\"", cacheProfilesList.ID, "\" WebId=\"", cacheProfilesList.Lists.Web.ID, "\" ShowField=\"Title\" ID=\"", FieldId.AnonymousCacheProfile.ToString(), "\" Name=\"AnonymousCacheProfile\" StaticName=\"AnonymousCacheProfile\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" /> ");
		SPField val2 = null;
		SPField val3 = null;
		try
		{
			val2 = val.Fields[FieldId.AuthenticatedCacheProfile];
			val3 = val.Fields[FieldId.AnonymousCacheProfile];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(926443105u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding cache fields to page layouts.");
			bool flag = false;
			try
			{
				val2 = masterPageList.Fields[FieldId.AuthenticatedCacheProfile];
			}
			catch (ArgumentException)
			{
				masterPageList.Fields.AddFieldAsXml(text, false, (SPAddFieldOptions)8);
				flag = true;
			}
			try
			{
				val3 = masterPageList.Fields[FieldId.AnonymousCacheProfile];
			}
			catch (ArgumentException)
			{
				masterPageList.Fields.AddFieldAsXml(text2, false, (SPAddFieldOptions)8);
				flag = true;
			}
			if (flag)
			{
				masterPageList.Update();
			}
			val2 = masterPageList.Fields[FieldId.AuthenticatedCacheProfile];
			val3 = masterPageList.Fields[FieldId.AnonymousCacheProfile];
			val.Sealed = false;
			val.FieldLinks.Add(new SPFieldLink(val2));
			val.FieldLinks.Add(new SPFieldLink(val3));
			val.Sealed = true;
			val.Update();
			SPView defaultView = masterPageList.DefaultView;
			if (defaultView != null)
			{
				ULS.SendTraceTag(926443106u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Adding cache fields to page layouts.");
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				ProvisioningHelper.AddFieldToView(masterPageList, FieldId.Contact, viewFields);
				ProvisioningHelper.AddFieldToView(masterPageList, FieldId.Hidden, viewFields);
				ProvisioningHelper.AddFieldToView(masterPageList, FieldId.AssociatedContentType, viewFields);
				defaultView.Update();
			}
			else
			{
				ULS.SendTraceTag(1681404261u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "No default view - not adding cache fields to page layouts.");
			}
		}
	}

	private SPList ConfigureMasterPageGallery(SPList cacheProfiles)
	{
		SPList val = null;
		try
		{
			bool updateRequired = false;
			val = Store.GetListByUrl(rootWeb, "_catalogs/masterpage");
			if (rootWeb.Site.CompatibilityLevel < 15)
			{
				ProvisioningHelper.EnableStandardVersioningOnList(val, ref updateRequired);
				if (!val.EnableModeration)
				{
					val.EnableModeration = true;
					updateRequired = true;
				}
			}
			else
			{
				ProvisioningHelper.EnableStandardVersioningOnList(val, forceCheckout: false, ref updateRequired);
				if (val.EnableModeration)
				{
					val.EnableModeration = false;
					updateRequired = true;
				}
			}
			if (updateRequired)
			{
				val.Update();
			}
			ProvisioningHelper.EnableAllowEveryoneViewItems(val);
			ConfigureCacheProfileFieldsInMasterPageGallery(val, cacheProfiles);
			SPFolder rootFolder = val.RootFolder;
			ProvisioningHelper.AddFolder(rootFolder, "Editing Menu");
			pageLayoutCollection = pubSite.GetPageLayouts(excludeObsolete: false);
			BlockDeletionOfInUseItemsEventReceiver.RegisterIfNeeded((SPList)(object)pageLayoutCollection.LayoutsDocumentLibrary);
			RemoveWssMasterPageFromNewMenu(val);
			ULS.SendTraceTag(879847284u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Master Page Gallery configured.");
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235954u, ULSCat.msoulscat_CMS_Provisioning, ex, "ConfigureMasterPageGallery failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", "_catalogs/masterpage"), ex);
		}
	}

	private static void RemoveWssMasterPageFromNewMenu(SPList masterPageList)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = default(SPContentTypeId);
		((SPContentTypeId)(ref contentTypeId))._002Ector("0x010105");
		CommonUtilities.RemoveContentTypeFromMasterPageGalleryNewMenu(masterPageList, contentTypeId);
	}

	private SPList UnconfigureMasterPageGallery()
	{
		SPList val = null;
		try
		{
			val = Store.GetListByUrl(rootWeb, "_catalogs/masterpage");
			BlockDeletionOfInUseItemsEventReceiver.Unregister(val);
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235955u, ULSCat.msoulscat_CMS_Provisioning, ex, "UnconfigureMasterPageGallery failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorUnprovisioningLibrary", "_catalogs/masterpage"), ex);
		}
	}

	private void CreateDocumentsDocumentLibrary(SPList approvalTaskList)
	{
		string text = Resources.GetString(ResourceFileType.Templates, "ListNameRootDocuments");
		SPList val = null;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			bool updateRequired = false;
			val = ProvisioningHelper.AddList(lists, "SiteCollectionDocuments", "$Resources:cmscore,ListNameRootDocuments;", "$Resources:cmscore,ListDescriptionRootDocuments;", WssFeatureIds.DocumentLibrary, null, (SPListTemplateType)101, out newListCreated);
			ProvisioningHelper.EnableFolderCreationOnList(val, ref updateRequired);
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				updateRequired = true;
			}
			if (newListCreated)
			{
				ProvisioningHelper.SetVersioningOnList(val, versioningOnDocuments, ref updateRequired);
				if (val.EnableModeration != enableModerationOnDocuments)
				{
					val.EnableModeration = enableModerationOnDocuments;
					updateRequired = true;
				}
				if (val.ForceCheckout != requireCheckoutOnDocuments)
				{
					val.ForceCheckout = requireCheckoutOnDocuments;
					updateRequired = true;
				}
			}
			if (updateRequired)
			{
				val.Update();
			}
			ProvisioningHelper.AddSchedulingFieldsToDocLib(val, rootWeb);
			if (newListCreated)
			{
				if (enableSchedulingOnDocuments)
				{
					ScheduledItem.RegisterSchedulingEventOnList(val);
				}
				else
				{
					ScheduledItem.UpdateHiddenStateOfDateFields(val, hiddenValue: true);
				}
			}
			SPView defaultView = val.DefaultView;
			if (defaultView != null)
			{
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				SetDefaultPagingLimits(defaultView);
				ProvisioningHelper.AddFieldToView(val, SPBuiltInFieldId.CheckoutUser, viewFields);
				if (enableSchedulingOnDocuments)
				{
					ProvisioningHelper.AddFieldToView(val, FieldId.StartDate, viewFields);
					ProvisioningHelper.AddFieldToView(val, FieldId.ExpiryDate, viewFields);
				}
				defaultView.Update();
			}
			else
			{
				ULS.SendTraceTag(1681404262u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SiteCollectionDocuments doclib doesn't have a view - skipped adding fields to view");
			}
			if (newListCreated)
			{
				if (enableApprovalWorkflowOnDocuments)
				{
					ProvisioningHelper.AssociateApprovalWorkflow(rootWeb.Lists, val, approvalTaskList, "__PublishingSiteDocumentsApprovalWorkflowId");
				}
				else
				{
					ProvisioningHelper.DisableApprovalWorkflowOnSubmit(rootWeb, val, "__PublishingSiteDocumentsApprovalWorkflowId");
					ULS.SendTraceTag(947288626u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped associating the approval workflow with list '{0}' because the feature parameters indicated it should not be associated.", text);
				}
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
			if (publishingWeb.SiteCollectionDocumentsListId != val.ID)
			{
				publishingWeb.SiteCollectionDocumentsListId = val.ID;
				publishingWeb.Update();
			}
			ULS.SendTraceTag(876115317u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' library created", text);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235956u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateDocumentsDocumentLibrary failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", text), ex);
		}
	}

	private SPList CreateImagesDocumentLibrary(SPList approvalTaskList)
	{
		string text = Resources.GetString(ResourceFileType.Templates, "ListNameRootImages");
		SPList val = null;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			Guid[] previousVersionFeatureIds = new Guid[1] { WssFeatureIds.DocumentLibrary };
			val = ProvisioningHelper.AddList(lists, "SiteCollectionImages", "$Resources:cmscore,ListNameRootImages;", "$Resources:cmscore,ListDescriptionRootImages;", FeatureIds.AssetLibrary, previousVersionFeatureIds, PublishingTemplateType.AssetLibraryTemplateType, out newListCreated);
			bool updateRequired = false;
			ProvisioningHelper.EnableFolderCreationOnList(val, ref updateRequired);
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				updateRequired = true;
			}
			if (!val.AllowEveryoneViewItems)
			{
				val.AllowEveryoneViewItems = true;
				updateRequired = true;
			}
			if (newListCreated)
			{
				ProvisioningHelper.SetVersioningOnList(val, versioningOnImages, ref updateRequired);
				if (enableModerationOnImages != val.EnableModeration)
				{
					val.EnableModeration = enableModerationOnImages;
					updateRequired = true;
				}
				if (val.ForceCheckout != requireCheckoutOnImages)
				{
					val.ForceCheckout = requireCheckoutOnImages;
					updateRequired = true;
				}
				if (SPUtility.ContextCompatibilityLevel >= 15)
				{
					ProvisioningHelper.SetListAsSiteAssetsLibrary(val, ref updateRequired);
				}
			}
			if (updateRequired)
			{
				val.Update();
			}
			ProvisioningHelper.AddSchedulingFieldsToAssetLibrary(ref val, rootWeb);
			if (newListCreated)
			{
				if (enableSchedulingOnImages)
				{
					ScheduledItem.RegisterSchedulingEventOnList(val);
				}
				else
				{
					ScheduledItem.UpdateHiddenStateOfDateFields(val, hiddenValue: true);
				}
			}
			bool flag = false;
			SPView defaultView = val.DefaultView;
			if (defaultView != null)
			{
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				flag = SetDefaultPagingLimits(defaultView);
				flag |= ProvisioningHelper.AddFieldToView(val, SPBuiltInFieldId.CheckoutUser, viewFields);
				flag |= ProvisioningHelper.AddFieldToView(val, SPBuiltInFieldId.ThumbnailOnForm, viewFields);
				flag |= ProvisioningHelper.AddFieldToView(val, SPBuiltInFieldId.ImageWidth, viewFields);
				flag |= ProvisioningHelper.AddFieldToView(val, SPBuiltInFieldId.ImageHeight, viewFields);
				flag |= ProvisioningHelper.RemoveFieldOnView(val, SPBuiltInFieldId.ImageSize, viewFields);
				if (enableSchedulingOnImages)
				{
					flag |= ProvisioningHelper.AddFieldToView(val, FieldId.StartDate, viewFields);
					flag |= ProvisioningHelper.AddFieldToView(val, FieldId.ExpiryDate, viewFields);
				}
				if (flag)
				{
					defaultView.Update();
				}
			}
			else
			{
				ULS.SendTraceTag(1681404263u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Images doc lib doesn't have a view - skipped adding fields to view");
			}
			if (newListCreated)
			{
				if (enableApprovalWorkflowOnImages)
				{
					ProvisioningHelper.AssociateApprovalWorkflow(rootWeb.Lists, val, approvalTaskList, "__PublishingSiteImagesApprovalWorkflowId");
				}
				else
				{
					ProvisioningHelper.DisableApprovalWorkflowOnSubmit(rootWeb, val, "__PublishingSiteImagesApprovalWorkflowId");
					ULS.SendTraceTag(947288627u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped associating the approval workflow with list '{0}' because the feature parameters indicated it should not be associated.", text);
				}
			}
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				ProvisioningHelper.MarkPublishingFieldsExplicitInAssetLibraryDefaultView(val);
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
			if (publishingWeb.SiteCollectionImagesListId != val.ID)
			{
				publishingWeb.SiteCollectionImagesListId = val.ID;
				publishingWeb.Update();
			}
			ULS.SendTraceTag(876115318u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' library created", text);
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235957u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateImagesDocumentLibrary failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", text), ex);
		}
	}

	private SPList CreateLROList()
	{
		string text = "Long Running Operation Status";
		SPList val = null;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			val = ProvisioningHelper.AddList(lists, "Long Running Operation Status", text, "", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			val.Hidden = true;
			val.ForceCheckout = false;
			val.EnableVersioning = false;
			val.EnableFolderCreation = false;
			val.AllowDeletion = false;
			val.EnableDeployWithDependentList = false;
			val.Update();
			ProvisioningHelper.DisableCrawlOnList(val);
			if (newListCreated)
			{
				val.Fields.Add("Url to Navigate To", (SPFieldType)2, false);
				val.Fields.Add("Operations Performed", (SPFieldType)1, false);
				val.Fields.Add("Url to Retry", (SPFieldType)2, false);
				val.Fields.Add("Status Description", (SPFieldType)3, false);
				val.Fields.Add("Status", (SPFieldType)2, false);
				val.Fields.Add("Time Last Updated", (SPFieldType)4, false);
				val.Fields.Add("Time Started", (SPFieldType)4, false);
				val.Fields.Add("Total number of Operations", (SPFieldType)1, false);
				val.Fields.Add("User Name", (SPFieldType)2, false);
				val.Fields.Add("Wait Message", (SPFieldType)3, false);
				val.Fields.Add("Errors Encountered", (SPFieldType)3, false);
				val.Fields.Add("Sucesses Encountered", (SPFieldType)3, false);
				val.Fields.Add("User Can Cancel", (SPFieldType)8, false);
				val.Fields.Add("User Requested Cancel", (SPFieldType)8, false);
				val.Fields.Add("Redirect When Finished", (SPFieldType)8, false);
				val.Fields.Add("Gears Image", (SPFieldType)2, false);
				val.Fields.Add("Previous JobId", (SPFieldType)14, false);
				val.Fields.Add("Original JobId", (SPFieldType)14, false);
				val.Fields.Add("Retry Information", (SPFieldType)3, false);
				val.Fields.Add("Type Of Job", (SPFieldType)2, false);
			}
			ULS.SendTraceTag(862662965u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", text);
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235959u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateLROList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningList", text), ex);
		}
	}

	private SPList CreateQuickDeployItemsList()
	{
		string text = Resources.GetString(ResourceFileType.Templates, "ListNameRootQuickDeployItems");
		SPList val = null;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			val = ProvisioningHelper.AddList(lists, "Quick Deploy Items", "$Resources:cmscore,ListNameRootQuickDeployItems;", string.Empty, WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			val.Hidden = true;
			val.ForceCheckout = false;
			val.EnableVersioning = false;
			val.EnableDeployWithDependentList = false;
			val.AllowDeletion = false;
			val.Update();
			ProvisioningHelper.DisableCrawlOnList(val);
			bool isRequired = true;
			ProvisioningHelper.AddFieldToList(val, "JobId", (SPFieldType)14, isRequired);
			ProvisioningHelper.AddFieldToList(val, "ItemUrl", (SPFieldType)11, isRequired);
			ProvisioningHelper.AddFieldToList(val, "ItemType", (SPFieldType)1, isRequired);
			SPField val2 = val.Fields["JobId"];
			val2.Indexed = true;
			val2.Update();
			ULS.SendTraceTag(862073953u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", text);
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946235960u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateQuickDeployItemsList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningList", text), ex);
		}
	}

	private void CreateReportsList()
	{
		//IL_01b6: Expected O, but got Unknown
		ULS.SendTraceTag(909259895u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Begin RootProvisioner.CreateReportsList");
		try
		{
			bool newListCreated = false;
			SPList val = ProvisioningHelper.AddList(rootWeb.Lists, "Reports List", "$Resources:cmscore,SmtReportsListName;", "$Resources:cmscore,SmtReportsListDescription;", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			if (newListCreated)
			{
				val.Hidden = false;
				val.ForceCheckout = false;
				val.EnableVersioning = false;
				val.EnableFolderCreation = false;
				val.AllowDeletion = false;
				val.EnableAttachments = false;
				SPFieldCollection fields = val.Fields;
				SPField val2 = val.Fields[SPBuiltInFieldId.Title];
				if (val2 == null)
				{
					throw new InvalidOperationException(Resources.GetString("ErrorAccessingFieldAfterListCreation"));
				}
				val2.Title = ReportsListQueryDisplayName;
				val2.Update();
				fields.AddFieldAsXml(GetCreateFieldXml("{8C4CFE39-587C-45b0-9754-71810A01C5E2}", "Text", "$Resources:cmscore,ReportsListTitleResourceId", string.Empty, required: false), false, (SPAddFieldOptions)0);
				fields.AddFieldAsXml(GetCreateFieldXml("{9A0A9832-8BF1-4de4-A809-C97BD256FBE7}", "Text", "$Resources:cmscore,ReportsListTitleResourceId", string.Empty, required: false), false, (SPAddFieldOptions)0);
				fields.AddFieldAsXml(GetCreateFieldXml("{33254558-5F60-43a1-8C30-F02BEE20D03A}", "Text", "$Resources:cmscore,SmtListType", "$Resources:cmscore,SmtReportsListTypeDesc", required: false), false, (SPAddFieldOptions)0);
				fields.AddFieldAsXml(GetCreateFieldXml("{0500C41A-0F80-4b01-9892-7C085EB461AB}", "Text", "$Resources:cmscore,SmtCamlQuery", "$Resources:cmscore,SmtReportsQueryDesc", required: true), true, (SPAddFieldOptions)0);
				fields.AddFieldAsXml(SPFieldTargetTo.GetCreateFieldAsXml(), true, (SPAddFieldOptions)0);
				fields.AddFieldAsXml(GetCreateDescriptionFieldXml(), true, (SPAddFieldOptions)0);
				val.Update();
				ProvisioningHelper.DisableCrawlOnList(val);
				AreaProvisioner.AddOOTBQueries(val);
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
				publishingWeb.SiteCollectionReportsListId = val.ID;
				publishingWeb.Update();
				ULS.SendTraceTag(879847286u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", ReportsListName);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(946235961u, ULSCat.msoulscat_CMS_Provisioning, (Exception)(object)ex2, "CreateReportsList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningList", ReportsListName), (Exception)(object)ex2);
		}
	}

	private static string GetCreateDescriptionFieldXml()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("ID", FieldId.Description.ToString());
		xmlElement.SetAttribute("Type", "Text");
		xmlElement.SetAttribute("Name", "Description");
		xmlElement.SetAttribute("DisplayName", ReportsListQueryDescription);
		xmlElement.SetAttribute("Required", "FALSE");
		return xmlElement.OuterXml;
	}

	private static string GetCreateFieldXml(string fieldId, string type, string displayName, string description, bool required)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string value = (required ? "TRUE" : "FALSE");
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("ID", fieldId);
		xmlElement.SetAttribute("Type", type);
		xmlElement.SetAttribute("DisplayName", displayName);
		xmlElement.SetAttribute("Required", value);
		if (!string.IsNullOrEmpty(description))
		{
			xmlElement.SetAttribute("Description", description);
		}
		return xmlElement.OuterXml;
	}

	private SPList CreateRelationshipList()
	{
		//IL_017e: Expected O, but got Unknown
		SPList val = null;
		ULS.SendTraceTag(879847285u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Begin RootProvisioner.CreateRelationshipList");
		try
		{
			bool newListCreated = false;
			val = ProvisioningHelper.AddList(rootWeb.Lists, "Relationships List", "$Resources:cmscore,RelationshipsListName;", "$Resources:cmscore,RelationshipsListDescription;", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			if (newListCreated)
			{
				val.Hidden = true;
				val.ForceCheckout = false;
				val.EnableVersioning = false;
				val.EnableFolderCreation = false;
				val.AllowDeletion = false;
				SPFieldCollection fields = val.Fields;
				fields.Add("GroupGuid", (SPFieldType)14, true);
				SPField fieldToIndexedAndHiddenFromEditForm = fields["GroupGuid"];
				ProvisioningHelper.SetFieldToIndexedAndHiddenFromEditForm(fieldToIndexedAndHiddenFromEditForm);
				EnsureV5VariationsFields(fields);
				SPField fieldToIndexedAndHiddenFromEditForm2 = fields["Status"];
				ProvisioningHelper.SetFieldToIndexedAndHiddenFromEditForm(fieldToIndexedAndHiddenFromEditForm2);
				SPField fieldToIndexedAndHiddenFromEditForm3 = fields["Label"];
				ProvisioningHelper.SetFieldToIndexedAndHiddenFromEditForm(fieldToIndexedAndHiddenFromEditForm3);
				fields.Add("ObjectID", (SPFieldType)11, false);
				fields.Add("ParentAreaID", (SPFieldType)11, false);
				fields.Add("Deleted", (SPFieldType)8, false);
				fields.Add("LastPropagatedSourcePageVersion", (SPFieldType)2, false);
				SPField val2 = fields["LastPropagatedSourcePageVersion"];
				val2.ShowInEditForm = false;
				val2.Update();
				val.Update();
				ProvisioningHelper.DisableCrawlOnList(val);
				CreateVariationRootWebRelationshipListItem(val);
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(pubSite.RootWeb);
			publishingWeb.VariationRelationshipsListId = val.ID;
			ULS.SendTraceTag(909259897u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", RelationshipsListName);
			return val;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(946236001u, ULSCat.msoulscat_CMS_Provisioning, (Exception)(object)ex2, "CreateRelationshipList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningList", RelationshipsListName), (Exception)(object)ex2);
		}
	}

	internal static bool EnsureV5VariationsFields(SPFieldCollection listFields)
	{
		CommonUtilities.ConfirmNotNull(listFields, "listFields");
		bool result = false;
		if (!listFields.ContainsField("Status"))
		{
			ULS.SendTraceTag(73992u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Creating the Status field for the relationships list");
			listFields.Add("Status", (SPFieldType)1, true);
			result = true;
		}
		if (!listFields.ContainsField("EntryType"))
		{
			ULS.SendTraceTag(73993u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Creating the Entry type field for the relationships list");
			listFields.Add("EntryType", (SPFieldType)1, false);
			result = true;
		}
		if (!listFields.ContainsField("Label"))
		{
			ULS.SendTraceTag(73994u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Creating the label id field for the relationships list");
			listFields.Add("Label", (SPFieldType)14, false);
			result = true;
		}
		return result;
	}

	private void CreateNotificationList()
	{
		string text = Resources.GetString(ResourceFileType.Templates, "SchedulingNotificationListDisplayName");
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			SPList val = ProvisioningHelper.AddList(lists, "Notification Pages", "$Resources:cmscore,SchedulingNotificationListDisplayName;", string.Empty, WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			val.Hidden = true;
			val.ForceCheckout = false;
			val.EnableDeployWithDependentList = false;
			val.EnableVersioning = false;
			val.EnableFolderCreation = false;
			val.AllowDeletion = false;
			ProvisioningHelper.DisableCrawlOnList(val);
			if (newListCreated)
			{
				SPFieldCollection fields = val.Fields;
				string text2 = string.Format(CultureInfo.InvariantCulture, string.Concat("<Field Type=\"URL\" DisplayName=\"{0}\" Name=\"{0}\" StaticName=\"{0}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" Required=\"FALSE\" ID=\"", FieldId.NotificationListUrl, "\" /> "), new object[1] { "PageURL" });
				string text3 = string.Format(CultureInfo.InvariantCulture, string.Concat("<Field Type=\"DateTime\" DisplayName=\"{0}\" Name=\"{0}\" StaticName=\"{0}\" SourceID=\"http://schemas.microsoft.com/sharepoint/v3\" Required=\"FALSE\" Indexed=\"TRUE\" ID=\"", FieldId.NotificationListDeliveryDate, "\" /> "), new object[1] { "DeliveryDate" });
				fields.AddFieldAsXml(text2);
				fields.AddFieldAsXml(text3);
				val.Update();
				ULS.SendTraceTag(892887404u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Notification list created.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946236002u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateNotifcationList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningList", text), ex);
		}
	}

	private SPList CreateVariationLabelsList()
	{
		//IL_0308: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		ULS.SendTraceTag(879847287u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Begin RootProvisioner.CreateVariationLabelsList");
		SPList val = null;
		string variationLabelsListName = VariationLabelsListName;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			val = ProvisioningHelper.AddList(lists, "Variation Labels", "$Resources:cmscore,VariationLabelsListName;", "$Resources:cmscore,VariationLabelsListDescription;", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			ULS.SendTraceTag(879847288u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RootProvisioner.CreateVariationLabelsList created List");
			val.Hidden = true;
			val.ForceCheckout = false;
			val.EnableVersioning = false;
			val.EnableFolderCreation = false;
			val.EnableDeployWithDependentList = false;
			val.AllowDeletion = false;
			val.Update();
			ProvisioningHelper.DisableCrawlOnList(val);
			ULS.SendTraceTag(879847289u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "RootProvisioner.CreateVariationLabelsList List updated with basic properties.");
			if (newListCreated)
			{
				bool isRequired = true;
				SPField val2 = val.Fields[SPBuiltInFieldId.Title];
				if (val2 == null)
				{
					throw new InvalidOperationException(Resources.GetString("ErrorAccessingFieldAfterListCreation"));
				}
				val2.Title = "Label";
				val2.Update();
				SPFieldText val3 = (SPFieldText)ProvisioningHelper.AddFieldToList(val, "Flag Control Display Name", (SPFieldType)2, isRequired);
				val3.MaxLength = 64;
				((SPField)val3).Update();
				SPFieldText val4 = (SPFieldText)ProvisioningHelper.AddFieldToList(val, "Language", (SPFieldType)2, isRequired);
				val4.MaxLength = 5;
				((SPField)val4).Update();
				SPFieldText val5 = (SPFieldText)ProvisioningHelper.AddFieldToList(val, "Locale", (SPFieldType)2, isRequired);
				val5.MaxLength = 5;
				((SPField)val5).Update();
				ProvisioningHelper.AddFieldToList(val, "Is Source", (SPFieldType)8, isRequired);
				SPFieldText val6 = (SPFieldText)ProvisioningHelper.AddFieldToList(val, "Description", (SPFieldType)2, isRequired);
				val6.MaxLength = 255;
				((SPField)val6).Update();
				SPFieldChoice val7 = (SPFieldChoice)ProvisioningHelper.AddFieldToList(val, "Hierarchy Creation Mode", (SPFieldType)6, isRequired);
				((SPFieldMultiChoice)val7).Choices.Clear();
				((SPFieldMultiChoice)val7).Choices.Add("Publishing Sites and All Pages");
				((SPFieldMultiChoice)val7).Choices.Add("Publishing Sites Only");
				((SPFieldMultiChoice)val7).Choices.Add("Root Sites Only");
				val7.EditFormat = (SPChoiceFormatType)0;
				((SPField)val7).Update();
				ProvisioningHelper.AddFieldToList(val, "Hierarchy Is Created", (SPFieldType)8, isRequired);
				ProvisioningHelper.AddFieldToList(val, "Top Web URL", (SPFieldType)11, isRequired);
				UpgradeVariationLabelsList(val);
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(pubSite.RootWeb);
			publishingWeb.VariationLabelsListId = val.ID;
			ULS.SendTraceTag(862662967u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", variationLabelsListName);
			return val;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(946236003u, ULSCat.msoulscat_CMS_Provisioning, (Exception)(object)ex2, "CreateVariationLabelsList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", variationLabelsListName), (Exception)(object)ex2);
		}
	}

	internal static bool UpgradeVariationLabelsList(SPList varLabelList)
	{
		if (varLabelList == null)
		{
			return false;
		}
		SPField val = ProvisioningHelper.AddFieldToList(varLabelList, "NotificationMode", (SPFieldType)8, isRequired: true);
		if (val != null)
		{
			val.DefaultValue = "1";
			val.Update();
			return true;
		}
		return false;
	}

	private void CreateReusableTextList()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		string reusableTextListName = ReusableTextListName;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			bool updateRequired = false;
			SPList val = ProvisioningHelper.AddList(lists, ReusableTextListUrlName, "$Resources:cmscore,ReusableTextListName;", "$Resources:cmscore,ReusableTextListDescription;", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				updateRequired = true;
			}
			if (newListCreated)
			{
				ProvisioningHelper.SetVersioningOnList(val, versioningOnReusableContent, ref updateRequired);
				if (val.EnableModeration != enableModerationOnReusableContent)
				{
					val.EnableModeration = enableModerationOnReusableContent;
					updateRequired = true;
				}
			}
			ProvisioningHelper.EnableMultipleContentTypesOnList(val, ref updateRequired);
			if (val.EnableAttachments)
			{
				val.EnableAttachments = false;
				updateRequired = true;
			}
			ProvisioningHelper.EnableFolderCreationOnList(val, ref updateRequired);
			if (updateRequired)
			{
				val.Update();
			}
			ProvisioningHelper.DisableCrawlOnList(val);
			SPContentType contentType = CommonUtilities.GetContentType(rootWeb, ContentTypeId.ReusableText);
			SPContentType contentType2 = CommonUtilities.GetContentType(rootWeb, ContentTypeId.ReusableHtml);
			SPContentType contentType3 = CommonUtilities.GetContentType(rootWeb, SPBuiltInContentTypeId.Folder);
			if (newListCreated)
			{
				ProvisioningHelper.ReplaceAllContentTypesOnList(val, contentType2);
			}
			else
			{
				ProvisioningHelper.AddContentTypeToList(val, contentType2);
			}
			ProvisioningHelper.AddContentTypeToList(val, contentType);
			ProvisioningHelper.AddContentTypeToList(val, contentType3);
			CreateReusableContentExamples(val);
			SPField val2 = val.Fields[SPBuiltInFieldId.DocIcon];
			SPField val3 = val.Fields[SPBuiltInFieldId.Title];
			SPField val4 = val.Fields[SPBuiltInFieldId.LinkTitle];
			SPField val5 = val.Fields[SPBuiltInFieldId.Comments];
			SPField fieldByInternalName = val.Fields.GetFieldByInternalName("ContentCategory");
			SPField fieldByInternalName2 = val.Fields.GetFieldByInternalName("AutomaticUpdate");
			SPField fieldByInternalName3 = val.Fields.GetFieldByInternalName("ShowInRibbon");
			SPField fieldByInternalName4 = val.Fields.GetFieldByInternalName("ReusableText");
			SPField fieldByInternalName5 = val.Fields.GetFieldByInternalName("ReusableHtml");
			string text = "<GroupBy Collapse=\"FALSE\"><FieldRef Name=\"" + fieldByInternalName.InternalName + "\" /></GroupBy><OrderBy><FieldRef Name=\"" + val3.InternalName + "\" /></OrderBy>";
			bool flag = true;
			if (newListCreated)
			{
				SPView defaultView = val.DefaultView;
				defaultView.Query = text;
				defaultView.ViewFields.DeleteAll();
				defaultView.ViewFields.Add(val2.InternalName);
				defaultView.ViewFields.Add(val4.InternalName);
				defaultView.ViewFields.Add(fieldByInternalName.InternalName);
				defaultView.ViewFields.Add(fieldByInternalName3.InternalName);
				defaultView.ViewFields.Add(fieldByInternalName2.InternalName);
				defaultView.ViewFields.Add(val5.InternalName);
				defaultView.Update();
			}
			SPView val6 = null;
			try
			{
				val6 = val.Views[ReusableTextContentPreviewViewName];
			}
			catch (ArgumentException)
			{
				val6 = null;
			}
			if (val6 == null)
			{
				StringCollection stringCollection = new StringCollection();
				stringCollection.Add(val2.InternalName);
				stringCollection.Add(val4.InternalName);
				stringCollection.Add(fieldByInternalName3.InternalName);
				stringCollection.Add(fieldByInternalName2.InternalName);
				stringCollection.Add(val5.InternalName);
				stringCollection.Add(fieldByInternalName4.InternalName);
				stringCollection.Add(fieldByInternalName5.InternalName);
				string reusableListViewNameResourceToken = ProvisioningHelper.GetReusableListViewNameResourceToken("ReusableTextContentPreviewViewName");
				val.Views.Add(reusableListViewNameResourceToken, stringCollection, text, 200u, flag, true);
			}
			SPView val7 = null;
			try
			{
				val7 = val.Views[ReusableTextAutomaticUpdateEnabledViewName];
			}
			catch (ArgumentException)
			{
				val7 = null;
			}
			if (val7 == null)
			{
				StringCollection stringCollection2 = new StringCollection();
				stringCollection2.Add(val2.InternalName);
				stringCollection2.Add(val4.InternalName);
				stringCollection2.Add(fieldByInternalName3.InternalName);
				stringCollection2.Add(fieldByInternalName2.InternalName);
				stringCollection2.Add(val5.InternalName);
				stringCollection2.Add(fieldByInternalName4.InternalName);
				stringCollection2.Add(fieldByInternalName5.InternalName);
				string text2 = text + "<Where><Eq><FieldRef Name=\"" + fieldByInternalName2.InternalName + "\" /><Value Type=\"Boolean\">1</Value></Eq></Where>";
				string reusableListViewNameResourceToken2 = ProvisioningHelper.GetReusableListViewNameResourceToken("ReusableTextAutomaticUpdateEnabledViewName");
				val.Views.Add(reusableListViewNameResourceToken2, stringCollection2, text2, 200u, flag, false);
			}
			SPView val8 = null;
			try
			{
				val8 = val.Views[ReusableTextAutomaticUpdateDisabledViewName];
			}
			catch (ArgumentException)
			{
				val8 = null;
			}
			if (val8 == null)
			{
				StringCollection stringCollection3 = new StringCollection();
				stringCollection3.Add(val2.InternalName);
				stringCollection3.Add(val4.InternalName);
				stringCollection3.Add(fieldByInternalName3.InternalName);
				stringCollection3.Add(fieldByInternalName2.InternalName);
				stringCollection3.Add(val5.InternalName);
				stringCollection3.Add(fieldByInternalName4.InternalName);
				stringCollection3.Add(fieldByInternalName5.InternalName);
				string text3 = text + "<Where><Eq><FieldRef Name=\"" + fieldByInternalName2.InternalName + "\" /><Value Type=\"Boolean\">0</Value></Eq></Where>";
				string reusableListViewNameResourceToken3 = ProvisioningHelper.GetReusableListViewNameResourceToken("ReusableTextAutomaticUpdateDisabledViewName");
				val.Views.Add(reusableListViewNameResourceToken3, stringCollection3, text3, 200u, flag, false);
			}
			BlockDeletionOfInUseItemsEventReceiver.RegisterIfNeeded(val);
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
			if (publishingWeb.SiteCollectionReusableContentListId != val.ID)
			{
				publishingWeb.SiteCollectionReusableContentListId = val.ID;
				publishingWeb.Update();
			}
			ULS.SendTraceTag(879847290u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", reusableTextListName);
		}
		catch (Exception ex4)
		{
			ULS.SendExceptionTag(946236004u, ULSCat.msoulscat_CMS_Provisioning, ex4, "CreateReusableTextList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", reusableTextListName), ex4);
		}
	}

	internal static void CreateReusableContentExamples(SPList list)
	{
		bool hasCopyrightExample = false;
		bool hasBylineExample = false;
		bool hasQuoteExample = false;
		string copyrightTitle = Resources.GetString("ReusableContentCopyrightExampleTitle");
		string bylineTitle = Resources.GetString("ReusableContentBylineExampleTitle");
		string quoteTitle = Resources.GetString("ReusableContentQuoteExampleTitle");
		ContentIterator ci = new ContentIterator();
		ci.ProcessListItems(list, delegate(SPListItem item)
		{
			string title = item.Title;
			if (title == copyrightTitle)
			{
				hasCopyrightExample = true;
			}
			else if (title == bylineTitle)
			{
				hasBylineExample = true;
			}
			else if (title == quoteTitle)
			{
				hasQuoteExample = true;
			}
			if (hasBylineExample && hasCopyrightExample && hasQuoteExample)
			{
				ci.Cancel = true;
			}
		}, (SPListItem item, Exception e) => true);
		if (!hasCopyrightExample)
		{
			CreateReusableExampleListItem(list, copyrightTitle, Resources.GetString("ReusableContentCopyrightExampleHtml"));
		}
		if (!hasBylineExample)
		{
			CreateReusableExampleListItem(list, bylineTitle, Resources.GetString("ReusableContentBylineExampleHtml"));
		}
		if (!hasQuoteExample)
		{
			CreateReusableExampleListItem(list, quoteTitle, Resources.GetString("ReusableContentQuoteExampleHtml"));
		}
		if (hasBylineExample || hasCopyrightExample || hasQuoteExample)
		{
			list.Update();
		}
	}

	private static void CreateReusableExampleListItem(SPList list, string title, string html)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPListItem val = list.AddItem();
		val[SPBuiltInFieldId.ContentTypeId] = ContentTypeId.ReusableHtml;
		val[SPBuiltInFieldId.Title] = title;
		((SPItem)val)["ShowInRibbon"] = true;
		((SPItem)val)["ReusableHtml"] = html;
		SPModerationInformation moderationInformation = val.ModerationInformation;
		if (moderationInformation != null)
		{
			moderationInformation.Status = (SPModerationStatusType)0;
		}
		((SPItem)val).Update();
	}

	internal SPList CreatePublishedLinksList()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		string publishedLinksListName = PublishedLinksListName;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			bool updateRequired = false;
			SPList val = ProvisioningHelper.AddList(lists, PublishedLinksListUrlName, "$Resources:cmscore,PublishedLinksListName;", "$Resources:cmscore,PublishingListDescriptionPublishedLinks;", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				updateRequired = true;
			}
			if (newListCreated)
			{
				ProvisioningHelper.SetVersioningOnList(val, ProvisioningHelper.VersioningSettings.Major, ref updateRequired);
				if (val.EnableModeration)
				{
					val.EnableModeration = false;
					updateRequired = true;
				}
			}
			ProvisioningHelper.EnableMultipleContentTypesOnList(val, ref updateRequired);
			if (val.EnableAttachments)
			{
				val.EnableAttachments = false;
				updateRequired = true;
			}
			ProvisioningHelper.EnableFolderCreationOnList(val, ref updateRequired);
			if (!val.Hidden)
			{
				val.Hidden = true;
				updateRequired = true;
			}
			if (updateRequired)
			{
				val.Update();
			}
			ProvisioningHelper.DisableCrawlOnList(val);
			SPContentType contentType = CommonUtilities.GetContentType(rootWeb, ContentTypeId.PublishedLink);
			SPContentType contentType2 = CommonUtilities.GetContentType(rootWeb, SPBuiltInContentTypeId.Folder);
			if (newListCreated)
			{
				ProvisioningHelper.ReplaceAllContentTypesOnList(val, contentType);
			}
			else
			{
				ProvisioningHelper.AddContentTypeToList(val, contentType);
			}
			ProvisioningHelper.AddContentTypeToList(val, contentType2);
			if (newListCreated)
			{
				SPField val2 = val.Fields[SPBuiltInFieldId.Title];
				SPField val3 = val.Fields[SPBuiltInFieldId.LinkTitle];
				SPField val4 = val.Fields[FieldId.PublishedLinksUrl];
				string query = "<OrderBy><FieldRef Name=\"" + val2.InternalName + "\" /></OrderBy>";
				SPView defaultView = val.DefaultView;
				defaultView.Query = query;
				defaultView.ViewFields.DeleteAll();
				defaultView.ViewFields.Add(val3.InternalName);
				defaultView.ViewFields.Add(val4.InternalName);
				defaultView.Update();
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
			if (publishingWeb.PublishedLinksListId != val.ID)
			{
				publishingWeb.PublishedLinksListId = val.ID;
				publishingWeb.Update();
			}
			ULS.SendTraceTag(2020568938u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", publishedLinksListName);
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2020569191u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreatePublishedLinksList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningLibrary", publishedLinksListName), ex);
		}
	}

	private SPList CreateCacheProfilesList()
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		string text = Resources.GetString(ResourceFileType.Templates, "ListNameRootCacheProfiles");
		SPList val = null;
		try
		{
			SPListCollection lists = rootWeb.Lists;
			bool newListCreated = false;
			bool updateRequired = false;
			val = ProvisioningHelper.AddList(lists, "Cache Profiles", "$Resources:cmscore,ListNameRootCacheProfiles;", "$Resources:cmscore,ListDescriptionRootCacheProfiles;", WssFeatureIds.CustomList, null, (SPListTemplateType)100, out newListCreated);
			if (!val.Hidden)
			{
				val.Hidden = true;
				updateRequired = true;
			}
			if (val.ForceCheckout)
			{
				val.ForceCheckout = false;
				updateRequired = true;
			}
			if (val.EnableVersioning)
			{
				val.EnableVersioning = false;
				updateRequired = true;
			}
			if (val.EnableDeployWithDependentList)
			{
				val.EnableDeployWithDependentList = false;
				updateRequired = true;
			}
			if (val.AllowDeletion)
			{
				val.AllowDeletion = false;
				updateRequired = true;
			}
			if (val.EnableFolderCreation)
			{
				val.EnableFolderCreation = false;
				updateRequired = true;
			}
			ProvisioningHelper.EnableAllowEveryoneViewItems(val);
			ProvisioningHelper.EnableMultipleContentTypesOnList(val, ref updateRequired);
			ProvisioningHelper.DisableCrawlOnList(val);
			SPContentType contentType = CommonUtilities.GetContentType(rootWeb, ContentTypeId.PageOutputCache);
			if (newListCreated)
			{
				ProvisioningHelper.ReplaceAllContentTypesOnList(val, contentType);
			}
			else
			{
				ProvisioningHelper.AddContentTypeToList(val, contentType);
			}
			if (updateRequired)
			{
				val.Update();
			}
			ULS.SendTraceTag(862073954u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Root '{0}' list created.", text);
			bool itemDisabledExists = false;
			bool itemPublicInternetExists = false;
			bool itemExtranetExists = false;
			bool itemIntranetExists = false;
			SPList val2 = val.Lists[val.ID];
			SPListItem publicProfile = null;
			ContentIterator ci = new ContentIterator();
			ci.ProcessListItems(val2, delegate(SPListItem item)
			{
				if (string.Compare((string)item[FieldId.Title], Resources.GetString("DisabledCacheProfileName"), StringComparison.OrdinalIgnoreCase) == 0)
				{
					itemDisabledExists = true;
				}
				else if (string.Compare((string)item[FieldId.Title], Resources.GetString("PublicCacheProfileName"), StringComparison.OrdinalIgnoreCase) == 0)
				{
					publicProfile = item;
					itemPublicInternetExists = true;
				}
				else if (string.Compare((string)item[FieldId.Title], Resources.GetString("ExtranetCacheProfileName"), StringComparison.OrdinalIgnoreCase) == 0)
				{
					itemExtranetExists = true;
				}
				else if (string.Compare((string)item[FieldId.Title], Resources.GetString("IntranetCacheProfileName"), StringComparison.OrdinalIgnoreCase) == 0)
				{
					itemIntranetExists = true;
				}
				if (itemDisabledExists && itemPublicInternetExists && itemExtranetExists && itemIntranetExists)
				{
					ci.Cancel = true;
				}
			}, (SPListItem item, Exception e) => true);
			if (!itemDisabledExists)
			{
				SPListItem val3 = val2.AddItem();
				val3[FieldId.Title] = Resources.GetString("DisabledCacheProfileName");
				val3[FieldId.CacheEnabled] = false;
				val3[FieldId.CacheCacheability] = HttpCacheability.Private.ToString();
				val3[FieldId.CacheDisplayDescription] = Resources.GetString("DisabledCacheProfileDescription");
				val3[FieldId.CacheAuthenticatedUse] = true;
				((SPItem)val3).Update();
			}
			if (!itemPublicInternetExists)
			{
				SPListItem val4 = val2.AddItem();
				val4[FieldId.Title] = Resources.GetString("PublicCacheProfileName");
				val4[FieldId.CacheDuration] = 180;
				val4[FieldId.CacheEnabled] = true;
				val4[FieldId.CacheCacheability] = HttpCacheability.ServerAndPrivate.ToString();
				val4[FieldId.CachePerformAclCheck] = false;
				val4[FieldId.CacheCheckForChanges] = false;
				val4[FieldId.CacheVaryByParam] = "";
				val4[FieldId.CacheVaryByCustom] = "Browser";
				val4[FieldId.CacheDisplayDescription] = Resources.GetString("PublicCacheProfileDescription");
				val4[FieldId.CacheAuthenticatedUse] = false;
				((SPItem)val4).Update();
			}
			else
			{
				ULS.SendTraceTag(913799790u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Updating public internet profile.");
				publicProfile[FieldId.CacheCacheability] = HttpCacheability.ServerAndPrivate.ToString();
				publicProfile[FieldId.CacheVaryByCustom] = "Browser";
				((SPItem)publicProfile).Update();
				ULS.SendTraceTag(913799791u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Updated public internet profile.");
			}
			if (!itemExtranetExists)
			{
				SPListItem val5 = val2.AddItem();
				val5[FieldId.Title] = Resources.GetString("ExtranetCacheProfileName");
				val5[FieldId.CacheDuration] = 180;
				val5[FieldId.CacheCacheability] = HttpCacheability.ServerAndPrivate.ToString();
				val5[FieldId.CacheEnabled] = true;
				val5[FieldId.CachePerformAclCheck] = true;
				val5[FieldId.CacheCheckForChanges] = false;
				val5[FieldId.CacheVaryByParam] = "";
				val5[FieldId.CacheVaryByCustom] = "Browser";
				val5[FieldId.CacheVaryByRights] = true;
				val5[FieldId.CacheDisplayDescription] = Resources.GetString("ExtranetCacheProfileDescription");
				val5[FieldId.CacheAuthenticatedUse] = true;
				((SPItem)val5).Update();
			}
			if (!itemIntranetExists)
			{
				SPListItem val6 = val2.AddItem();
				val6[FieldId.Title] = Resources.GetString("IntranetCacheProfileName");
				val6[FieldId.CacheDuration] = 180;
				val6[FieldId.CacheCacheability] = HttpCacheability.ServerAndPrivate.ToString();
				val6[FieldId.CacheEnabled] = true;
				val6[FieldId.CachePerformAclCheck] = true;
				val6[FieldId.CacheCheckForChanges] = true;
				val6[FieldId.CacheVaryByParam] = "";
				val6[FieldId.CacheVaryByCustom] = "Browser";
				val6[FieldId.CacheVaryByRights] = true;
				val6[FieldId.CacheDisplayDescription] = Resources.GetString("IntranetCacheProfileDescription");
				val6[FieldId.CacheAuthenticatedUse] = true;
				((SPItem)val6).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946236005u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateCacheProfilesList failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("ErrorProvisioningList", text), ex);
		}
		return val;
	}

	internal static SPListItem CreateVariationRootWebRelationshipListItem(SPList relationshipList)
	{
		ULS.SendTraceTag(879847472u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Begin RootProvisioner.CreateVariationRootWebRelationshipListItem");
		SPListItem result = RelationshipListUtility.AddRelationshipListEntry(relationshipList, RelationshipListUtility.VariationRootWebGroupGuid, RelationshipType.SPWeb);
		ULS.SendTraceTag(879847473u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "End RootProvisioner.CreateVariationRootWebRelationshipListItem");
		return result;
	}

	private void CreateConsoleXmlFiles()
	{
		try
		{
			ULS.SendTraceTag(909259898u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Begin CreateConsoleXmlFiles process");
			SPList layoutsDocumentLibrary = (SPList)(object)PageLayoutCollection.LayoutsDocumentLibrary;
			SPFolder rootFolder = layoutsDocumentLibrary.RootFolder;
			SPFolder subFolder = SPFolderHierarchy.GetSubFolder(rootFolder, "Editing Menu", fEnsure: false);
			ULS.SendTraceTag(913799792u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Begin Uploading Custom Console XML Files");
			ProvisioningHelper.AddOrReplaceFileInFolder(subFolder, "CustomEditingMenu.xml", "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n        <Console>\r\n        </Console>", allowReplace: false);
			ProvisioningHelper.AddOrReplaceFileInFolder(subFolder, "CustomQuickAccess.xml", "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n        <Console>\r\n        </Console>", allowReplace: false);
			ProvisioningHelper.AddOrReplaceFileInFolder(subFolder, "CustomSiteAction.xml", "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n        <Console>\r\n        </Console>", allowReplace: false);
			ProvisioningHelper.AddOrReplaceFileInFolder(subFolder, "RTE2ToolbarExtension.xml", "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n            <RTE2ToolbarExtensions>\r\n        </RTE2ToolbarExtensions>", allowReplace: false);
			ULS.SendTraceTag(862073957u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created console XML files successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(879847476u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Could not create console XML files successfully.");
			ULS.SendExceptionTag(946236006u, ULSCat.msoulscat_CMS_Provisioning, ex, "CreateConsoleXmlFiles failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetFormattedString("UnexpectedConsoleXmlProvisioningError"), ex);
		}
	}
}
