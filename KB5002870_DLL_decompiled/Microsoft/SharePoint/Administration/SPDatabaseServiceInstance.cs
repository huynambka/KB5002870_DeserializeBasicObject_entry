using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("3112E92F-B97D-481e-8CEB-03FDE15ED1A7")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseServiceInstance : SPServiceInstance
{
	private enum PermissionOperation
	{
		Grant,
		Revoke
	}

	private DateTime m_LastBusyRefresh = DateTime.MinValue;

	private int m_InUtilizationRefresh;

	internal double m_Utilization;

	[Persisted]
	private SPDatabaseServiceInstanceAuth m_AuthMode;

	[Persisted]
	private SPSecureDBCredential m_CredentialSettings;

	private bool m_EnsurePermission = true;

	[Persisted]
	internal TimeSpan PerformanceMetricsRefreshInterval = new TimeSpan(0, 5, 0);

	internal static Guid SQLAzurePoolUtilizationKillSwitch = new Guid("01E0725E-9744-46DF-AB6B-8396566D213D");

	internal SPDatabaseService DatabaseService => base.Service as SPDatabaseService;

	public SPDatabaseCollection Databases => new SPDatabaseCollection(this);

	public string NormalizedDataSource => SPSqlConnectionString.GetNormalizedDataSource(base.Server.Name, Name);

	public override string DisplayName => NormalizedDataSource;

	public SPDatabaseServiceInstanceAuth AuthMode
	{
		get
		{
			return m_AuthMode;
		}
		set
		{
			m_AuthMode = value;
		}
	}

	public SPSecureDBCredential SecureDBCredential
	{
		get
		{
			if (base.Server.IsSqlAzure && base.Farm != null && base.Farm.AzureDBCredSettings != null && base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection != null)
			{
				return base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection;
			}
			if (m_CredentialSettings == null)
			{
				string name = base.Server.Name + ":" + Name + ":master";
				if (m_CredentialSettings == null)
				{
					bool isSqlAzure = base.Server.IsSqlAzure;
					m_CredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(name, isSqlAzure, SPUtilityInternal.VKEY_FPSEFarmCredentials, this);
				}
			}
			return m_CredentialSettings;
		}
	}

	public bool EnsurePermissionsOnUpdate
	{
		get
		{
			return m_EnsurePermission;
		}
		set
		{
			m_EnsurePermission = value;
		}
	}

	internal double Utilization
	{
		get
		{
			UpdateUtilization();
			return m_Utilization;
		}
		set
		{
			m_Utilization = value;
		}
	}

	public SPDatabaseServiceInstance()
	{
	}

	public SPDatabaseServiceInstance(string name, SPServer server, SPDatabaseService service)
		: base(name, server, service)
	{
		Status = SPObjectStatus.Online;
	}

	internal void FixPermission()
	{
		if (base.Farm != null && base.Farm.TimerService != null)
		{
			bool isMachineAccount = false;
			SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
			if (processIdentity != null)
			{
				SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.Server, out isMachineAccount);
				GrantViewServerStatePermission(machineRelativeSecurityIdentifier);
				GrantAlterAnyEventSessionPermission(machineRelativeSecurityIdentifier);
				RevokeControlServerPermission(machineRelativeSecurityIdentifier);
			}
		}
	}

	public override void Update()
	{
		base.Update();
		if (EnsurePermissionsOnUpdate)
		{
			FixPermission();
		}
		else
		{
			EnsurePermissionsOnUpdate = true;
		}
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		return true;
	}

	public void GrantViewServerStatePermission(SecurityIdentifier sid)
	{
		UpdateServerPermission(sid, PermissionOperation.Grant, "VIEW SERVER STATE");
	}

	public void RevokeViewServerStatePermission(SecurityIdentifier sid)
	{
		UpdateServerPermission(sid, PermissionOperation.Revoke, "VIEW SERVER STATE");
	}

	public void GrantControlServerPermission(SecurityIdentifier sid)
	{
		UpdateServerPermission(sid, PermissionOperation.Grant, "CONTROL SERVER");
	}

	public void RevokeControlServerPermission(SecurityIdentifier sid)
	{
		UpdateServerPermission(sid, PermissionOperation.Revoke, "CONTROL SERVER");
	}

	public void GrantAlterAnyEventSessionPermission(SecurityIdentifier sid)
	{
		UpdateServerPermission(sid, PermissionOperation.Grant, "ALTER ANY EVENT SESSION");
	}

	public void RevokeAlterAnyEventSessionPermission(SecurityIdentifier sid)
	{
		UpdateServerPermission(sid, PermissionOperation.Revoke, "ALTER ANY EVENT SESSION");
	}

	private void UpdateServerPermission(SecurityIdentifier sid, PermissionOperation operation, string permission)
	{
		if (AuthMode == SPDatabaseServiceInstanceAuth.SqlAuth)
		{
			ULS.SendTraceTag(942962996u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}ing {1} permission for {2}. in SQL Azure server, do nothing.", operation.ToString(), permission, sid.ToString());
			return;
		}
		ULS.SendTraceTag(3446281u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}ing {1} permission for {2}.", operation.ToString(), permission, sid.ToString());
		try
		{
			if (sid == null)
			{
				throw new ArgumentNullException("sid");
			}
			using (SqlCommand sqlCommand = SPDatabase.GetBasicSecurityCommand())
			{
				sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, "DECLARE @command nvarchar(1000) if (@user_name is not null) exec sp_grantlogin @user_name SELECT @command =  N'{0} {1} {2} [' + @user_name + ']' EXEC (@command) ", new object[3]
				{
					(operation == PermissionOperation.Grant) ? "GRANT" : "REVOKE",
					permission,
					(operation == PermissionOperation.Grant) ? "TO" : "FROM"
				});
				SPDatabase.BindSidParameter(sqlCommand, sid);
				GetMasterSession().ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(942962997u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0} permission updated successfully.", permission);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942962998u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An error occured while granting {0} permission. {1}.  This is expected in cases where the administrator does not have permission to make security changes in sql.  Some throttling and monitoring features that analyze load on the sql server will be unavailable until the account used by the timer service has {0} permissions on this sql instance.", permission, ex.Message);
		}
	}

	internal static void EnsureAzureUserForMasterDB(string user, SqlSession connectionSession)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (connectionSession.IsSqlAzure)
		{
			if (!SPDatabase.IsUserExists(user, connectionSession))
			{
				SPDatabase.CreateAzureUser(user, connectionSession);
			}
			SPDatabase.AddAzureUserToRole(user, "dbmanager", connectionSession);
			SPDatabase.AddAzureUserToRole(user, "loginmanager", connectionSession);
		}
		else
		{
			ULS.SendTraceTag(3699272u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure DBs");
		}
	}

	public bool EnsureSQLAuthUser(string username, SecureString securepassword, bool asDatabaseAdmin)
	{
		bool result = true;
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (AuthMode == SPDatabaseServiceInstanceAuth.Integrated)
		{
			ULS.SendTraceTag(3699273u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Auth Database Service Instance. ");
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		string text = SPSecureString.ToString(securepassword);
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentNullException("securepassword");
		}
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = "SELECT name, is_disabled FROM sys.sql_logins WHERE name = @user_name";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
			sqlParameter.Value = username;
			SqlSession masterSession = GetMasterSession();
			using SqlDataReader sqlDataReader = masterSession.ExecuteReader(sqlCommand);
			try
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					bool flag = (bool)sqlDataReader.GetValue(1);
					sqlDataReader.Close();
					using (SqlCommand sqlCommand2 = new SqlCommand())
					{
						sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "ALTER LOGIN  {0} WITH PASSWORD =  '{1}';", new object[2]
						{
							SqlSession.QuoteIdentifier(username),
							text
						});
						sqlCommand2.CommandTimeout = 0;
						sqlCommand2.CommandType = CommandType.Text;
						masterSession.ExecuteNonQuery(sqlCommand2);
						result = false;
					}
					if (flag)
					{
						using SqlCommand sqlCommand3 = new SqlCommand();
						sqlCommand3.CommandText = string.Format(CultureInfo.InvariantCulture, "ALTER LOGIN  {0} ENABLE;", new object[1] { SqlSession.QuoteIdentifier(username) });
						sqlCommand3.CommandTimeout = 0;
						sqlCommand3.CommandType = CommandType.Text;
						masterSession.ExecuteNonQuery(sqlCommand3);
					}
				}
				else
				{
					using SqlCommand sqlCommand4 = new SqlCommand();
					sqlCommand4.CommandText = string.Format(CultureInfo.InvariantCulture, "CREATE LOGIN  {0} WITH PASSWORD = '{1}' ;", new object[2]
					{
						SqlSession.QuoteIdentifier(username),
						text
					});
					sqlCommand4.CommandTimeout = 0;
					sqlCommand4.CommandType = CommandType.Text;
					masterSession.ExecuteNonQuery(sqlCommand4);
				}
				if (base.Server.IsSqlAzure)
				{
					using SqlCommand sqlCommand5 = new SqlCommand();
					sqlCommand5.CommandType = CommandType.Text;
					sqlCommand5.CommandText = string.Format(CultureInfo.InvariantCulture, "\r\n                                                    If not Exists ( \r\n\t                                                    select users.name from sys.sysusers users\r\n\t                                                    join sys.sql_logins logins on users.sid = logins.sid\r\n\t                                                    where logins.name = '{0}' \r\n\t                                                    )\r\n                                                    Begin\r\n\t                                                    CREATE USER {1} FROM LOGIN {1}\r\n                                                    End", new object[2]
					{
						username,
						SqlSession.QuoteIdentifier(username)
					});
					try
					{
						masterSession.ExecuteNonQuery(sqlCommand5);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(9193566u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant connect rights to the user {0} access.The following information was provided with this error: {1}", username, ex.Message);
					}
				}
			}
			catch (SqlException)
			{
				ULS.SendTraceTag(3699274u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to create login  {0} in master session for DB  {1}.", username, Name);
				throw;
			}
		}
		if (asDatabaseAdmin)
		{
			EnsureAzureUserForMasterDB(username, GetMasterSession());
		}
		return result;
	}

	internal void ChangeAzureServerAdminPassword(string username, string password, string oldpassword)
	{
		bool flag = false;
		bool bIsSQLAzure = base.Server.IsSqlAzure;
		if (!base.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (!bIsSQLAzure)
		{
			ULS.SendTraceTag(7201632u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Auth Database Service Instance. ");
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		if (string.IsNullOrEmpty(password))
		{
			throw new ArgumentNullException("password");
		}
		if (string.IsNullOrEmpty(oldpassword))
		{
			throw new ArgumentNullException("oldpassword");
		}
		try
		{
			ValidateDatabaseServer(NormalizedDataSource, username, password, out bIsSQLAzure);
			flag = true;
		}
		catch
		{
			flag = false;
		}
		if (flag)
		{
			return;
		}
		try
		{
			SqlSession masterSession = GetMasterSession();
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "ALTER LOGIN  {0} WITH PASSWORD =  '{1}' old_password='{2}';", new object[3]
			{
				SqlSession.QuoteIdentifier(username),
				password,
				oldpassword
			});
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandType = CommandType.Text;
			masterSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException)
		{
			ULS.SendTraceTag(7201633u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to alter login  {0} in master session for server  {1}.", username, NormalizedDataSource);
			throw;
		}
	}

	public void ChangeSQLAuthUserCredentialForDBs(string username, SecureString securepassword, string Role)
	{
		bool asDatabaseAdmin = false;
		if (Role == "db_owner")
		{
			asDatabaseAdmin = true;
		}
		EnsureSQLAuthUser(username, securepassword, asDatabaseAdmin);
		foreach (SPDatabase database in Databases)
		{
			if (database is SPContentDatabase)
			{
				database.AddLogon(username, securepassword, Role, ensureUserExists: false);
			}
		}
	}

	internal void PushFarmLevelAzureCredentials()
	{
		if (!base.Server.IsSqlAzure || !(base.Farm != null) || !base.Farm.HasFarmLevelAzureCredentials)
		{
			ULS.SendTraceTag(6907971u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure server. ");
			throw new SPException("this method should only work for SQL Azure server.");
		}
		if (m_CredentialSettings == null)
		{
			string name = base.Server.Name + ":" + Name + ":master";
			if (m_CredentialSettings == null)
			{
				m_CredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(name, bNeedEncrypt: true, SPUtilityInternal.VKEY_FPSEFarmCredentials, this);
			}
		}
		m_CredentialSettings.Username = base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettings.Username;
		m_CredentialSettings.Password = base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettings.Password;
		m_CredentialSettings.Update();
		foreach (SPDatabase database in Databases)
		{
			if (base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings != null)
			{
				database.DboSecureDBCredential.Username = base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username;
				database.DboSecureDBCredential.Password = base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password;
				database.DboSecureDBCredential.Update();
			}
			if (base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings != null)
			{
				database.DbaccessSecureDBCredential.Username = base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
				database.DbaccessSecureDBCredential.Password = base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
				database.DbaccessSecureDBCredential.Update();
			}
		}
	}

	internal void DropAzureUser(string user)
	{
		if (!base.Server.IsSqlAzure)
		{
			ULS.SendTraceTag(6907972u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure server. ");
			throw new SPException("this method should only work for SQL Azure server.");
		}
		if (string.Compare(user, SecureDBCredential.Username, StringComparison.OrdinalIgnoreCase) == 0)
		{
			throw new SPException("this user is still in use.");
		}
		if (!base.Server.IsSqlAzure)
		{
			ULS.SendTraceTag(6907973u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure server. ");
			throw new NotImplementedException("This is only implemented for Azure databases");
		}
		foreach (SPDatabase database in Databases)
		{
			try
			{
				database.DropAzureUser(user);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9193567u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The dropping of the user {0} failed on datbase {1}. {2}", user, database.Name, ex);
			}
		}
		SqlSession masterSession = GetMasterSession();
		SPDatabase.DropAzureUser(user, masterSession);
	}

	internal static void ValidateDatabaseServer(string datasource, string strDatabaseUsername, string securepassword, out bool bIsSQLAzure)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.InitialCatalog = "master";
		sqlConnectionStringBuilder.DataSource = datasource;
		bIsSQLAzure = false;
		if (!string.IsNullOrEmpty(strDatabaseUsername) && !string.IsNullOrEmpty(securepassword))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = strDatabaseUsername;
			sqlConnectionStringBuilder.Password = securepassword;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		try
		{
			SqlSession masterSessionForProvisioning = GetMasterSessionForProvisioning(sqlConnectionStringBuilder.ToString());
			if (!SPManager.SqlServerMinimumVersion(masterSessionForProvisioning, out var _, out var _, out var _, out var _, out bIsSQLAzure, out var message))
			{
				ULSEvent.eventWSSUnsupportedSQLVersion.Send(message);
				throw new SPException(message);
			}
		}
		catch (Exception ex)
		{
			string strMessage = ((!sqlConnectionStringBuilder.IntegratedSecurity) ? SPResource.GetString("InvalidDatabaseServerWithUser", datasource, strDatabaseUsername, ex.Message) : SPResource.GetString("InvalidDatabaseServer", datasource, ex.Message));
			throw new SPException(strMessage);
		}
	}

	internal void SetSqlTracePermission(SPProcessIdentity timerIdentity)
	{
		if (base.Server.IsSqlAzure)
		{
			return;
		}
		SPDatabaseService sPDatabaseService = base.Service as SPDatabaseService;
		try
		{
			string cmdText = (sPDatabaseService.SqlTraceEnabled ? "grant alter trace to " : "revoke alter trace to ") + SqlSession.QuoteIdentifier(timerIdentity.Username) + ";";
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.Text;
			GetMasterSession().ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4469666u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to change trace permission on server [{0}]: {1}", DisplayName, ex.Message);
		}
	}

	internal SqlSession GetMasterSession(bool pooling = true)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.InitialCatalog = "master";
		sqlConnectionStringBuilder.DataSource = NormalizedDataSource;
		if (AuthMode == SPDatabaseServiceInstanceAuth.SqlAuth)
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = SecureDBCredential.Username;
			sqlConnectionStringBuilder.Password = SecureDBCredential.Password;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		sqlConnectionStringBuilder.Pooling = pooling;
		return new SqlSession(sqlConnectionStringBuilder.ToString());
	}

	internal SqlSession GetMasterSessionForProvisioning()
	{
		return GetMasterSession(pooling: false);
	}

	internal static SqlSession GetMasterSessionForProvisioning(string connString)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connString);
		sqlConnectionStringBuilder.InitialCatalog = "master";
		sqlConnectionStringBuilder.Pooling = false;
		if (!SPKillSwitch.IsActivated(new Guid("0fe5cda0-2a5a-4b20-beb5-1b1600b93dbe"), "11/28/2016", "Force Master access is done by server admin account") && !sqlConnectionStringBuilder.IntegratedSecurity)
		{
			SPFarm local = SPFarm.Local;
			if (local != null && local.AzureDBCredSettings != null && local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection != null)
			{
				SPSecureDBCredential azureServerAdminCredentialSettingsForConnection = local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection;
				if (azureServerAdminCredentialSettingsForConnection != null && sqlConnectionStringBuilder.UserID != azureServerAdminCredentialSettingsForConnection.Username)
				{
					ULS.SendTraceTag(20979845u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "GetMasterSessionForProvisioning was passed in a connectionstring using {0} user account. We switched to the real admin user {1}", sqlConnectionStringBuilder.UserID, azureServerAdminCredentialSettingsForConnection.Username);
					sqlConnectionStringBuilder.UserID = azureServerAdminCredentialSettingsForConnection.Username;
					sqlConnectionStringBuilder.Password = azureServerAdminCredentialSettingsForConnection.Password;
				}
			}
		}
		return new SqlSession(sqlConnectionStringBuilder.ToString());
	}

	internal static SqlSession GetSessionForProvisioning(SqlConnectionStringBuilder sb)
	{
		return GetSessionForProvisioning(sb.ToString());
	}

	internal static SqlSession GetSessionForProvisioning(SafeSqlConnectionStringBuilder sb)
	{
		return GetSessionForProvisioning(sb.ToString());
	}

	internal static SqlSession GetSessionForProvisioning(string connString)
	{
		return new SqlSession(connString);
	}

	private double UpdateUtilization()
	{
		if (SPKillSwitch.IsActivated(SQLAzurePoolUtilizationKillSwitch, "2018/06/06", "SQLAzurePoolUtilizationKillSwitch"))
		{
			return 0.0;
		}
		try
		{
			SPDatabase.RefreshPerformanceMetrics(ref m_LastBusyRefresh, ref m_Utilization, ref m_InUtilizationRefresh, PerformanceMetricsRefreshInterval, GetMasterSession(), SPDatabase.MetricsLevel.Pool);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35479552u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Refreshing database elastic pool performance metrics failed {0}.", ex.Message);
			m_Utilization = 0.0;
		}
		return m_Utilization;
	}
}
