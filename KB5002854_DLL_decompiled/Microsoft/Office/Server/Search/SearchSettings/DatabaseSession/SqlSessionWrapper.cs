using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

internal class SqlSessionWrapper : IDbSession
{
	private const string SqlCommandStringGetNewGuid = "DECLARE @id uniqueidentifier SET @id = NEWID() Select @id";

	private const string SqlCommandStringHasTable = "SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @TableName";

	private const string SqlCommandStringHasStroredProcedure = "SELECT * FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_NAME = @ProcedureName";

	private readonly SqlSession session;

	public string ConnectionString => session.ConnectionString;

	public SqlSessionWrapper(string connectionString)
	{
		session = new SqlSession(connectionString);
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
