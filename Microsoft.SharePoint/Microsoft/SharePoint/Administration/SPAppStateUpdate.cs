using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000687 RID: 1671
	internal abstract class SPAppStateUpdate
	{
		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x060041DC RID: 16860 RVA: 0x0020D4EA File Offset: 0x0020B6EA
		// (set) Token: 0x060041DD RID: 16861 RVA: 0x0020D4F2 File Offset: 0x0020B6F2
		private protected int MaxDatabaseReadRowLimit { protected get; private set; }

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x060041DE RID: 16862 RVA: 0x0020D4FB File Offset: 0x0020B6FB
		// (set) Token: 0x060041DF RID: 16863 RVA: 0x0020D503 File Offset: 0x0020B703
		private protected int MaxDatabaseWriteRowLimit { protected get; private set; }

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x060041E0 RID: 16864 RVA: 0x0020D50C File Offset: 0x0020B70C
		protected List<SPContentDatabase> ContentDatabases
		{
			get
			{
				if (this.contentDatabases == null)
				{
					this.contentDatabases = SPAppStateUpdate.GetAllContentDatabases();
				}
				return this.contentDatabases;
			}
		}

		// Token: 0x060041E1 RID: 16865 RVA: 0x0020D528 File Offset: 0x0020B728
		public AppStateSyncSuccessState SyncAppState(bool isDisableListSyncEnabled)
		{
			AppStateSyncSuccessState appStateSyncSuccessState2;
			using (new SPMonitoredScope("SPAppStateUpdate.SyncAppState"))
			{
				AppStateSyncSuccessState appStateSyncSuccessState = new AppStateSyncSuccessState();
				ULS.SendTraceTag(905292U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Sharepoint app state query timer job is triggered.");
				if (this.ContentDatabases.Count < 100)
				{
					this.MaxDatabaseReadRowLimit = 2000;
				}
				else
				{
					this.MaxDatabaseReadRowLimit = 500;
				}
				this.MaxDatabaseWriteRowLimit = 2000;
				ULS.SendTraceTag(905293U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Total number of content databases in SPFarm : {0}", new object[] { this.contentDatabases.Count }));
				appStateSyncSuccessState = this.GetAppStateInformation(isDisableListSyncEnabled);
				if (appStateSyncSuccessState.AtLeastOneAppStateQueryFailed)
				{
					ULS.SendTraceTag(1664908U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Sharepoint app state query timer job encountered SharePoint Store web service query errors.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryFailureMessage", new object[0]));
				}
				if (appStateSyncSuccessState.AtLeastOneDatabaseReadWriteFailed)
				{
					ULS.SendTraceTag(2462729U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Sharepoint app state query timer job encountered database read/write errors.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateReadWriteFailureMessage", new object[0]));
				}
				ULS.SendTraceTag(905294U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Sharepoint app state query timer job completed successfully.");
				appStateSyncSuccessState2 = appStateSyncSuccessState;
			}
			return appStateSyncSuccessState2;
		}

		// Token: 0x060041E2 RID: 16866 RVA: 0x0020D684 File Offset: 0x0020B884
		private static List<SPContentDatabase> GetAllContentDatabases()
		{
			List<SPContentDatabase> list;
			try
			{
				Dictionary<Guid, SPContentDatabase> dictionary = new Dictionary<Guid, SPContentDatabase>();
				SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(SPFarm.LocalOrThrow);
				foreach (SPWebService spwebService in spwebServiceCollection)
				{
					foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
					{
						foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
						{
							if (spcontentDatabase != null && !dictionary.ContainsKey(spcontentDatabase.Id))
							{
								dictionary.Add(spcontentDatabase.Id, spcontentDatabase);
							}
						}
					}
				}
				list = new List<SPContentDatabase>(dictionary.Values);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2462730U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "SPAppStateUpdate.GetAllContentDatabases() threw an exception: ", new object[] { ex.Message });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppStateUpdateLocalFailure", new object[0]), ex);
			}
			return list;
		}

		// Token: 0x060041E3 RID: 16867 RVA: 0x0020D7E8 File Offset: 0x0020B9E8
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
					foreach (SPAppAssetInSPContentDatabase spappAssetInSPContentDatabase in this.AppAssetReaders)
					{
						IAppAsset minAsset = spappAssetInSPContentDatabase.GetMinAsset();
						if (minAsset != null)
						{
							if (appAsset == null)
							{
								appAsset = minAsset;
							}
							int num = minAsset.CompareTo(appAsset);
							if (num == 0)
							{
								list4.Add(spappAssetInSPContentDatabase);
							}
							else if (num < 0)
							{
								appAsset = minAsset;
								list4.Clear();
								list4.Add(spappAssetInSPContentDatabase);
							}
						}
					}
					if (appAsset == null)
					{
						flag = true;
						break;
					}
					list3.Add(appAsset);
					foreach (SPAppAssetInSPContentDatabase spappAssetInSPContentDatabase2 in list4)
					{
						spappAssetInSPContentDatabase2.DeleteMinAssetIdValue(appAsset);
					}
				}
				if (list3.Count != 0)
				{
					List<AppStateAssetInfo> appStateInfoList = this.GetAppStateInfoList(list3);
					if (appStateInfoList == null)
					{
						appStateSyncSuccessState.AtLeastOneAppStateQueryFailed = true;
					}
					else
					{
						foreach (AppStateAssetInfo appStateAssetInfo in appStateInfoList)
						{
							list2.Add(appStateAssetInfo);
							if (list2.Count == this.MaxDatabaseWriteRowLimit)
							{
								this.UpdateSPContentDatabases(list2, SPAppStateUpdate.SPAppStateAction.Upgrade, appStateSyncSuccessState);
							}
							if (isDisableListSyncEnabled || (appStateAssetInfo.State != AppState.Killed && appStateAssetInfo.State != AppState.Undefined))
							{
								list.Add(appStateAssetInfo);
								if (list.Count == this.MaxDatabaseWriteRowLimit)
								{
									this.UpdateSPContentDatabases(list, SPAppStateUpdate.SPAppStateAction.SetStates, appStateSyncSuccessState);
								}
							}
						}
					}
				}
			}
			foreach (SPAppAssetInSPContentDatabase spappAssetInSPContentDatabase3 in this.AppAssetReaders)
			{
				if (spappAssetInSPContentDatabase3.IsErrorObserved)
				{
					appStateSyncSuccessState.AtLeastOneDatabaseReadWriteFailed = true;
				}
			}
			this.UpdateSPContentDatabases(list, SPAppStateUpdate.SPAppStateAction.SetStates, appStateSyncSuccessState);
			this.UpdateSPContentDatabases(list2, SPAppStateUpdate.SPAppStateAction.Upgrade, appStateSyncSuccessState);
			return appStateSyncSuccessState;
		}

		// Token: 0x060041E4 RID: 16868 RVA: 0x0020DA28 File Offset: 0x0020BC28
		protected void UpdateSPContentDatabases(List<AppStateAssetInfo> appList, SPAppStateUpdate.SPAppStateAction action, AppStateSyncSuccessState successState)
		{
			using (new SPMonitoredScope("SPAppStateUpdate.UpdateSPContentDatabases"))
			{
				if (appList.Count != 0)
				{
					foreach (SPContentDatabase spcontentDatabase in this.ContentDatabases)
					{
						ULS.SendTraceTag(905295U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Update '{0}' content database tables with '{1}' information. Total number of distinct apps updated : '{2}'.", new object[]
						{
							spcontentDatabase.Name,
							action,
							(appList == null) ? 0 : appList.Count
						}));
						try
						{
							switch (action)
							{
							case SPAppStateUpdate.SPAppStateAction.SetStates:
								this.SetAppStates(appList, spcontentDatabase);
								break;
							case SPAppStateUpdate.SPAppStateAction.Upgrade:
								this.SetUpdateFlag(appList, spcontentDatabase);
								break;
							}
						}
						catch (SqlException ex)
						{
							ULS.SendTraceTag(905296U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0} update failed on content database Id : {1}, Name : {2}. Exception : {3}", new object[] { action, spcontentDatabase.Id, spcontentDatabase.Name, ex.Message }));
							successState.AtLeastOneDatabaseReadWriteFailed = true;
						}
					}
					appList.Clear();
				}
			}
		}

		// Token: 0x060041E5 RID: 16869
		protected abstract void SetUpdateFlag(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase);

		// Token: 0x060041E6 RID: 16870
		protected abstract void SetAppStates(List<AppStateAssetInfo> appList, SPContentDatabase contentDatabase);

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x060041E7 RID: 16871
		protected abstract List<SPAppAssetInSPContentDatabase> AppAssetReaders { get; }

		// Token: 0x060041E8 RID: 16872
		protected abstract List<AppStateAssetInfo> GetAppStateInfoList(List<IAppAsset> resultSet);

		// Token: 0x04002A60 RID: 10848
		private const int MaxWebQueryDispatchCount = 100;

		// Token: 0x04002A61 RID: 10849
		private List<SPContentDatabase> contentDatabases;

		// Token: 0x02000688 RID: 1672
		protected enum SPAppStateAction
		{
			// Token: 0x04002A65 RID: 10853
			SetStates = 1,
			// Token: 0x04002A66 RID: 10854
			Upgrade
		}
	}
}
