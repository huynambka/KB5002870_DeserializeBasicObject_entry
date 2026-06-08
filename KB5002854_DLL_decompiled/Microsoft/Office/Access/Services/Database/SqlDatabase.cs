using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SqlDatabase : Database
{
	internal class SqlTableCollection : DatabaseTableCollection
	{
		private readonly SqlDatabase m_database;

		private SecureSqlConnection DatabaseConnection => m_database.Connection;

		protected override IDatabase Database => m_database;

		internal SqlTableCollection(SqlDatabase database)
		{
			m_database = database;
		}

		public override ITable Get(string tableName)
		{
			return new SqlTable(m_database, tableName);
		}

		protected override void CreateInternal(string tableName, IDictionary<string, ColumnDataType> schema)
		{
			SqlString sqlString = schema.Select((KeyValuePair<string, ColumnDataType> pair) => SqlString.Format("{0} {1}", SqlString.Identifier(pair.Key), GetSqlDataType(pair.Value))).SeparateBy(", ");
			using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("CREATE TABLE {0} ({1});", SqlString.Identifier(tableName), sqlString);
			secureSqlCommand.ExecuteNonQueryLogged();
		}

		protected override void Drop(string tableName)
		{
			using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("DROP TABLE {0}", SqlString.Identifier(tableName));
			secureSqlCommand.ExecuteNonQueryLogged();
		}

		protected override int CountInternal(string pattern)
		{
			using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format(GetTableCountQuery(pattern));
			return (int)secureSqlCommand.ExecuteScalarLogged();
		}

		internal static SqlString GetTableCountQuery(string pattern)
		{
			SqlString result = SqlString.Format("SELECT COUNT(*) FROM sys.tables");
			IList<SqlString> list = new List<SqlString>();
			if (!string.IsNullOrEmpty(pattern))
			{
				list.Add(SqlString.Format("name LIKE {0}", SqlString.Value(pattern)));
			}
			if (list.Count != 0)
			{
				result += SqlString.Format(" WHERE {0}", list.SeparateBy(" AND "));
			}
			return result;
		}

		internal static SqlString GetSqlDataType(ColumnDataType type)
		{
			return type switch
			{
				ColumnDataType.Integer => SqlString.Constant("INT"), 
				ColumnDataType.String => SqlString.Constant("VARCHAR(255)"), 
				_ => throw new NotImplementedException("The specified data type is not supported"), 
			};
		}
	}

	internal class SqlUserCollection : DatabaseUserCollection
	{
		private readonly SqlDatabase m_database;

		internal override IDatabase Database => m_database;

		internal SecureSqlConnection DatabaseConnection => m_database.Connection;

		internal SqlUserCollection(SqlDatabase database)
		{
			m_database = database;
		}

		protected override int CountInternal(string pattern)
		{
			using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format(GetUserNamesQuery(pattern));
			return (int)secureSqlCommand.ExecuteScalarLogged();
		}

		protected override void DeleteInternal(string userName)
		{
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(DatabaseConnection);
			SqlString script = SqlString.Format(DropUserScript, SqlString.Value(userName), SqlString.Identifier(userName));
			sqlScriptBatcher.ExecuteScript(script);
		}

		protected override void Alter(string loginName, string userName)
		{
			using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("ALTER USER {0} WITH LOGIN = {1}", SqlString.Identifier(userName), SqlString.Identifier(loginName));
			secureSqlCommand.ExecuteNonQueryLogged();
		}

		protected override void CreateInternal(string userName, string databaseLogin, string schema = null)
		{
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(DatabaseConnection);
			SqlString script = SqlString.Format("CREATE USER {0} FOR LOGIN {1} WITH DEFAULT_SCHEMA = {2}", SqlString.Identifier(userName), SqlString.Identifier(databaseLogin), SqlString.Identifier(schema ?? "dbo"));
			sqlScriptBatcher.ExecuteScript(script);
		}

		protected override void GrantPermissionInternal(string userName, string permissionLevel)
		{
			using SecureSqlCommand secureSqlCommand = DatabaseConnection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format(" EXEC sp_addrolemember {0}, {1} ", SqlString.Value(permissionLevel), SqlString.Value(userName));
			secureSqlCommand.ExecuteNonQueryLogged();
		}

		protected override void ConfigureProxyInternal()
		{
			SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(DatabaseConnection);
			SqlString script = SqlString.Format(ConfigureProxyUserScript);
			sqlScriptBatcher.ExecuteScript(script);
		}

		protected override byte[] GetLoginIdentifierInternal(string userName)
		{
			SqlUtil.TryExecuteScalar<byte[]>(DatabaseConnection, SqlString.Format("SELECT [sid] FROM [sys].[database_principals] WHERE name = {0}", SqlString.Value(userName)), out var result);
			return result;
		}

		internal static SqlString GetUserNamesQuery(string pattern)
		{
			SqlString result = SqlString.Format("SELECT COUNT(*) FROM sys.sysusers");
			IList<SqlString> list = new List<SqlString>();
			if (!string.IsNullOrEmpty(pattern))
			{
				list.Add(SqlString.Format("name LIKE {0}", SqlString.Value(pattern)));
			}
			if (list.Count != 0)
			{
				result += SqlString.Format(" WHERE {0}", list.SeparateBy(" AND "));
			}
			return result;
		}
	}

	private static readonly string ConfigureProxyUserScript = SqlUtil.ReadSqlScript("ProvisionDatabaseProviderProxyUser.sql");

	private static readonly string DropUserScript = SqlUtil.ReadSqlScript("UnprovisionDatabaseProviderSqlSecurity.sql");

	private readonly SqlServer m_server;

	private ElevatedSqlConnectionScope m_connectionScope;

	internal virtual string SetReadWriteScript => SqlUtil.ReadSqlScript("SqlServerSetReadWrite.sql");

	public override IUserCollection Users => new SqlUserCollection(this);

	public override ITableCollection Tables => new SqlTableCollection(this);

	internal ElevatedSqlConnectionScope ConnectionScope
	{
		get
		{
			if (m_connectionScope == null)
			{
				m_connectionScope = DataHost.OpenConnectionForDatabaseProvisioning(base.Configuration);
			}
			return m_connectionScope;
		}
	}

	internal SecureSqlConnection Connection => ConnectionScope.Connection;

	internal SqlServer Server => m_server;

	internal SqlDatabase(SqlServer server, IDatabaseConfiguration configuration)
		: base(configuration)
	{
		m_server = server;
	}

	protected override void LockInternal()
	{
		ConnectionScope.ClearConnectionPool();
		using SecureSqlCommand secureSqlCommand = Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", SqlString.Identifier(base.Name));
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	protected override void UnlockInternal()
	{
		using (SecureSqlCommand secureSqlCommand = Connection.CreateCommand())
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} SET MULTI_USER;", SqlString.Identifier(base.Name));
			secureSqlCommand.ExecuteNonQueryLogged();
		}
		RequestCache.ResetCachedCommandScopeConnections();
	}

	protected override void SetRecursiveTriggersInternal()
	{
		using SecureSqlCommand secureSqlCommand = Server.Connection.CreateCommand();
		secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} SET RECURSIVE_TRIGGERS ON;", SqlString.Identifier(base.Name));
		Connection.Close();
		secureSqlCommand.ExecuteNonQuery();
		ConnectionScope.ClearConnectionPool();
		ConnectionScope.ResetConnection();
	}

	protected override void SetReadWriteInternal(DatabaseReadWriteState state)
	{
		SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(Connection);
		SqlString script = SqlString.Format(SetReadWriteScript, SqlString.Identifier(base.Name), GetSqlReadWriteState(state));
		sqlScriptBatcher.ExecuteScript(script);
	}

	protected override void UpdateCapacityInternal(int capacityGB)
	{
		ULS.SendTraceTag(7889883u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlDatabase.UpdateCapacity: DatabaseName='{0}'. Updating Database capacity is not supported for Sql Server.", base.Name);
		throw new DatabaseProviderException(DatabaseProviderError.NotSupported);
	}

	protected override void UpdateCollationInternal(string collation)
	{
		using SecureSqlCommand secureSqlCommand = Server.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} COLLATE {1}", SqlString.Identifier(base.Name), SqlString.SafeVariableName(collation));
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	protected override decimal GetSizeMBInternal()
	{
		ULS.SendTraceTag(7663707u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlDatabase.GetSizeMB: DatabaseName='{0}'. Operation not supported for Sql Server. Returning default value", base.Name);
		return -1m;
	}

	protected override decimal GetCapacityMBInternal()
	{
		ULS.SendTraceTag(7663708u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlDatabase.GetCapacityMB: DatabaseName='{0}'. Operation not supported for Sql Server. Returning default value", base.Name);
		return -1m;
	}

	protected override string GetCollationInternal()
	{
		SqlString commandText = SqlString.Format("SELECT DATABASEPROPERTYEX({0}, 'Collation')", SqlString.Value(base.Name));
		SqlUtil.TryExecuteScalar<string>(Connection, commandText, out var result);
		return result;
	}

	protected override bool IsReadOnlyInternal()
	{
		using SecureSqlCommand secureSqlCommand = Server.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("SELECT Top 1 [Is_Read_Only] FROM [sys].[databases] WHERE [name] = {0};", SqlString.Value(base.Name));
		return (bool)secureSqlCommand.ExecuteScalarLogged();
	}

	protected override void SetEncryptionInternal(bool off)
	{
		ULS.SendTraceTag(22397787u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlDatabase.SetEncryption: DatabaseName='{0}'. Setting Database encryption is not supported for Sql Server.", base.Name);
	}

	protected override void MoveToElasticPoolInternal(string elasticPoolName)
	{
		ULS.SendTraceTag(22397905u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlDatabase.SetEncryption: DatabaseName='{0}'. Setting Elastic Pool is not supported for Sql Server.", base.Name);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && m_connectionScope != null)
		{
			m_connectionScope.Dispose();
		}
	}

	internal static SqlString GetSqlReadWriteState(DatabaseReadWriteState state)
	{
		return state switch
		{
			DatabaseReadWriteState.Read => SqlString.Constant("READ_ONLY"), 
			DatabaseReadWriteState.ReadWrite => SqlString.Constant("READ_WRITE"), 
			_ => throw new NotImplementedException(), 
		};
	}
}
