using System.Collections.Generic;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal sealed class SPCorporateCatalogFeatureReceiver : SPFeatureReceiver
{
	private SPLog log;

	private SPLog Log
	{
		get
		{
			if (log == null)
			{
				log = SPLog.GetInstance(GetType());
			}
			return log;
		}
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		SPCorporateCuratedGalleryHelper.EnsureCorporateCatalogOnQuickLaunch(sPWeb);
		SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(sPWeb);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		SPWeb sPWeb = properties.Feature.Parent as SPWeb;
		SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(sPWeb);
		if (corporateCatalogList == null)
		{
			Log.ErrorTag(2467103u, "Cannot find app catalog on site {0}.", sPWeb.Url);
			return;
		}
		SPCorporateCatalogUpgrader sPCorporateCatalogUpgrader = new SPCorporateCatalogUpgrader(corporateCatalogList, Log);
		Log.InfoTag(2467104u, "Begin {0} [SPWeb Url={1}]", upgradeActionName, sPWeb.Url);
		switch (upgradeActionName)
		{
		case "EnsureFieldsAndViews":
			sPCorporateCatalogUpgrader.EnsureFieldsAndViews();
			break;
		case "EnsureDocIconAndLinkFilenameInViews":
			sPCorporateCatalogUpgrader.EnsureDocIconAndLinkFilenameInViews();
			break;
		case "UpdateAppSubtype":
			sPCorporateCatalogUpgrader.UpdateAppSubtype();
			break;
		case "UpdateCorporateCatalogInstanceIcon":
			corporateCatalogList.ImageUrl = SPUrlUtility.CombineUrl(Microsoft.SharePoint.Utilities.SPUtility.GetImagesRoot(sPWeb.Site), "itappcatalog.png");
			corporateCatalogList.Update();
			break;
		case "EnsureViewScope":
			sPCorporateCatalogUpgrader.UpdateViewScope();
			break;
		case "EnsureIsValidAppPackageFieldInViews":
			sPCorporateCatalogUpgrader.EnsureIsValidAppPackageFieldInViews();
			break;
		case "AddListToQuickLaunch":
			corporateCatalogList.OnQuickLaunch = true;
			corporateCatalogList.Update();
			break;
		case "IndexSolutionId":
			sPCorporateCatalogUpgrader.IndexSolutionID();
			break;
		case "DisableComponentListVersioning":
			sPCorporateCatalogUpgrader.DisableVersioningOnComponentManifestList();
			break;
		case "IndexClientSolutionType":
			sPCorporateCatalogUpgrader.IndexSolutionType();
			break;
		case "SetClientSideAssetLibraryPermissions":
			SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(sPWeb);
			break;
		case "RemoveOldWebApiPermissionListFields":
			sPCorporateCatalogUpgrader.RemoveOldWebApiPermissionListFields();
			break;
		}
		Log.InfoTag(2467105u, "End {0}", upgradeActionName);
	}
}
