using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Administration;

internal class SPInternalAppStateUpdate : SPAppStateUpdate
{
	private List<SPAppAssetInSPContentDatabase> appAssetReaders;

	private List<InternalAppStateInfo> allAppStateInfoCollection = new List<InternalAppStateInfo>();

	private ISPCorporateCatalogProxy corporateCatalogProxy;

	private Guid currentWebApplicationId = Guid.Empty;

	private Guid currentSubscriptionId = Guid.Empty;

	protected override List<SPAppAssetInSPContentDatabase> AppAssetReaders
	{
		get
		{
			if (appAssetReaders == null)
			{
				appAssetReaders = new List<SPAppAssetInSPContentDatabase>();
				foreach (SPContentDatabase contentDatabase in base.ContentDatabases)
				{
					SPInternalAppAssetInSPContentDatabase item = new SPInternalAppAssetInSPContentDatabase(contentDatabase, base.MaxDatabaseReadRowLimit);
					appAssetReaders.Add(item);
				}
			}
			return appAssetReaders;
		}
	}

	internal SPInternalAppStateUpdate()
		: this(new SPCorporateCatalogProxy())
	{
	}

	internal SPInternalAppStateUpdate(ISPCorporateCatalogProxy corporateCatalogProxy)
	{
		this.corporateCatalogProxy = corporateCatalogProxy;
	}

	private bool ShouldFetchMore(InternalAppAsset internalAppAsset)
	{
		if (currentSubscriptionId == Guid.Empty && internalAppAsset.SubscriptionId == Guid.Empty)
		{
			return currentWebApplicationId.CompareTo(internalAppAsset.WebApplicationId) < 0;
		}
		return InternalAppAsset.CompareSubscriptionId(currentSubscriptionId, internalAppAsset.SubscriptionId) < 0;
	}

	private InternalAppStateInfo GetAppStateInfo(InternalAppAsset appAsset)
	{
		InternalAppStateInfo internalAppStateInfo = null;
		if (appAsset == null)
		{
			return internalAppStateInfo;
		}
		if (ShouldFetchMore(appAsset))
		{
			currentSubscriptionId = appAsset.SubscriptionId;
			currentWebApplicationId = appAsset.WebApplicationId;
			allAppStateInfoCollection = GetAppStateInfoList();
		}
		while (allAppStateInfoCollection.Count > 0)
		{
			InternalAppStateInfo internalAppStateInfo2 = allAppStateInfoCollection[0];
			InternalAppAsset internalAppAsset = new InternalAppAsset(internalAppStateInfo2.ProductIdAsGuid, internalAppStateInfo2.WebApplicationId, internalAppStateInfo2.SubscriptionId);
			int num = internalAppAsset.CompareTo(appAsset);
			if (num > 0)
			{
				break;
			}
			allAppStateInfoCollection.RemoveAt(0);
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

	private List<InternalAppStateInfo> GetAppStateInfoList()
	{
		List<InternalAppStateInfo> list = corporateCatalogProxy.GetAppStateInfoCollection(currentWebApplicationId, currentSubscriptionId);
		if (list == null)
		{
			list = new List<InternalAppStateInfo>();
		}
		return list;
	}

	protected override List<AppStateAssetInfo> GetAppStateInfoList(List<IAppAsset> assetList)
	{
		LogLastAssetInBatch(assetList, "Starting processing the app asset batch ending with asset: SubscriptionId : {0}, WebApplicationId: {1}, ProductId: {2}");
		List<AppStateAssetInfo> list = new List<AppStateAssetInfo>();
		foreach (IAppAsset asset in assetList)
		{
			if (asset is InternalAppAsset appAsset)
			{
				InternalAppStateInfo appStateInfo = GetAppStateInfo(appAsset);
				list.Add(appStateInfo);
			}
		}
		LogLastAssetInBatch(assetList, "Finished processing the app asset batch ending with asset: SubscriptionId : {0}, WebApplicationId: {1}, ProductId: {2}");
		return list;
	}

	protected override void SetAppStates(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase)
	{
	}

	protected override void SetUpdateFlag(List<AppStateAssetInfo> appStateInfoList, SPContentDatabase contentDatabase)
	{
		List<InternalAppStateInfo> list = new List<InternalAppStateInfo>();
		Guid id = contentDatabase.WebApplication.Id;
		foreach (AppStateAssetInfo appStateInfo in appStateInfoList)
		{
			if (appStateInfo is InternalAppStateInfo internalAppStateInfo && (!(internalAppStateInfo.SubscriptionId == Guid.Empty) || !(internalAppStateInfo.WebApplicationId != id)))
			{
				list.Add(internalAppStateInfo);
			}
		}
		if (list.Count > 0)
		{
			SprocWrappers.SetUpdateAvailableOnInternalAppsList(contentDatabase.SqlSession, list);
		}
	}

	private static void LogLastAssetInBatch(List<IAppAsset> assetList, string message)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium))
		{
			InternalAppAsset internalAppAsset = assetList[assetList.Count - 1] as InternalAppAsset;
			ULS.SendTraceTag(2430537u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, message, internalAppAsset.SubscriptionId, internalAppAsset.WebApplicationId, internalAppAsset.ProductId);
		}
	}
}
