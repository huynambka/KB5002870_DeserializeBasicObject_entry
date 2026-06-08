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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200084E RID: 2126
	[Guid("3112E92F-B97D-481e-8CEB-03FDE15ED1A7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDatabaseServiceInstance : SPServiceInstance
	{
		// Token: 0x17001845 RID: 6213
		// (get) Token: 0x06005725 RID: 22309 RVA: 0x002A0DF1 File Offset: 0x0029EFF1
		internal SPDatabaseService DatabaseService
		{
			get
			{
				return base.Service as SPDatabaseService;
			}
		}

		// Token: 0x17001846 RID: 6214
		// (get) Token: 0x06005726 RID: 22310 RVA: 0x002A0DFE File Offset: 0x0029EFFE
		public SPDatabaseCollection Databases
		{
			get
			{
				return new SPDatabaseCollection(this);
			}
		}

		// Token: 0x17001847 RID: 6215
		// (get) Token: 0x06005727 RID: 22311 RVA: 0x002A0E06 File Offset: 0x0029F006
		public string NormalizedDataSource
		{
			get
			{
				return SPSqlConnectionString.GetNormalizedDataSource(base.Server.Name, this.Name);
			}
		}

		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x06005728 RID: 22312 RVA: 0x002A0E1E File Offset: 0x0029F01E
		public override string DisplayName
		{
			get
			{
				return this.NormalizedDataSource;
			}
		}

		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x06005729 RID: 22313 RVA: 0x002A0E26 File Offset: 0x0029F026
		// (set) Token: 0x0600572A RID: 22314 RVA: 0x002A0E2E File Offset: 0x0029F02E
		public SPDatabaseServiceInstanceAuth AuthMode
		{
			get
			{
				return this.m_AuthMode;
			}
			set
			{
				this.m_AuthMode = value;
			}
		}

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x0600572B RID: 22315 RVA: 0x002A0E38 File Offset: 0x0029F038
		public SPSecureDBCredential SecureDBCredential
		{
			get
			{
				if (base.Server.IsSqlAzure && base.Farm != null && base.Farm.AzureDBCredSettings != null && base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection != null)
				{
					return base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection;
				}
				if (this.m_CredentialSettings == null)
				{
					string text = base.Server.Name + ":" + this.Name + ":master";
					if (this.m_CredentialSettings == null)
					{
						bool isSqlAzure = base.Server.IsSqlAzure;
						this.m_CredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(text, isSqlAzure, SPUtilityInternal.VKEY_FPSEFarmCredentials, this);
					}
				}
				return this.m_CredentialSettings;
			}
		}

		// Token: 0x1700184B RID: 6219
		// (get) Token: 0x0600572C RID: 22316 RVA: 0x002A0EFE File Offset: 0x0029F0FE
		// (set) Token: 0x0600572D RID: 22317 RVA: 0x002A0F06 File Offset: 0x0029F106
		public bool EnsurePermissionsOnUpdate
		{
			get
			{
				return this.m_EnsurePermission;
			}
			set
			{
				this.m_EnsurePermission = value;
			}
		}

		// Token: 0x1700184C RID: 6220
		// (get) Token: 0x0600572E RID: 22318 RVA: 0x002A0F0F File Offset: 0x0029F10F
		// (set) Token: 0x0600572F RID: 22319 RVA: 0x002A0F1E File Offset: 0x0029F11E
		internal double Utilization
		{
			get
			{
				this.UpdateUtilization();
				return this.m_Utilization;
			}
			set
			{
				this.m_Utilization = value;
			}
		}

		// Token: 0x06005730 RID: 22320 RVA: 0x002A0F27 File Offset: 0x0029F127
		public SPDatabaseServiceInstance()
		{
		}

		// Token: 0x06005731 RID: 22321 RVA: 0x002A0F4F File Offset: 0x0029F14F
		public SPDatabaseServiceInstance(string name, SPServer server, SPDatabaseService service)
			: base(name, server, service)
		{
			this.Status = SPObjectStatus.Online;
		}

		// Token: 0x06005732 RID: 22322 RVA: 0x002A0F84 File Offset: 0x0029F184
		internal void FixPermission()
		{
			if (base.Farm != null && base.Farm.TimerService != null)
			{
				bool flag = false;
				SPProcessIdentity processIdentity = base.Farm.TimerService.ProcessIdentity;
				if (processIdentity != null)
				{
					SecurityIdentifier machineRelativeSecurityIdentifier = processIdentity.GetMachineRelativeSecurityIdentifier(base.Server, out flag);
					this.GrantViewServerStatePermission(machineRelativeSecurityIdentifier);
					this.GrantAlterAnyEventSessionPermission(machineRelativeSecurityIdentifier);
					this.RevokeControlServerPermission(machineRelativeSecurityIdentifier);
				}
			}
		}

		// Token: 0x06005733 RID: 22323 RVA: 0x002A0FF2 File Offset: 0x0029F1F2
		public override void Update()
		{
			base.Update();
			if (this.EnsurePermissionsOnUpdate)
			{
				this.FixPermission();
				return;
			}
			this.EnsurePermissionsOnUpdate = true;
		}

		// Token: 0x06005734 RID: 22324 RVA: 0x002A1010 File Offset: 0x0029F210
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return true;
		}

		// Token: 0x06005735 RID: 22325 RVA: 0x002A1013 File Offset: 0x0029F213
		public void GrantViewServerStatePermission(SecurityIdentifier sid)
		{
			this.UpdateServerPermission(sid, SPDatabaseServiceInstance.PermissionOperation.Grant, "VIEW SERVER STATE");
		}

		// Token: 0x06005736 RID: 22326 RVA: 0x002A1022 File Offset: 0x0029F222
		public void RevokeViewServerStatePermission(SecurityIdentifier sid)
		{
			this.UpdateServerPermission(sid, SPDatabaseServiceInstance.PermissionOperation.Revoke, "VIEW SERVER STATE");
		}

		// Token: 0x06005737 RID: 22327 RVA: 0x002A1031 File Offset: 0x0029F231
		public void GrantControlServerPermission(SecurityIdentifier sid)
		{
			this.UpdateServerPermission(sid, SPDatabaseServiceInstance.PermissionOperation.Grant, "CONTROL SERVER");
		}

		// Token: 0x06005738 RID: 22328 RVA: 0x002A1040 File Offset: 0x0029F240
		public void RevokeControlServerPermission(SecurityIdentifier sid)
		{
			this.UpdateServerPermission(sid, SPDatabaseServiceInstance.PermissionOperation.Revoke, "CONTROL SERVER");
		}

		// Token: 0x06005739 RID: 22329 RVA: 0x002A104F File Offset: 0x0029F24F
		public void GrantAlterAnyEventSessionPermission(SecurityIdentifier sid)
		{
			this.UpdateServerPermission(sid, SPDatabaseServiceInstance.PermissionOperation.Grant, "ALTER ANY EVENT SESSION");
		}

		// Token: 0x0600573A RID: 22330 RVA: 0x002A105E File Offset: 0x0029F25E
		public void RevokeAlterAnyEventSessionPermission(SecurityIdentifier sid)
		{
			this.UpdateServerPermission(sid, SPDatabaseServiceInstance.PermissionOperation.Revoke, "ALTER ANY EVENT SESSION");
		}

		// Token: 0x0600573B RID: 22331 RVA: 0x002A1070 File Offset: 0x0029F270
		private void UpdateServerPermission(SecurityIdentifier sid, SPDatabaseServiceInstance.PermissionOperation operation, string permission)
		{
			if (this.AuthMode == SPDatabaseServiceInstanceAuth.SqlAuth)
			{
				ULS.SendTraceTag(942962996U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}ing {1} permission for {2}. in SQL Azure server, do nothing.", new object[]
				{
					operation.ToString(),
					permission,
					sid.ToString()
				});
				return;
			}
			ULS.SendTraceTag(3446281U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}ing {1} permission for {2}.", new object[]
			{
				operation.ToString(),
				permission,
				sid.ToString()
			});
			try
			{
				if (sid == null)
				{
					throw new ArgumentNullException("sid");
				}
				using (SqlCommand basicSecurityCommand = SPDatabase.GetBasicSecurityCommand())
				{
					SqlCommand sqlCommand = basicSecurityCommand;
					sqlCommand.CommandText += string.Format(CultureInfo.InvariantCulture, "DECLARE @command nvarchar(1000) if (@user_name is not null) exec sp_grantlogin @user_name SELECT @command =  N'{0} {1} {2} [' + @user_name + ']' EXEC (@command) ", new object[]
					{
						(operation == SPDatabaseServiceInstance.PermissionOperation.Grant) ? "GRANT" : "REVOKE",
						permission,
						(operation == SPDatabaseServiceInstance.PermissionOperation.Grant) ? "TO" : "FROM"
					});
					SPDatabase.BindSidParameter(basicSecurityCommand, sid);
					this.GetMasterSession(true).ExecuteNonQuery(basicSecurityCommand);
				}
				ULS.SendTraceTag(942962997U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0} permission updated successfully.", new object[] { permission });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(942962998U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "An error occured while granting {0} permission. {1}.  This is expected in cases where the administrator does not have permission to make security changes in sql.  Some throttling and monitoring features that analyze load on the sql server will be unavailable until the account used by the timer service has {0} permissions on this sql instance.", new object[] { permission, ex.Message });
			}
		}

		// Token: 0x0600573C RID: 22332 RVA: 0x002A1200 File Offset: 0x0029F400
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
				return;
			}
			ULS.SendTraceTag(3699272U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure DBs");
		}

		// Token: 0x0600573D RID: 22333 RVA: 0x002A1264 File Offset: 0x0029F464
		public bool EnsureSQLAuthUser(string username, SecureString securepassword, bool asDatabaseAdmin)
		{
			bool flag = true;
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.AuthMode == SPDatabaseServiceInstanceAuth.Integrated)
			{
				ULS.SendTraceTag(3699273U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Auth Database Service Instance. ");
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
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
				SqlSession masterSession = this.GetMasterSession(true);
				using (SqlDataReader sqlDataReader = masterSession.ExecuteReader(sqlCommand))
				{
					try
					{
						if (sqlDataReader.HasRows)
						{
							sqlDataReader.Read();
							bool flag2 = (bool)sqlDataReader.GetValue(1);
							sqlDataReader.Close();
							using (SqlCommand sqlCommand2 = new SqlCommand())
							{
								sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "ALTER LOGIN  {0} WITH PASSWORD =  '{1}';", new object[]
								{
									SqlSession.QuoteIdentifier(username),
									text
								});
								sqlCommand2.CommandTimeout = 0;
								sqlCommand2.CommandType = CommandType.Text;
								masterSession.ExecuteNonQuery(sqlCommand2);
								flag = false;
							}
							if (!flag2)
							{
								goto IL_0218;
							}
							using (SqlCommand sqlCommand3 = new SqlCommand())
							{
								sqlCommand3.CommandText = string.Format(CultureInfo.InvariantCulture, "ALTER LOGIN  {0} ENABLE;", new object[] { SqlSession.QuoteIdentifier(username) });
								sqlCommand3.CommandTimeout = 0;
								sqlCommand3.CommandType = CommandType.Text;
								masterSession.ExecuteNonQuery(sqlCommand3);
								goto IL_0218;
							}
						}
						using (SqlCommand sqlCommand4 = new SqlCommand())
						{
							sqlCommand4.CommandText = string.Format(CultureInfo.InvariantCulture, "CREATE LOGIN  {0} WITH PASSWORD = '{1}' ;", new object[]
							{
								SqlSession.QuoteIdentifier(username),
								text
							});
							sqlCommand4.CommandTimeout = 0;
							sqlCommand4.CommandType = CommandType.Text;
							masterSession.ExecuteNonQuery(sqlCommand4);
						}
						IL_0218:
						if (base.Server.IsSqlAzure)
						{
							using (SqlCommand sqlCommand5 = new SqlCommand())
							{
								sqlCommand5.CommandType = CommandType.Text;
								sqlCommand5.CommandText = string.Format(CultureInfo.InvariantCulture, "\r\n                                                    If not Exists ( \r\n\t                                                    select users.name from sys.sysusers users\r\n\t                                                    join sys.sql_logins logins on users.sid = logins.sid\r\n\t                                                    where logins.name = '{0}' \r\n\t                                                    )\r\n                                                    Begin\r\n\t                                                    CREATE USER {1} FROM LOGIN {1}\r\n                                                    End", new object[]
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
									ULS.SendTraceTag(9193566U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant connect rights to the user {0} access.The following information was provided with this error: {1}", new object[] { username, ex.Message });
								}
							}
						}
					}
					catch (SqlException)
					{
						ULS.SendTraceTag(3699274U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to create login  {0} in master session for DB  {1}.", new object[] { username, this.Name });
						throw;
					}
				}
			}
			if (asDatabaseAdmin)
			{
				SPDatabaseServiceInstance.EnsureAzureUserForMasterDB(username, this.GetMasterSession(true));
			}
			return flag;
		}

		// Token: 0x0600573E RID: 22334 RVA: 0x002A1648 File Offset: 0x0029F848
		internal void ChangeAzureServerAdminPassword(string username, string password, string oldpassword)
		{
			bool flag = false;
			bool isSqlAzure = base.Server.IsSqlAzure;
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (!isSqlAzure)
			{
				ULS.SendTraceTag(7201632U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Auth Database Service Instance. ");
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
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
				SPDatabaseServiceInstance.ValidateDatabaseServer(this.NormalizedDataSource, username, password, out isSqlAzure);
				flag = true;
			}
			catch
			{
				flag = false;
			}
			if (!flag)
			{
				try
				{
					SqlSession masterSession = this.GetMasterSession(true);
					using (SqlCommand sqlCommand = new SqlCommand())
					{
						sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "ALTER LOGIN  {0} WITH PASSWORD =  '{1}' old_password='{2}';", new object[]
						{
							SqlSession.QuoteIdentifier(username),
							password,
							oldpassword
						});
						sqlCommand.CommandTimeout = 0;
						sqlCommand.CommandType = CommandType.Text;
						masterSession.ExecuteNonQuery(sqlCommand);
					}
				}
				catch (SqlException)
				{
					ULS.SendTraceTag(7201633U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to alter login  {0} in master session for server  {1}.", new object[] { username, this.NormalizedDataSource });
					throw;
				}
			}
		}

		// Token: 0x0600573F RID: 22335 RVA: 0x002A17CC File Offset: 0x0029F9CC
		public void ChangeSQLAuthUserCredentialForDBs(string username, SecureString securepassword, string Role)
		{
			bool flag = false;
			if (Role == "db_owner")
			{
				flag = true;
			}
			this.EnsureSQLAuthUser(username, securepassword, flag);
			foreach (SPDatabase spdatabase in this.Databases)
			{
				if (spdatabase is SPContentDatabase)
				{
					spdatabase.AddLogon(username, securepassword, Role, false);
				}
			}
		}

		// Token: 0x06005740 RID: 22336 RVA: 0x002A1840 File Offset: 0x0029FA40
		internal void PushFarmLevelAzureCredentials()
		{
			if (!base.Server.IsSqlAzure || !(base.Farm != null) || !base.Farm.HasFarmLevelAzureCredentials)
			{
				ULS.SendTraceTag(6907971U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure server. ");
				throw new SPException("this method should only work for SQL Azure server.");
			}
			if (this.m_CredentialSettings == null)
			{
				string text = base.Server.Name + ":" + this.Name + ":master";
				if (this.m_CredentialSettings == null)
				{
					this.m_CredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(text, true, SPUtilityInternal.VKEY_FPSEFarmCredentials, this);
				}
			}
			this.m_CredentialSettings.Username = base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettings.Username;
			this.m_CredentialSettings.Password = base.Farm.AzureDBCredSettings.AzureServerAdminCredentialSettings.Password;
			this.m_CredentialSettings.Update();
			foreach (SPDatabase spdatabase in this.Databases)
			{
				if (base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings != null)
				{
					spdatabase.DboSecureDBCredential.Username = base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username;
					spdatabase.DboSecureDBCredential.Password = base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password;
					spdatabase.DboSecureDBCredential.Update();
				}
				if (base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings != null)
				{
					spdatabase.DbaccessSecureDBCredential.Username = base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
					spdatabase.DbaccessSecureDBCredential.Password = base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
					spdatabase.DbaccessSecureDBCredential.Update();
				}
			}
		}

		// Token: 0x06005741 RID: 22337 RVA: 0x002A1A38 File Offset: 0x0029FC38
		internal void DropAzureUser(string user)
		{
			if (!base.Server.IsSqlAzure)
			{
				ULS.SendTraceTag(6907972U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure server. ");
				throw new SPException("this method should only work for SQL Azure server.");
			}
			if (string.Compare(user, this.SecureDBCredential.Username, StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new SPException("this user is still in use.");
			}
			if (!base.Server.IsSqlAzure)
			{
				ULS.SendTraceTag(6907973U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure server. ");
				throw new NotImplementedException("This is only implemented for Azure databases");
			}
			foreach (SPDatabase spdatabase in this.Databases)
			{
				try
				{
					spdatabase.DropAzureUser(user);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9193567U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The dropping of the user {0} failed on datbase {1}. {2}", new object[] { user, spdatabase.Name, ex });
				}
			}
			SqlSession masterSession = this.GetMasterSession(true);
			SPDatabase.DropAzureUser(user, masterSession);
		}

		// Token: 0x06005742 RID: 22338 RVA: 0x002A1B54 File Offset: 0x0029FD54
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
				SqlSession masterSessionForProvisioning = SPDatabaseServiceInstance.GetMasterSessionForProvisioning(sqlConnectionStringBuilder.ToString());
				bool flag;
				bool flag2;
				Version version;
				bool flag3;
				string text;
				if (!SPManager.SqlServerMinimumVersion(masterSessionForProvisioning, out flag, out flag2, out version, out flag3, out bIsSQLAzure, out text))
				{
					ULSEvent.eventWSSUnsupportedSQLVersion.Send(text);
					throw new SPException(text);
				}
			}
			catch (Exception ex)
			{
				string text2;
				if (sqlConnectionStringBuilder.IntegratedSecurity)
				{
					text2 = SPResource.GetString("InvalidDatabaseServer", new object[] { datasource, ex.Message });
				}
				else
				{
					text2 = SPResource.GetString("InvalidDatabaseServerWithUser", new object[] { datasource, strDatabaseUsername, ex.Message });
				}
				throw new SPException(text2);
			}
		}

		// Token: 0x06005743 RID: 22339 RVA: 0x002A1C54 File Offset: 0x0029FE54
		internal void SetSqlTracePermission(SPProcessIdentity timerIdentity)
		{
			if (!base.Server.IsSqlAzure)
			{
				SPDatabaseService spdatabaseService = base.Service as SPDatabaseService;
				try
				{
					string text = (spdatabaseService.SqlTraceEnabled ? "grant alter trace to " : "revoke alter trace to ") + SqlSession.QuoteIdentifier(timerIdentity.Username) + ";";
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						sqlCommand.CommandType = CommandType.Text;
						this.GetMasterSession(true).ExecuteNonQuery(sqlCommand);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4469666U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Unable to change trace permission on server [{0}]: {1}", new object[] { this.DisplayName, ex.Message });
				}
			}
		}

		// Token: 0x06005744 RID: 22340 RVA: 0x002A1D24 File Offset: 0x0029FF24
		internal SqlSession GetMasterSession(bool pooling = true)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.InitialCatalog = "master";
			sqlConnectionStringBuilder.DataSource = this.NormalizedDataSource;
			if (this.AuthMode == SPDatabaseServiceInstanceAuth.SqlAuth)
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = this.SecureDBCredential.Username;
				sqlConnectionStringBuilder.Password = this.SecureDBCredential.Password;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			sqlConnectionStringBuilder.Pooling = pooling;
			return new SqlSession(sqlConnectionStringBuilder.ToString(), null);
		}

		// Token: 0x06005745 RID: 22341 RVA: 0x002A1D9C File Offset: 0x0029FF9C
		internal SqlSession GetMasterSessionForProvisioning()
		{
			return this.GetMasterSession(false);
		}

		// Token: 0x06005746 RID: 22342 RVA: 0x002A1DA8 File Offset: 0x0029FFA8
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
						ULS.SendTraceTag(20979845U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "GetMasterSessionForProvisioning was passed in a connectionstring using {0} user account. We switched to the real admin user {1}", new object[] { sqlConnectionStringBuilder.UserID, azureServerAdminCredentialSettingsForConnection.Username });
						sqlConnectionStringBuilder.UserID = azureServerAdminCredentialSettingsForConnection.Username;
						sqlConnectionStringBuilder.Password = azureServerAdminCredentialSettingsForConnection.Password;
					}
				}
			}
			return new SqlSession(sqlConnectionStringBuilder.ToString(), null);
		}

		// Token: 0x06005747 RID: 22343 RVA: 0x002A1EAF File Offset: 0x002A00AF
		internal static SqlSession GetSessionForProvisioning(SqlConnectionStringBuilder sb)
		{
			return SPDatabaseServiceInstance.GetSessionForProvisioning(sb.ToString());
		}

		// Token: 0x06005748 RID: 22344 RVA: 0x002A1EBC File Offset: 0x002A00BC
		internal static SqlSession GetSessionForProvisioning(SafeSqlConnectionStringBuilder sb)
		{
			return SPDatabaseServiceInstance.GetSessionForProvisioning(sb.ToString());
		}

		// Token: 0x06005749 RID: 22345 RVA: 0x002A1EC9 File Offset: 0x002A00C9
		internal static SqlSession GetSessionForProvisioning(string connString)
		{
			return new SqlSession(connString, null);
		}

		// Token: 0x0600574A RID: 22346 RVA: 0x002A1ED4 File Offset: 0x002A00D4
		private double UpdateUtilization()
		{
			if (SPKillSwitch.IsActivated(SPDatabaseServiceInstance.SQLAzurePoolUtilizationKillSwitch, "2018/06/06", "SQLAzurePoolUtilizationKillSwitch"))
			{
				return 0.0;
			}
			try
			{
				SPDatabase.RefreshPerformanceMetrics(ref this.m_LastBusyRefresh, ref this.m_Utilization, ref this.m_InUtilizationRefresh, this.PerformanceMetricsRefreshInterval, this.GetMasterSession(true), SPDatabase.MetricsLevel.Pool);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35479552U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Refreshing database elastic pool performance metrics failed {0}.", new object[] { ex.Message });
				this.m_Utilization = 0.0;
			}
			return this.m_Utilization;
		}

		// Token: 0x0400350F RID: 13583
		private DateTime m_LastBusyRefresh = DateTime.MinValue;

		// Token: 0x04003510 RID: 13584
		private int m_InUtilizationRefresh;

		// Token: 0x04003511 RID: 13585
		internal double m_Utilization;

		// Token: 0x04003512 RID: 13586
		[Persisted]
		private SPDatabaseServiceInstanceAuth m_AuthMode;

		// Token: 0x04003513 RID: 13587
		[Persisted]
		private SPSecureDBCredential m_CredentialSettings;

		// Token: 0x04003514 RID: 13588
		private bool m_EnsurePermission = true;

		// Token: 0x04003515 RID: 13589
		[Persisted]
		internal TimeSpan PerformanceMetricsRefreshInterval = new TimeSpan(0, 5, 0);

		// Token: 0x04003516 RID: 13590
		internal static Guid SQLAzurePoolUtilizationKillSwitch = new Guid("01E0725E-9744-46DF-AB6B-8396566D213D");

		// Token: 0x0200084F RID: 2127
		private enum PermissionOperation
		{
			// Token: 0x04003518 RID: 13592
			Grant,
			// Token: 0x04003519 RID: 13593
			Revoke
		}
	}
}
