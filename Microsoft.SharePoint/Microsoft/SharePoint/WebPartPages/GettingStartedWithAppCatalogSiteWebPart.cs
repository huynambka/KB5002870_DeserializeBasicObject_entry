using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DF4 RID: 11764
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:GettingStartedWithAppCatalogSiteWebPart")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class GettingStartedWithAppCatalogSiteWebPart : TilesViewWebPart
	{
		// Token: 0x17009430 RID: 37936
		// (get) Token: 0x0601C85D RID: 116829 RVA: 0x009BE5DF File Offset: 0x009BC7DF
		protected override string ViewTitle
		{
			get
			{
				return SPUtility.GetLocalizedString("$Resources:core, Marketplace_GettingStartedWithAppCatalogSiteFeatureTitle", "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
		}

		// Token: 0x0601C85E RID: 116830 RVA: 0x009BE5FC File Offset: 0x009BC7FC
		protected override TileData[] GetTiles()
		{
			List<TileData> list = new List<TileData>();
			int num = 0;
			foreach (object obj in base.Web.Lists)
			{
				SPList splist = (SPList)obj;
				TileData tileData;
				if (splist.TemplateFeatureId == GuidConstants.CorporateCatalogFeatureID)
				{
					if (splist.BaseTemplate != (SPListTemplateType)330)
					{
						continue;
					}
					tileData = this.GetTileData(num, WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemTitle_CorporateCatalog"), WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemDescription_CorporateCatalog"), 1, splist.DefaultViewUrl, 0, 150);
				}
				else if (splist.TemplateFeatureId == GuidConstants.OfficeExtensionCatalogFeatureID)
				{
					tileData = this.GetTileData(num, WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemTitle_OfficeExtensionCatalog"), WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemDescription_OfficeExtensionCatalog"), 2, splist.DefaultViewUrl, 0, 150);
				}
				else
				{
					if (!(splist.TemplateFeatureId == GuidConstants.AppRequestsListFeatureID))
					{
						continue;
					}
					tileData = this.GetTileData(num, WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemTitle_AppRequests"), WebPartPageResource.GetString("CorpCuratedGallery_GettingStartedItemDescription_AppRequests"), 3, splist.DefaultViewUrl, 0, 0);
				}
				list.Add(tileData);
				num++;
			}
			return list.ToArray();
		}

		// Token: 0x17009431 RID: 37937
		// (get) Token: 0x0601C85F RID: 116831 RVA: 0x009BE73C File Offset: 0x009BC93C
		private string BackgroundImageUrl
		{
			get
			{
				if (this.backgroundImageUrl == null)
				{
					this.backgroundImageUrl = SPUrlUtility.CombineUrl(SPUtility.GetImagesRoot(base.Web.Site), "GettingStartedWithAppCatalogSite.png");
				}
				return this.backgroundImageUrl;
			}
		}

		// Token: 0x0601C860 RID: 116832 RVA: 0x009BE76C File Offset: 0x009BC96C
		private TileData GetTileData(int id, string title, string description, int tileOrder, string linkLocation, int backgroundImageClusterTop, int backgroundImageClusterLeft)
		{
			return new TileData
			{
				ID = id,
				TileOrder = tileOrder,
				Title = title,
				Description = description,
				LinkLocation = linkLocation,
				BackgroundImageLocation = this.BackgroundImageUrl,
				BackgroundImageClusterTop = backgroundImageClusterTop,
				BackgroundImageClusterLeft = backgroundImageClusterLeft,
				LaunchBehavior = TileLaunchBehavior.InPageNavigation
			};
		}

		// Token: 0x04017C60 RID: 97376
		private const string BackgroundImageFileName = "GettingStartedWithAppCatalogSite.png";

		// Token: 0x04017C61 RID: 97377
		private string backgroundImageUrl;
	}
}
