using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.DocumentManagement.DocSite;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SetupDocSiteFeatureReceiver : SPFeatureReceiver
{
	private const int DefaultObjectCacheSize = 100;

	private const int DefaultCBQTimeToLive = 3600;

	private const int DefaultCBQMultiplier = 3;

	private const string DocumentCenterDefaultCBQItemStyle = "WithDocIcon";

	private static SPQuickLaunchHeading[] QuickLaunchLinkIdsToRemove = (SPQuickLaunchHeading[])(object)new SPQuickLaunchHeading[3]
	{
		(SPQuickLaunchHeading)1005,
		(SPQuickLaunchHeading)1006,
		(SPQuickLaunchHeading)1007
	};

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Expected O, but got Unknown
		ULS.SendTraceTag(3539605u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "FeatureUsageEvent: Document Center Creation Began");
		SPWeb web = GetWeb(properties);
		SPSite site = web.Site;
		SPList list = EcmCommonUrls.GetList(web, EcmCommonUrls.Id.DocumentsLib);
		bool flag = false;
		if (!list.ContentTypesEnabled)
		{
			list.ContentTypesEnabled = true;
			flag = true;
		}
		if (!list.EnableVersioning)
		{
			list.EnableVersioning = true;
			list.EnableMinorVersions = true;
			flag = true;
		}
		if (!list.ForceCheckout)
		{
			list.ForceCheckout = true;
			flag = true;
		}
		if (flag)
		{
			list.Update();
			flag = false;
		}
		if (!ListContainsContentType(list, SPBuiltInContentTypeId.LinkToDocument))
		{
			list.ContentTypes.Add(web.AvailableContentTypes[SPBuiltInContentTypeId.LinkToDocument]);
		}
		if (web.Site.Features[DlcFeatureIds.DocSet] != null)
		{
			if (!ListContainsContentType(list, DlcContentTypeIds.DocumentSet))
			{
				list.ContentTypes.Add(web.AvailableContentTypes[DlcContentTypeIds.DocumentSet]);
			}
		}
		else
		{
			ULS.SendTraceTag(880440691u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Document Sets feature is not activated on this site collection.");
		}
		if (web.Features[DlcFeatureIds.MetadataNav] != null)
		{
			MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(list);
			if (!metadataNavigationSettings.ConfiguredHierarchies.Contains(MetadataNavigationItem.SpecialFieldIdFolder))
			{
				metadataNavigationSettings.AddConfiguredHierarchy(MetadataNavigationHierarchy.CreateFolderHierarchy());
			}
			Guid guid = new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}");
			if (!metadataNavigationSettings.ConfiguredKeyFilters.Contains(guid))
			{
				SPField val = null;
				try
				{
					val = list.Fields[guid];
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(963079524u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Metadata Keyword field (ID={0}) does not exist on this list {1}", "{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}", list.Title);
				}
				if (val != null)
				{
					metadataNavigationSettings.AddConfiguredKeyFilter(new MetadataNavigationKeyFilter(list.Fields[guid]));
				}
			}
			if (!metadataNavigationSettings.ConfiguredKeyFilters.Contains(SPBuiltInFieldId.Modified))
			{
				metadataNavigationSettings.AddConfiguredKeyFilter(new MetadataNavigationKeyFilter(list.Fields[SPBuiltInFieldId.Modified]));
			}
			MetadataNavigationSettings.SetMetadataNavigationSettings(list, metadataNavigationSettings);
		}
		else
		{
			ULS.SendTraceTag(880440692u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Metadata navigation feature is not activated on this web.");
		}
		if (site.Features[FeatureIds.PublishingResources] != null)
		{
			bool bAddRatings = site.Features[DlcFeatureIds.Ratings] != null;
			EnsureCBQWebParts(web, bAddRatings);
		}
		else
		{
			ULS.SendTraceTag(963079525u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Publishing resources feature is not activated on this site collection.");
		}
		CommonUtility.RemoveQuickLaunchHeadings(web, QuickLaunchLinkIdsToRemove);
		if (web.IsRootWeb)
		{
			SiteCacheSettingsWriter val2 = new SiteCacheSettingsWriter(site);
			val2.ObjectCacheSize = 100;
			val2.CbqFlushOnSiteChange = false;
			val2.CbqFlushOnTimeChange = true;
			val2.CbqTimeToLive = 3600;
			val2.CbqMultiplier = 3;
			val2.Update();
		}
		ULS.SendTraceTag(3539606u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "FeatureUsageEvent: Document Center Creation Ended");
	}

	private static bool ListContainsContentType(SPList list, SPContentTypeId contentTypeId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
		{
			SPContentType val = item;
			if (!((object)val.Id/*cast due to .constrained prefix*/).Equals((object)contentTypeId))
			{
				SPContentTypeId id = val.Id;
				if (!((SPContentTypeId)(ref id)).IsChildOf(contentTypeId))
				{
					continue;
				}
			}
			return true;
		}
		return false;
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	private static SPWeb GetWeb(SPFeatureReceiverProperties properties)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		object parent = properties.Feature.Parent;
		return (SPWeb)parent;
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	private static void EnsureCBQWebParts(SPWeb web, bool bAddRatings)
	{
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		SPList list = EcmCommonUrls.GetList(web, EcmCommonUrls.Id.DocumentsLib);
		if (list == null)
		{
			ULS.SendTraceTag(1647785585u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Missing default Documents list for web {0}.", web.Url);
			return;
		}
		string listGuid = list.ID.ToString("B");
		string text = "Right";
		ULS.SendTraceTag(963079526u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting content query web part for web={0} in zone={1}.", web.Url, text);
		SPLimitedWebPartManager limitedWebPartManager = web.GetLimitedWebPartManager("default.aspx", PersonalizationScope.Shared);
		bAddRatings = bAddRatings && web.Site.CompatibilityLevel == 14;
		if (bAddRatings)
		{
			ContentByQueryWebPart val = new ContentByQueryWebPart();
			((Part)(object)val).Title = "$Resources:dlccore,HighRatingDocs;";
			((Part)(object)val).Description = "$Resources:dlccore,HighRatingDocsDesc;";
			((Part)(object)val).ChromeType = PartChromeType.TitleAndBorder;
			((Part)(object)val).ChromeState = PartChromeState.Normal;
			val.WebUrl = web.ServerRelativeUrl;
			val.ListGuid = listGuid;
			val.ItemStyle = "WithDocIcon";
			val.BaseType = "1";
			val.ItemLimit = 10;
			val.SortBy = "AverageRating";
			val.SortByFieldType = "AverageRating";
			val.SortByDirection = (SortDirection)1;
			limitedWebPartManager.AddWebPart((WebPart)(object)val, text, 1);
			RatingsUtility.EnsureRatingsFieldsForList(list);
			ContentIterator.EnsureFieldIndexed(list, FieldId.AverageRatings);
		}
		text = "Left";
		ULS.SendTraceTag(1647669041u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting content query web part for web={0} in zone={1}.", web.Url, text);
		ContentByQueryWebPart val2 = new ContentByQueryWebPart();
		((Part)(object)val2).Title = "$Resources:dlccore,NewestDocuments;";
		((Part)(object)val2).Description = "$Resources:dlccore,NewestDocumentsDesc;";
		((Part)(object)val2).ChromeType = PartChromeType.TitleAndBorder;
		((Part)(object)val2).ChromeState = PartChromeState.Normal;
		val2.WebUrl = web.ServerRelativeUrl;
		val2.ListGuid = listGuid;
		val2.ItemStyle = "WithDocIcon";
		val2.BaseType = "1";
		val2.ItemLimit = 10;
		val2.SortBy = ContentByQueryWebPartConstants.createdColumnName;
		val2.SortByFieldType = "DateTime";
		val2.SortByDirection = (SortDirection)1;
		val2.UseCache = false;
		limitedWebPartManager.AddWebPart((WebPart)(object)val2, text, 2);
		if (!bAddRatings)
		{
			text = "Right";
			ULS.SendTraceTag(2479956u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Setting content query web part for web={0} in zone={1}.", web.Url, text);
		}
		ContentByQueryWebPart val3 = new ContentByQueryWebPart();
		((Part)(object)val3).Title = "$Resources:dlccore,DocsModifiedByMe;";
		((Part)(object)val3).Description = "$Resources:dlccore,DocsModifiedByMeDesc;";
		((Part)(object)val3).ChromeType = PartChromeType.TitleAndBorder;
		((Part)(object)val3).ChromeState = PartChromeState.Normal;
		val3.WebUrl = web.ServerRelativeUrl;
		val3.ListGuid = listGuid;
		val3.ItemStyle = "WithDocIcon";
		val3.BaseType = "1";
		val3.ItemLimit = 10;
		val3.FilterField1 = ContentByQueryWebPartConstants.editorColumnName;
		val3.FilterOperator1 = (FilterFieldQueryOperator)0;
		val3.FilterValue1 = "[ME]";
		val3.SortBy = ContentByQueryWebPartConstants.modifiedColumnName;
		val3.SortByFieldType = "DateTime";
		val3.SortByDirection = (SortDirection)1;
		limitedWebPartManager.AddWebPart((WebPart)(object)val3, text, 4);
		ContentIterator.EnsureFieldIndexed(list, SPBuiltInFieldId.Editor);
	}
}
