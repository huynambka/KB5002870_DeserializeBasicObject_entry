using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Principal;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class CopyManager : ICopyManager, IDisposable
{
	private enum ReplicationStateQueryColumnIndex
	{
		DatabaseName,
		PartnerServerName,
		PartnerDatabaseName,
		DatabaseId,
		CreateDate,
		StartDate,
		PercentComplete,
		ErrorCode,
		ErrorDescription,
		ErrorState,
		ErrorSeverity,
		CopyGuid,
		ReplicationStateDescription,
		IsTargetRole,
		IsInterlinkConnected
	}

	private enum LoginQueryColumnIndex
	{
		LoginName,
		Sid,
		LastModified,
		IsDisabled
	}

	private IDatabaseServerConfiguration m_databaseServerConfiguration;

	private ElevatedSqlConnectionScope m_primaryConnectionScope;

	private ElevatedSqlConnectionScope m_secondaryConnectionScope;

	private bool m_disposed;

	private readonly string ReplicationStateQuery = "SELECT [databases].[name], [database_copies].[partner_server],[database_copies].[partner_database], [database_copies].[database_id], [databases].[create_date], [database_copies].[start_date], [database_copies].[percent_complete], [database_copies].[error_code], [database_copies].[error_desc], [database_copies].[error_state], [database_copies].[error_severity], [database_copies].[copy_guid], [database_copies].[replication_state_desc], [database_copies].[is_target_role], [database_copies].[is_interlink_connected] FROM [sys].[dm_database_copies] database_copies RIGHT OUTER JOIN [sys].[databases] databases ON [database_copies].[database_id] = [databases].[database_id] AND [database_copies].[is_continuous_copy] <> 0 WHERE [databases].[name] <> 'master'";

	private readonly string LoginsQuery = "SELECT [logins].[name], [logins].[sid], [logins].[modify_date],[logins].[is_disabled] FROM [sys].[sql_logins] logins ";

	private ElevatedSqlConnectionScope PrimaryConnectionScope
	{
		get
		{
			if (m_primaryConnectionScope == null)
			{
				m_primaryConnectionScope = DataHost.OpenConnectionForDisasterRecoveryOperations(m_databaseServerConfiguration, m_databaseServerConfiguration.PrimaryServerName);
			}
			return m_primaryConnectionScope;
		}
	}

	private ElevatedSqlConnectionScope SecondaryConnectionScope
	{
		get
		{
			if (m_secondaryConnectionScope == null)
			{
				m_secondaryConnectionScope = DataHost.OpenConnectionForDisasterRecoveryOperations(m_databaseServerConfiguration, m_databaseServerConfiguration.SecondaryServerName);
			}
			return m_secondaryConnectionScope;
		}
	}

	public CopyManager(IDatabaseServerConfiguration databaseServerConfiguration)
	{
		m_databaseServerConfiguration = databaseServerConfiguration;
	}

	private static Dictionary<string, DatabaseLogin> GetLoginsForServer(SecureSqlCommand command)
	{
		ULS.SendTraceTag(7456584u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.GetLoginsForServer: Getting logins for server on: {0}.", command.Connection.DataSource);
		Dictionary<string, DatabaseLogin> dictionary = new Dictionary<string, DatabaseLogin>();
		using SqlDataReader sqlDataReader = command.ExecuteReader();
		while (sqlDataReader.Read())
		{
			DatabaseLogin databaseLogin = new DatabaseLogin(SqlUtil.GetValue<string, LoginQueryColumnIndex>(sqlDataReader, LoginQueryColumnIndex.LoginName), new SecurityIdentifier(SqlUtil.GetValue<byte[], LoginQueryColumnIndex>(sqlDataReader, LoginQueryColumnIndex.Sid), 0), SqlUtil.GetValueWithDefault(sqlDataReader, LoginQueryColumnIndex.LastModified, DateTime.MinValue), !SqlUtil.GetValueWithDefault(sqlDataReader, LoginQueryColumnIndex.IsDisabled, defaultValue: true));
			dictionary.Add(databaseLogin.Name, databaseLogin);
			ULS.SendTraceTag(7456585u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationCopyManager.GetLoginsForServer: Added login for login: {0}, sid: {1}.", databaseLogin.Name, databaseLogin.Sid);
		}
		return dictionary;
	}

	private static Dictionary<string, List<DatabaseStatus>> GetCopyStatusesForServer(SecureSqlCommand command)
	{
		ULS.SendTraceTag(7456586u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.GetCopyStatusesForServer: Getting copy records for server: {0}.", command.Connection.DataSource);
		Dictionary<string, List<DatabaseStatus>> dictionary = new Dictionary<string, List<DatabaseStatus>>();
		using SqlDataReader sqlDataReader = command.ExecuteReader();
		while (sqlDataReader.Read())
		{
			DatabaseStatus databaseStatus = null;
			string text = null;
			string text2 = null;
			string value = SqlUtil.GetValue<string, ReplicationStateQueryColumnIndex>(sqlDataReader, ReplicationStateQueryColumnIndex.DatabaseName);
			DateTime value2 = SqlUtil.GetValue<DateTime, ReplicationStateQueryColumnIndex>(sqlDataReader, ReplicationStateQueryColumnIndex.CreateDate);
			ULS.SendTraceTag(7456587u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationCopyManager.GetCopyStatusesForServer: Getting copy record for: {0}.", value);
			if (!sqlDataReader.IsDBNull(11))
			{
				ULS.SendTraceTag(7456588u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationCopyManager.GetCopyStatusesForServer: Copy record exists for: {0}.", value);
				text2 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.PartnerServerName, string.Empty);
				text = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.PartnerDatabaseName, string.Empty);
				DateTime utcDateTime = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.StartDate, DateTimeOffset.MaxValue).UtcDateTime;
				float valueWithDefault = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.PercentComplete, float.NaN);
				int valueWithDefault2 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.ErrorCode, 0);
				string valueWithDefault3 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.ErrorDescription, string.Empty);
				int valueWithDefault4 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.ErrorSeverity, 0);
				int valueWithDefault5 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.ErrorState, 0);
				Guid valueWithDefault6 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.CopyGuid, Guid.Empty);
				string valueWithDefault7 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.ReplicationStateDescription, string.Empty);
				bool valueWithDefault8 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.IsTargetRole, defaultValue: false);
				bool valueWithDefault9 = SqlUtil.GetValueWithDefault(sqlDataReader, ReplicationStateQueryColumnIndex.IsInterlinkConnected, defaultValue: false);
				databaseStatus = new DatabaseStatus(value, value2, new DatabaseCopyStatus(text2, utcDateTime, valueWithDefault, valueWithDefault2, valueWithDefault3, valueWithDefault4, valueWithDefault5, valueWithDefault6, valueWithDefault7, valueWithDefault8, valueWithDefault9));
			}
			else
			{
				ULS.SendTraceTag(7456589u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationCopyManager.GetCopyStatusesForServer: Copy record doesn't exist for: {0}.", value);
				databaseStatus = new DatabaseStatus(value, value2);
			}
			if (!string.IsNullOrWhiteSpace(text) && databaseStatus.DatabaseName != text)
			{
				ULS.SendTraceTag(7456590u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationCopyManager.GetDatabaseCopyStatusForServer: Duplicate row in copies table for database: {0}, partner database: {1}.", databaseStatus.DatabaseName, text);
				continue;
			}
			if (dictionary.TryGetValue(databaseStatus.DatabaseName, out var value3))
			{
				ULS.SendTraceTag(7456591u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationCopyManager.GetDatabaseCopyStatusForServer: Duplicate row(s) in copies table for database: {0}, partner server: {1}. Any copies to a server that isn't configured as the secondary will be stopped.", databaseStatus.DatabaseName, text2);
			}
			else
			{
				ULS.SendTraceTag(7456592u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "GeoReplicationCopyManager.GetCopyStatusesForServer: Added copy record for: {0}.", value);
				value3 = new List<DatabaseStatus>();
				dictionary.Add(databaseStatus.DatabaseName, value3);
			}
			value3.Add(databaseStatus);
		}
		return dictionary;
	}

	public void GetLoginsForServer(out Dictionary<string, DatabaseLogin> primaryLoginStatuses, out Dictionary<string, DatabaseLogin> secondaryLoginStatuses)
	{
		ULS.SendTraceTag(7456593u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.GetLoginsForServer: Getting logins for primary server: {0}, secondary server: {1}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName);
		SqlString commandText = SqlString.Constant(LoginsQuery);
		using (SecureSqlCommand secureSqlCommand = PrimaryConnectionScope.Connection.CreateCommand())
		{
			secureSqlCommand.CommandText = commandText;
			primaryLoginStatuses = GetLoginsForServer(secureSqlCommand);
		}
		using (SecureSqlCommand secureSqlCommand2 = SecondaryConnectionScope.Connection.CreateCommand())
		{
			secureSqlCommand2.CommandText = commandText;
			secondaryLoginStatuses = GetLoginsForServer(secureSqlCommand2);
		}
		ULS.SendTraceTag(7456594u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.GetLoginsForServer: Got logins for primary server: {0}, secondary server: {1}, primary logins count {2}, secondary logins count: {3}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, primaryLoginStatuses.Count, secondaryLoginStatuses.Count);
	}

	public void GetDatabaseCopyStatus(out Dictionary<string, List<DatabaseStatus>> primaryCopyStatuses, out Dictionary<string, List<DatabaseStatus>> secondaryCopyStatuses)
	{
		string primaryServerName = m_databaseServerConfiguration.PrimaryServerName;
		string secondaryServerName = m_databaseServerConfiguration.SecondaryServerName;
		ULS.SendTraceTag(7456595u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.GetDatabaseCopyStatus: Getting copies for primary server: {0}, secondary server: {1}.", primaryServerName, secondaryServerName);
		SqlString commandText = SqlString.Constant(ReplicationStateQuery);
		SqlString commandText2 = SqlString.Constant(ReplicationStateQuery);
		using (SecureSqlCommand secureSqlCommand = PrimaryConnectionScope.Connection.CreateCommand())
		{
			secureSqlCommand.CommandText = commandText;
			primaryCopyStatuses = GetCopyStatusesForServer(secureSqlCommand);
		}
		using (SecureSqlCommand secureSqlCommand2 = SecondaryConnectionScope.Connection.CreateCommand())
		{
			secureSqlCommand2.CommandText = commandText2;
			secondaryCopyStatuses = GetCopyStatusesForServer(secureSqlCommand2);
		}
		ULS.SendTraceTag(7456596u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.GetDatabaseCopyStatus: Got copies for primary server: {0}, secondary server: {1}, primary statuses count {2}, secondary statuses count: {3}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, primaryCopyStatuses.Count, secondaryCopyStatuses.Count);
	}

	public void StartCopy(string databaseName)
	{
		ULS.SendTraceTag(7456597u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.StartCopy: Starting copy for primary server: {0}, secondary server: {1}, database: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, databaseName);
		Manager.StartReplicatingExistingDatabase(m_databaseServerConfiguration, databaseName);
		ULS.SendTraceTag(7456598u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.StartCopy: Started copy for primary server: {0}, secondary server: {1}, database: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, databaseName);
	}

	public void ResetCopy(string databaseName, bool stopOnPrimary, bool stopOnSecondary)
	{
		ULS.SendTraceTag(7456599u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.ResetCopy: Starting copy for primary server: {0}, secondary server: {1}, database: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, databaseName);
		Manager.DropDatabase(m_databaseServerConfiguration, m_databaseServerConfiguration.SecondaryServerName, databaseName, force: true);
		if (stopOnSecondary)
		{
			ULS.SendTraceTag(7456600u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.ResetCopy: Stopping copy on secondary server: secondary server: {0}, database: {1}.", m_databaseServerConfiguration.SecondaryServerName, databaseName);
			Manager.StopReplication(m_databaseServerConfiguration, databaseName, stopOnSecondary: true, forcedTermination: true);
		}
		if (stopOnPrimary)
		{
			ULS.SendTraceTag(7456601u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.ResetCopy: Stopping copy on primary server: {0}, secondary server: {1}, database: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, databaseName);
			Manager.StopReplication(m_databaseServerConfiguration, databaseName, stopOnSecondary: false, forcedTermination: true);
		}
		Manager.StartReplicatingExistingDatabase(m_databaseServerConfiguration, databaseName);
		ULS.SendTraceTag(7456602u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.ResetCopy: Started copy for primary server: {0}, secondary server: {1}, database: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, databaseName);
	}

	public void StopCopy(string databaseName, string secondaryServerName)
	{
		Manager.StopReplication(m_databaseServerConfiguration, m_databaseServerConfiguration.PrimaryServerName, secondaryServerName, databaseName, throwOnFailure: false, forcedTermination: true);
	}

	public void SyncLogins(IDatabaseConfiguration databaseConfiguration, IEnumerable<LoginConfiguration> logins, IDictionary<string, SecurityIdentifier> sidsForLogins)
	{
		string text = string.Join(", ", sidsForLogins.Keys);
		ULS.SendTraceTag(7456603u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.SyncLogins: Syncing logins from primary server: {0}, to secondary server: {1}, logins: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, text);
		using (IServer primaryServer = ServerFactory.Create(databaseConfiguration))
		{
			using IServer secondaryServer = ServerFactory.Create(databaseConfiguration.GetSecondaryDatabaseConfiguration());
			SyncLogins(primaryServer, secondaryServer, logins, sidsForLogins);
		}
		ULS.SendTraceTag(7456604u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.SyncLogins: Synced logins from primary server: {0}, to secondary server: {1}, logins: {2}.", m_databaseServerConfiguration.ServerName, m_databaseServerConfiguration.SecondaryServerName, text);
	}

	internal static void SyncLogins(IServer primaryServer, IServer secondaryServer, IEnumerable<NetworkCredential> logins, IDictionary<string, SecurityIdentifier> sidsForLogins)
	{
		bool flag = false;
		foreach (NetworkCredential login in logins)
		{
			if (!primaryServer.Logins.Exists(login.UserName))
			{
				ULS.SendTraceTag(7456605u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationCopyManager.SyncLogins: Login {0} does not exist on the source server, recreating login on primary server.", login.UserName);
				primaryServer.Logins.Recreate(login);
				flag = true;
			}
		}
		ULS.SendTraceTag(7456606u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "GeoReplicationCopyManager.SyncLogins: Copying credentials.");
		if (sidsForLogins != null && !flag)
		{
			secondaryServer.Logins.Recreate(logins, sidsForLogins);
			return;
		}
		IDictionary<string, byte[]> identifiers = primaryServer.Logins.GetIdentifiers(logins.Select((NetworkCredential c) => c.UserName));
		secondaryServer.Logins.Recreate(logins, identifiers);
	}

	public void SyncLoginsEnabled(IEnumerable<DatabaseLoginRelationship> databaseLoginRelationships)
	{
		foreach (DatabaseLoginRelationship databaseLoginRelationship in databaseLoginRelationships)
		{
			SqlString sqlString = SqlString.Constant((databaseLoginRelationship.PrimaryLoginStatus != null) ? databaseLoginRelationship.PrimaryLoginStatus.Name : databaseLoginRelationship.SecondaryLoginStatus.Name);
			bool flag = databaseLoginRelationship.PrimaryLoginStatus != null && databaseLoginRelationship.PrimaryLoginStatus.Enabled;
			if (databaseLoginRelationship.SecondaryLoginStatus != null && databaseLoginRelationship.SecondaryLoginStatus.Enabled != flag)
			{
				using SecureSqlCommand secureSqlCommand = SecondaryConnectionScope.Connection.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Format("ALTER LOGIN {0} {1}", sqlString, SqlString.Constant(flag ? "ENABLE" : "DISABLE"));
				secureSqlCommand.ExecuteNonQuery();
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (m_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (m_primaryConnectionScope != null)
			{
				m_primaryConnectionScope.Dispose();
			}
			if (m_secondaryConnectionScope != null)
			{
				m_secondaryConnectionScope.Dispose();
			}
		}
		m_primaryConnectionScope = null;
		m_secondaryConnectionScope = null;
		m_disposed = true;
	}

	public void GetDatabaseCopyStatus(out Dictionary<string, DatabaseStatus> primaryCopyStatuses, out Dictionary<string, DatabaseStatus> secondaryCopyStatuses)
	{
		throw new NotImplementedException();
	}
}
