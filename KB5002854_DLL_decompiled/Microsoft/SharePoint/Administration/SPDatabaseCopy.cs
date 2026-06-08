using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPDatabaseCopy
{
	private class DBHelper : ISPDatabaseCopyDBHelper
	{
		private SqlSession m_sqlSession;

		public string ConnectionString => m_sqlSession.ConnectionString;

		public DBHelper(SqlSession sqlSession)
		{
			m_sqlSession = sqlSession;
		}

		public IEnumerable<Tuple<string, string, int>> GetTablesBySizeDescending()
		{
			using SqlCommand tableListCommand = new SqlCommand();
			tableListCommand.CommandText = "\r\nselect\r\n    s.name as [Schema],\r\n    t.name as [Table],\r\n    t.object_id as [Object],\r\n    SUM(ps.reserved_page_count) as [rpc]\r\nfrom sys.tables t\r\n    inner join sys. dm_db_partition_stats ps on ps.object_id = t.object_id\r\n    inner join sys.schemas s on t.schema_id = s.schema_id\r\ngroup by t.object_id, t.name, s.name\r\norder by rpc desc;\r\n";
			tableListCommand.CommandType = CommandType.Text;
			tableListCommand.CommandTimeout = 60;
			using SqlDataReader tableListReader = m_sqlSession.ExecuteReader(tableListCommand, CommandBehavior.SequentialAccess);
			while (tableListReader.Read())
			{
				string schemaName = tableListReader.GetString(0);
				string tableName = tableListReader.GetString(1);
				int tableId = tableListReader.GetInt32(2);
				yield return Tuple.Create(schemaName, tableName, tableId);
			}
		}

		public IEnumerable<Tuple<string, string, int>> GetTablesByDependenciesAscending()
		{
			using SqlCommand tableListCommand = new SqlCommand();
			tableListCommand.CommandText = "\r\nwith Dependents([Source], [Dependent], [Depth])\r\nas\r\n(\r\n  select FK.referenced_object_id as [Source],\r\n         FK.parent_object_id as [Dependent],\r\n         0 as [Depth]\r\n  from sys.foreign_keys as FK\r\n  where FK.referenced_object_id  <> FK.parent_object_id \r\n  union all\r\n  select D.[Source] as [Source],\r\n         FK.parent_object_id as [Dependent],\r\n         D.[Depth] + 1 as [Depth]\r\n  from Dependents as D\r\n       inner join sys.foreign_keys as FK on FK.referenced_object_id = D.[Dependent]\r\n  where D.[Source] <> FK.parent_object_id and\r\n        FK.referenced_object_id  <> FK.parent_object_id and\r\n        D.[Depth] < 5\r\n),\r\nDistinctDependents([Source], [Dependent])\r\nas\r\n(\r\n    select distinct D.[Source], D.[Dependent]\r\n    from Dependents as D\r\n),\r\nDependentCount([Source], [DependentsCount])\r\nas\r\n(\r\n  select D.[Source] as [Source],\r\n         count(*) as [DependentsCount]\r\n  from DistinctDependents as D\r\n  group by D.[Source]\r\n)\r\nselect S.name as [Schema],\r\n       T.name as [Table],\r\n       T.object_id as [Object],\r\n       coalesce(DC.[DependentsCount], 0) AS [DependentsCount]\r\nfrom sys.schemas as S\r\n     inner join sys.tables as T on T.schema_id = S.schema_id\r\n     left outer join DependentCount as DC on DC.[Source] = T.object_id\r\norder by [DependentsCount], [Schema], [Table]\r\n";
			tableListCommand.CommandType = CommandType.Text;
			tableListCommand.CommandTimeout = 60;
			using SqlDataReader tableListReader = m_sqlSession.ExecuteReader(tableListCommand, CommandBehavior.SequentialAccess);
			while (tableListReader.Read())
			{
				string tableSchema = tableListReader.GetString(0);
				string tableName = tableListReader.GetString(1);
				int tableId = tableListReader.GetInt32(2);
				yield return new Tuple<string, string, int>(tableSchema, tableName, tableId);
			}
		}

		public IEnumerable<int> GetTablesForSequentialCopy()
		{
			using SqlCommand tableListCommand = new SqlCommand();
			tableListCommand.CommandText = "\r\nselect \r\n    distinct(t.object_id) as referenced_table_objectid\r\nfrom sys.indexes i \r\n    inner join sys.views v on v.object_id = i.object_id\r\n    inner join sys.sql_expression_dependencies d on d.referencing_id = v.object_id\r\n    inner join sys.tables t on t.object_id = d.referenced_id\r\nwhere i.type = 1 and d.referenced_minor_id = 0\r\n";
			tableListCommand.CommandType = CommandType.Text;
			tableListCommand.CommandTimeout = 60;
			using SqlDataReader tableListReader = m_sqlSession.ExecuteReader(tableListCommand, CommandBehavior.SequentialAccess);
			while (tableListReader.Read())
			{
				yield return tableListReader.GetInt32(0);
			}
		}

		public IEnumerable<Tuple<int, string, int>> GetColumns()
		{
			using SqlCommand columnListCommand = new SqlCommand();
			columnListCommand.CommandText = "\r\ndeclare @timestamp_user_type_id int;\r\nselect @timestamp_user_type_id = user_type_id from sys.types where name = 'timestamp';\r\n\r\nwith ColumnSetTables ([TableId])\r\nas\r\n(\r\n  select T.object_id as [TableId]\r\n  from sys.tables as T\r\n  where exists (select *\r\n                from sys.columns as C\r\n                where C.object_id = T.object_id and\r\n                      C.is_column_set = 1)\r\n),\r\nNonColumnSetTables ([TableId])\r\nas\r\n(\r\n  select T.object_id as [TableId]\r\n  from sys.tables as T\r\n  except\r\n  select CST.[TableId]\r\n  from ColumnSetTables as CST\r\n)\r\nselect C.object_id as [TableId],\r\n       C.name as [Column],\r\n       C.column_id as [ColumnId]\r\nfrom ColumnSetTables as CST\r\n     inner join sys.columns as C on C.object_id = CST.[TableId]\r\nwhere C.is_sparse = 0 and\r\n      C.is_computed = 0 and\r\n      C.user_type_id != @timestamp_user_type_id\r\nunion all\r\nselect C.object_id as [TableId],\r\n       C.name as [Column],\r\n       C.column_id as [ColumnId]\r\nfrom NonColumnSetTables as NCST\r\n     inner join sys.columns as C on C.object_id = NCST.[TableId]\r\nwhere C.is_column_set = 0 and\r\n      C.is_computed = 0 and\r\n      C.user_type_id != @timestamp_user_type_id\r\norder by [TableId], [ColumnId]\r\n";
			columnListCommand.CommandType = CommandType.Text;
			columnListCommand.CommandTimeout = 60;
			using SqlDataReader columnListReader = m_sqlSession.ExecuteReader(columnListCommand, CommandBehavior.SequentialAccess);
			while (columnListReader.Read())
			{
				int tableId = columnListReader.GetInt32(0);
				string columnName = columnListReader.GetString(1);
				int columnId = columnListReader.GetInt32(2);
				yield return new Tuple<int, string, int>(tableId, columnName, columnId);
			}
		}

		public IEnumerable<Tuple<string, string, string, string>> GetDatabaseObjects()
		{
			using SqlCommand databaseObjectsListCommand = new SqlCommand();
			databaseObjectsListCommand.CommandText = "\r\nselect\r\n    schema_name(o.schema_id) as schemaname,\r\n    object_name(o.object_id) as objectname,\r\n    o.type_desc as type_desc,\r\n    sm.definition as definition\r\nfrom sys.sql_modules sm\r\n    inner join sys.objects o on o.object_id = sm.object_id\r\nwhere not (schema_name(o.schema_id) = 'dbo' and object_name(o.object_id) in ('syscolumns', 'sysindexes', 'sysobjects', 'systypes')) and\r\n    o.is_ms_shipped = 0;\r\n";
			databaseObjectsListCommand.CommandType = CommandType.Text;
			databaseObjectsListCommand.CommandTimeout = 60;
			using SqlDataReader databaseObjectsListReader = m_sqlSession.ExecuteReader(databaseObjectsListCommand, CommandBehavior.SequentialAccess);
			while (databaseObjectsListReader.Read())
			{
				string schemaName = databaseObjectsListReader.GetString(0);
				string objectName = databaseObjectsListReader.GetString(1);
				string typeDescription = databaseObjectsListReader.GetString(2);
				string definition = databaseObjectsListReader.GetString(3);
				yield return Tuple.Create(schemaName, objectName, typeDescription, definition);
			}
		}

		public IEnumerable<Tuple<string, string, string, string, string>> GetDatabasePermissions()
		{
			using SqlCommand databasePermissionsCommand = new SqlCommand();
			databasePermissionsCommand.CommandText = "\r\nselect\r\n    schema_name(o.schema_id) as object_schemaname,\r\n    object_name(o.object_id) as object_name,\r\n    dp.name as principal_name,\r\n    p.permission_name as permission_name,\r\n    p.state_desc as state_desc\r\nfrom sys.database_permissions p \r\ninner join sys.objects o on o.object_id = p.major_id\r\ninner join sys.database_principals dp on dp.principal_id = p.grantee_principal_id\r\nwhere o.is_ms_shipped = 0;\r\n";
			databasePermissionsCommand.CommandType = CommandType.Text;
			databasePermissionsCommand.CommandTimeout = 60;
			using SqlDataReader databasePermissionsReader = m_sqlSession.ExecuteReader(databasePermissionsCommand, CommandBehavior.SequentialAccess);
			while (databasePermissionsReader.Read())
			{
				string schemaName = databasePermissionsReader.GetString(0);
				string objectName = databasePermissionsReader.GetString(1);
				string permissionName = databasePermissionsReader.GetString(2);
				string state = databasePermissionsReader.GetString(3);
				string principalName = databasePermissionsReader.GetString(4);
				yield return Tuple.Create(schemaName, objectName, permissionName, state, principalName);
			}
		}

		public void DisableIndexes()
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "\r\nset nocount on;\r\n\r\ndeclare indexCursor cursor local fast_forward for\r\n  select S.name as [Schema],\r\n         T.name as [Table],\r\n         I.name as [Index],\r\n         I.is_disabled as [IsDisabled]\r\n  from sys.schemas as S\r\n       inner join sys.tables as T on T.schema_id = S.schema_id\r\n       inner join sys.indexes as I on I.object_id = T.object_id\r\n  where I.type not in (0, 1) -- Heaps and clustered indexes.\r\n  order by [Schema], [Table], [Index];\r\n\r\nopen indexCursor;\r\n\r\ndeclare @schema sysname;\r\ndeclare @table sysname;\r\ndeclare @index sysname;\r\ndeclare @isDisabled bit;\r\n\r\nfetch indexCursor\r\n  into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\n\r\nwhile @@fetch_status = 0\r\nbegin\r\n  declare @errorMessage nvarchar(max);\r\n  declare @script nvarchar(max) = N'alter index ' +\r\n                                  quotename(@index) +\r\n                                  N' on ' +\r\n                                  quotename(@schema) +\r\n                                  N'.' +\r\n                                  quotename(@table) +\r\n                                  N' disable';\r\n\r\n  execute(@script);\r\n\r\n  fetch indexCursor\r\n    into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\nend;\r\n\r\nclose indexCursor;\r\ndeallocate indexCursor;\r\n";
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 300;
			m_sqlSession.ExecuteNonQuery(sqlCommand);
		}

		public void EnableIndexes()
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "\r\nset nocount on;\r\n\r\ndeclare indexCursor cursor local fast_forward for\r\n  select S.name as [Schema],\r\n         T.name as [Table],\r\n         I.name as [Index],\r\n         I.is_disabled as [IsDisabled]\r\n  from sys.schemas as S\r\n       inner join sys.tables as T on T.schema_id = S.schema_id\r\n       inner join sys.indexes as I on I.object_id = T.object_id\r\n  where I.type not in (0, 1) -- Heaps and clustered indexes.\r\n  order by [Schema], [Table], [Index];\r\n\r\nopen indexCursor;\r\n\r\ndeclare @schema sysname;\r\ndeclare @table sysname;\r\ndeclare @index sysname;\r\ndeclare @isDisabled bit;\r\n\r\nfetch indexCursor\r\n  into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\n\r\nwhile @@fetch_status = 0\r\nbegin\r\n  declare @errorMessage nvarchar(max);\r\n  declare @script nvarchar(max) = N'alter index ' +\r\n                                  quotename(@index) +\r\n                                  N' on ' +\r\n                                  quotename(@schema) +\r\n                                  N'.' +\r\n                                  quotename(@table) +\r\n                                  N' rebuild with (online = off)';\r\n\r\n  execute(@script);\r\n\r\n  fetch indexCursor\r\n    into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\nend;\r\n\r\nclose indexCursor;\r\ndeallocate indexCursor;\r\n";
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 0;
			m_sqlSession.ExecuteNonQuery(sqlCommand);
		}

		public void CleanTables()
		{
			using (new SPMonitoredScope("cleaning tables"))
			{
				using SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandText = "\r\nset nocount on;\r\n\r\ndeclare dcursor cursor local fast_forward for\r\n    with Dependents([Source], [Dependent], [Depth])\r\n    as\r\n    (\r\n      select FK.referenced_object_id as [Source],\r\n             FK.parent_object_id as [Dependent],\r\n             0 as [Depth]\r\n      from sys.foreign_keys as FK\r\n      where FK.referenced_object_id  <> FK.parent_object_id \r\n      union all\r\n      select D.[Source] as [Source],\r\n             FK.parent_object_id as [Dependent],\r\n             D.[Depth] + 1 as [Depth]\r\n      from Dependents as D\r\n           inner join sys.foreign_keys as FK on FK.referenced_object_id = D.[Dependent]\r\n      where D.[Source] <> FK.parent_object_id and\r\n            FK.referenced_object_id  <> FK.parent_object_id and\r\n            D.[Depth] < 5\r\n    ),\r\n    DistinctDependents([Source], [Dependent])\r\n    as\r\n    (\r\n        select distinct D.[Source], D.[Dependent]\r\n        from Dependents as D\r\n    ),\r\n    DependentCount([Source], [DependentsCount])\r\n    as\r\n    (\r\n      select D.[Source] as [Source],\r\n             count(*) as [DependentsCount]\r\n      from DistinctDependents as D\r\n      group by D.[Source]\r\n    )\r\n    select S.name as [Schema],\r\n           T.name as [Table],\r\n           T.object_id as [Object],\r\n           coalesce(DC.[DependentsCount], 0) AS [DependentsCount]\r\n    from sys.schemas as S\r\n         inner join sys.tables as T on T.schema_id = S.schema_id\r\n         left outer join DependentCount as DC on DC.[Source] = T.object_id\r\n    order by [DependentsCount], [Schema], [Table];\r\n\r\nopen dcursor;\r\n\r\ndeclare @schema sysname;\r\ndeclare @table sysname;\r\ndeclare @objectid int;\r\ndeclare @dependentcount int;\r\n\r\nfetch dcursor into\r\n    @schema,\r\n    @table,\r\n    @objectid,\r\n    @dependentcount;\r\n    \r\nwhile @@FETCH_STATUS = 0\r\nbegin\r\n    declare @quotedTableName nvarchar(max) = quotename(@schema) + N'.' + quotename(@table);\r\n    declare @script nvarchar(max) = N'\r\n    begin try\r\n        truncate table ' + @quotedTableName + N';\r\n    end try\r\n    begin catch\r\n        while exists (select * from ' + @quotedTableName + N')\r\n        begin\r\n            delete top(10000) from ' + @quotedTableName + N' with (tablockx);\r\n        end;\r\n    end catch;'\r\n    \r\n    if (@quotedTableName != '[dbo].[Versions]')\r\n    begin\r\n        execute(@script);\r\n        print N'cleaned table ' + @quotedTableName\r\n    end\r\n    else\r\n    begin\r\n        print N'ignored table ' + @quotedTableName\r\n    end\r\n    \r\n    fetch dcursor into\r\n        @schema,\r\n        @table,\r\n        @objectid,\r\n        @dependentcount;\r\nend;\r\n\r\nclose dcursor;\r\ndeallocate dcursor;\r\n";
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandTimeout = 300;
				m_sqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		public DbDataReader ReadTable(IEnumerable<string> columns, string tableName)
		{
			string text = string.Join(", ", columns);
			if (!string.IsNullOrEmpty(text))
			{
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "select {0} from {1}", new object[2] { text, tableName });
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandTimeout = 0;
				return m_sqlSession.ExecuteReader(sqlCommand);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "no columns specified for table {0}", new object[1] { tableName });
			ULS.SendTraceTag(8180232u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, text2);
			throw new InvalidOperationException(text2);
		}

		public void WriteTable(string sourceTableName, DbDataReader sourceTableReader, IEnumerable<string> columnNames, string targetConnectionString)
		{
			using SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(targetConnectionString, SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.TableLock | SqlBulkCopyOptions.KeepNulls | SqlBulkCopyOptions.UseInternalTransaction);
			sqlBulkCopy.DestinationTableName = sourceTableName;
			sqlBulkCopy.EnableStreaming = true;
			sqlBulkCopy.BulkCopyTimeout = 0;
			sqlBulkCopy.NotifyAfter = 10000;
			sqlBulkCopy.SqlRowsCopied += delegate(object sender, SqlRowsCopiedEventArgs e)
			{
				ULS.SendTraceTag(8180233u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "copied {0} rows of table {1}", e.RowsCopied, sourceTableName);
			};
			foreach (string columnName in columnNames)
			{
				sqlBulkCopy.ColumnMappings.Add(new SqlBulkCopyColumnMapping(columnName, columnName));
			}
			sqlBulkCopy.WriteToServer((IDataReader)sourceTableReader);
		}

		public int Checksum(IEnumerable<string> columns, string tableName)
		{
			string commandText = string.Format(CultureInfo.InvariantCulture, "\r\nselect checksum_agg(binary_checksum({0})) as checksum from {1}\r\n", new object[2]
			{
				string.Join(",", columns),
				tableName
			});
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = commandText;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 0;
			return Convert.ToInt32(m_sqlSession.ExecuteScalar(sqlCommand), CultureInfo.InvariantCulture);
		}

		public DbDataReader ChecksumResults()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "\r\ndeclare @timestamp_user_type_id int;\r\nselect @timestamp_user_type_id = user_type_id from sys.types where name = 'timestamp';\r\n\r\ndeclare tableCursor cursor local fast_forward for\r\n    with ColumnSetTables ([TableId])\r\n    as\r\n    (\r\n      select T.object_id as [TableId]\r\n      from sys.tables as T\r\n      where exists (select *\r\n                    from sys.columns as C\r\n                    where C.object_id = T.object_id and\r\n                          C.is_column_set = 1)\r\n    ),\r\n    NonColumnSetTables ([TableId])\r\n    as\r\n    (\r\n      select T.object_id as [TableId]\r\n      from sys.tables as T\r\n      except\r\n      select CST.[TableId]\r\n      from ColumnSetTables as CST\r\n    ),\r\n    ColumnTables ([TableId], [ColumnName], [ColumnId])\r\n    as\r\n    (\r\n        select C.object_id as [TableId],\r\n               C.name as [ColumnName],\r\n               C.column_id as [ColumnId]\r\n        from ColumnSetTables as CST\r\n             inner join sys.columns as C on C.object_id = CST.[TableId]\r\n        where C.is_sparse = 0 and\r\n              C.is_computed = 0 and\r\n              C.user_type_id != @timestamp_user_type_id\r\n        union all\r\n        select C.object_id as [TableId],\r\n               C.name as [ColumnName],\r\n               C.column_id as [ColumnId]\r\n        from NonColumnSetTables as NCST\r\n             inner join sys.columns as C on C.object_id = NCST.[TableId]\r\n        where C.is_column_set = 0 and\r\n              C.is_computed = 0 and\r\n              C.user_type_id != @timestamp_user_type_id\r\n    ),\r\n    AllTables ([SchemaName], [TableName], [TableId])\r\n    as\r\n    (\r\n        select\r\n            s.name as [SchemaName],\r\n            t.name as [TableName],\r\n            t.object_id as [TableId]\r\n        from sys.tables t\r\n            inner join sys.schemas s on t.schema_id = s.schema_id\r\n    ),\r\n    AllTablesCsvColumns ([TableId], [QuotedTableName], [CsvColumns])\r\n    as\r\n    (\r\n        select\r\n            AT.TableId as [TableId], \r\n            quotename(AT.SchemaName) + '.' + quotename(AT.TableName) as [QuotedTableName],\r\n            stuff((\r\n                select ',[' +CT.[ColumnName] + ']'  from ColumnTables CT\r\n                where CT.TableId = AT.TableId order by CT.ColumnName FOR XML PATH('')), 1, 1, '') as [CsvColumns]\r\n        from AllTables AT\r\n    ),\r\n    AllTablesChecksumQuery ([TableId], [QuotedTableName], [ChecksumQuery])\r\n    as\r\n    (\r\n        select\r\n            [TableId] as [TableId],\r\n            [QuotedTableName] as [QuotedTableName],\r\n            N'select ' + cast([TableId] as nvarchar(max)) + ', ''' + [QuotedTableName] + ''', count(1), checksum_agg(binary_checksum(' + [CsvColumns] + N')) as checksum from ' + [QuotedTableName] collate database_default\r\n        from\r\n            AllTablesCsvColumns        \r\n    )\r\n    select [TableId], [QuotedTableName], [ChecksumQuery] from AllTablesChecksumQuery;\r\n\r\n\r\nopen tableCursor;\r\ndeclare @tableid int;\r\ndeclare @quotedtablename nvarchar(max);\r\ndeclare @checksumquery nvarchar(max);\r\ndeclare @results table ([TableId] int, [QuotedTableName] nvarchar(max), [RowCount] int, [Checksum] int);\r\n\r\nfetch tableCursor into @tableid, @quotedtablename, @checksumquery;\r\nwhile @@fetch_status = 0\r\nbegin\r\n    insert into @results execute(@checksumquery);\r\n    --execute(@checksumquery);\r\n    fetch tableCursor into @tableid, @quotedtablename, @checksumquery;\r\nend;\r\nclose tableCursor;\r\ndeallocate tableCursor;\r\n\r\nselect * from @results order by [QuotedTableName];\r\n";
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 0;
			return m_sqlSession.ExecuteReader(sqlCommand);
		}

		public void DisableForeignKeyConstraints()
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "\r\ndeclare foreignKeyConstraintsCursor cursor local fast_forward for\r\nselect fk.name, SCHEMA_NAME(o.schema_id), OBJECT_NAME(fk.parent_object_id) from sys.foreign_keys fk\r\n    inner join sys.objects o on fk.parent_object_id = o.object_id\r\n    where fk.is_disabled = 0;\r\nopen foreignKeyConstraintsCursor;\r\n\r\ndeclare @constraintName sysname;\r\ndeclare @schemaName sysname;\r\ndeclare @tableName sysname;\r\ndeclare @script nvarchar(max);\r\n\r\nfetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nwhile @@fetch_status = 0\r\nbegin\r\n    set @script = 'alter table ' + quotename(@schemaName) + '.' + quotename(@tableName) + ' nocheck constraint ' + quotename(@constraintName);\r\n    execute(@script);\r\n    fetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nend;\r\n\r\nclose foreignKeyConstraintsCursor;\r\ndeallocate foreignKeyConstraintsCursor;\r\n";
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 300;
			m_sqlSession.ExecuteNonQuery(sqlCommand);
		}

		public void EnableForeignKeyConstraints()
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "\r\ndeclare foreignKeyConstraintsCursor cursor local fast_forward for\r\nselect fk.name, SCHEMA_NAME(o.schema_id), OBJECT_NAME(fk.parent_object_id) from sys.foreign_keys fk\r\n    inner join sys.objects o on fk.parent_object_id = o.object_id\r\n    where fk.is_disabled = 1;\r\nopen foreignKeyConstraintsCursor;\r\n\r\ndeclare @constraintName sysname;\r\ndeclare @schemaName sysname;\r\ndeclare @tableName sysname;\r\ndeclare @script nvarchar(max);\r\n\r\nfetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nwhile @@fetch_status = 0\r\nbegin\r\n    set @script = 'alter table ' + quotename(@schemaName) + '.' + quotename(@tableName) + ' check constraint ' + quotename(@constraintName);\r\n    execute(@script);\r\n    fetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nend;\r\n\r\nclose foreignKeyConstraintsCursor;\r\ndeallocate foreignKeyConstraintsCursor;\r\n";
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandTimeout = 300;
			m_sqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	private class SchemaComparisonResult : ISchemaComparisonResult
	{
		public int DatabaseId { get; set; }

		public string SchemaName { get; set; }

		public string TableName { get; set; }

		public string ColumnName { get; set; }

		public SchemaComparisonResult(int databaseId, string schemaName, string tableName, string columnName)
		{
			DatabaseId = databaseId;
			SchemaName = schemaName;
			TableName = tableName;
			ColumnName = columnName;
		}
	}

	internal class ColumnSchema : IEquatable<ColumnSchema>
	{
		public string Name { get; set; }

		public int Id { get; set; }

		public string QuotedName => DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(Name);

		public bool Equals(ColumnSchema other)
		{
			if (other == null)
			{
				return false;
			}
			if (QuotedName != other.QuotedName)
			{
				return false;
			}
			return true;
		}

		public override int GetHashCode()
		{
			return Name.GetHashCode();
		}

		public override bool Equals(object other)
		{
			return Equals(other as ColumnSchema);
		}
	}

	internal class TableSchema : IEquatable<TableSchema>
	{
		private class ColumnSchemaEqualityComparer : IEqualityComparer<ColumnSchema>
		{
			public bool Equals(ColumnSchema c1, ColumnSchema c2)
			{
				return c1.Equals(c2);
			}

			public int GetHashCode(ColumnSchema c)
			{
				return c.GetHashCode();
			}
		}

		private HashSet<ColumnSchema> m_columns = new HashSet<ColumnSchema>(s_equalityComparer);

		private static ColumnSchemaEqualityComparer s_equalityComparer = new ColumnSchemaEqualityComparer();

		public string SchemaName { get; set; }

		public string TableName { get; set; }

		public ICollection<ColumnSchema> Columns => m_columns;

		public string QuotedName => DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(SchemaName) + "." + DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(TableName);

		public bool IgnoreCopy => TableName.Equals("Versions", StringComparison.OrdinalIgnoreCase);

		public bool Copied { get; set; }

		public bool Cleaned { get; set; }

		public bool Equals(TableSchema other)
		{
			if (other == null)
			{
				return false;
			}
			if (QuotedName != other.QuotedName)
			{
				return false;
			}
			return m_columns.SetEquals(other.m_columns);
		}

		public override bool Equals(object other)
		{
			return Equals(other as TableSchema);
		}

		public override int GetHashCode()
		{
			int num = QuotedName.GetHashCode();
			foreach (ColumnSchema item in Columns.OrderBy((ColumnSchema c) => c.Name))
			{
				num ^= item.GetHashCode();
			}
			return num;
		}
	}

	internal class DatabaseObjectSchema : IEquatable<DatabaseObjectSchema>
	{
		public string SchemaName { get; private set; }

		public string ObjectName { get; private set; }

		public string TypeDescription { get; private set; }

		public string DatabaseObjectBody { get; private set; }

		public string QuotedName => DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(SchemaName) + "." + DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(ObjectName);

		public DatabaseObjectSchema(Tuple<string, string, string, string> databaseObjectInfo)
		{
			if (databaseObjectInfo == null)
			{
				throw new ArgumentNullException("databaseObjectInfo");
			}
			if (string.IsNullOrEmpty(databaseObjectInfo.Item1))
			{
				throw new ArgumentException("databaseObjectInfo.Item1 must not be empty");
			}
			if (string.IsNullOrEmpty(databaseObjectInfo.Item2))
			{
				throw new ArgumentException("databaseObjectInfo.Item2 must not be empty");
			}
			if (string.IsNullOrEmpty(databaseObjectInfo.Item3))
			{
				throw new ArgumentException("databaseObjectInfo.Item3 must not be empty");
			}
			if (string.IsNullOrEmpty(databaseObjectInfo.Item4))
			{
				throw new ArgumentException("databaseObjectInfo.Item4 must not be empty");
			}
			SchemaName = databaseObjectInfo.Item1;
			ObjectName = databaseObjectInfo.Item2;
			TypeDescription = databaseObjectInfo.Item3;
			DatabaseObjectBody = NormalizeDatabaseObjectBody(databaseObjectInfo.Item4);
		}

		public override bool Equals(object other)
		{
			return Equals(other as DatabaseObjectSchema);
		}

		public override int GetHashCode()
		{
			return DatabaseObjectBody.GetHashCode();
		}

		public bool Equals(DatabaseObjectSchema other)
		{
			if (other == null)
			{
				return false;
			}
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			return DatabaseObjectBody.Equals(other.DatabaseObjectBody);
		}
	}

	internal class DatabasePermission : IEquatable<DatabasePermission>
	{
		public string SchemaName { get; private set; }

		public string ObjectName { get; private set; }

		public string PrincipalName { get; private set; }

		public string PermissionName { get; private set; }

		public string State { get; private set; }

		public string QuotedName => DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(SchemaName) + "." + DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(ObjectName);

		public DatabasePermission(Tuple<string, string, string, string, string> databasePermissionInfo)
		{
			if (databasePermissionInfo == null)
			{
				throw new ArgumentNullException("databasePermissionInfo");
			}
			if (string.IsNullOrEmpty(databasePermissionInfo.Item1))
			{
				throw new ArgumentException("databasePermissionInfo.Item1 must not be null");
			}
			if (string.IsNullOrEmpty(databasePermissionInfo.Item2))
			{
				throw new ArgumentException("databasePermissionInfo.Item2 must not be null");
			}
			if (string.IsNullOrEmpty(databasePermissionInfo.Item3))
			{
				throw new ArgumentException("databasePermissionInfo.Item3 must not be null");
			}
			if (string.IsNullOrEmpty(databasePermissionInfo.Item4))
			{
				throw new ArgumentException("databasePermissionInfo.Item4 must not be null");
			}
			if (string.IsNullOrEmpty(databasePermissionInfo.Item5))
			{
				throw new ArgumentException("databasePermissionInfo.Item5 must not be null");
			}
			SchemaName = databasePermissionInfo.Item1;
			ObjectName = databasePermissionInfo.Item2;
			PrincipalName = databasePermissionInfo.Item3;
			PermissionName = databasePermissionInfo.Item4;
			State = databasePermissionInfo.Item5;
		}

		public override bool Equals(object other)
		{
			return Equals(other as DatabasePermission);
		}

		public override int GetHashCode()
		{
			return SchemaName.GetHashCode() ^ ObjectName.GetHashCode() ^ PrincipalName.GetHashCode() ^ PermissionName.GetHashCode() ^ State.GetHashCode();
		}

		public bool Equals(DatabasePermission other)
		{
			if (other == null)
			{
				return false;
			}
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			return SchemaName.Equals(other.SchemaName) && ObjectName.Equals(other.ObjectName) && PrincipalName.Equals(other.PrincipalName) && PermissionName.Equals(other.PermissionName) && State.Equals(other.State);
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} {1} on {2} to {3}", State, PermissionName, QuotedName, PrincipalName);
		}
	}

	internal class DatabaseSchema : IEquatable<DatabaseSchema>
	{
		private class TableSchemaEqualityComparer : IEqualityComparer<TableSchema>
		{
			public bool Equals(TableSchema t1, TableSchema t2)
			{
				return t1.Equals(t2);
			}

			public int GetHashCode(TableSchema t)
			{
				return t.GetHashCode();
			}
		}

		private class DatabaseObjectSchemaEqualityComparer : IEqualityComparer<DatabaseObjectSchema>
		{
			public bool Equals(DatabaseObjectSchema x, DatabaseObjectSchema y)
			{
				return x.Equals(y);
			}

			public int GetHashCode(DatabaseObjectSchema obj)
			{
				return obj.GetHashCode();
			}
		}

		private class DatabasePermissionEqualityComparer : IEqualityComparer<DatabasePermission>
		{
			public bool Equals(DatabasePermission x, DatabasePermission y)
			{
				return x.Equals(y);
			}

			public int GetHashCode(DatabasePermission obj)
			{
				return obj.GetHashCode();
			}
		}

		internal static SqlCommandBuilder s_quotedIdentifierBuilder = new SqlCommandBuilder();

		private Dictionary<int, TableSchema> m_tablesByTableId = new Dictionary<int, TableSchema>();

		private HashSet<TableSchema> m_tables = new HashSet<TableSchema>(s_equalityComparer);

		private List<TableSchema> m_tablesByDependenciesAscending = new List<TableSchema>();

		private List<TableSchema> m_tablesBySizeDescending = new List<TableSchema>();

		private List<TableSchema> m_tablesForSequentialCopy = new List<TableSchema>();

		private List<TableSchema> m_tablesForParallelCopy = new List<TableSchema>();

		private bool m_compareDatabaseObjects;

		private HashSet<DatabaseObjectSchema> m_databaseObjects = new HashSet<DatabaseObjectSchema>(s_databaseObjectEqualityComparer);

		private HashSet<DatabasePermission> m_databasePermissions = new HashSet<DatabasePermission>(s_databasePermissionEqualityComparer);

		private ISPDatabaseCopyDBHelper m_dbHelper;

		private static TableSchemaEqualityComparer s_equalityComparer = new TableSchemaEqualityComparer();

		private static DatabaseObjectSchemaEqualityComparer s_databaseObjectEqualityComparer = new DatabaseObjectSchemaEqualityComparer();

		private static DatabasePermissionEqualityComparer s_databasePermissionEqualityComparer = new DatabasePermissionEqualityComparer();

		public IEnumerable<DatabaseObjectSchema> DatabaseObjects => m_databaseObjects;

		public IEnumerable<DatabasePermission> DatabasePermissions => m_databasePermissions;

		public IEnumerable<TableSchema> TablesByDependenciesAscending => m_tablesByDependenciesAscending;

		public DatabaseSchema(ISPDatabaseCopyDBHelper dbHelper, bool compareDatabaseObjects)
		{
			m_dbHelper = dbHelper;
			m_compareDatabaseObjects = compareDatabaseObjects;
		}

		public void Initialize()
		{
			IEnumerable<Tuple<string, string, int>> tablesByDependenciesAscending = m_dbHelper.GetTablesByDependenciesAscending();
			foreach (Tuple<string, string, int> item12 in tablesByDependenciesAscending)
			{
				string item = item12.Item1;
				string item2 = item12.Item2;
				int item3 = item12.Item3;
				TableSchema tableSchema = new TableSchema();
				tableSchema.SchemaName = item;
				tableSchema.TableName = item2;
				TableSchema tableSchema2 = tableSchema;
				m_tablesByTableId.Add(item3, tableSchema2);
				m_tablesByDependenciesAscending.Add(tableSchema2);
			}
			ULS.SendTraceTag(8180234u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of table names");
			HashSet<int> hashSet = new HashSet<int>(m_dbHelper.GetTablesForSequentialCopy());
			IEnumerable<Tuple<string, string, int>> tablesBySizeDescending = m_dbHelper.GetTablesBySizeDescending();
			foreach (Tuple<string, string, int> item13 in tablesBySizeDescending)
			{
				int item4 = item13.Item3;
				TableSchema item5 = m_tablesByTableId[item4];
				m_tablesBySizeDescending.Add(item5);
				if (hashSet.Contains(item4))
				{
					m_tablesForSequentialCopy.Add(item5);
				}
				else
				{
					m_tablesForParallelCopy.Add(item5);
				}
			}
			IEnumerable<Tuple<int, string, int>> columns = m_dbHelper.GetColumns();
			foreach (Tuple<int, string, int> item14 in columns)
			{
				int item6 = item14.Item1;
				string item7 = item14.Item2;
				int item8 = item14.Item3;
				if (m_tablesByTableId.TryGetValue(item6, out var value))
				{
					ColumnSchema columnSchema = new ColumnSchema();
					columnSchema.Name = item7;
					columnSchema.Id = item8;
					ColumnSchema item9 = columnSchema;
					value.Columns.Add(item9);
					continue;
				}
				throw new InvalidOperationException("Column with unknown table object ID.");
			}
			ULS.SendTraceTag(8180235u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of column names");
			foreach (TableSchema item15 in m_tablesByDependenciesAscending)
			{
				m_tables.Add(item15);
			}
			if (!m_compareDatabaseObjects)
			{
				return;
			}
			IEnumerable<Tuple<string, string, string, string>> databaseObjects = m_dbHelper.GetDatabaseObjects();
			foreach (Tuple<string, string, string, string> item16 in databaseObjects)
			{
				DatabaseObjectSchema item10 = new DatabaseObjectSchema(item16);
				m_databaseObjects.Add(item10);
			}
			ULS.SendTraceTag(18092875u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of {0} database objects", m_databaseObjects.Count);
			IEnumerable<Tuple<string, string, string, string, string>> databasePermissions = m_dbHelper.GetDatabasePermissions();
			foreach (Tuple<string, string, string, string, string> item17 in databasePermissions)
			{
				DatabasePermission item11 = new DatabasePermission(item17);
				m_databasePermissions.Add(item11);
			}
			ULS.SendTraceTag(18092876u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of {0} database permission objects", m_databasePermissions.Count);
		}

		public void DisableIndexes()
		{
			m_dbHelper.DisableIndexes();
		}

		public void EnableIndexes()
		{
			m_dbHelper.EnableIndexes();
		}

		public void DisableForeignKeyConstraints()
		{
			m_dbHelper.DisableForeignKeyConstraints();
		}

		public void EnableForeignKeyConstraints()
		{
			m_dbHelper.EnableForeignKeyConstraints();
		}

		public void CleanTables()
		{
			IEnumerable<TableSchema> enumerable = TablesByDependenciesAscending.Where((TableSchema table) => !table.IgnoreCopy);
			m_dbHelper.CleanTables();
			foreach (TableSchema item in enumerable)
			{
				item.Cleaned = true;
			}
		}

		public void Copy(DatabaseSchema targetDatabase, bool useParallelCopy, bool validateChecksumOOB)
		{
			Guid correlationId = ULS.CorrelationGetVisibleID();
			Action<TableSchema, CancellationTokenSource> tableCopyAction = delegate(TableSchema table, CancellationTokenSource cancellationTokenSource)
			{
				ULS.CorrelationStart(correlationId);
				if (cancellationTokenSource.Token.IsCancellationRequested)
				{
					ULS.SendTraceTag(17379907u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "cancellation requested on copy table action, returning");
					return;
				}
				try
				{
					using (new SPMonitoredScope("copying data for table: " + table.QuotedName, TraceSeverity.Medium, (ISPScopedPerformanceMonitor[])null))
					{
						if (!table.IgnoreCopy && table.Columns.Any())
						{
							IEnumerable<string> columnNames = table.Columns.Select((ColumnSchema column) => column.QuotedName);
							using (DbDataReader dbDataReader = m_dbHelper.ReadTable(columnNames, table.QuotedName))
							{
								if (dbDataReader.HasRows)
								{
									m_dbHelper.WriteTable(table.QuotedName, dbDataReader, columnNames, targetDatabase.m_dbHelper.ConnectionString);
									ULS.SendTraceTag(8180236u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "completed copy data of table {0}", table.QuotedName);
									if (!validateChecksumOOB)
									{
										int sourceTableChecksum = 0;
										int targetTableChecksum = 1;
										Parallel.Invoke(delegate
										{
											ULS.CorrelationStart(correlationId);
											sourceTableChecksum = m_dbHelper.Checksum(columnNames, table.QuotedName);
										}, delegate
										{
											ULS.CorrelationStart(correlationId);
											targetTableChecksum = targetDatabase.m_dbHelper.Checksum(columnNames, table.QuotedName);
										});
										if (sourceTableChecksum != targetTableChecksum)
										{
											string text = string.Format(CultureInfo.InvariantCulture, "source table checksum {0} was not equal to target table checksum {1} for table {2}", new object[3] { sourceTableChecksum, targetTableChecksum, table.QuotedName });
											ULS.SendTraceTag(9246688u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, text);
											throw new InvalidOperationException(text);
										}
									}
								}
							}
							table.Copied = true;
						}
					}
				}
				catch
				{
					cancellationTokenSource.Cancel();
					throw;
				}
			};
			CancellationTokenSource cts = new CancellationTokenSource();
			try
			{
				if (useParallelCopy)
				{
					ParallelOptions parallelOptions = new ParallelOptions();
					parallelOptions.CancellationToken = cts.Token;
					parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
					Parallel.Invoke(delegate
					{
						OrderablePartitioner<TableSchema> source = Partitioner.Create(m_tablesForParallelCopy, EnumerablePartitionerOptions.NoBuffering);
						Parallel.ForEach(source, parallelOptions, delegate(TableSchema table)
						{
							tableCopyAction(table, cts);
						});
					}, delegate
					{
						ULS.CorrelationStart(correlationId);
						foreach (TableSchema item in m_tablesForSequentialCopy)
						{
							tableCopyAction(item, cts);
						}
					});
				}
				else
				{
					foreach (TableSchema item2 in m_tablesByDependenciesAscending)
					{
						tableCopyAction(item2, cts);
					}
				}
			}
			finally
			{
				if (cts != null)
				{
					((IDisposable)cts).Dispose();
				}
			}
			foreach (TableSchema item3 in m_tablesByDependenciesAscending)
			{
				if (!item3.IgnoreCopy && !item3.Copied)
				{
					throw new InvalidOperationException("table was not copied: " + item3.QuotedName);
				}
			}
		}

		public void ValidateChecksums(DatabaseSchema targetDatabase)
		{
			Func<ISPDatabaseCopyDBHelper, Dictionary<string, Tuple<int, int, int>>> getChecksumResultFunc = delegate(ISPDatabaseCopyDBHelper helper)
			{
				using DbDataReader dbDataReader = helper.ChecksumResults();
				Dictionary<string, Tuple<int, int, int>> dictionary = new Dictionary<string, Tuple<int, int, int>>();
				while (dbDataReader.Read())
				{
					int @int = dbDataReader.GetInt32(0);
					string key = dbDataReader.GetString(1);
					int int2 = dbDataReader.GetInt32(2);
					int item = 0;
					if (int2 != 0)
					{
						item = dbDataReader.GetInt32(3);
					}
					dictionary[key] = Tuple.Create(@int, int2, item);
				}
				return dictionary;
			};
			Dictionary<string, Tuple<int, int, int>> checksumByQuotedTableName = null;
			Dictionary<string, Tuple<int, int, int>> otherChecksumByQuotedTableName = null;
			Guid correlationId = ULS.CorrelationGetVisibleID();
			Parallel.Invoke(delegate
			{
				ULS.CorrelationStart(correlationId);
				using (new SPMonitoredScope("query checksum for source database"))
				{
					checksumByQuotedTableName = getChecksumResultFunc(m_dbHelper);
				}
			}, delegate
			{
				ULS.CorrelationStart(correlationId);
				using (new SPMonitoredScope("query checksum for target database"))
				{
					otherChecksumByQuotedTableName = getChecksumResultFunc(targetDatabase.m_dbHelper);
				}
			});
			foreach (string key2 in checksumByQuotedTableName.Keys)
			{
				Tuple<int, int, int> tuple = checksumByQuotedTableName[key2];
				Tuple<int, int, int> tuple2 = otherChecksumByQuotedTableName[key2];
				if (!m_tablesByTableId[tuple.Item1].IgnoreCopy)
				{
					if (tuple.Item2 != tuple2.Item2)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "row count is not equal for table: {0}, source row count {1}, target row count {2}", new object[3] { key2, tuple.Item2, tuple2.Item2 });
						throw new InvalidOperationException(message);
					}
					if (tuple.Item3 != tuple2.Item3)
					{
						string message2 = string.Format(CultureInfo.InvariantCulture, "checksum is not equal for table: {0}, source checksum {1}, target checksum {2}", new object[3] { key2, tuple.Item3, tuple2.Item3 });
						throw new InvalidOperationException(message2);
					}
				}
			}
		}

		public bool Equals(DatabaseSchema other)
		{
			if (other == null)
			{
				return false;
			}
			bool flag = m_tables.SetEquals(other.m_tables);
			if (m_compareDatabaseObjects)
			{
				bool flag2 = m_databaseObjects.SetEquals(other.m_databaseObjects);
				flag = flag && flag2;
				bool flag3 = m_databasePermissions.SetEquals(other.m_databasePermissions);
				flag = flag && flag3;
			}
			return flag;
		}

		public override int GetHashCode()
		{
			int num = (from t in TablesByDependenciesAscending
				orderby t.QuotedName
				select t.GetHashCode()).Aggregate((int h1, int h2) => h1 ^ h2);
			if (m_compareDatabaseObjects)
			{
				num ^= (from s in m_databaseObjects
					orderby s.QuotedName
					select s.GetHashCode()).Aggregate((int s1, int s2) => s1 ^ s2);
				num ^= (from p in m_databasePermissions
					orderby p.QuotedName
					select p.GetHashCode()).Aggregate((int p1, int p2) => p1 ^ p2);
			}
			return num;
		}

		public override bool Equals(object other)
		{
			return Equals(other as DatabaseSchema);
		}
	}

	private DatabaseSchema m_sourceDatabase;

	private DatabaseSchema m_targetDatabase;

	private bool m_compareDatabaseObjects;

	internal static ISPDatabaseCopyDBHelper CreateCopyDBHelper(SqlSession session)
	{
		return new DBHelper(session);
	}

	public SPDatabaseCopy(ISPDatabaseCopyDBHelper sourceDBHelper, ISPDatabaseCopyDBHelper targetDBHelper, bool compareDatabaseObjects)
	{
		if (sourceDBHelper == null)
		{
			throw new ArgumentNullException("sourceDBHelper");
		}
		m_sourceDatabase = new DatabaseSchema(sourceDBHelper, compareDatabaseObjects);
		if (targetDBHelper == null)
		{
			throw new ArgumentNullException("targetDBHelper");
		}
		m_targetDatabase = new DatabaseSchema(targetDBHelper, compareDatabaseObjects);
		m_compareDatabaseObjects = compareDatabaseObjects;
		Initialize();
	}

	private void Initialize()
	{
		m_sourceDatabase.Initialize();
		ULS.SendTraceTag(8180237u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "initialized source database");
		m_targetDatabase.Initialize();
		ULS.SendTraceTag(8180238u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "initialized target database");
	}

	private void Copy(bool useParallelCopy, bool validateChecksumOOB)
	{
		bool flag;
		using (new SPMonitoredScope("check compatibility of source and target database"))
		{
			flag = m_targetDatabase.Equals(m_sourceDatabase);
		}
		if (!flag)
		{
			IEnumerable<ISchemaComparisonResult> enumerable = CompareSchema();
			foreach (ISchemaComparisonResult item in enumerable)
			{
				if (string.IsNullOrEmpty(item.ColumnName))
				{
					ULS.SendTraceTag(8943304u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "extra table {0}.{1} in database {2}", item.SchemaName, item.TableName, item.DatabaseId);
				}
				else
				{
					ULS.SendTraceTag(8943305u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "extra column {0} in table {1}.{2} in database {3}", item.ColumnName, item.SchemaName, item.TableName, item.DatabaseId);
				}
			}
			string text = "source and target databases are not schema compatible at the database level";
			ULS.SendTraceTag(8180239u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, text);
			throw new InvalidOperationException(text);
		}
		using (new SPMonitoredScope("disable all foreign key constraints in the target database"))
		{
			m_targetDatabase.DisableForeignKeyConstraints();
		}
		using (new SPMonitoredScope("disable indexes in the target database"))
		{
			m_targetDatabase.DisableIndexes();
		}
		ULS.SendTraceTag(8180240u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "disabled indexes in the target database");
		using (new SPMonitoredScope("clean all tables in the target database"))
		{
			m_targetDatabase.CleanTables();
		}
		ULS.SendTraceTag(8180241u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "cleaned all tables in the target database");
		ULS.SendTraceTag(8180242u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "starting to copy data from source to target");
		using (new SPMonitoredScope("copy data from source to target database"))
		{
			m_sourceDatabase.Copy(m_targetDatabase, useParallelCopy, validateChecksumOOB);
		}
		ULS.SendTraceTag(8180243u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "completed copy data from source to target successfully");
	}

	private void PostCopy(bool validateChecksumOOB)
	{
		ULS.SendTraceTag(8180244u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "enabling indexes on all tables in the target database");
		using (new SPMonitoredScope("enable indexes in the target database", TraceSeverity.Medium, (ISPScopedPerformanceMonitor[])null))
		{
			m_targetDatabase.EnableIndexes();
		}
		ULS.SendTraceTag(8180245u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "enabled indexes on all tables in the target database");
		using (new SPMonitoredScope("enable foreign key constraints in the target database", TraceSeverity.Medium, (ISPScopedPerformanceMonitor[])null))
		{
			m_targetDatabase.EnableForeignKeyConstraints();
		}
		if (validateChecksumOOB)
		{
			using (new SPMonitoredScope("validate checksum for source and target databases"))
			{
				m_sourceDatabase.ValidateChecksums(m_targetDatabase);
			}
		}
	}

	public void CopyDatabase(bool useParallelCopy, bool validateChecksumOOB)
	{
		Copy(useParallelCopy, validateChecksumOOB);
		PostCopy(validateChecksumOOB);
	}

	public IEnumerable<ISchemaComparisonResult> CompareSchema()
	{
		List<ISchemaComparisonResult> list = new List<ISchemaComparisonResult>();
		bool flag;
		using (new SPMonitoredScope("check compatibility of source and target database"))
		{
			flag = m_targetDatabase.Equals(m_sourceDatabase);
		}
		if (flag)
		{
			return list;
		}
		Dictionary<string, TableSchema> dictionary = m_sourceDatabase.TablesByDependenciesAscending.ToDictionary((TableSchema t) => t.QuotedName);
		Dictionary<string, TableSchema> dictionary2 = m_targetDatabase.TablesByDependenciesAscending.ToDictionary((TableSchema t) => t.QuotedName);
		foreach (TableSchema value3 in dictionary.Values)
		{
			if (dictionary2.TryGetValue(value3.QuotedName, out var value))
			{
				foreach (ColumnSchema item9 in value3.Columns.Except(value.Columns))
				{
					ISchemaComparisonResult item = new SchemaComparisonResult(0, value3.SchemaName, value3.TableName, item9.Name);
					list.Add(item);
				}
			}
			else
			{
				ISchemaComparisonResult item2 = new SchemaComparisonResult(0, value3.SchemaName, value3.TableName, null);
				list.Add(item2);
			}
		}
		foreach (TableSchema value4 in dictionary2.Values)
		{
			if (dictionary.TryGetValue(value4.QuotedName, out var value2))
			{
				foreach (ColumnSchema item10 in value4.Columns.Except(value2.Columns))
				{
					ISchemaComparisonResult item3 = new SchemaComparisonResult(1, value4.SchemaName, value4.TableName, item10.Name);
					list.Add(item3);
				}
			}
			else
			{
				ISchemaComparisonResult item4 = new SchemaComparisonResult(1, value4.SchemaName, value4.TableName, null);
				list.Add(item4);
			}
		}
		if (m_compareDatabaseObjects)
		{
			foreach (DatabaseObjectSchema item11 in m_sourceDatabase.DatabaseObjects.Except(m_targetDatabase.DatabaseObjects))
			{
				ISchemaComparisonResult item5 = new SchemaComparisonResult(0, item11.SchemaName, item11.ObjectName, item11.TypeDescription);
				list.Add(item5);
			}
			foreach (DatabaseObjectSchema item12 in m_targetDatabase.DatabaseObjects.Except(m_sourceDatabase.DatabaseObjects))
			{
				ISchemaComparisonResult item6 = new SchemaComparisonResult(1, item12.SchemaName, item12.ObjectName, item12.TypeDescription);
				list.Add(item6);
			}
			foreach (DatabasePermission item13 in m_sourceDatabase.DatabasePermissions.Except(m_targetDatabase.DatabasePermissions))
			{
				ISchemaComparisonResult item7 = new SchemaComparisonResult(0, item13.SchemaName, item13.ObjectName, item13.ToString());
				list.Add(item7);
			}
			foreach (DatabasePermission item14 in m_targetDatabase.DatabasePermissions.Except(m_sourceDatabase.DatabasePermissions))
			{
				ISchemaComparisonResult item8 = new SchemaComparisonResult(1, item14.SchemaName, item14.ObjectName, item14.ToString());
				list.Add(item8);
			}
		}
		return list;
	}

	private static string NormalizeDatabaseObjectBody(string databaseObjectBody)
	{
		if (string.IsNullOrEmpty(databaseObjectBody))
		{
			throw new ArgumentNullException("databaseObjectBody");
		}
		return Regex.Replace(databaseObjectBody, "\\s+", " ").Trim();
	}
}
