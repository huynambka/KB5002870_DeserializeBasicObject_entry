using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal abstract class SqlDataProviderCommon
{
	protected interface IDataSourceContext
	{
		SqlString GetQualifiedOptAliasedSourceName(string objectName, string schemaName);

		SqlString GetQualifiedUnaliasedSourceName(string objectName);
	}

	private const string AutoSumAverage = "AVG";

	private const string AutoSumCount = "COUNT";

	private const string AutoSumSum = "SUM";

	protected static SqlString RowNumber = SqlString.Constant("#RowNum");

	protected void GetCommandDataText(AccessObjectSchema objectSchema, SecureSqlCommand command, IDataSourceContext context, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, string sortExpression, IDictionary<string, object> queryParameters, int startRow, int endRow, bool fulltextEnabled)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
		sqlStringBuilder.AppendLine(SqlUtil.SetTransactionLevel(IsolationLevel.ReadCommitted));
		SqlString escapedString = SqlString.Format("SELECT {0} FROM (SELECT {1}, ROW_NUMBER() OVER({2}) [{3}] FROM {4} {5} ) TQ WHERE {6} Between {7} AND {8} ORDER BY {9}", GetUnqualifiedFieldList(fields), GetAliasedFieldList(objectSchema, fields?.Distinct()), GetRowNumberOrderByClause(objectSchema, sortExpression, fields), RowNumber, GetSourceInformation(objectSchema, fields, filter, command, queryParameters, context), GetWhereClause(restriction, filter, fulltextEnabled, objectSchema.ObjectName), RowNumber, SqlString.ParameterizeValue(startRow, command.Parameters), SqlString.ParameterizeValue(endRow, command.Parameters), RowNumber);
		sqlStringBuilder.Append(escapedString);
		command.CommandText = sqlStringBuilder.ToString();
	}

	protected static int GetApproximateCountOfRows(AccessObjectSchema objectSchema, SecureSqlCommand command, IDataSourceContext context, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, IDictionary<string, object> queryParameters, bool isFulltextEnabled)
	{
		int num = -1;
		switch (objectSchema.Type)
		{
		case SqlSourceType.Table:
		case SqlSourceType.View:
		case SqlSourceType.InlineTVF:
		{
			command.Parameters.Clear();
			command.CommandText = SqlString.Format("SELECT * FROM {0} {1} ", GetSourceInformation(objectSchema, fields, filter, command, queryParameters, context), GetWhereClause(restriction, filter, isFulltextEnabled, objectSchema.ObjectName));
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetApproximateCountOfRows");
			monitoredScopeToLogResponseData.AppendNote(command);
			using SqlDataReader sqlDataReader = command.ExecuteReaderLogged();
			sqlDataReader.Read();
			return Convert.ToInt32((float)sqlDataReader.GetValue(8), CultureInfo.InvariantCulture);
		}
		default:
			ULS.SendTraceTag(3006683u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "SqlDataProviderCommon.GetApproximateCountOfRows: Unsupported SqlSourceType: {0}", objectSchema.Type);
			throw new InvalidOperationException("This SqlSourceType is not supported");
		}
	}

	protected static void GetDistinctValuesCommandDataText(AccessObjectSchema objectSchema, SecureSqlCommand command, IDataSourceContext context, IEnumerable<FieldInfo> fields, string columnName, string restriction, FilterInfoEx filter, IDictionary<string, object> queryParameters, int maximumRows, bool fulltextEnabled)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
		sqlStringBuilder.AppendLine(SqlUtil.SetTransactionLevel(IsolationLevel.ReadCommitted));
		SqlString empty = SqlString.Empty;
		FieldInfo fieldInfo = fields.Where((FieldInfo info) => info.ForeignKeyField == columnName).FirstOrDefault();
		empty = ((fieldInfo == null) ? SqlString.QualifiedIdentifier(objectSchema.ObjectName, columnName) : fieldInfo.GetFullyQualifiedDisplayField(aliasLookups: false));
		sqlStringBuilder.AppendFormat("SELECT DISTINCT TOP {0} {1} FROM {2} {3} ORDER BY {4}", SqlString.ValueAsConstant(maximumRows), empty, GetSourceInformation(objectSchema, fields, filter, command, queryParameters, context), GetWhereClause(restriction, null, fulltextEnabled, objectSchema.ObjectName), SqlString.QualifiedIdentifier(objectSchema.ObjectName, columnName));
		command.CommandText = sqlStringBuilder.ToString();
	}

	private static SqlString GetSQLNameForAutoSumFunction(string autoSumFunction)
	{
		autoSumFunction = autoSumFunction?.ToUpperInvariant();
		return autoSumFunction switch
		{
			"SUM" => SqlString.Constant("SUM"), 
			"AVG" => SqlString.Constant("AVG"), 
			"COUNT" => SqlString.Constant("COUNT"), 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "AutoSum function {0} is not supported", new object[1] { autoSumFunction })), 
		};
	}

	protected static void GetAutoSumValuesCommandDataText(AccessObjectSchema objectSchema, SecureSqlCommand command, string[] autoSumFields, string[] autoSumFunctions, string restriction, IDictionary<string, object> queryParameters)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(512);
		sqlStringBuilder.AppendLine(SqlUtil.SetTransactionLevel(IsolationLevel.ReadCommitted));
		SqlString empty = SqlString.Empty;
		for (int i = 0; i < autoSumFields.Length; i++)
		{
			string text = autoSumFields[i];
			SqlString sQLNameForAutoSumFunction = GetSQLNameForAutoSumFunction(autoSumFunctions[i]);
			SqlString sqlString = ((sQLNameForAutoSumFunction.ToString() == "COUNT") ? SqlString.Asterisk : SqlString.QualifiedIdentifier(objectSchema.ObjectName, text));
			empty += SqlString.Constant(" ") + sQLNameForAutoSumFunction + SqlString.Constant(" (") + sqlString + SqlString.Constant(" ),");
		}
		empty = empty.TrimEnd(',');
		sqlStringBuilder.AppendFormat("SELECT {0} FROM {1} {2} {3} ", empty, SqlString.QualifiedIdentifier("Access", objectSchema.ObjectName), ProcessQueryParameters(objectSchema, command, queryParameters), GetWhereClause(restriction, null, useFullTextSearch: false));
		command.CommandText = sqlStringBuilder.ToString();
	}

	protected static void GetSearchResultsCommand(SecureSqlCommand command, string sourceName, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput, IDataSourceContext context, AccessObjectSchema objectSchema)
	{
		command.CommandType = CommandType.Text;
		SqlString terminalFieldSqlString = objectSchema.GetTerminalFieldSqlString(primaryLookupDisplayField, aliasLookup: true);
		SqlString sqlString = SqlString.Empty;
		if (secondaryDisplayField != null && !secondaryDisplayField.Contains(":"))
		{
			sqlString = objectSchema.GetTerminalFieldSqlString(secondaryLookupDisplayField, aliasLookup: true);
		}
		SqlString sqlString2 = SqlString.QualifiedIdentifier(sourceName, boundField) + SqlString.Constant(", ") + ((terminalFieldSqlString == SqlString.Empty) ? SqlString.QualifiedIdentifier(sourceName, primaryDisplayField) : terminalFieldSqlString) + ((!(sqlString == SqlString.Empty)) ? (SqlString.Constant(", ") + sqlString) : ((secondaryDisplayField != null) ? (SqlString.Constant(", ") + SqlString.QualifiedIdentifier(sourceName, secondaryDisplayField)) : SqlString.Empty));
		SqlString escapedString = SqlString.Format(" SELECT TOP ({0}) {1} FROM {2} WHERE {3} LIKE ", SqlString.ValueAsConstant(maxResults), sqlString2, GetSourceInformation(sourceName, context, objectSchema), (terminalFieldSqlString != SqlString.Empty) ? objectSchema.GetTerminalFieldSqlString(primaryLookupDisplayField, aliasLookup: false) : SqlString.QualifiedIdentifier(sourceName, primaryDisplayField));
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		sqlStringBuilder.AppendLine(SqlUtil.SetTransactionLevel(IsolationLevel.ReadCommitted));
		sqlStringBuilder.AppendLine(SqlString.Constant(" DECLARE @numberOfRows int "));
		sqlStringBuilder.Append(escapedString);
		sqlStringBuilder.AppendLine(SqlString.Value(userInput));
		sqlStringBuilder.AppendLine(SqlString.Format(" SET @numberOfRows = @@rowcount  IF (@numberOfRows < {0} ) BEGIN ", SqlString.ValueAsConstant(maxResults)));
		sqlStringBuilder.Append(escapedString);
		sqlStringBuilder.AppendLine(SqlString.Value(userInput + '%'));
		sqlStringBuilder.AppendLine(SqlString.Format(" SET @numberOfRows = @@rowcount  IF (@numberOfRows < {0} ) BEGIN ", SqlString.ValueAsConstant(maxResults)));
		sqlStringBuilder.Append(escapedString);
		sqlStringBuilder.AppendLine(SqlString.Value('%' + userInput + '%'));
		sqlStringBuilder.AppendLine(SqlString.Constant(" END "));
		sqlStringBuilder.AppendLine(SqlString.Constant(" END "));
		command.CommandText = sqlStringBuilder.ToString();
	}

	protected static SqlString GetSourceInformation(string sourceName, IDataSourceContext context, AccessObjectSchema objectSchema)
	{
		return GetSourceInformation(sourceName, null, null, context, objectSchema);
	}

	protected static SqlString GetSourceInformation(string sourceName, IEnumerable<FieldInfo> fields, FilterInfoEx filter, IDataSourceContext context, AccessObjectSchema objectSchema)
	{
		return _GetSourceInformation(objectSchema, sourceName, fields, filter, null, null, context, "Access");
	}

	protected static SqlString GetSourceInformation(AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, FilterInfoEx filter, SecureSqlCommand command, IDictionary<string, object> queryParameters, IDataSourceContext context, string schemaName = null)
	{
		switch (objectSchema.Type)
		{
		case SqlSourceType.Table:
		case SqlSourceType.View:
		case SqlSourceType.LinkedTable:
			queryParameters = null;
			break;
		default:
			ULS.SendTraceTag(3006684u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "SqlDataProviderCommon.GetSourceInformation: Unsupported SqlSourceType: {0}", objectSchema.Type);
			throw new InvalidOperationException("This source type is not yet supported");
		case SqlSourceType.TVF:
		case SqlSourceType.InlineTVF:
			break;
		}
		string schemaName2 = schemaName ?? "Access";
		return _GetSourceInformation(objectSchema, objectSchema.ObjectName, fields, filter, command, queryParameters, context, schemaName2);
	}

	protected static SqlString ProcessQueryParameters(AccessObjectSchema objectSchema, SecureSqlCommand command, IDictionary<string, object> queryparameters)
	{
		if (queryparameters != null && queryparameters.Count > 0 && objectSchema.Parameters.Count > 0)
		{
			IEnumerable<SqlString> items = BuildQueryParametersEnumerable(objectSchema, command, queryparameters);
			return SqlScript.EncloseInParens(items.SeparateBy(", "));
		}
		return SqlString.Empty;
	}

	protected static IEnumerable<SqlString> BuildQueryParametersEnumerable(AccessObjectSchema objectSchema, SecureSqlCommand command, IDictionary<string, object> queryParameters)
	{
		foreach (SqlParameter param in objectSchema.Parameters)
		{
			yield return SqlString.ParameterizeValue(queryParameters[param.ParameterName.TrimStart('@')], command.Parameters);
		}
	}

	protected static SqlString GetUnqualifiedFieldList(IEnumerable<FieldInfo> fields)
	{
		if (fields == null || fields.Count() == 0)
		{
			return SqlString.Asterisk;
		}
		return fields.Select((FieldInfo field) => SqlString.Identifier(field.FieldName)).SeparateBy(", ");
	}

	protected static SqlString GetAliasedFieldList(AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields)
	{
		if (fields == null || fields.Count() == 0)
		{
			return SqlString.Identifier(objectSchema.ObjectName) + SqlString.Constant(".*");
		}
		return fields.Select((FieldInfo field) => field.GetFullyQualifiedDisplayField(aliasLookups: true)).SeparateBy(", ");
	}

	protected static SqlString GetConditionsClause(List<IDictionary> conditionsArray, SecureSqlCommand command)
	{
		return GetConditionsClause(conditionsArray, command, doNotParameterizeValues: false);
	}

	protected static SqlString GetConditionsClause(List<IDictionary> conditionsArray, SecureSqlCommand command, bool doNotParameterizeValues)
	{
		IEnumerable<SqlString> items = BuildConditionsEnumerableWrapper(conditionsArray, command, doNotParameterizeValues);
		return SqlScript.EncloseInParens(items.SeparateBy(") OR ("));
	}

	protected static SqlString GetConditionsClause(IDictionary conditions, SecureSqlCommand command, string sourceName)
	{
		return GetConditionsClause(conditions, command, sourceName, doNotParameterizeValues: false);
	}

	protected static SqlString GetConditionsClause(IDictionary conditions, SecureSqlCommand command, string sourceName, bool doNotParameterizeValues)
	{
		IEnumerable<SqlString> items = BuildConditionsEnumerable(conditions, command, sourceName, doNotParameterizeValues);
		return SqlScript.EncloseInParens(items.SeparateBy(") AND ("));
	}

	protected static IEnumerable<SqlString> BuildConditionsEnumerableWrapper(List<IDictionary> conditionsArray, SecureSqlCommand command, bool doNotParameterizeValues)
	{
		foreach (IDictionary conditions in conditionsArray)
		{
			yield return GetConditionsClause(conditions, command, null, doNotParameterizeValues);
		}
	}

	protected static IEnumerable<SqlString> BuildConditionsEnumerable(IDictionary conditions, SecureSqlCommand command, string sourceName, bool doNotParameterizeValues)
	{
		SqlStringBuilder conditionsClause = new SqlStringBuilder(128);
		foreach (DictionaryEntry condition in conditions)
		{
			conditionsClause.Clear();
			DictionaryEntry dictionaryEntry = condition;
			if (StringUtilities.ParseObjectAndProperty(dictionaryEntry.Key.ToString(), out var fieldSource, out var fieldName))
			{
				if (sourceName == null)
				{
					conditionsClause.Append(SqlString.QualifiedIdentifier(fieldSource, fieldName));
				}
				else
				{
					string text = fieldSource + "." + fieldName;
					conditionsClause.Append(SqlString.QualifiedIdentifier(sourceName, text));
				}
			}
			else if (sourceName == null)
			{
				DictionaryEntry dictionaryEntry2 = condition;
				conditionsClause.Append(SqlString.Identifier(dictionaryEntry2.Key.ToString()));
			}
			else
			{
				string[] array = new string[2] { sourceName, null };
				DictionaryEntry dictionaryEntry3 = condition;
				array[1] = dictionaryEntry3.Key.ToString();
				conditionsClause.Append(SqlString.QualifiedIdentifier(array));
			}
			DictionaryEntry dictionaryEntry4 = condition;
			if (dictionaryEntry4.Value == null)
			{
				conditionsClause.AppendConstant(" IS NULL ");
			}
			else
			{
				conditionsClause.AppendConstant(" = ");
				if (doNotParameterizeValues)
				{
					DictionaryEntry dictionaryEntry5 = condition;
					conditionsClause.Append(SqlString.Value(dictionaryEntry5.Value));
				}
				else
				{
					DictionaryEntry dictionaryEntry6 = condition;
					conditionsClause.Append(SqlString.ParameterizeValue(dictionaryEntry6.Value, command.Parameters));
				}
			}
			if (!SqlString.IsNullOrEmpty(conditionsClause.ToString()))
			{
				yield return conditionsClause.ToString();
			}
		}
	}

	protected static SqlString GetSetClause(AccessObjectSchema objectSchema, string[] identifiers, object[] values, SecureSqlCommand command)
	{
		IEnumerable<SqlString> items = BuildGenericEnumerable(objectSchema, identifiers, values, command, checkValues: false);
		return items.SeparateBy(", ");
	}

	protected static SqlString GetConditionsClause(AccessObjectSchema objectSchema, string[] identifiers, object[] conditions, SecureSqlCommand command)
	{
		IEnumerable<SqlString> items = BuildGenericEnumerable(objectSchema, identifiers, conditions, command, checkValues: true);
		return items.SeparateBy(" AND ");
	}

	protected static IEnumerable<SqlString> BuildGenericEnumerable(AccessObjectSchema objectSchema, string[] identifiers, object[] values, SecureSqlCommand command, bool checkValues)
	{
		SqlStringBuilder sqlClause = new SqlStringBuilder(128);
		for (int colIndex = 0; colIndex < identifiers.Length; colIndex++)
		{
			sqlClause.Clear();
			if (values[colIndex] != null && !identifiers[colIndex].Contains(":") && objectSchema.Columns[identifiers[colIndex]].ComputedValue == null)
			{
				sqlClause.Append(SqlString.Identifier(identifiers[colIndex]));
				if (checkValues && values[colIndex] == DBNull.Value)
				{
					sqlClause.AppendConstant(" IS NULL ");
				}
				else
				{
					sqlClause.AppendConstant(" = ");
					sqlClause.Append(SqlString.ParameterizeValue(SqlUtil.ToNullableSqlValue(values[colIndex]), command.Parameters));
					command.Parameters[command.Parameters.Count - 1].SqlDbType = objectSchema.Columns[identifiers[colIndex]].SqlType;
				}
			}
			if (!SqlString.IsNullOrEmpty(sqlClause.ToString()))
			{
				yield return sqlClause.ToString();
			}
		}
	}

	protected static SqlString GetFieldsList(string[] identifiers)
	{
		return identifiers.Select(SqlString.Identifier).SeparateBy(", ");
	}

	protected SqlString GetRowNumberOrderByClause(AccessObjectSchema objectSchema, string sortExpression, IEnumerable<FieldInfo> fields)
	{
		SqlString sqlString = GetOrderByClause(objectSchema, sortExpression, fields);
		if (SqlString.IsNullOrEmpty(sqlString))
		{
			if (objectSchema.Keys.Count > 0)
			{
				sqlString = SqlString.Constant("ORDER BY ") + SqlString.QualifiedIdentifier(objectSchema.ObjectName, objectSchema.Keys[0].Name);
			}
			else
			{
				sqlString = SqlString.Constant(" ORDER BY ");
				bool flag = true;
				foreach (Column value in objectSchema.Columns.Values)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						sqlString += SqlString.Constant(", ");
					}
					sqlString += SqlString.QualifiedIdentifier(objectSchema.ObjectName, value.Name);
				}
			}
		}
		return sqlString;
	}

	public SqlString GetOrderByClause(AccessObjectSchema objectSchema, string sortExpression)
	{
		return GetOrderByClause(objectSchema, sortExpression, null);
	}

	public SqlString GetOrderByClause(AccessObjectSchema objectSchema, string sortExpression, IEnumerable<FieldInfo> fields)
	{
		string orderBy = objectSchema.OrderBy;
		Dictionary<string, FieldInfo> dictionary = new Dictionary<string, FieldInfo>(SqlIdentifierComparer.Comparer);
		if (fields != null)
		{
			foreach (FieldInfo field in fields)
			{
				if (field.IsLookupDisplayField)
				{
					dictionary.Add(field.ForeignKeyField, field);
				}
			}
		}
		IEnumerable<OrderItem> first = ConvertSortExpressionToSql(sortExpression, dictionary);
		IEnumerable<OrderItem> second = ConvertSortExpressionToSql(orderBy, dictionary);
		IEnumerable<OrderItem> first2 = first.Concat(second);
		first2 = first2.Concat(objectSchema.Keys.Select((Column key) => new OrderItemField(key.Name, ascending: true)));
		first2 = first2.OrderedDistinct(OrderItemFieldComparer.Instance);
		first2 = first2.ToArray();
		ValidateAgainstKnownFields(first2, objectSchema);
		SqlString sqlString = GetOrderingTsql(first2, objectSchema.ObjectName);
		if (!SqlString.IsNullOrEmpty(sqlString))
		{
			sqlString = SqlString.Constant("ORDER BY ") + sqlString;
		}
		return sqlString;
	}

	public static SqlString GetOrderingTsql(IEnumerable<OrderItem> orderList, string objectName)
	{
		Func<OrderItem, SqlString> selector = (OrderItem orderItem) => orderItem.OrderItemSql(objectName) + SqlString.Constant(" ") + (orderItem.Ascending ? SqlString.Constant("ASC") : SqlString.Constant("DESC"));
		return orderList.Select(selector).SeparateBy(", ");
	}

	public SqlString GetOrderingTsql(string ordering, string objectName, IDictionary<string, FieldInfo> lookups)
	{
		IEnumerable<OrderItem> orderList = ConvertSortExpressionToSql(ordering, lookups);
		return GetOrderingTsql(orderList, objectName);
	}

	public static IEnumerable<FieldInfo> LookupsInProjectionOrFilter(IEnumerable<FieldInfo> fields, FilterInfoEx filter)
	{
		IEnumerable<FieldInfo> enumerable = ((fields == null) ? Enumerable.Empty<FieldInfo>() : fields.Where((FieldInfo field) => field.IsLookupDisplayField));
		if (filter != null && filter.FieldsInfo != null)
		{
			enumerable = enumerable.Concat(filter.FieldsInfo.Where((FieldInfo field) => field.IsLookupDisplayField));
		}
		return enumerable;
	}

	public static DataTable CombinedSearchResult(DataSet resultSet)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable = resultSet.Tables[0].Clone();
		string columnName = dataTable.Columns[0].ColumnName;
		string columnName2 = dataTable.Columns[1].ColumnName;
		foreach (DataTable table in resultSet.Tables)
		{
			foreach (DataRow row in table.Rows)
			{
				DataRow dataRow2 = dataTable.NewRow();
				foreach (DataColumn column in table.Columns)
				{
					dataRow2[column.ColumnName] = row[column];
				}
				string text = Convert.ToString(dataRow2[columnName2], CultureInfo.InvariantCulture);
				text = text.Replace("'", "''");
				string text2 = Convert.ToString(dataRow2[columnName], CultureInfo.InvariantCulture);
				text2 = text2.Replace("'", "''");
				if (dataTable.Select(string.Format(CultureInfo.InvariantCulture, "{0} = '{1}' AND {2} = '{3}'", SqlSecurity.EscapeIdentifier(columnName), text2, SqlSecurity.EscapeIdentifier(columnName2), text)).Length == 0)
				{
					dataTable.Rows.Add(dataRow2);
					dataRow2.AcceptChanges();
				}
			}
		}
		return dataTable;
	}

	protected static SqlString GetWhereClause(string restriction, FilterInfoEx filter, bool useFullTextSearch)
	{
		return GetWhereClause(restriction, filter, useFullTextSearch, null);
	}

	protected static SqlString GetWhereClause(string restriction, FilterInfoEx filter, bool useFullTextSearch, string sourceName)
	{
		string expressionAxl = filter?.Expression;
		IEnumerable<SqlString> source = new SqlString[3]
		{
			ConvertAxlExpressionToSql(restriction, sourceName),
			ConvertAxlExpressionToSql(expressionAxl, sourceName, ExpressionContexts.Filter),
			FilterTextParser.SqlFromFilterText(filter, useFullTextSearch)
		};
		source = source.Where((SqlString whereExpr) => !SqlString.IsNullOrEmpty(whereExpr));
		SqlString sqlString = source.SeparateBy(" AND ");
		if (!SqlString.IsNullOrEmpty(sqlString))
		{
			sqlString = SqlString.Constant(" WHERE ") + sqlString;
		}
		return sqlString;
	}

	protected static SqlString ConvertAxlExpressionToSql(string expressionAxl, string sourceName, ExpressionContexts context)
	{
		if (!string.IsNullOrEmpty(expressionAxl))
		{
			XElement expressionElement = Axl.Parse(expressionAxl);
			Expression expression = ExpressionService.ReadAxl(expressionElement, context, null);
			expression = expression.ReplaceFieldNames((string fieldName) => StringUtilities.FullyQualifyFieldName(fieldName, sourceName));
			return expression.GetSqlExpression();
		}
		return null;
	}

	protected static SqlString ConvertAxlExpressionToSql(string expression)
	{
		return ConvertAxlExpressionToSql(expression, null);
	}

	protected static SqlString ConvertAxlExpressionToSql(string expression, string sourceName)
	{
		return ConvertAxlExpressionToSql(expression, sourceName, ExpressionContexts.Sql);
	}

	protected IEnumerable<OrderItem> ConvertSortExpressionToSql(string sortExpression, IDictionary<string, FieldInfo> lookups)
	{
		if (string.IsNullOrEmpty(sortExpression))
		{
			yield break;
		}
		using OrderingReader reader = new OrderingReader(sortExpression);
		while (reader.Read())
		{
			yield return reader.GetOrderItem(lookups);
		}
	}

	protected static SqlString ReplaceParameterField(SqlString expression, KeyValuePair<string, SqlString> parameterEntry)
	{
		string text = "[^\\[\\]]";
		string text2 = "?";
		string text3 = parameterEntry.Key;
		string[] array = parameterEntry.Key.Split('.');
		if (array.Length > 1)
		{
			text = array[0];
			text3 = array[1];
			text2 = "";
		}
		string pattern = string.Format(CultureInfo.InvariantCulture, "(\\[{0}+\\].){1}\\[{2}\\]", new object[3] { text, text2, text3 });
		return SqlString.RegexReplace(expression, pattern, parameterEntry.Value, RegexOptions.None);
	}

	protected static IEnumerable<SqlString> GrabFieldsForRowFixUp(AccessObjectSchema objectSchema, Dictionary<string, SqlString> parameterMap, string updatableTable, int key)
	{
		string id = objectSchema.Keys[0].Name;
		List<QueryColumn> allDependentColumns = new List<QueryColumn>();
		if (objectSchema.DependentColumns != null)
		{
			foreach (List<QueryColumn> value in objectSchema.DependentColumns.Values)
			{
				allDependentColumns.AddRange(value);
			}
		}
		foreach (Column col in objectSchema.Columns.Values)
		{
			QueryColumn qcol = col as QueryColumn;
			if (qcol.BaseTableName == updatableTable && parameterMap.ContainsKey(qcol.Name))
			{
				yield return SqlString.Format("{0} AS {1}", parameterMap[qcol.Name], SqlString.Identifier(qcol.Name));
			}
			else if (qcol.ComputedValue != null)
			{
				SqlString expression = qcol.ComputedValue.SqlExpression;
				foreach (KeyValuePair<string, SqlString> item in parameterMap)
				{
					expression = ReplaceParameterField(expression, item);
				}
				yield return SqlString.Format("{0} AS {1}", expression, SqlString.Identifier(qcol.Name));
			}
			else if (!allDependentColumns.Contains(qcol))
			{
				yield return SqlString.Format("(select {0} from {1} where {2} = {3}) AS {4}", SqlString.Identifier(qcol.Name), SqlString.QualifiedIdentifier("AccessRunTime", objectSchema.ObjectName), SqlString.Identifier(id), SqlString.ValueAsConstant(key), SqlString.Identifier(qcol.Name));
			}
			else
			{
				yield return SqlString.Identifier(qcol.Name);
			}
		}
	}

	protected IEnumerable<SqlString> GetWhereClauseForFixUpDepdency(AccessObjectSchema objectSchema, Dictionary<string, SqlString> parameterMap, SecureSqlCommand command)
	{
		QueryColumn qcol;
		foreach (Column col in objectSchema.Columns.Values.Where((Column c) => c.IsUpdatable))
		{
			qcol = col as QueryColumn;
			if (qcol.IsForeignKey)
			{
				SqlString pkeyClause = qcol.ForeignKeyColumns.Select((string column) => SqlScript.EqualsClause(SqlString.Identifier(column), parameterMap[qcol.Name])).SeparateBy(" OR ");
				SqlString parameterName = parameterMap[qcol.Name];
				SqlString whereClausePart = ((command.Parameters[parameterName.ToString()].Value != DBNull.Value) ? SqlString.Format(" {0} = {1} ", SqlString.Identifier(qcol.Name), parameterName) : SqlString.Format(" {0} IS NULL ", SqlString.Identifier(qcol.Name)));
				if (pkeyClause != SqlString.Empty)
				{
					whereClausePart = SqlString.Concat(whereClausePart, SqlString.Format(" OR {0} ", pkeyClause));
				}
				yield return whereClausePart;
			}
		}
	}

	private static SqlString _GetSourceInformation(AccessObjectSchema objectSchema, string sourceName, IEnumerable<FieldInfo> fields, FilterInfoEx filter, SecureSqlCommand command, IDictionary<string, object> queryParameters, IDataSourceContext context, string schemaName)
	{
		SqlString qualifiedOptAliasedSourceName = context.GetQualifiedOptAliasedSourceName(sourceName, schemaName ?? "Access");
		qualifiedOptAliasedSourceName += ProcessQueryParameters(objectSchema, command, queryParameters);
		IEnumerable<FieldInfo> collection = LookupsInProjectionOrFilter(fields, filter);
		List<FieldInfo> list = new List<FieldInfo>(collection);
		if (objectSchema.LookupSets != null)
		{
			if (fields == null)
			{
				list.AddRange(objectSchema.LookupSets);
			}
			else
			{
				List<string> list2 = new List<string>();
				foreach (FieldInfo field in fields)
				{
					if (field.IsLookupDisplayField && field.TerminalNodeObject != null)
					{
						list2.Add(field.TerminalNodeObject.FieldName);
					}
				}
				foreach (FieldInfo lookupSet in objectSchema.LookupSets)
				{
					if ((lookupSet.TerminalNodeObject != null && list2.Contains(lookupSet.TerminalNodeObject.FieldName)) || list2.Contains(lookupSet.FieldName))
					{
						list.Add(lookupSet);
					}
				}
			}
		}
		if (list.Count() > 0)
		{
			IEnumerable<Tuple<string, string, string, string>> source = list.Select((FieldInfo field) => new Tuple<string, string, string, string>(field.ForeignKeyField, field.RowSource, field.RowSourceBoundField, field.JoinedTableForLookupField)).Distinct();
			qualifiedOptAliasedSourceName += SqlString.Concat(source.Select((Tuple<string, string, string, string> bindingInfo) => SqlString.Format(" LEFT OUTER JOIN {0} AS {1} ON {2} = {1}.{3}", context.GetQualifiedUnaliasedSourceName(bindingInfo.Item2), SqlString.Identifier(FieldInfo.MakeJoinedTableIdentifier((bindingInfo.Item4 == null) ? bindingInfo.Item2 : (bindingInfo.Item4 + ":" + bindingInfo.Item2), bindingInfo.Item1, bindingInfo.Item3)), SqlString.QualifiedIdentifier((bindingInfo.Item4 == null) ? sourceName : bindingInfo.Item4, bindingInfo.Item1), SqlString.Identifier(bindingInfo.Item3))));
		}
		return qualifiedOptAliasedSourceName;
	}

	private static bool ContainsInvalidFields(AccessObjectSchema objectSchema, Expression expression)
	{
		if (expression.Dependencies.Any((string dependentField) => !objectSchema.Columns.ContainsKey(dependentField)))
		{
			return true;
		}
		return false;
	}

	private static void ValidateAgainstKnownFields(IEnumerable<OrderItem> combinedOrdering, AccessObjectSchema objectSchema)
	{
		IEnumerable<OrderItemField> source = combinedOrdering.OfType<OrderItemField>();
		IEnumerable<OrderItemExpression> source2 = combinedOrdering.OfType<OrderItemExpression>();
		if (source.Any((OrderItemField orderItem) => !objectSchema.Columns.ContainsKey(orderItem.Field)) || source2.Any((OrderItemExpression orderItemExpression) => ContainsInvalidFields(objectSchema, orderItemExpression.Expression)))
		{
			string text = (from orderItem in source
				where !objectSchema.Columns.ContainsKey(orderItem.Field)
				select orderItem.Field).SeparateBy(", ");
			string text2 = (from orderItemExpression in source2
				where ContainsInvalidFields(objectSchema, orderItemExpression.Expression)
				select orderItemExpression.OrderItemSql().ToString()).SeparateBy(", ");
			string text3 = text;
			text3 += ((string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2)) ? string.Empty : ", ");
			text3 += text2;
			ULS.SendTraceTag(1668168u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "Invalid sort fields defined: {0}", text3);
			throw new DataException(AccessServerMessageId.OrderingException_InvalidColumnName, text3);
		}
	}
}
