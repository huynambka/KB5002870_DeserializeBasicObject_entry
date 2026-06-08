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

namespace Microsoft.SharePoint.Administration;

[Guid("F92EED94-735C-4FC8-A8D5-7CDF73A01E3B")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPAppStateQueryJobDefinition : SPPausableJobDefinition
{
	internal const string DefaultName = "job-spapp-statequery";

	internal const int AppStateTimeInterval = 24;

	internal const int FastRevocationTimeInterval = 6;

	private const int SubsequentFastRevocationServiceFailuresBeforeAlert = 3;

	private const int SubsequentAppStateSyncFailuresBeforeAlert = 3;

	[Persisted]
	private SPAppStateTimerJobSettings timerJobData;

	[Persisted]
	private SPAppStateTimerJobState timerJobState;

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryJobTitle");

	internal SPAppStateTimerJobSettings TimerJobData => timerJobData;

	internal SPAppStateTimerJobState TimerJobState => timerJobState;

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryJobDescription");

	private bool IsAppStateOverdue
	{
		get
		{
			_ = TimerJobState.LastAppStateSyncTime;
			DateTime t = timerJobState.LastAppStateSyncTime.AddHours(timerJobData.AppStateTimeInterval);
			if (DateTime.Compare(t, DateTime.UtcNow) > 0)
			{
				return false;
			}
			return true;
		}
	}

	private bool IsFastRevokeOverdue
	{
		get
		{
			_ = TimerJobState.LastFastAppRevokeSyncTime;
			DateTime t = timerJobState.LastFastAppRevokeSyncTime.AddHours(timerJobData.FastRevocationTimeInterval);
			if (DateTime.Compare(t, DateTime.UtcNow) > 0)
			{
				return false;
			}
			return true;
		}
	}

	public SPAppStateQueryJobDefinition()
	{
	}

	public SPAppStateQueryJobDefinition(string name)
		: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		timerJobData = new SPAppStateTimerJobSettings(SPFarm.Local.TimerService, 24, 6, isDisableListSyncEnabled: true);
		timerJobState = new SPAppStateTimerJobState(SPFarm.Local.TimerService);
	}

	public override void Delete()
	{
		base.Delete();
		if (timerJobData != null)
		{
			timerJobData.Delete();
		}
		if (timerJobState != null)
		{
			timerJobState.Delete();
		}
	}

	public override void Update()
	{
		if (timerJobData != null)
		{
			timerJobData.Update();
		}
		if (timerJobState != null)
		{
			timerJobState.Update();
		}
		base.Update();
	}

	public override void Execute(SPJobState jobState)
	{
		try
		{
			SPMarketplaceSettings.CheckMarketplaceConnection();
		}
		catch (SPException)
		{
			ULS.SendTraceTag(2462726u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Public SharePoint Store is currently turned off. Renewal of existing licenses is suspended until the SharePoint Store is activated.");
			TimerJobState.NumberOfSubsequentFastRevocationFailures = 0;
			TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
			TimerJobState.Update();
			return;
		}
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			if (IsAppStateOverdue)
			{
				ULS.SendTraceTag(1893318u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SharePoint app state sync job triggered at {0}. Time interval is set as {1} hours.", new object[2] { utcNow, timerJobData.AppStateTimeInterval }));
				PerformAppStateSync();
			}
			else if (IsFastRevokeOverdue)
			{
				if (TimerJobData.IsDisableListSyncEnabled)
				{
					ULS.SendTraceTag(1893319u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SharePoint fast app revoke state sync job triggered at {0}. Time interval is set as {1} hours.", new object[2] { utcNow, timerJobData.FastRevocationTimeInterval }));
					VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
					IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ClientIdRevocation, new KeyValuePair<string, string>[0]);
					if (expFeature.Enabled)
					{
						PerformFastRevokeWithClientIds();
					}
					else
					{
						PerformFastRevoke();
					}
				}
			}
			else
			{
				ULS.SendTraceTag(3253380u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Neither app state sync nor fast revoke are overdue");
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2762137u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharePoint app state sync job failed. Exception: {0}", new object[1] { ex2.ToString() }));
			throw;
		}
	}

	internal void PerformFastRevoke()
	{
		TimerJobState.LastFastAppRevokeSyncTime = DateTime.UtcNow;
		bool flag;
		try
		{
			flag = CheckAndSetRevokedApps();
			TimerJobState.NumberOfSubsequentFastRevocationFailures = 0;
		}
		catch (Exception ex)
		{
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				try
				{
					MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, doesRequireOmexAttention: true);
				}
				finally
				{
					throw ex;
				}
			}
			MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, doesRequireOmexAttention: true);
			ULS.SendTraceTag(2762136u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharePoint fast app revoke state sync job failed. Exception: {0}", new object[1] { ex.ToString() }));
			throw;
		}
		finally
		{
			TimerJobState.Update();
		}
		if (flag)
		{
			ULS.SendTraceTag(1893320u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SharePoint fast app revoke state changed, invoking the app state sync job.");
			PerformAppStateSync();
		}
		else
		{
			ULS.SendTraceTag(1893321u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SharePoint fast app revoke state has not changed.");
		}
	}

	internal void PerformFastRevokeWithClientIds()
	{
		TimerJobState.LastFastAppRevokeSyncTime = DateTime.UtcNow;
		try
		{
			OfficeProxy.GetRevokedAssetsAndPrincipal(out var revokedAssets, out var revokedClientIds);
			if (revokedClientIds == null || revokedAssets == null)
			{
				ULS.SendTraceTag(3253381u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Querying OMEX as part of the PerformFastRevokeWithClientIds job completed with errors.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryFailureMessage"));
			}
			TimerJobState.RevokedClientIds = revokedClientIds.ToList();
			TimerJobState.Update();
			RevokeClientIds(revokedClientIds);
			IEnumerable<AppStateAssetInfo> source = revokedAssets.Where((AppStateAssetInfo asset) => !timerJobState.RevokedAssets.Contains(asset.Id));
			if (source.Count() > 0)
			{
				PerformAppStateSync();
				TimerJobState.RevokedAssets = revokedAssets.Select((AppStateAssetInfo assetInfo) => assetInfo.Id).ToList();
			}
		}
		catch (Exception ex)
		{
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				try
				{
					MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, doesRequireOmexAttention: true);
				}
				finally
				{
					throw ex;
				}
			}
			MarkFailureForTelemetry(AppStateJobFailureSource.FastRevocation, doesRequireOmexAttention: true);
			ULS.SendTraceTag(3253382u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharePoint fast app revoke state sync job failed. Exception: {0}", new object[1] { ex.ToString() }));
			throw;
		}
		finally
		{
			TimerJobState.Update();
		}
	}

	private void RevokeClientIds(IEnumerable<Guid> revokedClientIds)
	{
		string text = string.Join(", ", revokedClientIds);
		ULS.SendTraceTag(3253383u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Client ids to revoke: {0}", text);
		AggregateException ex = null;
		try
		{
			RevokeClientIdsFromContentDbs(revokedClientIds);
		}
		catch (AggregateException ex2)
		{
			ex = ex2;
		}
		try
		{
			RevokeClientIdsFromAppManagementDbs(revokedClientIds);
		}
		catch (AggregateException ex3)
		{
			ex = ((ex != null) ? new AggregateException(ex3.InnerExceptions.Union(ex.InnerExceptions)) : ex3);
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private void RevokeClientIdsFromContentDbs(IEnumerable<Guid> revokedClientIds)
	{
		ULS.SendTraceTag(3253384u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Revoking clients ids from the content databases");
		List<Exception> list = new List<Exception>();
		IEnumerable<SPContentDatabase> allProcessableContentDatabases = SPUtility.GetAllProcessableContentDatabases(SPFarm.Local);
		foreach (SPContentDatabase item in allProcessableContentDatabases)
		{
			try
			{
				using (new SPMonitoredScope("SPAppStateQueryJobDefinition.RevokeClientIds.ContentDbs"))
				{
					ULS.SendTraceTag(6853635u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Revoking clients ids in content database: {0}  {1}", item.Name, item.Id.ToString("D"));
					SPStoredProceduresContent.tvpArrayOfGuids ClientIds;
					using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_DisablePrincipals(out ClientIds, 1))
					{
						foreach (Guid revokedClientId in revokedClientIds)
						{
							ClientIds.Add(revokedClientId);
						}
						ULS.SendTraceTag(6853636u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Executing sproc to disable principals in [dbo] {0}  {1}", item.Name, item.Id.ToString("D"));
						item.SqlSession.ExecuteNonQuery(sPSqlCommand);
					}
					if (SPGlobal.IsSPO && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementMinDbAppStateTimerJob))
					{
						using (new SPMonitoredScope("SPAppStateQueryJobDefinition.RevokeClientIds.SingleContentDb"))
						{
							AppManagementServiceApplicationProxy.DisableAppPrincipals(item, revokedClientIds);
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

	private void RevokeClientIdsFromAppManagementDbs(IEnumerable<Guid> revokedClientIds)
	{
		ULS.SendTraceTag(3253385u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Revoking clients ids from the app management databases");
		List<Exception> list = new List<Exception>();
		IEnumerable<string> enumerable = from mapEntry in AppManagementServiceApplicationProxy.GetAll(SPFarm.Local).SelectMany((AppManagementServiceApplicationProxy proxy) => proxy.GetScaleOutDatabaseMap())
			select mapEntry.DatabaseConnectionInformation.ConnectionString;
		foreach (string item in enumerable)
		{
			try
			{
				SqlSession sqlSession = new SqlSession(item);
				using (new SPMonitoredScope("SPAppStateQueryJobDefinition.RevokeClientIds.AppMngDb"))
				{
					SPStoredProceduresAppMng.tvpArrayOfGuids ClientIds;
					using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_DisablePrincipals(out ClientIds, 1);
					foreach (Guid revokedClientId in revokedClientIds)
					{
						ClientIds.Add(revokedClientId);
					}
					sqlSession.ExecuteNonQuery(sPSqlCommand);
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

	internal void PerformAppStateSync()
	{
		TimerJobState.LastAppStateSyncTime = DateTime.UtcNow;
		SPAppStateUpdate sPAppStateUpdate = new SPMarketplaceAppStateUpdate();
		AppStateSyncSuccessState appStateSyncSuccessState = new AppStateSyncSuccessState();
		try
		{
			appStateSyncSuccessState = sPAppStateUpdate.SyncAppState(timerJobData.IsDisableListSyncEnabled);
			TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
		}
		catch (Exception ex)
		{
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				try
				{
					MarkFailureForTelemetry(AppStateJobFailureSource.AppStateSync, doesRequireOmexAttention: false);
				}
				finally
				{
					throw ex;
				}
			}
			MarkFailureForTelemetry(AppStateJobFailureSource.AppStateSync, appStateSyncSuccessState.AtLeastOneAppStateQueryFailed);
			throw;
		}
		finally
		{
			TimerJobState.Update();
		}
	}

	private void MarkFailureForTelemetry(AppStateJobFailureSource failureSource, bool doesRequireOmexAttention)
	{
		bool flag = false;
		switch (failureSource)
		{
		case AppStateJobFailureSource.AppStateSync:
			flag = ++TimerJobState.NumberOfSubsequentAppStateSyncFailures >= 3;
			break;
		case AppStateJobFailureSource.FastRevocation:
			flag = ++TimerJobState.NumberOfSubsequentFastRevocationFailures >= 3;
			break;
		}
		if (flag)
		{
			string text = null;
			text = ((!doesRequireOmexAttention) ? "This failure requires on-call engineer attention from SharePoint team" : "This failure requires on-call engineer attention from both SharePoint and SharePoint Store teams");
			switch (failureSource)
			{
			case AppStateJobFailureSource.FastRevocation:
				ULSEvent.eventWSS_FastRevocationTimerJobExecutionFailed.Send(typeof(SPAppStateQueryJobDefinition).FullName, TimerJobState.NumberOfSubsequentFastRevocationFailures.ToString(CultureInfo.InvariantCulture), text);
				break;
			case AppStateJobFailureSource.AppStateSync:
				ULSEvent.eventWSS_AppStateSyncTimerJobExecutionFailed.Send(typeof(SPAppStateQueryJobDefinition).FullName, TimerJobState.NumberOfSubsequentAppStateSyncFailures.ToString(CultureInfo.InvariantCulture), text);
				break;
			}
			TimerJobState.NumberOfSubsequentFastRevocationFailures = 0;
			TimerJobState.NumberOfSubsequentAppStateSyncFailures = 0;
		}
	}

	private bool CheckAndSetRevokedApps()
	{
		bool flag = false;
		List<AppStateAssetInfo> list = null;
		list = OfficeProxy.GetRevokedAppAssetIds();
		if (list == null)
		{
			ULS.SendTraceTag(1893322u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Sharepoint app state query timer job completed with errors.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppStateQueryFailureMessage"));
		}
		if (timerJobState.RevokedAssets == null)
		{
			flag = true;
		}
		else
		{
			foreach (AppStateAssetInfo item in list)
			{
				if (!timerJobState.RevokedAssets.Contains(item.Id))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			timerJobState.RevokedAssets = new List<string>();
			foreach (AppStateAssetInfo item2 in list)
			{
				timerJobState.RevokedAssets.Add(item2.Id);
			}
		}
		return flag;
	}
}
