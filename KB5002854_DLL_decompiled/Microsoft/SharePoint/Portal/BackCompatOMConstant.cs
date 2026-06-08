using System;
using System.Data.SqlTypes;
using System.Globalization;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal;

internal static class BackCompatOMConstant
{
	internal static class FieldGuid
	{
		internal static readonly Guid ContentType = new Guid("{c042a256-787d-4a6f-8a8a-cf6ab767f12d}");
	}

	internal static class FeaturIdAsString
	{
		internal static readonly string WSSLinksList = new Guid("00BFEA71-2062-426C-90BF-714C59600103").ToString("D", CultureInfo.InvariantCulture);

		internal static readonly string WSSGenericList = new Guid("00BFEA71-DE22-43B2-A848-C05709900100").ToString("D", CultureInfo.InvariantCulture);
	}

	internal class WebTemplates
	{
		internal const string Cmspublishing = "CMSPUBLISHING";

		internal const string Spstoc = "SPSTOC";

		internal const string Spstopic = "SPSTOPIC";

		internal const string Spsnews = "SPSNEWS";

		internal const string Spscommu = "SPSCOMMU";
	}

	internal class ExceptionCode
	{
		internal const int DuplicateListName = -2130575342;

		internal const int DuplicateFileName = -2130575257;

		internal const int DuplicateWebName = -2130247143;

		internal const int DuplicateRoleGroupName = -2130575293;

		internal const int UserOrGroupNotFound = -2146232832;

		internal const int RemoveLastSystemRoleUser = -2130575288;

		internal const int FeatureAlreadyActivated = -2146233079;

		internal const int DuplicateNavNode = -2147467259;

		internal const int FileNotCheckedOut = -2147024738;

		internal const int UserDoesNotExist = -2130575276;

		internal const int NotInDocLib = -2146232832;

		internal const int AccessDenied = -2147024891;
	}

	internal static class SQMDataPointMask
	{
		internal const uint UpgradeSecurityOM_User = 1u;

		internal const uint UpgradeSecurityOM_Role = 2u;

		internal const uint UpgradeSecurityOM_Group = 4u;

		internal const uint UpgradeSecurityOM_Permission = 8u;

		internal const uint UpgradeSecurityOM_PermissionCollectionEnumerator = 16u;

		internal const uint UpgradeSecurityOM_PermissionCollection = 32u;

		internal const uint UpgradeSecurityOM_SecurityManager = 64u;

		internal const uint UpgradeSecurityOM_SiteAccessChecker = 128u;

		internal const uint UpgradeSecurityOM_AreaAccessChecker = 256u;

		internal const uint UpgradeSiteDataOM_AreaManager = 1u;

		internal const uint UpgradeSiteDataOM_Area = 2u;

		internal const uint UpgradeSiteDataOM_AreaCollectionEnumerator = 4u;

		internal const uint UpgradeSiteDataOM_AreaCollection = 8u;

		internal const uint UpgradeSiteDataOM_AreaListing = 16u;

		internal const uint UpgradeSiteDataOM_AreaListingCollectionEnumerator = 32u;

		internal const uint UpgradeSiteDataOM_AreaListingCollection = 64u;

		internal const uint UpgradeSiteDataOM_AreaGroup = 128u;

		internal const uint UpgradeSiteDataOM_AreaGroupCollectionEnumerator = 256u;

		internal const uint UpgradeSiteDataOM_AreaGroupCollection = 512u;

		internal const uint UpgradeWebControlsOM_TOCPart = 1u;

		internal const uint UpgradeWebControlsOM_CategoryDetail = 2u;

		internal const uint UpgradeWebControlsOM_ListingSummary = 4u;

		internal const uint UpgradeWebControlsOM_CategoryNavigationWebPart = 8u;

		internal const uint UpgradeWebControlsOM_BreadCrumbTrail = 16u;

		internal const uint UpgradeWebControlsOM_BaseAreaWebPart = 32u;

		internal const uint UpgradeWebControlsOM_AddQuickLinkToolBarButton = 64u;

		internal const uint UpgradeWebControlsOM_SubmitLinkToolBarButton = 128u;

		internal const uint UpgradeWebControlsOM_ManageContentToolBarButton = 256u;

		internal const uint UpgradeWebControlsOM_AddDocumentToolBarButton = 512u;

		internal const uint UpgradeWebControlsOM_CreateSubCatToolBarButton = 1024u;

		internal const uint UpgradeWebControlsOM_CatSettingsToolBarButton = 2048u;

		internal const uint UpgradeWebControlsOM_ManageSecurityToolBarButton = 4096u;

		internal const uint UpgradeWebControlsOM_EditCategoryToolBarButton = 8192u;

