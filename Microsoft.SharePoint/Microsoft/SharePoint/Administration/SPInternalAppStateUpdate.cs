using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006A6 RID: 1702
	internal class SPInternalAppStateUpdate : SPAppStateUpdate
	{
		// Token: 0x06004304 RID: 17156 RVA: 0x00212E44 File Offset: 0x00211044
		internal SPInternalAppStateUpdate()
			: this(new SPCorporateCatalogProxy())
		{
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x00212E51 File Offset: 0x00211051
		internal SPInternalAppStateUpdate(ISPCorporateCatalogProxy corporateCatalogProxy)
		{
			this.corporateCatalogProxy = corporateCatalogProxy;
		}

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06004306 RID: 17158 RVA: 0x00212E84 File Offset: 0x00211084
		protected override List<SPAppAssetInSPContentDatabase> AppAssetReaders
		{
			get
			{
				if (this.appAssetReaders == null)
				{
					this.appAssetReaders = new List<SPAppAssetInSPContentDatabase>();
					foreach (SPContentDatabase spcontentDatabase in base.ContentDatabases)
					{
						SPInternalAppAssetInSPContentDatabase spinternalAppAssetInSPContentDatabase = new SPInternalAppAssetInSPContentDatabase(spcontentDatabase, base.MaxDatabaseReadRowLimit);
						this.appAssetReaders.Add(spinternalAppAssetInSPContentDatabase);
					}
				}
				return this.appAssetReaders;
			}
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x00212F04 File Offset: 0x00211104
		private bool ShouldFetchMore(InternalAppAsset internalAppAsset)
		{
			if (this.currentSubscriptionId == Guid.Empty && internalAppAsset.SubscriptionId == Guid.Empty)
			{
				return this.currentWebApplicationId.CompareTo(internalAppAsset.WebApplicationId) < 0;
			}
			return InternalAppAsset.CompareSubscriptionId(this.currentSubscriptionId, internalAppAsset.SubscriptionId) < 0;
		}

		// Token: 0x06004308 RID: 17160 RVA: 0x00212F60 File Offset: 0x00211160
		private InternalAppStateInfo GetAppStateInfo(InternalAppAsset appAsset)
		{
			InternalAppStateInfo internalAppStateInfo = null;
			if (appAsset == null)
			{
				return internalAppStateInfo;
			}
			if (this.ShouldFetchMore(appAsset))
			{
				this.currentSubscriptionId = appAsset.SubscriptionId;
				this.currentWebApplicationId = appAsset.WebApplicationId;
				this.allAppStateInfoCollection = this.GetAppStateInfoList();
			}
			while (this.allAppStateInfoCollection.Count > 0)
			{
				InternalAppStateInfo internalAppStateInfo2 = this.allAppStateInfoCollection[0];
				InternalAppAsset internalAppAsset = new InternalAppAsset(internalAppStateInfo2.ProductIdAsGuid, internalAppStateInfo2.WebApplicationId, internalAppStateInfo2.SubscriptionId);
				int num = internalAppAsset.CompareTo(appAsset);
				if (num > 0)
				{
					break;
				}
				this.allAppStateInfoCollection.RemoveAt(0);
				if (num == 0)
				{
					internalAppStateInfo = internalAppStateInfo2;
					break;
				}
			}
			if (internalAppStateInfo == null)
			{
				internalAppStateInfo = new InternalAppStateInfo(appAsset.ProductId, appAsset.WebApplicationId, appAsset.SubscriptionId, new Version(0, 0, 0, 0), AppState.Undefined);
			}
			return internalAppStateInfo;
		}

		// Token: 0x06004309 RID: 17161 RVA: 0x0021301C File Offset: 0x0021121C
		private List<InternalAppStateInfo> GetAppStateInfoList()
		{
			List<InternalAppStateInfo> list = this.corporateCatalogProxy.GetAppStateInfoCollection(this.currentWebApplicationId, this.currentSubscriptionId);
			if (list == null)
			{
				list = new List<InternalAppStateInfo>();
			}
			return list;
		}

		// Token: 0x0600430A RID: 17162 RVA: 0x0021304C File Offset: 0x0021124C
		protected override List<AppStateAssetInfo> GetAppStateInfoList(List<IAppAsset> assetList)
		{
			SPInternalAppStateUpdate.LogLastAssetInBatch(assetList, "Starting processing the app asset batch ending with asset: SubscriptionId : {0}, WebApplicationId: {1}, ProductId: {2}");
			List<AppStateAssetInfo> list = new List<AppStateAssetInfo>();
			foreach (IAppAsset appAsset in assetList)
			{
				InternalAppAsset internalAppAsset = appAsset as InternalAppAsset;
				if (internalAppAsset != null)
				{
					InternalAppStateInfo appStateInfo = this.GetAppStateInfo(internalAppAsset);
					list.Add(appStateInfo);
				}
			}
			SPInternalAppStateUpdate.LogLastAssetInBatch(assetList, "Finished processing the app asset batch ending with asset: SubscriptionId : {0}, WebApplicationId: {1}, ProductId: {2}");
			return list;
		}

		// Token: 0x0600430B RID: 17163 RVA: 0x002130CC File Offset: 0x002112CC
		protected override void SetAppStates(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase)
		{
		}

		// Token: 0x0600430C RID: 17164 RVA: 0x002130D0 File Offset: 0x002112D0
		protected override void SetUpdateFlag(List<AppStateAssetInfo> appStateInfoList, SPContentDatabase contentDatabase)
		{
			List<InternalAppStateInfo> list = new List<InternalAppStateInfo>();
			Guid id = contentDatabase.WebApplication.Id;
			foreach (AppStateAssetInfo appStateAssetInfo in appStateInfoList)
			{
				InternalAppStateInfo internalAppStateInfo = appStateAssetInfo as InternalAppStateInfo;
				if (internalAppStateInfo != null && (!(internalAppStateInfo.SubscriptionId == Guid.Empty) || !(internalAppStateInfo.WebApplicationId != id)))
				{
					list.Add(internalAppStateInfo);
				}
			}
			if (list.Count > 0)
			{
				SprocWrappers.SetUpdateAvailableOnInternalAppsList(contentDatabase.SqlSession, list);
			}
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x00213170 File Offset: 0x00211370
		private static void LogLastAssetInBatch(List<IAppAsset> assetList, string message)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium))
			{
				InternalAppAsset internalAppAsset = assetList[assetList.Count - 1] as InternalAppAsset;
				ULS.SendTraceTag(2430537U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, message, new object[] { internalAppAsset.SubscriptionId, internalAppAsset.WebApplicationId, internalAppAsset.ProductId });
			}
		}

		// Token: 0x04002AC6 RID: 10950
		private List<SPAppAssetInSPContentDatabase> appAssetReaders;

		// Token: 0x04002AC7 RID: 10951
		private List<InternalAppStateInfo> allAppStateInfoCollection = new List<InternalAppStateInfo>();

		// Token: 0x04002AC8 RID: 10952
		private ISPCorporateCatalogProxy corporateCatalogProxy;

		// Token: 0x04002AC9 RID: 10953
		private Guid currentWebApplicationId = Guid.Empty;

		// Token: 0x04002ACA RID: 10954
		private Guid currentSubscriptionId = Guid.Empty;
	}
}
