using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006AC RID: 1708
	internal class SPMarketplaceAppStateUpdate : SPAppStateUpdate
	{
		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06004334 RID: 17204 RVA: 0x00213758 File Offset: 0x00211958
		protected override List<SPAppAssetInSPContentDatabase> AppAssetReaders
		{
			get
			{
				if (this.appIdReaders == null)
				{
					this.appIdReaders = new List<SPAppAssetInSPContentDatabase>();
					foreach (SPContentDatabase spcontentDatabase in base.ContentDatabases)
					{
						SPMarketplaceAppAssetInSPContentDatabase spmarketplaceAppAssetInSPContentDatabase = new SPMarketplaceAppAssetInSPContentDatabase(spcontentDatabase, base.MaxDatabaseReadRowLimit);
						this.appIdReaders.Add(spmarketplaceAppAssetInSPContentDatabase);
					}
				}
				return this.appIdReaders;
			}
		}

		// Token: 0x06004335 RID: 17205 RVA: 0x002137D8 File Offset: 0x002119D8
		protected override List<AppStateAssetInfo> GetAppStateInfoList(List<IAppAsset> appAssetList)
		{
			SPMarketplaceAppStateUpdate.LogLastAssetInBatch(appAssetList, "Starting processing the app asset batch ending with asset id: {0}");
			List<AppStateAssetInfo> list = null;
			List<MarketplaceAsset> list2 = new List<MarketplaceAsset>();
			foreach (IAppAsset appAsset in appAssetList)
			{
				MarketplaceAsset marketplaceAsset = appAsset as MarketplaceAsset;
				if (marketplaceAsset != null)
				{
					list2.Add(marketplaceAsset);
				}
			}
			OfficeProxy.GetAppState(list2, out list);
			SPMarketplaceAppStateUpdate.LogLastAssetInBatch(appAssetList, "Finished processing the app asset batch ending with asset id: {0}");
			return list;
		}

		// Token: 0x06004336 RID: 17206 RVA: 0x00213858 File Offset: 0x00211A58
		protected override void SetUpdateFlag(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase)
		{
			SprocWrappers.SetUpdateAvailableOnAppsList(contentDatabase.SqlSession, appList);
		}

		// Token: 0x06004337 RID: 17207 RVA: 0x00213868 File Offset: 0x00211A68
		protected override void SetAppStates(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase)
		{
			SprocWrappers.SetStatesOnAppsList(contentDatabase.SqlSession, appList);
			IList<SPAppInstance> appInstancesForDisabledAppByAppsList = SprocWrappers.GetAppInstancesForDisabledAppByAppsList(contentDatabase.SqlSession, appList, Thread.CurrentThread.CurrentUICulture.LCID, true);
			foreach (SPAppInstance spappInstance in appInstancesForDisabledAppByAppsList)
			{
				try
				{
					spappInstance.SuperuserDisable(SPAppDisableAuthority.Marketplace, contentDatabase);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2450058U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The app instance with id {0} cannot be disabled. Details: {1}", new object[] { spappInstance.Id, ex.Message });
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
			IList<SPAppInstance> appInstancesForDisabledAppByAppsList2 = SprocWrappers.GetAppInstancesForDisabledAppByAppsList(contentDatabase.SqlSession, appList, Thread.CurrentThread.CurrentUICulture.LCID, false);
			foreach (SPAppInstance spappInstance2 in appInstancesForDisabledAppByAppsList2)
			{
				try
				{
					spappInstance2.Uninstall();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2450059U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The app instance with id {0} cannot be removed as part of the app revocation process. Details: {1}", new object[] { spappInstance2.Id, ex2.Message });
					if (MarketplaceUtilities.IsCriticalException(ex2))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06004338 RID: 17208 RVA: 0x002139E8 File Offset: 0x00211BE8
		private static void LogLastAssetInBatch(List<IAppAsset> assetList, string message)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium))
			{
				MarketplaceAsset marketplaceAsset = assetList[assetList.Count - 1] as MarketplaceAsset;
				ULS.SendTraceTag(2430539U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, message, new object[] { marketplaceAsset.AssetId });
			}
		}

		// Token: 0x04002AD8 RID: 10968
		private List<SPAppAssetInSPContentDatabase> appIdReaders;
	}
}
