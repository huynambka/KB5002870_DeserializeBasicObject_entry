using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D9E RID: 7582
	internal class SPOfficeExtensionDeploymentGroup : SPCopyUpgradeAppDeploymentGroup
	{
		// Token: 0x17005AC4 RID: 23236
		// (get) Token: 0x06012BB1 RID: 76721 RVA: 0x0072BC1B File Offset: 0x00729E1B
		// (set) Token: 0x06012BB2 RID: 76722 RVA: 0x0072BC24 File Offset: 0x00729E24
		protected override ITaskData TaskState
		{
			get
			{
				return this.taskState;
			}
			set
			{
				SPOfficeExtensionDeploymentGroupTaskData spofficeExtensionDeploymentGroupTaskData = value as SPOfficeExtensionDeploymentGroupTaskData;
				this.taskState = spofficeExtensionDeploymentGroupTaskData;
			}
		}

		// Token: 0x06012BB3 RID: 76723 RVA: 0x0072BC3F File Offset: 0x00729E3F
		public SPOfficeExtensionDeploymentGroup()
		{
		}

		// Token: 0x06012BB4 RID: 76724 RVA: 0x0072BC47 File Offset: 0x00729E47
		public SPOfficeExtensionDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPOfficeExtensionDeploymentGroupTaskData())
		{
		}

		// Token: 0x06012BB5 RID: 76725 RVA: 0x0072BC58 File Offset: 0x00729E58
		public override TaskSuccess Deploy()
		{
			TaskSuccess taskSuccess;
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				taskSuccess = this.Deploy(spappPackage);
			}
			return taskSuccess;
		}

		// Token: 0x06012BB6 RID: 76726 RVA: 0x0072BC9C File Offset: 0x00729E9C
		public override TaskSuccess Rollback()
		{
			SPSite spsite = SPSite.TryGetSiteById(base.SiteId);
			if (spsite == null)
			{
				return new BooleanTaskSuccess(true);
			}
			using (spsite)
			{
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				if (spofficeExtensionCatalogAccessor.IsOfficeExtensionCatalogExistOnRootWeb)
				{
					base.PushContentDBErrorToContext();
					Guid oemanifestUniqueId = this.GetOEManifestUniqueId(false);
					if (oemanifestUniqueId != Guid.Empty)
					{
						spofficeExtensionCatalogAccessor.DeleteItem(oemanifestUniqueId);
					}
					else
					{
						this.TryDeleteOfficeExtensionManifestByName(spofficeExtensionCatalogAccessor);
					}
					base.PopErrorFromContext();
				}
				else
				{
					ULS.SendTraceTag(2376256U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Cannot remove Agave Manifest, because the Office Extension Catalog does not exist on site '{0}'.", new object[] { spsite.ID });
				}
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BB7 RID: 76727 RVA: 0x0072BD54 File Offset: 0x00729F54
		public override TaskSuccess SetReadOnly()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				Guid oemanifestUniqueId = this.GetOEManifestUniqueId(true);
				base.PushContentDBErrorToContext();
				SPOfficeExtensionCatalogItem item = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, false);
				base.PopErrorFromContext();
				if (item != null && !item.CanUpgrade)
				{
					ULS.SendTraceTag(1099741U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Cannot upgrade the Agave manifest when it is in current state");
					taskSuccess = new BooleanTaskSuccess(false)
					{
						FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.App, base.GetType(), "AppLifecycleError_OfficeExtension_CannotUpgrade")
					};
				}
				else
				{
					taskSuccess = new BooleanTaskSuccess(true);
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012BB8 RID: 76728 RVA: 0x0072BE00 File Offset: 0x0072A000
		public override TaskSuccess UnSetReadOnly()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BB9 RID: 76729 RVA: 0x0072BE08 File Offset: 0x0072A008
		public override TaskSuccess CreateCopy()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				base.PushContentDBErrorToContext();
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				spofficeExtensionCatalogAccessor.EnsureVersioning();
				Guid oemanifestUniqueId = this.GetOEManifestUniqueId(true);
				SPOfficeExtensionCatalogItem item = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, false);
				if (item != null)
				{
					string currentVersionLabel = item.CurrentVersionLabel;
					base.SetAppInstallationProperty("PreviousVersion", currentVersionLabel);
					ULS.SendTraceTag(1099742U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved previous version {0} of Agave manifest of App {1}", new object[] { currentVersionLabel, base.AppInstanceId });
					item.CheckOut();
					ULS.SendTraceTag(1099744U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully checked out Agave manifest of App {0}", new object[] { base.AppInstanceId });
				}
				else
				{
					this.ResetOEManifestPreviousVersionProperties();
				}
				base.PopErrorFromContext();
				taskSuccess = new BooleanTaskSuccess(true);
			}
			return taskSuccess;
		}

		// Token: 0x06012BBA RID: 76730 RVA: 0x0072BF00 File Offset: 0x0072A100
		public override TaskSuccess UpgradeCopy()
		{
			base.PushContentDBErrorToContext();
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				using (SPSite spsite = new SPSite(base.SiteId))
				{
					SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
					Guid oemanifestUniqueId = this.GetOEManifestUniqueId(false);
					SPOfficeExtensionCatalogItem spofficeExtensionCatalogItem = null;
					if (oemanifestUniqueId != Guid.Empty)
					{
						spofficeExtensionCatalogItem = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, false);
					}
					if (spofficeExtensionCatalogItem == null)
					{
						this.UploadOfficeExtensionManifest(spappPackage, spofficeExtensionCatalogAccessor);
					}
					else
					{
						SPOfficeExtensionAppPart appPart = this.GetAppPart(spappPackage);
						if (appPart.IsExtracted)
						{
							spofficeExtensionCatalogAccessor.UpdateOfficeExtensionManifest(oemanifestUniqueId, appPart.GetStream(), base.AppInstanceId, spappPackage.AppManifest.ProductID);
						}
						else
						{
							spofficeExtensionCatalogAccessor.UpdateOfficeExtensionManifest(oemanifestUniqueId, appPart.ManifestPath, base.AppInstanceId, spappPackage.AppManifest.ProductID);
						}
						ULS.SendTraceTag(1099780U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully updated Agave manifest of App {0}", new object[] { base.AppInstanceId });
					}
				}
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BBB RID: 76731 RVA: 0x0072C02C File Offset: 0x0072A22C
		public override TaskSuccess RollbackCreateOrUpgradeCopy()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				base.PushContentDBErrorToContext();
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				Guid oemanifestUniqueId = this.GetOEManifestUniqueId(false);
				SPOfficeExtensionCatalogItem item = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, false);
				string previousVersionLabel = this.GetPreviousVersionLabel(false);
				if (string.IsNullOrEmpty(previousVersionLabel))
				{
					if (item != null)
					{
						spofficeExtensionCatalogAccessor.DeleteItem(oemanifestUniqueId);
					}
					else
					{
						this.TryDeleteOfficeExtensionManifestByName(spofficeExtensionCatalogAccessor);
					}
				}
				else if (item != null)
				{
					item.UndoCheckOut();
					ULS.SendTraceTag(1099745U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Discarded all changes made to the Agave manifest of App {0}", new object[] { base.AppInstanceId });
				}
				this.ResetOEManifestPreviousVersionProperties();
				base.PopErrorFromContext();
				taskSuccess = new BooleanTaskSuccess(true);
			}
			return taskSuccess;
		}

		// Token: 0x06012BBC RID: 76732 RVA: 0x0072C0F8 File Offset: 0x0072A2F8
		public override TaskSuccess Swap()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				base.PushContentDBErrorToContext();
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				Guid oemanifestUniqueId = this.GetOEManifestUniqueId(true);
				SPOfficeExtensionCatalogItem item = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, true);
				if (item.IsCheckedOut)
				{
					string text = null;
					SPFileLevel spfileLevel;
					item.GetLatestVersion(out text, out spfileLevel);
					base.SetAppInstallationProperty("UpgradingVersion", text);
					ULS.SendTraceTag(1099746U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved upgrading version {0} of Agave manifest of App {1}", new object[] { text, base.AppInstanceId });
					string currentVersionLabel = item.CurrentVersionLabel;
					base.SetAppInstallationProperty("PreviousVersion", currentVersionLabel);
					ULS.SendTraceTag(1099747U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved previous version {0} of Agave manifest of App {1}", new object[] { currentVersionLabel, base.AppInstanceId });
					item.Checkin(string.Empty);
					ULS.SendTraceTag(1099776U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully checked in Agave manifest of App {0}", new object[] { base.AppInstanceId });
				}
				base.PopErrorFromContext();
				taskSuccess = new BooleanTaskSuccess(true);
			}
			return taskSuccess;
		}

		// Token: 0x06012BBD RID: 76733 RVA: 0x0072C248 File Offset: 0x0072A448
		public override TaskSuccess RollbackSwap()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				base.PushContentDBErrorToContext();
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				Guid oemanifestUniqueId = this.GetOEManifestUniqueId(true);
				SPOfficeExtensionCatalogItem item = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, false);
				string previousVersionLabel = this.GetPreviousVersionLabel(false);
				if (!string.IsNullOrEmpty(previousVersionLabel))
				{
					string upgradingVersionLabel = this.GetUpgradingVersionLabel(true);
					if (item.HasVersion(previousVersionLabel))
					{
						item.RestoreToVersion(upgradingVersionLabel, previousVersionLabel);
					}
					item.DeleteVersion(previousVersionLabel, false);
					if (!string.IsNullOrEmpty(upgradingVersionLabel))
					{
						item.DeleteVersion(upgradingVersionLabel, false);
					}
				}
				base.PopErrorFromContext();
				taskSuccess = new BooleanTaskSuccess(true);
			}
			return taskSuccess;
		}

		// Token: 0x06012BBE RID: 76734 RVA: 0x0072C2F8 File Offset: 0x0072A4F8
		public override TaskSuccess DeprovisionOriginal()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				base.PushContentDBErrorToContext();
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				Guid oemanifestUniqueId = this.GetOEManifestUniqueId(false);
				SPOfficeExtensionCatalogItem item = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, false);
				string previousVersionLabel = this.GetPreviousVersionLabel(false);
				if (item != null && !string.IsNullOrEmpty(previousVersionLabel))
				{
					item.DeleteVersion(previousVersionLabel, false);
				}
				this.ResetOEManifestPreviousVersionProperties();
				base.PopErrorFromContext();
				taskSuccess = new BooleanTaskSuccess(true);
			}
			return taskSuccess;
		}

		// Token: 0x06012BBF RID: 76735 RVA: 0x0072C380 File Offset: 0x0072A580
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(1401557U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Restore Started {0}", new object[] { TaskContext.Current.ToString() });
			throw new NotImplementedException();
		}

		// Token: 0x06012BC0 RID: 76736 RVA: 0x0072C3C0 File Offset: 0x0072A5C0
		public override TaskSuccess RollbackRestore()
		{
			ULS.SendTraceTag(1401558U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "RollbackRestore Started {0}", new object[] { TaskContext.Current.ToString() });
			bool flag = false;
			base.PushContentDBErrorToContext();
			using (SPSite spsite = SPSite.TryGetSiteById(base.SiteId))
			{
				if (spsite != null)
				{
					base.SetRollbackRestoreSkippedFlag(false);
					SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
					Guid oemanifestUniqueId = this.GetOEManifestUniqueId(true);
					SPOfficeExtensionCatalogItem item = spofficeExtensionCatalogAccessor.GetItem(oemanifestUniqueId, true);
					if (item != null)
					{
						item.SetKillbitField(true);
						flag = true;
					}
				}
				else if (base.IsSiteRecycled)
				{
					base.SetRollbackRestoreSkippedFlag(true);
					ULS.SendTraceTag(2762248U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
					flag = true;
				}
				else
				{
					base.SetRollbackRestoreSkippedFlag(false);
					ULS.SendTraceTag(2762249U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
					flag = true;
				}
			}
			base.PopErrorFromContext();
			TaskSuccess taskSuccess = new BooleanTaskSuccess(flag);
			if (!flag)
			{
				taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.App, base.GetType(), "AppLifecycleError_OfficeExtension_ManifestNotFound");
			}
			return taskSuccess;
		}

		// Token: 0x06012BC1 RID: 76737 RVA: 0x0072C528 File Offset: 0x0072A728
		public override int GetEstimatedDurationMinutes()
		{
			return 10;
		}

		// Token: 0x06012BC2 RID: 76738 RVA: 0x0072C52C File Offset: 0x0072A72C
		internal TaskSuccess Deploy(SPAppPackage appPackage)
		{
			base.PushContentDBErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				ULS.SendTraceTag(2359838U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPOfficeExtensionDeploymentGroup: Deploy: Deploying app package with file name {0} to the site collection at {1}", new object[] { appPackage.PackageFileName, spsite.Url });
				SPOfficeExtensionCatalogAccessor spofficeExtensionCatalogAccessor = new SPOfficeExtensionCatalogAccessor(spsite);
				if (!spofficeExtensionCatalogAccessor.IsOfficeExtensionCatalogExistOnRootWeb)
				{
					ULS.SendTraceTag(2359839U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPOfficeExtensionDeploymentGroup: Deploy: office extension catalog cannot found on the root web of the site collection at {0}", new object[] { spsite.Url });
					return new BooleanTaskSuccess(false)
					{
						FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Configuration, base.GetType(), "AppLifecycleError_OfficeExtension_NotEnabled")
					};
				}
				ULS.SendTraceTag(2359840U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPOfficeExtensionDeploymentGroup: Deploy: Uploading office extension manifest to the office extension catalog in the site collection at {0}", new object[] { spsite.Url });
				this.UploadOfficeExtensionManifest(appPackage, spofficeExtensionCatalogAccessor);
				ULS.SendTraceTag(2359841U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPOfficeExtensionDeploymentGroup: Deploy: Deployment of the app package with file name {0} to the site collection at {1} has been completed.", new object[] { appPackage.PackageFileName, spsite.Url });
			}
			base.PopErrorFromContext();
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012BC3 RID: 76739 RVA: 0x0072C66C File Offset: 0x0072A86C
		private void ResetOEManifestPreviousVersionProperties()
		{
			base.SetAppInstallationProperty("PreviousVersion", null);
		}

		// Token: 0x06012BC4 RID: 76740 RVA: 0x0072C67C File Offset: 0x0072A87C
		private string GetPreviousVersionLabel(bool doAssert)
		{
			return base.GetAppInstallationProperty("PreviousVersion");
		}

		// Token: 0x06012BC5 RID: 76741 RVA: 0x0072C698 File Offset: 0x0072A898
		private string GetUpgradingVersionLabel(bool doAssert)
		{
			return base.GetAppInstallationProperty("UpgradingVersion");
		}

		// Token: 0x06012BC6 RID: 76742 RVA: 0x0072C6B4 File Offset: 0x0072A8B4
		private Guid GetOEManifestUniqueId(bool doAssert)
		{
			Guid empty = Guid.Empty;
			string appInstallationProperty = base.GetAppInstallationProperty("OEManifestUniqueID");
			if (!string.IsNullOrEmpty(appInstallationProperty))
			{
				Guid.TryParse(appInstallationProperty, out empty);
			}
			return empty;
		}

		// Token: 0x06012BC7 RID: 76743 RVA: 0x0072C6EC File Offset: 0x0072A8EC
		private void TryDeleteOfficeExtensionManifestByName(SPOfficeExtensionCatalogAccessor accessor)
		{
			string appInstallationProperty = base.GetAppInstallationProperty("OfficeExtensionManifestName");
			if (!string.IsNullOrEmpty(appInstallationProperty))
			{
				accessor.DeleteItem(SPResourcePath.FromDecodedUrl(appInstallationProperty));
			}
		}

		// Token: 0x06012BC8 RID: 76744 RVA: 0x0072C71C File Offset: 0x0072A91C
		private void UploadOfficeExtensionManifest(SPAppPackage appPackage, SPOfficeExtensionCatalogAccessor accessor)
		{
			base.PushContentDBErrorToContext();
			string text = Path.ChangeExtension(Guid.NewGuid().ToString(), "xml");
			base.SetAppInstallationProperty("OfficeExtensionManifestName", text);
			SPOfficeExtensionAppPart appPart = this.GetAppPart(appPackage);
			Guid guid = Guid.Empty;
			if (appPart.IsExtracted)
			{
				SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
				guid = accessor.UploadOfficeExtensionManifest(spresourcePath, appPart.ManifestPath, base.AppInstanceId, appPackage.AppManifest.ProductID);
			}
			else
			{
				SPResourcePath spresourcePath2 = SPResourcePath.FromDecodedUrl(text);
				guid = accessor.UploadOfficeExtensionManifest(spresourcePath2, appPart.GetStream(), base.AppInstanceId, appPackage.AppManifest.ProductID);
			}
			ULS.SendTraceTag(1099778U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Successfully uploaded Agave manifest of App {0}", new object[] { base.AppInstanceId });
			base.SetAppInstallationProperty("OEManifestUniqueID", guid.ToString());
			ULS.SendTraceTag(1099779U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Saved unique Id {0} for Agave manifest of App {1}", new object[] { guid, base.AppInstanceId });
			base.PopErrorFromContext();
		}

		// Token: 0x06012BC9 RID: 76745 RVA: 0x0072C848 File Offset: 0x0072AA48
		private SPOfficeExtensionAppPart GetAppPart(SPAppPackage appPackage)
		{
			SPOfficeExtensionDeploymentGroupTaskData spofficeExtensionDeploymentGroupTaskData = this.TaskState as SPOfficeExtensionDeploymentGroupTaskData;
			Uri uri = spofficeExtensionDeploymentGroupTaskData.AppParts.Keys.First<Uri>();
			return appPackage.GetPart(uri) as SPOfficeExtensionAppPart;
		}

		// Token: 0x0400C55B RID: 50523
		private const int EstimatedDurationInMinutes = 10;

		// Token: 0x0400C55C RID: 50524
		private const string PropertyKeyPreviousVersionLabel = "PreviousVersion";

		// Token: 0x0400C55D RID: 50525
		private const string PropertyKeyUpgradingVersionLabel = "UpgradingVersion";

		// Token: 0x0400C55E RID: 50526
		private const string PropertyKeyOEManifestFileName = "OfficeExtensionManifestName";

		// Token: 0x0400C55F RID: 50527
		private const string PropertyKeyOEManifestUniqueID = "OEManifestUniqueID";
	}
}
