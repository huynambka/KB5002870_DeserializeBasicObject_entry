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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000833 RID: 2099
	internal class SPDatabaseCopy
	{
		// Token: 0x06005654 RID: 22100 RVA: 0x0029BF92 File Offset: 0x0029A192
		internal static ISPDatabaseCopyDBHelper CreateCopyDBHelper(SqlSession session)
		{
			return new SPDatabaseCopy.DBHelper(session);
		}

		// Token: 0x06005655 RID: 22101 RVA: 0x0029BF9C File Offset: 0x0029A19C
		public SPDatabaseCopy(ISPDatabaseCopyDBHelper sourceDBHelper, ISPDatabaseCopyDBHelper targetDBHelper, bool compareDatabaseObjects)
		{
			if (sourceDBHelper == null)
			{
				throw new ArgumentNullException("sourceDBHelper");
			}
			this.m_sourceDatabase = new SPDatabaseCopy.DatabaseSchema(sourceDBHelper, compareDatabaseObjects);
			if (targetDBHelper == null)
			{
				throw new ArgumentNullException("targetDBHelper");
			}
			this.m_targetDatabase = new SPDatabaseCopy.DatabaseSchema(targetDBHelper, compareDatabaseObjects);
			this.m_compareDatabaseObjects = compareDatabaseObjects;
			this.Initialize();
		}

		// Token: 0x06005656 RID: 22102 RVA: 0x0029BFF4 File Offset: 0x0029A1F4
		private void Initialize()
		{
			this.m_sourceDatabase.Initialize();
			ULS.SendTraceTag(8180237U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "initialized source database");
			this.m_targetDatabase.Initialize();
			ULS.SendTraceTag(8180238U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "initialized target database");
		}

		// Token: 0x06005657 RID: 22103 RVA: 0x0029C044 File Offset: 0x0029A244
		private void Copy(bool useParallelCopy, bool validateChecksumOOB)
		{
			bool flag;
			using (new SPMonitoredScope("check compatibility of source and target database"))
			{
				flag = this.m_targetDatabase.Equals(this.m_sourceDatabase);
			}
			if (!flag)
			{
				IEnumerable<ISchemaComparisonResult> enumerable = this.CompareSchema();
				foreach (ISchemaComparisonResult schemaComparisonResult in enumerable)
				{
					if (string.IsNullOrEmpty(schemaComparisonResult.ColumnName))
					{
						ULS.SendTraceTag(8943304U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "extra table {0}.{1} in database {2}", new object[] { schemaComparisonResult.SchemaName, schemaComparisonResult.TableName, schemaComparisonResult.DatabaseId });
					}
					else
					{
						ULS.SendTraceTag(8943305U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "extra column {0} in table {1}.{2} in database {3}", new object[] { schemaComparisonResult.ColumnName, schemaComparisonResult.SchemaName, schemaComparisonResult.TableName, schemaComparisonResult.DatabaseId });
					}
				}
				string text = "source and target databases are not schema compatible at the database level";
				ULS.SendTraceTag(8180239U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, text);
				throw new InvalidOperationException(text);
			}
			using (new SPMonitoredScope("disable all foreign key constraints in the target database"))
			{
				this.m_targetDatabase.DisableForeignKeyConstraints();
			}
			using (new SPMonitoredScope("disable indexes in the target database"))
			{
				this.m_targetDatabase.DisableIndexes();
			}
			ULS.SendTraceTag(8180240U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "disabled indexes in the target database");
			using (new SPMonitoredScope("clean all tables in the target database"))
			{
				this.m_targetDatabase.CleanTables();
			}
			ULS.SendTraceTag(8180241U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "cleaned all tables in the target database");
			ULS.SendTraceTag(8180242U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "starting to copy data from source to target");
			using (new SPMonitoredScope("copy data from source to target database"))
			{
				this.m_sourceDatabase.Copy(this.m_targetDatabase, useParallelCopy, validateChecksumOOB);
			}
			ULS.SendTraceTag(8180243U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "completed copy data from source to target successfully");
		}

		// Token: 0x06005658 RID: 22104 RVA: 0x0029C2B8 File Offset: 0x0029A4B8
		private void PostCopy(bool validateChecksumOOB)
		{
			ULS.SendTraceTag(8180244U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "enabling indexes on all tables in the target database");
			using (new SPMonitoredScope("enable indexes in the target database", TraceSeverity.Medium, null))
			{
				this.m_targetDatabase.EnableIndexes();
			}
			ULS.SendTraceTag(8180245U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "enabled indexes on all tables in the target database");
			using (new SPMonitoredScope("enable foreign key constraints in the target database", TraceSeverity.Medium, null))
			{
				this.m_targetDatabase.EnableForeignKeyConstraints();
			}
			if (validateChecksumOOB)
			{
				using (new SPMonitoredScope("validate checksum for source and target databases"))
				{
					this.m_sourceDatabase.ValidateChecksums(this.m_targetDatabase);
				}
			}
		}

		// Token: 0x06005659 RID: 22105 RVA: 0x0029C390 File Offset: 0x0029A590
		public void CopyDatabase(bool useParallelCopy, bool validateChecksumOOB)
		{
			this.Copy(useParallelCopy, validateChecksumOOB);
			this.PostCopy(validateChecksumOOB);
		}

		// Token: 0x0600565A RID: 22106 RVA: 0x0029C3B4 File Offset: 0x0029A5B4
		public IEnumerable<ISchemaComparisonResult> CompareSchema()
		{
			List<ISchemaComparisonResult> list = new List<ISchemaComparisonResult>();
			bool flag;
			using (new SPMonitoredScope("check compatibility of source and target database"))
			{
				flag = this.m_targetDatabase.Equals(this.m_sourceDatabase);
			}
			if (flag)
			{
				return list;
			}
			Dictionary<string, SPDatabaseCopy.TableSchema> dictionary = this.m_sourceDatabase.TablesByDependenciesAscending.ToDictionary<SPDatabaseCopy.TableSchema, string>((SPDatabaseCopy.TableSchema t) => t.QuotedName);
			Dictionary<string, SPDatabaseCopy.TableSchema> dictionary2 = this.m_targetDatabase.TablesByDependenciesAscending.ToDictionary<SPDatabaseCopy.TableSchema, string>((SPDatabaseCopy.TableSchema t) => t.QuotedName);
			foreach (SPDatabaseCopy.TableSchema tableSchema in dictionary.Values)
			{
				SPDatabaseCopy.TableSchema tableSchema2;
				if (dictionary2.TryGetValue(tableSchema.QuotedName, out tableSchema2))
				{
					using (IEnumerator<SPDatabaseCopy.ColumnSchema> enumerator2 = tableSchema.Columns.Except<SPDatabaseCopy.ColumnSchema>(tableSchema2.Columns).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							SPDatabaseCopy.ColumnSchema columnSchema = enumerator2.Current;
							ISchemaComparisonResult schemaComparisonResult = new SPDatabaseCopy.SchemaComparisonResult(0, tableSchema.SchemaName, tableSchema.TableName, columnSchema.Name);
							list.Add(schemaComparisonResult);
						}
						continue;
					}
				}
				ISchemaComparisonResult schemaComparisonResult2 = new SPDatabaseCopy.SchemaComparisonResult(0, tableSchema.SchemaName, tableSchema.TableName, null);
				list.Add(schemaComparisonResult2);
			}
			foreach (SPDatabaseCopy.TableSchema tableSchema3 in dictionary2.Values)
			{
				SPDatabaseCopy.TableSchema tableSchema4;
				if (dictionary.TryGetValue(tableSchema3.QuotedName, out tableSchema4))
				{
					using (IEnumerator<SPDatabaseCopy.ColumnSchema> enumerator4 = tableSchema3.Columns.Except<SPDatabaseCopy.ColumnSchema>(tableSchema4.Columns).GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							SPDatabaseCopy.ColumnSchema columnSchema2 = enumerator4.Current;
							ISchemaComparisonResult schemaComparisonResult3 = new SPDatabaseCopy.SchemaComparisonResult(1, tableSchema3.SchemaName, tableSchema3.TableName, columnSchema2.Name);
							list.Add(schemaComparisonResult3);
						}
						continue;
					}
				}
				ISchemaComparisonResult schemaComparisonResult4 = new SPDatabaseCopy.SchemaComparisonResult(1, tableSchema3.SchemaName, tableSchema3.TableName, null);
				list.Add(schemaComparisonResult4);
			}
			if (this.m_compareDatabaseObjects)
			{
				foreach (SPDatabaseCopy.DatabaseObjectSchema databaseObjectSchema in this.m_sourceDatabase.DatabaseObjects.Except<SPDatabaseCopy.DatabaseObjectSchema>(this.m_targetDatabase.DatabaseObjects))
				{
					ISchemaComparisonResult schemaComparisonResult5 = new SPDatabaseCopy.SchemaComparisonResult(0, databaseObjectSchema.SchemaName, databaseObjectSchema.ObjectName, databaseObjectSchema.TypeDescription);
					list.Add(schemaComparisonResult5);
				}
				foreach (SPDatabaseCopy.DatabaseObjectSchema databaseObjectSchema2 in this.m_targetDatabase.DatabaseObjects.Except<SPDatabaseCopy.DatabaseObjectSchema>(this.m_sourceDatabase.DatabaseObjects))
				{
					ISchemaComparisonResult schemaComparisonResult6 = new SPDatabaseCopy.SchemaComparisonResult(1, databaseObjectSchema2.SchemaName, databaseObjectSchema2.ObjectName, databaseObjectSchema2.TypeDescription);
					list.Add(schemaComparisonResult6);
				}
				foreach (SPDatabaseCopy.DatabasePermission databasePermission in this.m_sourceDatabase.DatabasePermissions.Except<SPDatabaseCopy.DatabasePermission>(this.m_targetDatabase.DatabasePermissions))
				{
					ISchemaComparisonResult schemaComparisonResult7 = new SPDatabaseCopy.SchemaComparisonResult(0, databasePermission.SchemaName, databasePermission.ObjectName, databasePermission.ToString());
					list.Add(schemaComparisonResult7);
				}
				foreach (SPDatabaseCopy.DatabasePermission databasePermission2 in this.m_targetDatabase.DatabasePermissions.Except<SPDatabaseCopy.DatabasePermission>(this.m_sourceDatabase.DatabasePermissions))
				{
					ISchemaComparisonResult schemaComparisonResult8 = new SPDatabaseCopy.SchemaComparisonResult(1, databasePermission2.SchemaName, databasePermission2.ObjectName, databasePermission2.ToString());
					list.Add(schemaComparisonResult8);
				}
			}
			return list;
		}

		// Token: 0x0600565B RID: 22107 RVA: 0x0029C804 File Offset: 0x0029AA04
		private static string NormalizeDatabaseObjectBody(string databaseObjectBody)
		{
			if (string.IsNullOrEmpty(databaseObjectBody))
			{
				throw new ArgumentNullException("databaseObjectBody");
			}
			return Regex.Replace(databaseObjectBody, "\\s+", " ").Trim();
		}

		// Token: 0x0400349F RID: 13471
		private SPDatabaseCopy.DatabaseSchema m_sourceDatabase;

		// Token: 0x040034A0 RID: 13472
		private SPDatabaseCopy.DatabaseSchema m_targetDatabase;

		// Token: 0x040034A1 RID: 13473
		private bool m_compareDatabaseObjects;

		// Token: 0x02000834 RID: 2100
		private class DBHelper : ISPDatabaseCopyDBHelper
		{
			// Token: 0x0600565E RID: 22110 RVA: 0x0029C82E File Offset: 0x0029AA2E
			public DBHelper(SqlSession sqlSession)
			{
				this.m_sqlSession = sqlSession;
			}

			// Token: 0x0600565F RID: 22111 RVA: 0x0029CA9C File Offset: 0x0029AC9C
			public IEnumerable<Tuple<string, string, int>> GetTablesBySizeDescending()
			{
				using (SqlCommand tableListCommand = new SqlCommand())
				{
					tableListCommand.CommandText = "\r\nselect\r\n    s.name as [Schema],\r\n    t.name as [Table],\r\n    t.object_id as [Object],\r\n    SUM(ps.reserved_page_count) as [rpc]\r\nfrom sys.tables t\r\n    inner join sys. dm_db_partition_stats ps on ps.object_id = t.object_id\r\n    inner join sys.schemas s on t.schema_id = s.schema_id\r\ngroup by t.object_id, t.name, s.name\r\norder by rpc desc;\r\n";
					tableListCommand.CommandType = CommandType.Text;
					tableListCommand.CommandTimeout = 60;
					using (SqlDataReader tableListReader = this.m_sqlSession.ExecuteReader(tableListCommand, CommandBehavior.SequentialAccess))
					{
						while (tableListReader.Read())
						{
							string schemaName = tableListReader.GetString(0);
							string tableName = tableListReader.GetString(1);
							int tableId = tableListReader.GetInt32(2);
							yield return Tuple.Create<string, string, int>(schemaName, tableName, tableId);
						}
					}
				}
				yield break;
			}

			// Token: 0x06005660 RID: 22112 RVA: 0x0029CD18 File Offset: 0x0029AF18
			public IEnumerable<Tuple<string, string, int>> GetTablesByDependenciesAscending()
			{
				using (SqlCommand tableListCommand = new SqlCommand())
				{
					tableListCommand.CommandText = "\r\nwith Dependents([Source], [Dependent], [Depth])\r\nas\r\n(\r\n  select FK.referenced_object_id as [Source],\r\n         FK.parent_object_id as [Dependent],\r\n         0 as [Depth]\r\n  from sys.foreign_keys as FK\r\n  where FK.referenced_object_id  <> FK.parent_object_id \r\n  union all\r\n  select D.[Source] as [Source],\r\n         FK.parent_object_id as [Dependent],\r\n         D.[Depth] + 1 as [Depth]\r\n  from Dependents as D\r\n       inner join sys.foreign_keys as FK on FK.referenced_object_id = D.[Dependent]\r\n  where D.[Source] <> FK.parent_object_id and\r\n        FK.referenced_object_id  <> FK.parent_object_id and\r\n        D.[Depth] < 5\r\n),\r\nDistinctDependents([Source], [Dependent])\r\nas\r\n(\r\n    select distinct D.[Source], D.[Dependent]\r\n    from Dependents as D\r\n),\r\nDependentCount([Source], [DependentsCount])\r\nas\r\n(\r\n  select D.[Source] as [Source],\r\n         count(*) as [DependentsCount]\r\n  from DistinctDependents as D\r\n  group by D.[Source]\r\n)\r\nselect S.name as [Schema],\r\n       T.name as [Table],\r\n       T.object_id as [Object],\r\n       coalesce(DC.[DependentsCount], 0) AS [DependentsCount]\r\nfrom sys.schemas as S\r\n     inner join sys.tables as T on T.schema_id = S.schema_id\r\n     left outer join DependentCount as DC on DC.[Source] = T.object_id\r\norder by [DependentsCount], [Schema], [Table]\r\n";
					tableListCommand.CommandType = CommandType.Text;
					tableListCommand.CommandTimeout = 60;
					using (SqlDataReader tableListReader = this.m_sqlSession.ExecuteReader(tableListCommand, CommandBehavior.SequentialAccess))
					{
						while (tableListReader.Read())
						{
							string tableSchema = tableListReader.GetString(0);
							string tableName = tableListReader.GetString(1);
							int tableId = tableListReader.GetInt32(2);
							yield return new Tuple<string, string, int>(tableSchema, tableName, tableId);
						}
					}
				}
				yield break;
			}

			// Token: 0x06005661 RID: 22113 RVA: 0x0029CF58 File Offset: 0x0029B158
			public IEnumerable<int> GetTablesForSequentialCopy()
			{
				using (SqlCommand tableListCommand = new SqlCommand())
				{
					tableListCommand.CommandText = "\r\nselect \r\n    distinct(t.object_id) as referenced_table_objectid\r\nfrom sys.indexes i \r\n    inner join sys.views v on v.object_id = i.object_id\r\n    inner join sys.sql_expression_dependencies d on d.referencing_id = v.object_id\r\n    inner join sys.tables t on t.object_id = d.referenced_id\r\nwhere i.type = 1 and d.referenced_minor_id = 0\r\n";
					tableListCommand.CommandType = CommandType.Text;
					tableListCommand.CommandTimeout = 60;
					using (SqlDataReader tableListReader = this.m_sqlSession.ExecuteReader(tableListCommand, CommandBehavior.SequentialAccess))
					{
						while (tableListReader.Read())
						{
							int tableId = tableListReader.GetInt32(0);
							yield return tableId;
						}
					}
				}
				yield break;
			}

			// Token: 0x06005662 RID: 22114 RVA: 0x0029D1E0 File Offset: 0x0029B3E0
			public IEnumerable<Tuple<int, string, int>> GetColumns()
			{
				using (SqlCommand columnListCommand = new SqlCommand())
				{
					columnListCommand.CommandText = "\r\ndeclare @timestamp_user_type_id int;\r\nselect @timestamp_user_type_id = user_type_id from sys.types where name = 'timestamp';\r\n\r\nwith ColumnSetTables ([TableId])\r\nas\r\n(\r\n  select T.object_id as [TableId]\r\n  from sys.tables as T\r\n  where exists (select *\r\n                from sys.columns as C\r\n                where C.object_id = T.object_id and\r\n                      C.is_column_set = 1)\r\n),\r\nNonColumnSetTables ([TableId])\r\nas\r\n(\r\n  select T.object_id as [TableId]\r\n  from sys.tables as T\r\n  except\r\n  select CST.[TableId]\r\n  from ColumnSetTables as CST\r\n)\r\nselect C.object_id as [TableId],\r\n       C.name as [Column],\r\n       C.column_id as [ColumnId]\r\nfrom ColumnSetTables as CST\r\n     inner join sys.columns as C on C.object_id = CST.[TableId]\r\nwhere C.is_sparse = 0 and\r\n      C.is_computed = 0 and\r\n      C.user_type_id != @timestamp_user_type_id\r\nunion all\r\nselect C.object_id as [TableId],\r\n       C.name as [Column],\r\n       C.column_id as [ColumnId]\r\nfrom NonColumnSetTables as NCST\r\n     inner join sys.columns as C on C.object_id = NCST.[TableId]\r\nwhere C.is_column_set = 0 and\r\n      C.is_computed = 0 and\r\n      C.user_type_id != @timestamp_user_type_id\r\norder by [TableId], [ColumnId]\r\n";
					columnListCommand.CommandType = CommandType.Text;
					columnListCommand.CommandTimeout = 60;
					using (SqlDataReader columnListReader = this.m_sqlSession.ExecuteReader(columnListCommand, CommandBehavior.SequentialAccess))
					{
						while (columnListReader.Read())
						{
							int tableId = columnListReader.GetInt32(0);
							string columnName = columnListReader.GetString(1);
							int columnId = columnListReader.GetInt32(2);
							Tuple<int, string, int> column = new Tuple<int, string, int>(tableId, columnName, columnId);
							yield return column;
						}
					}
				}
				yield break;
			}

			// Token: 0x06005663 RID: 22115 RVA: 0x0029D488 File Offset: 0x0029B688
			public IEnumerable<Tuple<string, string, string, string>> GetDatabaseObjects()
			{
				using (SqlCommand databaseObjectsListCommand = new SqlCommand())
				{
					databaseObjectsListCommand.CommandText = "\r\nselect\r\n    schema_name(o.schema_id) as schemaname,\r\n    object_name(o.object_id) as objectname,\r\n    o.type_desc as type_desc,\r\n    sm.definition as definition\r\nfrom sys.sql_modules sm\r\n    inner join sys.objects o on o.object_id = sm.object_id\r\nwhere not (schema_name(o.schema_id) = 'dbo' and object_name(o.object_id) in ('syscolumns', 'sysindexes', 'sysobjects', 'systypes')) and\r\n    o.is_ms_shipped = 0;\r\n";
					databaseObjectsListCommand.CommandType = CommandType.Text;
					databaseObjectsListCommand.CommandTimeout = 60;
					using (SqlDataReader databaseObjectsListReader = this.m_sqlSession.ExecuteReader(databaseObjectsListCommand, CommandBehavior.SequentialAccess))
					{
						while (databaseObjectsListReader.Read())
						{
							string schemaName = databaseObjectsListReader.GetString(0);
							string objectName = databaseObjectsListReader.GetString(1);
							string typeDescription = databaseObjectsListReader.GetString(2);
							string definition = databaseObjectsListReader.GetString(3);
							Tuple<string, string, string, string> databaseObjectInfo = Tuple.Create<string, string, string, string>(schemaName, objectName, typeDescription, definition);
							yield return databaseObjectInfo;
						}
					}
				}
				yield break;
			}

			// Token: 0x06005664 RID: 22116 RVA: 0x0029D748 File Offset: 0x0029B948
			public IEnumerable<Tuple<string, string, string, string, string>> GetDatabasePermissions()
			{
				using (SqlCommand databasePermissionsCommand = new SqlCommand())
				{
					databasePermissionsCommand.CommandText = "\r\nselect\r\n    schema_name(o.schema_id) as object_schemaname,\r\n    object_name(o.object_id) as object_name,\r\n    dp.name as principal_name,\r\n    p.permission_name as permission_name,\r\n    p.state_desc as state_desc\r\nfrom sys.database_permissions p \r\ninner join sys.objects o on o.object_id = p.major_id\r\ninner join sys.database_principals dp on dp.principal_id = p.grantee_principal_id\r\nwhere o.is_ms_shipped = 0;\r\n";
					databasePermissionsCommand.CommandType = CommandType.Text;
					databasePermissionsCommand.CommandTimeout = 60;
					using (SqlDataReader databasePermissionsReader = this.m_sqlSession.ExecuteReader(databasePermissionsCommand, CommandBehavior.SequentialAccess))
					{
						while (databasePermissionsReader.Read())
						{
							string schemaName = databasePermissionsReader.GetString(0);
							string objectName = databasePermissionsReader.GetString(1);
							string permissionName = databasePermissionsReader.GetString(2);
							string state = databasePermissionsReader.GetString(3);
							string principalName = databasePermissionsReader.GetString(4);
							Tuple<string, string, string, string, string> databasePermissionInfo = Tuple.Create<string, string, string, string, string>(schemaName, objectName, permissionName, state, principalName);
							yield return databasePermissionInfo;
						}
					}
				}
				yield break;
			}

			// Token: 0x06005665 RID: 22117 RVA: 0x0029D768 File Offset: 0x0029B968
			public void DisableIndexes()
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = "\r\nset nocount on;\r\n\r\ndeclare indexCursor cursor local fast_forward for\r\n  select S.name as [Schema],\r\n         T.name as [Table],\r\n         I.name as [Index],\r\n         I.is_disabled as [IsDisabled]\r\n  from sys.schemas as S\r\n       inner join sys.tables as T on T.schema_id = S.schema_id\r\n       inner join sys.indexes as I on I.object_id = T.object_id\r\n  where I.type not in (0, 1) -- Heaps and clustered indexes.\r\n  order by [Schema], [Table], [Index];\r\n\r\nopen indexCursor;\r\n\r\ndeclare @schema sysname;\r\ndeclare @table sysname;\r\ndeclare @index sysname;\r\ndeclare @isDisabled bit;\r\n\r\nfetch indexCursor\r\n  into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\n\r\nwhile @@fetch_status = 0\r\nbegin\r\n  declare @errorMessage nvarchar(max);\r\n  declare @script nvarchar(max) = N'alter index ' +\r\n                                  quotename(@index) +\r\n                                  N' on ' +\r\n                                  quotename(@schema) +\r\n                                  N'.' +\r\n                                  quotename(@table) +\r\n                                  N' disable';\r\n\r\n  execute(@script);\r\n\r\n  fetch indexCursor\r\n    into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\nend;\r\n\r\nclose indexCursor;\r\ndeallocate indexCursor;\r\n";
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandTimeout = 300;
					this.m_sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}

			// Token: 0x06005666 RID: 22118 RVA: 0x0029D7C4 File Offset: 0x0029B9C4
			public void EnableIndexes()
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = "\r\nset nocount on;\r\n\r\ndeclare indexCursor cursor local fast_forward for\r\n  select S.name as [Schema],\r\n         T.name as [Table],\r\n         I.name as [Index],\r\n         I.is_disabled as [IsDisabled]\r\n  from sys.schemas as S\r\n       inner join sys.tables as T on T.schema_id = S.schema_id\r\n       inner join sys.indexes as I on I.object_id = T.object_id\r\n  where I.type not in (0, 1) -- Heaps and clustered indexes.\r\n  order by [Schema], [Table], [Index];\r\n\r\nopen indexCursor;\r\n\r\ndeclare @schema sysname;\r\ndeclare @table sysname;\r\ndeclare @index sysname;\r\ndeclare @isDisabled bit;\r\n\r\nfetch indexCursor\r\n  into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\n\r\nwhile @@fetch_status = 0\r\nbegin\r\n  declare @errorMessage nvarchar(max);\r\n  declare @script nvarchar(max) = N'alter index ' +\r\n                                  quotename(@index) +\r\n                                  N' on ' +\r\n                                  quotename(@schema) +\r\n                                  N'.' +\r\n                                  quotename(@table) +\r\n                                  N' rebuild with (online = off)';\r\n\r\n  execute(@script);\r\n\r\n  fetch indexCursor\r\n    into @schema,\r\n       @table,\r\n       @index,\r\n       @isDisabled;\r\nend;\r\n\r\nclose indexCursor;\r\ndeallocate indexCursor;\r\n";
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandTimeout = 0;
					this.m_sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}

			// Token: 0x06005667 RID: 22119 RVA: 0x0029D81C File Offset: 0x0029BA1C
			public void CleanTables()
			{
				using (new SPMonitoredScope("cleaning tables"))
				{
					using (SqlCommand sqlCommand = new SqlCommand())
					{
						sqlCommand.CommandText = "\r\nset nocount on;\r\n\r\ndeclare dcursor cursor local fast_forward for\r\n    with Dependents([Source], [Dependent], [Depth])\r\n    as\r\n    (\r\n      select FK.referenced_object_id as [Source],\r\n             FK.parent_object_id as [Dependent],\r\n             0 as [Depth]\r\n      from sys.foreign_keys as FK\r\n      where FK.referenced_object_id  <> FK.parent_object_id \r\n      union all\r\n      select D.[Source] as [Source],\r\n             FK.parent_object_id as [Dependent],\r\n             D.[Depth] + 1 as [Depth]\r\n      from Dependents as D\r\n           inner join sys.foreign_keys as FK on FK.referenced_object_id = D.[Dependent]\r\n      where D.[Source] <> FK.parent_object_id and\r\n            FK.referenced_object_id  <> FK.parent_object_id and\r\n            D.[Depth] < 5\r\n    ),\r\n    DistinctDependents([Source], [Dependent])\r\n    as\r\n    (\r\n        select distinct D.[Source], D.[Dependent]\r\n        from Dependents as D\r\n    ),\r\n    DependentCount([Source], [DependentsCount])\r\n    as\r\n    (\r\n      select D.[Source] as [Source],\r\n             count(*) as [DependentsCount]\r\n      from DistinctDependents as D\r\n      group by D.[Source]\r\n    )\r\n    select S.name as [Schema],\r\n           T.name as [Table],\r\n           T.object_id as [Object],\r\n           coalesce(DC.[DependentsCount], 0) AS [DependentsCount]\r\n    from sys.schemas as S\r\n         inner join sys.tables as T on T.schema_id = S.schema_id\r\n         left outer join DependentCount as DC on DC.[Source] = T.object_id\r\n    order by [DependentsCount], [Schema], [Table];\r\n\r\nopen dcursor;\r\n\r\ndeclare @schema sysname;\r\ndeclare @table sysname;\r\ndeclare @objectid int;\r\ndeclare @dependentcount int;\r\n\r\nfetch dcursor into\r\n    @schema,\r\n    @table,\r\n    @objectid,\r\n    @dependentcount;\r\n    \r\nwhile @@FETCH_STATUS = 0\r\nbegin\r\n    declare @quotedTableName nvarchar(max) = quotename(@schema) + N'.' + quotename(@table);\r\n    declare @script nvarchar(max) = N'\r\n    begin try\r\n        truncate table ' + @quotedTableName + N';\r\n    end try\r\n    begin catch\r\n        while exists (select * from ' + @quotedTableName + N')\r\n        begin\r\n            delete top(10000) from ' + @quotedTableName + N' with (tablockx);\r\n        end;\r\n    end catch;'\r\n    \r\n    if (@quotedTableName != '[dbo].[Versions]')\r\n    begin\r\n        execute(@script);\r\n        print N'cleaned table ' + @quotedTableName\r\n    end\r\n    else\r\n    begin\r\n        print N'ignored table ' + @quotedTableName\r\n    end\r\n    \r\n    fetch dcursor into\r\n        @schema,\r\n        @table,\r\n        @objectid,\r\n        @dependentcount;\r\nend;\r\n\r\nclose dcursor;\r\ndeallocate dcursor;\r\n";
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.CommandTimeout = 300;
						this.m_sqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
			}

			// Token: 0x06005668 RID: 22120 RVA: 0x0029D898 File Offset: 0x0029BA98
			public DbDataReader ReadTable(IEnumerable<string> columns, string tableName)
			{
				string text = string.Join(", ", columns);
				if (!string.IsNullOrEmpty(text))
				{
					SqlCommand sqlCommand = new SqlCommand();
					sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "select {0} from {1}", new object[] { text, tableName });
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandTimeout = 0;
					return this.m_sqlSession.ExecuteReader(sqlCommand);
				}
				string text2 = string.Format(CultureInfo.InvariantCulture, "no columns specified for table {0}", new object[] { tableName });
				ULS.SendTraceTag(8180232U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, text2);
				throw new InvalidOperationException(text2);
			}

			// Token: 0x17001811 RID: 6161
			// (get) Token: 0x06005669 RID: 22121 RVA: 0x0029D93C File Offset: 0x0029BB3C
			public string ConnectionString
			{
				get
				{
					return this.m_sqlSession.ConnectionString;
				}
			}

			// Token: 0x0600566A RID: 22122 RVA: 0x0029D998 File Offset: 0x0029BB98
			public void WriteTable(string sourceTableName, DbDataReader sourceTableReader, IEnumerable<string> columnNames, string targetConnectionString)
			{
				using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(targetConnectionString, SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.TableLock | SqlBulkCopyOptions.KeepNulls | SqlBulkCopyOptions.UseInternalTransaction))
				{
					sqlBulkCopy.DestinationTableName = sourceTableName;
					sqlBulkCopy.EnableStreaming = true;
					sqlBulkCopy.BulkCopyTimeout = 0;
					sqlBulkCopy.NotifyAfter = 10000;
					sqlBulkCopy.SqlRowsCopied += delegate(object sender, SqlRowsCopiedEventArgs e)
					{
						ULS.SendTraceTag(8180233U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "copied {0} rows of table {1}", new object[] { e.RowsCopied, sourceTableName });
					};
					foreach (string text in columnNames)
					{
						sqlBulkCopy.ColumnMappings.Add(new SqlBulkCopyColumnMapping(text, text));
					}
					sqlBulkCopy.WriteToServer(sourceTableReader);
				}
			}

			// Token: 0x0600566B RID: 22123 RVA: 0x0029DA68 File Offset: 0x0029BC68
			public int Checksum(IEnumerable<string> columns, string tableName)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "\r\nselect checksum_agg(binary_checksum({0})) as checksum from {1}\r\n", new object[]
				{
					string.Join(",", columns),
					tableName
				});
				int num;
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = text;
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandTimeout = 0;
					num = Convert.ToInt32(this.m_sqlSession.ExecuteScalar(sqlCommand), CultureInfo.InvariantCulture);
				}
				return num;
			}

			// Token: 0x0600566C RID: 22124 RVA: 0x0029DAF0 File Offset: 0x0029BCF0
			public DbDataReader ChecksumResults()
			{
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandText = "\r\ndeclare @timestamp_user_type_id int;\r\nselect @timestamp_user_type_id = user_type_id from sys.types where name = 'timestamp';\r\n\r\ndeclare tableCursor cursor local fast_forward for\r\n    with ColumnSetTables ([TableId])\r\n    as\r\n    (\r\n      select T.object_id as [TableId]\r\n      from sys.tables as T\r\n      where exists (select *\r\n                    from sys.columns as C\r\n                    where C.object_id = T.object_id and\r\n                          C.is_column_set = 1)\r\n    ),\r\n    NonColumnSetTables ([TableId])\r\n    as\r\n    (\r\n      select T.object_id as [TableId]\r\n      from sys.tables as T\r\n      except\r\n      select CST.[TableId]\r\n      from ColumnSetTables as CST\r\n    ),\r\n    ColumnTables ([TableId], [ColumnName], [ColumnId])\r\n    as\r\n    (\r\n        select C.object_id as [TableId],\r\n               C.name as [ColumnName],\r\n               C.column_id as [ColumnId]\r\n        from ColumnSetTables as CST\r\n             inner join sys.columns as C on C.object_id = CST.[TableId]\r\n        where C.is_sparse = 0 and\r\n              C.is_computed = 0 and\r\n              C.user_type_id != @timestamp_user_type_id\r\n        union all\r\n        select C.object_id as [TableId],\r\n               C.name as [ColumnName],\r\n               C.column_id as [ColumnId]\r\n        from NonColumnSetTables as NCST\r\n             inner join sys.columns as C on C.object_id = NCST.[TableId]\r\n        where C.is_column_set = 0 and\r\n              C.is_computed = 0 and\r\n              C.user_type_id != @timestamp_user_type_id\r\n    ),\r\n    AllTables ([SchemaName], [TableName], [TableId])\r\n    as\r\n    (\r\n        select\r\n            s.name as [SchemaName],\r\n            t.name as [TableName],\r\n            t.object_id as [TableId]\r\n        from sys.tables t\r\n            inner join sys.schemas s on t.schema_id = s.schema_id\r\n    ),\r\n    AllTablesCsvColumns ([TableId], [QuotedTableName], [CsvColumns])\r\n    as\r\n    (\r\n        select\r\n            AT.TableId as [TableId], \r\n            quotename(AT.SchemaName) + '.' + quotename(AT.TableName) as [QuotedTableName],\r\n            stuff((\r\n                select ',[' +CT.[ColumnName] + ']'  from ColumnTables CT\r\n                where CT.TableId = AT.TableId order by CT.ColumnName FOR XML PATH('')), 1, 1, '') as [CsvColumns]\r\n        from AllTables AT\r\n    ),\r\n    AllTablesChecksumQuery ([TableId], [QuotedTableName], [ChecksumQuery])\r\n    as\r\n    (\r\n        select\r\n            [TableId] as [TableId],\r\n            [QuotedTableName] as [QuotedTableName],\r\n            N'select ' + cast([TableId] as nvarchar(max)) + ', ''' + [QuotedTableName] + ''', count(1), checksum_agg(binary_checksum(' + [CsvColumns] + N')) as checksum from ' + [QuotedTableName] collate database_default\r\n        from\r\n            AllTablesCsvColumns        \r\n    )\r\n    select [TableId], [QuotedTableName], [ChecksumQuery] from AllTablesChecksumQuery;\r\n\r\n\r\nopen tableCursor;\r\ndeclare @tableid int;\r\ndeclare @quotedtablename nvarchar(max);\r\ndeclare @checksumquery nvarchar(max);\r\ndeclare @results table ([TableId] int, [QuotedTableName] nvarchar(max), [RowCount] int, [Checksum] int);\r\n\r\nfetch tableCursor into @tableid, @quotedtablename, @checksumquery;\r\nwhile @@fetch_status = 0\r\nbegin\r\n    insert into @results execute(@checksumquery);\r\n    --execute(@checksumquery);\r\n    fetch tableCursor into @tableid, @quotedtablename, @checksumquery;\r\nend;\r\nclose tableCursor;\r\ndeallocate tableCursor;\r\n\r\nselect * from @results order by [QuotedTableName];\r\n";
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandTimeout = 0;
				return this.m_sqlSession.ExecuteReader(sqlCommand);
			}

			// Token: 0x0600566D RID: 22125 RVA: 0x0029DB2C File Offset: 0x0029BD2C
			public void DisableForeignKeyConstraints()
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = "\r\ndeclare foreignKeyConstraintsCursor cursor local fast_forward for\r\nselect fk.name, SCHEMA_NAME(o.schema_id), OBJECT_NAME(fk.parent_object_id) from sys.foreign_keys fk\r\n    inner join sys.objects o on fk.parent_object_id = o.object_id\r\n    where fk.is_disabled = 0;\r\nopen foreignKeyConstraintsCursor;\r\n\r\ndeclare @constraintName sysname;\r\ndeclare @schemaName sysname;\r\ndeclare @tableName sysname;\r\ndeclare @script nvarchar(max);\r\n\r\nfetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nwhile @@fetch_status = 0\r\nbegin\r\n    set @script = 'alter table ' + quotename(@schemaName) + '.' + quotename(@tableName) + ' nocheck constraint ' + quotename(@constraintName);\r\n    execute(@script);\r\n    fetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nend;\r\n\r\nclose foreignKeyConstraintsCursor;\r\ndeallocate foreignKeyConstraintsCursor;\r\n";
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandTimeout = 300;
					this.m_sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}

			// Token: 0x0600566E RID: 22126 RVA: 0x0029DB88 File Offset: 0x0029BD88
			public void EnableForeignKeyConstraints()
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = "\r\ndeclare foreignKeyConstraintsCursor cursor local fast_forward for\r\nselect fk.name, SCHEMA_NAME(o.schema_id), OBJECT_NAME(fk.parent_object_id) from sys.foreign_keys fk\r\n    inner join sys.objects o on fk.parent_object_id = o.object_id\r\n    where fk.is_disabled = 1;\r\nopen foreignKeyConstraintsCursor;\r\n\r\ndeclare @constraintName sysname;\r\ndeclare @schemaName sysname;\r\ndeclare @tableName sysname;\r\ndeclare @script nvarchar(max);\r\n\r\nfetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nwhile @@fetch_status = 0\r\nbegin\r\n    set @script = 'alter table ' + quotename(@schemaName) + '.' + quotename(@tableName) + ' check constraint ' + quotename(@constraintName);\r\n    execute(@script);\r\n    fetch foreignKeyConstraintsCursor into @constraintName, @schemaName, @tableName\r\nend;\r\n\r\nclose foreignKeyConstraintsCursor;\r\ndeallocate foreignKeyConstraintsCursor;\r\n";
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandTimeout = 300;
					this.m_sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}

			// Token: 0x040034A4 RID: 13476
			private SqlSession m_sqlSession;
		}

		// Token: 0x02000835 RID: 2101
		private class SchemaComparisonResult : ISchemaComparisonResult
		{
			// Token: 0x0600566F RID: 22127 RVA: 0x0029DBE4 File Offset: 0x0029BDE4
			public SchemaComparisonResult(int databaseId, string schemaName, string tableName, string columnName)
			{
				this.DatabaseId = databaseId;
				this.SchemaName = schemaName;
				this.TableName = tableName;
				this.ColumnName = columnName;
			}

			// Token: 0x17001812 RID: 6162
			// (get) Token: 0x06005670 RID: 22128 RVA: 0x0029DC09 File Offset: 0x0029BE09
			// (set) Token: 0x06005671 RID: 22129 RVA: 0x0029DC11 File Offset: 0x0029BE11
			public int DatabaseId { get; set; }

			// Token: 0x17001813 RID: 6163
			// (get) Token: 0x06005672 RID: 22130 RVA: 0x0029DC1A File Offset: 0x0029BE1A
			// (set) Token: 0x06005673 RID: 22131 RVA: 0x0029DC22 File Offset: 0x0029BE22
			public string SchemaName { get; set; }

			// Token: 0x17001814 RID: 6164
			// (get) Token: 0x06005674 RID: 22132 RVA: 0x0029DC2B File Offset: 0x0029BE2B
			// (set) Token: 0x06005675 RID: 22133 RVA: 0x0029DC33 File Offset: 0x0029BE33
			public string TableName { get; set; }

			// Token: 0x17001815 RID: 6165
			// (get) Token: 0x06005676 RID: 22134 RVA: 0x0029DC3C File Offset: 0x0029BE3C
			// (set) Token: 0x06005677 RID: 22135 RVA: 0x0029DC44 File Offset: 0x0029BE44
			public string ColumnName { get; set; }
		}

		// Token: 0x02000836 RID: 2102
		internal class ColumnSchema : IEquatable<SPDatabaseCopy.ColumnSchema>
		{
			// Token: 0x17001816 RID: 6166
			// (get) Token: 0x06005678 RID: 22136 RVA: 0x0029DC4D File Offset: 0x0029BE4D
			// (set) Token: 0x06005679 RID: 22137 RVA: 0x0029DC55 File Offset: 0x0029BE55
			public string Name { get; set; }

			// Token: 0x17001817 RID: 6167
			// (get) Token: 0x0600567A RID: 22138 RVA: 0x0029DC5E File Offset: 0x0029BE5E
			// (set) Token: 0x0600567B RID: 22139 RVA: 0x0029DC66 File Offset: 0x0029BE66
			public int Id { get; set; }

			// Token: 0x17001818 RID: 6168
			// (get) Token: 0x0600567D RID: 22141 RVA: 0x0029DC77 File Offset: 0x0029BE77
			public string QuotedName
			{
				get
				{
					return SPDatabaseCopy.DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(this.Name);
				}
			}

			// Token: 0x0600567E RID: 22142 RVA: 0x0029DC89 File Offset: 0x0029BE89
			public bool Equals(SPDatabaseCopy.ColumnSchema other)
			{
				return other != null && !(this.QuotedName != other.QuotedName);
			}

			// Token: 0x0600567F RID: 22143 RVA: 0x0029DCA6 File Offset: 0x0029BEA6
			public override int GetHashCode()
			{
				return this.Name.GetHashCode();
			}

			// Token: 0x06005680 RID: 22144 RVA: 0x0029DCB3 File Offset: 0x0029BEB3
			public override bool Equals(object other)
			{
				return this.Equals(other as SPDatabaseCopy.ColumnSchema);
			}
		}

		// Token: 0x02000837 RID: 2103
		internal class TableSchema : IEquatable<SPDatabaseCopy.TableSchema>
		{
			// Token: 0x17001819 RID: 6169
			// (get) Token: 0x06005681 RID: 22145 RVA: 0x0029DCC1 File Offset: 0x0029BEC1
			// (set) Token: 0x06005682 RID: 22146 RVA: 0x0029DCC9 File Offset: 0x0029BEC9
			public string SchemaName { get; set; }

			// Token: 0x1700181A RID: 6170
			// (get) Token: 0x06005683 RID: 22147 RVA: 0x0029DCD2 File Offset: 0x0029BED2
			// (set) Token: 0x06005684 RID: 22148 RVA: 0x0029DCDA File Offset: 0x0029BEDA
			public string TableName { get; set; }

			// Token: 0x1700181B RID: 6171
			// (get) Token: 0x06005685 RID: 22149 RVA: 0x0029DCE3 File Offset: 0x0029BEE3
			public ICollection<SPDatabaseCopy.ColumnSchema> Columns
			{
				get
				{
					return this.m_columns;
				}
			}

			// Token: 0x1700181C RID: 6172
			// (get) Token: 0x06005687 RID: 22151 RVA: 0x0029DD03 File Offset: 0x0029BF03
			public string QuotedName
			{
				get
				{
					return SPDatabaseCopy.DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(this.SchemaName) + "." + SPDatabaseCopy.DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(this.TableName);
				}
			}

			// Token: 0x1700181D RID: 6173
			// (get) Token: 0x06005688 RID: 22152 RVA: 0x0029DD2F File Offset: 0x0029BF2F
			public bool IgnoreCopy
			{
				get
				{
					return this.TableName.Equals("Versions", StringComparison.OrdinalIgnoreCase);
				}
			}

			// Token: 0x1700181E RID: 6174
			// (get) Token: 0x06005689 RID: 22153 RVA: 0x0029DD42 File Offset: 0x0029BF42
			// (set) Token: 0x0600568A RID: 22154 RVA: 0x0029DD4A File Offset: 0x0029BF4A
			public bool Copied { get; set; }

			// Token: 0x1700181F RID: 6175
			// (get) Token: 0x0600568B RID: 22155 RVA: 0x0029DD53 File Offset: 0x0029BF53
			// (set) Token: 0x0600568C RID: 22156 RVA: 0x0029DD5B File Offset: 0x0029BF5B
			public bool Cleaned { get; set; }

			// Token: 0x0600568D RID: 22157 RVA: 0x0029DD64 File Offset: 0x0029BF64
			public bool Equals(SPDatabaseCopy.TableSchema other)
			{
				return other != null && !(this.QuotedName != other.QuotedName) && this.m_columns.SetEquals(other.m_columns);
			}

			// Token: 0x0600568E RID: 22158 RVA: 0x0029DD91 File Offset: 0x0029BF91
			public override bool Equals(object other)
			{
				return this.Equals(other as SPDatabaseCopy.TableSchema);
			}

			// Token: 0x0600568F RID: 22159 RVA: 0x0029DDA8 File Offset: 0x0029BFA8
			public override int GetHashCode()
			{
				int num = this.QuotedName.GetHashCode();
				foreach (SPDatabaseCopy.ColumnSchema columnSchema in this.Columns.OrderBy<SPDatabaseCopy.ColumnSchema, string>((SPDatabaseCopy.ColumnSchema c) => c.Name))
				{
					num ^= columnSchema.GetHashCode();
				}
				return num;
			}

			// Token: 0x040034AB RID: 13483
			private HashSet<SPDatabaseCopy.ColumnSchema> m_columns = new HashSet<SPDatabaseCopy.ColumnSchema>(SPDatabaseCopy.TableSchema.s_equalityComparer);

			// Token: 0x040034AC RID: 13484
			private static SPDatabaseCopy.TableSchema.ColumnSchemaEqualityComparer s_equalityComparer = new SPDatabaseCopy.TableSchema.ColumnSchemaEqualityComparer();

			// Token: 0x02000838 RID: 2104
			private class ColumnSchemaEqualityComparer : IEqualityComparer<SPDatabaseCopy.ColumnSchema>
			{
				// Token: 0x06005692 RID: 22162 RVA: 0x0029DE34 File Offset: 0x0029C034
				public bool Equals(SPDatabaseCopy.ColumnSchema c1, SPDatabaseCopy.ColumnSchema c2)
				{
					return c1.Equals(c2);
				}

				// Token: 0x06005693 RID: 22163 RVA: 0x0029DE3D File Offset: 0x0029C03D
				public int GetHashCode(SPDatabaseCopy.ColumnSchema c)
				{
					return c.GetHashCode();
				}
			}
		}

		// Token: 0x02000839 RID: 2105
		internal class DatabaseObjectSchema : IEquatable<SPDatabaseCopy.DatabaseObjectSchema>
		{
			// Token: 0x06005695 RID: 22165 RVA: 0x0029DE50 File Offset: 0x0029C050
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
				this.SchemaName = databaseObjectInfo.Item1;
				this.ObjectName = databaseObjectInfo.Item2;
				this.TypeDescription = databaseObjectInfo.Item3;
				this.DatabaseObjectBody = SPDatabaseCopy.NormalizeDatabaseObjectBody(databaseObjectInfo.Item4);
			}

			// Token: 0x17001820 RID: 6176
			// (get) Token: 0x06005696 RID: 22166 RVA: 0x0029DF06 File Offset: 0x0029C106
			// (set) Token: 0x06005697 RID: 22167 RVA: 0x0029DF0E File Offset: 0x0029C10E
			public string SchemaName { get; private set; }

			// Token: 0x17001821 RID: 6177
			// (get) Token: 0x06005698 RID: 22168 RVA: 0x0029DF17 File Offset: 0x0029C117
			// (set) Token: 0x06005699 RID: 22169 RVA: 0x0029DF1F File Offset: 0x0029C11F
			public string ObjectName { get; private set; }

			// Token: 0x17001822 RID: 6178
			// (get) Token: 0x0600569A RID: 22170 RVA: 0x0029DF28 File Offset: 0x0029C128
			// (set) Token: 0x0600569B RID: 22171 RVA: 0x0029DF30 File Offset: 0x0029C130
			public string TypeDescription { get; private set; }

			// Token: 0x17001823 RID: 6179
			// (get) Token: 0x0600569C RID: 22172 RVA: 0x0029DF39 File Offset: 0x0029C139
			// (set) Token: 0x0600569D RID: 22173 RVA: 0x0029DF41 File Offset: 0x0029C141
			public string DatabaseObjectBody { get; private set; }

			// Token: 0x17001824 RID: 6180
			// (get) Token: 0x0600569E RID: 22174 RVA: 0x0029DF4A File Offset: 0x0029C14A
			public string QuotedName
			{
				get
				{
					return SPDatabaseCopy.DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(this.SchemaName) + "." + SPDatabaseCopy.DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(this.ObjectName);
				}
			}

			// Token: 0x0600569F RID: 22175 RVA: 0x0029DF76 File Offset: 0x0029C176
			public override bool Equals(object other)
			{
				return this.Equals(other as SPDatabaseCopy.DatabaseObjectSchema);
			}

			// Token: 0x060056A0 RID: 22176 RVA: 0x0029DF84 File Offset: 0x0029C184
			public override int GetHashCode()
			{
				return this.DatabaseObjectBody.GetHashCode();
			}

			// Token: 0x060056A1 RID: 22177 RVA: 0x0029DF91 File Offset: 0x0029C191
			public bool Equals(SPDatabaseCopy.DatabaseObjectSchema other)
			{
				return other != null && (object.ReferenceEquals(this, other) || this.DatabaseObjectBody.Equals(other.DatabaseObjectBody));
			}
		}

		// Token: 0x0200083A RID: 2106
		internal class DatabasePermission : IEquatable<SPDatabaseCopy.DatabasePermission>
		{
			// Token: 0x17001825 RID: 6181
			// (get) Token: 0x060056A2 RID: 22178 RVA: 0x0029DFB4 File Offset: 0x0029C1B4
			// (set) Token: 0x060056A3 RID: 22179 RVA: 0x0029DFBC File Offset: 0x0029C1BC
			public string SchemaName { get; private set; }

			// Token: 0x17001826 RID: 6182
			// (get) Token: 0x060056A4 RID: 22180 RVA: 0x0029DFC5 File Offset: 0x0029C1C5
			// (set) Token: 0x060056A5 RID: 22181 RVA: 0x0029DFCD File Offset: 0x0029C1CD
			public string ObjectName { get; private set; }

			// Token: 0x17001827 RID: 6183
			// (get) Token: 0x060056A6 RID: 22182 RVA: 0x0029DFD6 File Offset: 0x0029C1D6
			// (set) Token: 0x060056A7 RID: 22183 RVA: 0x0029DFDE File Offset: 0x0029C1DE
			public string PrincipalName { get; private set; }

			// Token: 0x17001828 RID: 6184
			// (get) Token: 0x060056A8 RID: 22184 RVA: 0x0029DFE7 File Offset: 0x0029C1E7
			// (set) Token: 0x060056A9 RID: 22185 RVA: 0x0029DFEF File Offset: 0x0029C1EF
			public string PermissionName { get; private set; }

			// Token: 0x17001829 RID: 6185
			// (get) Token: 0x060056AA RID: 22186 RVA: 0x0029DFF8 File Offset: 0x0029C1F8
			// (set) Token: 0x060056AB RID: 22187 RVA: 0x0029E000 File Offset: 0x0029C200
			public string State { get; private set; }

			// Token: 0x1700182A RID: 6186
			// (get) Token: 0x060056AC RID: 22188 RVA: 0x0029E009 File Offset: 0x0029C209
			public string QuotedName
			{
				get
				{
					return SPDatabaseCopy.DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(this.SchemaName) + "." + SPDatabaseCopy.DatabaseSchema.s_quotedIdentifierBuilder.QuoteIdentifier(this.ObjectName);
				}
			}

			// Token: 0x060056AD RID: 22189 RVA: 0x0029E038 File Offset: 0x0029C238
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
				this.SchemaName = databasePermissionInfo.Item1;
				this.ObjectName = databasePermissionInfo.Item2;
				this.PrincipalName = databasePermissionInfo.Item3;
				this.PermissionName = databasePermissionInfo.Item4;
				this.State = databasePermissionInfo.Item5;
			}

			// Token: 0x060056AE RID: 22190 RVA: 0x0029E10D File Offset: 0x0029C30D
			public override bool Equals(object other)
			{
				return this.Equals(other as SPDatabaseCopy.DatabasePermission);
			}

			// Token: 0x060056AF RID: 22191 RVA: 0x0029E11C File Offset: 0x0029C31C
			public override int GetHashCode()
			{
				return this.SchemaName.GetHashCode() ^ this.ObjectName.GetHashCode() ^ this.PrincipalName.GetHashCode() ^ this.PermissionName.GetHashCode() ^ this.State.GetHashCode();
			}

			// Token: 0x060056B0 RID: 22192 RVA: 0x0029E168 File Offset: 0x0029C368
			public bool Equals(SPDatabaseCopy.DatabasePermission other)
			{
				return other != null && (object.ReferenceEquals(this, other) || (this.SchemaName.Equals(other.SchemaName) && this.ObjectName.Equals(other.ObjectName) && this.PrincipalName.Equals(other.PrincipalName) && this.PermissionName.Equals(other.PermissionName) && this.State.Equals(other.State)));
			}

			// Token: 0x060056B1 RID: 22193 RVA: 0x0029E1E8 File Offset: 0x0029C3E8
			public override string ToString()
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} {1} on {2} to {3}", new object[] { this.State, this.PermissionName, this.QuotedName, this.PrincipalName });
			}
		}

		// Token: 0x0200083B RID: 2107
		internal class DatabaseSchema : IEquatable<SPDatabaseCopy.DatabaseSchema>
		{
			// Token: 0x1700182B RID: 6187
			// (get) Token: 0x060056B2 RID: 22194 RVA: 0x0029E230 File Offset: 0x0029C430
			public IEnumerable<SPDatabaseCopy.DatabaseObjectSchema> DatabaseObjects
			{
				get
				{
					return this.m_databaseObjects;
				}
			}

			// Token: 0x1700182C RID: 6188
			// (get) Token: 0x060056B3 RID: 22195 RVA: 0x0029E238 File Offset: 0x0029C438
			public IEnumerable<SPDatabaseCopy.DatabasePermission> DatabasePermissions
			{
				get
				{
					return this.m_databasePermissions;
				}
			}

			// Token: 0x1700182D RID: 6189
			// (get) Token: 0x060056B4 RID: 22196 RVA: 0x0029E240 File Offset: 0x0029C440
			public IEnumerable<SPDatabaseCopy.TableSchema> TablesByDependenciesAscending
			{
				get
				{
					return this.m_tablesByDependenciesAscending;
				}
			}

			// Token: 0x060056B5 RID: 22197 RVA: 0x0029E248 File Offset: 0x0029C448
			public DatabaseSchema(ISPDatabaseCopyDBHelper dbHelper, bool compareDatabaseObjects)
			{
				this.m_dbHelper = dbHelper;
				this.m_compareDatabaseObjects = compareDatabaseObjects;
			}

			// Token: 0x060056B6 RID: 22198 RVA: 0x0029E2D0 File Offset: 0x0029C4D0
			public void Initialize()
			{
				IEnumerable<Tuple<string, string, int>> tablesByDependenciesAscending = this.m_dbHelper.GetTablesByDependenciesAscending();
				foreach (Tuple<string, string, int> tuple in tablesByDependenciesAscending)
				{
					string item = tuple.Item1;
					string item2 = tuple.Item2;
					int item3 = tuple.Item3;
					SPDatabaseCopy.TableSchema tableSchema = new SPDatabaseCopy.TableSchema
					{
						SchemaName = item,
						TableName = item2
					};
					this.m_tablesByTableId.Add(item3, tableSchema);
					this.m_tablesByDependenciesAscending.Add(tableSchema);
				}
				ULS.SendTraceTag(8180234U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of table names");
				HashSet<int> hashSet = new HashSet<int>(this.m_dbHelper.GetTablesForSequentialCopy());
				IEnumerable<Tuple<string, string, int>> tablesBySizeDescending = this.m_dbHelper.GetTablesBySizeDescending();
				foreach (Tuple<string, string, int> tuple2 in tablesBySizeDescending)
				{
					int item4 = tuple2.Item3;
					SPDatabaseCopy.TableSchema tableSchema2 = this.m_tablesByTableId[item4];
					this.m_tablesBySizeDescending.Add(tableSchema2);
					if (hashSet.Contains(item4))
					{
						this.m_tablesForSequentialCopy.Add(tableSchema2);
					}
					else
					{
						this.m_tablesForParallelCopy.Add(tableSchema2);
					}
				}
				IEnumerable<Tuple<int, string, int>> columns = this.m_dbHelper.GetColumns();
				foreach (Tuple<int, string, int> tuple3 in columns)
				{
					int item5 = tuple3.Item1;
					string item6 = tuple3.Item2;
					int item7 = tuple3.Item3;
					SPDatabaseCopy.TableSchema tableSchema3;
					if (!this.m_tablesByTableId.TryGetValue(item5, out tableSchema3))
					{
						throw new InvalidOperationException("Column with unknown table object ID.");
					}
					SPDatabaseCopy.ColumnSchema columnSchema = new SPDatabaseCopy.ColumnSchema
					{
						Name = item6,
						Id = item7
					};
					tableSchema3.Columns.Add(columnSchema);
				}
				ULS.SendTraceTag(8180235U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of column names");
				foreach (SPDatabaseCopy.TableSchema tableSchema4 in this.m_tablesByDependenciesAscending)
				{
					this.m_tables.Add(tableSchema4);
				}
				if (this.m_compareDatabaseObjects)
				{
					IEnumerable<Tuple<string, string, string, string>> databaseObjects = this.m_dbHelper.GetDatabaseObjects();
					foreach (Tuple<string, string, string, string> tuple4 in databaseObjects)
					{
						SPDatabaseCopy.DatabaseObjectSchema databaseObjectSchema = new SPDatabaseCopy.DatabaseObjectSchema(tuple4);
						this.m_databaseObjects.Add(databaseObjectSchema);
					}
					ULS.SendTraceTag(18092875U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of {0} database objects", new object[] { this.m_databaseObjects.Count });
					IEnumerable<Tuple<string, string, string, string, string>> databasePermissions = this.m_dbHelper.GetDatabasePermissions();
					foreach (Tuple<string, string, string, string, string> tuple5 in databasePermissions)
					{
						SPDatabaseCopy.DatabasePermission databasePermission = new SPDatabaseCopy.DatabasePermission(tuple5);
						this.m_databasePermissions.Add(databasePermission);
					}
					ULS.SendTraceTag(18092876U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "obtained a list of {0} database permission objects", new object[] { this.m_databasePermissions.Count });
				}
			}

			// Token: 0x060056B7 RID: 22199 RVA: 0x0029E65C File Offset: 0x0029C85C
			public void DisableIndexes()
			{
				this.m_dbHelper.DisableIndexes();
			}

			// Token: 0x060056B8 RID: 22200 RVA: 0x0029E669 File Offset: 0x0029C869
			public void EnableIndexes()
			{
				this.m_dbHelper.EnableIndexes();
			}

			// Token: 0x060056B9 RID: 22201 RVA: 0x0029E676 File Offset: 0x0029C876
			public void DisableForeignKeyConstraints()
			{
				this.m_dbHelper.DisableForeignKeyConstraints();
			}

			// Token: 0x060056BA RID: 22202 RVA: 0x0029E683 File Offset: 0x0029C883
			public void EnableForeignKeyConstraints()
			{
				this.m_dbHelper.EnableForeignKeyConstraints();
			}

			// Token: 0x060056BB RID: 22203 RVA: 0x0029E69C File Offset: 0x0029C89C
			public void CleanTables()
			{
				IEnumerable<SPDatabaseCopy.TableSchema> enumerable = this.TablesByDependenciesAscending.Where<SPDatabaseCopy.TableSchema>((SPDatabaseCopy.TableSchema table) => !table.IgnoreCopy);
				this.m_dbHelper.CleanTables();
				foreach (SPDatabaseCopy.TableSchema tableSchema in enumerable)
				{
					tableSchema.Cleaned = true;
				}
			}

			// Token: 0x060056BC RID: 22204 RVA: 0x0029EB94 File Offset: 0x0029CD94
			public void Copy(SPDatabaseCopy.DatabaseSchema targetDatabase, bool useParallelCopy, bool validateChecksumOOB)
			{
				SPDatabaseCopy.DatabaseSchema.<>c__DisplayClass55 CS$<>8__locals1 = new SPDatabaseCopy.DatabaseSchema.<>c__DisplayClass55();
				CS$<>8__locals1.targetDatabase = targetDatabase;
				CS$<>8__locals1.validateChecksumOOB = validateChecksumOOB;
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.correlationId = ULS.CorrelationGetVisibleID();
				CancellationTokenSource cts;
				CS$<>8__locals1.tableCopyAction = delegate(SPDatabaseCopy.TableSchema table, CancellationTokenSource cts)
				{
					ULS.CorrelationStart(CS$<>8__locals1.correlationId);
					if (cts.Token.IsCancellationRequested)
					{
						ULS.SendTraceTag(17379907U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "cancellation requested on copy table action, returning");
						return;
					}
					try
					{
						using (new SPMonitoredScope("copying data for table: " + table.QuotedName, TraceSeverity.Medium, null))
						{
							if (!table.IgnoreCopy && table.Columns.Any<SPDatabaseCopy.ColumnSchema>())
							{
								IEnumerable<string> columnNames = table.Columns.Select<SPDatabaseCopy.ColumnSchema, string>((SPDatabaseCopy.ColumnSchema column) => column.QuotedName);
								using (DbDataReader dbDataReader = CS$<>8__locals1.<>4__this.m_dbHelper.ReadTable(columnNames, table.QuotedName))
								{
									if (dbDataReader.HasRows)
									{
										CS$<>8__locals1.<>4__this.m_dbHelper.WriteTable(table.QuotedName, dbDataReader, columnNames, CS$<>8__locals1.targetDatabase.m_dbHelper.ConnectionString);
										ULS.SendTraceTag(8180236U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "completed copy data of table {0}", new object[] { table.QuotedName });
										if (!CS$<>8__locals1.validateChecksumOOB)
										{
											int sourceTableChecksum = 0;
											int targetTableChecksum = 1;
											Parallel.Invoke(new Action[]
											{
												delegate
												{
													ULS.CorrelationStart(CS$<>8__locals1.correlationId);
													sourceTableChecksum = CS$<>8__locals1.<>4__this.m_dbHelper.Checksum(columnNames, table.QuotedName);
												},
												delegate
												{
													ULS.CorrelationStart(CS$<>8__locals1.correlationId);
													targetTableChecksum = CS$<>8__locals1.targetDatabase.m_dbHelper.Checksum(columnNames, table.QuotedName);
												}
											});
											if (sourceTableChecksum != targetTableChecksum)
											{
												string text = string.Format(CultureInfo.InvariantCulture, "source table checksum {0} was not equal to target table checksum {1} for table {2}", new object[] { sourceTableChecksum, targetTableChecksum, table.QuotedName });
												ULS.SendTraceTag(9246688U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, text);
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
						cts.Cancel();
						throw;
					}
				};
				using (CancellationTokenSource cts = new CancellationTokenSource())
				{
					if (useParallelCopy)
					{
						ParallelOptions parallelOptions = new ParallelOptions();
						parallelOptions.CancellationToken = cts.Token;
						parallelOptions.MaxDegreeOfParallelism = Environment.ProcessorCount;
						Action[] array = new Action[2];
						array[0] = delegate
						{
							OrderablePartitioner<SPDatabaseCopy.TableSchema> orderablePartitioner = Partitioner.Create<SPDatabaseCopy.TableSchema>(CS$<>8__locals1.<>4__this.m_tablesForParallelCopy, EnumerablePartitionerOptions.NoBuffering);
							Parallel.ForEach<SPDatabaseCopy.TableSchema>(orderablePartitioner, parallelOptions, delegate(SPDatabaseCopy.TableSchema table)
							{
								CS$<>8__locals1.tableCopyAction(table, cts);
							});
						};
						array[1] = delegate
						{
							ULS.CorrelationStart(CS$<>8__locals1.correlationId);
							foreach (SPDatabaseCopy.TableSchema tableSchema3 in CS$<>8__locals1.<>4__this.m_tablesForSequentialCopy)
							{
								CS$<>8__locals1.tableCopyAction(tableSchema3, cts);
							}
						};
						Parallel.Invoke(array);
					}
					else
					{
						foreach (SPDatabaseCopy.TableSchema tableSchema in this.m_tablesByDependenciesAscending)
						{
							CS$<>8__locals1.tableCopyAction(tableSchema, cts);
						}
					}
				}
				foreach (SPDatabaseCopy.TableSchema tableSchema2 in this.m_tablesByDependenciesAscending)
				{
					if (!tableSchema2.IgnoreCopy && !tableSchema2.Copied)
					{
						throw new InvalidOperationException("table was not copied: " + tableSchema2.QuotedName);
					}
				}
			}

			// Token: 0x060056BD RID: 22205 RVA: 0x0029EE98 File Offset: 0x0029D098
			public void ValidateChecksums(SPDatabaseCopy.DatabaseSchema targetDatabase)
			{
				Func<ISPDatabaseCopyDBHelper, Dictionary<string, Tuple<int, int, int>>> getChecksumResultFunc = delegate(ISPDatabaseCopyDBHelper helper)
				{
					Dictionary<string, Tuple<int, int, int>> dictionary2;
					using (DbDataReader dbDataReader = helper.ChecksumResults())
					{
						Dictionary<string, Tuple<int, int, int>> dictionary = new Dictionary<string, Tuple<int, int, int>>();
						while (dbDataReader.Read())
						{
							int @int = dbDataReader.GetInt32(0);
							string @string = dbDataReader.GetString(1);
							int int2 = dbDataReader.GetInt32(2);
							int num = 0;
							if (int2 != 0)
							{
								num = dbDataReader.GetInt32(3);
							}
							dictionary[@string] = Tuple.Create<int, int, int>(@int, int2, num);
						}
						dictionary2 = dictionary;
					}
					return dictionary2;
				};
				Dictionary<string, Tuple<int, int, int>> checksumByQuotedTableName = null;
				Dictionary<string, Tuple<int, int, int>> otherChecksumByQuotedTableName = null;
				Guid correlationId = ULS.CorrelationGetVisibleID();
				Parallel.Invoke(new Action[]
				{
					delegate
					{
						ULS.CorrelationStart(correlationId);
						using (new SPMonitoredScope("query checksum for source database"))
						{
							checksumByQuotedTableName = getChecksumResultFunc(this.m_dbHelper);
						}
					},
					delegate
					{
						ULS.CorrelationStart(correlationId);
						using (new SPMonitoredScope("query checksum for target database"))
						{
							otherChecksumByQuotedTableName = getChecksumResultFunc(targetDatabase.m_dbHelper);
						}
					}
				});
				foreach (string text in checksumByQuotedTableName.Keys)
				{
					Tuple<int, int, int> tuple = checksumByQuotedTableName[text];
					Tuple<int, int, int> tuple2 = otherChecksumByQuotedTableName[text];
					if (!this.m_tablesByTableId[tuple.Item1].IgnoreCopy)
					{
						if (tuple.Item2 != tuple2.Item2)
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "row count is not equal for table: {0}, source row count {1}, target row count {2}", new object[] { text, tuple.Item2, tuple2.Item2 });
							throw new InvalidOperationException(text2);
						}
						if (tuple.Item3 != tuple2.Item3)
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "checksum is not equal for table: {0}, source checksum {1}, target checksum {2}", new object[] { text, tuple.Item3, tuple2.Item3 });
							throw new InvalidOperationException(text3);
						}
					}
				}
			}

			// Token: 0x060056BE RID: 22206 RVA: 0x0029F058 File Offset: 0x0029D258
			public bool Equals(SPDatabaseCopy.DatabaseSchema other)
			{
				if (other == null)
				{
					return false;
				}
				bool flag = this.m_tables.SetEquals(other.m_tables);
				if (this.m_compareDatabaseObjects)
				{
					bool flag2 = this.m_databaseObjects.SetEquals(other.m_databaseObjects);
					flag = flag && flag2;
					bool flag3 = this.m_databasePermissions.SetEquals(other.m_databasePermissions);
					flag = flag && flag3;
				}
				return flag;
			}

			// Token: 0x060056BF RID: 22207 RVA: 0x0029F0F8 File Offset: 0x0029D2F8
			public override int GetHashCode()
			{
				int num = (from t in this.TablesByDependenciesAscending
					orderby t.QuotedName
					select t.GetHashCode()).Aggregate<int>((int h1, int h2) => h1 ^ h2);
				if (this.m_compareDatabaseObjects)
				{
					num ^= (from s in this.m_databaseObjects
						orderby s.QuotedName
						select s.GetHashCode()).Aggregate<int>((int s1, int s2) => s1 ^ s2);
					num ^= (from p in this.m_databasePermissions
						orderby p.QuotedName
						select p.GetHashCode()).Aggregate<int>((int p1, int p2) => p1 ^ p2);
				}
				return num;
			}

			// Token: 0x060056C0 RID: 22208 RVA: 0x0029F25C File Offset: 0x0029D45C
			public override bool Equals(object other)
			{
				return this.Equals(other as SPDatabaseCopy.DatabaseSchema);
			}

			// Token: 0x040034BB RID: 13499
			internal static SqlCommandBuilder s_quotedIdentifierBuilder = new SqlCommandBuilder();

			// Token: 0x040034BC RID: 13500
			private Dictionary<int, SPDatabaseCopy.TableSchema> m_tablesByTableId = new Dictionary<int, SPDatabaseCopy.TableSchema>();

			// Token: 0x040034BD RID: 13501
			private HashSet<SPDatabaseCopy.TableSchema> m_tables = new HashSet<SPDatabaseCopy.TableSchema>(SPDatabaseCopy.DatabaseSchema.s_equalityComparer);

			// Token: 0x040034BE RID: 13502
			private List<SPDatabaseCopy.TableSchema> m_tablesByDependenciesAscending = new List<SPDatabaseCopy.TableSchema>();

			// Token: 0x040034BF RID: 13503
			private List<SPDatabaseCopy.TableSchema> m_tablesBySizeDescending = new List<SPDatabaseCopy.TableSchema>();

			// Token: 0x040034C0 RID: 13504
			private List<SPDatabaseCopy.TableSchema> m_tablesForSequentialCopy = new List<SPDatabaseCopy.TableSchema>();

			// Token: 0x040034C1 RID: 13505
			private List<SPDatabaseCopy.TableSchema> m_tablesForParallelCopy = new List<SPDatabaseCopy.TableSchema>();

			// Token: 0x040034C2 RID: 13506
			private bool m_compareDatabaseObjects;

			// Token: 0x040034C3 RID: 13507
			private HashSet<SPDatabaseCopy.DatabaseObjectSchema> m_databaseObjects = new HashSet<SPDatabaseCopy.DatabaseObjectSchema>(SPDatabaseCopy.DatabaseSchema.s_databaseObjectEqualityComparer);

			// Token: 0x040034C4 RID: 13508
			private HashSet<SPDatabaseCopy.DatabasePermission> m_databasePermissions = new HashSet<SPDatabaseCopy.DatabasePermission>(SPDatabaseCopy.DatabaseSchema.s_databasePermissionEqualityComparer);

			// Token: 0x040034C5 RID: 13509
			private ISPDatabaseCopyDBHelper m_dbHelper;

			// Token: 0x040034C6 RID: 13510
			private static SPDatabaseCopy.DatabaseSchema.TableSchemaEqualityComparer s_equalityComparer = new SPDatabaseCopy.DatabaseSchema.TableSchemaEqualityComparer();

			// Token: 0x040034C7 RID: 13511
			private static SPDatabaseCopy.DatabaseSchema.DatabaseObjectSchemaEqualityComparer s_databaseObjectEqualityComparer = new SPDatabaseCopy.DatabaseSchema.DatabaseObjectSchemaEqualityComparer();

			// Token: 0x040034C8 RID: 13512
			private static SPDatabaseCopy.DatabaseSchema.DatabasePermissionEqualityComparer s_databasePermissionEqualityComparer = new SPDatabaseCopy.DatabaseSchema.DatabasePermissionEqualityComparer();

			// Token: 0x0200083C RID: 2108
			private class TableSchemaEqualityComparer : IEqualityComparer<SPDatabaseCopy.TableSchema>
			{
				// Token: 0x060056CD RID: 22221 RVA: 0x0029F294 File Offset: 0x0029D494
				public bool Equals(SPDatabaseCopy.TableSchema t1, SPDatabaseCopy.TableSchema t2)
				{
					return t1.Equals(t2);
				}

				// Token: 0x060056CE RID: 22222 RVA: 0x0029F29D File Offset: 0x0029D49D
				public int GetHashCode(SPDatabaseCopy.TableSchema t)
				{
					return t.GetHashCode();
				}
			}

			// Token: 0x0200083D RID: 2109
			private class DatabaseObjectSchemaEqualityComparer : IEqualityComparer<SPDatabaseCopy.DatabaseObjectSchema>
			{
				// Token: 0x060056D0 RID: 22224 RVA: 0x0029F2AD File Offset: 0x0029D4AD
				public bool Equals(SPDatabaseCopy.DatabaseObjectSchema x, SPDatabaseCopy.DatabaseObjectSchema y)
				{
					return x.Equals(y);
				}

				// Token: 0x060056D1 RID: 22225 RVA: 0x0029F2B6 File Offset: 0x0029D4B6
				public int GetHashCode(SPDatabaseCopy.DatabaseObjectSchema obj)
				{
					return obj.GetHashCode();
				}
			}

			// Token: 0x0200083E RID: 2110
			private class DatabasePermissionEqualityComparer : IEqualityComparer<SPDatabaseCopy.DatabasePermission>
			{
				// Token: 0x060056D3 RID: 22227 RVA: 0x0029F2C6 File Offset: 0x0029D4C6
				public bool Equals(SPDatabaseCopy.DatabasePermission x, SPDatabaseCopy.DatabasePermission y)
				{
					return x.Equals(y);
				}

				// Token: 0x060056D4 RID: 22228 RVA: 0x0029F2CF File Offset: 0x0029D4CF
				public int GetHashCode(SPDatabaseCopy.DatabasePermission obj)
				{
					return obj.GetHashCode();
				}
			}
		}
	}
}
