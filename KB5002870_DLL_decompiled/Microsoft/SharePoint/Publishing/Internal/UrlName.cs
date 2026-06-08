using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class UrlName
{
	internal const string XslStylesSheets = "XSL Style Sheets";

	internal const string CascadingStyleSheetsObsolete = "Cascading Style Sheets";

	internal const string Catalogs = "_catalogs";

	internal const string EditingMenu = "Editing Menu";

	internal const string PreviewImages = "Preview Images";

	internal const string WebParts = "wp";

	internal const string Forms = "Forms";

	internal const string CacheProfiles = "Cache Profiles";

	internal const string MasterPageGallery = "_catalogs/masterpage";

	internal const string EditingMenuFolder = "_catalogs/masterpage/Editing Menu";

	internal const string Documents = "Documents";

	internal const string Images = "PublishingImages";

	internal const string LROStatus = "Long Running Operation Status";

	internal const string Relationships = "Relationships List";

	internal const string Reports = "Reports List";

	internal const string SiteCollectionDocuments = "SiteCollectionDocuments";

	internal const string SiteCollectionImages = "SiteCollectionImages";

	internal const string Solutions = "_catalogs/solutions";

	internal const string VariationLabels = "Variation Labels";

	internal const string NotificationPages = "Notification Pages";

	internal const string QuickDeployItems = "Quick Deploy Items";

	internal const string StyleLibrary = "Style Library";

	internal const string WorkflowTasks = "WorkflowTasks";

	internal const string WorkflowTasksConflict = "WorkflowTasks {0}";

	internal const string WorkflowHistory = "WorkflowHistory";

	internal const string SpellingLibrary = "Spelling";

	internal const string ReusableContent = "ReusableContent";

	internal const string PublishedLinks = "PublishedLinks";

	internal const string DeviceChannels = "DeviceChannels";

	internal const string SiteElements = "Site Elements";

	internal const string BlogComments = "Lists/Comments";

	internal const string WebPartsGallery = "_catalogs/wp";

	internal const string DefaultPageLayoutPreviewImageUrl = "~sitecollection/_catalogs/masterpage/~language/Preview Images/DefaultPageLayout.png";

	internal const string DefaultMasterPagePreviewImageUrl = "~sitecollection/_catalogs/masterpage/~language/Preview Images/DefaultMasterPage.png";

	internal const string PageLayoutTemplateUrl = "_catalogs/masterpage/PageLayoutTemplate.aspx";

	internal const string CustomDictionary = "Custom Dictionary.txt";

	internal const string SearchCenterUrl = "search";

	private UrlName()
	{
	}

	internal static string GetDOZUrl(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return SPUtility.GetLocalizedString("$Resources:dlccore,DropOffZone_ListFolder;", (string)null, web.Language);
	}

	internal static string GetHoldsUrl(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return SPUrlUtility.CombineUrl(site.RootWeb.ServerRelativeUrl, SPUtility.GetLocalizedString("$Resources:dlccore,RootWebHoldListUrl;", (string)null, site.RootWeb.Language));
	}
}
