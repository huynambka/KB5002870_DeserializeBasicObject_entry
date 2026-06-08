using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA4 RID: 7332
	internal sealed class SPCorporateCatalogFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x1700585B RID: 22619
		// (get) Token: 0x0601228B RID: 74379 RVA: 0x006FB358 File Offset: 0x006F9558
		private SPLog Log
		{
			get
			{
				if (this.log == null)
				{
					this.log = SPLog.GetInstance(base.GetType());
				}
				return this.log;
			}
		}

		// Token: 0x0601228C RID: 74380 RVA: 0x006FB37C File Offset: 0x006F957C
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			SPCorporateCuratedGalleryHelper.EnsureCorporateCatalogOnQuickLaunch(spweb);
			SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(spweb);
		}

		// Token: 0x0601228D RID: 74381 RVA: 0x006FB3A8 File Offset: 0x006F95A8
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			SPWeb spweb = properties.Feature.Parent as SPWeb;
			SPList corporateCatalogList = SPCorporateCuratedGalleryHelper.GetCorporateCatalogList(spweb, false);
			if (corporateCatalogList == null)
			{
				this.Log.ErrorTag(2467103U, "Cannot find app catalog on site {0}.", new object[] { spweb.Url });
				return;
			}
			SPCorporateCatalogUpgrader spcorporateCatalogUpgrader = new SPCorporateCatalogUpgrader(corporateCatalogList, this.Log);
			this.Log.InfoTag(2467104U, "Begin {0} [SPWeb Url={1}]", new object[] { upgradeActionName, spweb.Url });
			switch (upgradeActionName)
			{
			case "EnsureFieldsAndViews":
				spcorporateCatalogUpgrader.EnsureFieldsAndViews();
				break;
			case "EnsureDocIconAndLinkFilenameInViews":
				spcorporateCatalogUpgrader.EnsureDocIconAndLinkFilenameInViews();
				break;
			case "UpdateAppSubtype":
				spcorporateCatalogUpgrader.UpdateAppSubtype();
				break;
			case "UpdateCorporateCatalogInstanceIcon":
				corporateCatalogList.ImageUrl = SPUrlUtility.CombineUrl(Microsoft.SharePoint.Utilities.SPUtility.GetImagesRoot(spweb.Site), "itappcatalog.png");
				corporateCatalogList.Update();
				break;
			case "EnsureViewScope":
				spcorporateCatalogUpgrader.UpdateViewScope();
				break;
			case "EnsureIsValidAppPackageFieldInViews":
				spcorporateCatalogUpgrader.EnsureIsValidAppPackageFieldInViews();
				break;
			case "AddListToQuickLaunch":
				corporateCatalogList.OnQuickLaunch = true;
				corporateCatalogList.Update();
				break;
			case "IndexSolutionId":
				spcorporateCatalogUpgrader.IndexSolutionID();
				break;
			case "DisableComponentListVersioning":
				spcorporateCatalogUpgrader.DisableVersioningOnComponentManifestList();
				break;
			case "IndexClientSolutionType":
				spcorporateCatalogUpgrader.IndexSolutionType();
				break;
			case "SetClientSideAssetLibraryPermissions":
				SPCorporateCuratedGalleryHelper.SetClientSideAssetLibraryPermissions(spweb);
				break;
			case "RemoveOldWebApiPermissionListFields":
				spcorporateCatalogUpgrader.RemoveOldWebApiPermissionListFields();
				break;
			}
			this.Log.InfoTag(2467105U, "End {0}", new object[] { upgradeActionName });
		}

		// Token: 0x0400BD02 RID: 48386
		private SPLog log;
	}
}
