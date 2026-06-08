using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.Packaging;

internal class SPOfficeExtensionDeploymentGroup : SPCopyUpgradeAppDeploymentGroup
{
	private const int EstimatedDurationInMinutes = 10;

	private const string PropertyKeyPreviousVersionLabel = "PreviousVersion";

	private const string PropertyKeyUpgradingVersionLabel = "UpgradingVersion";

	private const string PropertyKeyOEManifestFileName = "OfficeExtensionManifestName";

	private const string PropertyKeyOEManifestUniqueID = "OEManifestUniqueID";

	protected override ITaskData TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			SPOfficeExtensionDeploymentGroupTaskData sPOfficeExtensionDeploymentGroupTaskData = value as SPOfficeExtensionDeploymentGroupTaskData;
			taskState = sPOfficeExtensionDeploymentGroupTaskData;
		}
	}

	public SPOfficeExtensionDeploymentGroup()
	{
	}

	public SPOfficeExtensionDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPOfficeExtensionDeploymentGroupTaskData())
	{
	}

	public override TaskSuccess Deploy()
	{
		using SPAppPackage appPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		return Deploy(appPackage);
	}

	public override TaskSuccess Rollback()
	{
		SPSite sPSite = SPSite.TryGetSiteById(base.SiteId);
		if (sPSite == null)
		{
			return new BooleanTaskSuccess(s: true);
		}
		using (sPSite)
		{
			SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(sPSite);
			if (sPOfficeExtensionCatalogAccessor.IsOfficeExtensionCatalogExistOnRootWeb)
			{
				PushContentDBErrorToContext();
				Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: false);
				if (oEManifestUniqueId != Guid.Empty)
				{
					sPOfficeExtensionCatalogAccessor.DeleteItem(oEManifestUniqueId);
				}
				else
				{
					TryDeleteOfficeExtensionManifestByName(sPOfficeExtensionCatalogAccessor);
				}
				PopErrorFromContext();
			}
			else
			{
				ULS.SendTraceTag(2376256u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Cannot remove Agave Manifest, because the Office Extension Catalog does not exist on site '{0}'.", sPSite.ID);
			}
		}
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess SetReadOnly()
	{
		using SPSite site = new SPSite(base.SiteId);
		SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(site);
		Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: true);
		PushContentDBErrorToContext();
		SPOfficeExtensionCatalogItem item = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: false);
		PopErrorFromContext();
		if (item != null && !item.CanUpgrade)
		{
			ULS.SendTraceTag(1099741u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Cannot upgrade the Agave manifest when it is in current state");
			TaskSuccess taskSuccess = new BooleanTaskSuccess(s: false);
			taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.App, GetType(), "AppLifecycleError_OfficeExtension_CannotUpgrade");
			return taskSuccess;
		}
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UnSetReadOnly()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateCopy()
	{
		using SPSite site = new SPSite(base.SiteId);
		PushContentDBErrorToContext();
		SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(site);
		sPOfficeExtensionCatalogAccessor.EnsureVersioning();
		Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: true);
		SPOfficeExtensionCatalogItem item = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: false);
		if (item != null)
		{
			string currentVersionLabel = item.CurrentVersionLabel;
			SetAppInstallationProperty("PreviousVersion", currentVersionLabel);
			ULS.SendTraceTag(1099742u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved previous version {0} of Agave manifest of App {1}", currentVersionLabel, base.AppInstanceId);
			item.CheckOut();
			ULS.SendTraceTag(1099744u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully checked out Agave manifest of App {0}", base.AppInstanceId);
		}
		else
		{
			ResetOEManifestPreviousVersionProperties();
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UpgradeCopy()
	{
		PushContentDBErrorToContext();
		using (SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream()))
		{
			using SPSite site = new SPSite(base.SiteId);
			SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(site);
			Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: false);
			SPOfficeExtensionCatalogItem sPOfficeExtensionCatalogItem = null;
			if (oEManifestUniqueId != Guid.Empty)
			{
				sPOfficeExtensionCatalogItem = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: false);
			}
			if (sPOfficeExtensionCatalogItem == null)
			{
				UploadOfficeExtensionManifest(sPAppPackage, sPOfficeExtensionCatalogAccessor);
			}
			else
			{
				SPOfficeExtensionAppPart appPart = GetAppPart(sPAppPackage);
				if (appPart.IsExtracted)
				{
					sPOfficeExtensionCatalogAccessor.UpdateOfficeExtensionManifest(oEManifestUniqueId, appPart.GetStream(), base.AppInstanceId, sPAppPackage.AppManifest.ProductID);
				}
				else
				{
					sPOfficeExtensionCatalogAccessor.UpdateOfficeExtensionManifest(oEManifestUniqueId, appPart.ManifestPath, base.AppInstanceId, sPAppPackage.AppManifest.ProductID);
				}
				ULS.SendTraceTag(1099780u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully updated Agave manifest of App {0}", base.AppInstanceId);
			}
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackCreateOrUpgradeCopy()
	{
		using SPSite site = new SPSite(base.SiteId);
		PushContentDBErrorToContext();
		SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(site);
		Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: false);
		SPOfficeExtensionCatalogItem item = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: false);
		string previousVersionLabel = GetPreviousVersionLabel(doAssert: false);
		if (string.IsNullOrEmpty(previousVersionLabel))
		{
			if (item != null)
			{
				sPOfficeExtensionCatalogAccessor.DeleteItem(oEManifestUniqueId);
			}
			else
			{
				TryDeleteOfficeExtensionManifestByName(sPOfficeExtensionCatalogAccessor);
			}
		}
		else if (item != null)
		{
			item.UndoCheckOut();
			ULS.SendTraceTag(1099745u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Discarded all changes made to the Agave manifest of App {0}", base.AppInstanceId);
		}
		ResetOEManifestPreviousVersionProperties();
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Swap()
	{
		using SPSite site = new SPSite(base.SiteId);
		PushContentDBErrorToContext();
		SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(site);
		Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: true);
		SPOfficeExtensionCatalogItem item = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: true);
		if (item.IsCheckedOut)
		{
			string versionLabel = null;
			item.GetLatestVersion(out versionLabel, out var _);
			SetAppInstallationProperty("UpgradingVersion", versionLabel);
			ULS.SendTraceTag(1099746u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved upgrading version {0} of Agave manifest of App {1}", versionLabel, base.AppInstanceId);
			string currentVersionLabel = item.CurrentVersionLabel;
			SetAppInstallationProperty("PreviousVersion", currentVersionLabel);
			ULS.SendTraceTag(1099747u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved previous version {0} of Agave manifest of App {1}", currentVersionLabel, base.AppInstanceId);
			item.Checkin(string.Empty);
			ULS.SendTraceTag(1099776u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully checked in Agave manifest of App {0}", base.AppInstanceId);
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RollbackSwap()
	{
		using SPSite site = new SPSite(base.SiteId);
		PushContentDBErrorToContext();
		SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(site);
		Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: true);
		SPOfficeExtensionCatalogItem item = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: false);
		string previousVersionLabel = GetPreviousVersionLabel(doAssert: false);
		if (!string.IsNullOrEmpty(previousVersionLabel))
		{
			string upgradingVersionLabel = GetUpgradingVersionLabel(doAssert: true);
			if (item.HasVersion(previousVersionLabel))
			{
				item.RestoreToVersion(upgradingVersionLabel, previousVersionLabel);
			}
			item.DeleteVersion(previousVersionLabel, throwException: false);
			if (!string.IsNullOrEmpty(upgradingVersionLabel))
			{
				item.DeleteVersion(upgradingVersionLabel, throwException: false);
			}
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess DeprovisionOriginal()
	{
		using SPSite site = new SPSite(base.SiteId);
		PushContentDBErrorToContext();
		SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(site);
		Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: false);
		SPOfficeExtensionCatalogItem item = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: false);
		string previousVersionLabel = GetPreviousVersionLabel(doAssert: false);
		if (item != null && !string.IsNullOrEmpty(previousVersionLabel))
		{
			item.DeleteVersion(previousVersionLabel, throwException: false);
		}
		ResetOEManifestPreviousVersionProperties();
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(1401557u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Restore Started {0}", TaskContext.Current.ToString());
		throw new NotImplementedException();
	}

	public override TaskSuccess RollbackRestore()
	{
		ULS.SendTraceTag(1401558u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "RollbackRestore Started {0}", TaskContext.Current.ToString());
		bool flag = false;
		PushContentDBErrorToContext();
		using (SPSite sPSite = SPSite.TryGetSiteById(base.SiteId))
		{
			if (sPSite != null)
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(sPSite);
				Guid oEManifestUniqueId = GetOEManifestUniqueId(doAssert: true);
				SPOfficeExtensionCatalogItem item = sPOfficeExtensionCatalogAccessor.GetItem(oEManifestUniqueId, throwException: true);
				if (item != null)
				{
					item.SetKillbitField(value: true);
					flag = true;
				}
			}
			else if (base.IsSiteRecycled)
			{
				SetRollbackRestoreSkippedFlag(skipped: true);
				ULS.SendTraceTag(2762248u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
				flag = true;
			}
			else
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				ULS.SendTraceTag(2762249u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
				flag = true;
			}
		}
		PopErrorFromContext();
		TaskSuccess taskSuccess = new BooleanTaskSuccess(flag);
		if (!flag)
		{
			taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.App, GetType(), "AppLifecycleError_OfficeExtension_ManifestNotFound");
		}
		return taskSuccess;
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 10;
	}

	internal TaskSuccess Deploy(SPAppPackage appPackage)
	{
		PushContentDBErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			ULS.SendTraceTag(2359838u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPOfficeExtensionDeploymentGroup: Deploy: Deploying app package with file name {0} to the site collection at {1}", appPackage.PackageFileName, sPSite.Url);
			SPOfficeExtensionCatalogAccessor sPOfficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(sPSite);
			if (!sPOfficeExtensionCatalogAccessor.IsOfficeExtensionCatalogExistOnRootWeb)
			{
				ULS.SendTraceTag(2359839u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPOfficeExtensionDeploymentGroup: Deploy: office extension catalog cannot found on the root web of the site collection at {0}", sPSite.Url);
				TaskSuccess taskSuccess = new BooleanTaskSuccess(s: false);
				taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, GetType(), "AppLifecycleError_OfficeExtension_NotEnabled");
				return taskSuccess;
			}
			ULS.SendTraceTag(2359840u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPOfficeExtensionDeploymentGroup: Deploy: Uploading office extension manifest to the office extension catalog in the site collection at {0}", sPSite.Url);
			UploadOfficeExtensionManifest(appPackage, sPOfficeExtensionCatalogAccessor);
			ULS.SendTraceTag(2359841u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPOfficeExtensionDeploymentGroup: Deploy: Deployment of the app package with file name {0} to the site collection at {1} has been completed.", appPackage.PackageFileName, sPSite.Url);
		}
		PopErrorFromContext();
		return new BooleanTaskSuccess(s: true);
	}

	private void ResetOEManifestPreviousVersionProperties()
	{
		SetAppInstallationProperty("PreviousVersion", null);
	}

	private string GetPreviousVersionLabel(bool doAssert)
	{
		return GetAppInstallationProperty("PreviousVersion");
	}

	private string GetUpgradingVersionLabel(bool doAssert)
	{
		return GetAppInstallationProperty("UpgradingVersion");
	}

	private Guid GetOEManifestUniqueId(bool doAssert)
	{
		Guid result = Guid.Empty;
		string appInstallationProperty = GetAppInstallationProperty("OEManifestUniqueID");
		if (!string.IsNullOrEmpty(appInstallationProperty))
		{
			Guid.TryParse(appInstallationProperty, out result);
		}
		return result;
	}

	private void TryDeleteOfficeExtensionManifestByName(SPOfficeExtensionCatalogAccessor accessor)
	{
		string appInstallationProperty = GetAppInstallationProperty("OfficeExtensionManifestName");
		if (!string.IsNullOrEmpty(appInstallationProperty))
		{
			accessor.DeleteItem(SPResourcePath.FromDecodedUrl(appInstallationProperty));
		}
	}

	private void UploadOfficeExtensionManifest(SPAppPackage appPackage, SPOfficeExtensionCatalogAccessor accessor)
	{
		PushContentDBErrorToContext();
		string text = Path.ChangeExtension(Guid.NewGuid().ToString(), "xml");
		SetAppInstallationProperty("OfficeExtensionManifestName", text);
		SPOfficeExtensionAppPart appPart = GetAppPart(appPackage);
		Guid empty = Guid.Empty;
		if (appPart.IsExtracted)
		{
			SPResourcePath filePath = SPResourcePath.FromDecodedUrl(text);
			empty = accessor.UploadOfficeExtensionManifest(filePath, appPart.ManifestPath, base.AppInstanceId, appPackage.AppManifest.ProductID);
		}
		else
		{
			SPResourcePath filePath2 = SPResourcePath.FromDecodedUrl(text);
			empty = accessor.UploadOfficeExtensionManifest(filePath2, appPart.GetStream(), base.AppInstanceId, appPackage.AppManifest.ProductID);
		}
		ULS.SendTraceTag(1099778u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully uploaded Agave manifest of App {0}", base.AppInstanceId);
		SetAppInstallationProperty("OEManifestUniqueID", empty.ToString());
		ULS.SendTraceTag(1099779u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved unique Id {0} for Agave manifest of App {1}", empty, base.AppInstanceId);
		PopErrorFromContext();
	}

	private SPOfficeExtensionAppPart GetAppPart(SPAppPackage appPackage)
	{
		SPOfficeExtensionDeploymentGroupTaskData sPOfficeExtensionDeploymentGroupTaskData = TaskState as SPOfficeExtensionDeploymentGroupTaskData;
		Uri uri = sPOfficeExtensionDeploymentGroupTaskData.AppParts.Keys.First();
		return appPackage.GetPart(uri) as SPOfficeExtensionAppPart;
	}
}
