using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:GettingStartedWebPart")]
public sealed class GettingStartedWebPart : TilesViewWebPart
{
	private delegate TileData GetTileDataDelegate(TileMetadata tileMetadata, SPWeb web, string tileImageLocation, int resourceIndex, int id);

	private class TileMetadata
	{
		public int TileOrder { get; set; }

		public string Link { get; set; }

		public TileLaunchBehavior Behavior { get; set; }

		public SPBasePermissions RequiredPermissions { get; set; }

		public GetTileDataDelegate GetTileData { get; set; }
	}

	private static readonly TileMetadata[] defaultTiles = new TileMetadata[6]
	{
		new TileMetadata
		{
			TileOrder = 1,
			Link = "/aclinv.aspx?forSharing=1",
			Behavior = TileLaunchBehavior.Dialog,
			RequiredPermissions = SPBasePermissions.EmptyMask,
			GetTileData = GetSharingTileData
		},
		new TileMetadata
		{
			TileOrder = 2,
			Link = "/installprojapp.aspx",
			Behavior = TileLaunchBehavior.Dialog,
			RequiredPermissions = SPBasePermissions.ManageWeb,
			GetTileData = GetProjectFunctionalityTileData
		},
		new TileMetadata
		{
			TileOrder = 3,
			Link = "/addanapp.aspx?Source=~source",
			Behavior = TileLaunchBehavior.InPageNavigation,
			RequiredPermissions = SPBasePermissions.ManageLists,
			GetTileData = GetRegularTileData
		},
		new TileMetadata
		{
			TileOrder = 4,
			Link = "/designgallery.aspx?Source=~source",
			Behavior = TileLaunchBehavior.InPageNavigation,
			RequiredPermissions = (SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.ApplyThemeAndBorder | SPBasePermissions.ApplyStyleSheets),
			GetTileData = GetRegularTileData
		},
		new TileMetadata
		{
			TileOrder = 5,
			Link = "/prjsetng.aspx?Source=~source",
			Behavior = TileLaunchBehavior.InPageNavigation,
			RequiredPermissions = SPBasePermissions.ManageWeb,
			GetTileData = GetRegularTileData
		},
		new TileMetadata
		{
			TileOrder = 6,
			Link = "",
			Behavior = TileLaunchBehavior.InPageNavigation,
			RequiredPermissions = SPBasePermissions.ManageWeb,
			GetTileData = GetSiteMailboxTileData
		}
	};

	protected override string JSLink => base.JSLink;

	protected override string CustomContextInfoJson => string.Empty;

	protected override string ViewTitle => SPUtility.GetLocalizedString("$Resources:core,GettingStartedWebPartTitle;", "core", (uint)CultureInfo.CurrentUICulture.LCID);

	protected override string ViewName => base.ViewName;

	protected override TileData[] GetTiles()
	{
		string imageUrlWithRevision = SPUtility.GetImageUrlWithRevision(SPUtility.ContextImagesRoot + "gettingstarted.png");
		SPWeb web = base.Web;
		SPBasePermissions effectiveBasePermissions = web.EffectiveBasePermissions;
		int num = 1;
		List<TileData> list = new List<TileData>();
		for (int i = 0; i < defaultTiles.Length; i++)
		{
			TileMetadata tileMetadata = defaultTiles[i];
			if (DoesUserHavePermissions(effectiveBasePermissions, tileMetadata.RequiredPermissions))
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

	private static TileData GetRegularTileData(TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
	{
		return GetRegularTileData(tileMetadata, web, imageLocation, resourceIndex, id, "$Resources:core, GS_Item" + (resourceIndex + 1) + "_Title;", "$Resources:core, GS_Item" + (resourceIndex + 1) + "_Description;");
	}

	private static TileData GetRegularTileData(TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id, string titleResourceId, string descriptionResourceId)
	{
		TileData tileData = new TileData();
		tileData.ID = id;
		tileData.Title = SPUtility.GetLocalizedString(titleResourceId, null, (uint)CultureInfo.CurrentUICulture.LCID);
		tileData.Description = SPUtility.GetLocalizedString(descriptionResourceId, null, (uint)CultureInfo.CurrentUICulture.LCID);
		tileData.BackgroundImageLocation = imageLocation;
		tileData.LinkLocation = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(web)), tileMetadata.Link);
		tileData.LaunchBehavior = tileMetadata.Behavior;
		tileData.TileOrder = tileMetadata.TileOrder;
		tileData.BackgroundImageClusterLeft = ClusteredImageDimensions.GettingStarted.X[resourceIndex];
		tileData.BackgroundImageClusterTop = ClusteredImageDimensions.GettingStarted.Y[resourceIndex];
		return tileData;
	}

	private static TileData GetSharingTileData(TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
	{
		TileData result = null;
		if (SPAccessRequestsUtility.CanUserShareWeb(web))
		{
			result = GetRegularTileData(tileMetadata, web, imageLocation, resourceIndex, id);
		}
		return result;
	}

	private static TileData GetSiteMailboxTileData(TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
	{
		imageLocation = SPUtility.ContextImagesRoot + "sitemailboxgs.png";
		string additionalNodes = "/TeamMailbox/mailbox.aspx?install=1";
		TileData tileData = new TileData();
		tileData.ID = id;
		tileData.Title = SPUtility.GetLocalizedString("$Resources:spscore, GS_SiteMailbox_Title;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID);
		tileData.Description = SPUtility.GetLocalizedString("$Resources:spscore, GS_SiteMailbox_Description;", "spscore", (uint)CultureInfo.CurrentUICulture.LCID);
		tileData.LinkLocation = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUtility.GetLayoutsFolder(web)), additionalNodes);
		tileData.LaunchBehavior = TileLaunchBehavior.InPageNavigation;
		tileData.BackgroundImageLocation = imageLocation;
		tileData.TileOrder = id;
		tileData.BackgroundImageClusterLeft = 0;
		tileData.BackgroundImageClusterTop = 0;
		tileData.VisibilityFeatureID = new Guid("3A11D8EF-641E-4C79-B4D9-BE3B17F9607C");
		return tileData;
	}

	private static TileData GetProjectFunctionalityTileData(TileMetadata tileMetadata, SPWeb web, string imageLocation, int resourceIndex, int id)
	{
		SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[new Guid("E2F2BB18-891D-4812-97DF-C265AFDBA297")];
		if (sPFeatureDefinition == null || sPFeatureDefinition.Scope != SPFeatureScope.Web)
		{
			return null;
		}
		return GetRegularTileData(tileMetadata, web, imageLocation, resourceIndex, id);
	}

	private static bool DoesUserHavePermissions(SPBasePermissions webEffectivePermissions, SPBasePermissions requiredPermissions)
	{
		if (requiredPermissions != SPBasePermissions.EmptyMask)
		{
			return (requiredPermissions & webEffectivePermissions) == requiredPermissions;
		}
		return true;
	}
}
