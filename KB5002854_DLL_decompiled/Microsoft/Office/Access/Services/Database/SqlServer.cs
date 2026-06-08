using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;

namespace Microsoft.Office.Access.Services.Database;

internal class SqlServer : DatabaseServer
{
	internal class SqlDatabaseCollection : ServerDatabaseCollection
	{
		private readonly SqlServer m_server;

		private static readonly string SetSingleModeScript = SqlUtil.ReadSqlScript("PreUnprovisionSqlServerApplication.sql");

		private static readonly string DropDatabaseScript = SqlUtil.ReadSqlScript("UnprovisionApplication.sql");

		internal virtual string RenameDatabaseScript => SqlUtil.ReadSqlScript("SqlServerRenameDatabase.sql");

		private SecureSqlConnection ServerConnection => m_server.Connection;

		protected override IServer Server => m_server;

		internal SqlDatabaseCollection(SqlServer server)
		{
			m_server = server;
		}

		public override IDatabase Get(IDatabaseConfiguration databaseConfiguration)
		{
			return new SqlDatabase(m_server, databaseConfiguration);
		}

		protected override void CreateInternal(IDatabaseConfiguration configuration)
		{
			if (!string.IsNullOrEmpty(configuration.Collation))
			{
				ServerCollationInfo.GetServerCollationInfo(configuration).ValidateCollation(configuration.Collation);
			}
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(ServerConnection);
			SqlString createDatabaseQuery = GetCreateDatabaseQuery(configuration);
			sqlScriptBatcher.ExecuteScript(createDatabaseQuery, 300);
		}

		protected override void RenameInternal(string databaseName, string newDatabaseName)
		{
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(ServerConnection);
			SqlString script = SqlString.Format(RenameDatabaseScript, SqlString.Identifier(databaseName), SqlString.Identifier(newDatabaseName));
			sqlScriptBatcher.ExecuteScript(script);
		}

		internal virtual void SetSingleMode(string databaseName)
		{
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(ServerConnection);
			SqlString script = SqlString.Format(SetSingleModeScript, SqlString.Value(databaseName), SqlString.Identifier(databaseName));
			sqlScriptBatcher.ExecuteScript(script);
		}

		protected override void Drop(string databaseName)
		{
			SetSingleMode(databaseName);
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(ServerConnection);
			SqlString script = SqlString.Format(DropDatabaseScript, SqlString.Identifier(databaseName));
			sqlScriptBatcher.ExecuteScript(script);
		}

		protected override List<string> ListInternal(string pattern = null, DateTime? cutoffDate = null, bool orderByDate = false)
		{
			return SqlUtil.ExecuteVector<string>(ServerConnection, GetDatabaseNamesQuery(pattern, cutoffDate, countOnly: false, orderByDate));
		}

		protected override int CountInternal(string pattern = null, DateTime? cutoffDate = null)
		{
			SqlUtil.TryExecuteScalar<int>(ServerConnection, GetDatabaseNamesQuery(pattern, cutoffDate, countOnly: true), out var result);
			return result;
		}

		internal static SqlString GetDatabaseNamesQuery(string pattern, DateTime? cutoffDate, bool countOnly = false, bool orderByDate = false)
		{
			string format = string.Format(CultureInfo.InvariantCulture, "SELECT {0} FROM sys.databases", new object[1] { countOnly ? "Count(*)" : "name" });
			SqlString result = SqlString.Format(format);
			IList<SqlString> list = new List<SqlString>();
			if (!string.IsNullOrEmpty(pattern))
			{
				list.Add(SqlString.Format("name LIKE {0}", SqlString.Value(pattern)));
			}
			if (cutoffDate.HasValue)
			{
				list.Add(SqlString.Format("CAST(create_date AS DATE) < CAST({0} AS DATE)", SqlString.Value(cutoffDate)));
			}
			if (list.Count != 0)
			{
				result += SqlString.Format(" WHERE {0}", list.SeparateBy(" AND "));
			}
			if (orderByDate)
			{
				result += SqlString.Format(" ORDER BY [create_date] DESC");
			}
			return result;
		}

		internal virtual SqlString GetCreateDatabaseQuery(IDatabaseConfiguration configuration)
		{
			SqlString sqlString = ((!string.IsNullOrEmpty(configuration.Collation)) ? SqlString.Format(" COLLATE {0}", SqlString.SafeVariableName(configuration.Collation)) : SqlString.Empty);
			return SqlString.Format("SET NOCOUNT ON;\r\nGO\r\nCREATE DATABASE {0}{1}\r\nGO", SqlString.SafeVariableName(configuration.DatabaseName), sqlString);
		}
	}

	internal class SqlLoginCollection : ServerLoginCollection
	{
		private readonly SqlServer m_server;

		private static readonly string CreateLoginScript = SqlUtil.ReadSqlScript("PreProvisionApplicationSqlSecurity.sql");

		private static readonly string DropLoginScript = SqlUtil.ReadSqlScript("UnprovisionApplicationSqlSecurity.sql");

		private SecureSqlConnection ServerConnection => m_server.Connection;

		protected override IServer Server => m_server;

		internal SqlLoginCollection(SqlServer server)
		{
			m_server = server;
		}

		protected override List<string> ListInternal(string pattern = null, bool enabledOnly = false)
		{
			return SqlUtil.ExecuteVector<string>(ServerConnection, GetLoginNamesQuery(pattern, enabledOnly));
		}

		protected override int CountInternal(string pattern = null, bool enabledOnly = false)
		{
			SqlUtil.TryExecuteScalar<int>(ServerConnection, GetLoginNamesQuery(pattern, enabledOnly, countOnly: true), out var result);
			return result;
		}

