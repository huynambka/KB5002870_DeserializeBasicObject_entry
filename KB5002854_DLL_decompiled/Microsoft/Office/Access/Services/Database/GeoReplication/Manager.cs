using System;
using System.IO;
using System.Management.Automation;
using System.Net;
using System.Threading;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal static class Manager
{
	internal class DatabaseConfigurationParametersForAsyncOperation : AsyncRequestState
	{
		public IDatabaseConfiguration DbConfiguration { get; private set; }

		public DatabaseConfigurationParametersForAsyncOperation(DatabaseConfiguration databaseConfiguration, string webMethodName)
			: base(webMethodName)
		{
			DbConfiguration = databaseConfiguration;
		}
	}

	internal static bool ReplicationAvailable(IDatabaseServerConfiguration configuration)
	{
		if (!DataHost.IsSterlingServer(configuration.PrimaryServerName))
		{
			bool flag = ReplicationAvailableOnServer(configuration);
			bool flag2 = ReplicationAssembliesInstalled();
			ULS.SendTraceTag(6361441u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationManager.ReplicationAvailable: isSecondaryServerAvailable = {0}, isWindowsAzureSqlServerDllInPath = {1}.", flag, flag2);
			if (flag)
			{
				return flag2;
			}
			return false;
		}
		return false;
	}

	internal static bool ReplicationAssembliesInstalled()
	{
		bool flag = File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft SDKs\\Windows Azure\\PowerShell\\Azure\\Microsoft.WindowsAzure.Management.SqlDatabase.dll"));
		bool flag2 = File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Microsoft SDKs\\Windows Azure\\PowerShell\\Azure\\Microsoft.WindowsAzure.Commands.SqlDatabase.dll"));
		ULS.SendTraceTag(6361442u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.ReplicationInstalled: isOldWindowsAzureSqlServerDllInPath: {0}, isWindowsAzureSqlServerDllInPath: {1}.", flag, flag2);
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	internal static bool ReplicationAvailableOnServer(IDatabaseServerConfiguration configuration)
	{
		bool flag = configuration.SecondaryServerName != null;
		bool flag2 = DataHost.IsSterlingServer(configuration.PrimaryServerName);
		ULS.SendTraceTag(6361443u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.ReplicationAvailableOnServer: PrimaryServerName = {0}; isSecondaryServerAvailable = {1}; isSterlingServer = {2}; SecondaryServerName = {3}", configuration.PrimaryServerName, flag, flag2, configuration.SecondaryServerName);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	internal static void CreateDatabaseWithReplication(IDatabaseConfiguration configuration)
	{
		ULS.SendTraceTag(6361474u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.CreateDatabaseWithReplication: Creating new database '{0}' with replication.", configuration.DatabaseName);
		PowerShellInvoker powerShellInvoker = CreatePowerShellInvokerWithAzureContext(configuration.PrimaryServerName, configuration.ServerCredential);
		InitializeTcpKeepAlive(powerShellInvoker);
		InitializePartnerServerName(powerShellInvoker, configuration.SecondaryServerName);
		InitializeDatabaseName(powerShellInvoker, configuration.DatabaseName);
		powerShellInvoker.InputVariables.Add("collation", configuration.Collation);
		powerShellInvoker.InputVariables.Add("maximumLag", ApplicationHost.SessionHost.Settings.RecoveryPointObjective);
		powerShellInvoker.Commands.Add("New-AzureSqlDatabaseWithCopy -ConnectionContext $ctx -DatabaseName $databaseName -PartnerServer $partnerServer -Collation $collation" + GetMaximumLagClause());
		powerShellInvoker.Execute();
		ULS.SendTraceTag(6361475u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.CreateDatabaseWithReplication: Successfully created new database '{0}' with replication.", configuration.DatabaseName);
	}

	internal static void TryStartReplicatingExistingDatabaseAsync(object param)
	{
		DatabaseConfigurationParametersForAsyncOperation databaseConfigurationParametersForAsyncOperation = (DatabaseConfigurationParametersForAsyncOperation)param;
		IDatabaseConfiguration dbConfiguration = databaseConfigurationParametersForAsyncOperation.DbConfiguration;
		using (new AsyncRequestStateScope(databaseConfigurationParametersForAsyncOperation))
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, "StartDbReplication");
			ULS.SendTraceTag(6361476u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.TryStartReplicatingExistingDatabaseAsync: Begin replication of database '{0}'.", dbConfiguration.DatabaseName);
			bool flag = false;
			try
			{
				StartReplicatingExistingDatabase(dbConfiguration);
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6361477u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.TryStartReplicatingExistingDatabaseAsync: Exception thrown while starting replication on database. {{{0}}}", ex);
				bool flag2;
				using (IServer server = ServerFactory.Create(dbConfiguration))
				{
					flag2 = server.Databases.Exists(dbConfiguration.DatabaseName);
				}
				if (flag2)
				{
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
				}
				else
				{
					monitoredScopeToLogResponseData.AppendNote("Database dropped during StartReplicatingExistingDatabase action");
				}
				if (!(ex is ProvisioningException))
				{
					throw;
				}
			}
			ULS.SendTraceTag(6361478u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.TryStartReplicatingExistingDatabaseAsync: End replication of database '{0}'. Replica created = {1}.", dbConfiguration.DatabaseName, flag);
		}
	}

	internal static void StartReplicatingExistingDatabase(IDatabaseConfiguration configuration)
	{
		StartReplicatingExistingDatabase(configuration, configuration.DatabaseName);
	}

	internal static void StartReplicatingExistingDatabase(IDatabaseServerConfiguration serverConfiguration, string databaseName)
	{
		ULS.SendTraceTag(6361479u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StartReplicatingExistingDatabase: Starting replication on existing database '{0}'.", databaseName);
		try
		{
			PowerShellInvoker powerShellInvoker = CreatePowerShellInvokerWithAzureContext(serverConfiguration.PrimaryServerName, serverConfiguration.ServerCredential);
			InitializePartnerServerName(powerShellInvoker, serverConfiguration.SecondaryServerName);
			InitializeDatabaseName(powerShellInvoker, databaseName);
			powerShellInvoker.InputVariables.Add("maximumLag", ApplicationHost.SessionHost.Settings.RecoveryPointObjective);
			powerShellInvoker.Commands.Add("Start-AzureSqlDatabaseCopy -ConnectionContext $ctx -DatabaseName $databaseName -PartnerServer $partnerServer -ContinuousCopy" + GetMaximumLagClause());
			powerShellInvoker.Execute();
		}
		catch (ProvisioningException ex)
		{
			if (ex.Message.Contains("are already in a continuous copy relationship"))
			{
				ULS.SendTraceTag(6361480u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StartReplicatingExistingDatabase: Database already in a GeoDR relationship on server: {0}, secondary server: {1}, database: {2}. Exception: {{{3}}}", serverConfiguration.PrimaryServerName, serverConfiguration.SecondaryServerName, databaseName, ex);
			}
			else
			{
				if (!ex.Message.Contains("This feature is not available for the selected database's edition (Standard)"))
				{
					ULS.SendTraceTag(6361481u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationManager.StartReplicatingExistingDatabase: Exception thrown while starting replication on server: {0}, secondary server: {1}, database: {2}. Exception: {{{3}}}", serverConfiguration.PrimaryServerName, serverConfiguration.SecondaryServerName, databaseName, ex);
					throw;
				}
				ULS.SendTraceTag(16803471u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StartReplicatingExistingDatabase: Database '{0}' is 'Standard' edition, converting to 'Web'", databaseName);
				using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseManagement(serverConfiguration);
				using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Format("Alter database {0} MODIFY (MAXSIZE = 1 GB, EDITION = 'Web')", SqlString.Identifier(databaseName));
				secureSqlCommand.ExecuteNonQuery();
			}
		}
		ULS.SendTraceTag(6361482u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StartReplicatingExistingDatabase: Successfully started replication on existing database '{0}'.", databaseName);
	}

	internal static void DropDatabase(IDatabaseServerConfiguration serverConfiguration, string serverName, string databaseName, bool force)
	{
		//IL_0066: Expected O, but got Unknown
		ULS.SendTraceTag(6361483u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.DropDatabase: Starting dropping database '{0}'.", databaseName);
		PowerShellInvoker powerShellInvoker = CreatePowerShellInvokerWithAzureContext(serverName, serverConfiguration.ServerCredential);
		InitializeDatabaseName(powerShellInvoker, databaseName);
		powerShellInvoker.InputVariables.Add("force", force);
		powerShellInvoker.Commands.Add("Remove-AzureSqlDatabase -ConnectionContext $ctx -DatabaseName $databaseName -Force:$force -WarningAction SilentlyContinue -WarningVariable warnings -ErrorAction SilentlyContinue -ErrorVariable errors | Out-Null");
		try
		{
			powerShellInvoker.Execute();
		}
		catch (CmdletInvocationException ex)
		{
			CmdletInvocationException ex2 = ex;
			if (!((Exception)(object)ex2).Message.Contains("There is no database copy matching the specified filter. Please revise the filter criteria to specify one existing database copy."))
			{
				throw;
			}
			ULS.SendTraceTag(6361484u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.DropDatabase: Database {0} on server {1} didn't exist.", serverConfiguration.ServerName, databaseName);
		}
		ULS.SendTraceTag(6361485u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.DropDatabase: Successfully dropped database '{0}'.", databaseName);
	}

	internal static void StopReplication(IDatabaseConfiguration configuration, bool forcedTermination)
	{
		StopReplication(configuration, configuration.DatabaseName, stopOnSecondary: false, forcedTermination);
	}

	internal static void StopReplication(IDatabaseServerConfiguration configuration, string databaseName, bool stopOnSecondary, bool forcedTermination)
	{
		ULS.SendTraceTag(6361486u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StopReplication: Stopping replication on database '{0}', stop on secondary {1}, forced termination '{2}'.", databaseName, stopOnSecondary, forcedTermination);
		string partnerServerName = (stopOnSecondary ? configuration.PrimaryServerName : configuration.SecondaryServerName);
		string serverName = (stopOnSecondary ? configuration.SecondaryServerName : configuration.PrimaryServerName);
		StopReplication(configuration, serverName, partnerServerName, databaseName, !stopOnSecondary, forcedTermination);
	}

	internal static void StopReplication(IDatabaseServerConfiguration configuration, string serverName, string partnerServerName, string databaseName, bool throwOnFailure, bool forcedTermination)
	{
		ULS.SendTraceTag(6361487u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StopReplication: Stopping replication on database '{0}', secondary server name {1}, throw on failure {2}, forced termination '{3}'.", databaseName, partnerServerName, throwOnFailure, forcedTermination);
		try
		{
			PowerShellInvoker powerShellInvoker = CreatePowerShellInvokerWithAzureContext(serverName, configuration.ServerCredential);
			InitializePartnerServerName(powerShellInvoker, partnerServerName);
			InitializeDatabaseName(powerShellInvoker, databaseName);
			powerShellInvoker.InputVariables.Add("force", forcedTermination);
			powerShellInvoker.Commands.Add("Stop-AzureSqlDatabaseCopy -ConnectionContext $ctx -DatabaseName $databaseName -PartnerServer $partnerServer -ForcedTermination:$force");
			powerShellInvoker.Execute();
			ULS.SendTraceTag(6361488u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StopReplication: Successfully stopped replicating database '{0}'.", databaseName);
		}
		catch (Exception ex)
		{
			if (ex.Message.Contains("There is no database copy matching the specified filter. Please revise the filter criteria to specify one existing database copy"))
			{
				ULS.SendTraceTag(6361489u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StopReplication: Could not stop replication on database '{0}' because the replica database does not exist. Exception thrown: {{{1}}}.", databaseName, ex);
				return;
			}
			if (throwOnFailure)
			{
				throw;
			}
			bool flag;
			using (IServer server = ServerFactory.Create(configuration).SecondaryServer)
			{
				flag = server.Databases.Exists(databaseName);
			}
			if (!flag)
			{
				ULS.SendTraceTag(6361490u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.StopReplication: Could not stop replication on database '{0}' because the replica database does not exist. Exception thrown: {{{1}}}.", databaseName, ex);
				return;
			}
			ULS.SendTraceTag(6361491u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationManager.StopReplication: Exception thrown while stopping replication on database. {{{0}}}", ex);
			throw;
		}
	}

	internal static void WaitForReplicaSync(IDatabaseConfiguration configuration, int maxWaitTimeInMinutes)
	{
		ULS.SendTraceTag(6361492u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.WaitForReplicaSync: Will wait until database '{0}' is in sync with its replica on server '{1}'.", configuration.DatabaseName, configuration.SecondaryServerName);
		if (!WaitForReplicaSyncInternal(configuration, maxWaitTimeInMinutes) || !WaitForReplicaSyncInternal(configuration.GetSecondaryDatabaseConfiguration(), maxWaitTimeInMinutes))
		{
			ULS.SendTraceTag(6361493u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationManager.WaitForReplicaSync: Replication never reached catch up state for database '{0}' against server '{1}'.", configuration.DatabaseName, configuration.SecondaryServerName);
			throw new DatabaseProviderException(DatabaseProviderError.UndefinedError);
		}
		ULS.SendTraceTag(6361494u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.WaitForReplicaSync: Database '{0}' is in sync with its replica on server '{1}'.", configuration.DatabaseName, configuration.SecondaryServerName);
	}

	private static bool WaitForReplicaSyncInternal(IDatabaseConfiguration configuration, int maxWaitTimeInMinutes)
	{
		bool flag = false;
		int num = 0;
		int num2 = 30000;
		SqlString sqlString = SqlString.Value(configuration.DatabaseName);
		SqlString commandText = SqlString.Format("SELECT [sys].[dm_database_copies].[replication_state_desc]\nFROM [sys].[dm_database_copies]\nINNER JOIN [sys].[databases] ON [sys].[dm_database_copies].[database_id] = [sys].[databases].[database_id]\nWHERE sys.databases.name = {0}", sqlString);
		while (!flag && num <= maxWaitTimeInMinutes * 60 * 1000)
		{
			using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseManagement(configuration);
			using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
			secureSqlCommand.CommandText = commandText;
			string text = (string)secureSqlCommand.ExecuteScalar();
			ULS.SendTraceTag(6361495u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.WaitForReplicaSyncInternal: Database:'{0}'; ReplicationState:'{1}'.", sqlString, text);
			ULS.SendTraceTag(6361496u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.WaitForReplicaSyncInternal: Replication state for database '{0}' against server '{1}' is currently '{2}'. We have waited {3} milliseconds so far.", configuration.DatabaseName, configuration.SecondaryServerName, text, num);
			if (string.IsNullOrEmpty(text) && num >= num2)
			{
				ULS.SendTraceTag(6361497u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationManager.WaitForReplicaSyncInternal: No records found in sys.dm_database_copies for database:'{0}'; ReplicationState:'{1}'; WaitTime:'{2}'ms.", sqlString, text, num);
				flag = true;
			}
			if (text == "CATCH_UP")
			{
				flag = true;
				continue;
			}
			Thread.Sleep(5000);
			num += 5000;
		}
		if (!flag)
		{
			ULS.SendTraceTag(6361498u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationManager.WaitForReplicaSyncInternal: Database:'{0}'; SecondaryServer:'{1}'; replicaInCatchUpState:'{2}'.", configuration.DatabaseName, configuration.SecondaryServerName, flag);
		}
		else
		{
			ULS.SendTraceTag(6361499u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationManager.WaitForReplicaSync: Database '{0}' is in sync with its replica on server '{1}'.", configuration.DatabaseName, configuration.SecondaryServerName);
		}
		return flag;
	}

	private static PowerShellInvoker CreatePowerShellInvokerWithAzureContext(string serverFQDN, NetworkCredential serverCredential)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		PowerShellInvoker powerShellInvoker = new PowerShellInvoker();
		powerShellInvoker.Modules.Add("Azure");
		powerShellInvoker.InputVariables.Add("site", "https://" + serverFQDN);
		powerShellInvoker.InputVariables.Add("serverCredential", (object)new PSCredential(serverCredential.UserName, serverCredential.SecurePassword));
		powerShellInvoker.Commands.Add("$ctx = New-AzureSqlDatabaseServerContext -ManageUrl $site -Credential $serverCredential");
		powerShellInvoker.Commands.Add("$sessionActivityId = $ctx.SessionActivityId");
		powerShellInvoker.LoggedVariableNames.Add("sessionActivityId");
		return powerShellInvoker;
	}

	private static void InitializePartnerServerName(PowerShellInvoker psInvoker, string partnerServerFQDN)
	{
		psInvoker.InputVariables.Add("partnerServer", SqlUtil.GetServerShortName(partnerServerFQDN));
	}

	private static void InitializeDatabaseName(PowerShellInvoker psInvoker, string databaseName)
	{
		psInvoker.InputVariables.Add("databaseName", databaseName);
	}

	private static void InitializeTcpKeepAlive(PowerShellInvoker psInvoker)
	{
		psInvoker.Commands.Add("[System.Net.ServicePointManager]::SetTcpKeepAlive($true, 30000, 1000)");
	}

	private static string GetMaximumLagClause()
	{
		string result = " -MaxLagInMinutes $maximumLag";
		if (ApplicationHost.SessionHost.Settings.RecoveryPointObjective == -1)
		{
			result = string.Empty;
		}
		return result;
	}
}
