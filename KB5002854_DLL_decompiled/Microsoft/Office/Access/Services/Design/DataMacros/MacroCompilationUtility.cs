using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.DataMacros;

internal static class MacroCompilationUtility
{
	internal const int EstimateTsqlSize = 4096;

	internal static string GetEventMacroName(string hostingTableName, DataMacroEventType eventType)
	{
		string empty = string.Empty;
		return "_dm_" + hostingTableName + eventType switch
		{
			DataMacroEventType.AfterInsert => "_AFTER_INSERT", 
			DataMacroEventType.AfterUpdate => "_AFTER_UPDATE", 
			DataMacroEventType.AfterDelete => "_AFTER_DELETE", 
			_ => throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl), 
		};
	}

	internal static XElement GetSingleChildByName(XElement parentNode, string childName, bool isRequired = false)
	{
		IEnumerable<XElement> source = from p in parentNode.Elements()
			where string.Equals(p.Name.LocalName, childName, StringComparison.Ordinal)
			select p;
		if (source.Count() == 1)
		{
			return source.First();
		}
		if (source.Count() == 0)
		{
			if (isRequired)
			{
				ULS.SendTraceTag(128408u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "A single <{0}/> clause is expected.", childName);
				throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
			}
			return null;
		}
		ULS.SendTraceTag(128409u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Only one <{0}/> clause is expected.", childName);
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
	}

	internal static string GetSingleChildValue(XElement parentNode, string childName, bool isRequired = false)
	{
		return GetSingleChildByName(parentNode, childName, isRequired)?.Value;
	}

	internal static string GetAttribute(XElement node, string attribute)
	{
		if (node.Attribute(attribute) != null)
		{
			return node.Attribute(attribute).Value;
		}
		return null;
	}

	internal static string GetAliasFromDataNode(XElement node)
	{
		XElement singleChildByName = GetSingleChildByName(node, "Data");
		if (singleChildByName == null)
		{
			ULS.SendTraceTag(128410u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "A single <Data/> clause is expected.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return GetAttribute(singleChildByName, "Alias");
	}

	internal static SqlString AddIndent(SqlString originalString)
	{
		if (originalString == null)
		{
			return null;
		}
		return SqlString.RegexReplace(originalString, "^", SqlString.Tab, RegexOptions.Multiline);
	}

	internal static SqlString GetSelectStatementForDefaultValue(AxlToTSqlContext context, string tableName, IDictionary<string, TempVariable> tempVariables)
	{
		SqlString empty = SqlString.Empty;
		AccessObjectSchema schemaFromCache = GetSchemaFromCache(context, tableName);
		foreach (KeyValuePair<string, TempVariable> tempVariable in tempVariables)
		{
			string key = tempVariable.Key;
			if (schemaFromCache.Columns[key].DefaultValue != null)
			{
				empty += SqlString.Format("SET @{0} = {1}\r\n", tempVariable.Value.Name, schemaFromCache.Columns[key].DefaultValue.SqlExpression);
			}
		}
		return empty;
	}

	internal static SqlString GetSourceWithParameters(string source, IList<SqlString> parameters)
	{
		return SqlString.Identifier(source) + GetQueryParameters(parameters);
	}

	internal static SqlString GetQueryParameters(IList<SqlString> queryParameters)
	{
		if (queryParameters == null || queryParameters.Count == 0)
		{
			return SqlString.Empty;
		}
		return SqlScript.EncloseInParens(queryParameters.SeparateBy(", "));
	}

	internal static SqlString GetOrderByStatement(AxlToTSqlContext context, string tableOrQuerySource)
	{
		AccessObjectSchema schemaFromCache = GetSchemaFromCache(context, tableOrQuerySource);
		return SqlDataProvider.Default.GetOrderByClause(schemaFromCache, string.Empty);
	}

	internal static SqlString GetTempVariableAssignments(IDictionary<string, TempVariable> tempVariables)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder(tempVariables.Count * 20);
		foreach (KeyValuePair<string, TempVariable> tempVariable in tempVariables)
		{
			sqlStringBuilder.AppendFormat("@{0} = {1},\r\n", tempVariable.Value.Name, SqlString.Identifier(tempVariable.Key));
		}
		if (sqlStringBuilder.Length >= 3)
		{
			sqlStringBuilder.Length -= 3;
		}
		return sqlStringBuilder.ToString();
	}

	internal static void CheckPseudoTableOperation(AxlToTSqlContext context, DataContextFrame frame, ref string source, ref SqlString whereCondition)
	{
		if (string.Equals(source, "DELETED", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(128411u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "EditRecord/DeleteRecord cannot operate on 'Old' alias or deleted record.");
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_UpdateOnDeletedRecord);
		}
		if (string.Equals(source, "INSERTED", StringComparison.OrdinalIgnoreCase))
		{
			source = frame.Alias.ToString();
			whereCondition = frame.GetWhereConditionFromPrimaryKey(context, GetPrimaryKey(context, source));
		}
	}

	internal static bool IsNullOrPseudoTableName(string tableOrQueryName)
	{
		if (string.IsNullOrEmpty(tableOrQueryName) || string.Equals(tableOrQueryName, "DELETED", StringComparison.OrdinalIgnoreCase) || string.Equals(tableOrQueryName, "INSERTED", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static AccessObjectSchema GetSchemaFromCache(AxlToTSqlContext context, string objectName)
	{
		AccessObjectSchema objectSchemaWithCommand = context.ObjectSchemaCache.GetObjectSchemaWithCommand(objectName, context.ActiveCommand);
		if (objectSchemaWithCommand == null)
		{
			ULS.SendTraceTag(262811u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Cannot get the object schema for object {0}", objectName);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidAxl);
		}
		return objectSchemaWithCommand;
	}

	internal static IList<Column> GetPrimaryKey(AxlToTSqlContext context, string objectName)
	{
		if (string.Equals("INSERTED", objectName, StringComparison.OrdinalIgnoreCase) || string.Equals("DELETED", objectName, StringComparison.OrdinalIgnoreCase))
		{
			objectName = context.HostingTableObject.Name;
		}
		if (context.HostingTableObject != null && context.HostingTableObject.Columns.Count > 0 && SqlIdentifierComparer.Comparer.Equals(context.HostingTableObject.Name, objectName))
		{
			return context.HostingTableObject.GetPrimaryKeyColumns();
		}
		AccessObjectSchema schemaFromCache = GetSchemaFromCache(context, objectName);
		return schemaFromCache.Keys;
	}

	internal static Column GetField(AxlToTSqlContext context, string objectName, string fieldName)
	{
		if (string.Equals("INSERTED", objectName, StringComparison.OrdinalIgnoreCase) || string.Equals("DELETED", objectName, StringComparison.OrdinalIgnoreCase))
		{
			objectName = context.HostingTableObject.Name;
		}
		Column value;
		if (context.HostingTableObject != null && context.HostingTableObject.Columns.Count > 0 && SqlIdentifierComparer.Comparer.Equals(context.HostingTableObject.Name, objectName))
		{
			if (context.HostingTableObject.Columns.TryGetValue(fieldName, out value))
			{
				return value;
			}
			ULS.SendTraceTag(262812u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Field {0} doesn't exist in object {1}", fieldName, context.HostingTableObject.Name);
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidIdentifier, GetObjectName(context), fieldName);
		}
		AccessObjectSchema schemaFromCache = GetSchemaFromCache(context, objectName);
		if (schemaFromCache.Columns.TryGetValue(fieldName, out value))
		{
			return value;
		}
		ULS.SendTraceTag(262813u, ULSCat.msoulscat_ACCSRV_Macro, ULSTraceLevel.Medium, "Field {0} doesn't exist in object {1}", fieldName, objectName);
		throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_InvalidIdentifier, GetObjectName(context), fieldName);
	}

	internal static bool HasActions(XElement statements)
	{
		IEnumerable<XElement> source = from p in statements.Descendants()
			where string.Equals(p.Name.LocalName, "Action", StringComparison.Ordinal)
			select p;
		if (source.Count() != 0)
		{
			return true;
		}
		return false;
	}

	internal static SqlString SetActionRunning(string actionName)
	{
		return SqlScript.SetClause(SqlString.Constant("@_dm_actionRunning"), SqlString.Value(actionName));
	}

	internal static SqlString SetMacroRunning(AxlToTSqlContext context)
	{
		return SqlScript.SetClause(SqlString.Constant("@_dm_macroRunning"), SqlString.Value(context.MacroNameLocalized));
	}

	internal static SqlString GetTraceStatement(string actionName)
	{
		return GetTraceStatement(actionName, string.Empty);
	}

	internal static SqlString GetTraceStatement(string actionName, string operand)
	{
		return GetTraceStatement(actionName, operand, SqlString.EscapedEmptyValue);
	}

	internal static SqlString GetTraceStatement(string actionName, string operand, SqlString output)
	{
		return GetTraceStatement(actionName, operand, output, null);
	}

	internal static SqlString GetTraceStatement(string actionName, string operand, SqlString output, IDictionary<string, TempVariable> variables)
	{
		return GetTraceStatement(actionName, operand, output, variables, SqlString.EscapedEmptyValue);
	}

	internal static SqlString GetTraceStatement(string actionName, string operand, SqlString output, IDictionary<string, TempVariable> variables, SqlString errorMsg)
	{
		bool flag = variables != null && variables.Count > 0;
		SqlString originalString = SqlScript.ExecStatement(SqlString.QualifiedIdentifier("AccessSystem", "LogActionTrace"), SqlString.Constant("@_dm_macroRunning"), SqlString.Value(actionName), SqlString.Value(operand), output, SqlString.Constant(flag ? "@_dm_targetRowInfo" : "N''"), errorMsg);
		if (flag)
		{
			return SqlString.Format("IF @_dm_traceOn > 0\r\nBEGIN\r\n{0}\r\n{1}\r\nEND", AddIndent(PrepareTargetRowInfo(variables)), AddIndent(originalString));
		}
		return SqlString.Constant("IF @_dm_traceOn > 0\r\n") + AddIndent(originalString);
	}

	internal static SqlString PrepareTargetRowInfo(IDictionary<string, TempVariable> variables)
	{
		if (variables == null || variables.Count == 0)
		{
			return SqlString.Empty;
		}
		SqlString rhsExpression = GetTargetRowInfo(variables).Aggregate((SqlString a, SqlString b) => a + SqlString.Constant(" + ' ; ' + ") + b);
		return SqlScript.SetClauseWithAmphere(SqlString.Constant("_dm_targetRowInfo"), rhsExpression);
	}

	internal static IEnumerable<SqlString> GetTargetRowInfo(IDictionary<string, TempVariable> variables)
	{
		foreach (KeyValuePair<string, TempVariable> pair in variables)
		{
			SqlString[] array = new SqlString[2];
			KeyValuePair<string, TempVariable> keyValuePair = pair;
			array[0] = SqlString.Identifier(keyValuePair.Key);
			KeyValuePair<string, TempVariable> keyValuePair2 = pair;
			array[1] = keyValuePair2.Value.Name;
			yield return SqlString.Format("'{0} = ' + ISNULL(CAST(@{1} AS NVARCHAR(220)), N'NULL')", array);
		}
	}

	internal static SqlString GetCommitTran()
	{
		return SqlString.Concat(GetDropContext() + SqlString.LineBreak, SqlString.Constant("IF @_dm_initialTranCount = 0 AND @@TRANCOUNT > 0\r\n\tCOMMIT TRAN"));
	}

	internal static SqlString GetDropContext()
	{
		return SqlString.Constant("IF @_dm_isTransactionOwner > 0\r\n\tDROP TABLE #TransactionOwner");
	}

	internal static SqlString SetActionEventTriggered()
	{
		return SqlString.Constant("IF OBJECT_ID('tempdb..#ActionEventContext') IS NOT NULL\r\n\tUPDATE #ActionEventContext SET IsActionEventTriggered=1 WHERE Id=1");
	}

	internal static string GetObjectName(AxlToTSqlContext context)
	{
		if (context.DataMacro.ObjectTypeDescription != SqlSourceType.Trigger)
		{
			return context.DataMacro.Name;
		}
		return context.HostingTableObject.Name;
	}
}