		internal const uint UpgradeWebControlsOM_ManageSitesToolBarButton = 16384u;

		internal const uint UpgradeWebControlsOM_EditViewToolBarButton = 32768u;
	}

	internal const string ArticleWithPictMasterFileName = "articleleft.aspx";

	internal const string RedirectPageMasterFileName = "redirectpagelayout.aspx";

	internal const string BlobListingFileName = "content listing ";

	internal const string AreaUrlRedirectListUrlName = "98d3057cd9024c27b2007643c1";

	internal const string AreaUrlRedirectListUrlNameAlt = "Upgrade Area Url Mapping";

	internal const string V2ServerRelativeUrl = "V2ServerRelativeUrl";

	internal const string V2ServerRelativeUrlLength = "V2ServerRelativeUrlLength";

	internal const string V3ServerRelativeUrl = "V3ServerRelativeUrl";

	internal const string ShouldRedirect = "ShouldRedirect";

	internal const string V3WebId = "V3WebId";

	internal const string SummaryTargetItemIDFieldID = "_TargetItemID";

	internal const string SummaryTypeFieldID = "SummaryType";

	internal const string SummaryGroupFieldID = "SummaryGroup";

	internal const string SummaryImageFieldID = "SummaryImage";

	internal const string SummaryIconFieldID = "SummaryIcon";

	internal const string SummaryAudienceFieldID = "Audience";

	internal const string SummaryUrlFieldID = "URL";

	internal const string SummaryDescriptionFieldID = "Comments";

	internal const string SummaryTitleFieldID = "SummaryTitle";

	internal const string ASPXFileExtension = ".aspx";

	internal const string ModerationStatus = "_ModerationStatus";

	internal const string ModerationStatusType = "ModStat";

	internal const string GUID = "GUID";

	internal const string Order = "Order";

	internal const string Bool1 = "Bool1";

	internal const string Bool2 = "Bool2";

	internal const string Bool3 = "Bool3";

	internal const string NVarChar1 = "NVarChar1";

	internal const string NVarChar2 = "NVarChar2";

	internal const string NVarChar3 = "NVarChar3";

	internal const string NVarChar4 = "NVarChar4";

	internal const string Int1 = "Int1";

	internal const string Int2 = "Int2";

	internal const string Int3 = "Int3";

	internal const string Datetime1 = "Datetime1";

	internal const string NText1 = "NText1";

	internal const string DefaultListingGroupTitleKey = "SPSDefaultListingGroupTitleKey";

	internal const string Author = "Author";

	internal const string Created = "Created";

	internal const string Modified = "Modified";

	internal const string DocIcon = "DocIcon";

	internal const string Edit = "Edit";

	internal const string URLwMenu = "URLwMenu";

	internal const string PredefinedAreaGuidKey = "SPSPredefinedAreaGuidKey_";

	internal const string BestBetGroupNameKey = "SPSBestBetGroupNameKey_";

	internal const int MaxFileNameLength = 119;

	internal const int MaxDuplicateFileNameResolutionRetries = 9998;

	internal const int MaxWebNameLength = 124;

	internal const int MaxDuplicateWebNameResolutionRetries = 9998;

	internal static readonly string SummaryLinkContentTypeName = StringResourceManager.GetString((LocStringId)7106);

	internal static string SummaryLinksListUrlName = "Summary Links";

	internal static readonly string SummaryLinksListDisplayName = StringResourceManager.GetString((LocStringId)7109);

	internal static readonly string SummaryUrlFieldDisplayName = StringResourceManager.GetString((LocStringId)7110);

	internal static readonly string SummaryTargetItemIDFieldDisplayName = StringResourceManager.GetString((LocStringId)7111);

	internal static readonly string SummaryTypeFieldDisplayName = StringResourceManager.GetString((LocStringId)7112);

	internal static readonly string SummaryGroupFieldDisplayName = StringResourceManager.GetString((LocStringId)7113);

	internal static readonly string SummaryImageFieldDisplayName = StringResourceManager.GetString((LocStringId)7114);

	internal static readonly string SummaryIconFieldDisplayName = StringResourceManager.GetString((LocStringId)7115);

	internal static readonly string SummaryAudienceFieldDisplayName = StringResourceManager.GetString((LocStringId)7116);

	internal static readonly string SummaryTitleFieldDisplayName = StringResourceManager.GetString((LocStringId)7117);

	internal static readonly DateTime MinDateTimeValue = new DateTime(1990, 1, 1);

	internal static readonly DateTime MaxDateTimeValue = SqlDateTime.MaxValue.Value;

	internal static string EmailProtocolPrefix = "mailto:";
}
