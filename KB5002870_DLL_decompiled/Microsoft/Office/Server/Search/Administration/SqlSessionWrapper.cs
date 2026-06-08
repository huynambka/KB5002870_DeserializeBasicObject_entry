using System;
using System.Collections.Concurrent;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration;

internal class SqlSessionWrapper : IDbSession
{
	private const int InfiniteCommandTimeout = 0;

	private const bool BindReqGuid = true;

	private static ConcurrentDictionary<string, bool> databaseConnectionStringSQLAzureMap = new ConcurrentDictionary<string, bool>();

	private static readonly Guid CacheIsSqlAzurePropertyKillSwitch = new Guid("D754B58F-4FE5-4CBE-9317-C3DC58A3E38D");

	private readonly SqlSession session;

	private string connString = string.Empty;

	public string ConnectionString => session.ConnectionString;

	public SqlSessionWrapper(string connectionString)
	{
		if (!SPKillSwitch.IsActivated(CacheIsSqlAzurePropertyKillSwitch, "03/01/2019", "CacheIsSqlAzurePropertyKillSwitch"))
		{
			if (string.IsNullOrEmpty(connectionString))
			{
				throw new ArgumentException("Null or empty connection string");
			}
			connString = connectionString;
			if (databaseConnectionStringSQLAzureMap.TryGetValue(connString, out var value))
			{
				session = new SqlSession(connString, SqlSessionIdentity.Process, 0, bindReqGuid: true, value);
				return;
			}
			session = new SqlSession(connString, SqlSessionIdentity.Process, 0, bindReqGuid: true);
			databaseConnectionStringSQLAzureMap.TryAdd(connString, session.IsSqlAzure);
		}
		else
		{
			session = new SqlSession(connectionString);
		}
	}

	public SqlSessionWrapper(SqlSession session)
	{
		this.session = session;
	}

	public int ExecuteNonQuery(SqlCommand command)
	{
		return session.ExecuteNonQuery(command);
	}

	public IDataReader ExecuteReader(SqlCommand command)
	{
		return session.ExecuteReader(command);
	}

	public IDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior)
	{
		return session.ExecuteReader(command, behavior);
	}

	public void ExecuteScript(string path)
	{
		session.ExecuteScript(path);
	}

	public void ExecuteScript(string path, int commandTimeout)
	{
		session.ExecuteScript(path, commandTimeout);
	}

	public void ExecuteScript(TextReader textReader, int commandTimeout)
	{
		session.ExecuteScript(textReader, commandTimeout);
	}

	public Guid GetNewGuid()
	{
		using SqlCommand command = new SqlCommand("DECLARE @id uniqueidentifier SET @id = NEWID() Select @id");
		using IDataReader dataReader = ExecuteReader(command);
		dataReader.Read();
		return dataReader.GetGuid(0);
	}

	public bool HasTable(string tableName)
	{
		using (SqlCommand sqlCommand = new SqlCommand("SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName"))
		{
			sqlCommand.Parameters.Add("@TableName", SqlDbType.NVarChar).Value = tableName;
			using IDataReader dataReader = ExecuteReader(sqlCommand);
			if (dataReader.Read())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasStoredProcedure(string procedureName)
	{
		using (SqlCommand sqlCommand = new SqlCommand("SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = @ProcedureName"))
		{
			sqlCommand.Parameters.Add("@ProcedureName", SqlDbType.NVarChar).Value = procedureName;
			using IDataReader dataReader = ExecuteReader(sqlCommand);
			if (dataReader.Read())
			{
				return true;
			}
		}
		return false;
	}
}
