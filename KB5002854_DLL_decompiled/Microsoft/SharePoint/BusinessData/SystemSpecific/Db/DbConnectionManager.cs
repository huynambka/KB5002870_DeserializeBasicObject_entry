using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

internal class DbConnectionManager : AbstractConnectionManager, IAuthenticatedWork
{
	public const string RdbConnectionStringPropertyPrefix = "rdbconnection";

	public const string UsernamePropertyName = "User ID";

	public const string PasswordPropertyName = "Password";

	public const string PwdPropertyName = "PWD";

	public const string PersistSecurityInfoPropertyName = "Persist Security Info";

	public const string IntegratedSecurityPropertyName = "Integrated Security";

	public const string TrustedConnectionPropertyName = "Trusted_Connection";

	public const string ConnectionPoolingPropertyName = "Pooling";

	public const int LoginFailedNumber = 18456;

	private DbAccessProviderObjectFactory dbAccessProviderObjectFactory;

	private string baseConnectionString;

	private DbAuthenticationMode authenticationMode = DbAuthenticationMode.RevertToSelf;

	private ISecureStoreProvider ssoProvider;

	private string ssoApplicationId;

	private WindowsAuthenticator windowsAuthenticator;

	private LoadController loadController;

	private static bool initialized;

	protected virtual ISecureStoreProvider SsoProvider => ssoProvider;

	protected virtual string SsoApplicationId => ssoApplicationId;

	protected virtual DbAccessProviderObjectFactory DbAccessProviderObjectFactory => dbAccessProviderObjectFactory;

	protected virtual DbAuthenticationMode DbAuthenticationMode => authenticationMode;

	protected virtual string BaseConnectionString => baseConnectionString;

