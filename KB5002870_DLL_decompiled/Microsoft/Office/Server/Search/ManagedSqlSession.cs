using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search;

[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
[Guid("0FF1CE16-003A-0000-0000-000000000000")]
[ProgId("OSearch16.ManagedSqlSession")]
internal class ManagedSqlSession : IManagedSqlSession
{
	private const string ReturnParameterName = "@RETURN_VALUE";

	private const bool DefaultAllowCommit = true;

	private const string DefaultTransactionName = "MgdSqlSessionTran";

	private const IsolationLevel DefaultIsoLevel = IsolationLevel.ReadUncommitted;

	private const double LongRunningQueryDurationInMillis = 20000.0;

	private const int InfiniteCommandTimeout = 0;

	private const bool BindReqGuid = true;

	private static Dictionary<string, bool> IsConnectionSQLAzureMap = new Dictionary<string, bool>();

	private bool isTransaction;

	private string connString = string.Empty;

	private SqlSession sqlSession;

	private SqlCommand sqlCmd;

	private SqlDataReader reader;

	private DataTable bulkInsertTable;

	private IList<SqlBulkCopyColumnMapping> bulkInsertColumnMappings;

	private int[] bulkInsertColumnSizes;

	private bool keepIdentityOnInsert = true;

	private bool disposed;

	public ManagedSqlSession()
	{
		SqlQueryData.MonitorableDuration = 20000.0;
	}

	public void CreateSession(string connString)
	{
		if (sqlSession != null)
		{
			throw new InvalidOperationException("Session already initialized");
		}
		if (string.IsNullOrEmpty(connString))
		{
			throw new ArgumentException("Null or empty connection string");
		}
		isTransaction = false;
		this.connString = connString;
		if (IsConnectionSQLAzureMap.ContainsKey(this.connString))
		{
			bool value = IsConnectionSQLAzureMap[this.connString];
			sqlSession = new SqlSession(this.connString, SqlSessionIdentity.Process, 0, bindReqGuid: true, value);
		}
		else
		{
			sqlSession = new SqlSession(this.connString, SqlSessionIdentity.Process, 0, bindReqGuid: true);
			bool isSqlAzure = sqlSession.IsSqlAzure;
			IsConnectionSQLAzureMap.Add(this.connString, isSqlAzure);
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.connString);
		sqlSession.ConnectionTimeout = sqlConnectionStringBuilder.ConnectTimeout;
		ThrowIfNotSessionInit();
	}

	public void CreateTransactionalSession(string connString)
	{
		if (sqlSession != null)
		{
			throw new InvalidOperationException("Session already initialized");
		}
		if (string.IsNullOrEmpty(connString))
		{
			throw new ArgumentException("Null or empty connection string");
		}
		isTransaction = true;
		this.connString = connString;
		sqlSession = TransactionalSqlSession.GetSession(this.connString, allowCommit: true, "MgdSqlSessionTran", IsolationLevel.ReadUncommitted);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.connString);
		sqlSession.ConnectionTimeout = sqlConnectionStringBuilder.ConnectTimeout;
		ThrowIfNotSessionInit();
	}

	public void InitCommand(string cmdText, bool isStoredProcedure)
	{
		ThrowIfNotSessionInit();
		if (string.IsNullOrEmpty(cmdText))
		{
			throw new ArgumentException("Null or empty command text");
		}
		sqlCmd = new SqlCommand(cmdText);
		sqlCmd.CommandTimeout = 0;
		if (isStoredProcedure)
		{
			sqlCmd.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			sqlParameter.Value = 0;
			sqlCmd.Parameters.Add(sqlParameter);
		}
		else
		{
			sqlCmd.CommandType = CommandType.Text;
		}
		ThrowIfNotCommandInit();
	}

	public void InitBulkInsert(string tableName, bool keepIdentityOnInsert)
	{
		ThrowIfNotSessionInit();
		if (string.IsNullOrEmpty(tableName))
		{
			throw new ArgumentException($"Null or empty connection string");
		}
		string cmdText = "\r\nDECLARE @Command NVARCHAR(MAX);\r\nSET @Command = 'SELECT TOP 1 * FROM ' + QUOTENAME(@tableName)\r\nEXEC sp_executesql @Command\r\n";
		SqlSession sqlSession = new SqlSession(connString);
		SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add("@tableName", tableName);
		try
		{
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand, CommandBehavior.SchemaOnly);
			DataTable schemaTable = sqlDataReader.GetSchemaTable();
			bulkInsertTable = new DataTable(tableName);
			int count = schemaTable.Rows.Count;
			bulkInsertColumnMappings = new List<SqlBulkCopyColumnMapping>(count);
			bulkInsertColumnSizes = new int[count];
			foreach (DataRow row in schemaTable.Rows)
			{
				int num = int.Parse(row["ColumnOrdinal"].ToString());
				DataColumn dataColumn = new DataColumn(row["BaseColumnName"].ToString(), (Type)row["DataType"]);
				dataColumn.AllowDBNull = (bool)row["AllowDBNull"];
				bulkInsertTable.Columns.Add(dataColumn);
				dataColumn.SetOrdinal(num);
				SqlBulkCopyColumnMapping item = new SqlBulkCopyColumnMapping(num, num);
				bulkInsertColumnMappings.Add(item);
				if (dataColumn.DataType == typeof(string) || dataColumn.DataType == typeof(byte[]))
				{
					bulkInsertColumnSizes[num] = (int)row["ColumnSize"];
				}
				else
				{
					bulkInsertColumnSizes[num] = -1;
				}
			}
			sqlDataReader.Close();
		}
		catch (SqlException ex)
		{
			LogErrorsFromSqlException(ex);
			throw ex;
		}
		this.keepIdentityOnInsert = keepIdentityOnInsert;
		ThrowIfNotBulkInsertInit();
	}

	public void BindParameterByName(string name, object value, int iVarType, int direction, int sizeInElements)
	{
		ThrowIfNotCommandInit();
		if (sqlCmd.Parameters.Contains(name))
		{
			sqlCmd.Parameters.Remove(sqlCmd.Parameters[name]);
		}
		SqlParameter sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = name;
		sqlParameter.Direction = (ParameterDirection)direction;
		sqlParameter.Value = value;
		if (sqlParameter.Direction == ParameterDirection.Output && sizeInElements > 0)
		{
			sqlParameter.Size = sizeInElements;
		}
		switch ((VarEnum)iVarType)
		{
		case VarEnum.VT_BOOL:
			sqlParameter.SqlDbType = SqlDbType.Bit;
			break;
		case VarEnum.VT_I4:
			sqlParameter.SqlDbType = SqlDbType.Int;
			break;
		case VarEnum.VT_I8:
			sqlParameter.SqlDbType = SqlDbType.BigInt;
			break;
		case VarEnum.VT_BSTR:
			sqlParameter.SqlDbType = SqlDbType.NVarChar;
			break;
		case (VarEnum)8208:
			sqlParameter.SqlDbType = SqlDbType.VarBinary;
			break;
		case VarEnum.VT_VARIANT:
			sqlParameter.SqlDbType = SqlDbType.Variant;
			break;
		}
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public void InsertRow(object[] rowData)
	{
		ThrowIfNotBulkInsertInit();
		ThrowIfNotValidSourceRow(rowData);
		DataRow dataRow = bulkInsertTable.NewRow();
		for (int i = 0; i < rowData.Count(); i++)
		{
			dataRow[i] = rowData[i];
		}
		bulkInsertTable.Rows.Add(dataRow);
	}

	public void ExecuteBulkInsert()
	{
		ThrowIfNotBulkInsertInit();
		try
		{
			sqlSession.ExecuteBulkCopy(bulkInsertTable, bulkInsertTable.TableName, bulkInsertColumnMappings.ToArray(), keepIdentityOnInsert);
		}
		catch (SqlException ex)
		{
			LogErrorsFromSqlException(ex);
			CloseBulkInsertTable();
			throw ex;
		}
	}

	public void ExecuteNonQuery()
	{
		ThrowIfNotCommandInit();
		try
		{
			sqlSession.ExecuteNonQuery(sqlCmd);
		}
		catch (SqlException ex)
		{
			LogErrorsFromSqlException(ex);
			CloseCommand();
			throw ex;
		}
	}

	public void ExecuteReader()
	{
		ThrowIfNotCommandInit();
		try
		{
			reader = sqlSession.ExecuteReader(sqlCmd, CommandBehavior.Default);
		}
		catch (SqlException ex)
		{
			LogErrorsFromSqlException(ex);
			CloseReader();
			throw ex;
		}
		ThrowIfNotReaderAvailable();
	}

	public object[] GetNextRow()
	{
		ThrowIfNotReaderAvailable();
		object[] array = null;
		try
		{
			if (reader.Read())
			{
				array = new object[reader.FieldCount];
				reader.GetValues(array);
			}
		}
		catch (SqlException ex)
		{
			LogErrorsFromSqlException(ex);
			throw ex;
		}
		return array;
	}

	public object GetParameterValue(string paramName)
	{
		ThrowIfNotCommandInit();
		return sqlCmd.Parameters[paramName].Value;
	}

	public object GetReturnParameterValue()
	{
		return GetParameterValue("@RETURN_VALUE");
	}

	public void CloseCommand()
	{
		CloseReader();
		if (sqlCmd != null)
		{
			sqlCmd.Dispose();
			sqlCmd = null;
		}
	}

	public void CloseReader()
	{
		if (reader != null)
		{
			reader.Close();
			reader.Dispose();
			reader = null;
		}
	}

	public void CommitTransaction()
	{
		if (!isTransaction)
		{
			throw new InvalidOperationException("Session not transactional");
		}
		CloseCommand();
		CloseBulkInsertTable();
		TransactionalSqlSession transactionalSqlSession = (TransactionalSqlSession)sqlSession;
		try
		{
			transactionalSqlSession.Commit();
		}
		catch (SqlException ex)
		{
			LogErrorsFromSqlException(ex);
			throw ex;
		}
		transactionalSqlSession.Dispose();
		transactionalSqlSession = null;
		sqlSession = null;
	}

	public void RollbackTransaction()
	{
		if (!isTransaction)
		{
			throw new InvalidOperationException("Session not transactional");
		}
		CloseCommand();
		CloseBulkInsertTable();
		TransactionalSqlSession transactionalSqlSession = (TransactionalSqlSession)sqlSession;
		try
		{
			transactionalSqlSession.Rollback();
		}
		catch (InvalidOperationException ex)
		{
			string output = $"ManagedSqlSession.RollbackTransaction: Rollback fails with exception {ex.ToString()}, message '{ex.Message}', stack trace '{ex.StackTrace}'";
			ULS.SendTraceTag(83553u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, output);
		}
		catch (SqlException ex2)
		{
			string output2 = $"ManagedSqlSession.RollbackTransaction: Rollback fails with exception {ex2.ToString()}, message '{ex2.Message}', stack trace '{ex2.StackTrace}'";
			ULS.SendTraceTag(83554u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, output2);
			LogErrorsFromSqlException(ex2);
		}
		finally
		{
			transactionalSqlSession.Dispose();
			transactionalSqlSession = null;
			sqlSession = null;
		}
	}

	public void Dispose()
	{
		if (!disposed)
		{
			CloseCommand();
			CloseBulkInsertTable();
			if (sqlSession != null && isTransaction)
			{
				RollbackTransaction();
			}
		}
		disposed = true;
	}

	protected void ThrowIfNotValidSourceRow(object[] rowData)
	{
		if (rowData == null)
		{
			string message = $"Row data is null";
			throw new ArgumentException(message);
		}
		if (rowData.Count() != bulkInsertTable.Columns.Count)
		{
			string message2 = $"Column counts do not match: Expected {bulkInsertTable.Columns.Count}, Actual {rowData.Count()}";
			throw new ArgumentException(message2);
		}
		for (int i = 0; i < rowData.Count(); i++)
		{
			ThrowIfNotValidSourceColumn(rowData[i], i);
		}
	}

	protected void ThrowIfNotValidSourceColumn(object sourceColumn, int ordinal)
	{
		DataColumn dataColumn = bulkInsertTable.Columns[ordinal];
		if (sourceColumn == DBNull.Value)
		{
			if (!dataColumn.AllowDBNull)
			{
				string message = $"Column {dataColumn.ColumnName} cannot be null.";
				throw new ArgumentException(message);
			}
			return;
		}
		if (sourceColumn.GetType() != dataColumn.DataType)
		{
			if (dataColumn.DataType == typeof(Guid) && sourceColumn.GetType() == typeof(string))
			{
				try
				{
					Guid.Parse(sourceColumn as string);
					return;
				}
				catch (FormatException innerException)
				{
					string message2 = $"Column {dataColumn.ColumnName} expects a guid, but received value {sourceColumn as string} that could not be parsed to a Guid.";
					throw new ArgumentException(message2, innerException);
				}
			}
			string message3 = $"Column {dataColumn.ColumnName} expects type {dataColumn.DataType.ToString()}, but received a value of type {sourceColumn.GetType().ToString()}.";
			throw new ArgumentException(message3);
		}
		if (sourceColumn.GetType() == typeof(string))
		{
			string text = sourceColumn as string;
			if (text.Length > bulkInsertColumnSizes[ordinal])
			{
				string message4 = $"Column {dataColumn.ColumnName} max length {bulkInsertColumnSizes[ordinal]}, but received a value of length {text.Length}.";
				throw new ArgumentException(message4);
			}
		}
		else if (sourceColumn.GetType() == typeof(byte[]))
		{
			byte[] array = sourceColumn as byte[];
			if (array.Length > bulkInsertColumnSizes[ordinal])
			{
				string message5 = $"Column {dataColumn.ColumnName} max length {bulkInsertColumnSizes[ordinal]}, but received a value of length {array.Length}.";
				throw new ArgumentException(message5);
			}
		}
	}

	protected void CloseBulkInsertTable()
	{
		if (bulkInsertTable != null)
		{
			bulkInsertTable.Dispose();
			bulkInsertTable = null;
		}
		if (bulkInsertColumnMappings != null)
		{
			bulkInsertColumnMappings = null;
		}
	}

	protected void ThrowIfNotSessionInit()
	{
		if (sqlSession == null)
		{
			throw new InvalidOperationException("SqlSession is not initialized");
		}
		if (reader != null)
		{
			throw new InvalidOperationException("Session has already executed a command and has an open reader");
		}
		if (sqlCmd != null)
		{
			throw new InvalidOperationException("Session has already been initialized to execute a command");
		}
		if (bulkInsertTable != null || bulkInsertColumnMappings != null)
		{
			throw new InvalidOperationException("Session has already been initalized to execute a bulk insert");
		}
	}

	protected void ThrowIfNotCommandInit()
	{
		if (bulkInsertTable != null || bulkInsertColumnMappings != null)
		{
			throw new InvalidOperationException("Session has already been initalized to execute a bulk insert");
		}
		if (sqlCmd == null)
		{
			throw new InvalidOperationException("Command not initialized");
		}
		if (reader != null)
		{
			throw new InvalidOperationException("Reader is open");
		}
	}

	protected void ThrowIfNotBulkInsertInit()
	{
		if (sqlCmd != null)
		{
			throw new InvalidOperationException("Session has already been initialized to execute a command");
		}
		if (bulkInsertTable == null || bulkInsertColumnMappings == null)
		{
			throw new InvalidOperationException("Bulk insert not initialized");
		}
	}

	protected void ThrowIfNotReaderAvailable()
	{
		if (reader == null)
		{
			throw new InvalidOperationException("Reader is null");
		}
		if (reader.IsClosed)
		{
			throw new InvalidOperationException("Reader is closed");
		}
	}

	protected void LogErrorsFromSqlException(SqlException sqlEx)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = string.Empty;
		if (sqlCmd != null && !string.IsNullOrEmpty(sqlCmd.CommandText))
		{
			text = sqlCmd.CommandText;
		}
		stringBuilder.Append($"ManagedSqlSession caught a SqlException executing the following command: '{text}'. Connection string was: '{SqlSession.GetConnectionStringForLogging(connString)}'  Original exception message: '{sqlEx.Message}'  Stack trace '{sqlEx.StackTrace}' SQL Errors: ");
		int num = 0;
		foreach (SqlError error in sqlEx.Errors)
		{
			num++;
			string text2 = $" Error ordinal: {num} Message: {error.Message}, Class: {error.Class}, Number: {error.Number}, State: {error.State} ";
			stringBuilder.Append(text2);
			if (ShouldWriteSqlErrorToEventLog(error))
			{
				int num2 = 0;
				string text3 = string.Empty;
				if (!string.IsNullOrEmpty(error.Source))
				{
					text3 = sqlEx.Source;
				}
				string text4 = string.Empty;
				if (!string.IsNullOrEmpty(sqlEx.StackTrace))
				{
					text4 = sqlEx.StackTrace;
				}
				ULS.SendMappedEventTag(1083553u, ULSEvent.eventSearchDatabaseError, text3, error.Number.ToString(), num2.ToString(), text2, text4);
			}
		}
		ULS.SendTraceTag(656545u, ULSCat.msoulscat_SEARCH_GatherPI, ULSTraceLevel.High, stringBuilder.ToString());
	}

	private static bool ShouldWriteSqlErrorToEventLog(SqlError sqlError)
	{
		bool result = false;
		if (sqlError.Number != 1205 && sqlError.Number != 2801 && sqlError.Number != 2812 && sqlError.Number != 3604)
		{
			result = true;
		}
		return result;
	}
}
