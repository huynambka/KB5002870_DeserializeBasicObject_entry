using System;
using System.Collections.Generic;
using System.Data.Common;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000831 RID: 2097
	internal interface ISPDatabaseCopyDBHelper
	{
		// Token: 0x06005640 RID: 22080
		IEnumerable<Tuple<string, string, int>> GetTablesBySizeDescending();

		// Token: 0x06005641 RID: 22081
		IEnumerable<Tuple<string, string, int>> GetTablesByDependenciesAscending();

		// Token: 0x06005642 RID: 22082
		IEnumerable<int> GetTablesForSequentialCopy();

		// Token: 0x06005643 RID: 22083
		IEnumerable<Tuple<int, string, int>> GetColumns();

		// Token: 0x06005644 RID: 22084
		IEnumerable<Tuple<string, string, string, string>> GetDatabaseObjects();

		// Token: 0x06005645 RID: 22085
		IEnumerable<Tuple<string, string, string, string, string>> GetDatabasePermissions();

		// Token: 0x06005646 RID: 22086
		void DisableIndexes();

		// Token: 0x06005647 RID: 22087
		void EnableIndexes();

		// Token: 0x06005648 RID: 22088
		void DisableForeignKeyConstraints();

		// Token: 0x06005649 RID: 22089
		void EnableForeignKeyConstraints();

		// Token: 0x0600564A RID: 22090
		void CleanTables();

		// Token: 0x0600564B RID: 22091
		DbDataReader ReadTable(IEnumerable<string> columns, string tableName);

		// Token: 0x1700180C RID: 6156
		// (get) Token: 0x0600564C RID: 22092
		string ConnectionString { get; }

		// Token: 0x0600564D RID: 22093
		void WriteTable(string sourceTableName, DbDataReader sourceTableReader, IEnumerable<string> columnNames, string targetConnectionString);

		// Token: 0x0600564E RID: 22094
		int Checksum(IEnumerable<string> columns, string tableName);

		// Token: 0x0600564F RID: 22095
		DbDataReader ChecksumResults();
	}
}
