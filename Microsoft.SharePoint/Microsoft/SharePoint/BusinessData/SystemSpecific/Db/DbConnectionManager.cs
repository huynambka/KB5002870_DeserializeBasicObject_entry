using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Authentication;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x02003761 RID: 14177
	internal class DbConnectionManager : AbstractConnectionManager, IAuthenticatedWork
	{
		// Token: 0x06020D55 RID: 134485 RVA: 0x00B5EA94 File Offset: 0x00B5CC94
		public override void Initialize(ILobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			base.Initialize(lobSystemInstance);
			this.loadController = LoadController.GetLoadController(lobSystemInstance) as LoadController;
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			this.dbAccessProviderObjectFactory = DbAccessProviderObjectFactory.CreateDbAccessProviderObjectFactory(properties);
			this.baseConnectionString = this.CreateConnectionString(properties);
			this.authenticationMode = this.GetDbAuthenticationMode(properties);
			if (this.authenticationMode.Equals(DbAuthenticationMode.RdbCredentials) || this.authenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
			{
				this.ssoProvider = this.GetSsoProvider(properties);
				this.ssoApplicationId = this.GetSsoApplicationId(properties);
			}
			this.ValidateAuthenticationSettings(this.baseConnectionString, this.authenticationMode);
			this.windowsAuthenticator = new WindowsAuthenticator(this);
			ULS.SendTraceTag(1651078967U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initialized Db connection manager:");
			ULS.SendTraceTag(1651078968U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db AuthN mode: {0}", new object[] { this.DbAuthenticationMode });
			ULS.SendTraceTag(1651078969U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db base connection string: {0}", new object[] { this.BaseConnectionString });
			if (this.authenticationMode.Equals(DbAuthenticationMode.RdbCredentials) || this.authenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
			{
				ULS.SendTraceTag(1651079216U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db SSO Provider: {0}", new object[] { this.SsoProvider });
				ULS.SendTraceTag(1651079217U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db SSO App Id: {0}", new object[] { this.SsoApplicationId });
			}
		}

		// Token: 0x06020D56 RID: 134486 RVA: 0x00B5EC48 File Offset: 0x00B5CE48
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public override object GetConnection()
		{
			if (!DbConnectionManager.initialized)
			{
				using (SqlConnection sqlConnection = new SqlConnection("Data Source=\\.;Integrated Security=True;Connection Timeout=1"))
				{
					try
					{
						sqlConnection.Open();
					}
					catch
					{
					}
				}
				DbConnectionManager.initialized = true;
			}
			this.loadController.IncrementConnectionCounter();
			string text = this.BaseConnectionString;
			IDbConnection dbConnection = null;
			try
			{
				if (this.DbAuthenticationMode.Equals(DbAuthenticationMode.RdbCredentials))
				{
					StringBuilder stringBuilder = new StringBuilder(this.baseConnectionString);
					using (new SPMonitoredScope("DbConnectionManager.GetConnection: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + this.ssoProvider.GetType()))
					{
						using (SecureStoreCredentialCollection restrictedCredentials = this.SsoProvider.GetRestrictedCredentials(this.ssoApplicationId))
						{
							SecureString secureString = null;
							SecureString secureString2 = null;
							if (restrictedCredentials != null)
							{
								foreach (ISecureStoreCredential secureStoreCredential in restrictedCredentials)
								{
									if (secureStoreCredential != null)
									{
										switch (secureStoreCredential.CredentialType)
										{
										case SecureStoreCredentialType.UserName:
										case SecureStoreCredentialType.WindowsUserName:
											if (secureString == null)
											{
												secureString = secureStoreCredential.Credential;
											}
											break;
										case SecureStoreCredentialType.Password:
										case SecureStoreCredentialType.WindowsPassword:
											if (secureString2 == null)
											{
												secureString2 = secureStoreCredential.Credential;
											}
											break;
										}
										if (secureString2 != null && secureString != null)
										{
											break;
										}
									}
								}
							}
							if (secureString == null || secureString2 == null)
							{
								throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
							}
							stringBuilder.Append("User ID");
							stringBuilder.Append("=");
							IntPtr intPtr = (IntPtr)0;
							try
							{
								intPtr = Marshal.SecureStringToBSTR(secureString);
								string text2 = Marshal.PtrToStringBSTR(intPtr);
								stringBuilder.Append((text2 != null) ? text2 : string.Empty);
							}
							finally
							{
								Marshal.FreeBSTR(intPtr);
							}
							stringBuilder.Append(";");
							stringBuilder.Append("Password");
							stringBuilder.Append("=\"");
							IntPtr intPtr2 = (IntPtr)0;
							try
							{
								intPtr2 = Marshal.SecureStringToBSTR(secureString2);
								string text3 = Marshal.PtrToStringBSTR(intPtr2);
								stringBuilder.Append((text3 != null) ? text3 : string.Empty);
							}
							finally
							{
								Marshal.FreeBSTR(intPtr2);
							}
						}
					}
					stringBuilder.Append("\";");
					text = stringBuilder.ToString();
					ULS.SendTraceTag(1651079218U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting credentials obtained from SSO in Connection string");
					dbConnection = (IDbConnection)this.windowsAuthenticator.ExecuteAfterRevertToSelf(new object[] { text });
				}
				else if (this.DbAuthenticationMode.Equals(DbAuthenticationMode.RevertToSelf))
				{
					dbConnection = (IDbConnection)this.windowsAuthenticator.ExecuteAfterRevertToSelf(new object[] { this.BaseConnectionString });
				}
				else if (this.DbAuthenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
				{
					dbConnection = (IDbConnection)this.windowsAuthenticator.ExecuteAfterLogonUser(new object[] { this.BaseConnectionString }, this.SsoProvider, this.SsoApplicationId);
				}
				else if (this.DbAuthenticationMode.Equals(DbAuthenticationMode.PassThrough))
				{
					dbConnection = (IDbConnection)this.windowsAuthenticator.ExecuteAfterConstrainedDelegation(new object[] { this.BaseConnectionString });
				}
			}
			catch (FormatException ex)
			{
				this.loadController.DecrementConnectionCounter();
				ULS.SendTraceTag(1668952161U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex });
				base.RaiseAuthenticationException(ex);
			}
			catch (global::System.Security.Authentication.AuthenticationException ex2)
			{
				this.loadController.DecrementConnectionCounter();
				ULS.SendTraceTag(1668952162U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex2 });
				base.RaiseAuthenticationException(ex2);
			}
			catch (SecureStoreCredentialsNotFoundException ex3)
			{
				this.loadController.DecrementConnectionCounter();
				ULS.SendTraceTag(1668952163U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex3 });
				base.RaiseAuthenticationException(ex3);
			}
			catch (Exception)
			{
				this.loadController.DecrementConnectionCounter();
				throw;
			}
			return dbConnection;
		}

		// Token: 0x06020D57 RID: 134487 RVA: 0x00B5F154 File Offset: 0x00B5D354
		public override void CloseConnection(object conn)
		{
			IDbConnection dbConnection = conn as IDbConnection;
			if (dbConnection == null)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs0"), "conn");
			}
			try
			{
				dbConnection.Close();
			}
			finally
			{
				this.DecrementConnectionCounter();
				base.DecrementPool();
			}
			ULS.SendTraceTag(1651079219U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closed connection to Db: {0}", new object[] { dbConnection.Database });
		}

		// Token: 0x06020D58 RID: 134488 RVA: 0x00B5F1D4 File Offset: 0x00B5D3D4
		public override void FlushConnections()
		{
			object connection = this.GetConnection();
			SqlConnection sqlConnection = connection as SqlConnection;
			if (sqlConnection != null)
			{
				SqlConnection.ClearPool(sqlConnection);
			}
			OracleConnection oracleConnection = connection as OracleConnection;
			if (oracleConnection != null)
			{
				OracleConnection.ClearPool(oracleConnection);
			}
			IDbConnection dbConnection = connection as IDbConnection;
			if (dbConnection != null)
			{
				dbConnection.Close();
				return;
			}
			throw new InvalidProgramException();
		}

		// Token: 0x06020D59 RID: 134489 RVA: 0x00B5F220 File Offset: 0x00B5D420
		public object Execute(object[] args)
		{
			base.IncrementPool();
			IDbConnection dbConnection = null;
			try
			{
				dbConnection = this.dbAccessProviderObjectFactory.CreateProviderConnection((string)args[0]);
				if (dbConnection != null)
				{
					this.dbAccessProviderObjectFactory.GetProviderCasPermission().Assert();
					try
					{
						dbConnection.Open();
						goto IL_0078;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					goto IL_003D;
					IL_0078:
					goto IL_01A3;
				}
				IL_003D:
				ULS.SendTraceTag(2168001U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "DB connection creation failed.");
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_NullConnectionReturned"), new object[0]));
			}
			catch (DbException ex)
			{
				base.DecrementPool();
				ULS.SendTraceTag(2168002U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "DB connection creation failed. Exception message is :  {0}", new object[] { ex.Message });
				CannotConnectException ex2 = new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_GenericCannotConnect_15"), new object[] { ex.Message }), ex);
				SqlException ex3 = ex as SqlException;
				if (ex3 != null)
				{
					if (ex3.Number == 18456)
					{
						base.RaiseAuthenticationException(ex3);
					}
					else if (DbConnectionManager.IsTimeoutRelatedException(ex3) && this.loadController.IsThrottleRuleEnabled(ThrottleScope.Database, ThrottleType.Timeout))
					{
						string text = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeoutForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeout"));
						throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, text, new object[] { this.loadController.GetThrottleRuleDefault(ThrottleScope.Database, ThrottleType.Timeout) }), ex2);
					}
				}
				OracleException ex4 = ex as OracleException;
				if (ex4 != null && ex4.Code == 1017)
				{
					base.RaiseAuthenticationException(ex4);
				}
				throw ex2;
			}
			IL_01A3:
			ULS.SendTraceTag(1651079220U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opened connection to Db: {0}", new object[] { dbConnection.Database });
			return dbConnection;
		}

		// Token: 0x06020D5A RID: 134490 RVA: 0x00B5F430 File Offset: 0x00B5D630
		protected override ISecureStoreProvider RetrieveSecureStoreInformation(out string targetAppId)
		{
			targetAppId = this.ssoApplicationId;
			return this.ssoProvider;
		}

		// Token: 0x06020D5B RID: 134491 RVA: 0x00B5F440 File Offset: 0x00B5D640
		internal static bool IsTimeoutRelatedException(SqlException sqlException)
		{
			if (sqlException == null)
			{
				throw new ArgumentNullException("sqlException");
			}
			int number = sqlException.Number;
			return number == 10052 || number == 10054 || number == 10060;
		}

		// Token: 0x06020D5C RID: 134492 RVA: 0x00B5F47D File Offset: 0x00B5D67D
		internal void DecrementConnectionCounter()
		{
			this.loadController.DecrementConnectionCounter();
		}

		// Token: 0x06020D5D RID: 134493 RVA: 0x00B5F48C File Offset: 0x00B5D68C
		protected virtual string CreateConnectionString(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties == null)
			{
				throw new ArgumentNullException("lobSystemInstanceProperties");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in lobSystemInstanceProperties.Keys)
			{
				if (text.StartsWith("rdbconnection", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text.Substring("rdbconnection".Length).Trim();
					if (text2.Equals("Persist Security Info", StringComparison.OrdinalIgnoreCase))
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs1"), new object[] { "Persist Security Info" }));
					}
					stringBuilder.Append(text2);
					stringBuilder.Append("=");
					stringBuilder.Append(lobSystemInstanceProperties[text]);
					stringBuilder.Append(";");
				}
			}
			stringBuilder.Append("Persist Security Info");
			stringBuilder.Append("=false;");
			return stringBuilder.ToString();
		}

		// Token: 0x06020D5E RID: 134494 RVA: 0x00B5F5A0 File Offset: 0x00B5D7A0
		protected virtual DbAuthenticationMode GetDbAuthenticationMode(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			return DbSystemPropertyParser.GetDbAuthenticationMode(lobSystemInstanceProperties);
		}

		// Token: 0x06020D5F RID: 134495 RVA: 0x00B5F5A8 File Offset: 0x00B5D7A8
		protected virtual ISecureStoreProvider GetSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			if (lobSystemInstanceProperties.ContainsKey("SsoProviderImplementation") && !lobSystemInstanceProperties.ContainsKey("SsoApplicationId"))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoAppIdMissing"), new object[] { "SsoApplicationId" }));
			}
			return LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
		}

		// Token: 0x06020D60 RID: 134496 RVA: 0x00B5F609 File Offset: 0x00B5D809
		protected virtual string GetSsoApplicationId(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			return LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SsoApplicationId");
		}

		// Token: 0x06020D61 RID: 134497 RVA: 0x00B5F618 File Offset: 0x00B5D818
		protected virtual void ValidateAuthenticationSettings(string connectionString, DbAuthenticationMode authenticationModeToCheck)
		{
			if (authenticationModeToCheck.Equals(DbAuthenticationMode.RevertToSelf) || authenticationModeToCheck.Equals(DbAuthenticationMode.PassThrough))
			{
				DbAccessProvider dbAccessProvider = this.DbAccessProviderObjectFactory.DbAccessProvider;
				if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
				{
					if (!connectionString.Contains("Trusted_Connection"))
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs2"), new object[] { "AuthenticationMode", "Trusted_Connection" }));
					}
				}
				else if (!connectionString.Contains("Integrated Security"))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs2"), new object[] { "AuthenticationMode", "Integrated Security" }));
				}
			}
			if (authenticationModeToCheck.Equals(DbAuthenticationMode.RdbCredentials))
			{
				if (connectionString.Contains("Integrated Security"))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs3"), new object[] { "AuthenticationMode", "Integrated Security" }));
				}
				if (connectionString.Contains("Trusted_Connection"))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs3"), new object[] { "AuthenticationMode", "Trusted_Connection" }));
				}
			}
		}

		// Token: 0x1700A71F RID: 42783
		// (get) Token: 0x06020D62 RID: 134498 RVA: 0x00B5F797 File Offset: 0x00B5D997
		protected virtual ISecureStoreProvider SsoProvider
		{
			get
			{
				return this.ssoProvider;
			}
		}

		// Token: 0x1700A720 RID: 42784
		// (get) Token: 0x06020D63 RID: 134499 RVA: 0x00B5F79F File Offset: 0x00B5D99F
		protected virtual string SsoApplicationId
		{
			get
			{
				return this.ssoApplicationId;
			}
		}

		// Token: 0x1700A721 RID: 42785
		// (get) Token: 0x06020D64 RID: 134500 RVA: 0x00B5F7A7 File Offset: 0x00B5D9A7
		protected virtual DbAccessProviderObjectFactory DbAccessProviderObjectFactory
		{
			get
			{
				return this.dbAccessProviderObjectFactory;
			}
		}

		// Token: 0x1700A722 RID: 42786
		// (get) Token: 0x06020D65 RID: 134501 RVA: 0x00B5F7AF File Offset: 0x00B5D9AF
		protected virtual DbAuthenticationMode DbAuthenticationMode
		{
			get
			{
				return this.authenticationMode;
			}
		}

		// Token: 0x1700A723 RID: 42787
		// (get) Token: 0x06020D66 RID: 134502 RVA: 0x00B5F7B7 File Offset: 0x00B5D9B7
		protected virtual string BaseConnectionString
		{
			get
			{
				return this.baseConnectionString;
			}
		}

		// Token: 0x06020D67 RID: 134503 RVA: 0x00B5F7C0 File Offset: 0x00B5D9C0
		private void SendConnectExceptionEvent(object connectionStringObject, string errorMessage)
		{
			string text = connectionStringObject as string;
			DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
			dbConnectionStringBuilder.ConnectionString = text;
			IList<string> list = new List<string>();
			foreach (object obj in dbConnectionStringBuilder.Keys)
			{
				string text2 = (string)obj;
				if (text2.Equals("pwd", StringComparison.OrdinalIgnoreCase) || text2.Equals("password", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text2);
				}
			}
			foreach (string text3 in list)
			{
				dbConnectionStringBuilder[text3] = "****";
			}
			ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcDatabaseAdapterConnectionException, connectionStringObject, 300, new object[]
			{
				dbConnectionStringBuilder.ConnectionString,
				AppDomain.CurrentDomain.FriendlyName,
				errorMessage
			});
		}

		// Token: 0x0401AAFA RID: 109306
		public const string RdbConnectionStringPropertyPrefix = "rdbconnection";

		// Token: 0x0401AAFB RID: 109307
		public const string UsernamePropertyName = "User ID";

		// Token: 0x0401AAFC RID: 109308
		public const string PasswordPropertyName = "Password";

		// Token: 0x0401AAFD RID: 109309
		public const string PwdPropertyName = "PWD";

		// Token: 0x0401AAFE RID: 109310
		public const string PersistSecurityInfoPropertyName = "Persist Security Info";

		// Token: 0x0401AAFF RID: 109311
		public const string IntegratedSecurityPropertyName = "Integrated Security";

		// Token: 0x0401AB00 RID: 109312
		public const string TrustedConnectionPropertyName = "Trusted_Connection";

		// Token: 0x0401AB01 RID: 109313
		public const string ConnectionPoolingPropertyName = "Pooling";

		// Token: 0x0401AB02 RID: 109314
		public const int LoginFailedNumber = 18456;

		// Token: 0x0401AB03 RID: 109315
		private DbAccessProviderObjectFactory dbAccessProviderObjectFactory;

		// Token: 0x0401AB04 RID: 109316
		private string baseConnectionString;

		// Token: 0x0401AB05 RID: 109317
		private DbAuthenticationMode authenticationMode = DbAuthenticationMode.RevertToSelf;

		// Token: 0x0401AB06 RID: 109318
		private ISecureStoreProvider ssoProvider;

		// Token: 0x0401AB07 RID: 109319
		private string ssoApplicationId;

		// Token: 0x0401AB08 RID: 109320
		private WindowsAuthenticator windowsAuthenticator;

		// Token: 0x0401AB09 RID: 109321
		private LoadController loadController;

		// Token: 0x0401AB0A RID: 109322
		private static bool initialized;
	}
}
