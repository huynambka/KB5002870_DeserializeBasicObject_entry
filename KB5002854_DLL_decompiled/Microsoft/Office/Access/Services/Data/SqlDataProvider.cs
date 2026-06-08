using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class SqlDataProvider : SqlDataProviderCommon, IDataProvider, IReadOnlyDataProvider
{
	private class SourceContext : IDataSourceContext
	{
		public SqlString GetQualifiedOptAliasedSourceName(string objectName, string schemaName)
		{
			return SqlString.QualifiedIdentifier(schemaName, objectName);
		}

		public SqlString GetQualifiedUnaliasedSourceName(string objectName)
		{
			return SqlString.QualifiedIdentifier("Access", objectName);
		}
	}

	private const string ArgumentColumnName = "Argument";

	private const string EstimatedRowsColumnName = "EstimateRows";

	private const int ImportDataTimeout = 90;

	private static SqlDataProvider s_instance = new SqlDataProvider();

	private static SourceContext s_sourceContext = new SourceContext();

	public static SqlDataProvider Default => s_instance;

	public DataTable GetData(Application application, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, string sortExpression, IDictionary<string, object> queryParameters, int startRow, int endRow, bool retrieveExactRowCount, ref int totalRowCount)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetData");
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
			SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			GetCommandDataText(objectSchema, secureSqlCommand, s_sourceContext, fields, restriction, filter, sortExpression, queryParameters, startRow, endRow, application.FullTextEnabled);
			monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
			using (SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged(commandScope))
			{
				long ticks = DateTime.Now.Ticks;
				dataTable.Load(reader);
				long ticks2 = DateTime.Now.Ticks;
				ULS.SendTraceTag(2409938u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetData: DataTable.Load took {0} ms.", (ticks2 - ticks) / 10000);
				monitoredScopeToLogResponseData.AppendNote("query_time", (ticks2 - ticks) / 10000);
			}
			monitoredScopeToLogResponseData.AppendNote("startRow", startRow);
			monitoredScopeToLogResponseData.AppendNote("endRow", endRow);
			monitoredScopeToLogResponseData.AppendNote("retdata_rows", dataTable.Rows.Count);
			AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessPerformanceLoggingSerializeDatatable);
			if (accessFeature.IsFeatureFlighted())
			{
				long ticks3 = DateTime.Now.Ticks;
				long num = 0L;
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				foreach (DataRow row in dataTable.Rows)
				{
					foreach (DataColumn column in dataTable.Columns)
					{
						num += javaScriptSerializer.Serialize(row[column]).Length;
					}
				}
				monitoredScopeToLogResponseData.AppendNote("serialize_time", (DateTime.Now.Ticks - ticks3) / 10000);
				monitoredScopeToLogResponseData.AppendNote("retdata_bytes", num);
			}
			int num2 = startRow + dataTable.Rows.Count - 1;
			if (startRow > 0 && dataTable.Rows.Count == 0)
			{
				secureSqlCommand.CommandText = GetCommandTextToCalculateExactRowCount(secureSqlCommand, objectSchema, fields, restriction, filter, application.FullTextEnabled, queryParameters);
				totalRowCount = (int)secureSqlCommand.ExecuteScalarLogged();
			}
			else if (num2 < endRow)
			{
				totalRowCount = num2;
			}
			else if (totalRowCount == 0 || num2 > totalRowCount || num2 == startRow || !string.IsNullOrEmpty(restriction) || filter != null)
			{
				totalRowCount = 0;
				if (retrieveExactRowCount || objectSchema.Type == SqlSourceType.InlineTVF)
				{
					secureSqlCommand.CommandText = GetCommandTextToCalculateExactRowCount(secureSqlCommand, objectSchema, fields, restriction, filter, application.FullTextEnabled, queryParameters);
					totalRowCount = (int)secureSqlCommand.ExecuteScalarLogged(commandScope);
				}
				else
				{
					totalRowCount = ElevatePrivilegesAndGetApproximateRowCount(application, user, objectSchema, startRow, endRow, dataTable.Rows.Count, totalRowCount, fields, restriction, filter, queryParameters);
					monitoredScopeToLogResponseData.AppendNote("approxRowCount", totalRowCount);
					if (totalRowCount < num2)
					{
						totalRowCount = num2;
					}
				}
			}
			monitoredScopeToLogResponseData.AppendNote("totalRowCount", totalRowCount);
			List<DataColumn> list = new List<DataColumn>();
			int i;
			for (i = 0; i < objectSchema.Keys.Count; i++)
			{
				if (fields == null || fields.Any((FieldInfo fieldInfo) => fieldInfo.FieldName == objectSchema.Keys[i].Name))
				{
					list.Add(dataTable.Columns[objectSchema.Keys[i].Name]);
				}
			}
			ULS.SendTraceTag(5017921u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetData: Primary Key: [{0}]", string.Join(",", list.Select((DataColumn key) => key.ColumnName).ToArray()));
			try
			{
				dataTable.PrimaryKey = list.ToArray();
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(5017922u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetData: ObjectSchema Keys: [{0}], Fields: [{1}]", string.Join(",", objectSchema.Keys.Select((Column key) => key.Name).ToArray()), string.Join(",", fields.Select((FieldInfo fieldInfo) => fieldInfo.FieldName).ToArray()));
				throw;
			}
			if (dataTable.Columns.Contains(SqlDataProviderCommon.RowNumber.ToString()))
			{
				dataTable.Columns.Remove(SqlDataProviderCommon.RowNumber.ToString());
			}
			return dataTable;
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(1852952u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetData: Overflow exception thrown during the operation. Error Message will be shown to the user");
			AccessException ex3 = new AccessException(AccessServerMessageId.AccessSqlException_SqlError8115);
			monitoredScopeToLogResponseData.SetErrorDetails(ex3);
			throw ex3;
		}
		catch (SqlException errorDetails)
		{
			ULS.SendTraceTag(1598988u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetData: SQL Exception thrown during the operation.");
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(139871u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "SqlDataProvider.GetData: Exception thrown: {{{0}}}", ex4);
			monitoredScopeToLogResponseData.SetErrorDetails(ex4);
			throw;
		}
	}

	public int Delete(Application application, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, List<IDictionary> conditionsArray)
	{
		int rowsDeleted = 0;
		try
		{
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Delete);
			SqlRetryUtil.TransactionalSession session = delegate
			{
				ULS.PerfmonEvent(PCID.AsDalTotalSQLWriteAttempts);
				ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailuresBase);
				SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #ActionEventContext (Id INT PRIMARY KEY, IsActionEventTriggered BIT); INSERT INTO #ActionEventContext VALUES (1,0);"));
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #Context (ID INT PRIMARY KEY, isTopLevel BIT)\r\nINSERT INTO #Context VALUES (1,1)\r\n"));
				string sourceName = objectSchema.ObjectName;
				if (objectSchema.Type == SqlSourceType.View || objectSchema.Type == SqlSourceType.InlineTVF)
				{
					conditionsArray = GetBaseTableNameAndConditionsForDelete(objectSchema, conditionsArray, out sourceName);
				}
				AccessObjectSchema objectSchema2 = objectSchemaStore.GetObjectSchema(sourceName);
				IEnumerable<Column> enumerable = objectSchema2.Columns.Values.Where((Column col) => col.Properties.Image);
				SqlString sqlString = SqlString.Format("WHERE {0}", SqlDataProviderCommon.GetConditionsClause(conditionsArray, secureSqlCommand, doNotParameterizeValues: true));
				if (enumerable.Count() > 0)
				{
					sqlStringBuilder.Append(ImageDataProvider.GetDeleteImagesAfterDeleteCommandText(enumerable, sourceName, sqlString));
				}
				else
				{
					sqlStringBuilder.Append(SqlString.Format("DELETE FROM {0} {1};", SqlString.QualifiedIdentifier("Access", sourceName), sqlString));
					sqlStringBuilder.AppendLine(SqlString.Constant(" SELECT @@rowCount;"));
				}
				sqlStringBuilder.Append(SqlString.Constant("DROP TABLE #Context; "));
				sqlStringBuilder.Append(SqlString.Constant("SELECT IsActionEventTriggered FROM #ActionEventContext WHERE Id=1;DROP TABLE #ActionEventContext;"));
				secureSqlCommand.CommandText = sqlStringBuilder.ToString();
				SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "Delete");
				try
				{
					secureSqlCommand.Transaction = sqlTransaction;
					using DataSet dataSet = new DataSet();
					dataSet.Locale = CultureInfo.InvariantCulture;
					secureSqlCommand.FillLogged(dataSet, commandScope);
					int num = dataSet.Tables.Count - 1;
					int index = num - 1;
					rowsDeleted = (int)dataSet.Tables[index].Rows[0][0];
					sqlTransaction.Commit();
					if ((bool)dataSet.Tables[num].Rows[0][0])
					{
						ActionEventManager.ProcessPendingActionEvents(application, user);
					}
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch
				{
					ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailures);
					sqlTransaction.Rollback();
					throw;
				}
			};
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		}
		catch (SqlException)
		{
			ULS.SendTraceTag(1598989u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Delete: SQL Exception thrown during the delete operation.");
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(139874u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "SqlDataProvider.Delete: Exception thrown: {{{0}}}", ex2);
			throw;
		}
		return rowsDeleted;
	}

	public int DeleteAll(Application application, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore)
	{
		int rowsDeleted = 0;
		try
		{
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Delete);
			SqlRetryUtil.TransactionalSession session = delegate
			{
				ULS.PerfmonEvent(PCID.AsDalTotalSQLWriteAttempts);
				ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailuresBase);
				SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #ActionEventContext (Id INT PRIMARY KEY, IsActionEventTriggered BIT); INSERT INTO #ActionEventContext VALUES (1,0);"));
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #Context (ID INT PRIMARY KEY, isTopLevel BIT)\r\nINSERT INTO #Context VALUES (1,1)\r\n"));
				string baseTableName = ImageDataProvider.GetBaseTableName(objectSchema.ObjectName, objectSchema.Columns.Keys.FirstOrDefault(), secureSqlCommand);
				AccessObjectSchema objectSchema2 = objectSchemaStore.GetObjectSchema(baseTableName);
				IEnumerable<Column> enumerable = objectSchema2.Columns.Values.Where((Column col) => col.Properties.Image);
				if (enumerable.Count() > 0)
				{
					sqlStringBuilder.Append(ImageDataProvider.GetDeleteImagesAfterDeleteCommandText(enumerable, baseTableName, null));
				}
				else
				{
					sqlStringBuilder.Append(SqlString.Format("DELETE FROM {0} ;", SqlString.QualifiedIdentifier("Access", objectSchema.ObjectName)));
					sqlStringBuilder.AppendLine(SqlString.Constant(" SELECT @@rowCount;"));
				}
				sqlStringBuilder.Append(SqlString.Constant("DROP TABLE #Context; "));
				sqlStringBuilder.Append(SqlString.Constant("SELECT IsActionEventTriggered FROM #ActionEventContext WHERE Id=1;DROP TABLE #ActionEventContext;"));
				secureSqlCommand.CommandText = sqlStringBuilder.ToString();
				SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "DeleteAll");
				try
				{
					secureSqlCommand.Transaction = sqlTransaction;
					using DataSet dataSet = new DataSet();
					dataSet.Locale = CultureInfo.InvariantCulture;
					secureSqlCommand.FillLogged(dataSet, commandScope);
					int num = dataSet.Tables.Count - 1;
					int index = num - 1;
					rowsDeleted = (int)dataSet.Tables[index].Rows[0][0];
					sqlTransaction.Commit();
					if ((bool)dataSet.Tables[num].Rows[0][0])
					{
						ActionEventManager.ProcessPendingActionEvents(application, user);
					}
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch
				{
					ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailures);
					sqlTransaction.Rollback();
					throw;
				}
			};
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		}
		catch (SqlException)
		{
			ULS.SendTraceTag(4255878u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.DeleteAll: SQL Exception thrown during the delete operation.");
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4255879u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "SqlDataProvider.DeleteAll: Exception thrown: {{{0}}}", ex2);
			throw;
		}
		return rowsDeleted;
	}

	public DataTable ResyncRow(Application application, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, IDictionary conditions, IDictionary<string, object> queryParameters)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "ResyncRow");
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			string schemaName = ((objectSchema.Type == SqlSourceType.Table) ? "Access" : "AccessRunTime");
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
			SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
			sqlStringBuilder.AppendLine(SqlUtil.SetTransactionLevel(IsolationLevel.ReadCommitted));
			sqlStringBuilder.Append(SqlString.Format("SELECT {0} FROM {1} {2} WHERE {3}", SqlDataProviderCommon.GetAliasedFieldList(objectSchema, fields), SqlDataProviderCommon.GetSourceInformation(objectSchema, fields, null, secureSqlCommand, null, s_sourceContext, schemaName), SqlDataProviderCommon.ProcessQueryParameters(objectSchema, secureSqlCommand, queryParameters), SqlDataProviderCommon.GetConditionsClause(conditions, secureSqlCommand, objectSchema.ObjectName)));
			secureSqlCommand.CommandText = sqlStringBuilder.ToString();
			monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
			using SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged(commandScope);
			dataTable.Load(reader);
		}
		catch (SqlException errorDetails)
		{
			ULS.SendTraceTag(1598990u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.ResyncRow: SQL Exception thrown during the operation.");
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(139875u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "SqlDataProvider.ResyncRow: Exception thrown: {{{0}}}", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
		return dataTable;
	}

	public DataTable FixupRow(Application application, CurrentUser user, AccessObjectSchema objectSchema, int key, IDictionary<string, object> queryParameters, IDictionary<string, object> whatIfValues)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "FixupRow");
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			int value = 0;
			Dictionary<string, SqlString> dictionary = new Dictionary<string, SqlString>();
			SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(1024);
			sqlStringBuilder.AppendConstant(" SELECT DISTINCT ");
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
			SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			string text = string.Empty;
			dictionary.Add(objectSchema.Keys[0].Name, SqlString.Constant("@p") + SqlString.ValueAsConstant(value));
			secureSqlCommand.Parameters.AddWithValue("@p" + value++, key);
			foreach (KeyValuePair<string, object> whatIfValue in whatIfValues)
			{
				dictionary.Add(whatIfValue.Key, SqlString.Constant("@p") + SqlString.ValueAsConstant(value));
				secureSqlCommand.Parameters.AddWithValue("@p" + value++, SqlUtil.ToNullableSqlValue(whatIfValue.Value));
				if (string.IsNullOrEmpty(text))
				{
					text = ((QueryColumn)objectSchema.Columns[whatIfValue.Key]).BaseTableName;
				}
			}
			sqlStringBuilder.Append(SqlDataProviderCommon.GrabFieldsForRowFixUp(objectSchema, dictionary, text, key).Aggregate((SqlString a, SqlString b) => a + SqlString.Constant(", ") + b));
			sqlStringBuilder.Append(SqlString.Format(" FROM {0} ", SqlString.QualifiedIdentifier("AccessRunTime", objectSchema.ObjectName)));
			IEnumerable<SqlString> whereClauseForFixUpDepdency = GetWhereClauseForFixUpDepdency(objectSchema, dictionary, secureSqlCommand);
			if (whereClauseForFixUpDepdency.Count() > 0)
			{
				sqlStringBuilder.AppendConstant(" WHERE ");
				sqlStringBuilder.Append(whereClauseForFixUpDepdency.Aggregate((SqlString a, SqlString b) => a + SqlString.Constant(" AND ") + b));
			}
			secureSqlCommand.CommandText = sqlStringBuilder.ToString();
			monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
			using (SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged(commandScope))
			{
				dataTable.Load(reader);
			}
			DataRow dataRow = dataTable.NewRow();
			foreach (DataRow row in dataTable.Rows)
			{
				foreach (DataColumn column in dataTable.Columns)
				{
					if (!dataRow[column].Equals(DBNull.Value))
					{
						if (!row[column].Equals(DBNull.Value) && !dataRow[column].Equals(row[column]))
						{
							return dataTable;
						}
					}
					else
					{
						dataRow[column] = row[column];
					}
				}
			}
			dataTable.Rows.Clear();
			dataTable.Rows.Add(dataRow);
			dataTable.AcceptChanges();
			return dataTable;
		}
		catch (SqlException errorDetails)
		{
			ULS.SendTraceTag(1598991u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.FixupRow: SQL Exception thrown during the operation.");
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(791649u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "SqlDataProvider.FixupRow: Exception thrown: {{{0}}}", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
	}

	public DataTable GetSearchData(Application application, CurrentUser user, AccessObjectSchema objectSchema, string sourceName, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetSearchData");
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			using DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
			SecureSqlCommand command = commandScope.CreateCommand();
			SqlDataProviderCommon.GetSearchResultsCommand(command, sourceName, boundField, primaryDisplayField, secondaryDisplayField, primaryLookupDisplayField, secondaryLookupDisplayField, maxResults, userInput, s_sourceContext, objectSchema);
			monitoredScopeToLogResponseData.AppendNote(command);
			long ticks = DateTime.Now.Ticks;
			command.FillLogged(dataSet, commandScope);
			monitoredScopeToLogResponseData.AppendNote("query_time", (DateTime.Now.Ticks - ticks) / 10000);
			monitoredScopeToLogResponseData.AppendNote("tables_count", dataSet.Tables.Count);
			for (int i = 0; i < dataSet.Tables.Count; i++)
			{
				monitoredScopeToLogResponseData.AppendNote(string.Format(CultureInfo.InvariantCulture, "rows_count{0}", new object[1] { i }), dataSet.Tables[i].Rows.Count);
			}
			return SqlDataProviderCommon.CombinedSearchResult(dataSet);
		}
		catch (SqlException)
		{
			ULS.SendTraceTag(1598992u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetSearchResults: SQL Exception thrown during the operation.");
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(824984u, ULSCat.msoulscat_ACCSRV_Data, ex2, "Exception thrown in SqlDataProvider.GetSearchResults ");
			throw;
		}
	}

	public bool ShouldResyncModifiedRow()
	{
		return false;
	}

	public object[] Update(Application application, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, int keyValue, string[] identifiers, object[] newValues, object[] oldValues, IDictionary<string, object> queryParameters)
	{
		try
		{
			object[] resultRow = new object[identifiers.Length];
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read | UserPrivileges.Update);
			SqlRetryUtil.TransactionalSession session = delegate
			{
				ULS.PerfmonEvent(PCID.AsDalTotalSQLWriteAttempts);
				ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailuresBase);
				SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #ActionEventContext (Id INT PRIMARY KEY, IsActionEventTriggered BIT); INSERT INTO #ActionEventContext VALUES (1,0);"));
				sqlStringBuilder.AppendConstant("CREATE TABLE #Context (ID INT PRIMARY KEY, isTopLevel BIT)\r\nINSERT INTO #Context VALUES (1,1)\r\n");
				string text = ((objectSchema.Type == SqlSourceType.Table) ? "Access" : "AccessRunTime");
				string[] uniqueIdentifiers;
				object[][] uniqueValues;
				if (objectSchema.Type == SqlSourceType.View || objectSchema.Type == SqlSourceType.InlineTVF)
				{
					GetUniqueIdentifiersAndValues(values: new object[1][] { newValues }, objectSchema: objectSchema, identifiers: identifiers, uniqueIdentifiers: out uniqueIdentifiers, uniqueValues: out uniqueValues);
				}
				else
				{
					uniqueIdentifiers = identifiers;
					uniqueValues = new object[1][] { newValues };
				}
				sqlStringBuilder.Append(SqlString.Format(" UPDATE {0} {1} SET {2} WHERE {3} AND {4} = {5}", SqlString.QualifiedIdentifier(text, objectSchema.ObjectName), SqlDataProviderCommon.ProcessQueryParameters(objectSchema, secureSqlCommand, queryParameters), SqlDataProviderCommon.GetSetClause(objectSchema, uniqueIdentifiers, uniqueValues[0], secureSqlCommand), SqlDataProviderCommon.GetConditionsClause(objectSchema, identifiers, oldValues, secureSqlCommand), SqlString.Identifier(objectSchema.Keys[0].Name), SqlString.ParameterizeValue(keyValue, secureSqlCommand.Parameters)));
				sqlStringBuilder.AppendLine(SqlString.Constant(" SELECT @@rowCount; "));
				sqlStringBuilder.Append(ImageDataProvider.GetDeleteImagesAfterUpdateCommandText(secureSqlCommand, objectSchema, identifiers, newValues, oldValues));
				IEnumerable<FieldInfo> fieldInfos = objectSchema.GetFieldInfos(identifiers);
				SqlString aliasedFieldList = SqlDataProviderCommon.GetAliasedFieldList(objectSchema, fieldInfos.Where((FieldInfo info) => info.IsLookupDisplayField));
				sqlStringBuilder.AppendLine(SqlString.Format(" SELECT {0} {1} FROM {2} WHERE {3} = {4} ", SqlDataProviderCommon.GetAliasedFieldList(objectSchema, null), SqlString.IsNullOrEmpty(aliasedFieldList) ? SqlString.Empty : (SqlString.Comma + aliasedFieldList), SqlDataProviderCommon.GetSourceInformation(objectSchema, fieldInfos, null, secureSqlCommand, queryParameters, s_sourceContext, text), SqlString.QualifiedIdentifier(objectSchema.ObjectName, objectSchema.Keys[0].Name), SqlString.ParameterizeValue(keyValue, secureSqlCommand.Parameters)));
				sqlStringBuilder.AppendConstant(" DROP TABLE #Context; ");
				sqlStringBuilder.Append(SqlString.Constant("SELECT IsActionEventTriggered FROM #ActionEventContext WHERE Id=1;DROP TABLE #ActionEventContext;"));
				secureSqlCommand.CommandText = sqlStringBuilder.ToString();
				SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "Update");
				try
				{
					secureSqlCommand.Transaction = sqlTransaction;
					using DataSet dataSet = new DataSet();
					dataSet.Locale = CultureInfo.InvariantCulture;
					secureSqlCommand.FillLogged(dataSet, commandScope);
					int num = dataSet.Tables.Count - 1;
					int index = num - 1;
					int index2 = num - 2;
					if (!dataSet.Tables[index2].Rows[0][0].Equals(1))
					{
						throw new DataException(AccessServerMessageId.DataException_ConflictsEncounteredWhileUpdatingData, null);
					}
					sqlTransaction.Commit();
					if (dataSet.Tables[index].Rows.Count <= 0)
					{
						throw new DataException(AccessServerMessageId.DataException_DeleteConflict, null);
					}
					for (int num2 = 0; num2 < identifiers.Length; num2++)
					{
						if (dataSet.Tables[index].Columns.Contains(identifiers[num2]))
						{
							resultRow[num2] = dataSet.Tables[index].Rows[0][identifiers[num2]];
						}
					}
					if ((bool)dataSet.Tables[num].Rows[0][0])
					{
						ActionEventManager.ProcessPendingActionEvents(application, user);
					}
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch
				{
					ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailures);
					sqlTransaction.Rollback();
					throw;
				}
			};
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
			return resultRow;
		}
		catch (DataException ex)
		{
			ULS.SendTraceTag(907419u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Update: Conflicts Encountered while updating Data. Exception will be thrown", ex);
			throw;
		}
		catch (SqlException)
		{
			ULS.SendTraceTag(1598993u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Update: SQL Exception thrown during updating data.");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(907420u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "Exception thrown in SqlDataProvider.Update: {{{0}}}", ex3);
			throw;
		}
	}

	public object[][] Insert(Application application, CurrentUser user, AccessObjectSchema objectSchema, string[] identifiers, FieldInfo[] lookupFieldInfos, object[][] values, IDictionary<string, object> queryParameters)
	{
		SqlString[][] escapedValues = new SqlString[values.Length][];
		string[] uniqueIdentifiers;
		object[][] uniqueValues;
		if (objectSchema.Type == SqlSourceType.View || objectSchema.Type == SqlSourceType.InlineTVF)
		{
			GetUniqueIdentifiersAndValues(objectSchema, identifiers, values, out uniqueIdentifiers, out uniqueValues);
		}
		else
		{
			uniqueIdentifiers = identifiers;
			uniqueValues = values;
		}
		int columnCount = objectSchema.Columns.Count + ((lookupFieldInfos != null) ? lookupFieldInfos.Length : 0);
		object[][] insertedValues = null;
		ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read | UserPrivileges.Insert);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			ULS.PerfmonEvent(PCID.AsDalTotalSQLWriteAttempts);
			ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailuresBase);
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			SqlTransaction sqlTransaction = (secureSqlCommand.Transaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "Insert"));
			try
			{
				for (int i = 0; i < values.Length; i++)
				{
					int num = uniqueValues[i].Length;
					escapedValues[i] = new SqlString[num];
					for (int j = 0; j < num; j++)
					{
						escapedValues[i][j] = ((uniqueValues[i][j] == null) ? SqlString.Constant("NULL") : SqlString.Value(uniqueValues[i][j]));
					}
				}
				SqlString empty = SqlString.Empty;
				SqlString[][] array = escapedValues;
				foreach (SqlString[] values2 in array)
				{
					empty += SqlScript.EncloseInParens(values2, ",") + SqlString.Comma;
				}
				SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #ActionEventContext (Id INT PRIMARY KEY, IsActionEventTriggered BIT); INSERT INTO #ActionEventContext VALUES (1,0);"));
				sqlStringBuilder.AppendConstant("CREATE TABLE #Context (ID INT PRIMARY KEY, isTopLevel BIT); INSERT INTO #Context VALUES (1,1);");
				sqlStringBuilder.AppendLine(SqlString.Constant("DECLARE @id INT;"));
				sqlStringBuilder.AppendLine(SqlString.Format("INSERT INTO {0} {1} ({2}) VALUES {3}; SELECT @id = SCOPE_IDENTITY();", SqlString.QualifiedIdentifier("Access", objectSchema.ObjectName), SqlDataProviderCommon.ProcessQueryParameters(objectSchema, secureSqlCommand, queryParameters), SqlDataProviderCommon.GetFieldsList(uniqueIdentifiers), empty.TrimEnd(',')));
				string schemaName = ((objectSchema.Type == SqlSourceType.Table) ? "Access" : "AccessRunTime");
				SqlString aliasedFieldList = SqlDataProviderCommon.GetAliasedFieldList(objectSchema, lookupFieldInfos);
				sqlStringBuilder.Append(SqlString.Format(" SELECT {0} {1} FROM {2} WHERE {3} > (@id - {4});", SqlDataProviderCommon.GetAliasedFieldList(objectSchema, null), SqlString.IsNullOrEmpty(aliasedFieldList) ? SqlString.Empty : (SqlString.Comma + aliasedFieldList), SqlDataProviderCommon.GetSourceInformation(objectSchema, lookupFieldInfos, null, secureSqlCommand, queryParameters, s_sourceContext, schemaName), SqlString.QualifiedIdentifier(objectSchema.ObjectName, objectSchema.Keys[0].Name), SqlString.ValueAsConstant(values.Length)));
				sqlStringBuilder.AppendConstant(" DROP TABLE #Context; ");
				sqlStringBuilder.Append(SqlString.Constant("SELECT IsActionEventTriggered FROM #ActionEventContext WHERE Id=1;DROP TABLE #ActionEventContext;"));
				secureSqlCommand.CommandText = sqlStringBuilder.ToString();
				using DataSet dataSet = new DataSet();
				dataSet.Locale = CultureInfo.InvariantCulture;
				secureSqlCommand.FillLogged(dataSet, commandScope);
				int num2 = dataSet.Tables.Count - 1;
				int index = num2 - 1;
				if (dataSet.Tables[index].Rows.Count <= 0)
				{
					throw new DataException(AccessServerMessageId.DataException_DeleteConflict, null);
				}
				int num3 = 0;
				insertedValues = new object[dataSet.Tables[index].Rows.Count][];
				foreach (DataRow row in dataSet.Tables[index].Rows)
				{
					int num4 = 0;
					insertedValues[num3] = new object[columnCount];
					foreach (Column value in objectSchema.Columns.Values)
					{
						insertedValues[num3][num4++] = row[value.Name];
					}
					if (lookupFieldInfos != null)
					{
						for (int l = 0; l < lookupFieldInfos.Length; l++)
						{
							insertedValues[num3][num4++] = row[lookupFieldInfos[l].FieldName];
						}
					}
					num3++;
				}
				sqlTransaction.Commit();
				if ((bool)dataSet.Tables[num2].Rows[0][0])
				{
					ActionEventManager.ProcessPendingActionEvents(application, user);
				}
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailures);
				sqlTransaction.Rollback();
				if (ex2 is SqlException)
				{
					ULS.SendTraceTag(1598994u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Insert: SQL Exception thrown during insert operation.");
				}
				else
				{
					ULS.SendExceptionTag(1598995u, ULSCat.msoulscat_ACCSRV_Data, ex2, "SqlDataProvider.Insert: Exception thrown during insert operation: {{{0}}}", ex2);
				}
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		return insertedValues;
	}

	public DataTable UpdateNoCache(Application application, CurrentUser user, AccessObjectSchema objectSchema, int keyValue, string[] identifiers, FieldInfo[] lookupFieldInfos, object[] newValues, object[] oldValues, IDictionary<string, object> queryParameters)
	{
		try
		{
			DataTable resultTable = new DataTable();
			resultTable.Locale = CultureInfo.InvariantCulture;
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read | UserPrivileges.Update);
			SqlRetryUtil.TransactionalSession session = delegate
			{
				ULS.PerfmonEvent(PCID.AsDalTotalSQLWriteAttempts);
				ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailuresBase);
				SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #ActionEventContext (Id INT PRIMARY KEY, IsActionEventTriggered BIT); INSERT INTO #ActionEventContext VALUES (1,0);"));
				sqlStringBuilder.AppendConstant("CREATE TABLE #Context (ID INT PRIMARY KEY, isTopLevel BIT)\r\nINSERT INTO #Context VALUES (1,1)\r\n");
				string text = ((objectSchema.Type == SqlSourceType.Table) ? "Access" : "AccessRunTime");
				string[] uniqueIdentifiers;
				object[][] uniqueValues;
				if (objectSchema.Type == SqlSourceType.View || objectSchema.Type == SqlSourceType.InlineTVF)
				{
					GetUniqueIdentifiersAndValues(values: new object[1][] { newValues }, objectSchema: objectSchema, identifiers: identifiers, uniqueIdentifiers: out uniqueIdentifiers, uniqueValues: out uniqueValues);
				}
				else
				{
					uniqueIdentifiers = identifiers;
					uniqueValues = new object[1][] { newValues };
				}
				sqlStringBuilder.Append(SqlString.Format(" UPDATE {0} {1} SET {2} WHERE {3} AND {4} = {5}", SqlString.QualifiedIdentifier(text, objectSchema.ObjectName), SqlDataProviderCommon.ProcessQueryParameters(objectSchema, secureSqlCommand, queryParameters), SqlDataProviderCommon.GetSetClause(objectSchema, uniqueIdentifiers, uniqueValues[0], secureSqlCommand), SqlDataProviderCommon.GetConditionsClause(objectSchema, identifiers, oldValues, secureSqlCommand), SqlString.Identifier(objectSchema.Keys[0].Name), SqlString.ParameterizeValue(keyValue, secureSqlCommand.Parameters)));
				sqlStringBuilder.AppendLine(SqlString.Constant(" SELECT @@rowCount; "));
				sqlStringBuilder.Append(ImageDataProvider.GetDeleteImagesAfterUpdateCommandText(secureSqlCommand, objectSchema, identifiers, newValues, oldValues));
				SqlString aliasedFieldList = SqlDataProviderCommon.GetAliasedFieldList(objectSchema, lookupFieldInfos);
				sqlStringBuilder.AppendLine(SqlString.Format(" SELECT {0} {1} FROM {2} WHERE {3} = {4} ", SqlDataProviderCommon.GetAliasedFieldList(objectSchema, null), SqlString.IsNullOrEmpty(aliasedFieldList) ? SqlString.Empty : (SqlString.Comma + aliasedFieldList), SqlDataProviderCommon.GetSourceInformation(objectSchema, lookupFieldInfos, null, secureSqlCommand, queryParameters, s_sourceContext, text), SqlString.QualifiedIdentifier(objectSchema.ObjectName, objectSchema.Keys[0].Name), SqlString.ParameterizeValue(keyValue, secureSqlCommand.Parameters)));
				sqlStringBuilder.AppendConstant(" DROP TABLE #Context; ");
				sqlStringBuilder.Append(SqlString.Constant("SELECT IsActionEventTriggered FROM #ActionEventContext WHERE Id=1;DROP TABLE #ActionEventContext;"));
				secureSqlCommand.CommandText = sqlStringBuilder.ToString();
				SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "Update");
				try
				{
					secureSqlCommand.Transaction = sqlTransaction;
					using DataSet dataSet = new DataSet();
					dataSet.Locale = CultureInfo.InvariantCulture;
					secureSqlCommand.FillLogged(dataSet, commandScope);
					int num = dataSet.Tables.Count - 1;
					int index = num - 1;
					int index2 = num - 2;
					if (!dataSet.Tables[index2].Rows[0][0].Equals(1))
					{
						throw new DataException(AccessServerMessageId.DataException_ConflictsEncounteredWhileUpdatingData, null);
					}
					sqlTransaction.Commit();
					if (dataSet.Tables[index].Rows.Count <= 0)
					{
						throw new DataException(AccessServerMessageId.DataException_DeleteConflict, null);
					}
					resultTable = dataSet.Tables[index].Clone();
					resultTable.BeginLoadData();
					resultTable.Rows.Add(dataSet.Tables[index].Rows[0].ItemArray);
					resultTable.EndLoadData();
					if ((bool)dataSet.Tables[num].Rows[0][0])
					{
						ActionEventManager.ProcessPendingActionEvents(application, user);
					}
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch
				{
					ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailures);
					sqlTransaction.Rollback();
					throw;
				}
			};
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
			return resultTable;
		}
		catch (DataException ex)
		{
			ULS.SendTraceTag(4764128u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Update: Conflicts Encountered while updating Data. Exception will be thrown: {{{0}}}", ex);
			throw;
		}
		catch (SqlException)
		{
			ULS.SendTraceTag(4764129u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Update: SQL Exception thrown during updating data.");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4764130u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "Exception thrown in SqlDataProvider.Update: {{{0}}}", ex3);
			throw;
		}
	}

	public DataTable InsertNoCache(Application application, CurrentUser user, AccessObjectSchema objectSchema, string[] identifiers, FieldInfo[] lookupFieldInfos, object[][] values, IDictionary<string, object> queryParameters)
	{
		DataTable returnTable = new DataTable();
		returnTable.Locale = CultureInfo.InvariantCulture;
		SqlString[][] escapedValues = new SqlString[values.Length][];
		string[] uniqueIdentifiers;
		object[][] uniqueValues;
		if (objectSchema.Type == SqlSourceType.View || objectSchema.Type == SqlSourceType.InlineTVF)
		{
			GetUniqueIdentifiersAndValues(objectSchema, identifiers, values, out uniqueIdentifiers, out uniqueValues);
		}
		else
		{
			uniqueIdentifiers = identifiers;
			uniqueValues = values;
		}
		ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read | UserPrivileges.Insert);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			ULS.PerfmonEvent(PCID.AsDalTotalSQLWriteAttempts);
			ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailuresBase);
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			SqlTransaction sqlTransaction = (secureSqlCommand.Transaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "Insert"));
			try
			{
				for (int i = 0; i < values.Length; i++)
				{
					int num = uniqueValues[i].Length;
					escapedValues[i] = new SqlString[num];
					for (int j = 0; j < num; j++)
					{
						escapedValues[i][j] = ((uniqueValues[i][j] == null) ? SqlString.Constant("NULL") : SqlString.Value(uniqueValues[i][j]));
					}
				}
				SqlString empty = SqlString.Empty;
				SqlString[][] array = escapedValues;
				foreach (SqlString[] values2 in array)
				{
					empty += SqlScript.EncloseInParens(values2, ",") + SqlString.Comma;
				}
				SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
				sqlStringBuilder.Append(SqlString.Constant("CREATE TABLE #ActionEventContext (Id INT PRIMARY KEY, IsActionEventTriggered BIT); INSERT INTO #ActionEventContext VALUES (1,0);"));
				sqlStringBuilder.AppendConstant("CREATE TABLE #Context (ID INT PRIMARY KEY, isTopLevel BIT); INSERT INTO #Context VALUES (1,1);");
				sqlStringBuilder.AppendLine(SqlString.Constant("DECLARE @id INT;"));
				sqlStringBuilder.AppendLine(SqlString.Format("INSERT INTO {0} {1} ({2}) VALUES {3}; SELECT @id = SCOPE_IDENTITY();", SqlString.QualifiedIdentifier("Access", objectSchema.ObjectName), SqlDataProviderCommon.ProcessQueryParameters(objectSchema, secureSqlCommand, queryParameters), SqlDataProviderCommon.GetFieldsList(uniqueIdentifiers), empty.TrimEnd(',')));
				string schemaName = ((objectSchema.Type == SqlSourceType.Table) ? "Access" : "AccessRunTime");
				SqlString aliasedFieldList = SqlDataProviderCommon.GetAliasedFieldList(objectSchema, lookupFieldInfos);
				sqlStringBuilder.Append(SqlString.Format(" SELECT {0} {1} FROM {2} WHERE {3} > (@id - {4});", SqlDataProviderCommon.GetAliasedFieldList(objectSchema, null), SqlString.IsNullOrEmpty(aliasedFieldList) ? SqlString.Empty : (SqlString.Comma + aliasedFieldList), SqlDataProviderCommon.GetSourceInformation(objectSchema, lookupFieldInfos, null, secureSqlCommand, queryParameters, s_sourceContext, schemaName), SqlString.QualifiedIdentifier(objectSchema.ObjectName, objectSchema.Keys[0].Name), SqlString.ValueAsConstant(values.Length)));
				sqlStringBuilder.AppendConstant(" DROP TABLE #Context;");
				sqlStringBuilder.Append(SqlString.Constant("SELECT IsActionEventTriggered FROM #ActionEventContext WHERE Id=1;DROP TABLE #ActionEventContext;"));
				secureSqlCommand.CommandText = sqlStringBuilder.ToString();
				using DataSet dataSet = new DataSet();
				dataSet.Locale = CultureInfo.InvariantCulture;
				secureSqlCommand.FillLogged(dataSet, commandScope);
				int num2 = dataSet.Tables.Count - 1;
				int index = num2 - 1;
				DataTable dataTable = dataSet.Tables[index];
				if (dataTable.Rows.Count <= 0)
				{
					throw new DataException(AccessServerMessageId.DataException_DeleteConflict, null);
				}
				returnTable = dataTable.Copy();
				sqlTransaction.Commit();
				if ((bool)dataSet.Tables[num2].Rows[0][0])
				{
					ActionEventManager.ProcessPendingActionEvents(application, user);
				}
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailures);
				sqlTransaction.Rollback();
				if (ex2 is SqlException)
				{
					ULS.SendTraceTag(4764131u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Insert: SQL Exception thrown during insert operation.");
				}
				else
				{
					ULS.SendExceptionTag(4764160u, ULSCat.msoulscat_ACCSRV_Data, ex2, "SqlDataProvider.Insert: Exception thrown during insert operation: {{{0}}}", ex2);
				}
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		return returnTable;
	}

	private static int AppendBulkCopy(Application application, CurrentUser user, AccessObjectSchema objectSchema, string sourceName, string[] identifiers, object[][] values)
	{
		int insertedRowCount = 0;
		bool insertShouldBeRetried = false;
		ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			ULS.PerfmonEvent(PCID.AsDalTotalSQLWriteAttempts);
			ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailuresBase);
			SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand(90);
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				DataTable dataTable = new DataTable(sourceName)
				{
					Locale = CultureInfo.InvariantCulture
				};
				Column column = ((objectSchema.Keys != null) ? objectSchema.Keys[0] : null);
				string[] array = identifiers;
				foreach (string text in array)
				{
					FieldInfo fieldInfoObject = objectSchema.GetFieldInfoObject(text);
					DataColumn column2 = dataTable.Columns.Add(text, SqlUtil.GetTypeFromSqlType(fieldInfoObject.FieldType));
					if (column != null && column.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						dataTable.Constraints.Add("PrimaryKeyConstraint", column2, primaryKey: true);
					}
				}
				for (int j = 0; j < values.Length; j++)
				{
					DataRow dataRow = dataTable.NewRow();
					for (int k = 0; k < values[j].Length; k++)
					{
						dataRow[k] = ((values[j][k] != null) ? values[j][k] : DBNull.Value);
					}
					dataTable.Rows.Add(dataRow);
				}
				using SqlBulkCopy sqlBulkCopy = commandScope.Connection.GetSqlBulkCopyInstance(SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.KeepNulls, sqlTransaction);
				sqlBulkCopy.DestinationTableName = SqlString.QualifiedIdentifier("Access", sourceName).ToString();
				string[] array2 = identifiers;
				foreach (string text2 in array2)
				{
					sqlBulkCopy.ColumnMappings.Add(text2, text2);
				}
				sqlBulkCopy.WriteToServer(dataTable);
				insertedRowCount = dataTable.Rows.Count;
				sqlTransaction.Commit();
			}
			catch (SqlException ex)
			{
				if (ex.Number == -2 || ex.Number == 40501)
				{
					insertShouldBeRetried = true;
				}
				throw;
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.PerfmonEvent(PCID.AsDalAvgSQLWriteFailures);
				sqlTransaction.Rollback();
				if (ex3 is SqlException)
				{
					ULS.SendTraceTag(1598996u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Append: SQL Exception thrown during insert operation.");
				}
				else
				{
					ULS.SendExceptionTag(1401733u, ULSCat.msoulscat_ACCSRV_Data, ex3, "SqlDataProvider.Append: Exception thrown during insert operation: {{{0}}}", ex3);
				}
				throw;
			}
		};
		try
		{
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		}
		catch
		{
			if (insertShouldBeRetried)
			{
				ULS.SendTraceTag(2483671u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.Append: We got SQL Timeout exception during insert operation.");
				throw new AccessException(AccessServerMessageId.AccessSqlException_SqlConnectionTimeoutDuringInsert);
			}
			throw;
		}
		return insertedRowCount;
	}

	public int Append(Application application, CurrentUser user, AccessObjectSchema objectSchema, string sourceName, string[] identifiers, object[][] values)
	{
		return AppendBulkCopy(application, user, objectSchema, sourceName, identifiers, values);
	}

	public static int UpdateImage(Application application, CurrentUser user, string recordSource, string fieldName, int keyValue, byte[] newImageValue)
	{
		int imgId = -1;
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "UpdateImage"))
		{
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Write);
			SqlRetryUtil.TransactionalSession session = delegate
			{
				using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				SqlTransaction sqlTransaction = (secureSqlCommand.Transaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "UpdateImage"));
				try
				{
					secureSqlCommand.CommandText = ImageDataProvider.GetInsertImageCommandText(secureSqlCommand, recordSource, fieldName, keyValue, newImageValue);
					using DataSet dataSet = new DataSet();
					dataSet.Locale = CultureInfo.InvariantCulture;
					secureSqlCommand.FillLogged(dataSet, commandScope);
					int num = dataSet.Tables.Count - 1;
					if (num >= 0 && dataSet.Tables[num].Rows.Count > 0)
					{
						imgId = Convert.ToInt32(dataSet.Tables[num].Rows[0][0], CultureInfo.InvariantCulture);
					}
					sqlTransaction.Commit();
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					sqlTransaction.Rollback();
					ULS.SendExceptionTag(4580564u, ULSCat.msoulscat_ACCSRV_Data, ex2, "SqlDataProvider.Insert: Exception thrown during insert operation: {{{0}}}", ex2);
					throw;
				}
			};
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		}
		return imgId;
	}

	public static byte[] RetrieveImage(Application application, CurrentUser user, string recordSource, string imageField, int keyValue)
	{
		byte[] array = null;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "RetrieveImage");
		ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.CommandText = ImageDataProvider.GetRetreiveImageCommandText(secureSqlCommand, recordSource, imageField, keyValue);
			using DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			using SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged(commandScope);
			dataTable.Load(reader);
			return (byte[])dataTable.Rows[0]["Image"];
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(4580565u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.RetrieveImage: Overflow exception thrown during the operation. Error Message will be shown to the user");
			AccessException ex2 = new AccessException(AccessServerMessageId.AccessSqlException_SqlError8115);
			monitoredScopeToLogResponseData.SetErrorDetails(ex2);
			throw ex2;
		}
		catch (SqlException errorDetails)
		{
			ULS.SendTraceTag(4580566u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.RetrieveImage: SQL Exception thrown during the operation.");
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4580567u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "SqlDataProvider.RetrieveImage: Exception thrown: {{{0}}}", ex3);
			monitoredScopeToLogResponseData.SetErrorDetails(ex3);
			throw;
		}
	}

	public DataTable GetDistinctValues(Application application, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string columnName, string restriction, FilterInfoEx filter, IDictionary<string, object> queryParameters, int maximumRows)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetDistinctValues");
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		try
		{
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
			SecureSqlCommand command = commandScope.CreateCommand();
			SqlDataProviderCommon.GetDistinctValuesCommandDataText(objectSchema, command, s_sourceContext, fields, columnName, restriction, filter, queryParameters, maximumRows, application.FullTextEnabled);
			monitoredScopeToLogResponseData.AppendNote(command);
			using (SqlDataReader reader = command.ExecuteReaderLogged(commandScope))
			{
				dataTable.Load(reader);
			}
			return dataTable;
		}
		catch (SqlException errorDetails)
		{
			ULS.SendTraceTag(1852953u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetDistinctValues: SQL Exception thrown during the operation.");
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1852954u, ULSCat.msoulscat_ACCSRV_Data, ex, "Exception thrown in SqlDataProvider.GetDistinctValues ");
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
	}

	public object[] GetAutoSumValues(Application application, CurrentUser user, AccessObjectSchema objectSchema, string[] autoSumFields, string[] autoSumFunctions, string restriction, IDictionary<string, object> queryParameters)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetAutoSumValues");
		object[] array = new object[autoSumFields.Length];
		try
		{
			ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
			SecureSqlCommand command = commandScope.CreateCommand();
			SqlDataProviderCommon.GetAutoSumValuesCommandDataText(objectSchema, command, autoSumFields, autoSumFunctions, restriction, queryParameters);
			monitoredScopeToLogResponseData.AppendNote(command);
			using (SqlDataReader sqlDataReader = command.ExecuteReaderLogged(commandScope))
			{
				sqlDataReader.Read();
				sqlDataReader.GetValues(array);
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == DBNull.Value)
					{
						array[i] = null;
					}
				}
			}
			return array;
		}
		catch (SqlException errorDetails)
		{
			ULS.SendTraceTag(2097437u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetAutoSumValues: SQL Exception thrown during the operation.");
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2097438u, ULSCat.msoulscat_ACCSRV_Data, ex, "Exception thrown in SqlDataProvider.GetAutoSumValues ");
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
	}

	public static IDictionary<string, int> GetApproximateRowCountForAllTables(Application application, CurrentUser user)
	{
		if (new AccessFeature(AccessFeatureId.AccessPassSelectAllQueryExecutionPlan).IsFeatureFlighted())
		{
			return GetApproximateRowCountForAllTablesBySystemView(application, user);
		}
		return GetApproximateRowCountForAllTablesByMetrics(application, user);
	}

	private static IDictionary<string, int> GetApproximateRowCountForAllTablesBySystemView(Application application, CurrentUser user)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<string> list = new List<string>();
		using (DataTable dataTable = new DataTable())
		{
			dataTable.Locale = CultureInfo.InvariantCulture;
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetApproximateRowCountForAllTables");
			try
			{
				long ticks = DateTime.Now.Ticks;
				ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
				SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Constant("SELECT [ObjectName] FROM [AccessSystem].[ObjectSelect] WHERE [TypeDescription] IN ('U', 'V')");
				using (SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged(commandScope))
				{
					while (sqlDataReader.Read())
					{
						string text = sqlDataReader.GetString(0);
						list.Add(text);
						dictionary.Add(text, 0);
					}
				}
				monitoredScopeToLogResponseData.AppendNote("getobjects_time", (DateTime.Now.Ticks - ticks) / 10000);
			}
			catch (SqlException errorDetails)
			{
				ULS.SendTraceTag(24166724u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetApproximateRowCountForAllTablesBySystemView: SQL Exception thrown during the operation.");
				monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
				throw;
			}
			try
			{
				long ticks2 = DateTime.Now.Ticks;
				using (SecureSqlConnection secureSqlConnection = DataHost.OpenConnectionForDatabaseManagement(application.DatabaseConfiguration, application.DatabaseName).Connection)
				{
					using SecureSqlCommand secureSqlCommand2 = secureSqlConnection.CreateCommand();
					secureSqlCommand2.CommandText = SqlString.Constant("SELECT tbl.name AS TableName, p.rows AS Rows FROM sys.tables as tbl ");
					secureSqlCommand2.CommandText += SqlString.Constant("INNER JOIN sys.indexes AS idx ON idx.object_id = tbl.object_id AND idx.index_id < 2 ");
					secureSqlCommand2.CommandText += SqlString.Constant("INNER JOIN sys.partitions AS p ON p.object_id = cast(tbl.object_id as int) AND p.index_id = idx.index_id ");
					secureSqlCommand2.CommandText += SqlString.Constant("WHERE SCHEMA_NAME(tbl.Schema_id) = 'Access'");
					using SqlDataReader reader = secureSqlCommand2.ExecuteReaderLogged();
					dataTable.Load(reader);
				}
				monitoredScopeToLogResponseData.AppendNote("approx_time", (DateTime.Now.Ticks - ticks2) / 10000);
				monitoredScopeToLogResponseData.AppendNote("approx_count", list.Count);
				foreach (string item in list)
				{
					DataRow[] array = dataTable.Select("TableName = '" + item + "'");
					if (array != null && array.Length > 0 && !Convert.IsDBNull(array[0][1]))
					{
						dictionary[item] = (int)(long)array[0][1];
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24166725u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetApproximateRowCountForAllTablesBySystemView - An unknown exception occurred when trying to read from DataTable {{{0}}}", ex);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				if (!(ex is SqlException))
				{
					throw;
				}
			}
		}
		return dictionary;
	}

	private static IDictionary<string, int> GetApproximateRowCountForAllTablesByMetrics(Application application, CurrentUser user)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<string> list = new List<string>();
		using (DataTable dataTable = new DataTable())
		{
			dataTable.Locale = CultureInfo.InvariantCulture;
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetApproximateRowCountForAllTables");
			try
			{
				long ticks = DateTime.Now.Ticks;
				ApplicationCommandScope commandScope = application.GetCommandScope(user, UserPrivileges.Read);
				SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				secureSqlCommand.CommandText = SqlString.Constant("SELECT [ObjectName] FROM [AccessSystem].[ObjectSelect] WHERE [TypeDescription] IN ('U', 'V')");
				using (SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged(commandScope))
				{
					while (sqlDataReader.Read())
					{
						string text = sqlDataReader.GetString(0);
						list.Add(text);
						dictionary.Add(text, 0);
					}
				}
				monitoredScopeToLogResponseData.AppendNote("getobjects_time", (DateTime.Now.Ticks - ticks) / 10000);
			}
			catch (SqlException errorDetails)
			{
				ULS.SendTraceTag(3006872u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetApproximateRowCounts: SQL Exception thrown during the operation.");
				monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
				throw;
			}
			try
			{
				long ticks2 = DateTime.Now.Ticks;
				using (ApplicationCommandScope applicationCommandScope = application.OpenMetricsCommandScope())
				{
					SecureSqlCommand secureSqlCommand2 = applicationCommandScope.CreateCommand();
					foreach (string item in list)
					{
						secureSqlCommand2.CommandText += SqlString.Format("SELECT * FROM {0};", SqlString.QualifiedIdentifier("Access", item));
					}
					using SqlDataReader reader = secureSqlCommand2.ExecuteReaderLogged();
					dataTable.Load(reader);
				}
				monitoredScopeToLogResponseData.AppendNote("approx_time", (DateTime.Now.Ticks - ticks2) / 10000);
				monitoredScopeToLogResponseData.AppendNote("approx_count", list.Count);
				int num = 1;
				foreach (DataRow row in dataTable.Rows)
				{
					if (!Convert.IsDBNull(row["Argument"]) && (string)row["Argument"] == num.ToString(CultureInfo.InvariantCulture))
					{
						if (!Convert.IsDBNull(row["EstimateRows"]))
						{
							dictionary[list[num - 1]] = (int)(float)row["EstimateRows"];
						}
						num++;
						if (list.Count == num)
						{
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3006873u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "SqlDataProvider.GetApproximateRowCountForAllTables - An unknown exception occurred when trying to read from DataTable {{{0}}}", ex);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				if (!(ex is SqlException))
				{
					throw;
				}
			}
		}
		return dictionary;
	}

	private static void InitializeColumnValueMappingAndBaseColumnInfo(AccessObjectSchema objectSchema, string[] identifiers, int numberOfColumns, int numberOfRows, out Dictionary<Tuple<string, string>, object[]> columnValueMapping, out Tuple<string, string>[] identifierBaseColumnInfo, out int numberOfUniqueColumns)
	{
		columnValueMapping = new Dictionary<Tuple<string, string>, object[]>();
		identifierBaseColumnInfo = new Tuple<string, string>[numberOfColumns];
		numberOfUniqueColumns = 0;
		for (int i = 0; i < identifiers.Length; i++)
		{
			string key = identifiers[i];
			QueryColumn queryColumn = null;
			if (objectSchema.Columns.TryGetValue(key, out var value))
			{
				queryColumn = value as QueryColumn;
				Tuple<string, string> tuple = new Tuple<string, string>(queryColumn.ParentTableName, queryColumn.ParentColumnName);
				identifierBaseColumnInfo[i] = tuple;
				if (!columnValueMapping.ContainsKey(tuple))
				{
					object[] value2 = new object[numberOfRows];
					columnValueMapping.Add(tuple, value2);
					numberOfUniqueColumns++;
				}
			}
		}
	}

	private static void FillColumnValueMapping(object[][] values, Tuple<string, string>[] identifierBaseColumnInfo, Dictionary<Tuple<string, string>, object[]> columnValueMapping)
	{
		for (int i = 0; i < values.Length; i++)
		{
			for (int j = 0; j < values[i].Length; j++)
			{
				if (identifierBaseColumnInfo[j] != null)
				{
					columnValueMapping.TryGetValue(identifierBaseColumnInfo[j], out var value);
					if (value != null && values[i][j] != null)
					{
						value[i] = values[i][j];
					}
				}
			}
		}
	}

	private static void GetUniqueIdentifiersAndValuesFromColumnValueMapping(string[] identifiers, Tuple<string, string>[] identifierBaseColumnInfo, Dictionary<Tuple<string, string>, object[]> columnValueMapping, int numberOfRows, int numberOfUniqueColumns, out string[] uniqueIdentifiers, out object[][] uniqueValues)
	{
		uniqueIdentifiers = new string[numberOfUniqueColumns];
		uniqueValues = new object[numberOfRows][];
		for (int i = 0; i < numberOfRows; i++)
		{
			uniqueValues[i] = new object[numberOfUniqueColumns];
		}
		int num = 0;
		foreach (KeyValuePair<Tuple<string, string>, object[]> item in columnValueMapping)
		{
			uniqueIdentifiers[num] = GetQueryColumnName(item.Key, identifiers, identifierBaseColumnInfo);
			for (int j = 0; j < numberOfRows; j++)
			{
				object obj = item.Value[j];
				uniqueValues[j][num] = obj;
			}
			num++;
		}
	}

	private static string GetQueryColumnName(Tuple<string, string> tableColumnName, string[] identifiers, Tuple<string, string>[] identifierBaseColumnInfo)
	{
		for (int i = 0; i < identifierBaseColumnInfo.Length; i++)
		{
			if (identifierBaseColumnInfo[i] == tableColumnName)
			{
				return identifiers[i];
			}
		}
		return string.Empty;
	}

	private static void GetUniqueIdentifiersAndValues(AccessObjectSchema objectSchema, string[] identifiers, object[][] values, out string[] uniqueIdentifiers, out object[][] uniqueValues)
	{
		int numberOfRows = values.Length;
		int numberOfColumns = values[0].Length;
		InitializeColumnValueMappingAndBaseColumnInfo(objectSchema, identifiers, numberOfColumns, numberOfRows, out var columnValueMapping, out var identifierBaseColumnInfo, out var numberOfUniqueColumns);
		FillColumnValueMapping(values, identifierBaseColumnInfo, columnValueMapping);
		GetUniqueIdentifiersAndValuesFromColumnValueMapping(identifiers, identifierBaseColumnInfo, columnValueMapping, numberOfRows, numberOfUniqueColumns, out uniqueIdentifiers, out uniqueValues);
	}

	private static int ElevatePrivilegesAndGetApproximateRowCount(Application application, CurrentUser user, AccessObjectSchema objectSchema, int startRow, int endRow, int resultRowCount, int previousCountEstimate, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, IDictionary<string, object> queryParameters)
	{
		int approximateRowCount = 0;
		if (startRow + resultRowCount - 1 < endRow)
		{
			return startRow + resultRowCount - 1;
		}
		if (endRow < previousCountEstimate)
		{
			return previousCountEstimate;
		}
		if (previousCountEstimate == 0)
		{
			ApplicationCommandScope commandScope = application.OpenMetricsCommandScope();
			try
			{
				SqlRetryUtil.TransactionalSession session = delegate
				{
					SecureSqlCommand secureSqlCommand2 = commandScope.CreateCommand();
					SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction(IsolationLevel.ReadCommitted, "GetApproximateRowCount");
					try
					{
						secureSqlCommand2.Transaction = sqlTransaction;
						approximateRowCount = SqlDataProviderCommon.GetApproximateCountOfRows(objectSchema, secureSqlCommand2, s_sourceContext, fields, restriction, filter, queryParameters, application.FullTextEnabled);
						sqlTransaction.Commit();
					}
					catch (ConnectionRetryException)
					{
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(1849098u, ULSCat.msoulscat_ACCSRV_Data, ex2, "SqlDataProvider.ElevatePrivilegesAndGetApproximateRowCount threw an Exception {{{0}}}", ex2);
						sqlTransaction.Rollback();
						throw;
					}
				};
				SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
			}
			finally
			{
				if (commandScope != null)
				{
					((IDisposable)commandScope).Dispose();
				}
			}
		}
		else
		{
			ApplicationCommandScope commandScope2 = application.GetCommandScope(user, UserPrivileges.Read);
			SecureSqlCommand secureSqlCommand = commandScope2.CreateCommand();
			secureSqlCommand.CommandText = GetCommandTextToCalculateExactRowCount(secureSqlCommand, objectSchema, fields, restriction, filter, application.FullTextEnabled, queryParameters);
			approximateRowCount = (int)secureSqlCommand.ExecuteScalarLogged();
		}
		return approximateRowCount;
	}

	private static SqlString GetCommandTextToCalculateExactRowCount(SecureSqlCommand command, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, bool fullTextEnabled, IDictionary<string, object> queryParameters)
	{
		return SqlString.Format("SELECT COUNT(*) FROM {0} {1} ", SqlDataProviderCommon.GetSourceInformation(objectSchema, fields, filter, command, queryParameters, s_sourceContext), SqlDataProviderCommon.GetWhereClause(restriction, filter, fullTextEnabled, objectSchema.ObjectName));
	}

	private static List<IDictionary> GetBaseTableNameAndConditionsForDelete(AccessObjectSchema objectSchema, List<IDictionary> conditionsArray, out string sourceName)
	{
		List<IDictionary> list = new List<IDictionary>();
		sourceName = string.Empty;
		foreach (IDictionary item in conditionsArray)
		{
			IDictionary dictionary = new Dictionary<string, object>();
			foreach (DictionaryEntry item2 in item)
			{
				QueryColumn queryColumn = (QueryColumn)objectSchema.Columns[item2.Key.ToString()];
				dictionary.Add(queryColumn.ParentColumnName, item2.Value);
				sourceName = queryColumn.ParentTableName;
			}
			list.Add(dictionary);
		}
		return list;
	}
}
