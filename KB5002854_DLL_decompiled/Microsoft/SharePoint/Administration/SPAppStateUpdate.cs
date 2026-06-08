using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPAppStateUpdate
{
	protected enum SPAppStateAction
	{
		SetStates = 1,
		Upgrade
	}

	private const int MaxWebQueryDispatchCount = 100;

	private List<SPContentDatabase> contentDatabases;

	protected int MaxDatabaseReadRowLimit { get; private set; }

	protected int MaxDatabaseWriteRowLimit { get; private set; }

	protected List<SPContentDatabase> ContentDatabases
	{
		get
		{
			if (contentDatabases == null)
			{
				contentDatabases = GetAllContentDatabases();
			}
			return contentDatabases;
		}
	}

	protected abstract List<SPAppAssetInSPContentDatabase> AppAssetReaders { get; }

	public AppStateSyncSuccessState SyncAppState(bool isDisableListSyncEnabled)
	{
		using (new SPMonitoredScope("SPAppStateUpdate.SyncAppState"))
		{
			AppStateSyncSuccessState appStateSyncSuccessState = new AppStateSyncSuccessState();
			ULS.SendTraceTag(905292u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Sharepoint app state query timer job is triggered.");
			if (ContentDatabases.Count < 100)
			{
				MaxDatabaseReadRowLimit = 2000;
			}
			else
			{
				MaxDatabaseReadRowLimit = 500;
			}
			MaxDatabaseWriteRowLimit = 2000;
			ULS.SendTraceTag(905293u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Total number of content databases in SPFarm : {0}", new object[1] { contentDatabases.Count }));
			appStateSyncSuccessState = GetAppStateInformation(isDisableListSyncEnabled);
			if (appStateSyncSuccessState.AtLeastOneAppStateQueryFailed)
			{
				ULS.SendTraceTag(1664908u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Sharepoint app state query timer job encountered SharePoint Store web service query errors.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryFailureMessage"));
			}
			if (appStateSyncSuccessState.AtLeastOneDatabaseReadWriteFailed)
			{
				ULS.SendTraceTag(2462729u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Sharepoint app state query timer job encountered database read/write errors.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateReadWriteFailureMessage"));
			}
			ULS.SendTraceTag(905294u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Sharepoint app state query timer job completed successfully.");
			return appStateSyncSuccessState;
		}
	}

	private static List<SPContentDatabase> GetAllContentDatabases()
	{
		try
		{
			Dictionary<Guid, SPContentDatabase> dictionary = new Dictionary<Guid, SPContentDatabase>();
			SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(SPFarm.LocalOrThrow);
			foreach (SPWebService item in sPWebServiceCollection)
			{
				foreach (SPWebApplication webApplication in item.WebApplications)
				{
					foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
					{
						if (contentDatabase != null && !dictionary.ContainsKey(contentDatabase.Id))
						{
							dictionary.Add(contentDatabase.Id, contentDatabase);
						}
					}
				}
			}
			return new List<SPContentDatabase>(dictionary.Values);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2462730u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppStateUpdate.GetAllContentDatabases() threw an exception: ", ex.Message);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppStateUpdateLocalFailure"), ex);
		}
	}

	protected AppStateSyncSuccessState GetAppStateInformation(bool isDisableListSyncEnabled)
	{
		AppStateSyncSuccessState appStateSyncSuccessState = new AppStateSyncSuccessState();
		List<AppStateAssetInfo> list = new List<AppStateAssetInfo>();
		List<AppStateAssetInfo> list2 = new List<AppStateAssetInfo>();
		bool flag = false;
		while (!flag)
		{
			List<IAppAsset> list3 = new List<IAppAsset>();
			while (list3.Count != 100)
			{
				IAppAsset appAsset = null;
				List<SPAppAssetInSPContentDatabase> list4 = new List<SPAppAssetInSPContentDatabase>();
				foreach (SPAppAssetInSPContentDatabase appAssetReader in AppAssetReaders)
				{
					IAppAsset minAsset = appAssetReader.GetMinAsset();
					if (minAsset != null)
					{
						if (appAsset == null)
						{
							appAsset = minAsset;
						}
						int num = minAsset.CompareTo(appAsset);
						if (num == 0)
						{
							list4.Add(appAssetReader);
						}
						else if (num < 0)
						{
							appAsset = minAsset;
							list4.Clear();
							list4.Add(appAssetReader);
						}
					}
				}
				if (appAsset == null)
				{
					flag = true;
					break;
				}
				list3.Add(appAsset);
				foreach (SPAppAssetInSPContentDatabase item in list4)
				{
					item.DeleteMinAssetIdValue(appAsset);
				}
			}
			if (list3.Count == 0)
			{
				continue;
			}
			List<AppStateAssetInfo> appStateInfoList = GetAppStateInfoList(list3);
			if (appStateInfoList == null)
			{
				appStateSyncSuccessState.AtLeastOneAppStateQueryFailed = true;
				continue;
			}
			foreach (AppStateAssetInfo item2 in appStateInfoList)
			{
				list2.Add(item2);
				if (list2.Count == MaxDatabaseWriteRowLimit)
				{
					UpdateSPContentDatabases(list2, SPAppStateAction.Upgrade, appStateSyncSuccessState);
				}
				if (isDisableListSyncEnabled || (item2.State != AppState.Killed && item2.State != AppState.Undefined))
				{
					list.Add(item2);
					if (list.Count == MaxDatabaseWriteRowLimit)
					{
						UpdateSPContentDatabases(list, SPAppStateAction.SetStates, appStateSyncSuccessState);
					}
				}
			}
		}
		foreach (SPAppAssetInSPContentDatabase appAssetReader2 in AppAssetReaders)
		{
			if (appAssetReader2.IsErrorObserved)
			{
				appStateSyncSuccessState.AtLeastOneDatabaseReadWriteFailed = true;
			}
		}
		UpdateSPContentDatabases(list, SPAppStateAction.SetStates, appStateSyncSuccessState);
		UpdateSPContentDatabases(list2, SPAppStateAction.Upgrade, appStateSyncSuccessState);
		return appStateSyncSuccessState;
	}

	protected void UpdateSPContentDatabases(List<AppStateAssetInfo> appList, SPAppStateAction action, AppStateSyncSuccessState successState)
	{
		using (new SPMonitoredScope("SPAppStateUpdate.UpdateSPContentDatabases"))
		{
			if (appList.Count == 0)
			{
				return;
			}
			foreach (SPContentDatabase contentDatabase in ContentDatabases)
			{
				ULS.SendTraceTag(905295u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Update '{0}' content database tables with '{1}' information. Total number of distinct apps updated : '{2}'.", new object[3]
				{
					contentDatabase.Name,
					action,
					appList?.Count ?? 0
				}));
				try
				{
					switch (action)
					{
					case SPAppStateAction.SetStates:
						SetAppStates(appList, contentDatabase);
						break;
					case SPAppStateAction.Upgrade:
						SetUpdateFlag(appList, contentDatabase);
						break;
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(905296u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0} update failed on content database Id : {1}, Name : {2}. Exception : {3}", action, contentDatabase.Id, contentDatabase.Name, ex.Message));
					successState.AtLeastOneDatabaseReadWriteFailed = true;
				}
			}
			appList.Clear();
		}
	}

	protected abstract void SetUpdateFlag(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase);

	protected abstract void SetAppStates(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase);

	protected abstract List<AppStateAssetInfo> GetAppStateInfoList(List<IAppAsset> resultSet);
}
