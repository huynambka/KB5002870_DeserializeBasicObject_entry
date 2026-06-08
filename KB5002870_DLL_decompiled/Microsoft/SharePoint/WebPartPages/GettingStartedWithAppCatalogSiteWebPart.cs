using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:GettingStartedWithAppCatalogSiteWebPart")]
public sealed class GettingStartedWithAppCatalogSiteWebPart : TilesViewWebPart
{
	private const string BackgroundImageFileName = "GettingStartedWithAppCatalogSite.png";

	private string backgroundImageUrl;

	protected override string ViewTitle => SPUtility.GetLocalizedString("$Resources:core, Marketplace_GettingStartedWithAppCatalogSiteFeatureTitle", "core", (uint)CultureInfo.CurrentUICulture.LCID);

	private string BackgroundImageUrl
	{
		get
		{
			if (backgroundImageUrl == null)
			{
				backgroundImageUrl = SPUrlUtility.CombineUrl(SPUtility.GetImagesRoot(base.Web.Site), "GettingStartedWithAppCatalogSite.png");
			}
			return backgroundImageUrl;
		}
	}

	protected override TileData[] GetTiles()
	{
		List<TileData> list = new List<TileData>();
		int num = 0;
		foreach (SPList list2 in base.Web.Lists)
		{
			TileData tileData = null;
			if (list2.TemplateFeatureId == GuidConstants.CorporateCatalogFeatureID)
			{
				if (list2.BaseTemplate != (SPListTemplateType)330)
				{
					continue;
				}
				tileData = GetTileData(num, WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemTitle_CorporateCatalog"), WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemDescription_CorporateCatalog"), 1, list2.DefaultViewUrl, 0, 150);
			}
			else if (list2.TemplateFeatureId == GuidConstants.OfficeExtensionCatalogFeatureID)
			{
				tileData = GetTileData(num, WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemTitle_OfficeExtensionCatalog"), WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemDescription_OfficeExtensionCatalog"), 2, list2.DefaultViewUrl, 0, 150);
			}
			else
			{
				if (!(list2.TemplateFeatureId == GuidConstants.AppRequestsListFeatureID))
				{
					continue;
				}
				tileData = GetTileData(num, WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemTitle_AppRequests"), WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemDescription_AppRequests"), 3, list2.DefaultViewUrl, 0, 0);
			}
			list.Add(tileData);
			num++;
		}
		return list.ToArray();
	}

	private TileData GetTileData(int id, string title, string description, int tileOrder, string linkLocation, int backgroundImageClusterTop, int backgroundImageClusterLeft)
	{
		TileData tileData = new TileData();
		tileData.ID = id;
		tileData.TileOrder = tileOrder;
		tileData.Title = title;
		tileData.Description = description;
		tileData.LinkLocation = linkLocation;
		tileData.BackgroundImageLocation = BackgroundImageUrl;
		tileData.BackgroundImageClusterTop = backgroundImageClusterTop;
		tileData.BackgroundImageClusterLeft = backgroundImageClusterLeft;
		tileData.LaunchBehavior = TileLaunchBehavior.InPageNavigation;
		return tileData;
	}
}
