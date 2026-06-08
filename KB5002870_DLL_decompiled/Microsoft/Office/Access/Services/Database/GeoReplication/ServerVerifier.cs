using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Diagnostics.ULSEventTemplates;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class ServerVerifier : IServerVerifier
{
	private abstract class DatabaseOperation
	{
		private string m_additionalInfo;

		public string OperationName { get; private set; }

		public int Priority { get; private set; }

		public bool WaitToComplete { get; protected set; }

		public ICopyManager CopyManager { get; private set; }

		public IDatabaseConfiguration DatabaseConfiguration { get; private set; }

		public DateTime OperationStarted { get; protected set; }

		public Exception Exception { get; private set; }

		public DatabaseOperation(string operationName, ICopyManager copyManager, string additionalInfo, IDatabaseConfiguration databaseConfiguration, int priority, bool waitToComplete)
		{
			OperationName = operationName;
			m_additionalInfo = additionalInfo;
			CopyManager = copyManager;
			DatabaseConfiguration = databaseConfiguration;
			Priority = priority;
			WaitToComplete = waitToComplete;
		}

		public virtual void Execute()
		{
			OperationStarted = DateTime.UtcNow;
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DisasterRecovery, OperationName);
			try
			{
				monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseConfiguration.DatabaseName;
				monitoredScopeToLogResponseData.AppendNote("PSrv", DatabaseConfiguration.ServerName);
				monitoredScopeToLogResponseData.AppendNote("RSrv", DatabaseConfiguration.SecondaryServerName);
				monitoredScopeToLogResponseData.AppendNote("AddInfo", m_additionalInfo);
				Operation();
			}
			catch (Exception ex)
			{
				WaitToComplete = false;
				Exception = ex;
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				ULS.SendExceptionTag(7456654u, ULSCat.msoulscat_ACCSRV_Database, ex, "DatabaseCopyOperation.Execute: Exception while executing {0} operation on server: {1}, secondary server: {2}, database: {3}.", OperationName, DatabaseConfiguration.ServerName, DatabaseConfiguration.SecondaryServerName, DatabaseConfiguration.DatabaseName);
			}
		}

		protected abstract void Operation();
	}

	private class SyncLoginsEnabledOperation : DatabaseOperation
	{
		private IEnumerable<DatabaseLoginRelationship> m_logins;

		public SyncLoginsEnabledOperation(ICopyManager copyManager, string additionalInfo, IDatabaseConfiguration databaseConfiguration, IEnumerable<DatabaseLoginRelationship> logins)
			: base("SyncLogins", copyManager, additionalInfo, databaseConfiguration, 10, waitToComplete: false)
		{
			m_logins = logins;
		}

		protected override void Operation()
		{
			base.CopyManager.SyncLoginsEnabled(m_logins);
		}
	}

	private class SyncLoginsOperation : DatabaseOperation
	{
		private IEnumerable<LoginConfiguration> m_logins;

		private IDictionary<string, SecurityIdentifier> m_sidsForLogins;

		public SyncLoginsOperation(ICopyManager copyManager, string additionalInfo, IDatabaseConfiguration databaseConfiguration, IEnumerable<LoginConfiguration> logins, IDictionary<string, SecurityIdentifier> sidsForLogins)
			: base("SyncLogins", copyManager, additionalInfo, databaseConfiguration, 10, waitToComplete: false)
		{
			m_logins = logins;
			m_sidsForLogins = sidsForLogins;
		}

		protected override void Operation()
		{
			base.CopyManager.SyncLogins(base.DatabaseConfiguration, m_logins, m_sidsForLogins);
		}
	}

	private class StartContinuousCopyOperation : DatabaseOperation
	{
		public StartContinuousCopyOperation(ICopyManager copyManager, string additionalInfo, IDatabaseConfiguration databaseConfiguration)
			: base("StartContinuousCopy", copyManager, additionalInfo, databaseConfiguration, 0, waitToComplete: true)
		{
		}

		protected override void Operation()
		{
			base.CopyManager.StartCopy(base.DatabaseConfiguration.DatabaseName);
		}
	}

	private class ResetCopyOperation : DatabaseOperation
	{
		private bool m_stopOnPrimary;

		private bool m_stopOnSecondary;

		public ResetCopyOperation(ICopyManager copyManager, string additionalInfo, IDatabaseConfiguration databaseConfiguration, bool stopOnPrimary, bool stopOnSecondary)
			: base("ResetCopy", copyManager, additionalInfo, databaseConfiguration, 0, waitToComplete: true)
		{
			m_stopOnPrimary = stopOnPrimary;
			m_stopOnSecondary = stopOnSecondary;
		}

		protected override void Operation()
		{
			base.CopyManager.ResetCopy(base.DatabaseConfiguration.DatabaseName, m_stopOnPrimary, m_stopOnSecondary);
		}
	}

	private class StopCopyOperation : DatabaseOperation
	{
		private string m_secondaryServerName;

		public StopCopyOperation(ICopyManager copyManager, string additionalInfo, IDatabaseConfiguration databaseConfiguration, string secondaryServerName)
			: base("StopCopy", copyManager, additionalInfo, databaseConfiguration, 0, waitToComplete: true)
		{
			m_secondaryServerName = secondaryServerName;
		}

		protected override void Operation()
		{
			base.CopyManager.StopCopy(base.DatabaseConfiguration.DatabaseName, m_secondaryServerName);
		}
	}

	private TimeSpan m_waitAfterPrimaryDatabaseCreated;

	private TimeSpan m_waitAfterCopyStartedForCatchup;

	private TimeSpan m_pollingInterval;

	private int m_batchSize;

	private ICopyManager m_copyManager;

	private StatusMerger m_copyStatusMerger;

	private ISet<IDatabaseConfiguration> m_databaseConfigurations;

	private IDatabaseServerConfiguration m_databaseServerConfiguration;

	private List<DatabaseOperation> m_pendingOperations = new List<DatabaseOperation>();

	public TimeSpan MaxTimeWithoutProtectionBeforeEnsure { get; private set; }

	public int DatabasesWithoutProtectionBeforeEnsure { get; private set; }

	public int DatabasesWithProtectionBeforeEnsure { get; private set; }

	public TimeSpan MaxTimeWithoutProtectionAfterEnsure { get; private set; }

	public int DatabasesWithoutProtectionAfterEnsure { get; private set; }

	public int DatabasesWithProtectionAfterEnsure { get; private set; }

	public ServerVerifier(IDatabaseServerConfiguration databaseServerConfiguration, ICopyManager copyManager, ISet<IDatabaseConfiguration> databaseConfigurations, int batchSize, TimeSpan waitAfterCopyStartedForCatchup, TimeSpan waitAfterPrimaryDatabaseCreated, TimeSpan pollingInterval)
	{
		m_batchSize = batchSize;
		m_waitAfterCopyStartedForCatchup = waitAfterCopyStartedForCatchup;
		m_waitAfterPrimaryDatabaseCreated = waitAfterPrimaryDatabaseCreated;
		m_pollingInterval = pollingInterval;
		m_copyManager = copyManager;
		m_copyStatusMerger = new StatusMerger(databaseServerConfiguration, databaseConfigurations, copyManager);
		m_databaseConfigurations = databaseConfigurations;
		m_databaseServerConfiguration = databaseServerConfiguration;
	}

	public void EnsureContinuousCopy()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DisasterRecovery, "GeoReplicationServerVerifier");
		try
		{
			ULS.SendTraceTag(7456607u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "GeoReplicationServerVerifier.EnsureContinuousCopy: Server: {0}, Recovery Server: {1}, App count: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, m_databaseConfigurations.Count);
			monitoredScopeToLogResponseData.AppendNote("Server", m_databaseServerConfiguration.ServerName);
			monitoredScopeToLogResponseData.AppendNote("Apps", m_databaseConfigurations.Count.ToString(CultureInfo.InvariantCulture));
			DetermineRequiredCopyOperations();
			Dictionary<int, List<DatabaseOperation>> dictionary = (from g in m_pendingOperations
				group g by g.Priority).ToDictionary((IGrouping<int, DatabaseOperation> p) => p.Key, (IGrouping<int, DatabaseOperation> co) => co.ToList());
			foreach (int item in dictionary.Keys.OrderBy((int k) => k))
			{
				BatchedIterator<DatabaseOperation> batchedIterator = new BatchedIterator<DatabaseOperation>(dictionary[item], m_batchSize);
				foreach (IEnumerable<DatabaseOperation> item2 in batchedIterator)
				{
					StartAndWaitForCopyOperations(item2);
				}
			}
			IEnumerable<DatabaseOperation> source = m_pendingOperations.Where((DatabaseOperation databaseOperation) => databaseOperation.Exception != null);
			ILookup<Type, DatabaseOperation> lookup = source.ToLookup((DatabaseOperation databaseOperation) => databaseOperation.GetType());
			CheckAndRaiseFailedDatabaseCopyOperationEvent(lookup[typeof(StartContinuousCopyOperation)], ULSEvent.eventAccSrvSqlAzureStartContinuousCopyException);
			CheckAndRaiseFailedDatabaseCopyOperationEvent(lookup[typeof(ResetCopyOperation)], ULSEvent.eventAccSrvSqlAzureResetContinuousCopyException);
			CheckAndRaiseFailedDatabaseCopyOperationEvent(lookup[typeof(SyncLoginsOperation)], ULSEvent.eventAccSrvSqlAzureSyncPasswordException);
			monitoredScopeToLogResponseData.AppendNote("MaxTimeUnprot_PreEnsure", MaxTimeWithoutProtectionBeforeEnsure.TotalMinutes.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("DBCountUnprot_PreEnsure", DatabasesWithoutProtectionBeforeEnsure.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("DBCountProt_PreEnsure", DatabasesWithProtectionBeforeEnsure.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("MaxTimeUnprot_PostEnsure", MaxTimeWithoutProtectionAfterEnsure.TotalMinutes.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("DBCountUnprot_PostEnsure", DatabasesWithoutProtectionAfterEnsure.ToString(CultureInfo.InvariantCulture));
			monitoredScopeToLogResponseData.AppendNote("DBCountProt_PostEnsure", DatabasesWithProtectionAfterEnsure.ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7456608u, ULSCat.msoulscat_ACCSRV_Database, ex, "GeoReplicationServerVerifier.EnsureContinuousCopy: Server: {0}, Recovery Server: {1}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
	}

	private static void CheckAndRaiseFailedDatabaseCopyOperationEvent(IEnumerable<DatabaseOperation> failedDatabaseOperations, ULSEvent_ssss eventToRaise)
	{
		DatabaseOperation databaseOperation = failedDatabaseOperations.FirstOrDefault();
		int num = failedDatabaseOperations.Count();
		if (databaseOperation != null)
		{
			eventToRaise.Send(num.ToString(CultureInfo.InvariantCulture), databaseOperation.DatabaseConfiguration.ServerName, databaseOperation.DatabaseConfiguration.DatabaseName, databaseOperation.Exception.ToString());
		}
	}

	private void DetermineRequiredCopyOperations()
	{
		Dictionary<string, List<DatabaseCopyRelationship>> databaseStatuses = m_copyStatusMerger.GetCopyStatuses();
		Dictionary<string, List<DatabaseLoginRelationship>> logins = m_copyStatusMerger.GetLogins();
		int num = m_databaseConfigurations.Where((IDatabaseConfiguration dc) => !databaseStatuses.ContainsKey(dc.DatabaseName) || databaseStatuses.SelectMany((KeyValuePair<string, List<DatabaseCopyRelationship>> ds) => ds.Value).Any((DatabaseCopyRelationship ds) => ds.PrimaryStatus == null && ds.SecondaryStatus != null && ds.SecondaryStatus.DatabaseName == dc.DatabaseName)).Count();
		ULS.SendTraceTag(7456609u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationVerifier.DetermineRequiredCopyOperations: Count of orphan apps with missing databases: {0}.", num);
		UpdateStatisticsBeforeEnsure(databaseStatuses.Values.SelectMany((List<DatabaseCopyRelationship> ds) => ds));
		foreach (IDatabaseConfiguration databaseConfiguration in m_databaseConfigurations)
		{
			string databaseName = databaseConfiguration.DatabaseName;
			if (!databaseStatuses.TryGetValue(databaseName, out var value) || !value.Any((DatabaseCopyRelationship ds) => ds.PrimaryStatus != null))
			{
				string text = "Missing database";
				if (databaseConfiguration.LoginTypesRetrieved == DatabaseLoginTypes.None)
				{
					text = "Failed to retrieve app credential from secure store";
				}
				ULS.SendTraceTag(7456610u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "GeoReplicationVerifier.DetermineRequiredCopyOperations: Detected orphan app with database {0} on server {1} with symptom '{2}'. Firing NT event eventAccSrvSQLAzureMissingDatabaseForApplication now.", databaseName, databaseConfiguration.ServerName, text);
				ULSEvent.eventAccSrvSQLAzureMissingDatabaseForApplication.Send(databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, num.ToString(CultureInfo.InvariantCulture), text);
				continue;
			}
			ULS.SendTraceTag(7456611u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.DetermineRequiredCopyOperations: Found the database in databaseStatuses. DatabaseName: {0}; ServerName: {1}.", databaseName, databaseConfiguration.ServerName);
			if (databaseConfiguration.LoginTypesRetrieved == DatabaseLoginTypes.None)
			{
				ULS.SendTraceTag(7456640u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Monitorable, "GeoReplicationVerifier.DetermineRequiredCopyOperations: This app has no logins but we are protecting it anyway. DatabaseName: {0}; ServerName: {1}.", databaseName, databaseConfiguration.ServerName);
			}
			if (!logins.TryGetValue(databaseName, out var value2))
			{
				value2 = null;
			}
			m_pendingOperations.AddRange(GetRequiredCopyOperation(databaseConfiguration, value, value2));
		}
	}

	private void StartAndWaitForCopyOperations(IEnumerable<DatabaseOperation> copyOperations)
	{
		ULS.SendTraceTag(7456641u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationServerVerifier.StartAndWaitForCopyOperations: Executing copy operations.");
		foreach (DatabaseOperation copyOperation in copyOperations)
		{
			copyOperation.Execute();
		}
		bool flag = false;
		do
		{
			flag = HasPendingCopyOperations(copyOperations, out var abortPendingOperationsForServer);
			if (abortPendingOperationsForServer)
			{
				break;
			}
			if (flag)
			{
				Thread.Sleep(m_pollingInterval);
			}
		}
		while (flag);
		ULS.SendTraceTag(7456642u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationServerVerifier.StartAndWaitForCopyOperations: Completed starting continuous copy - successfully: {0}.", !flag);
	}

	private IEnumerable<DatabaseOperation> GetRequiredCopyOperation(IDatabaseConfiguration databaseConfiguration, IEnumerable<DatabaseCopyRelationship> databaseStatus, IEnumerable<DatabaseLoginRelationship> loginStatuses)
	{
		return databaseStatus.SelectMany((DatabaseCopyRelationship ds) => GetRequiredCopyOperation(databaseConfiguration, ds, loginStatuses));
	}

	private IEnumerable<DatabaseOperation> GetRequiredCopyOperation(IDatabaseConfiguration databaseConfiguration, DatabaseCopyRelationship databaseStatus, IEnumerable<DatabaseLoginRelationship> loginStatuses)
	{
		List<DatabaseOperation> list = new List<DatabaseOperation>();
		DatabaseStatus primaryStatus = databaseStatus.PrimaryStatus;
		if (primaryStatus == null || !DatabaseCopyRelationship.DatabaseExists(primaryStatus))
		{
			return list;
		}
		if (!databaseStatus.IsPrimaryCopy(m_databaseServerConfiguration))
		{
			if (primaryStatus.HasCopyRecord())
			{
				ULS.SendTraceTag(7917649u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationVerifier.GetRequiredCopyOperation: Stopping Copy operation. Continuous copy isn't paired correctly for database: {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
				list.Add(new StopCopyOperation(m_copyManager, "CopyToWrongSvr", databaseConfiguration, primaryStatus.CopyStatus.PartnerServerName));
			}
			return list;
		}
		if (!HasTimedOut(primaryStatus.CreateDate, m_waitAfterPrimaryDatabaseCreated))
		{
			ULS.SendTraceTag(7456643u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationVerifier.GetRequiredCopyOperation: Skipping database: {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
			return list;
		}
		if (!databaseStatus.IsCopyValid())
		{
			DatabaseStatus secondaryStatus = databaseStatus.SecondaryStatus;
			ULS.SendTraceTag(7456644u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GetRequiredCopyOperation: Continuous copy isn't valid for database: {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
			if ((DatabaseCopyRelationship.HasCopyRecord(primaryStatus) && primaryStatus.IsCopyValid(m_waitAfterCopyStartedForCatchup)) || (DatabaseCopyRelationship.HasCopyRecord(secondaryStatus) && secondaryStatus.IsCopyValid(m_waitAfterCopyStartedForCatchup)))
			{
				ULS.SendTraceTag(7917650u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationVerifier.GetRequiredCopyOperation: Waiting for Continuous Copy to CATCH_UP for database: {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
			}
			else if (!DatabaseCopyRelationship.HasCopyRecord(primaryStatus))
			{
				if (DatabaseCopyRelationship.HasCopyRecord(secondaryStatus))
				{
					ULS.SendTraceTag(7456645u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GetRequiredCopyOperation: Resetting copy operation. A copy record exists on the secondary server but not the primary for database: {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
					list.Add(new ResetCopyOperation(m_copyManager, "CopyRecSecButNotPri", databaseConfiguration, stopOnPrimary: false, stopOnSecondary: true));
				}
				else if (DatabaseCopyRelationship.DatabaseExists(secondaryStatus))
				{
					ULS.SendTraceTag(7917651u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GetRequiredCopyOperation: Resetting copy operation. Secondary database exists but no primary nor secondary copy record does for database : {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
					list.Add(new ResetCopyOperation(m_copyManager, "SecDbButNoCopyRec", databaseConfiguration, stopOnPrimary: false, stopOnSecondary: false));
				}
				else
				{
					ULS.SendTraceTag(7456646u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GetRequiredCopyOperation: Starting copy operation. No copy records exist on either the primary or secondary server for database: {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
					list.Add(new StartContinuousCopyOperation(m_copyManager, "NoCopyRecords", databaseConfiguration));
				}
			}
			else if (DatabaseCopyRelationship.HasCopyRecord(secondaryStatus))
			{
				ULS.SendTraceTag(7456649u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GetRequiredCopyOperation: Resetting copy operation. It's been over {0} minutes since starting copy and neither copy record is in CATCH_UP state for database: {1}, on server: {2}, database status: {3}.", m_waitAfterCopyStartedForCatchup.TotalMinutes, databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
				list.Add(new ResetCopyOperation(m_copyManager, "CopyButNotCatchup", databaseConfiguration, stopOnPrimary: true, stopOnSecondary: true));
			}
			else
			{
				ULS.SendTraceTag(7456647u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationVerifier.GetRequiredCopyOperation: Resetting copy operation. No copy records exist on the secondary server for database: {0}, on server: {1}, database status: {2}.", databaseConfiguration.DatabaseName, databaseConfiguration.ServerName, databaseStatus);
				list.Add(new ResetCopyOperation(m_copyManager, "CopyRecPriButNotSec", databaseConfiguration, stopOnPrimary: true, stopOnSecondary: false));
			}
		}
		if (loginStatuses != null)
		{
			IEnumerable<DatabaseLoginRelationship> source = loginStatuses.Where((DatabaseLoginRelationship ls) => ls.PrimaryLoginStatus == null || ls.SecondaryLoginStatus == null || ls.IsSecondarySidOutOfDate() || ls.IsPasswordOutOfDate());
			Dictionary<string, SecurityIdentifier> sidsForOutOfDateLogins = source.ToDictionary((DatabaseLoginRelationship ls) => ls.LoginName, (DatabaseLoginRelationship ls) => (ls.PrimaryLoginStatus == null) ? null : ls.PrimaryLoginStatus.Sid);
			if (sidsForOutOfDateLogins.Count > 0)
			{
				string additionalInfo = string.Join(",", sidsForOutOfDateLogins.Keys);
				list.Add(new SyncLoginsOperation(m_copyManager, additionalInfo, databaseConfiguration, databaseConfiguration.Logins.Where((LoginConfiguration l) => sidsForOutOfDateLogins.ContainsKey(l.UserName)), sidsForOutOfDateLogins));
			}
			IEnumerable<DatabaseLoginRelationship> enumerable = loginStatuses.Where((DatabaseLoginRelationship ls) => ls.IsEnableStatusOutOfDate());
			if (enumerable.Any())
			{
				string additionalInfo2 = string.Join(",", sidsForOutOfDateLogins.Keys);
				list.Add(new SyncLoginsEnabledOperation(m_copyManager, additionalInfo2, databaseConfiguration, enumerable));
			}
		}
		return list;
	}

	private bool HasPendingCopyOperations(IEnumerable<DatabaseOperation> copyOperations, out bool abortPendingOperationsForServer)
	{
		abortPendingOperationsForServer = false;
		Dictionary<string, List<DatabaseCopyRelationship>> copyStatuses = m_copyStatusMerger.GetCopyStatuses();
		IEnumerable<DatabaseOperation> enumerable = copyOperations.Where((DatabaseOperation co) => co.WaitToComplete);
		foreach (DatabaseOperation item in enumerable)
		{
			string databaseName = item.DatabaseConfiguration.DatabaseName;
			if (!copyStatuses.TryGetValue(databaseName, out var value))
			{
				ULS.SendTraceTag(7456650u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.VerboseEx, "GeoReplicationServerVerifier.HasPendingCopyOperationsForCurrentBatch: Database {0} no longer exists on primary server {1} or secondary server {2}.", databaseName, item.DatabaseConfiguration.ServerName, item.DatabaseConfiguration.SecondaryServerName);
				continue;
			}
			DatabaseCopyRelationship databaseCopyRelationship = value.FirstOrDefault((DatabaseCopyRelationship ds) => ds.IsPrimaryCopy(m_databaseServerConfiguration));
			if (databaseCopyRelationship == null || databaseCopyRelationship.IsCopyValid())
			{
				continue;
			}
			if (HasTimedOut(item.OperationStarted, m_waitAfterCopyStartedForCatchup))
			{
				abortPendingOperationsForServer = true;
				break;
			}
			return true;
		}
		UpdateStatisticsAfterEnsure(copyStatuses.Values.SelectMany((List<DatabaseCopyRelationship> ads) => ads));
		if (abortPendingOperationsForServer)
		{
			string @string = string.Join(", ", enumerable.Select((DatabaseOperation co) => co.DatabaseConfiguration.DatabaseName));
			ULSEvent.eventAccSrvSqlAzureContinuousCopyFailedToStart.Send(@string, m_waitAfterCopyStartedForCatchup.TotalMinutes.ToString("F0", CultureInfo.InvariantCulture), m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName);
			foreach (DatabaseCopyRelationship item2 in from ds in copyStatuses.Values.SelectMany((List<DatabaseCopyRelationship> ds) => ds)
				where !ds.IsCopyValid()
				select ds)
			{
				ULS.SendTraceTag(7456651u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationVerifier.HasPendingCopyOperations: Continuous copy took too long to start for database status: {0}.", item2);
			}
		}
		return false;
	}

	private void UpdateStatisticsBeforeEnsure(IEnumerable<DatabaseCopyRelationship> databaseStatuses)
	{
		GetStatistics(databaseStatuses, out var databasesWithProtectionCount, out var maxTimeWithoutProtection, out var databasesWithoutProtectionCount);
		DatabasesWithProtectionBeforeEnsure = databasesWithProtectionCount;
		MaxTimeWithoutProtectionBeforeEnsure = maxTimeWithoutProtection;
		DatabasesWithoutProtectionBeforeEnsure = databasesWithoutProtectionCount;
		DatabasesWithProtectionAfterEnsure = databasesWithProtectionCount;
		MaxTimeWithoutProtectionAfterEnsure = maxTimeWithoutProtection;
		DatabasesWithoutProtectionAfterEnsure = databasesWithoutProtectionCount;
		ULS.SendTraceTag(7456652u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationServerVerifier.UpdateStatisticsBeforeEnsure: Max time without protection before ensure: {0}, Databases without protection before ensure: {1}.", maxTimeWithoutProtection, databasesWithoutProtectionCount);
	}

	private void UpdateStatisticsAfterEnsure(IEnumerable<DatabaseCopyRelationship> databaseStatuses)
	{
		GetStatistics(databaseStatuses, out var databasesWithProtectionCount, out var maxTimeWithoutProtection, out var databasesWithoutProtectionCount);
		DatabasesWithProtectionAfterEnsure = databasesWithProtectionCount;
		MaxTimeWithoutProtectionAfterEnsure = maxTimeWithoutProtection;
		DatabasesWithoutProtectionAfterEnsure = databasesWithoutProtectionCount;
		ULS.SendTraceTag(7456653u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationServerVerifier.UpdateStatisticsAfterEnsure: Max time without protection after ensure: {0}, Databases without protection after ensure: {1}.", maxTimeWithoutProtection, databasesWithoutProtectionCount);
	}

	private void GetStatistics(IEnumerable<DatabaseCopyRelationship> databaseStatuses, out int databasesWithProtectionCount, out TimeSpan maxTimeWithoutProtection, out int databasesWithoutProtectionCount)
	{
		DateTime utcNow = DateTime.UtcNow;
		IEnumerable<DatabaseCopyRelationship> source = databaseStatuses.Where((DatabaseCopyRelationship dcr) => dcr.IsPrimaryCopy(m_databaseServerConfiguration) && !dcr.IsDatabaseProtected(m_databaseServerConfiguration));
		databasesWithoutProtectionCount = source.Count();
		databasesWithProtectionCount = databaseStatuses.Count() - databasesWithoutProtectionCount;
		if (databasesWithoutProtectionCount > 0)
		{
			maxTimeWithoutProtection = source.Max((DatabaseCopyRelationship ds) => (ds.PrimaryStatus == null) ? TimeSpan.Zero : utcNow.Subtract(ds.PrimaryStatus.CreateDate));
		}
		else
		{
			maxTimeWithoutProtection = TimeSpan.Zero;
		}
	}

	private static bool HasTimedOut(DateTime startTime, TimeSpan timeout)
	{
		return DateTime.UtcNow.Subtract(timeout) >= startTime;
	}
}
