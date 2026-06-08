using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DAB RID: 7595
	internal class SPSearchConfigDeploymentGroup : SPBackupUpgradeAppDeploymentGroup, ISearchConfigDestination, IFinalDeploy
	{
		// Token: 0x06012C4F RID: 76879 RVA: 0x007307DA File Offset: 0x0072E9DA
		public SPSearchConfigDeploymentGroup()
		{
		}

		// Token: 0x06012C50 RID: 76880 RVA: 0x007307E2 File Offset: 0x0072E9E2
		public SPSearchConfigDeploymentGroup(IEnumerable<SPAppPart> appParts)
			: base(appParts, new SPSearchConfigDeploymentGroupTaskData())
		{
			if (appParts.Count<SPAppPart>() != 1)
			{
				throw new ArgumentOutOfRangeException("appParts");
			}
		}

		// Token: 0x06012C51 RID: 76881 RVA: 0x00730804 File Offset: 0x0072EA04
		public override int GetEstimatedDurationMinutes()
		{
			return 5;
		}

		// Token: 0x06012C52 RID: 76882 RVA: 0x00730807 File Offset: 0x0072EA07
		public override TaskSuccess Deploy()
		{
			return this.EnsureRootWebInstall();
		}

		// Token: 0x06012C53 RID: 76883 RVA: 0x00730810 File Offset: 0x0072EA10
		private string GetEncodedOAuthAppId()
		{
			SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
			return byId.AppPrincipalId;
		}

		// Token: 0x06012C54 RID: 76884 RVA: 0x0073083C File Offset: 0x0072EA3C
		private void ImportSearchSettings(Guid webId, SPAppPackage appPackage)
		{
			base.PushContentDBErrorToContext();
			this.AddNavigationNode(webId, appPackage);
			base.PopErrorFromContext();
			base.PushSearchErrorToContext();
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(webId))
				{
					ULS.SendTraceTag(2466636U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: ImportSearchSettings.");
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("appWebUrl", spweb.NonHostHeaderUrl);
					Stream searchConfigStreamFromPartCollection = SPSearchConfigDeploymentGroup.GetSearchConfigStreamFromPartCollection(appPackage);
					string encodedOAuthAppId = this.GetEncodedOAuthAppId();
					SPAppRequestContext spappRequestContext = SPAppRequestContext.InitCurrent(encodedOAuthAppId);
					SPAppPrincipal appPrincipal = spappRequestContext.GetAppPrincipal(SPServiceContext.Current);
					SearchConfigDeployment searchConfigDeployment = new SearchConfigDeployment();
					searchConfigDeployment.ImportSearchConfiguration(searchConfigStreamFromPartCollection, spweb, appPrincipal, dictionary);
					string appInstallationProperty = base.GetAppInstallationProperty("upgradeStatus");
					if (!string.IsNullOrEmpty(appInstallationProperty))
					{
						base.SetAppInstallationProperty("upgradeStatus", "packageUpgraded");
					}
					else
					{
						base.SetAppInstallationProperty("packageInstallStatus", "packageInstalled");
					}
				}
			}
			base.PopErrorFromContext();
		}

		// Token: 0x06012C55 RID: 76885 RVA: 0x00730950 File Offset: 0x0072EB50
		private void AddNavigationNode(Guid webId, SPAppPackage appPackage)
		{
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb rootWeb = spsite.RootWeb)
				{
					string text = null;
					using (new ThreadCultureScope(rootWeb))
					{
						SPAppInstance appInstance = SPAppCatalog.GetAppInstance(rootWeb, base.AppInstanceId);
						text = appInstance.Title;
					}
					using (SPWeb spweb = spsite.OpenWeb(webId))
					{
						ULS.SendTraceTag(2466637U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: AddNavigationNode");
						string searchNodeUrl = this.GetSearchNodeUrl(appPackage, spweb.NonHostHeaderUrl);
						SPNavigationNode spnavigationNode = new SPNavigationNode(text, searchNodeUrl);
						rootWeb.Navigation.AddToSearchNav(spnavigationNode);
						base.SetAppInstallationProperty("navNodeIdName", spnavigationNode.Id.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
		}

		// Token: 0x06012C56 RID: 76886 RVA: 0x00730A60 File Offset: 0x0072EC60
		private static Stream GetSearchConfigStreamFromPartCollection(SPAppPackage appPackage)
		{
			IEnumerable<SPAppPart> appParts = appPackage.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig");
			ULS.SendTraceTag(2466638U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: GetSearchConfigStreamFromPartCollection: Looking for part in collection");
			SPSearchConfigAppPart spsearchConfigAppPart = appParts.First<SPAppPart>() as SPSearchConfigAppPart;
			return spsearchConfigAppPart.GetStream();
		}

		// Token: 0x06012C57 RID: 76887 RVA: 0x00730AA1 File Offset: 0x0072ECA1
		public override TaskSuccess Rollback()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C58 RID: 76888 RVA: 0x00730AAC File Offset: 0x0072ECAC
		private void DeleteNavigationNode()
		{
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb rootWeb = spsite.RootWeb)
				{
					ULS.SendTraceTag(2466639U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: DeleteNavigationNode");
					string appInstallationProperty = base.GetAppInstallationProperty("navNodeIdName");
					if (!string.IsNullOrEmpty(appInstallationProperty))
					{
						int num = Convert.ToInt32(appInstallationProperty, CultureInfo.InvariantCulture);
						SPNavigationNode nodeById = rootWeb.Navigation.GetNodeById(num);
						if (nodeById != null)
						{
							nodeById.Delete();
						}
						base.SetAppInstallationProperty("navNodeIdName", string.Empty);
					}
				}
			}
		}

		// Token: 0x06012C59 RID: 76889 RVA: 0x00730B60 File Offset: 0x0072ED60
		private bool RevertSearchSettings(Guid webId, SPAppPackage appPackage)
		{
			base.PushSearchErrorToContext();
			bool flag = false;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(webId))
				{
					if (!spweb.Exists)
					{
						ULS.SendTraceTag(2466640U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPSearchConfigDeploymentGroup: RevertSearchSettings: Nothing to roll back in task {0} in job {1} for instance {3}; no web exists with web Id {2}. ", new object[] { base.DatabaseTaskId, base.JobId, webId, base.AppInstanceId });
						base.PopErrorFromContext();
						return true;
					}
					ULS.SendTraceTag(2466641U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: RevertSearchSettings.");
					Stream searchConfigStreamFromPartCollection = SPSearchConfigDeploymentGroup.GetSearchConfigStreamFromPartCollection(appPackage);
					SearchConfigDeployment searchConfigDeployment = new SearchConfigDeployment();
					flag = searchConfigDeployment.RevertSearchConfiguration(searchConfigStreamFromPartCollection, spweb);
				}
			}
			base.PopErrorFromContext();
			base.PushContentDBErrorToContext();
			this.DeleteNavigationNode();
			base.PopErrorFromContext();
			return flag;
		}

		// Token: 0x06012C5A RID: 76890 RVA: 0x00730C74 File Offset: 0x0072EE74
		public override TaskSuccess SetReadOnly()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("appWebIdName");
			base.SetAppInstallationProperty("oldAppWebIdName", appInstallationProperty);
			base.SetAppInstallationProperty("upgradeStatus", "upgrading");
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C5B RID: 76891 RVA: 0x00730CAF File Offset: 0x0072EEAF
		public override TaskSuccess UnSetReadOnly()
		{
			base.SetAppInstallationProperty("oldAppWebIdName", string.Empty);
			base.SetAppInstallationProperty("upgradeStatus", string.Empty);
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C5C RID: 76892 RVA: 0x00730CD7 File Offset: 0x0072EED7
		public override TaskSuccess CreateBackup()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C5D RID: 76893 RVA: 0x00730CDF File Offset: 0x0072EEDF
		public override TaskSuccess UpgradeOriginalRollback()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C5E RID: 76894 RVA: 0x00730CE7 File Offset: 0x0072EEE7
		public override TaskSuccess CreateBackupRollback()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C5F RID: 76895 RVA: 0x00730CEF File Offset: 0x0072EEEF
		public override TaskSuccess UpgradeOriginal()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C60 RID: 76896 RVA: 0x00730CF7 File Offset: 0x0072EEF7
		public override TaskSuccess RestoreFromBackupAndUpgradeAndRemove()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C61 RID: 76897 RVA: 0x00730CFF File Offset: 0x0072EEFF
		public override TaskSuccess RestoreFromBackupAndUpgradeAndRemoveRollback()
		{
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C62 RID: 76898 RVA: 0x00730D08 File Offset: 0x0072EF08
		public override TaskSuccess Restore()
		{
			ULS.SendTraceTag(2466642U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", new object[] { TaskContext.Current.ToString() });
			throw new NotImplementedException();
		}

		// Token: 0x06012C63 RID: 76899 RVA: 0x00730D48 File Offset: 0x0072EF48
		public override TaskSuccess RollbackRestore()
		{
			using (SPSite spsite = SPSite.TryGetSiteById(base.SiteId))
			{
				if (spsite != null)
				{
					base.SetRollbackRestoreSkippedFlag(false);
					string appInstallationProperty = base.GetAppInstallationProperty("appWebIdName");
					Guid guid = new Guid(appInstallationProperty);
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
					{
						this.RevertSearchSettings(guid, spappPackage);
						goto IL_00E7;
					}
				}
				if (base.IsSiteRecycled)
				{
					base.SetRollbackRestoreSkippedFlag(true);
					ULS.SendTraceTag(2762252U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
				}
				else
				{
					base.SetRollbackRestoreSkippedFlag(false);
					ULS.SendTraceTag(2762253U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", new object[] { base.AppInstanceId, base.SiteId });
				}
				IL_00E7:;
			}
			return new BooleanTaskSuccess(true);
		}

		// Token: 0x06012C64 RID: 76900 RVA: 0x00730E6C File Offset: 0x0072F06C
		public void FinalDeploy()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("appWebIdName");
			string appInstallationProperty2 = base.GetAppInstallationProperty("upgradeStatus");
			Guid guid = new Guid(appInstallationProperty);
			if (!string.IsNullOrEmpty(appInstallationProperty2))
			{
				string appInstallationProperty3 = base.GetAppInstallationProperty("oldAppWebIdName");
				Guid guid2 = new Guid(appInstallationProperty3);
				using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetPreviousVersionAppPackageStream()))
				{
					ULS.SendTraceTag(2466643U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Upgrade - reverting the old package.");
					this.RevertSearchSettings(guid2, spappPackage);
					base.SetAppInstallationProperty("upgradeStatus", "oldPackageReverted");
				}
			}
			ULS.SendTraceTag(2466644U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: Deploy: Deploying search config deployment group under web id {0}", new object[] { guid });
			using (SPAppPackage spappPackage2 = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
			{
				this.ImportSearchSettings(guid, spappPackage2);
			}
		}

		// Token: 0x06012C65 RID: 76901 RVA: 0x00730F78 File Offset: 0x0072F178
		private TaskSuccess EnsureRootWebInstall()
		{
			TaskSuccess taskSuccess;
			using (SPSite spsite = new SPSite(base.SiteId))
			{
				using (SPWeb spweb = spsite.OpenWeb(base.WebId))
				{
					taskSuccess = new BooleanTaskSuccess(spweb.IsRootWeb);
				}
			}
			return taskSuccess;
		}

		// Token: 0x06012C66 RID: 76902 RVA: 0x00730FE0 File Offset: 0x0072F1E0
		public void FinalRollback()
		{
			string appInstallationProperty = base.GetAppInstallationProperty("oldAppWebIdName");
			string appInstallationProperty2 = base.GetAppInstallationProperty("appWebIdName");
			string appInstallationProperty3 = base.GetAppInstallationProperty("upgradeStatus");
			string appInstallationProperty4 = base.GetAppInstallationProperty("packageInstallStatus");
			if (string.IsNullOrEmpty(appInstallationProperty2))
			{
				return;
			}
			if (!string.IsNullOrEmpty(appInstallationProperty3))
			{
				if (string.Equals(appInstallationProperty3, "packageUpgraded"))
				{
					Guid guid = new Guid(appInstallationProperty);
					Guid guid2 = new Guid(appInstallationProperty2);
					ULS.SendTraceTag(2466645U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Reverting upgrade changes and restoring old package.");
					using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
					{
						this.RevertSearchSettings(guid2, spappPackage);
					}
					using (SPAppPackage spappPackage2 = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetPreviousVersionAppPackageStream()))
					{
						this.ImportSearchSettings(guid, spappPackage2);
					}
					base.SetAppInstallationProperty("appWebIdName", appInstallationProperty);
					return;
				}
				if (!string.Equals(appInstallationProperty3, "oldPackageReverted"))
				{
					ULS.SendTraceTag(2466647U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Upgrade rollback in finalfixup but this deployment group wasn't deployed. Ignoring.");
					return;
				}
				if (!string.IsNullOrEmpty(appInstallationProperty))
				{
					ULS.SendTraceTag(2466646U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Upgrade rollback - re-installing the old package.");
					Guid guid3 = new Guid(appInstallationProperty);
					using (SPAppPackage spappPackage3 = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetPreviousVersionAppPackageStream()))
					{
						try
						{
							this.ImportSearchSettings(guid3, spappPackage3);
						}
						catch (UnauthorizedAccessException)
						{
							ULS.SendTraceTag(2495304U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPSearchConfigDeploymentGroup: Upgrade rollback - Upgrade failed to install new app package and rollback has failed because of deprecated permissions.");
						}
					}
					base.SetAppInstallationProperty("appWebIdName", appInstallationProperty);
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(2466648U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Install rollback in finalfixup, reverting search settings.");
				Guid guid4 = new Guid(appInstallationProperty2);
				using (SPAppPackage spappPackage4 = (SPAppPackage)SPPackageFactory.CreatePackage(base.GetAppPackageStream()))
				{
					if (!string.IsNullOrEmpty(appInstallationProperty4))
					{
						this.RevertSearchSettings(guid4, spappPackage4);
					}
					else
					{
						ULS.SendTraceTag(2495305U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: Install rollback in finalfixup - There was an error during deployment of search settings, not attempting search rollback. Deleting navigation entry.");
						base.PushContentDBErrorToContext();
						this.DeleteNavigationNode();
						base.PopErrorFromContext();
					}
				}
			}
		}

		// Token: 0x06012C67 RID: 76903 RVA: 0x00731224 File Offset: 0x0072F424
		public void SetSearchConfigWebId(Guid appWebId)
		{
			ULS.SendTraceTag(2466649U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: SetSearchConfigWebId - Setting appWebId to {0} ", new object[] { appWebId });
			base.SetAppInstallationProperty("appWebIdName", appWebId.ToString());
		}

		// Token: 0x06012C68 RID: 76904 RVA: 0x00731270 File Offset: 0x0072F470
		private string GetSearchNodeUrl(SPAppPackage appPackage, string appWebUrl)
		{
			SPAppManifest appManifest = appPackage.AppManifest;
			string text = appManifest.StartPageUrl.ToString();
			return text.Replace("~appWebUrl", appWebUrl);
		}

		// Token: 0x17005AD5 RID: 23253
		// (get) Token: 0x06012C69 RID: 76905 RVA: 0x0073129E File Offset: 0x0072F49E
		internal override bool RunUpgradeWhenBytesIdentical
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400C56F RID: 50543
		internal const string AppWebIdPropertyName = "appWebIdName";

		// Token: 0x0400C570 RID: 50544
		internal const string OldAppWebIdPropertyName = "oldAppWebIdName";

		// Token: 0x0400C571 RID: 50545
		internal const string NavNodeIdPropertyName = "navNodeIdName";

		// Token: 0x0400C572 RID: 50546
		internal const string UpgradeStatusPropertyName = "upgradeStatus";

		// Token: 0x0400C573 RID: 50547
		internal const string PackageInstallStatusPropertyName = "packageInstallStatus";

		// Token: 0x0400C574 RID: 50548
		internal const string UpgradingValue = "upgrading";

		// Token: 0x0400C575 RID: 50549
		internal const string PackageUpgradedValue = "packageUpgraded";

		// Token: 0x0400C576 RID: 50550
		internal const string OldPackageRevertedValue = "oldPackageReverted";

		// Token: 0x0400C577 RID: 50551
		internal const string PackageInstalledValue = "packageInstalled";
	}
}
