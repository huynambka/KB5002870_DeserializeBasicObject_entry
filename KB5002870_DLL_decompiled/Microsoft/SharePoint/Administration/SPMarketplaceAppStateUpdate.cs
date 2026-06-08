using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPMarketplaceAppStateUpdate : SPAppStateUpdate
{
	private List<SPAppAssetInSPContentDatabase> appIdReaders;

	protected override List<SPAppAssetInSPContentDatabase> AppAssetReaders
	{
		get
		{
			if (appIdReaders == null)
			{
				appIdReaders = new List<SPAppAssetInSPContentDatabase>();
				foreach (SPContentDatabase contentDatabase in base.ContentDatabases)
				{
					SPMarketplaceAppAssetInSPContentDatabase item = new SPMarketplaceAppAssetInSPContentDatabase(contentDatabase, base.MaxDatabaseReadRowLimit);
					appIdReaders.Add(item);
				}
			}
			return appIdReaders;
		}
	}

	protected override List<AppStateAssetInfo> GetAppStateInfoList(List<IAppAsset> appAssetList)
	{
		LogLastAssetInBatch(appAssetList, "Starting processing the app asset batch ending with asset id: {0}");
		List<AppStateAssetInfo> assets = null;
		List<MarketplaceAsset> list = new List<MarketplaceAsset>();
		foreach (IAppAsset appAsset in appAssetList)
		{
			if (appAsset is MarketplaceAsset item)
			{
				list.Add(item);
			}
		}
		OfficeProxy.GetAppState(list, out assets);
		LogLastAssetInBatch(appAssetList, "Finished processing the app asset batch ending with asset id: {0}");
		return assets;
	}

	protected override void SetUpdateFlag(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase)
	{
		SprocWrappers.SetUpdateAvailableOnAppsList(contentDatabase.SqlSession, appList);
	}

	protected override void SetAppStates(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase)
	{
		SprocWrappers.SetStatesOnAppsList(contentDatabase.SqlSession, appList);
		IList<SPAppInstance> appInstancesForDisabledAppByAppsList = SprocWrappers.GetAppInstancesForDisabledAppByAppsList(contentDatabase.SqlSession, appList, Thread.CurrentThread.CurrentUICulture.LCID, getInstancesReadyToDisable: true);
		foreach (SPAppInstance item in appInstancesForDisabledAppByAppsList)
		{
			try
			{
				item.SuperuserDisable(SPAppDisableAuthority.Marketplace, contentDatabase);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2450058u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The app instance with id {0} cannot be disabled. Details: {1}", item.Id, ex.Message);
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}
		IList<SPAppInstance> appInstancesForDisabledAppByAppsList2 = SprocWrappers.GetAppInstancesForDisabledAppByAppsList(contentDatabase.SqlSession, appList, Thread.CurrentThread.CurrentUICulture.LCID, getInstancesReadyToDisable: false);
		foreach (SPAppInstance item2 in appInstancesForDisabledAppByAppsList2)
		{
			try
			{
				item2.Uninstall();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2450059u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The app instance with id {0} cannot be removed as part of the app revocation process. Details: {1}", item2.Id, ex2.Message);
				if (MarketplaceUtilities.IsCriticalException(ex2))
				{
					throw;
				}
			}
		}
	}

	private static void LogLastAssetInBatch(List<IAppAsset> assetList, string message)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium))
		{
			MarketplaceAsset marketplaceAsset = assetList[assetList.Count - 1] as MarketplaceAsset;
			ULS.SendTraceTag(2430539u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, message, marketplaceAsset.AssetId);
		}
	}
}
