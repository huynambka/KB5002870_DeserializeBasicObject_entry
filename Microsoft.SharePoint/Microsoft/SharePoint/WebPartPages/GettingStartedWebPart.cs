using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DF1 RID: 11761
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:GettingStartedWebPart")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class GettingStartedWebPart : TilesViewWebPart
	{
		// Token: 0x0601C841 RID: 116801 RVA: 0x009BE0B8 File Offset: 0x009BC2B8
		protected override TileData[] GetTiles()
		{
			string imageUrlWithRevision = SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "gettingstarted.png");
			SPWeb web = base.Web;
			SPBasePermissions effectiveBasePermissions = web.EffectiveBasePermissions;
			int num = 1;
			List<TileData> list = new List<TileData>();
			for (int i = 0; i < GettingStartedWebPart.defaultTiles.Length; i++)
			{
				GettingStartedWebPart.TileMetadata tileMetadata = GettingStartedWebPart.defaultTiles[i];
				if (GettingStartedWebPart.DoesUserHavePermissions(effectiveBasePermissions, tileMetadata.RequiredPermissions))
				{
					TileData tileData = tileMetadata.GetTileData(tileMetadata, web, imageUrlWithRevision, i, num);
					if (tileData != null)
					{
						list.Add(tileData);
						num++;
					}
				}
			}
			TileData[] array = new TileData[list.Count];
			list.CopyTo(array);
			return array;
		}

		// Token: 0x17009427 RID: 37927
		// (get) Token: 0x0601C842 RID: 116802 RVA: 0x009BE15F File Offset: 0x009BC35F
		protected override string JSLink
		{
			get
			{
				return base.JSLink;
			}
		}

		// Token: 0x17009428 RID: 37928
		// (get) Token: 0x0601C843 RID: 116803 RVA: 0x009BE167 File Offset: 0x009BC367
		protected override string CustomContextInfoJson
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17009429 RID: 37929
		// (get) Token: 0x0601C844 RID: 116804 RVA: 0x009BE16E File Offset: 0x009BC36E
		protected override string ViewTitle
		{
			get
			{
				return SPUtility.GetLocalizedString("$Resources:core,GettingStartedWebPartTitle;", "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
		}

		// Token: 0x1700942A RID: 37930
		// (get) Token: 0x0601C845 RID: 116805 RVA: 0x009BE189 File Offset: 0x009BC389
		protected override string ViewName
		{
			get
			{
				return base.ViewName;
			}
		}

		// Token: 0x0601C846 RID: 116806 RVA: 0x009BE194 File Offset: 0x009BC394
		private static TileData GetRegularTileData(GettingStartedWebPart.TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
		{
			return GettingStartedWebPart.GetRegularTileData(tileMetadata, web, imageLocation, resourceIndex, id, "$Resources:core, GS_Item" + (resourceIndex + 1) + "_Title;", "$Resources:core, GS_Item" + (resourceIndex + 1) + "_Description;");
		}

		// Token: 0x0601C847 RID: 116807 RVA: 0x009BE1DC File Offset: 0x009BC3DC
		private static TileData GetRegularTileData(GettingStartedWebPart.TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id, string titleResourceId, string descriptionResourceId)
		{
			return new TileData
			{
				ID = id,
				Title = SPUtility.GetLocalizedString(titleResourceId, null, (uint)CultureInfo.CurrentUICulture.LCID),
				Description = SPUtility.GetLocalizedString(descriptionResourceId, null, (uint)CultureInfo.CurrentUICulture.LCID),
				BackgroundImageLocation = imageLocation,
				LinkLocation = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(web)), tileMetadata.Link),
				LaunchBehavior = tileMetadata.Behavior,
				TileOrder = tileMetadata.TileOrder,
				BackgroundImageClusterLeft = ClusteredImageDimensions.GettingStarted.X[resourceIndex],
				BackgroundImageClusterTop = ClusteredImageDimensions.GettingStarted.Y[resourceIndex]
			};
		}

		// Token: 0x0601C848 RID: 116808 RVA: 0x009BE288 File Offset: 0x009BC488
		private static TileData GetSharingTileData(GettingStartedWebPart.TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
		{
			TileData tileData = null;
			if (SPAccessRequestsUtility.CanUserShareWeb(web))
			{
				tileData = GettingStartedWebPart.GetRegularTileData(tileMetadata, web, imageLocation, resourceIndex, id);
			}
			return tileData;
		}

		// Token: 0x0601C849 RID: 116809 RVA: 0x009BE2AC File Offset: 0x009BC4AC
		private static TileData GetSiteMailboxTileData(GettingStartedWebPart.TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
		{
			imageLocation = SPUtility.ContextImagesRoot + "sitemailboxgs.png";
			string text = "/TeamMailbox/mailbox.aspx?install=1";
			return new TileData
			{
				ID = id,
				Title = SPUtility.GetLocalizedString("$Resources:spscore, GS_SiteMailbox_Title;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID),
				Description = SPUtility.GetLocalizedString("$Resources:spscore, GS_SiteMailbox_Description;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID),
				LinkLocation = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(web)), text),
				LaunchBehavior = TileLaunchBehavior.InPageNavigation,
				BackgroundImageLocation = imageLocation,
				TileOrder = id,
				BackgroundImageClusterLeft = 0,
				BackgroundImageClusterTop = 0,
				VisibilityFeatureID = new Guid("3A11D8EF-641E-4C79-B4D9-BE3B17F9607C")
			};
		}

		// Token: 0x0601C84A RID: 116810 RVA: 0x009BE370 File Offset: 0x009BC570
		private static TileData GetProjectFunctionalityTileData(GettingStartedWebPart.TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
		{
			SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[new Guid("E2F2BB18-891D-4812-97DF-C265AFDBA297")];
			if (spfeatureDefinition == null || spfeatureDefinition.Scope != SPFeatureScope.Web)
			{
				return null;
			}
			return GettingStartedWebPart.GetRegularTileData(tileMetadata, web, imageLocation, resourceIndex, id);
		}

		// Token: 0x0601C84B RID: 116811 RVA: 0x009BE3B6 File Offset: 0x009BC5B6
		private static bool DoesUserHavePermissions(SPBasePermissions webEffectivePermissions, SPBasePermissions requiredPermissions)
		{
			return requiredPermissions == SPBasePermissions.EmptyMask || (requiredPermissions & webEffectivePermissions) == requiredPermissions;
		}

		// Token: 0x04017C5A RID: 97370
		private static readonly GettingStartedWebPart.TileMetadata[] defaultTiles = new GettingStartedWebPart.TileMetadata[]
		{
			new GettingStartedWebPart.TileMetadata
			{
				TileOrder = 1,
				Link = "/aclinv.aspx?forSharing=1",
				Behavior = TileLaunchBehavior.Dialog,
				RequiredPermissions = SPBasePermissions.EmptyMask,
				GetTileData = new GettingStartedWebPart.GetTileDataDelegate(GettingStartedWebPart.GetSharingTileData)
			},
			new GettingStartedWebPart.TileMetadata
			{
				TileOrder = 2,
				Link = "/installprojapp.aspx",
				Behavior = TileLaunchBehavior.Dialog,
				RequiredPermissions = SPBasePermissions.ManageWeb,
				GetTileData = new GettingStartedWebPart.GetTileDataDelegate(GettingStartedWebPart.GetProjectFunctionalityTileData)
			},
			new GettingStartedWebPart.TileMetadata
			{
				TileOrder = 3,
				Link = "/addanapp.aspx?Source=~source",
				Behavior = TileLaunchBehavior.InPageNavigation,
				RequiredPermissions = SPBasePermissions.ManageLists,
				GetTileData = new GettingStartedWebPart.GetTileDataDelegate(GettingStartedWebPart.GetRegularTileData)
			},
			new GettingStartedWebPart.TileMetadata
			{
				TileOrder = 4,
				Link = "/designgallery.aspx?Source=~source",
				Behavior = TileLaunchBehavior.InPageNavigation,
				RequiredPermissions = (SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.ApplyThemeAndBorder | SPBasePermissions.ApplyStyleSheets),
				GetTileData = new GettingStartedWebPart.GetTileDataDelegate(GettingStartedWebPart.GetRegularTileData)
			},
			new GettingStartedWebPart.TileMetadata
			{
				TileOrder = 5,
				Link = "/prjsetng.aspx?Source=~source",
				Behavior = TileLaunchBehavior.InPageNavigation,
				RequiredPermissions = SPBasePermissions.ManageWeb,
				GetTileData = new GettingStartedWebPart.GetTileDataDelegate(GettingStartedWebPart.GetRegularTileData)
			},
			new GettingStartedWebPart.TileMetadata
			{
				TileOrder = 6,
				Link = "",
				Behavior = TileLaunchBehavior.InPageNavigation,
				RequiredPermissions = SPBasePermissions.ManageWeb,
				GetTileData = new GettingStartedWebPart.GetTileDataDelegate(GettingStartedWebPart.GetSiteMailboxTileData)
			}
		};

		// Token: 0x02002DF2 RID: 11762
		// (Invoke) Token: 0x0601C84F RID: 116815
		private delegate TileData GetTileDataDelegate(GettingStartedWebPart.TileMetadata tileMetadata, SPWeb web, string tileImageLocation, int resourceIndex, int id);

		// Token: 0x02002DF3 RID: 11763
		private class TileMetadata
		{
			// Token: 0x1700942B RID: 37931
			// (get) Token: 0x0601C852 RID: 116818 RVA: 0x009BE582 File Offset: 0x009BC782
			// (set) Token: 0x0601C853 RID: 116819 RVA: 0x009BE58A File Offset: 0x009BC78A
			public int TileOrder { get; set; }

			// Token: 0x1700942C RID: 37932
			// (get) Token: 0x0601C854 RID: 116820 RVA: 0x009BE593 File Offset: 0x009BC793
			// (set) Token: 0x0601C855 RID: 116821 RVA: 0x009BE59B File Offset: 0x009BC79B
			public string Link { get; set; }

			// Token: 0x1700942D RID: 37933
			// (get) Token: 0x0601C856 RID: 116822 RVA: 0x009BE5A4 File Offset: 0x009BC7A4
			// (set) Token: 0x0601C857 RID: 116823 RVA: 0x009BE5AC File Offset: 0x009BC7AC
			public TileLaunchBehavior Behavior { get; set; }

			// Token: 0x1700942E RID: 37934
			// (get) Token: 0x0601C858 RID: 116824 RVA: 0x009BE5B5 File Offset: 0x009BC7B5
			// (set) Token: 0x0601C859 RID: 116825 RVA: 0x009BE5BD File Offset: 0x009BC7BD
			public SPBasePermissions RequiredPermissions { get; set; }

			// Token: 0x1700942F RID: 37935
			// (get) Token: 0x0601C85A RID: 116826 RVA: 0x009BE5C6 File Offset: 0x009BC7C6
			// (set) Token: 0x0601C85B RID: 116827 RVA: 0x009BE5CE File Offset: 0x009BC7CE
			public GettingStartedWebPart.GetTileDataDelegate GetTileData { get; set; }
		}
	}
}
