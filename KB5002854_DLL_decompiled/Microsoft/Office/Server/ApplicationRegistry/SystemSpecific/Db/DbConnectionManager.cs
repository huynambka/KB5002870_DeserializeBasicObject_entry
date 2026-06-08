using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.OleDb;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DbConnectionManager : AbstractConnectionManager, IAuthenticatedWork
{
	public const string RdbConnectionStringPropertyPrefix = "rdbconnection";

	public const string SqlAuthenticationModePropertyName = "AuthenticationMode";

	public const string SsoProviderImplementationPropertyName = "SsoProviderImplementation";

	public const string SsoApplicationIdPropertyName = "SsoApplicationId";

	public const string UsernamePropertyName = "User ID";

	public const string PasswordPropertyName = "Password";

	public const string PersistSecurityInfoPropertyName = "Persist Security Info";

	public const string IntegratedSecurityPropertyName = "Integrated Security";

	public const string TrustedConnectionPropertyName = "Trusted_Connection";

	private DbAccessProviderObjectFactory dbAccessProviderObjectFactory;

	private string baseConnectionString;

	private DbAuthenticationMode authenticationMode = DbAuthenticationMode.RevertToSelf;

	private ISecureStoreProvider ssoProvider;

	private string ssoApplicationId;

	private WindowsAuthenticator windowsAuthenticator;

	protected virtual ISecureStoreProvider SsoProvider => ssoProvider;

	protected virtual string SsoApplicationId => ssoApplicationId;

	protected virtual DbAccessProviderObjectFactory DbAccessProviderObjectFactory => dbAccessProviderObjectFactory;

	protected virtual DbAuthenticationMode DbAuthenticationMode => authenticationMode;

	protected virtual string BaseConnectionString => baseConnectionString;

	public override void Initialize(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		base.Initialize(lobSystemInstanceProperties);
		dbAccessProviderObjectFactory = DbAccessProviderObjectFactory.CreateDbAccessProviderObjectFactory(lobSystemInstanceProperties);
		baseConnectionString = CreateConnectionString(lobSystemInstanceProperties);
		authenticationMode = GetDbAuthenticationMode(lobSystemInstanceProperties);
		if (authenticationMode.Equals(DbAuthenticationMode.RdbCredentials) || authenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
		{
			ssoProvider = GetSsoProvider(lobSystemInstanceProperties);
			ssoApplicationId = GetSsoApplicationId(lobSystemInstanceProperties);
		}
		ValidateAuthenticationSettings(baseConnectionString, authenticationMode);
		windowsAuthenticator = new WindowsAuthenticator(this);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987941u, ULSCat.msoulscat_SPS_BusinessData, "Initialized Db connection manager:");
			PortalLog.LogStringTag(925987942u, ULSCat.msoulscat_SPS_BusinessData, "Db AuthN mode: " + DbAuthenticationMode);
			PortalLog.LogStringTag(925987945u, ULSCat.msoulscat_SPS_BusinessData, "Db base connection string: " + BaseConnectionString);
			if (authenticationMode.Equals(DbAuthenticationMode.RdbCredentials) || authenticationMode.Equals(DbAuthenticationMode.WindowsCredentials))
			{
				PortalLog.LogStringTag(925987943u, ULSCat.msoulscat_SPS_BusinessData, "Db SSO Provider: " + SsoProvider);
				PortalLog.LogStringTag(925987944u, ULSCat.msoulscat_SPS_BusinessData, "Db SSO App Id: " + SsoApplicationId);
			}
		}
	}

	public override object GetConnection()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected I4, but got Unknown
		string text = BaseConnectionString;
		IDbConnection result = null;
		if (DbAuthenticationMode.Equals(DbAuthenticationMode.RdbCredentials))
		{
			StringBuilder stringBuilder = new StringBuilder(baseConnectionString);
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
					throw new FormatException(StringResourceManager.GetString((LocStringId)8628));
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
				stringBuilder.Append("=");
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
			stringBuilder.Append(";");
			text = stringBuilder.ToString();
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987946u, ULSCat.msoulscat_SPS_BusinessData, "Setting credentials obtained from SSO in Connection string");
			}
			result = (IDbConnection)Execute(new object[1] { text });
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
		return result;
	}

	public override void CloseConnection(object conn)
	{
		if (!(conn is IDbConnection dbConnection))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8839), "conn");
		}
		try
		{
			dbConnection.Close();
		}
		finally
		{
			DecrementPool();
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987947u, ULSCat.msoulscat_SPS_BusinessData, "Closed connection to Db: " + ((IDbConnection)conn).Database);
		}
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
		IncrementPool();
		IDbConnection dbConnection = null;
		try
		{
			dbConnection = dbAccessProviderObjectFactory.CreateProviderConnection((string)args[0]);
			if (dbConnection == null)
			{
				SendConnectExceptionEvent(args[0], StringResourceManager.GetString((LocStringId)8620));
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8620)));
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
		catch (SqlException ex)
		{
			DecrementPool();
			SendConnectExceptionEvent(args[0], ex.Message);
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8629)), ex);
		}
		catch (OdbcException ex2)
		{
			DecrementPool();
			SendConnectExceptionEvent(args[0], ex2.Message);
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8629)), ex2);
		}
		catch (OracleException ex3)
		{
			DecrementPool();
			SendConnectExceptionEvent(args[0], ex3.Message);
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8629)), ex3);
		}
		catch (OleDbException ex4)
		{
			DecrementPool();
			SendConnectExceptionEvent(args[0], ex4.Message);
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8629)), ex4);
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987948u, ULSCat.msoulscat_SPS_BusinessData, "Opened connection to Db: " + dbConnection.Database);
		}
		return dbConnection;
	}

	protected virtual string CreateConnectionString(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties == null)
		{
			throw new ArgumentNullException("lobSystemInstanceProperties");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in lobSystemInstanceProperties.Keys)
		{
			if (key.StartsWith("rdbconnection", StringComparison.OrdinalIgnoreCase))
			{
				string text = key.Substring("rdbconnection".Length).Trim();
				if (text.Equals("Persist Security Info", StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8840), new object[1] { "Persist Security Info" }));
				}
				stringBuilder.Append(text);
				stringBuilder.Append("=");
				stringBuilder.Append(lobSystemInstanceProperties[key]);
				stringBuilder.Append(";");
			}
		}
		stringBuilder.Append("Persist Security Info");
		stringBuilder.Append("=false;");
		return stringBuilder.ToString();
	}

	protected virtual DbAuthenticationMode GetDbAuthenticationMode(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		return DbSystemPropertyParser.GetDbAuthenticationMode(lobSystemInstanceProperties);
	}

	protected virtual ISecureStoreProvider GetSsoProvider(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		if (lobSystemInstanceProperties.ContainsKey("SsoProviderImplementation") && !lobSystemInstanceProperties.ContainsKey("SsoApplicationId"))
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8627), new object[1] { "SsoApplicationId" }));
		}
		return LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
	}

	protected virtual string GetSsoApplicationId(NamedPropertyDictionary lobSystemInstanceProperties)
	{
		return LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SsoApplicationId");
	}

	protected virtual void ValidateAuthenticationSettings(string connectionString, DbAuthenticationMode authenticationMode)
	{
		if (!authenticationMode.Equals(DbAuthenticationMode.RevertToSelf) && !authenticationMode.Equals(DbAuthenticationMode.PassThrough))
		{
			return;
		}
		DbAccessProvider dbAccessProvider = DbAccessProviderObjectFactory.DbAccessProvider;
		if (dbAccessProvider.Equals(DbAccessProvider.Odbc))
		{
			if (!connectionString.Contains("Trusted_Connection"))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8841), new object[2] { "AuthenticationMode", "Trusted_Connection" }));
			}
		}
		else if (!connectionString.Contains("Integrated Security"))
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8841), new object[2] { "AuthenticationMode", "Integrated Security" }));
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
		ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventSpsBdcDatabaseAdapterConnectionException, connectionStringObject, 300, dbConnectionStringBuilder.ConnectionString, AppDomain.CurrentDomain.FriendlyName, errorMessage);
	}
}
