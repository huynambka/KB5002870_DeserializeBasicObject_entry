using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.Library;

public static class PSDatabaseUtility
{
	private static Regex _regex = new Regex("^\\s*(?'type'\\w+)(\\s*\\(\\s*(?'num1'\\d+|MAX)(\\s*,\\s*(?'num2'\\d+))?\\s*\\))?\\s*$", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);

	public static string GetSiteSelectionSqlFunctionName(string tableOrViewName)
	{
		if (!tableOrViewName.StartsWith("MSP_", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("The table/view name must start with 'MSP_'. Parameter supplied was '" + tableOrViewName + "'", "tableOrViewName");
		}
		if (tableOrViewName.StartsWith("MSP_TVF_", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("The table/view name is already in TVF form! Parameter supplied was '" + tableOrViewName + "'", "tableOrViewName");
		}
		return "MSP_TVF_" + tableOrViewName.Substring(4);
	}

	public static string GetSiteSelectionSqlFunctionCall(string tableOrViewName)
	{
		return GetSiteSelectionSqlFunctionName(tableOrViewName) + "(@siteId)";
	}

	internal static void ParseSqlType(string s, out string typeName, out string num1, out string num2)
	{
		typeName = null;
		num1 = null;
		num2 = null;
		if (string.IsNullOrEmpty(s))
		{
			throw new ArgumentException("Null or empty argument given.", "s");
		}
		Match match = _regex.Match(s);
		if (!match.Success)
		{
			throw new ArgumentException("Invalid type string format.", "s");
		}
		typeName = match.Groups["type"].Value;
		if (match.Groups["num1"].Success)
		{
			num1 = match.Groups["num1"].Value;
		}
		if (match.Groups["num2"].Success)
		{
			num2 = match.Groups["num2"].Value;
		}
		typeName = typeName.ToLowerInvariant();
	}

	internal static string GetSiteDeletionStoredProcedureName()
	{
		return DataStoreEnum.PublishedStore.GetSchemaName(DatabaseType.Content) + ".MSP_DELETE_PWA_INSTANCE";
	}

	internal static IEnumerable<SqlDataRecord> IEnumerableToSqlDataRecords(IEnumerable enumerable, SqlMetaData columnMetaData)
	{
		if (enumerable == null)
		{
			yield break;
		}
		SqlDataRecord record = new SqlDataRecord(columnMetaData);
		foreach (object item in enumerable)
		{
			record.SetValue(0, item);
			yield return record;
		}
	}

	internal static SqlParameter CreateSqlTableParameter(string parameterName, IEnumerable<SqlDataRecord> parameterValue, string typeName)
	{
		SqlParameter sqlParameter = new SqlParameter(parameterName, parameterValue.Any() ? parameterValue : null);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = typeName;
		return sqlParameter;
	}
}
