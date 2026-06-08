using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000683 RID: 1667
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("F92EED94-735C-4FC8-A8D5-7CDF73A01E3B")]
	internal sealed class SPAppStateQueryJobDefinition : SPPausableJobDefinition
	{
		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x060041AE RID: 16814 RVA: 0x0020C639 File Offset: 0x0020A839
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryJobTitle", new object[0]);
			}
		}

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x060041AF RID: 16815 RVA: 0x0020C650 File Offset: 0x0020A850
		internal SPAppStateTimerJobSettings TimerJobData
		{
			get
			{
				return this.timerJobData;
			}
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x060041B0 RID: 16816 RVA: 0x0020C658 File Offset: 0x0020A858
		internal SPAppStateTimerJobState TimerJobState
		{
			get
			{
				return this.timerJobState;
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x060041B1 RID: 16817 RVA: 0x0020C660 File Offset: 0x0020A860
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryJobDescription", new object[0]);
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x060041B2 RID: 16818 RVA: 0x0020C678 File Offset: 0x0020A878
		private bool IsAppStateOverdue
		{
			get
			{
				DateTime lastAppStateSyncTime = this.TimerJobState.LastAppStateSyncTime;
				DateTime dateTime = this.timerJobState.LastAppStateSyncTime.AddHours((double)this.timerJobData.AppStateTimeInterval);
				return DateTime.Compare(dateTime, DateTime.UtcNow) <= 0;
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x060041B3 RID: 16819 RVA: 0x0020C6C4 File Offset: 0x0020A8C4
		private bool IsFastRevokeOverdue
		{
			get
			{
				DateTime lastFastAppRevokeSyncTime = this.TimerJobState.LastFastAppRevokeSyncTime;
				DateTime dateTime = this.timerJobState.LastFastAppRevokeSyncTime.AddHours((double)this.timerJobData.FastRevocationTimeInterval);
				return DateTime.Compare(dateTime, DateTime.UtcNow) <= 0;
			}
		}

		// Token: 0x060041B4 RID: 16820 RVA: 0x0020C70E File Offset: 0x0020A90E
		public SPAppStateQueryJobDefinition()
		{
		}

		// Token: 0x060041B5 RID: 16821 RVA: 0x0020C718 File Offset: 0x0020A918
		public SPAppStateQueryJobDefinition(string name)
			: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			this.timerJobData = new SPAppStateTimerJobSettings(SPFarm.Local.TimerService, 24, 6, true);
			this.timerJobState = new SPAppStateTimerJobState(SPFarm.Local.TimerService);
		}

		// Token: 0x060041B6 RID: 16822 RVA: 0x0020C766 File Offset: 0x0020A966
		public override void Delete()
		{
			base.Delete();
			if (this.timerJobData != null)
			{
				this.timerJobData.Delete();
			}
			if (this.timerJobState != null)
			{
				this.timerJobState.Delete();
			}
		}

		// Token: 0x060041B7 RID: 16823 RVA: 0x0020C7A0 File Offset: 0x0020A9A0
		public override void Update()
		{
			if (this.timerJobData != null)
			{
				this.timerJobData.Update();
			}
			if (this.timerJobState != null)
			{
				this.timerJobState.Update();
			}
			base.Update();
		}

		// Token: 0x060041B8 RID: 16824 RVA: 0x0020C7DC File Offset: 0x0020A9DC
		public override void Execute(SPJobState jobState)
		{
			try
			{
				SPMarketplaceSettings.CheckMarketplaceConnection();
			}
			catch (SPException)
			{
				ULS.SendTraceTag(2462726U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Public SharePoint Store is currently turned off. Renewal of existing licenses is suspended until the SharePoint Store is activated.");
				this.TimerJobState.NumberOfSubsequentFastRevocationFailures = 0;
				this.TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
				this.TimerJobState.Update();
				return;
			}
			try
			{
				DateTime utcNow = DateTime.UtcNow;
				if (this.IsAppStateOverdue)
				{
					ULS.SendTraceTag(1893318U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SharePoint app state sync job triggered at {0}. Time interval is set as {1} hours.", new object[]
					{
						utcNow,
						this.timerJobData.AppStateTimeInterval
					}));
					this.PerformAppStateSync();
				}
				else if (this.IsFastRevokeOverdue)
				{
					if (this.TimerJobData.IsDisableListSyncEnabled)
					{
						ULS.SendTraceTag(1893319U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SharePoint fast app revoke state sync job triggered at {0}. Time interval is set as {1} hours.", new object[]
						{
							utcNow,
							this.timerJobData.FastRevocationTimeInterval
						}));
						VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
						IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ClientIdRevocation, new KeyValuePair<string, string>[0]);
						if (expFeature.Enabled)
						{
							this.PerformFastRevokeWithClientIds();
						}
						else
						{
							this.PerformFastRevoke();
						}
					}
				}
				else
				{
					ULS.SendTraceTag(3253380U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Neither app state sync nor fast revoke are overdue");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2762137U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharePoint app state sync job failed. Exception: {0}", new object[] { ex.ToString() }));
				throw;
			}
		}

		// Token: 0x060041B9 RID: 16825 RVA: 0x0020C9AC File Offset: 0x0020ABAC
		internal void PerformFastRevoke()
		{
			this.TimerJobState.LastFastAppRevokeSyncTime = DateTime.UtcNow;
			bool flag;
			try
			{
				flag = this.CheckAndSetRevokedApps();
				this.TimerJobState.NumberOfSubsequentFastRevocationFailures = 0;
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					try
					{
						this.MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, true);
					}
					finally
					{
						throw ex;
					}
				}
				this.MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, true);
				ULS.SendTraceTag(2762136U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharePoint fast app revoke state sync job failed. Exception: {0}", new object[] { ex.ToString() }));
				throw;
			}
			finally
			{
				this.TimerJobState.Update();
			}
			if (flag)
			{
				ULS.SendTraceTag(1893320U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SharePoint fast app revoke state changed, invoking the app state sync job.");
				this.PerformAppStateSync();
				return;
			}
			ULS.SendTraceTag(1893321U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SharePoint fast app revoke state has not changed.");
		}

		// Token: 0x060041BA RID: 16826 RVA: 0x0020CAC0 File Offset: 0x0020ACC0
		internal void PerformFastRevokeWithClientIds()
		{
			this.TimerJobState.LastFastAppRevokeSyncTime = DateTime.UtcNow;
			try
			{
				IEnumerable<AppStateAssetInfo> enumerable;
				IEnumerable<Guid> enumerable2;
				OfficeProxy.GetRevokedAssetsAndPrincipal(out enumerable, out enumerable2);
				if (enumerable2 == null || enumerable == null)
				{
					ULS.SendTraceTag(3253381U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Querying OMEX as part of the PerformFastRevokeWithClientIds job completed with errors.");
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryFailureMessage", new object[0]));
				}
				this.TimerJobState.RevokedClientIds = enumerable2.ToList<Guid>();
				this.TimerJobState.Update();
				this.RevokeClientIds(enumerable2);
				IEnumerable<AppStateAssetInfo> enumerable3 = enumerable.Where<AppStateAssetInfo>((AppStateAssetInfo asset) => !this.timerJobState.RevokedAssets.Contains(asset.Id));
				if (enumerable3.Count<AppStateAssetInfo>() > 0)
				{
					this.PerformAppStateSync();
					this.TimerJobState.RevokedAssets = enumerable.Select<AppStateAssetInfo, string>((AppStateAssetInfo assetInfo) => assetInfo.Id).ToList<string>();
				}
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					try
					{
						this.MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, true);
					}
					finally
					{
						throw ex;
					}
				}
				this.MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, true);
				ULS.SendTraceTag(3253382U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharePoint fast app revoke state sync job failed. Exception: {0}", new object[] { ex.ToString() }));
				throw;
			}
			finally
			{
				this.TimerJobState.Update();
			}
		}

		// Token: 0x060041BB RID: 16827 RVA: 0x0020CC50 File Offset: 0x0020AE50
		private void RevokeClientIds(IEnumerable<Guid> revokedClientIds)
		{
			string text = string.Join<Guid>(", ", revokedClientIds);
			ULS.SendTraceTag(3253383U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Client ids to revoke: {0}", new object[] { text });
			AggregateException ex = null;
			try
			{
				this.RevokeClientIdsFromContentDbs(revokedClientIds);
			}
			catch (AggregateException ex2)
			{
				ex = ex2;
			}
			try
			{
				this.RevokeClientIdsFromAppManagementDbs(revokedClientIds);
			}
			catch (AggregateException ex3)
			{
				if (ex == null)
				{
					ex = ex3;
				}
				else
				{
					ex = new AggregateException(ex3.InnerExceptions.Union<Exception>(ex.InnerExceptions));
				}
			}
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x060041BC RID: 16828 RVA: 0x0020CCEC File Offset: 0x0020AEEC
		private void RevokeClientIdsFromContentDbs(IEnumerable<Guid> revokedClientIds)
		{
			ULS.SendTraceTag(3253384U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Revoking clients ids from the content databases");
			List<Exception> list = new List<Exception>();
			IEnumerable<SPContentDatabase> allProcessableContentDatabases = SPUtility.GetAllProcessableContentDatabases(SPFarm.Local);
			foreach (SPContentDatabase spcontentDatabase in allProcessableContentDatabases)
			{
				try
				{
					using (new SPMonitoredScope("SPAppStateQueryJobDefinition.RevokeClientIds.ContentDbs"))
					{
						ULS.SendTraceTag(6853635U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Revoking clients ids in content database: {0}  {1}", new object[]
						{
							spcontentDatabase.Name,
							spcontentDatabase.Id.ToString("D")
						});
						SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_DisablePrincipals(out tvpArrayOfGuids, new int?(1)))
						{
							foreach (Guid guid in revokedClientIds)
							{
								tvpArrayOfGuids.Add(guid);
							}
							ULS.SendTraceTag(6853636U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Executing sproc to disable principals in [dbo] {0}  {1}", new object[]
							{
								spcontentDatabase.Name,
								spcontentDatabase.Id.ToString("D")
							});
							spcontentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
						}
						if (SPGlobal.IsSPO && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementMinDbAppStateTimerJob))
						{
							using (new SPMonitoredScope("SPAppStateQueryJobDefinition.RevokeClientIds.SingleContentDb"))
							{
								AppManagementServiceApplicationProxy.DisableAppPrincipals(spcontentDatabase, revokedClientIds);
							}
						}
					}
				}
				catch (Exception ex)
				{
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						throw;
					}
					list.Add(ex);
				}
			}
			if (list.Count != 0)
			{
				throw new AggregateException(list);
			}
		}

		// Token: 0x060041BD RID: 16829 RVA: 0x0020CF58 File Offset: 0x0020B158
		private void RevokeClientIdsFromAppManagementDbs(IEnumerable<Guid> revokedClientIds)
		{
			ULS.SendTraceTag(3253385U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Revoking clients ids from the app management databases");
			List<Exception> list = new List<Exception>();
			IEnumerable<string> enumerable = from mapEntry in AppManagementServiceApplicationProxy.GetAll(SPFarm.Local).SelectMany<AppManagementServiceApplicationProxy, SPScaleOutDatabaseMapEntry>((AppManagementServiceApplicationProxy proxy) => proxy.GetScaleOutDatabaseMap())
				select mapEntry.DatabaseConnectionInformation.ConnectionString;
			foreach (string text in enumerable)
			{
				try
				{
					SqlSession sqlSession = new SqlSession(text, null);
					using (new SPMonitoredScope("SPAppStateQueryJobDefinition.RevokeClientIds.AppMngDb"))
					{
						SPStoredProceduresAppMng.tvpArrayOfGuids tvpArrayOfGuids;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_DisablePrincipals(out tvpArrayOfGuids, new int?(1)))
						{
							foreach (Guid guid in revokedClientIds)
							{
								tvpArrayOfGuids.Add(guid);
							}
							sqlSession.ExecuteNonQuery(spsqlCommand);
						}
					}
				}
				catch (Exception ex)
				{
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						throw;
					}
					list.Add(ex);
					continue;
				}
				if (list.Count != 0)
				{
					throw new AggregateException(list);
				}
			}
		}

		// Token: 0x060041BE RID: 16830 RVA: 0x0020D0E8 File Offset: 0x0020B2E8
		internal void PerformAppStateSync()
		{
			this.TimerJobState.LastAppStateSyncTime = DateTime.UtcNow;
			SPAppStateUpdate spappStateUpdate = new SPMarketplaceAppStateUpdate();
			AppStateSyncSuccessState appStateSyncSuccessState = new AppStateSyncSuccessState();
			try
			{
				appStateSyncSuccessState = spappStateUpdate.SyncAppState(this.timerJobData.IsDisableListSyncEnabled);
				this.TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					try
					{
						this.MarkFailureForTelemetry(AppStateJobFailureSource.AppStateSync, false);
					}
					finally
					{
						throw ex;
					}
				}
				this.MarkFailureForTelemetry(AppStateJobFailureSource.AppStateSync, appStateSyncSuccessState.AtLeastOneAppStateQueryFailed);
				throw;
			}
			finally
			{
				this.TimerJobState.Update();
			}
		}

		// Token: 0x060041BF RID: 16831 RVA: 0x0020D18C File Offset: 0x0020B38C
		private void MarkFailureForTelemetry(AppStateJobFailureSource failureSource, bool doesRequireOmexAttention)
		{
			bool flag = false;
			switch (failureSource)
			{
			case AppStateJobFailureSource.FastRevocation:
				flag = ++this.TimerJobState.NumberOfSubsequentFastRevocationFailures >= 3;
				break;
			case AppStateJobFailureSource.AppStateSync:
				flag = ++this.TimerJobState.NumberOfSubsequentAppStateSyncFailures >= 3;
				break;
			}
			if (flag)
			{
				string text;
				if (doesRequireOmexAttention)
				{
					text = "This failure requires on-call engineer attention from both SharePoint and SharePoint Store teams";
				}
				else
				{
					text = "This failure requires on-call engineer attention from SharePoint team";
				}
				switch (failureSource)
				{
				case AppStateJobFailureSource.FastRevocation:
					ULSEvent.eventWSS_FastRevocationTimerJobExecutionFailed.Send(typeof(SPAppStateQueryJobDefinition).FullName, this.TimerJobState.NumberOfSubsequentFastRevocationFailures.ToString(CultureInfo.InvariantCulture), text);
					break;
				case AppStateJobFailureSource.AppStateSync:
					ULSEvent.eventWSS_AppStateSyncTimerJobExecutionFailed.Send(typeof(SPAppStateQueryJobDefinition).FullName, this.TimerJobState.NumberOfSubsequentAppStateSyncFailures.ToString(CultureInfo.InvariantCulture), text);
					break;
				}
				this.TimerJobState.NumberOfSubsequentFastRevocationFailures = 0;
				this.TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
			}
		}

		// Token: 0x060041C0 RID: 16832 RVA: 0x0020D29C File Offset: 0x0020B49C
		private bool CheckAndSetRevokedApps()
		{
			bool flag = false;
			List<AppStateAssetInfo> list = null;
			list = OfficeProxy.GetRevokedAppAssetIds();
			if (list == null)
			{
				ULS.SendTraceTag(1893322U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Sharepoint app state query timer job completed with errors.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryFailureMessage", new object[0]));
			}
			if (this.timerJobState.RevokedAssets == null)
			{
				flag = true;
			}
			else
			{
				foreach (AppStateAssetInfo appStateAssetInfo in list)
				{
					if (!this.timerJobState.RevokedAssets.Contains(appStateAssetInfo.Id))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				this.timerJobState.RevokedAssets = new List<string>();
				foreach (AppStateAssetInfo appStateAssetInfo2 in list)
				{
					this.timerJobState.RevokedAssets.Add(appStateAssetInfo2.Id);
				}
			}
			return flag;
		}

		// Token: 0x04002A4A RID: 10826
		internal const string DefaultName = "job-spapp-statequery";

		// Token: 0x04002A4B RID: 10827
		internal const int AppStateTimeInterval = 24;

		// Token: 0x04002A4C RID: 10828
		internal const int FastRevocationTimeInterval = 6;

		// Token: 0x04002A4D RID: 10829
		private const int SubsequentFastRevocationServiceFailuresBeforeAlert = 3;

		// Token: 0x04002A4E RID: 10830
		private const int SubsequentAppStateSyncFailuresBeforeAlert = 3;

		// Token: 0x04002A4F RID: 10831
		[Persisted]
		private SPAppStateTimerJobSettings timerJobData;

		// Token: 0x04002A50 RID: 10832
		[Persisted]
		private SPAppStateTimerJobState timerJobState;
	}
}
