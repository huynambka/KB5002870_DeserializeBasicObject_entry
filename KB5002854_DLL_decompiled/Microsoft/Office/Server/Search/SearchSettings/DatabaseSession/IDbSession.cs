using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

internal interface IDbSession
{
	string ConnectionString { get; }

	int ExecuteNonQuery(SqlCommand command);

	IDataReader ExecuteReader(SqlCommand command);

	IDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior);

	void ExecuteScript(string path);

	void ExecuteScript(string path, int commandTimeout);

	void ExecuteScript(TextReader textReader, int commandTimeout);

	Guid GetNewGuid();

	bool HasTable(string tableName);

	bool HasStoredProcedure(string procedureName);
}
