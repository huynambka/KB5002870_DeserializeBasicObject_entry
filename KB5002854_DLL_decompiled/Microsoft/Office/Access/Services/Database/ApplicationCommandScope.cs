using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ApplicationCommandScope : SqlCommandScope, ISqlConnectionFactory
{
	private byte[] m_cookie;

	private readonly Application m_application;

	public string DatabaseUser { get; private set; }

	protected byte[] SecurityContextCookie => m_cookie;

	protected ApplicationCommandScope(ElevatedSqlConnectionScope connectionScope, Application application, string databaseUser)
		: base(connectionScope)
	{
		try
		{
			if ((m_connectionScope = connectionScope) == null)
			{
				throw new ArgumentNullException("connectionScope", "The connection scope cannot be null when opening a command scope.");
			}
			if ((m_application = application) == null)
			{
				throw new ArgumentNullException("application", "The application cannot be null when opening a command scope.");
			}
			string text = (DatabaseUser = databaseUser);
			if (text == null)
			{
				throw new ArgumentNullException("databaseUser", "The databaseUser cannot be null when opening a command scope.");
			}
			ExecuteAs();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2229533u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Failed to open an application command scope. Attempting to dispose the instance to revert any security context changes to the connection. Exception: {{{0}}}", ex);
			Dispose();
			throw;
		}
	}

	public static ApplicationCommandScope Get(Application application, CurrentUser user, UserPrivileges requestedPrivileges)
	{
		user.VerifyPrivileges(application, requestedPrivileges);
		if (!ReadOnlyRequest(requestedPrivileges) && application.ReadOnly)
		{
			throw new DataException(AccessServerMessageId.AccessSqlException_SqlError40682);
		}
		string text = DatabaseUserForRequest(application, user, requestedPrivileges);
		if (RequestCache.CachedApplicationCommandScopes.TryGetValue(text, out var value))
		{
			ULS.SendTraceTag(1869764u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Reusing an ApplicationCommandScope for databaseUser={0}.", text);
		}
		else
		{
			ULS.SendTraceTag(1869765u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Creating a new ApplicationCommandScope for databaseUser={0}.", text);
			string databaseConnectionString = application.GetDatabaseConnectionString();
			ElevatedSqlConnectionScope elevatedSqlConnectionScope = null;
			try
			{
				application.SetAppDatabaseAsAccessed();
				application.EnsureAppDatabaseIsActive();
				elevatedSqlConnectionScope = new ElevatedSqlConnectionScope(new RetryableSqlConnection(databaseConnectionString), fRevert: false);
				value = new ApplicationCommandScope(elevatedSqlConnectionScope, application, text);
				if (RequestCache.CachedApplicationCommandScopes.TryGetValue(text, out var value2))
				{
					ULS.SendTraceTag(2470914u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "A command scope with matching privileges was established before caching another command scope. The cached command scope will be used. Database User: '{0}'.", text);
					value.Dispose();
					value = value2;
				}
				RequestCache.CachedApplicationCommandScopes[text] = value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1869766u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationCommandScope.Get: Exception occurred opening application database connection: {0}", ex);
				if (value != null)
				{
					value.Dispose();
				}
				else
				{
					elevatedSqlConnectionScope?.Dispose();
				}
				throw;
			}
		}
		return value;
	}

	public static string DatabaseUserForRequest(Application application, CurrentUser user, UserPrivileges requestedPrivileges)
	{
		if (user.IsAuthenticated)
		{
			if ((requestedPrivileges & UserPrivileges.Author) != UserPrivileges.None)
			{
				return "AccessAuthor";
			}
			if ((requestedPrivileges & UserPrivileges.Write) != UserPrivileges.None)
			{
				return "AccessWriter";
			}
			if ((requestedPrivileges & UserPrivileges.Read) != UserPrivileges.None)
			{
				return "AccessReader";
			}
			return string.Empty;
		}
		return application.AnonymousAccessMode switch
		{
			AnonymousAccessMode.ReadOnly => "AccessAnonymousReader", 
			_ => string.Empty, 
		};
	}

	private void ExecuteAs()
	{
		string databaseUser = DatabaseUser;
		if (string.IsNullOrEmpty(databaseUser))
		{
			throw new UnauthorizedAccessException();
		}
		string script = string.Format(CultureInfo.InvariantCulture, "DECLARE @cookie VARBINARY(100);\r\n\t\t\t\tEXECUTE AS USER = {0} WITH COOKIE INTO @cookie;\r\n\t\t\t\tSELECT @cookie AS Cookie,\r\n\t\t\t\t[AccessSystem].[ApplicationPropertiesSelect](N'SystemSchemaVersion') AS SystemSchemaVersion,\r\n\t\t\t\t[AccessSystem].[ApplicationPropertiesSelect](N'ProtocolVersion') AS ProtocolVersion,\r\n\t\t\t\t[AccessSystem].[ApplicationPropertiesSelect](N'OriginalSystemSchemaVersion') AS OriginalSystemSchemaVersion,\r\n\t\t\t\t[AccessSystem].[ApplicationPropertiesSelect](N'OriginalProtocolVersion') AS OriginalProtocolVersion;", new object[1] { SqlSecurity.EscapeValue(databaseUser) });
		ExecuteReaderDelegate readerDelegate = delegate(SqlDataReader reader)
		{
			reader.Read();
			m_cookie = (byte[])reader["Cookie"];
			try
			{
				string text = StringUtilities.ToScrubFreeVersionString(reader["OriginalSystemSchemaVersion"].ToString());
				string text2 = StringUtilities.ToScrubFreeVersionString(reader["OriginalProtocolVersion"].ToString());
				ULS.SendTraceTag(3285069u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application's original system schema version is '{0}' and original protocol version is '{1}'.", text, text2);
				if (!Version.TryParse(reader["SystemSchemaVersion"].ToString(), out var result))
				{
					ULS.SendTraceTag(1431443u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "The application's system schema version '{0}' is not in a valid format.", reader["SystemSchemaVersion"].ToString());
					throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
				}
				string text3 = StringUtilities.ToScrubFreeVersionString(result);
				ULS.SendTraceTag(3285070u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application's system schema version is '{0}'.", text3);
				if (!Version.TryParse(reader["ProtocolVersion"].ToString(), out var result2))
				{
					ULS.SendTraceTag(1431444u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "The application's protocol version '{0}' is not in a valid format.", reader["ProtocolVersion"].ToString());
					throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
				}
				string text4 = StringUtilities.ToScrubFreeVersionString(result2);
				ULS.SendTraceTag(3285071u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "The application's protocol version is '{0}'.", text4);
				if (new AccessFeature(AccessFeatureId.AccessSchemaUpgraderV2).IsFeatureFlighted())
				{
					if (new ApplicationDatabaseUpgrader2().UpgradeIfNecessary(m_application.DatabaseConfiguration, result, result2))
					{
						ResetConnection();
					}
				}
				else if (new ApplicationDatabaseUpgrader().UpgradeIfNecessary(m_application.DatabaseConfiguration, result, result2))
				{
					ResetConnection();
				}
			}
			catch (Exception ex)
			{
				reader.Close();
				ULS.SendExceptionTag(1431445u, ULSCat.msoulscat_ACCSRV_Database, ex, "An error occurred reading application properties while opening a command scope.");
				throw;
			}
		};
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "ExecuteAs"))
		{
			ExecuteReader(script, readerDelegate);
		}
		ULS.SendTraceTag(1431446u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Established SQL security context. Database User: '{0}'.", databaseUser);
		ExecutePostOpenConnectionActions();
	}

	protected override void Revert()
	{
		try
		{
			using SecureSqlCommand secureSqlCommand = base.Connection.CreateCommand();
			ULS.SendTraceTag(4297632u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationCommandScope.Revert: Reverting the Security context ");
			secureSqlCommand.CommandTimeout = CommandTimeout;
			secureSqlCommand.CommandText = SqlString.Constant("REVERT WITH COOKIE = @cookie;");
			secureSqlCommand.Parameters.Add("@cookie", SqlDbType.VarBinary, 100).Value = m_cookie;
			try
			{
				AsyncCallback result = base.RevertCallBack;
				secureSqlCommand.BeginExecuteNonQuery(result, secureSqlCommand);
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1701762u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ApplicationCommandScope.Revert: Exception occurred while reverting security context: {{{0}}}", ex);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2144218u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ApplicationCommandScope.Revert: The security context cannot be reverted. Exception {{{0}}}.", ex2);
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "DatabaseUser={0}", new object[1] { DatabaseUser });
	}

	public void ResetConnection()
	{
		string databaseConnectionString = m_application.GetDatabaseConnectionString();
		try
		{
			for (int i = 0; i < 4; i++)
			{
				try
				{
					if (m_connectionScope != null)
					{
						m_connectionScope.Dispose();
						m_connectionScope = null;
					}
					int num = (i + 1) * 5000;
					ULS.SendTraceTag(1701763u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ApplicationCommandScope.ResetConnection: The previous connection was dropped. Opening a new connection again.");
					ULS.SendTraceTag(1701764u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ApplicationCommandScope.ResetConnection: Sleeping for {0} milliseconds and Retrying. Attempt#{1}", num, i + 1);
					Thread.Sleep(num);
					m_connectionScope = new ElevatedSqlConnectionScope(new RetryableSqlConnection(databaseConnectionString), fRevert: false);
					ExecuteAs();
					break;
				}
				catch (SqlServerUnreachableException ex)
				{
					ULS.SendTraceTag(1857118u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ApplicationCommandScope.ResetConnection: Access Services is unable to create a connection with Sql Server", ex);
					throw;
				}
				catch (SqlException ex2)
				{
					ULS.SendTraceTag(1701765u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ApplicationCommandScope.ResetConnection: A SqlException was thrown while trying to open a connection {{{0}}}", ex2);
					if (i == 3)
					{
						ULS.SendTraceTag(1701766u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ApplicationCommandScope.ResetConnection: Maximum Retries reached. Giving up");
						throw;
					}
				}
			}
		}
		catch (Exception ex3)
		{
			if (m_connectionScope != null)
			{
				m_connectionScope.Dispose();
			}
			ULS.SendExceptionTag(1701767u, ULSCat.msoulscat_ACCSRV_Database, ex3, "ApplicationCommandScope.ResetConnection: Exception occurred while creating a new database connection.");
			throw;
		}
	}

	private void ExecutePostOpenConnectionActions()
	{
		if (base.Connection is RetryableSqlConnection)
		{
			((RetryableSqlConnection)base.Connection).SetSqlConnectionFactory(this);
		}
	}

	internal static bool ReadOnlyRequest(UserPrivileges requestedPrivileges)
	{
		return (requestedPrivileges & (UserPrivileges.Write | UserPrivileges.Author)) == 0;
	}
}