		protected override IDictionary<string, byte[]> GetIdentifiersInternal(IEnumerable<string> loginNames)
		{
			IDictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
			using SecureSqlCommand secureSqlCommand = ServerConnection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Constant("SELECT [name], [sid] FROM [sys].[sql_logins] WHERE ") + loginNames.Select((string loginName) => SqlString.Identifier("name") + SqlString.Constant(" = ") + SqlString.Value(loginName)).SeparateBy(" OR ");
			using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
			while (sqlDataReader.Read())
			{
				dictionary.Add((string)sqlDataReader["name"], (byte[])sqlDataReader["sid"]);
			}
			return dictionary;
		}

		protected override void CreateInternal(NetworkCredential loginCredential, byte[] sid = null)
		{
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(ServerConnection);
			SqlString script = SqlString.Format(CreateLoginScript, SqlString.Identifier(loginCredential.UserName), SqlString.Value(loginCredential.Password), GetLoginOptions(sid));
			sqlScriptBatcher.ExecuteScript(script, null, logScript: false);
		}

		protected override void Drop(string loginName)
		{
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(ServerConnection);
			SqlString script = SqlString.Format(DropLoginScript, SqlString.Value(loginName), SqlString.Identifier(loginName));
			sqlScriptBatcher.ExecuteScript(script);
		}

		protected override void UpdateInternal(NetworkCredential login)
		{
			using SecureSqlCommand secureSqlCommand = ServerConnection.CreateCommand();
			secureSqlCommand.CommandText = SqlScript.Statement(SqlScript.AlterLoginClause(login.UserName), SqlScript.WithClause(SqlScript.EqualsClause(SqlString.Constant("PASSWORD"), SqlString.Value(login.Password))));
			secureSqlCommand.ExecuteNonQueryLogged();
		}

		protected override void EnableInternal(string loginName)
		{
			using SecureSqlCommand secureSqlCommand = ServerConnection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Format("ALTER LOGIN {0} {1};", SqlString.Identifier(loginName), SqlString.Constant("ENABLE"));
			secureSqlCommand.ExecuteNonQuery();
		}

		protected override void DisableInternal(string loginName)
		{
			using SecureSqlCommand secureSqlCommand = ServerConnection.CreateCommand();
			secureSqlCommand.CommandText = SqlString.Format("ALTER LOGIN {0} {1};", SqlString.Identifier(loginName), SqlString.Constant("DISABLE"));
			secureSqlCommand.ExecuteNonQuery();
		}

		protected override bool IsEnabledInternal(string loginName)
		{
			if (SqlUtil.TryExecuteScalar<bool>(ServerConnection, SqlString.Format("SELECT is_disabled FROM sys.sql_logins WHERE name = {0}", SqlString.Value(loginName)), out var result))
			{
				return !result;
			}
			return false;
		}

		internal static SqlString GetLoginNamesQuery(string pattern, bool enabledOnly = false, bool countOnly = false)
		{
			string format = string.Format(CultureInfo.InvariantCulture, "SELECT {0} FROM sys.sql_logins", new object[1] { countOnly ? "Count(*)" : "name" });
			SqlString result = SqlString.Format(format);
			IList<SqlString> list = new List<SqlString>();
			if (!string.IsNullOrEmpty(pattern))
			{
				list.Add(SqlString.Format("name LIKE {0}", SqlString.Value(pattern)));
			}
			if (enabledOnly)
			{
				list.Add(SqlString.Format("is_disabled = 0"));
			}
			if (list.Count != 0)
			{
				result += SqlString.Format(" WHERE {0}", list.SeparateBy(" AND "));
			}
			return result;
		}

		internal virtual SqlString GetLoginOptions(byte[] sid)
		{
			SqlString empty = SqlString.Empty;
			empty += SqlString.Constant(", CHECK_POLICY = OFF");
			if (sid != null)
			{
				empty += SqlString.Constant(", SID = ") + SqlString.ValueAsConstant(sid);
			}
			return empty;
		}
	}

	internal const int CreateDatabaseTimeoutInSeconds = 300;

	private ElevatedSqlConnectionScope m_connectionScope;

	private ElevatedSqlConnectionScope ConnectionScope
	{
		get
		{
			if (m_connectionScope == null)
			{
				m_connectionScope = DataHost.OpenConnectionForDatabaseManagement(base.Configuration);
			}
			return m_connectionScope;
		}
	}

	internal SecureSqlConnection Connection => ConnectionScope.Connection;

	public override ServerType Type => ServerType.SqlServer;

	public override IDatabaseCollection Databases => new SqlDatabaseCollection(this);

	public override ILoginCollection Logins => new SqlLoginCollection(this);

	internal SqlServer(IDatabaseServerConfiguration configuration, SecureSqlConnection connection = null)
		: base(configuration)
	{
		if (connection != null)
		{
			m_connectionScope = new ElevatedSqlConnectionScope(connection, fRevert: false);
		}
	}

	protected override bool UserHasPrivilegeInternal(ServerPrivileges privilege)
	{
		using SecureSqlCommand secureSqlCommand = Connection.CreateCommand();
		secureSqlCommand.CommandText = SqlString.Format("SELECT IS_SRVROLEMEMBER({0})", GetSqlPrivilegeName(privilege));
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
		return sqlDataReader.Read() && sqlDataReader.GetInt32(0) > 0;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && m_connectionScope != null)
		{
			m_connectionScope.Dispose();
		}
	}

	private static SqlString GetSqlPrivilegeName(ServerPrivileges privilege)
	{
		return privilege switch
		{
			ServerPrivileges.DatabaseCreation => SqlString.Value("dbcreator"), 
			ServerPrivileges.SecurityAdministration => SqlString.Value("securityadmin"), 
			_ => throw new InvalidOperationException("Unknown privilege"), 
		};
	}
}
