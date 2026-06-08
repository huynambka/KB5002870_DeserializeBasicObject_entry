using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Microsoft.SharePoint.Administration;

internal interface ISPDatabaseCopyDBHelper
{
	string ConnectionString { get; }

	IEnumerable<Tuple<string, string, int>> GetTablesBySizeDescending();

	IEnumerable<Tuple<string, string, int>> GetTablesByDependenciesAscending();

	IEnumerable<int> GetTablesForSequentialCopy();

	IEnumerable<Tuple<int, string, int>> GetColumns();

	IEnumerable<Tuple<string, string, string, string>> GetDatabaseObjects();

	IEnumerable<Tuple<string, string, string, string, string>> GetDatabasePermissions();

	void DisableIndexes();

	void EnableIndexes();

	void DisableForeignKeyConstraints();

	void EnableForeignKeyConstraints();

	void CleanTables();

	DbDataReader ReadTable(IEnumerable<string> columns, string tableName);

	void WriteTable(string sourceTableName, DbDataReader sourceTableReader, IEnumerable<string> columnNames, string targetConnectionString);

	int Checksum(IEnumerable<string> columns, string tableName);

	DbDataReader ChecksumResults();
}
