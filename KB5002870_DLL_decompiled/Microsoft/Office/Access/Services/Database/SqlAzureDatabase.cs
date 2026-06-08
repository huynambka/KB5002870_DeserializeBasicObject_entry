using System.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SqlAzureDatabase : SqlDatabase
{
	internal override string SetReadWriteScript => SqlUtil.ReadSqlScript("SqlAzureSetReadWrite.sql");

	public override IUserCollection Users => new SqlUserCollection(this);

	internal SqlAzureDatabase(SqlAzureServer server, IDatabaseConfiguration configuration)
		: base(server, configuration)
	{
	}

	protected override void LockInternal()
	{
		ULS.SendTraceTag(7663703u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureDatabase.Lock: DatabaseName='{0}'. Cannot lock SQL Azure database. Skipping", base.Name);
	}

	protected override void UnlockInternal()
	{
		ULS.SendTraceTag(7663704u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureDatabase.Unlock: DatabaseName='{0}'. Cannot lock SQL Azure database. Skipping", base.Name);
	}

	protected override void SetReadWriteInternal(DatabaseReadWriteState state)
	{
		SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(base.Server.Connection);
		SqlString script = SqlString.Format(SetReadWriteScript, SqlString.Identifier(base.Name), SqlDatabase.GetSqlReadWriteState(state));
		sqlScriptBatcher.ExecuteScript(script);
	}

	protected override void UpdateCapacityInternal(int capacityGB)
	{
		using SecureSqlCommand secureSqlCommand = base.Server.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} MODIFY (MAXSIZE = {1} GB);", SqlString.Identifier(base.Name), SqlString.ValueAsConstant(capacityGB));
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	protected override void UpdateCollationInternal(string collation)
	{
		ULS.SendTraceTag(7889882u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "SqlAzureDatabase.UpdateCollation: DatabaseName='{0}'. Updating Database collation is not supported for Sql Azure Server.", base.Name);
		throw new DatabaseProviderException(DatabaseProviderError.NotSupported);
	}

	protected override decimal GetSizeMBInternal()
	{
		decimal result = -1m;
		SqlString empty = SqlString.Empty;
		if (SqlUtil.TryExecuteScalar<decimal>(commandText: (!DataHost.IsSterlingServer(base.Server.Name)) ? SqlString.Format("SELECT TOP(1) storage_in_megabytes AS CurrentSizeMB FROM sys.resource_usage WHERE database_name = {0} ORDER BY time DESC", SqlString.Value(base.Name)) : SqlString.Format("SELECT TOP(1) CAST(storage_in_megabytes AS decimal) AS CurrentSizeMB FROM sys.resource_stats WHERE database_name = {0} ORDER BY end_time DESC", SqlString.Value(base.Name)), connection: base.Server.Connection, result: out var result2))
		{
			result = result2;
		}
		return result;
	}

	protected override decimal GetCapacityMBInternal()
	{
		long num = -1L;
		SqlString commandText = SqlString.Format("SELECT DATABASEPROPERTYEX({0}, 'MaxSizeInBytes') AS CapacityBytes", SqlString.Value(base.Name));
		if (SqlUtil.TryExecuteScalar<long>(base.Connection, commandText, out var result))
		{
			num = result / 1024 / 1024;
		}
		return num;
	}

	protected override void SetEncryptionInternal(bool off)
	{
		if (DataHost.IsSterlingServer(base.Server.Name))
		{
			SqlString sqlString = SqlString.Constant("ON");
			if (off)
			{
				sqlString = SqlString.Constant("OFF");
			}
			using SecureSqlCommand secureSqlCommand = base.Server.Connection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} SET ENCRYPTION {1};", SqlString.Identifier(base.Name), sqlString);
			secureSqlCommand.ExecuteNonQueryLogged();
			return;
		}
		ULS.SendTraceTag(22397786u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureDatabase.SetEncryptionInternal: ServerName='{0}; DatabaseName='{1}'. Database Encryption is supported only for Access Web Apps on Sql Azure Sterling Server.", base.Server.Name, base.Name);
	}

	protected override void MoveToElasticPoolInternal(string elasticPoolName)
	{
		if (DataHost.IsSterlingServer(base.Server.Name))
		{
			using (SecureSqlCommand secureSqlCommand = base.Server.Connection.CreateCommand())
			{
				secureSqlCommand.CommandType = CommandType.Text;
				if (SterlingServer.SterlingDatabaseCollection.IsReservedSLO(elasticPoolName))
				{
					secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} MODIFY (SERVICE_OBJECTIVE = {1});", SqlString.Identifier(base.Name), SqlString.Value(elasticPoolName));
				}
				else
				{
					secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} MODIFY (SERVICE_OBJECTIVE = ELASTIC_POOL (name = {1}));", SqlString.Identifier(base.Name), SqlString.Identifier(elasticPoolName));
				}
				secureSqlCommand.ExecuteNonQueryLogged();
				return;
			}
		}
		ULS.SendTraceTag(22397904u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureDatabase.MoveToElasticPoolInternal: ServerName='{0}; DatabaseName='{1}'. Elastic Pool is supported only for Access Web Apps on Sql Azure Sterling Server.", base.Server.Name, base.Name);
	}
}
