using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.Office.Server.Data.Sql
{
	// Token: 0x02001698 RID: 5784
	internal class SqlPartitionManager
	{
		// Token: 0x0600EB11 RID: 60177 RVA: 0x005BEB68 File Offset: 0x005BCD68
		public SqlPartitionManager(IEnumerable<SqlSchema> schemas, SPLog log)
		{
			this.m_log = log;
			this.m_schemas = schemas;
			this.m_tblToColToVal = new Dictionary<Table, Dictionary<string, string>>();
			this.m_tblToIsFormattedColVal = new Dictionary<Table, List<string>>();
			this.m_tblFilterPredicates = new Dictionary<Table, List<string>>();
			this.m_schemaToTbl = new Dictionary<SqlSchema, List<Table>>();
			this.m_tblToSchema = new Dictionary<Table, SqlSchema>();
			this.m_schemasByName = new Dictionary<string, SqlSchema>();
			this.tblSkipChecksum = new Dictionary<Table, bool>();
			foreach (SqlSchema sqlSchema in schemas)
			{
				this.m_schemaToTbl[sqlSchema] = new List<Table>();
				this.m_schemasByName.Add(sqlSchema.UniqueSchemaName, sqlSchema);
				foreach (Table table in sqlSchema.Tables.Values)
				{
					if (Table.CanSerializeAndDeserialize(table.BackupSetting))
					{
						this.m_tblFilterPredicates[table] = new List<string>();
						this.m_tblToColToVal[table] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
						this.m_schemaToTbl[sqlSchema].Add(table);
						this.m_tblToSchema[table] = sqlSchema;
						this.tblSkipChecksum[table] = false;
						foreach (Column column in table.GetPhysicalColumns())
						{
							if (!(column is IdentityColumn) || (table.BackupSetting & PartitionOptions.PreserveIdentity) != PartitionOptions.None)
							{
								this.m_tblToColToVal[table][column.Name] = column.Name;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600EB12 RID: 60178 RVA: 0x005BED94 File Offset: 0x005BCF94
		internal void ReplaceSourceColumnValue(string schemaName, string tableName, string colName, string newValueForTarget, bool isFormatted)
		{
			foreach (Table table in this.m_schemaToTbl[this.m_schemasByName[schemaName]])
			{
				if (table.Name.Equals(tableName, StringComparison.OrdinalIgnoreCase))
				{
					Column column = table.SchemaColumns[colName];
					this.ReplaceSourceColumnValue(table, column, newValueForTarget, isFormatted);
					break;
				}
			}
		}

		// Token: 0x0600EB13 RID: 60179 RVA: 0x005BEE1C File Offset: 0x005BD01C
		public void ReplaceSourceColumnValue(Table srcTbl, Column srcCol, string newValueForTarget)
		{
			this.ReplaceSourceColumnValue(srcTbl, srcCol, newValueForTarget, false);
		}

		// Token: 0x0600EB14 RID: 60180 RVA: 0x005BEE48 File Offset: 0x005BD048
		public void ReplaceSourceColumnValue(Table srcTbl, Column srcCol, string newValueForTarget, bool isFormatted)
		{
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Replacing column {0}.{1} = {2}.", new object[] { srcTbl.Name, srcCol.Name, newValueForTarget }));
			this.m_tblToColToVal[srcTbl][srcCol.Name] = newValueForTarget;
			if (isFormatted)
			{
				List<string> list = null;
				if (!this.m_tblToIsFormattedColVal.TryGetValue(srcTbl, out list))
				{
					list = new List<string>();
					this.m_tblToIsFormattedColVal.Add(srcTbl, list);
				}
				if (!list.Exists((string str) => string.Compare(str, srcCol.Name, StringComparison.OrdinalIgnoreCase) == 0))
				{
					list.Add(srcCol.Name);
				}
			}
		}

		// Token: 0x0600EB15 RID: 60181 RVA: 0x005BEF14 File Offset: 0x005BD114
		public void AddFilterPredicate(Table srcTbl, string predicate)
		{
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Adding filter predicate for {0}. {1}.", new object[] { srcTbl.Name, predicate }));
			this.m_tblFilterPredicates[srcTbl].Add(predicate);
		}

		// Token: 0x0600EB16 RID: 60182 RVA: 0x005BEF64 File Offset: 0x005BD164
		internal void SetupPartitionReplacementRule(Guid newId, SqlPartitionType partitionType)
		{
			foreach (SqlSchema sqlSchema in this.m_schemas)
			{
				foreach (Table table in sqlSchema.Tables.Values)
				{
					if (!SPFarm.CheckFlag(ServerDebugFlags.DisableIgnoringSchemaTablesForSiteCopy) && !sqlSchema.SupportsCopyType(partitionType, table.Name))
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Skipping SetupPartitionReplacementRule for table {0} because this schema does not want this table copied.", new object[] { table.Name }));
					}
					else if (Table.CanSerializeAndDeserialize(table.BackupSetting))
					{
						if (table.PartitionColumn.BaseType != SqlDbType.UniqueIdentifier)
						{
							string @string = SPResource.GetString("PartitionMustBeUniqueIdentifier", new object[] { SqlDbType.UniqueIdentifier.ToString() });
							throw new InvalidOperationException(@string);
						}
						this.ReplaceSourceColumnValue(table, table.PartitionColumn, "'" + newId.ToString() + "'");
					}
				}
				foreach (Microsoft.SharePoint.Utilities.Sql.ForeignKeyConstraint foreignKeyConstraint in sqlSchema.ForeignKeys)
				{
					for (int i = 0; i < foreignKeyConstraint.RightCols.Count; i++)
					{
						if (foreignKeyConstraint.RightCols[i] == foreignKeyConstraint.RightTable.PartitionColumn && Table.CanSerializeAndDeserialize(foreignKeyConstraint.LeftTable.BackupSetting))
						{
							this.ReplaceSourceColumnValue(foreignKeyConstraint.LeftTable, foreignKeyConstraint.LeftCols[i], "'" + newId.ToString() + "'");
						}
					}
				}
			}
		}

		// Token: 0x0600EB17 RID: 60183 RVA: 0x005BF194 File Offset: 0x005BD394
		private Table GetTableByName(string uniqueSchemaName, string tableName)
		{
			SqlSchema sqlSchema;
			Table table;
			if (this.m_schemasByName.TryGetValue(uniqueSchemaName, out sqlSchema) && sqlSchema.Tables.TryGetValue(tableName, out table))
			{
				return table;
			}
			string text = uniqueSchemaName + "." + tableName;
			throw new SPException(SPResource.GetString("TableNotFoundByName", new object[] { text }));
		}

		// Token: 0x0600EB18 RID: 60184 RVA: 0x005BF1EC File Offset: 0x005BD3EC
		public void Copy(SqlSession destSqlSess, SPDatabase srcDatabase, SPDatabase destDatabase, SqlPartitionKey partKey)
		{
			this.CopyCore(destSqlSess, srcDatabase, destDatabase, partKey, false, false, false, false, null);
		}

		// Token: 0x0600EB19 RID: 60185 RVA: 0x005BF20C File Offset: 0x005BD40C
		public void Migrate(SqlSession destSqlSess, SPDatabase srcDatabase, SPDatabase destDatabase, SqlPartitionKey partKey, bool useDifferentSchemaNames, bool useLinkedSqlServerInstances)
		{
			this.CopyCore(destSqlSess, srcDatabase, destDatabase, partKey, false, useDifferentSchemaNames, useLinkedSqlServerInstances, false, null);
		}

		// Token: 0x0600EB1A RID: 60186 RVA: 0x005BF22C File Offset: 0x005BD42C
		internal void Copy(SqlSession destSqlSess, SPDatabase srcDatabase, SPDatabase destDatabase, SqlPartitionKey partKey, bool useBatching)
		{
			this.CopyCore(destSqlSess, srcDatabase, destDatabase, partKey, useBatching, false, false, false, null);
		}

		// Token: 0x0600EB1B RID: 60187 RVA: 0x005BF24C File Offset: 0x005BD44C
		internal void Copy(SqlSession destSqlSess, SPDatabase srcDatabase, SPDatabase destDatabase, SqlPartitionKey partKey, bool useBatching, bool batchTableCopy)
		{
			this.CopyCore(destSqlSess, srcDatabase, destDatabase, partKey, useBatching, false, false, batchTableCopy, null);
		}

		// Token: 0x0600EB1C RID: 60188 RVA: 0x005BF26C File Offset: 0x005BD46C
		internal void Copy(SqlSession destSqlSess, SPDatabase srcDatabase, SPDatabase destDatabase, SqlPartitionKey partKey, bool useBatching, Func<SqlSchema, Table, bool> copyPreProcessor)
		{
			this.CopyCore(destSqlSess, srcDatabase, destDatabase, partKey, useBatching, false, false, false, copyPreProcessor);
		}

		// Token: 0x0600EB1D RID: 60189 RVA: 0x005BF28C File Offset: 0x005BD48C
		internal void Copy(SqlSession destSqlSess, SPDatabase srcDatabase, SPDatabase destDatabase, SqlPartitionKey partKey, bool useBatching, bool batchTableCopy, Func<SqlSchema, Table, bool> copyPreProcessor)
		{
			this.CopyCore(destSqlSess, srcDatabase, destDatabase, partKey, useBatching, false, false, batchTableCopy, copyPreProcessor);
		}

		// Token: 0x0600EB1E RID: 60190 RVA: 0x005BF2AC File Offset: 0x005BD4AC
		private void CopyCore(SqlSession destSqlSess, SPDatabase srcDatabase, SPDatabase destDatabase, SqlPartitionKey partKey, bool useBatching, bool migrateAcrossSchemas, bool migrateAcrossServerInstances, bool batchTableCopy, Func<SqlSchema, Table, bool> copyPreProcessor = null)
		{
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Copying partition with values ({0}) from {1} to {2}.", new object[] { partKey, srcDatabase.Name, destDatabase.Name }));
			try
			{
				foreach (SqlSchema sqlSchema in this.m_schemaToTbl.Keys)
				{
					this.CopySchema(sqlSchema, srcDatabase, destDatabase, useBatching, partKey, destSqlSess, migrateAcrossSchemas, migrateAcrossServerInstances, batchTableCopy, copyPreProcessor);
				}
			}
			catch (Exception ex)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Error copying, caller should rollback transaction. {0}", new object[] { ex }));
				throw;
			}
		}

		// Token: 0x0600EB1F RID: 60191 RVA: 0x005BF388 File Offset: 0x005BD588
		private IEnumerable<Table> SortTables(SqlSchema schema, List<Table> tables)
		{
			List<Microsoft.SharePoint.Utilities.Sql.ForeignKeyConstraint> list = new List<Microsoft.SharePoint.Utilities.Sql.ForeignKeyConstraint>(schema.ForeignKeys);
			List<Tuple<Table, Table>> list2 = new List<Tuple<Table, Table>>();
			foreach (Microsoft.SharePoint.Utilities.Sql.ForeignKeyConstraint foreignKeyConstraint in list)
			{
				list2.Add(new Tuple<Table, Table>(foreignKeyConstraint.LeftTable, foreignKeyConstraint.RightTable));
			}
			TopologicallySortedGraph<Table> topologicallySortedGraph = new TopologicallySortedGraph<Table>(tables, list2, true);
			return topologicallySortedGraph.SortedNodes;
		}

		// Token: 0x0600EB20 RID: 60192 RVA: 0x005BF408 File Offset: 0x005BD608
		private IEnumerable<Table> TopologicallySortLeavesFirst(SqlSchema schema, List<Table> tables, ref int numTables)
		{
			numTables = tables.Count;
			if (!schema.AreForeignKeysEnforced)
			{
				return tables;
			}
			List<Table> list = new List<Table>(this.SortTables(schema, tables));
			list.Reverse();
			return list;
		}

		// Token: 0x0600EB21 RID: 60193 RVA: 0x005BF43C File Offset: 0x005BD63C
		private void CopySchema(SqlSchema schema, SPDatabase srcDatabase, SPDatabase destDatabase, bool useBatching, SqlPartitionKey partKey, SqlSession destSqlSess, bool migrateAcrossSchemas, bool migrateAcrossServerInstances, bool batchTableCopy, Func<SqlSchema, Table, bool> copyPreProcessor = null)
		{
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SPSite Copy", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				int num = 0;
				int num2 = 0;
				StringBuilder stringBuilder = new StringBuilder();
				string text = null;
				IEnumerable<Table> enumerable = this.TopologicallySortLeavesFirst(schema, this.m_schemaToTbl[schema], ref num2);
				foreach (Table table in enumerable)
				{
					if (!SPFarm.CheckFlag(ServerDebugFlags.DisableIgnoringSchemaTablesForSiteCopy) && !schema.SupportsCopyType(partKey.PartitionType, table.Name))
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Skipping Copying table {0} because this schema does not want this table copied.", new object[] { table.Name }));
					}
					else if (copyPreProcessor != null && !copyPreProcessor(schema, table))
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Skipping Copying table {0}.", new object[] { table.Name }));
					}
					else
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Copying table {0}.", new object[] { table.Name }));
						bool flag = (table.BackupSetting & PartitionOptions.PreserveIdentity) != PartitionOptions.None;
						using (SqlCommand sqlCommand = ((batchTableCopy && text != null) ? null : new SqlCommand()))
						{
							IEnumerable<Column> selfReferentialColumnsForTable = schema.GetSelfReferentialColumnsForTable(table);
							List<Column> list = new List<Column>(selfReferentialColumnsForTable);
							string text2 = string.Format(CultureInfo.InvariantCulture, "{0}[{1}].[{2}].[{3}]", new object[]
							{
								migrateAcrossServerInstances ? ("[" + srcDatabase.NormalizedDataSource + "].") : string.Empty,
								srcDatabase.Name,
								migrateAcrossSchemas ? schema.SourceSchemaName : schema.SchemaName,
								table.Name
							});
							string text3 = string.Format(CultureInfo.InvariantCulture, "[{0}].[{2}].[{1}]", new object[] { destDatabase.Name, table.Name, schema.SchemaName });
							if (batchTableCopy)
							{
								if (text == null)
								{
									text = partKey.BindToSqlCommand(sqlCommand);
								}
							}
							else
							{
								text = partKey.BindToSqlCommand(sqlCommand);
							}
							string text4 = table.PartitionColumn.Name + "=" + text;
							foreach (string text5 in this.m_tblFilterPredicates[table])
							{
								text4 = text4 + " AND " + text5;
							}
							string text6 = null;
							if (table.HasCustomCopySql)
							{
								string text7 = string.Join(",", this.m_tblToColToVal[table].Keys);
								string text8 = string.Join(",", this.m_tblToColToVal[table].Values);
								text6 = schema.GetCopyTableSql(table, text2, text3, text4, text7, text8, useBatching);
							}
							if (string.IsNullOrEmpty(text6))
							{
								if (schema.AreForeignKeysEnforced && list.Count > 0)
								{
									IEnumerable<Column> primaryKeyColumns = table.GetPrimaryKeyColumns();
									text6 = this.GetCopyFkEnforcedSelfReferentialTableCommand(table, list, primaryKeyColumns, text2, text3, text4, flag);
								}
								else
								{
									text6 = this.GetCopyTableCommand(table, text2, text3, text4, flag);
								}
							}
							if (batchTableCopy)
							{
								stringBuilder.AppendLine(text6);
							}
							else
							{
								sqlCommand.CommandType = CommandType.Text;
								sqlCommand.CommandText = text6;
								this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Running copy command:\n{0}", new object[] { text6 }));
								destSqlSess.ExecuteNonQuery(sqlCommand);
							}
							double num3 = ((num2 > 0) ? ((double)(++num) * 100.0 / (double)num2) : 100.0);
							this.m_log.WriteToConsole(string.Format(CultureInfo.InvariantCulture, "{0:F2}% : {1}.{2} --> {3}.{4}", new object[] { num3, srcDatabase.Name, schema.SourceSchemaName, destDatabase.Name, schema.SchemaName }), true);
							if (num3 == 100.0)
							{
								this.m_log.WriteToConsole(Environment.NewLine, false);
							}
						}
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Done copying table {0}.", new object[] { table.Name }));
					}
				}
				if (batchTableCopy)
				{
					try
					{
						using (SqlCommand sqlCommand2 = new SqlCommand())
						{
							sqlCommand2.CommandType = CommandType.Text;
							partKey.BindToSqlCommand(sqlCommand2);
							sqlCommand2.CommandText = stringBuilder.ToString();
							this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Running batch copy command", new object[0]));
							destSqlSess.ExecuteNonQuery(sqlCommand2);
						}
					}
					catch (Exception ex)
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "SqlPartitionManager.CopySchema failed for batch table copy. Caller should rollback transaction. {0}", new object[] { ex }));
						throw;
					}
				}
				try
				{
					SPSiteCreationMonitor monitorRecursive = spmonitoredScope.GetMonitorRecursive<SPSiteCreationMonitor>();
					if (monitorRecursive != null)
					{
						SPSqlQueryCounter monitor = spmonitoredScope.GetMonitor<SPSqlQueryCounter>();
						monitorRecursive.RowCopyTimeMs += ((monitor != null) ? Convert.ToInt64(monitor.TotalDuration, CultureInfo.InvariantCulture) : (-1L));
					}
				}
				catch (Exception ex2)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Exception thrown while logging site copy usage. {0}", new object[] { ex2 }));
				}
			}
		}

		// Token: 0x0600EB22 RID: 60194 RVA: 0x005BFA80 File Offset: 0x005BDC80
		private string GetCopyTableCommand(Table tbl, string qualifiedSourceTableName, string qualifiedDestinationTableName, string sqlWhere, bool handleIdent)
		{
			string text = string.Join(",", this.m_tblToColToVal[tbl].Keys);
			string text2 = string.Join(",", this.m_tblToColToVal[tbl].Values);
			return string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\n{5}\r\nINSERT INTO {1}\r\n    ({2}) \r\nSELECT \r\n    {3} \r\nFROM \r\n    {0} \r\nWHERE \r\n    {4}\r\n{6}", new object[]
			{
				qualifiedSourceTableName,
				qualifiedDestinationTableName,
				text,
				text2,
				sqlWhere,
				handleIdent ? string.Format(CultureInfo.InvariantCulture, "SET IDENTITY_INSERT {0} ON ", new object[] { qualifiedDestinationTableName }) : string.Empty,
				handleIdent ? string.Format(CultureInfo.InvariantCulture, "SET IDENTITY_INSERT {0} OFF ", new object[] { qualifiedDestinationTableName }) : string.Empty
			});
		}

		// Token: 0x0600EB23 RID: 60195 RVA: 0x005BFB4C File Offset: 0x005BDD4C
		private string GetCopyFkEnforcedSelfReferentialTableCommand(Table tbl, List<Column> selfReferentialCols, IEnumerable<Column> primaryKeyCols, string qualifiedSourceTableName, string qualifiedDestinationTableName, string sqlWhere, bool handleIdent)
		{
			Dictionary<string, string> dictionary;
			Dictionary<string, string> dictionary2;
			this.GroupColToValBySelfReferentiality(this.m_tblToColToVal[tbl], selfReferentialCols, out dictionary, out dictionary2);
			string text = string.Join(",", dictionary2.Keys);
			string text2 = string.Join(",", dictionary2.Values);
			string text3 = string.Join(",", dictionary.Keys);
			string text4 = this.GenerateNCommaSeparatedNulls(dictionary.Count);
			string text5 = this.GenerateSetExpression(dictionary.Keys, tbl, "SourceTable", "DestinationTable");
			string text6 = this.GenerateEquivalenceExpression(primaryKeyCols, tbl, "SourceTable", "DestinationTable");
			return string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\n{5}\r\nINSERT INTO {1} \r\n    ({2}, {7}) \r\nSELECT \r\n    {3}, {8} \r\nFROM \r\n    {0} as {11}\r\nWHERE \r\n    {4}\r\n{6}\r\n\r\nUPDATE {12}\r\nSET\r\n    {9}\r\nFROM\r\n    {0} as {11},\r\n    {1} as {12}\r\nWHERE\r\n{10}", new object[]
			{
				qualifiedSourceTableName,
				qualifiedDestinationTableName,
				text,
				text2,
				sqlWhere,
				handleIdent ? string.Format(CultureInfo.InvariantCulture, "SET IDENTITY_INSERT {0} ON ", new object[] { qualifiedDestinationTableName }) : string.Empty,
				handleIdent ? string.Format(CultureInfo.InvariantCulture, "SET IDENTITY_INSERT {0} OFF ", new object[] { qualifiedDestinationTableName }) : string.Empty,
				text3,
				text4,
				text5,
				text6,
				"SourceTable",
				"DestinationTable"
			});
		}

		// Token: 0x0600EB24 RID: 60196 RVA: 0x005BFCA4 File Offset: 0x005BDEA4
		private void GroupColToValBySelfReferentiality(Dictionary<string, string> allColumnSubstitutions, IEnumerable<Column> selfReferentialColumns, out Dictionary<string, string> selfReferentialColumnSubstitutions, out Dictionary<string, string> nonSelfReferentialColumnSubstitutions)
		{
			selfReferentialColumnSubstitutions = new Dictionary<string, string>();
			nonSelfReferentialColumnSubstitutions = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> keyValuePair in allColumnSubstitutions)
			{
				bool flag = false;
				foreach (Column column in selfReferentialColumns)
				{
					if (column.Name == keyValuePair.Key)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					selfReferentialColumnSubstitutions.Add(keyValuePair.Key, keyValuePair.Value);
				}
				else
				{
					nonSelfReferentialColumnSubstitutions.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x0600EB25 RID: 60197 RVA: 0x005BFD7C File Offset: 0x005BDF7C
		private string GenerateSetExpression(IEnumerable<string> colsEnumerable, Table simpleTable, string sourceTableName, string destinationTableName)
		{
			List<string> list = new List<string>(colsEnumerable);
			StringBuilder stringBuilder = new StringBuilder();
			this.AppendAnySet(stringBuilder, 0, list, simpleTable, sourceTableName, destinationTableName);
			for (int i = 1; i < list.Count; i++)
			{
				stringBuilder.Append(",");
				this.AppendAnySet(stringBuilder, i, list, simpleTable, sourceTableName, destinationTableName);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600EB26 RID: 60198 RVA: 0x005BFDD4 File Offset: 0x005BDFD4
		private void AppendAnySet(StringBuilder result, int i, List<string> cols, Table simpleTable, string sourceTableName, string destinationTableName)
		{
			bool flag = !(this.m_tblToColToVal[simpleTable][cols[i]] == cols[i]);
			if (flag)
			{
				this.AppendPartitionKeySet(result, cols[i], destinationTableName, sourceTableName, this.m_tblToColToVal[simpleTable][cols[i]]);
				return;
			}
			this.AppendEquivalenceExpression(result, cols[i], destinationTableName, sourceTableName);
		}

		// Token: 0x0600EB27 RID: 60199 RVA: 0x005BFE4C File Offset: 0x005BE04C
		private string GenerateEquivalenceExpression(IEnumerable<Column> colsEnumerable, Table simpleTable, string sourceTableName, string destinationTableName)
		{
			List<Column> list = new List<Column>(colsEnumerable);
			StringBuilder stringBuilder = new StringBuilder();
			this.AppendAnyEquivalence(stringBuilder, 0, list, simpleTable, sourceTableName, destinationTableName);
			for (int i = 1; i < list.Count; i++)
			{
				stringBuilder.Append(" AND ");
				this.AppendAnyEquivalence(stringBuilder, i, list, simpleTable, sourceTableName, destinationTableName);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600EB28 RID: 60200 RVA: 0x005BFEA4 File Offset: 0x005BE0A4
		private void AppendAnyEquivalence(StringBuilder result, int i, List<Column> cols, Table simpleTable, string sourceTableName, string destinationTableName)
		{
			string text = this.m_tblToColToVal[simpleTable][cols[i].Name];
			bool flag = !(text == cols[i].Name);
			if (flag)
			{
				this.AppendPartitionKeyEquivalence(result, cols[i].Name, destinationTableName, text);
				return;
			}
			this.AppendEquivalenceExpression(result, cols[i].Name, destinationTableName, sourceTableName);
		}

		// Token: 0x0600EB29 RID: 60201 RVA: 0x005BFF18 File Offset: 0x005BE118
		private void AppendPartitionKeySet(StringBuilder builder, string col, string destinationTableName, string sourceTableName, string partitionKeyExpression)
		{
			builder.Append(destinationTableName + "." + col);
			builder.Append("=");
			builder.Append(string.Format(CultureInfo.InvariantCulture, "CASE WHEN {0}.{1} IS NULL THEN NULL ELSE {2} END", new object[] { sourceTableName, col, partitionKeyExpression }));
		}

		// Token: 0x0600EB2A RID: 60202 RVA: 0x005BFF70 File Offset: 0x005BE170
		private void AppendPartitionKeyEquivalence(StringBuilder builder, string col, string destinationTableName, string partitionKeyExpression)
		{
			builder.Append(destinationTableName + "." + col);
			builder.Append("=");
			builder.Append(partitionKeyExpression);
		}

		// Token: 0x0600EB2B RID: 60203 RVA: 0x005BFF9A File Offset: 0x005BE19A
		private void AppendEquivalenceExpression(StringBuilder builder, string col, string destinationTableName, string sourceTableName)
		{
			builder.Append(destinationTableName + "." + col);
			builder.Append("=");
			builder.Append(sourceTableName + "." + col);
		}

		// Token: 0x0600EB2C RID: 60204 RVA: 0x005BFFD0 File Offset: 0x005BE1D0
		private string GenerateNCommaSeparatedNulls(int n)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("NULL");
			for (int i = 2; i <= n; i++)
			{
				stringBuilder.Append(",NULL");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600EB2D RID: 60205 RVA: 0x005C000D File Offset: 0x005BE20D
		private void SerializeExtensionInfo(BinaryWriter bw, SPDatabase database)
		{
			this.WriteExtensionVersions(bw, database);
			bw.Write("END_OF_EXTENSIONS");
		}

		// Token: 0x0600EB2E RID: 60206 RVA: 0x005C0022 File Offset: 0x005BE222
		protected internal virtual void WriteExtensionVersions(BinaryWriter bw, SPDatabase database)
		{
		}

		// Token: 0x0600EB2F RID: 60207 RVA: 0x005C0024 File Offset: 0x005BE224
		public void Serialize(SPDatabase database, SqlPartitionKey partKey, BinaryWriter bw, bool bypassExtensionsSerialization = false)
		{
			SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString, SqlSessionIdentity.Process, 0, false, partKey);
			this.Serialize(database, sqlSession, partKey, bw, bypassExtensionsSerialization);
		}

		// Token: 0x0600EB30 RID: 60208 RVA: 0x005C0050 File Offset: 0x005BE250
		protected void Serialize(SPDatabase database, SqlSession sqlSess, SqlPartitionKey partKey, BinaryWriter bw, bool bypassExtensionsSerialization = false)
		{
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SPSite Backup", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				SPSiteBackupMonitor spsiteBackupMonitor = null;
				try
				{
					spsiteBackupMonitor = spmonitoredScope.GetMonitorRecursive<SPSiteBackupMonitor>();
				}
				catch (Exception ex)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Exception thrown while logging site backup monitor. {0}", new object[] { ex }));
				}
				this.schemaTableWithRowDataSerializedKillSwitch = SPKillSwitch.IsActivated(new Guid("9E07AB8F-B250-4FB5-88E1-9B7A7EFA6C08"), "11/08/2017", "schemaTableWithRowDataSerializedKillSwitch");
				if (database != null && !string.IsNullOrEmpty(database.Name))
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serializing partition with values ({0}) from {1}.", new object[] { partKey, database.Name }));
				}
				partKey.Serialize(bw);
				try
				{
					if (!bypassExtensionsSerialization)
					{
						this.SerializeExtensionInfo(bw, database);
					}
					long num = 0L;
					int num2 = 0;
					foreach (SqlSchema sqlSchema in this.m_schemaToTbl.Keys)
					{
						int num3 = 0;
						long num4 = 0L;
						IEnumerable<Table> enumerable = this.TopologicallySortLeavesFirst(sqlSchema, this.m_schemaToTbl[sqlSchema], ref num3);
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serializing schema {0}, tables {1} .", new object[] { sqlSchema.UniqueSchemaName, num3 }));
						foreach (Table table in enumerable)
						{
							if (this.schemaTableWithRowDataSerializedKillSwitch)
							{
								string text = string.Join("#", new string[] { sqlSchema.UniqueSchemaName, table.Name });
								this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serializing table {0}.", new object[] { text }));
								bw.Write(text);
							}
							long num5 = this.SerializeTable(bw, table, sqlSess, partKey, sqlSchema);
							num4 += num5;
							num += num5;
							if (num5 > 0L)
							{
								num2++;
								this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serialized {0} rows for table {1}.", new object[] { num5, table.Name }));
							}
						}
						if (num4 > 0L)
						{
							this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serialized {0} rows for schema {1}.", new object[] { num4, sqlSchema.UniqueSchemaName }));
							if (spsiteBackupMonitor != null)
							{
								spsiteBackupMonitor.UpdatableBackupSchemaNames.Add(sqlSchema.UniqueSchemaName);
							}
						}
					}
					bw.Write("END_OF_BACKUP");
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serialized total rows {0} on total tables {1} - partKey {2}.", new object[] { num, num2, partKey }));
					if (spsiteBackupMonitor != null)
					{
						SPExecutionTimeCounter monitor = spmonitoredScope.GetMonitor<SPExecutionTimeCounter>();
						SPSqlQueryCounter monitor2 = spmonitoredScope.GetMonitor<SPSqlQueryCounter>();
						spsiteBackupMonitor.SiteBackupTimeMs += ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1L));
						spsiteBackupMonitor.SiteBackupSqlQueryCount += ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1L));
						spsiteBackupMonitor.RowBackupTimeMs += ((monitor2 != null) ? Convert.ToInt64(monitor2.TotalDuration, CultureInfo.InvariantCulture) : (-1L));
						spsiteBackupMonitor.TotalRowCount = num;
						spsiteBackupMonitor.TotalTableCount = num2;
					}
				}
				catch (Exception ex2)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Error serializing, caller should delete binary stream file. {0}", new object[] { ex2 }));
					throw;
				}
			}
		}

		// Token: 0x0600EB31 RID: 60209 RVA: 0x005C04C8 File Offset: 0x005BE6C8
		private long SerializeTable(BinaryWriter bw, Table t, SqlSession sqlSess, SqlPartitionKey partKey, SqlSchema schema)
		{
			long num3;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				string[] array = new string[this.m_tblToColToVal[t].Keys.Count];
				this.m_tblToColToVal[t].Keys.CopyTo(array, 0);
				string[] array2 = new string[this.m_tblToColToVal[t].Values.Count];
				this.m_tblToColToVal[t].Values.CopyTo(array2, 0);
				string text = null;
				if (partKey.IsRange)
				{
					text = t.PartitionColumn.Name + ">=" + partKey.BindRangePointToSqlCommand(sqlCommand, true);
					text += " AND ";
					text = text + t.PartitionColumn.Name + "<=" + partKey.BindRangePointToSqlCommand(sqlCommand, false);
				}
				else
				{
					text = t.PartitionColumn.Name + "=" + partKey.BindToSqlCommand(sqlCommand);
				}
				foreach (string text2 in this.m_tblFilterPredicates[t])
				{
					text = text + " AND " + text2;
				}
				string text3 = string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\nSELECT\r\n    {0} \r\nFROM \r\n    {3}.{1} \r\nWHERE \r\n    {2}", new object[]
				{
					SqlSchema.ArrayToDelimitedString(array2, ","),
					t.Name,
					text,
					schema.SchemaName
				});
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = text3;
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Running export command, length:{0}:\n{1}", new object[] { text3.Length, text3 }));
				long num = 0L;
				using (SqlDataReader sqlDataReader = sqlSess.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess))
				{
					while (sqlDataReader.Read())
					{
						long num2 = num;
						num = num2 + 1L;
						if (num2 > 0L && num % 5000L == 0L)
						{
							this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serialized {0} rows for table {1}.", new object[] { t.Name, num }));
						}
						if (num == 1L && !this.schemaTableWithRowDataSerializedKillSwitch)
						{
							string text4 = string.Join("#", new string[] { schema.UniqueSchemaName, t.Name });
							if (!SPKillSwitch.IsActivated(SqlPartitionManager.ChecksumEnabledInBackupKillSwitch, "12/16/2017", "ChecksumEnabledInBackupKillSwitch"))
							{
								int checksum = this.GetChecksum(sqlSess, partKey, t, array, schema);
								text4 = string.Join("#", new object[] { text4, checksum, array.Length });
							}
							this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serializing table {0}.", new object[] { text4 }));
							bw.Write(text4);
						}
						for (int i = 0; i < array2.Length; i++)
						{
							Column column = t.LookupPhysicalColumns(array[i]);
							if (!sqlDataReader.IsDBNull(i) || column.HasDefaultExpression)
							{
								bw.Write(column.Name);
								SqlDbType baseType = column.BaseType;
								if (sqlDataReader.IsDBNull(i))
								{
									bw.Write(29);
								}
								else if (baseType == SqlDbType.Variant)
								{
									this.WriteVariantType(bw, sqlDataReader, baseType, i);
								}
								else
								{
									this.WriteNonVariantType(bw, sqlDataReader, baseType, i);
								}
							}
						}
						bw.Write("END_OF_ROW");
					}
					if (num > 0L && !this.schemaTableWithRowDataSerializedKillSwitch)
					{
						bw.Write("END_OF_TABLE");
					}
					else if (num == 0L && string.Equals(t.Name, "DocStreams", StringComparison.InvariantCultureIgnoreCase) && !SPKillSwitch.IsActivated(SqlPartitionManager.ChecksumEnabledOnDocStreamsKillSwitch, "12/16/2017", "ChecksumEnabledOnDocStreamsKillSwitch"))
					{
						string text5 = string.Join("#", new string[] { schema.UniqueSchemaName, t.Name });
						int checksum2 = this.GetChecksum(sqlSess, partKey, t, array, schema);
						text5 = string.Join("#", new object[] { text5, checksum2, array.Length });
						bw.Write(text5);
						bw.Write("END_OF_TABLE");
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Serializing table {0}.", new object[] { text5 }));
					}
				}
				num3 = num;
			}
			return num3;
		}

		// Token: 0x0600EB32 RID: 60210 RVA: 0x005C09BC File Offset: 0x005BEBBC
		private void WriteNonVariantType(BinaryWriter bw, SqlDataReader dr, SqlDbType type, int i)
		{
			bw.Write((int)type);
			switch (type)
			{
			case SqlDbType.BigInt:
				bw.Write(dr.GetInt64(i));
				return;
			case SqlDbType.Binary:
			case SqlDbType.VarBinary:
			{
				int num = (int)dr.GetBytes(i, 0L, null, 0, 0);
				bw.Write(num);
				long num2 = 0L;
				byte[] array = new byte[64320];
				long bytes;
				do
				{
					bytes = dr.GetBytes(i, num2, array, 0, array.Length);
					bw.Write(array, 0, (int)bytes);
					num2 += bytes;
				}
				while (bytes > 0L);
				return;
			}
			case SqlDbType.Bit:
				bw.Write(dr.GetBoolean(i));
				return;
			case SqlDbType.Char:
			case SqlDbType.NChar:
			case SqlDbType.NVarChar:
			case SqlDbType.VarChar:
			{
				int num3 = (int)dr.GetChars(i, 0L, null, 0, 0);
				bw.Write(num3);
				long num4 = 0L;
				char[] array2 = new char[32160];
				long chars;
				do
				{
					chars = dr.GetChars(i, num4, array2, 0, array2.Length);
					bw.Write(array2, 0, (int)chars);
					num4 += chars;
				}
				while (chars > 0L);
				return;
			}
			case SqlDbType.DateTime:
			case SqlDbType.Date:
				bw.Write(dr.GetDateTime(i).ToBinary());
				return;
			case SqlDbType.Decimal:
				bw.Write(dr.GetDecimal(i));
				return;
			case SqlDbType.Float:
				bw.Write(dr.GetDouble(i));
				return;
			case SqlDbType.Int:
				bw.Write(dr.GetInt32(i));
				return;
			case SqlDbType.UniqueIdentifier:
				bw.Write(dr.GetGuid(i).ToByteArray());
				return;
			case SqlDbType.SmallInt:
				bw.Write(dr.GetInt16(i));
				return;
			case SqlDbType.TinyInt:
				bw.Write(dr.GetByte(i));
				return;
			case SqlDbType.Xml:
				bw.Write(dr.GetString(i));
				return;
			}
			throw new InvalidOperationException("Cannot serialize type " + dr.GetFieldType(i));
		}

		// Token: 0x0600EB33 RID: 60211 RVA: 0x005C0BC4 File Offset: 0x005BEDC4
		private void WriteVariantType(BinaryWriter bw, SqlDataReader dr, SqlDbType type, int i)
		{
			object value = dr.GetValue(i);
			type = SqlSchema.SystemTypeToSqlDbType(value.GetType());
			bw.Write((int)type);
			SqlDbType sqlDbType = type;
			switch (sqlDbType)
			{
			case SqlDbType.BigInt:
				bw.Write((long)value);
				return;
			case SqlDbType.Binary:
			case SqlDbType.Char:
			case SqlDbType.Image:
			case SqlDbType.Money:
			case SqlDbType.NChar:
			case SqlDbType.NText:
			case SqlDbType.Real:
			case SqlDbType.SmallDateTime:
				goto IL_016F;
			case SqlDbType.Bit:
				bw.Write((bool)value);
				return;
			case SqlDbType.DateTime:
				break;
			case SqlDbType.Decimal:
			{
				SqlDecimal sqlDecimal = new SqlDecimal((decimal)value);
				bw.Write(sqlDecimal.Precision);
				bw.Write(sqlDecimal.Scale);
				bw.Write(sqlDecimal.Value);
				return;
			}
			case SqlDbType.Float:
				bw.Write((double)value);
				return;
			case SqlDbType.Int:
				bw.Write((int)value);
				return;
			case SqlDbType.NVarChar:
			{
				string text = (string)value;
				bw.Write(text.Length);
				bw.Write(text.ToCharArray());
				return;
			}
			case SqlDbType.UniqueIdentifier:
				bw.Write(((Guid)value).ToByteArray());
				return;
			case SqlDbType.SmallInt:
				bw.Write((short)value);
				return;
			default:
				switch (sqlDbType)
				{
				case SqlDbType.TinyInt:
					bw.Write((byte)value);
					return;
				case SqlDbType.VarBinary:
				{
					byte[] array = (byte[])value;
					bw.Write(array.Length);
					bw.Write(array);
					return;
				}
				default:
					if (sqlDbType != SqlDbType.Date)
					{
						goto IL_016F;
					}
					break;
				}
				break;
			}
			bw.Write(((DateTime)value).ToBinary());
			return;
			IL_016F:
			throw new InvalidOperationException("Cannot serialize variant type " + type);
		}

		// Token: 0x0600EB34 RID: 60212 RVA: 0x005C0D55 File Offset: 0x005BEF55
		internal void Deserialize(SqlSession sqlSess, SPDatabase database, SeekableBinaryReader br, bool bypassExtensionsSerialization = false, bool useBulkCopy = false)
		{
			this.Deserialize(sqlSess, database, br, null, bypassExtensionsSerialization, useBulkCopy);
		}

		// Token: 0x0600EB35 RID: 60213 RVA: 0x005C0D68 File Offset: 0x005BEF68
		protected void Deserialize(SqlSession sqlSess, SPDatabase database, SeekableBinaryReader br, object context, bool bypassExtensionsSerialization = false, bool useBulkCopy = false)
		{
			SqlPartitionKey sqlPartitionKey = SqlPartitionKey.Deserialize(br);
			if (database != null)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Deserializing partition with values ({0}) to {1} with flag bypassExtensionsSerialization: {2}, useBulkCopy: {3}.", new object[] { sqlPartitionKey, database.Name, bypassExtensionsSerialization, useBulkCopy }));
			}
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("SPSite Restore", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				try
				{
					if (!bypassExtensionsSerialization)
					{
						this.VerifyExtensionVersions(br, database);
					}
					if (useBulkCopy)
					{
						int value = SPFarm.Local.InitializationSettings.GetValue<int>("SiteBulkCopyBatchRow");
						if (value > 0 && value < 5000)
						{
							this.bulkCopyBatchRow = value;
						}
						int value2 = SPFarm.Local.InitializationSettings.GetValue<int>("SiteDeserializedMaxBytesInBatch");
						if (value2 > 0 && value2 <= 10485760)
						{
							this.deserializedMaxBytesInBatch = value2;
						}
						int value3 = SPFarm.Local.InitializationSettings.GetValue<int>("SiteBulkCopyTimeout");
						if (value3 > 0 && value3 <= 1800)
						{
							this.bulkCopyTimeout = value3;
						}
						int value4 = SPFarm.Local.InitializationSettings.GetValue<int>("SiteBulkCopyMode");
						if (value4 > 0 && value4 <= 2)
						{
							this.bulkCopyMode = value4;
						}
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "SPSite Restore using bulkcopy with BatchRow: {0} , deserializedMaxBytesInBatch: {1}.", new object[] { this.bulkCopyBatchRow, this.deserializedMaxBytesInBatch }));
					}
					string text = br.ReadString();
					long num = 0L;
					int num2 = 0;
					while (!text.Equals("END_OF_BACKUP", StringComparison.Ordinal))
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Deserializing table {0}.", new object[] { text }));
						string[] array = text.Split(new char[] { '#' });
						string text2 = array[0];
						string text3 = array[1];
						int num3 = 0;
						int num4 = 0;
						bool flag = false;
						if (useBulkCopy && !SPKillSwitch.IsActivated(SqlPartitionManager.ChecksumEnabledInRestoreKillSwitch, "12/16/2017", "ChecksumEnabledInRestoreKillSwitch") && array.Length >= 4 && int.TryParse(array[2], out num3) && int.TryParse(array[3], out num4))
						{
							flag = true;
						}
						long num5 = this.ReadTable(context, br, sqlSess, text2, text3, useBulkCopy);
						num += num5;
						if (num5 > 0L)
						{
							num2++;
							if (flag)
							{
								Table tableByName = this.GetTableByName(text2, text3);
								SqlSchema sqlSchema = this.m_tblToSchema[tableByName];
								string[] array2 = new string[this.m_tblToColToVal[tableByName].Keys.Count];
								this.m_tblToColToVal[tableByName].Keys.CopyTo(array2, 0);
								int checksum = this.GetChecksum(sqlSess, sqlPartitionKey, tableByName, array2, sqlSchema);
								if (!this.tblSkipChecksum[tableByName] && array2.Length == num4 && checksum != num3)
								{
									this.m_log.ErrorTag(TaggingUtilities.ReserveTag(25515868U), string.Format(CultureInfo.InvariantCulture, "checksum changed on table [{0}] partKey [{1}]: restored [{2} , {3}] - source [{4} , {5}].", new object[] { text3, sqlPartitionKey, checksum, array2.Length, num3, num4 }));
								}
								else
								{
									this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "checksum on table {0}: restored [{1} , {2}] - source [{3} , {4}].", new object[] { text3, checksum, array2.Length, num3, num4 }));
								}
							}
						}
						text = br.ReadString();
					}
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Deserialized total rows {0} on total tables {1} - partKey {2}.", new object[] { num, num2, sqlPartitionKey }));
					try
					{
						SPSiteRestoreMonitor monitorRecursive = spmonitoredScope.GetMonitorRecursive<SPSiteRestoreMonitor>();
						if (monitorRecursive != null)
						{
							SPExecutionTimeCounter monitor = spmonitoredScope.GetMonitor<SPExecutionTimeCounter>();
							SPSqlQueryCounter monitor2 = spmonitoredScope.GetMonitor<SPSqlQueryCounter>();
							monitorRecursive.SiteRestoreTimeMs += ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1L));
							monitorRecursive.SiteRestoreSqlQueryCount += ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1L));
							monitorRecursive.RowRestoreTimeMs += ((monitor2 != null) ? Convert.ToInt64(monitor2.TotalDuration, CultureInfo.InvariantCulture) : (-1L));
							monitorRecursive.TotalRowCount = num;
							monitorRecursive.TotalTableCount = num2;
						}
					}
					catch (Exception ex)
					{
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Exception thrown while logging site restore monitor. {0}", new object[] { ex }));
					}
				}
				catch (Exception ex2)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Error deserializing, caller should rollback transaction and any intermediate changesco. {0}", new object[] { ex2 }));
					throw;
				}
			}
		}

		// Token: 0x0600EB36 RID: 60214 RVA: 0x005C12D0 File Offset: 0x005BF4D0
		private void VerifyExtensionVersions(SeekableBinaryReader br, SPDatabase toDatabase)
		{
			string text = br.ReadString();
			Dictionary<Type, Version> dictionary = new Dictionary<Type, Version>();
			while (text != "END_OF_EXTENSIONS")
			{
				string text2 = br.ReadString();
				Type type = Type.GetType(text);
				Version version = Version.Parse(text2);
				dictionary.Add(type, version);
				text = br.ReadString();
			}
			this.VerifyExtensionVersions(toDatabase, dictionary);
		}

		// Token: 0x0600EB37 RID: 60215 RVA: 0x005C1327 File Offset: 0x005BF527
		protected internal virtual void VerifyExtensionVersions(SPDatabase toDatabase, Dictionary<Type, Version> extensionVersions)
		{
		}

		// Token: 0x0600EB38 RID: 60216 RVA: 0x005C132C File Offset: 0x005BF52C
		private long ReadTable(object context, SeekableBinaryReader br, SqlSession sqlSess, string uniqueSchemaName, string tableName, bool useBulkCopy)
		{
			Table tableByName = this.GetTableByName(uniqueSchemaName, tableName);
			long position = br.Position;
			long num;
			if (useBulkCopy)
			{
				if (this.bulkCopyMode == 1)
				{
					num = this.RunBulkCopy(context, br, sqlSess, tableByName);
				}
				else
				{
					num = this.RunBulkCopy2(context, br, sqlSess, tableByName);
				}
			}
			else
			{
				num = this.RunInsert(context, br, sqlSess, tableByName);
			}
			br.Position = position;
			this.RunFKUpdate(context, br, sqlSess, tableByName);
			return num;
		}

		// Token: 0x0600EB39 RID: 60217 RVA: 0x005C1394 File Offset: 0x005BF594
		private void RunFKUpdate(object context, SeekableBinaryReader br, SqlSession sqlSess, Table t)
		{
			SqlSchema sqlSchema = this.m_tblToSchema[t];
			IEnumerable<Column> primaryKeyColumns = t.GetPrimaryKeyColumns();
			long num = 0L;
			IEnumerable<Column> enumerable;
			if (!sqlSchema.AreForeignKeysEnforced)
			{
				enumerable = new List<Column>();
			}
			else
			{
				enumerable = sqlSchema.GetSelfReferentialColumnsForTable(t);
			}
			string text = br.ReadString();
			while (!text.Equals("END_OF_TABLE", StringComparison.Ordinal))
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					bool flag = false;
					Dictionary<Column, SqlParameter> dictionary = new Dictionary<Column, SqlParameter>();
					Dictionary<Column, SqlParameter> dictionary2 = new Dictionary<Column, SqlParameter>();
					Dictionary<Column, string> dictionary3 = new Dictionary<Column, string>();
					Dictionary<Column, string> dictionary4 = new Dictionary<Column, string>();
					int num2 = -1;
					while (!text.Equals("END_OF_ROW", StringComparison.Ordinal))
					{
						num2++;
						Column column = t.LookupPhysicalColumns(text);
						bool flag2 = false;
						foreach (Column column2 in enumerable)
						{
							if (text == column2.Name)
							{
								flag2 = true;
							}
						}
						SqlParameter sqlParameter;
						bool flag3;
						string text2 = this.ReadColumnForValue(context, br, column, t, num2, out sqlParameter, out flag3);
						if (SqlSchema.ColumnInCollection(column, primaryKeyColumns))
						{
							dictionary.Add(column, sqlParameter);
							dictionary3.Add(column, text2);
						}
						else if (flag2)
						{
							dictionary2.Add(column, sqlParameter);
							dictionary4.Add(column, text2);
						}
						flag = flag || flag3;
						text = br.ReadString();
					}
					if (!flag && dictionary2.Count > 0)
					{
						string text3 = this.GenerateFkUpdateSetExpressions(dictionary4);
						string text4 = this.GenerateFkUpdateEquivalenceExpressions(dictionary3);
						string text5 = string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\nUPDATE [{3}].[{0}]\r\nSET\r\n    {1}\r\nWHERE\r\n    {2}", new object[] { t.Name, text3, text4, sqlSchema.SchemaName });
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.CommandText = text5;
						foreach (SqlParameter sqlParameter2 in dictionary.Values)
						{
							sqlCommand.Parameters.Add(sqlParameter2);
						}
						foreach (SqlParameter sqlParameter3 in dictionary2.Values)
						{
							sqlCommand.Parameters.Add(sqlParameter3);
						}
						num += 1L;
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "On table {0} running self-referential foreign key update command {1}th for import:\n{2}", new object[] { t.Name, num, text5 }));
						sqlSess.ExecuteNonQuery(sqlCommand);
					}
				}
				text = br.ReadString();
			}
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Updated foreign key on {0} rows of table {1}.", new object[] { num, t.Name }));
		}

		// Token: 0x0600EB3A RID: 60218 RVA: 0x005C16DC File Offset: 0x005BF8DC
		private string GenerateFkUpdateSetExpressions(Dictionary<Column, string> columns)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<Column, string> keyValuePair in columns)
			{
				Column key = keyValuePair.Key;
				string value = keyValuePair.Value;
				list.Add(key.Name + "=" + value);
			}
			return string.Join(",", list);
		}

		// Token: 0x0600EB3B RID: 60219 RVA: 0x005C1760 File Offset: 0x005BF960
		private string GenerateFkUpdateEquivalenceExpressions(Dictionary<Column, string> columns)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<Column, string> keyValuePair in columns)
			{
				Column key = keyValuePair.Key;
				string value = keyValuePair.Value;
				list.Add(key.Name + "=" + value);
			}
			return string.Join(" AND ", list);
		}

		// Token: 0x0600EB3C RID: 60220 RVA: 0x005C17E4 File Offset: 0x005BF9E4
		private string ReadColumnForValue(object context, SeekableBinaryReader br, Column c, Table t, int parameterSuffix, out SqlParameter columnParameter, out bool shouldSkipFromColumn)
		{
			object obj;
			string text = this.GetInsertValueForType(br, parameterSuffix, c, out columnParameter, out obj);
			text = this.GetSubstitution(c.Name, t, text, columnParameter);
			shouldSkipFromColumn = this.ShouldSkipDeserializationRow(context, c.Name, obj);
			return text;
		}

		// Token: 0x0600EB3D RID: 60221 RVA: 0x005C1828 File Offset: 0x005BFA28
		private long RunInsert(object context, SeekableBinaryReader br, SqlSession sqlSess, Table t)
		{
			bool flag = (t.BackupSetting & PartitionOptions.PreserveIdentity) != PartitionOptions.None;
			SqlSchema sqlSchema = this.m_tblToSchema[t];
			long num = 0L;
			long num2 = 0L;
			string text = br.ReadString();
			while (!text.Equals("END_OF_TABLE", StringComparison.Ordinal))
			{
				long num3 = num;
				num = num3 + 1L;
				if (num3 > 0L && num % 5000L == 0L)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Deserialized {0} rows for table {1}.", new object[] { num, t.Name }));
				}
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					bool flag2 = false;
					bool flag3 = false;
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder(" VALUES (");
					if (flag)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\nSET IDENTITY_INSERT [{1}].[{0}] ON\r\nINSERT INTO [{1}].[{0}] (", new object[] { t.Name, sqlSchema.SchemaName }));
					}
					else
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\nSET NOCOUNT ON\r\nINSERT INTO [{1}].[{0}] (", new object[] { t.Name, sqlSchema.SchemaName }));
					}
					while (!text.Equals("END_OF_ROW", StringComparison.Ordinal))
					{
						IEnumerable<Column> enumerable;
						if (!sqlSchema.AreForeignKeysEnforced)
						{
							enumerable = new List<Column>();
						}
						else
						{
							enumerable = sqlSchema.GetSelfReferentialColumnsForTable(t);
						}
						bool flag4;
						this.ReadColumn(context, br, text, t, sqlCommand, flag2, stringBuilder, stringBuilder2, enumerable, out flag4);
						flag3 = flag3 || flag4;
						text = br.ReadString();
						flag2 = true;
					}
					if (!flag3 && flag2)
					{
						sqlCommand.CommandType = CommandType.Text;
						string text2 = stringBuilder.ToString() + ") " + stringBuilder2.ToString() + ")";
						if (flag)
						{
							text2 += string.Format(CultureInfo.InvariantCulture, "SET IDENTITY_INSERT [{0}].[{1}] OFF", new object[] { sqlSchema.SchemaName, t.Name });
						}
						sqlCommand.CommandText = text2;
						num2 += 1L;
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Running import command {0}th, length:{1}:\n{2}", new object[] { num2, text2.Length, text2 }));
						sqlSess.ExecuteNonQuery(sqlCommand);
					}
				}
				text = br.ReadString();
			}
			if (num > 0L)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Deserialized {0} rows for table {1}, inserted {2} rows.", new object[] { num, t.Name, num2 }));
			}
			return num2;
		}

		// Token: 0x0600EB3E RID: 60222 RVA: 0x005C1AF4 File Offset: 0x005BFCF4
		private void ReadColumn(object context, SeekableBinaryReader br, string colName, Table t, SqlCommand cmd, bool hasCols, StringBuilder sqlInsertCols, StringBuilder sqlInsertVals, IEnumerable<Column> selfReferentialCols, out bool shouldSkip)
		{
			bool flag = false;
			foreach (Column column in selfReferentialCols)
			{
				if (colName == column.Name)
				{
					flag = true;
					break;
				}
			}
			Column column2 = t.LookupPhysicalColumns(colName);
			if (hasCols)
			{
				sqlInsertCols.Append(",");
				sqlInsertVals.Append(",");
			}
			sqlInsertCols.Append(column2.Name);
			int count = cmd.Parameters.Count;
			SqlParameter sqlParameter;
			object obj;
			string text = this.GetInsertValueForType(br, count, column2, out sqlParameter, out obj);
			if (sqlParameter != null)
			{
				cmd.Parameters.Add(sqlParameter);
			}
			shouldSkip = this.ShouldSkipDeserializationRow(context, column2.Name, obj);
			if (flag)
			{
				sqlInsertVals.Append("NULL");
				return;
			}
			text = this.GetSubstitution(column2.Name, t, text, sqlParameter);
			sqlInsertVals.Append(text);
		}

		// Token: 0x0600EB3F RID: 60223 RVA: 0x005C1BF8 File Offset: 0x005BFDF8
		private bool ListContains(List<string> list, string candidate)
		{
			foreach (string text in list)
			{
				if (string.Compare(text, candidate, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600EB40 RID: 60224 RVA: 0x005C1C50 File Offset: 0x005BFE50
		private string GetSubstitution(string columnName, Table tbl, string thisInsertVal, SqlParameter param)
		{
			string text = this.m_tblToColToVal[tbl][columnName];
			string text3;
			if (!columnName.Equals(text, StringComparison.Ordinal))
			{
				List<string> list = null;
				if (this.m_tblToIsFormattedColVal.TryGetValue(tbl, out list) && this.ListContains(list, columnName))
				{
					string text2;
					if (param == null)
					{
						text2 = "NULL";
					}
					else
					{
						text2 = param.ParameterName;
					}
					text3 = string.Format(CultureInfo.InvariantCulture, text, new object[] { text2 });
				}
				else
				{
					text3 = text;
				}
				this.tblSkipChecksum[tbl] = true;
			}
			else
			{
				text3 = thisInsertVal;
			}
			return text3;
		}

		// Token: 0x0600EB41 RID: 60225 RVA: 0x005C1CDC File Offset: 0x005BFEDC
		private string GetInsertValueForType(SeekableBinaryReader br, int parameterSuffix, Column c, out SqlParameter sqlParameter, out object colValue)
		{
			SqlDbType sqlDbType = (SqlDbType)br.ReadInt32();
			switch (sqlDbType)
			{
			case SqlDbType.BigInt:
			{
				colValue = br.ReadInt64();
				sqlParameter = new SqlParameter("@BIGINT" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS BIGINT)";
			}
			case SqlDbType.Binary:
			case SqlDbType.VarBinary:
			{
				byte[] array = br.ReadBytes(br.ReadInt32());
				sqlParameter = new SqlParameter("@BYTES" + parameterSuffix, array);
				string text = sqlParameter.ParameterName;
				colValue = array;
				if (array.Length > 8000)
				{
					return "CAST(" + text + " AS VARBINARY(MAX))";
				}
				return string.Concat(new object[]
				{
					"CAST(",
					text,
					" AS VARBINARY(",
					(array.Length == 0) ? 1 : array.Length,
					"))"
				});
			}
			case SqlDbType.Bit:
			{
				colValue = br.ReadBoolean();
				sqlParameter = new SqlParameter("@BIT" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS BIT)";
			}
			case SqlDbType.Char:
			case SqlDbType.VarChar:
			{
				string text2 = new string(br.ReadChars(br.ReadInt32()));
				sqlParameter = new SqlParameter("@STR" + parameterSuffix, text2);
				string text = sqlParameter.ParameterName;
				colValue = text2;
				if (text2.Length > 8000)
				{
					return "CAST(" + text + " AS VARCHAR(MAX))";
				}
				return string.Concat(new object[]
				{
					"CAST(",
					text,
					" AS VARCHAR(",
					(text2.Length == 0) ? 1 : text2.Length,
					"))"
				});
			}
			case SqlDbType.DateTime:
			{
				colValue = DateTime.FromBinary(br.ReadInt64());
				sqlParameter = new SqlParameter("@DATETIME" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS DATETIME)";
			}
			case SqlDbType.Decimal:
			{
				byte b;
				byte b2;
				if (c.BaseType == SqlDbType.Variant)
				{
					b = br.ReadByte();
					b2 = br.ReadByte();
				}
				else
				{
					b = c.Precision;
					b2 = c.Scale;
				}
				colValue = br.ReadDecimal();
				sqlParameter = new SqlParameter("@DECIMAL" + parameterSuffix, colValue);
				sqlParameter.Scale = b2;
				sqlParameter.Precision = b;
				return string.Concat(new string[]
				{
					"CAST(",
					sqlParameter.ParameterName,
					" AS DECIMAL(",
					b.ToString(CultureInfo.InvariantCulture),
					",",
					b2.ToString(CultureInfo.InvariantCulture),
					"))"
				});
			}
			case SqlDbType.Float:
			{
				colValue = br.ReadDouble();
				sqlParameter = new SqlParameter("@FLOAT" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS FLOAT)";
			}
			case SqlDbType.Int:
			{
				colValue = br.ReadInt32();
				sqlParameter = new SqlParameter("@INT" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS INT)";
			}
			case SqlDbType.NChar:
			case SqlDbType.NVarChar:
			{
				string text3 = new string(br.ReadChars(br.ReadInt32()));
				sqlParameter = new SqlParameter("@NSTR" + parameterSuffix, text3);
				string text = sqlParameter.ParameterName;
				colValue = text3;
				if (text3.Length > 4000)
				{
					return "CAST(" + text + " AS NVARCHAR(MAX))";
				}
				return string.Concat(new object[]
				{
					"CAST(",
					text,
					" AS NVARCHAR(",
					(text3.Length == 0) ? 1 : text3.Length,
					"))"
				});
			}
			case SqlDbType.UniqueIdentifier:
			{
				colValue = new Guid(br.ReadBytes(16));
				sqlParameter = new SqlParameter("@GUID" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS UNIQUEIDENTIFIER)";
			}
			case SqlDbType.SmallInt:
			{
				colValue = br.ReadInt16();
				sqlParameter = new SqlParameter("@SMALLINT" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS SMALLINT)";
			}
			case SqlDbType.TinyInt:
			{
				colValue = br.ReadByte();
				sqlParameter = new SqlParameter("@TINYINT" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS TINYINT)";
			}
			case SqlDbType.Xml:
			{
				colValue = br.ReadString();
				sqlParameter = new SqlParameter("@XML" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS XML)";
			}
			case SqlDbType.Udt:
				sqlParameter = null;
				colValue = null;
				return "NULL";
			case SqlDbType.Date:
			{
				colValue = DateTime.FromBinary(br.ReadInt64());
				sqlParameter = new SqlParameter("@DATE" + parameterSuffix, colValue);
				string text = sqlParameter.ParameterName;
				return "CAST(" + text + " AS DATE)";
			}
			}
			throw new InvalidOperationException("Cannot deserialize type" + sqlDbType);
		}

		// Token: 0x0600EB42 RID: 60226 RVA: 0x005C234C File Offset: 0x005C054C
		private long RunBulkCopy(object context, SeekableBinaryReader br, SqlSession sqlSess, Table t)
		{
			SqlBulkCopyOptions sqlBulkCopyOptions = (((t.BackupSetting & PartitionOptions.PreserveIdentity) != PartitionOptions.None) ? (SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.KeepNulls) : SqlBulkCopyOptions.KeepNulls);
			SqlSchema sqlSchema = this.m_tblToSchema[t];
			long num = 0L;
			long num2 = 0L;
			long num3 = 0L;
			long num4 = 0L;
			int num5 = 0;
			List<SqlBulkCopyColumnMapping> list = new List<SqlBulkCopyColumnMapping>();
			DataTable dataTable = new DataTable();
			this.BuildSchemaTable(t, dataTable, list);
			string text = br.ReadString();
			while (!text.Equals("END_OF_TABLE", StringComparison.Ordinal))
			{
				int num6 = 0;
				long position = br.Position;
				long num7 = 0L;
				while (!text.Equals("END_OF_TABLE", StringComparison.Ordinal) && num6 < this.bulkCopyBatchRow && num7 < (long)this.deserializedMaxBytesInBatch)
				{
					bool flag = false;
					bool flag2 = false;
					DataRow dataRow = dataTable.NewRow();
					num += 1L;
					num5++;
					if (num5 == 5000)
					{
						num5 = 0;
						this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "[RunBulkCopy]: Deserialized {0} rows for table {1}.", new object[] { num, t.Name }));
					}
					while (!text.Equals("END_OF_ROW", StringComparison.Ordinal))
					{
						IEnumerable<Column> enumerable;
						if (!sqlSchema.AreForeignKeysEnforced)
						{
							enumerable = new List<Column>();
						}
						else
						{
							enumerable = sqlSchema.GetSelfReferentialColumnsForTable(t);
						}
						bool flag3;
						this.ReadColumn(context, br, text, t, dataRow, enumerable, out flag3);
						flag2 = flag2 || flag3;
						text = br.ReadString();
						flag = true;
					}
					if (!flag2 && flag)
					{
						dataTable.Rows.Add(dataRow);
						num2 += 1L;
						num6++;
					}
					num7 = br.Position - position;
					text = br.ReadString();
				}
				if (num4 < num7)
				{
					num4 = num7;
				}
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "[RunBulkCopy]: Running ExecuteBulkCopy command {0}th: batch rows {1}, Bytes {2}, options {3}", new object[] { num3, num6, num7, sqlBulkCopyOptions }));
				string text2 = SqlSession.QuoteIdentifier(sqlSchema.SchemaName) + "." + SqlSession.QuoteIdentifier(t.Name);
				sqlSess.ExecuteBulkCopy(dataTable, text2, list.ToArray(), sqlBulkCopyOptions);
				dataTable.Rows.Clear();
				dataTable.AcceptChanges();
				num3 += 1L;
			}
			if (num > 0L)
			{
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "[RunBulkCopy]: Total Deserialized {0} rows for table {1}, inserted {2} rows; maxBytesInBatch {3}", new object[] { num, t.Name, num2, num4 }));
			}
			return num2;
		}

		// Token: 0x0600EB43 RID: 60227 RVA: 0x005C25EC File Offset: 0x005C07EC
		private void BuildSchemaTable(Table t, DataTable dataTable, List<SqlBulkCopyColumnMapping> bulkCopyColumnMappings)
		{
			foreach (Column column in t.GetPhysicalColumns())
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = this.SqlDbTypeToSystemType(column.BaseType);
				dataColumn.ColumnName = column.Name;
				dataTable.Columns.Add(dataColumn);
				SqlBulkCopyColumnMapping sqlBulkCopyColumnMapping = new SqlBulkCopyColumnMapping(dataColumn.ColumnName, dataColumn.ColumnName);
				bulkCopyColumnMappings.Add(sqlBulkCopyColumnMapping);
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "[BuildSchemaTable]: Generating Column - name {0}, type {1} for table {2}.", new object[] { column.Name, column.BaseType, t.Name }));
			}
			this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "[BuildSchemaTable]: Deserializing {0} columns for table {1}.", new object[]
			{
				dataTable.Columns.Count,
				t.Name
			}));
		}

		// Token: 0x0600EB44 RID: 60228 RVA: 0x005C270C File Offset: 0x005C090C
		private long RunBulkCopy2(object context, SeekableBinaryReader br, SqlSession sqlSess, Table t)
		{
			SqlBulkCopyOptions sqlBulkCopyOptions = (((t.BackupSetting & PartitionOptions.PreserveIdentity) != PartitionOptions.None) ? (SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.KeepNulls) : SqlBulkCopyOptions.KeepNulls);
			SqlSchema sqlSchema = this.m_tblToSchema[t];
			long num = 0L;
			using (SqlPartitionManager.BulkDataReaderFromBinaryStream bulkDataReaderFromBinaryStream = new SqlPartitionManager.BulkDataReaderFromBinaryStream(sqlSchema, t, br, this, context))
			{
				string text = SqlSession.QuoteIdentifier(sqlSchema.SchemaName) + "." + SqlSession.QuoteIdentifier(t.Name);
				sqlSess.ExecuteBulkCopy(bulkDataReaderFromBinaryStream, text, sqlBulkCopyOptions, bulkDataReaderFromBinaryStream.ColumnMappings, true, this.bulkCopyBatchRow, this.bulkCopyTimeout);
				num = bulkDataReaderFromBinaryStream.InsertedRowCount;
				if (bulkDataReaderFromBinaryStream.RowCount > 0L)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "[RunBulkCopy2]: Total Deserialized {0} rows for table {1}, inserted {2} rows; maxBytesInOneRow: {3}", new object[] { bulkDataReaderFromBinaryStream.RowCount, t.Name, num, bulkDataReaderFromBinaryStream.MaxBytesInOneRow }));
				}
			}
			return num;
		}

		// Token: 0x0600EB45 RID: 60229 RVA: 0x005C2820 File Offset: 0x005C0A20
		private Type SqlDbTypeToSystemType(SqlDbType sqlType)
		{
			if (sqlType == SqlDbType.Char)
			{
				return typeof(string);
			}
			if (sqlType != SqlDbType.Xml)
			{
				switch (sqlType)
				{
				case SqlDbType.Udt:
					return typeof(object);
				case SqlDbType.Date:
					return typeof(DateTime);
				}
				return SqlSchema.SqlDbTypeToSystemType(sqlType);
			}
			return typeof(string);
		}

		// Token: 0x0600EB46 RID: 60230 RVA: 0x005C2884 File Offset: 0x005C0A84
		private void ReadColumn(object context, SeekableBinaryReader br, string colName, Table t, DataRow row, IEnumerable<Column> selfReferentialCols, out bool shouldSkip)
		{
			bool flag = false;
			foreach (Column column in selfReferentialCols)
			{
				if (colName == column.Name)
				{
					flag = true;
					break;
				}
			}
			Column column2 = t.LookupPhysicalColumns(colName);
			object obj = this.GetColumnValueForType(br, column2);
			shouldSkip = this.ShouldSkipDeserializationRow(context, column2.Name, obj);
			if (flag)
			{
				return;
			}
			obj = this.GetSubstitution(t, column2, obj);
			if (obj != null)
			{
				row[column2.Name] = obj;
			}
		}

		// Token: 0x0600EB47 RID: 60231 RVA: 0x005C2924 File Offset: 0x005C0B24
		private object GetSubstitution(Table tbl, Column c, object colValue)
		{
			string text = this.m_tblToColToVal[tbl][c.Name];
			if (!c.Name.Equals(text, StringComparison.Ordinal))
			{
				this.tblSkipChecksum[tbl] = true;
				return this.StringConvertToSystemType(c.BaseType, text);
			}
			return colValue;
		}

		// Token: 0x0600EB48 RID: 60232 RVA: 0x005C2974 File Offset: 0x005C0B74
		private object StringConvertToSystemType(SqlDbType sqlType, string value)
		{
			char[] array = new char[] { '\'' };
			value = value.Trim(array);
			try
			{
				switch (sqlType)
				{
				case SqlDbType.BigInt:
					return Convert.ToInt64(value);
				case SqlDbType.Binary:
				case SqlDbType.VarBinary:
					return value.ToCharArray();
				case SqlDbType.Bit:
					return Convert.ToBoolean(Convert.ToInt16(value));
				case SqlDbType.Char:
				case SqlDbType.NChar:
				case SqlDbType.NVarChar:
				case SqlDbType.VarChar:
				case SqlDbType.Xml:
					return value;
				case SqlDbType.DateTime:
				case SqlDbType.Date:
					return Convert.ToDateTime(value);
				case SqlDbType.Decimal:
					return Convert.ToDecimal(value);
				case SqlDbType.Float:
					return Convert.ToDouble(value);
				case SqlDbType.Int:
					return Convert.ToInt32(value);
				case SqlDbType.UniqueIdentifier:
				{
					Guid guid;
					if (Guid.TryParse(value, out guid))
					{
						return guid;
					}
					throw new InvalidOperationException(value + " cannot be converted to Guid");
				}
				case SqlDbType.SmallInt:
					return Convert.ToInt16(value);
				case SqlDbType.TinyInt:
					return Convert.ToByte(value);
				case SqlDbType.Udt:
					return value;
				}
				throw new InvalidOperationException("SqlType " + sqlType.ToString() + " cannot be converted from string value to system type");
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(value + " cannot be converted.", ex);
			}
			object obj;
			return obj;
		}

		// Token: 0x0600EB49 RID: 60233 RVA: 0x005C2B38 File Offset: 0x005C0D38
		private object GetColumnValueForType(SeekableBinaryReader br, Column c)
		{
			SqlDbType sqlDbType = (SqlDbType)br.ReadInt32();
			switch (sqlDbType)
			{
			case SqlDbType.BigInt:
				return br.ReadInt64();
			case SqlDbType.Binary:
			case SqlDbType.VarBinary:
				return br.ReadBytes(br.ReadInt32());
			case SqlDbType.Bit:
				return br.ReadBoolean();
			case SqlDbType.Char:
			case SqlDbType.VarChar:
				return new string(br.ReadChars(br.ReadInt32()));
			case SqlDbType.DateTime:
				return DateTime.FromBinary(br.ReadInt64());
			case SqlDbType.Decimal:
				if (c.BaseType == SqlDbType.Variant)
				{
					br.ReadByte();
					br.ReadByte();
				}
				else
				{
					byte precision = c.Precision;
					byte scale = c.Scale;
				}
				return br.ReadDecimal();
			case SqlDbType.Float:
				return br.ReadDouble();
			case SqlDbType.Int:
				return br.ReadInt32();
			case SqlDbType.NChar:
			case SqlDbType.NVarChar:
				return new string(br.ReadChars(br.ReadInt32()));
			case SqlDbType.UniqueIdentifier:
				return new Guid(br.ReadBytes(16));
			case SqlDbType.SmallInt:
				return br.ReadInt16();
			case SqlDbType.TinyInt:
				return br.ReadByte();
			case SqlDbType.Xml:
				return br.ReadString();
			case SqlDbType.Udt:
				return null;
			case SqlDbType.Date:
				return DateTime.FromBinary(br.ReadInt64());
			}
			throw new InvalidOperationException("Cannot deserialize type" + sqlDbType);
		}

		// Token: 0x0600EB4A RID: 60234 RVA: 0x005C2D24 File Offset: 0x005C0F24
		private int GetChecksum(SqlSession sqlSess, SqlPartitionKey partKey, Table t, string[] columns, SqlSchema schema)
		{
			int num = 0;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				string text = string.Format(CultureInfo.InvariantCulture, "\r\nselect checksum_agg(binary_checksum({0})) as checksum from {1}.{2} where {3}\r\n", new object[]
				{
					string.Join(",", columns),
					SqlSession.QuoteIdentifier(schema.SchemaName),
					SqlSession.QuoteIdentifier(t.Name),
					this.GetSqlWhere(t, partKey, sqlCommand)
				});
				sqlCommand.CommandText = text;
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandTimeout = 0;
				try
				{
					object obj = sqlSess.ExecuteScalar(sqlCommand);
					if (obj != null && !Convert.IsDBNull(obj))
					{
						num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
					}
				}
				catch (Exception ex)
				{
					this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Querying checksum of table {0} on partKey {1} happened exception {2}.", new object[] { t.Name, partKey, ex }));
				}
				this.m_log.Debug(string.Format(CultureInfo.InvariantCulture, "Checksum of table {0} on partKey {1}: [{2}], query: {3}", new object[] { t.Name, partKey, num, text }));
			}
			return num;
		}

		// Token: 0x0600EB4B RID: 60235 RVA: 0x005C2E88 File Offset: 0x005C1088
		private string GetSqlWhere(Table t, SqlPartitionKey partKey, SqlCommand sqlCmd)
		{
			string text = null;
			string text2 = SqlSession.QuoteIdentifier(t.PartitionColumn.Name);
			if (partKey.IsRange)
			{
				text = text2 + ">=" + partKey.BindRangePointToSqlCommand(sqlCmd, true);
				text += " AND ";
				text = text + text2 + "<=" + partKey.BindRangePointToSqlCommand(sqlCmd, false);
			}
			else
			{
				text = text2 + "=" + partKey.BindToSqlCommand(sqlCmd);
			}
			if (SPKillSwitch.IsActivated(SqlPartitionManager.RemovePredInChecksumQueryKillSwitch, "12/11/2017", "RemovePredInChecksumQueryKillSwitch"))
			{
				foreach (string text3 in this.m_tblFilterPredicates[t])
				{
					text = text + " AND " + text3;
				}
			}
			return text;
		}

		// Token: 0x0600EB4C RID: 60236 RVA: 0x005C2F64 File Offset: 0x005C1164
		protected virtual bool ShouldSkipDeserializationRow(object context, string columnName, object columnValue)
		{
			return false;
		}

		// Token: 0x040093C1 RID: 37825
		private const string commaDelimiter = ",";

		// Token: 0x040093C2 RID: 37826
		private const int tokenCount = 4;

		// Token: 0x040093C3 RID: 37827
		private int bulkCopyBatchRow = 1000;

		// Token: 0x040093C4 RID: 37828
		private int deserializedMaxBytesInBatch = 1048576;

		// Token: 0x040093C5 RID: 37829
		private int bulkCopyTimeout = 600;

		// Token: 0x040093C6 RID: 37830
		private int bulkCopyMode = 2;

		// Token: 0x040093C7 RID: 37831
		private static readonly Guid RemovePredInChecksumQueryKillSwitch = new Guid("39401546-0E3C-4D26-B573-3E5EE43B6F1A");

		// Token: 0x040093C8 RID: 37832
		private static readonly Guid ChecksumEnabledInBackupKillSwitch = new Guid("EADC46E8-06F1-447C-9258-82290421A9FB");

		// Token: 0x040093C9 RID: 37833
		private static readonly Guid ChecksumEnabledInRestoreKillSwitch = new Guid("07CE96B1-A6B2-4C2C-A385-17A1234FB8F1");

		// Token: 0x040093CA RID: 37834
		private static readonly Guid ChecksumEnabledOnDocStreamsKillSwitch = new Guid("B53004B5-1486-4441-AA2C-A57626ADD287");

		// Token: 0x040093CB RID: 37835
		private bool schemaTableWithRowDataSerializedKillSwitch;

		// Token: 0x040093CC RID: 37836
		private Dictionary<Table, bool> tblSkipChecksum;

		// Token: 0x040093CD RID: 37837
		private IEnumerable<SqlSchema> m_schemas;

		// Token: 0x040093CE RID: 37838
		protected SPLog m_log;

		// Token: 0x040093CF RID: 37839
		private Dictionary<Table, Dictionary<string, string>> m_tblToColToVal;

		// Token: 0x040093D0 RID: 37840
		private Dictionary<Table, List<string>> m_tblToIsFormattedColVal;

		// Token: 0x040093D1 RID: 37841
		private Dictionary<Table, List<string>> m_tblFilterPredicates;

		// Token: 0x040093D2 RID: 37842
		private Dictionary<SqlSchema, List<Table>> m_schemaToTbl;

		// Token: 0x040093D3 RID: 37843
		private Dictionary<Table, SqlSchema> m_tblToSchema;

		// Token: 0x040093D4 RID: 37844
		private Dictionary<string, SqlSchema> m_schemasByName;

		// Token: 0x0200169A RID: 5786
		internal class BulkDataReaderFromBinaryStream : BulkDataReader
		{
			// Token: 0x0600EB78 RID: 60280 RVA: 0x005C3418 File Offset: 0x005C1618
			internal BulkDataReaderFromBinaryStream(SqlSchema schema, Table table, SeekableBinaryReader binaryReader, SqlPartitionManager sqlPartitionManager, object context)
			{
				this.schema = schema;
				this.table = table;
				this.binaryReader = binaryReader;
				this.sqlPartitionManager = sqlPartitionManager;
				this.log = sqlPartitionManager.m_log;
				this.context = context;
				this.BuildSchemaTable();
			}

			// Token: 0x170047F0 RID: 18416
			// (get) Token: 0x0600EB79 RID: 60281 RVA: 0x005C3458 File Offset: 0x005C1658
			// (set) Token: 0x0600EB7A RID: 60282 RVA: 0x005C3460 File Offset: 0x005C1660
			internal long RowCount { get; private set; }

			// Token: 0x170047F1 RID: 18417
			// (get) Token: 0x0600EB7B RID: 60283 RVA: 0x005C3469 File Offset: 0x005C1669
			// (set) Token: 0x0600EB7C RID: 60284 RVA: 0x005C3471 File Offset: 0x005C1671
			internal long InsertedRowCount { get; private set; }

			// Token: 0x170047F2 RID: 18418
			// (get) Token: 0x0600EB7D RID: 60285 RVA: 0x005C347A File Offset: 0x005C167A
			// (set) Token: 0x0600EB7E RID: 60286 RVA: 0x005C3482 File Offset: 0x005C1682
			internal long MaxBytesInOneRow { get; private set; }

			// Token: 0x170047F3 RID: 18419
			// (get) Token: 0x0600EB7F RID: 60287 RVA: 0x005C348B File Offset: 0x005C168B
			protected override string SchemaName
			{
				get
				{
					return this.schema.SchemaName;
				}
			}

			// Token: 0x170047F4 RID: 18420
			// (get) Token: 0x0600EB80 RID: 60288 RVA: 0x005C3498 File Offset: 0x005C1698
			protected override string TableName
			{
				get
				{
					return this.table.Name;
				}
			}

			// Token: 0x0600EB81 RID: 60289 RVA: 0x005C34A5 File Offset: 0x005C16A5
			protected override void BuildSchemaTable()
			{
				this.sqlPartitionManager.BuildSchemaTable(this.table, this.schemaTable, this.columnMappings);
			}

			// Token: 0x0600EB82 RID: 60290 RVA: 0x005C34C4 File Offset: 0x005C16C4
			public override bool Read()
			{
				bool flag = false;
				string text = this.binaryReader.ReadString();
				while (!flag && !text.Equals("END_OF_TABLE", StringComparison.Ordinal))
				{
					long position = this.binaryReader.Position;
					bool flag2 = false;
					bool flag3 = false;
					this.rowValue = base.GetSchemaTable().NewRow();
					this.RowCount += 1L;
					this.rowCount5000++;
					if (this.rowCount5000 == 5000)
					{
						this.rowCount5000 = 0;
						this.log.Debug(string.Format(CultureInfo.InvariantCulture, "[BulkDataReaderFromBinaryStream]: Read {0}th row for table {1}.", new object[]
						{
							this.RowCount,
							this.table.Name
						}));
					}
					while (!text.Equals("END_OF_ROW", StringComparison.Ordinal))
					{
						IEnumerable<Column> enumerable;
						if (!this.schema.AreForeignKeysEnforced)
						{
							enumerable = new List<Column>();
						}
						else
						{
							enumerable = this.schema.GetSelfReferentialColumnsForTable(this.table);
						}
						bool flag4;
						this.sqlPartitionManager.ReadColumn(this.context, this.binaryReader, text, this.table, this.rowValue, enumerable, out flag4);
						flag3 = flag3 || flag4;
						text = this.binaryReader.ReadString();
						flag2 = true;
					}
					if (!flag3)
					{
						if (flag2)
						{
							flag = true;
							this.InsertedRowCount += 1L;
							long num = this.binaryReader.Position - position;
							if (this.MaxBytesInOneRow < num)
							{
								this.MaxBytesInOneRow = num;
							}
						}
					}
					else
					{
						text = this.binaryReader.ReadString();
					}
				}
				return flag;
			}

			// Token: 0x0600EB83 RID: 60291 RVA: 0x005C3653 File Offset: 0x005C1853
			public override object GetValue(int i)
			{
				if (this.rowValue != null)
				{
					return this.rowValue[i];
				}
				throw new InvalidOperationException("Cannot get value from source!");
			}

			// Token: 0x040093D9 RID: 37849
			private Table table;

			// Token: 0x040093DA RID: 37850
			private SqlSchema schema;

			// Token: 0x040093DB RID: 37851
			private SeekableBinaryReader binaryReader;

			// Token: 0x040093DC RID: 37852
			private SqlPartitionManager sqlPartitionManager;

			// Token: 0x040093DD RID: 37853
			private SPLog log;

			// Token: 0x040093DE RID: 37854
			private object context;

			// Token: 0x040093DF RID: 37855
			private DataRow rowValue;

			// Token: 0x040093E0 RID: 37856
			private int rowCount5000;
		}
	}
}
