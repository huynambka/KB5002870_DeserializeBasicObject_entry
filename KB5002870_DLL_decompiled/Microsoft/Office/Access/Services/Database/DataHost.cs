using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal static class DataHost
{
	private class ServerCapabilities
	{
		public bool IsSqlAzure { get; set; }

		public bool IsFullTextSearchInstalled { get; set; }

		public HashSet<int> FullTextSearchLanguages { get; private set; }

		public bool IsSqlAuthEnabled { get; set; }

		public Version ServerVersion { get; set; }

		public ServerCapabilities()
		{
			FullTextSearchLanguages = new HashSet<int>();
		}
	}

	private const string SterlingMark = "control";

	private const string s_sqlAzure = "SQL Azure";

	private const int s_dacConnectionTimeout = 60;

	private static ConcurrentDictionary<string, ServerCapabilities> s_serverCababilitiesByServerName = new ConcurrentDictionary<string, ServerCapabilities>(StringComparer.OrdinalIgnoreCase);

	public static string DefaultInitialCatalog => "master";

	public static SqlString GetLoginOptions(SecureSqlConnection connection, byte[] sid = null)
	{
		SqlString empty = SqlString.Empty;
		if (!ServerIsSQLAzure(connection))
		{
			empty += SqlString.Constant(", CHECK_POLICY = OFF");
		}
		if (sid != null)
		{
			empty += SqlString.Constant(", SID = ") + SqlString.ValueAsConstant(sid);
		}
		return empty;
	}

	public static ElevatedSqlConnectionScope OpenConnectionForDisasterRecoveryOperations(IDatabaseServerConfiguration databaseServerConfiguration, string serverName)
	{
		return OpenConnection(databaseServerConfiguration, serverName, DefaultInitialCatalog);
	}

	public static ElevatedSqlConnectionScope OpenConnectionForDatabaseManagement(IDatabaseServerConfiguration databaseConfiguration)
	{
		return OpenConnection(databaseConfiguration, DefaultInitialCatalog);
	}

	public static ElevatedSqlConnectionScope OpenConnectionForDatabaseUpgrade(IDatabaseConfiguration databaseConfiguration)
	{
		return OpenConnection(databaseConfiguration, databaseConfiguration.DatabaseName);
	}

	public static ElevatedSqlConnectionScope OpenConnectionForDatabaseProvisioning(IDatabaseConfiguration databaseConfiguration)
	{
		return OpenConnection(databaseConfiguration, databaseConfiguration.DatabaseName);
	}

	public static ElevatedSqlConnectionScope OpenConnectionForDatabaseManagement(IDatabaseServerConfiguration databaseConfiguration, string databaseName)
	{
		return OpenConnection(databaseConfiguration, databaseName);
	}

	private static ElevatedSqlConnectionScope OpenConnection(IDatabaseServerConfiguration databaseServerConfiguration, string initialCatalog)
	{
		return OpenConnection(databaseServerConfiguration, databaseServerConfiguration.ServerName, initialCatalog);
	}

	private static ElevatedSqlConnectionScope OpenConnection(IDatabaseServerConfiguration databaseServerConfiguration, string serverName, string initialCatalog)
	{
		if (string.IsNullOrEmpty(initialCatalog))
		{
			throw new ArgumentException("An initial catalog is required to open an elevated connection.", "initialCatalog");
		}
		ULS.SendTraceTag(804806u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Opening SQL Server database connection with server login (high permissions). Server: {0}. Login: {1}.", serverName, (databaseServerConfiguration.ServerCredential != null) ? databaseServerConfiguration.ServerCredential.UserName : "<Windows Identity>");
		string connectionString = GetConnectionString(serverName, initialCatalog, databaseServerConfiguration.Encrypt, databaseServerConfiguration.TrustServerCertificate, databaseServerConfiguration.ServerCredential);
		try
		{
			return new ElevatedSqlConnectionScope(new RetryableSqlConnection(connectionString), databaseServerConfiguration.ServerCredential == null);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(804807u, ULSCat.msoulscat_ACCSRV_Database, ex, "An exception was thrown when opening an elevated connection scope.");
			throw;
		}
	}

	public static string GetConnectionStringForServerManagement(IDatabaseServerConfiguration databaseServerConfiguration)
	{
		return GetConnectionString(databaseServerConfiguration, DefaultInitialCatalog, databaseServerConfiguration.ServerCredential);
	}

	public static string GetConnectionStringForApplication(IDatabaseConfiguration databaseConfiguration)
	{
		return GetConnectionString(databaseConfiguration, databaseConfiguration.DatabaseLogin);
	}

	public static string GetConnectionStringForDac(IDatabaseConfiguration databaseConfiguration, out NetworkCredential credential)
	{
		credential = new NetworkCredential(DacLoginFromDatabaseName(databaseConfiguration.DatabaseName), PasswordManager.GeneratePassword());
		return GetConnectionString(databaseConfiguration, credential, 60);
	}

	public static string GetConnectionStringForAzureCopy(IDatabaseServerConfiguration databaseServerConfiguration, NetworkCredential credential)
	{
		return GetConnectionString(databaseServerConfiguration, DefaultInitialCatalog, credential);
	}

	private static string GetConnectionString(IDatabaseConfiguration databaseConfiguration, NetworkCredential alternateCredential)
	{
		return GetConnectionString(databaseConfiguration, databaseConfiguration.DatabaseName, alternateCredential);
	}

	private static string GetConnectionString(IDatabaseServerConfiguration databaseServerConfiguration, string initialCatalog, NetworkCredential alternateCredential)
	{
		return GetConnectionString(databaseServerConfiguration.ServerName, initialCatalog, databaseServerConfiguration.Encrypt, databaseServerConfiguration.TrustServerCertificate, alternateCredential);
	}

	private static string DacLoginFromDatabaseName(string databaseName)
	{
		return databaseName + "_DacDBO";
	}

	private static string GetConnectionString(IDatabaseConfiguration databaseConfiguration, NetworkCredential alternateCredential, int timeout)
	{
		SqlConnectionStringBuilder connectionStringBuilder = GetConnectionStringBuilder(databaseConfiguration.ServerName, databaseConfiguration.DatabaseName, databaseConfiguration.Encrypt, databaseConfiguration.TrustServerCertificate, alternateCredential);
		connectionStringBuilder.ConnectTimeout = timeout;
		return connectionStringBuilder.ToString();
	}

	private static string GetConnectionString(string serverName, string initialCatalog, bool encrypt, bool trustServerCertificate, NetworkCredential alternateCredential)
	{
		return GetConnectionStringBuilder(serverName, initialCatalog, encrypt, trustServerCertificate, alternateCredential).ToString();
	}

	private static SqlConnectionStringBuilder GetConnectionStringBuilder(string serverName, string initialCatalog, bool encrypt, bool trustServerCertificate, NetworkCredential alternateCredential)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = serverName;
		sqlConnectionStringBuilder.InitialCatalog = initialCatalog;
		sqlConnectionStringBuilder.PersistSecurityInfo = true;
		sqlConnectionStringBuilder.Encrypt = encrypt;
		sqlConnectionStringBuilder.TrustServerCertificate = trustServerCertificate;
		sqlConnectionStringBuilder.ConnectTimeout = 30;
		sqlConnectionStringBuilder.ApplicationName = BrandStrings.AccessServices;
		if (alternateCredential != null)
		{
			sqlConnectionStringBuilder.UserID = alternateCredential.UserName;
			sqlConnectionStringBuilder.Password = alternateCredential.Password;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		return sqlConnectionStringBuilder;
	}

	public static bool ServerSupportsApplicationDatabases(SecureSqlConnection connection)
	{
		Version version = new Version("11.0.2100.60");
		Version version2 = new Version("11.0.1944.0");
		ServerCapabilities serverCapabilities = GetServerCapabilities(connection);
		if (serverCapabilities.IsSqlAzure)
		{
			return version2 <= serverCapabilities.ServerVersion;
		}
		return version <= serverCapabilities.ServerVersion;
	}

	public static bool ServerIsSQLAzure(SecureSqlConnection connection)
	{
		ServerCapabilities serverCapabilities = GetServerCapabilities(connection);
		return serverCapabilities.IsSqlAzure;
	}

	public static bool IsSterlingServer(string serverName)
	{
		try
		{
			string hostName = Dns.GetHostEntry(serverName).HostName;
			return hostName.IndexOf('.' + "control" + '.', StringComparison.OrdinalIgnoreCase) >= 0;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6837282u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DataHost.IsSterlingServer: Failed to do NSLookup for the given server {0}. Exception: {1}", serverName, ex);
			return false;
		}
	}

	internal static bool IsFulltextInstalled(SecureSqlConnection connection)
	{
		ServerCapabilities serverCapabilities = GetServerCapabilities(connection);
		return serverCapabilities.IsFullTextSearchInstalled;
	}

	internal static bool ServerSupportsFulltextForLanguage(SecureSqlConnection connection, int lcid)
	{
		if (lcid == 0)
		{
			return false;
		}
		ServerCapabilities serverCapabilities = GetServerCapabilities(connection);
		return serverCapabilities.FullTextSearchLanguages.Contains(lcid);
	}

	internal static bool IsSqlAuthEnabled(SecureSqlConnection connection)
	{
		ServerCapabilities serverCapabilities = GetServerCapabilities(connection);
		return serverCapabilities.IsSqlAuthEnabled;
	}

	private static ServerCapabilities GetServerCapabilities(SecureSqlConnection connection)
	{
		return s_serverCababilitiesByServerName.GetOrAdd(connection.DataSource, (string serverName) => GetServerCapabilitiesUncached(connection));
	}

	private static ServerCapabilities GetServerCapabilitiesUncached(SecureSqlConnection connection)
	{
		ServerCapabilities serverCapabilities = new ServerCapabilities();
		using (SecureSqlCommand secureSqlCommand = connection.CreateNonRetryableCommand())
		{
			SqlString commandText = SqlString.Format(SqlString.Constant("SELECT @version = CONVERT(NVARCHAR, SERVERPROPERTY('productversion'))\r\n\t\t\t\t\t\t\t\t\t\tSELECT @issqlazure = CASE WHEN CONVERT(NVARCHAR, SERVERPROPERTY('edition')) = {0} THEN 1 ELSE 0 END\r\n\r\n\t\t\t\t\t\t\t\t\t\tIF @issqlazure != 1\r\n\t\t\t\t\t\t\t\t\t\tBEGIN\r\n\t\t\t\t\t\t\t\t\t\t\tEXECUTE sp_executesql N'SELECT @fulltextenabledout = FULLTEXTSERVICEPROPERTY(''IsFulltextInstalled'')', N'@fulltextenabledout BIT OUT', @fulltextenabledout = @fulltextenabled OUT\r\n\t\t\t\t\t\t\t\t\t\t\tSELECT @sqlauthenabled = CASE WHEN SERVERPROPERTY('IsIntegratedSecurityOnly') = 0 THEN 1 ELSE 0 END\r\n\t\t\t\t\t\t\t\t\t\tEND"), SqlString.Value("SQL Azure"));
			secureSqlCommand.CommandText = commandText;
			SqlParameter sqlParameter = secureSqlCommand.Parameters.Add("@issqlazure", SqlDbType.Bit);
			SqlParameter sqlParameter2 = secureSqlCommand.Parameters.Add("@version", SqlDbType.NVarChar);
			sqlParameter2.Size = 32;
			SqlParameter sqlParameter3 = secureSqlCommand.Parameters.Add("@fulltextenabled", SqlDbType.Bit);
			SqlParameter sqlParameter4 = secureSqlCommand.Parameters.Add("@sqlauthenabled", SqlDbType.Bit);
			sqlParameter.Direction = ParameterDirection.Output;
			sqlParameter2.Direction = ParameterDirection.Output;
			sqlParameter3.Direction = ParameterDirection.Output;
			sqlParameter4.Direction = ParameterDirection.Output;
			secureSqlCommand.ExecuteNonQueryLogged();
			serverCapabilities.IsSqlAzure = (bool)sqlParameter.Value;
			serverCapabilities.ServerVersion = new Version((string)sqlParameter2.Value);
			if (serverCapabilities.IsSqlAzure)
			{
				serverCapabilities.IsFullTextSearchInstalled = false;
				serverCapabilities.IsSqlAuthEnabled = true;
			}
			else
			{
				serverCapabilities.IsFullTextSearchInstalled = (bool)sqlParameter3.Value;
				serverCapabilities.IsSqlAuthEnabled = (bool)sqlParameter4.Value;
				secureSqlCommand.Parameters.Clear();
				secureSqlCommand.CommandText = SqlString.Constant("SELECT [lcid] FROM [sys].[fulltext_languages]");
				using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
				while (sqlDataReader.Read())
				{
					serverCapabilities.FullTextSearchLanguages.Add((int)sqlDataReader["lcid"]);
				}
			}
		}
		return serverCapabilities;
	}
}