	public override void Initialize(ILobSystemInstance lobSystemInstance)
	{
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		base.Initialize(lobSystemInstance);
		loadController = LoadController.GetLoadController(lobSystemInstance) as LoadController;
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		dbAccessProviderObjectFactory = DbAccessProviderObjectFactory.CreateDbAccessProviderObjectFactory(properties);
		baseConnectionString = CreateConnectionString(properties);
		authenticationMode = GetDbAuthenticationMode(properties);
		if (authenticationMode.Equals(DbAuthenticationMode.RdbCredentials) || authenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
		{
			ssoProvider = GetSsoProvider(properties);
			ssoApplicationId = GetSsoApplicationId(properties);
		}
		ValidateAuthenticationSettings(baseConnectionString, authenticationMode);
		windowsAuthenticator = new WindowsAuthenticator(this);
		ULS.SendTraceTag(1651078967u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initialized Db connection manager:");
		ULS.SendTraceTag(1651078968u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db AuthN mode: {0}", DbAuthenticationMode);
		ULS.SendTraceTag(1651078969u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db base connection string: {0}", BaseConnectionString);
		if (authenticationMode.Equals(DbAuthenticationMode.RdbCredentials) || authenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
		{
			ULS.SendTraceTag(1651079216u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db SSO Provider: {0}", SsoProvider);
			ULS.SendTraceTag(1651079217u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db SSO App Id: {0}", SsoApplicationId);
		}
	}

	[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
	public override object GetConnection()
	{
		//IL_03a8: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected I4, but got Unknown
		if (!initialized)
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
			initialized = true;
		}
		loadController.IncrementConnectionCounter();
		string text = BaseConnectionString;
		IDbConnection result = null;
		try
		{
			if (DbAuthenticationMode.Equals(DbAuthenticationMode.RdbCredentials))
			{
				StringBuilder stringBuilder = new StringBuilder(baseConnectionString);
				using (new SPMonitoredScope("DbConnectionManager.GetConnection: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + ((object)ssoProvider).GetType()))
				{
					SecureStoreCredentialCollection restrictedCredentials = SsoProvider.GetRestrictedCredentials(ssoApplicationId);
					try
					{
						SecureString secureString = null;
						SecureString secureString2 = null;
						if (restrictedCredentials != null)
						{
							foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
							{
								if (item == null)
								{
									continue;
								}
								SecureStoreCredentialType credentialType = item.CredentialType;
								switch ((int)credentialType)
								{
								case 0:
								case 5:
									if (secureString == null)
									{
										secureString = item.Credential;
									}
									break;
								case 1:
								case 6:
									if (secureString2 == null)
									{
										secureString2 = item.Credential;
									}
									break;
								}
								if (secureString2 != null && secureString != null)
								{
									break;
								}
							}
						}
						if (secureString == null || secureString2 == null)
						{
							throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoUsernameOrPwdNull"));
						}
						stringBuilder.Append("User ID");
						stringBuilder.Append("=");
						IntPtr ptr = (IntPtr)0;
						try
						{
							ptr = Marshal.SecureStringToBSTR(secureString);
							string text2 = Marshal.PtrToStringBSTR(ptr);
							stringBuilder.Append((text2 != null) ? text2 : string.Empty);
						}
						finally
						{
							Marshal.FreeBSTR(ptr);
						}
						stringBuilder.Append(";");
						stringBuilder.Append("Password");
						stringBuilder.Append("=\"");
						IntPtr ptr2 = (IntPtr)0;
						try
						{
							ptr2 = Marshal.SecureStringToBSTR(secureString2);
							string text3 = Marshal.PtrToStringBSTR(ptr2);
							stringBuilder.Append((text3 != null) ? text3 : string.Empty);
						}
						finally
						{
							Marshal.FreeBSTR(ptr2);
						}
					}
					finally
					{
						((IDisposable)restrictedCredentials)?.Dispose();
					}
				}
				stringBuilder.Append("\";");
				text = stringBuilder.ToString();
				ULS.SendTraceTag(1651079218u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting credentials obtained from SSO in Connection string");
				result = (IDbConnection)windowsAuthenticator.ExecuteAfterRevertToSelf(new object[1] { text });
			}
			else if (DbAuthenticationMode.Equals(DbAuthenticationMode.RevertToSelf))
			{
				result = (IDbConnection)windowsAuthenticator.ExecuteAfterRevertToSelf(new object[1] { BaseConnectionString });
			}
			else if (DbAuthenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
			{
				result = (IDbConnection)windowsAuthenticator.ExecuteAfterLogonUser(new object[1] { BaseConnectionString }, SsoProvider, SsoApplicationId);
			}
			else if (DbAuthenticationMode.Equals(DbAuthenticationMode.PassThrough))
			{
				result = (IDbConnection)windowsAuthenticator.ExecuteAfterConstrainedDelegation(new object[1] { BaseConnectionString });
			}
		}
		catch (FormatException ex)
		{
			loadController.DecrementConnectionCounter();
			ULS.SendTraceTag(1668952161u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", ex);
			RaiseAuthenticationException(ex);
		}
		catch (AuthenticationException ex2)
		{
			loadController.DecrementConnectionCounter();
			ULS.SendTraceTag(1668952162u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", ex2);
			RaiseAuthenticationException(ex2);
		}
		catch (SecureStoreCredentialsNotFoundException ex3)
		{
			SecureStoreCredentialsNotFoundException ex4 = ex3;
			loadController.DecrementConnectionCounter();
			ULS.SendTraceTag(1668952163u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", ex4);
			RaiseAuthenticationException((Exception)(object)ex4);
		}
		catch (Exception)
		{
			loadController.DecrementConnectionCounter();
			throw;
		}
		return result;
	}

	public override void CloseConnection(object conn)
	{
		if (!(conn is IDbConnection dbConnection))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs0"), "conn");
		}
		try
		{
			dbConnection.Close();
		}
		finally
		{
			DecrementConnectionCounter();
			DecrementPool();
		}
		ULS.SendTraceTag(1651079219u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closed connection to Db: {0}", dbConnection.Database);
	}

	public override void FlushConnections()
	{
		object connection = GetConnection();
		if (connection is SqlConnection connection2)
		{
			SqlConnection.ClearPool(connection2);
		}
		if (connection is OracleConnection connection3)
		{
			OracleConnection.ClearPool(connection3);
		}
		if (connection is IDbConnection dbConnection)
		{
			dbConnection.Close();
			return;
		}
		throw new InvalidProgramException();
	}

	public object Execute(object[] args)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		IncrementPool();
		IDbConnection dbConnection = null;
		try
		{
			dbConnection = dbAccessProviderObjectFactory.CreateProviderConnection((string)args[0]);
			if (dbConnection == null)
			{
				ULS.SendTraceTag(2168001u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "DB connection creation failed.");
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_NullConnectionReturned")));
			}
			dbAccessProviderObjectFactory.GetProviderCasPermission().Assert();
			try
			{
				dbConnection.Open();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		catch (DbException ex)
		{
			DecrementPool();
			ULS.SendTraceTag(2168002u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "DB connection creation failed. Exception message is :  {0}", ex.Message);
			CannotConnectException ex2 = new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_GenericCannotConnect_15"), new object[1] { ex.Message }), (Exception)ex);
			if (ex is SqlException ex3)
			{
				if (ex3.Number == 18456)
				{
					RaiseAuthenticationException(ex3);
				}
				else if (IsTimeoutRelatedException(ex3) && loadController.IsThrottleRuleEnabled((ThrottleScope)1, (ThrottleType)4))
				{
					bool flag = false;
					string format = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeoutForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeout"));
					throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, format, new object[1] { loadController.GetThrottleRuleDefault((ThrottleScope)1, (ThrottleType)4) }), (Exception)(object)ex2);
				}
			}
			if (ex is OracleException { Code: 1017 } ex4)
			{
				RaiseAuthenticationException(ex4);
			}
			throw ex2;
		}
		ULS.SendTraceTag(1651079220u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opened connection to Db: {0}", dbConnection.Database);
		return dbConnection;
	}

	protected override ISecureStoreProvider RetrieveSecureStoreInformation(out string targetAppId)
	{
		targetAppId = ssoApplicationId;
		return ssoProvider;
	}

	internal static bool IsTimeoutRelatedException(SqlException sqlException)
	{
		if (sqlException == null)
		{
			throw new ArgumentNullException("sqlException");
		}
		int number = sqlException.Number;
		if (number == 10052 || number == 10054 || number == 10060)
		{
			return true;
		}
		return false;
	}

	internal void DecrementConnectionCounter()
	{
		loadController.DecrementConnectionCounter();
	}

	protected virtual string CreateConnectionString(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in ((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).Keys)
		{
			if (key.StartsWith("rdbconnection", StringComparison.OrdinalIgnoreCase))
			{
				string text = key.Substring("rdbconnection".Length).Trim();
				if (text.Equals("Persist Security Info", StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs1"), new object[1] { "Persist Security Info" }));
				}
				stringBuilder.Append(text);
				stringBuilder.Append("=");
				stringBuilder.Append(((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties)[key]);
				stringBuilder.Append(";");
			}
		}
		stringBuilder.Append("Persist Security Info");
		stringBuilder.Append("=false;");
		return stringBuilder.ToString();
	}

	protected virtual DbAuthenticationMode GetDbAuthenticationMode(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		return DbSystemPropertyParser.GetDbAuthenticationMode(lobSystemInstanceProperties);
	}

	protected virtual ISecureStoreProvider GetSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SsoProviderImplementation") && !((IReadOnlyDictionary<string, object>)(object)lobSystemInstanceProperties).ContainsKey("SsoApplicationId"))
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_SsoAppIdMissing"), new object[1] { "SsoApplicationId" }));
		}
		return LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
	}

	protected virtual string GetSsoApplicationId(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		return LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SsoApplicationId");
	}

	protected virtual void ValidateAuthenticationSettings(string connectionString, DbAuthenticationMode authenticationModeToCheck)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if (authenticationModeToCheck.Equals(DbAuthenticationMode.RevertToSelf) || authenticationModeToCheck.Equals(DbAuthenticationMode.PassThrough))
		{
			DbAccessProvider dbAccessProvider = DbAccessProviderObjectFactory.DbAccessProvider;
			if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
			{
				if (!connectionString.Contains("Trusted_Connection"))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs2"), new object[2] { "AuthenticationMode", "Trusted_Connection" }));
				}
			}
			else if (!connectionString.Contains("Integrated Security"))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs2"), new object[2] { "AuthenticationMode", "Integrated Security" }));
			}
		}
		if (authenticationModeToCheck.Equals(DbAuthenticationMode.RdbCredentials))
		{
			if (connectionString.Contains("Integrated Security"))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs3"), new object[2] { "AuthenticationMode", "Integrated Security" }));
			}
			if (connectionString.Contains("Trusted_Connection"))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbConnectionManager_cs3"), new object[2] { "AuthenticationMode", "Trusted_Connection" }));
			}
		}
	}

	private void SendConnectExceptionEvent(object connectionStringObject, string errorMessage)
	{
		string connectionString = connectionStringObject as string;
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
		dbConnectionStringBuilder.ConnectionString = connectionString;
		IList<string> list = new List<string>();
		foreach (string key in dbConnectionStringBuilder.Keys)
		{
			if (key.Equals("pwd", StringComparison.OrdinalIgnoreCase) || key.Equals("password", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(key);
			}
		}
		foreach (string item in list)
		{
			dbConnectionStringBuilder[item] = "****";
		}
		ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcDatabaseAdapterConnectionException, connectionStringObject, 300, dbConnectionStringBuilder.ConnectionString, AppDomain.CurrentDomain.FriendlyName, errorMessage);
	}
}
