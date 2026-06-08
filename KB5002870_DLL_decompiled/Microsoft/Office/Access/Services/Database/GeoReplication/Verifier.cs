using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class Verifier
{
	private int m_appCount;

	private int m_serversWithoutReplicationAvailable;

	private List<IServerVerifier> m_serverVerifiers = new List<IServerVerifier>();

	public Verifier(List<IDatabaseConfiguration> databaseConfigurations, int batchSize, TimeSpan waitAfterCopyStartedForCatchup, TimeSpan waitAfterPrimaryDatabaseCreated, TimeSpan pollingInterval)
		: this(new CopyManagerFactory(), databaseConfigurations, batchSize, waitAfterCopyStartedForCatchup, waitAfterPrimaryDatabaseCreated, pollingInterval)
	{
	}

	public Verifier(ICopyManagerFactory copyManagerFactory, List<IDatabaseConfiguration> databaseConfigurations, int batchSize, TimeSpan waitAfterCopyStartedForCatchup, TimeSpan waitAfterPrimaryDatabaseCreated, TimeSpan pollingInterval)
	{
		ULS.SendTraceTag(6361602u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationVerifier.GeoReplicationVerifier: Creating with BatchSize: {0}, WaitAfterCopyForCatchup: {1}, WaitAfterPrimaryDatabaseCreated: {2}, PollingInterval: {3}.", batchSize, waitAfterPrimaryDatabaseCreated, waitAfterCopyStartedForCatchup, pollingInterval);
		m_appCount = databaseConfigurations.Count;
		Dictionary<IDatabaseServerConfiguration, ISet<IDatabaseConfiguration>> databasesGroupedByServer = GetDatabasesGroupedByServer(databaseConfigurations);
		foreach (KeyValuePair<IDatabaseServerConfiguration, ISet<IDatabaseConfiguration>> item in databasesGroupedByServer)
		{
			IDatabaseServerConfiguration key = item.Key;
			if (!Manager.ReplicationAvailableOnServer(key))
			{
				ULS.SendTraceTag(6361603u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GeoReplicationVerifier: Geo replication not enabled on server: {0}.", key.ServerName);
				m_serversWithoutReplicationAvailable++;
				continue;
			}
			if (item.Value.Count == 0)
			{
				ULS.SendTraceTag(6361604u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GeoReplicationVerifier: No databases on server: {0}.", key.ServerName);
				break;
			}
			m_serverVerifiers.Add(new ServerVerifier(item.Key, copyManagerFactory.Create(item.Key), item.Value, batchSize, waitAfterCopyStartedForCatchup, waitAfterPrimaryDatabaseCreated, pollingInterval));
		}
	}

	public void EnsureContinuousCopy()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DisasterRecovery, "GeoReplicationVerifier");
		try
		{
			int num = 0;
			TimeSpan timeSpan = TimeSpan.Zero;
			int num2 = 0;
			int num3 = 0;
			TimeSpan timeSpan2 = TimeSpan.Zero;
			int num4 = 0;
			monitoredScopeToLogResponseData.AppendNote("Servers", m_serverVerifiers.Count.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("ServersWithoutReplication", m_serversWithoutReplicationAvailable.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("AppCount", m_appCount.ToString(CultureInfo.InvariantCulture));
			ULSEvent.eventAccSrvSqlAzureGeoDRVerifierTimerStarted.Send();
			foreach (IServerVerifier serverVerifier in m_serverVerifiers)
			{
				serverVerifier.EnsureContinuousCopy();
				num += serverVerifier.DatabasesWithProtectionBeforeEnsure;
				num3 += serverVerifier.DatabasesWithProtectionAfterEnsure;
				timeSpan = ((timeSpan > serverVerifier.MaxTimeWithoutProtectionBeforeEnsure) ? timeSpan : serverVerifier.MaxTimeWithoutProtectionBeforeEnsure);
				timeSpan2 = ((timeSpan2 > serverVerifier.MaxTimeWithoutProtectionAfterEnsure) ? timeSpan2 : serverVerifier.MaxTimeWithoutProtectionAfterEnsure);
				num2 += serverVerifier.DatabasesWithoutProtectionBeforeEnsure;
				num4 += serverVerifier.DatabasesWithoutProtectionAfterEnsure;
			}
			ULSEvent.eventAccSrvSqlAzureGeoDRVerifierTimerFinished.Send((ulong)num2, (ulong)timeSpan.TotalMinutes, (ulong)num2 + (ulong)num, (ulong)num4, (ulong)timeSpan2.TotalMinutes, (ulong)num4 + (ulong)num3);
			monitoredScopeToLogResponseData.AppendNote("DBCountProt_PreEnsure", num.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("MaxTimeUnprot_PreEnsure", timeSpan.TotalMinutes.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("DBCountUnprot_PreEnsure", num2.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("DBCountProt_PostEnsure", num3.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("MaxTimeUnprot_PostEnsure", timeSpan2.TotalMinutes.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("DBCountUnprot_PostEnsure", num4.ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6361605u, ULSCat.msoulscat_ACCSRV_Database, ex, "GeoReplicationVerifier.EnsureContinuousCopy");
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
	}

	private static Dictionary<IDatabaseServerConfiguration, ISet<IDatabaseConfiguration>> GetDatabasesGroupedByServer(IEnumerable<IDatabaseConfiguration> databaseConfigurations)
	{
		Dictionary<IDatabaseServerConfiguration, ISet<IDatabaseConfiguration>> dictionary = new Dictionary<IDatabaseServerConfiguration, ISet<IDatabaseConfiguration>>(new DatabaseServerConfiguration.DatabaseServerConfigurationEqualityComparer());
		foreach (IDatabaseConfiguration databaseConfiguration in databaseConfigurations)
		{
			if (!dictionary.TryGetValue(databaseConfiguration, out var value))
			{
				value = new HashSet<IDatabaseConfiguration>(new DatabaseConfiguration.DatabaseConfigurationNameEqualityComparer());
				dictionary.Add(databaseConfiguration, value);
			}
			if (!value.Add(databaseConfiguration))
			{
				ULS.SendTraceTag(6361606u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "Verifier.GetDatabasesGroupedByServer: Database already added to list to protect. Database name: '{0}'.", databaseConfiguration.DatabaseName);
			}
		}
		return dictionary;
	}
}
