using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class SchemaQualifiedUtilities
{
	private const string s_NoLockSuffix = "_#NOLOCK";

	private static Dictionary<string, DataStoreEnum> s_storeEnumsByName = new Dictionary<string, DataStoreEnum>
	{
		{
			DataStoreEnum.PublishedStore.GetSchemaName(DatabaseType.Content),
			DataStoreEnum.PublishedStore
		},
		{
			DataStoreEnum.WorkingStore.GetSchemaName(DatabaseType.Content),
			DataStoreEnum.WorkingStore
		},
		{
			DataStoreEnum.VersionsStore.GetSchemaName(DatabaseType.Content),
			DataStoreEnum.VersionsStore
		},
		{
			DataStoreEnum.ReportingStore.GetSchemaName(DatabaseType.Content),
			DataStoreEnum.ReportingStore
		}
	};

	private static HashSet<string> _wellKnownSqlObjects;

	public static bool IsAbortOnMissingSchemaEnabled => false;

	private static HashSet<string> WellKnownSystemSqlObjects
	{
		get
		{
			if (_wellKnownSqlObjects == null)
			{
				HashSet<string> hashSet = new HashSet<string>();
				hashSet.Add("sp_getapplock");
				hashSet.Add("sp_releaseapplock");
				hashSet.Add("sp_executesql");
				HashSet<string> value = hashSet;
				Interlocked.CompareExchange(ref _wellKnownSqlObjects, value, null);
			}
			return _wellKnownSqlObjects;
		}
	}

	public static void OnCommandMissingSchema(string sqlCommand)
	{
		using SqlCommand command = new SqlCommand(sqlCommand);
		OnCommandMissingSchema(command);
	}

	public static void OnCommandMissingSchema(SqlCommand command)
	{
	}

	public static string EnsureDatabaseObjectIsSchemaQualified(string schemaName, string databaseObjectName, bool useNoLock = false)
	{
		if (IsDatabaseObjectWellKnowSystemStoredProcedure(databaseObjectName))
		{
			return databaseObjectName;
		}
		if (IsDatabaseObjectAVariable(databaseObjectName))
		{
			return databaseObjectName;
		}
		if (IsDatabaseObjectATempTable(databaseObjectName))
		{
			return databaseObjectName;
		}
		if (IsDatabaseObjectSchemaQualified(databaseObjectName))
		{
			if (useNoLock && !IsDatabaseObjectANoLockTVF(databaseObjectName))
			{
				return databaseObjectName + "_#NOLOCK";
			}
			return databaseObjectName;
		}
		if (useNoLock && !IsDatabaseObjectANoLockTVF(databaseObjectName))
		{
			return string.Format("{0}.{1}{2}", schemaName, databaseObjectName, "_#NOLOCK");
		}
		return $"{schemaName}.{databaseObjectName}";
	}

	public static string StripSchemaQualifierIfPresent(string schemaName, string databaseObjectName)
	{
		if (!IsDatabaseObjectSchemaQualifiedWith(schemaName, databaseObjectName))
		{
			return databaseObjectName;
		}
		int num = databaseObjectName.IndexOf('.');
		return databaseObjectName.Substring(num + 1);
	}

	public static bool IsSchemaUsedInSql(string schemaName, string sqlCommandText)
	{
		string uppercaseSql = sqlCommandText.ToUpperInvariant();
		return (from prefix in SchemaQualifiedVariations(schemaName)
			where uppercaseSql.Contains(prefix)
			select prefix).Any();
	}

	public static bool IsCommandMissingExpectedSchema(string schemaName, string sqlCommandText)
	{
		if (IsDatabaseObjectWellKnowSystemStoredProcedure(sqlCommandText))
		{
			return false;
		}
		return !IsSchemaUsedInSql(schemaName, sqlCommandText);
	}

	private static bool IsDatabaseObjectAVariable(string databaseObjectName)
	{
		return databaseObjectName.StartsWith("@");
	}

	private static bool IsDatabaseObjectATempTable(string databaseObjectName)
	{
		return databaseObjectName.StartsWith("#");
	}

	private static bool IsDatabaseObjectANoLockTVF(string databaseObjectName)
	{
		return databaseObjectName.EndsWith("_#NOLOCK");
	}

	private static bool IsDatabaseObjectWellKnowSystemStoredProcedure(string databaseObjectName)
	{
		return WellKnownSystemSqlObjects.Contains(databaseObjectName);
	}

	private static bool IsDatabaseObjectSchemaQualifiedWith(string schemaName, string databaseObjectName)
	{
		return (from prefix in SchemaQualifiedVariations(schemaName)
			where databaseObjectName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
			select prefix).Any();
	}

	public static bool IsDatabaseObjectSchemaQualified(string databaseObjectName)
	{
		int num = databaseObjectName.IndexOf('.');
		if (num > 0)
		{
			return num < databaseObjectName.Length - 1;
		}
		return false;
	}

	public static bool TryParseSchemaAndObjectName(string databaseObjectName, out string schemaName, out string sqlObjectName)
	{
		int num = databaseObjectName.IndexOf('.');
		if (num > 0 && num < databaseObjectName.Length - 1)
		{
			schemaName = databaseObjectName.Substring(0, num);
			sqlObjectName = databaseObjectName.Substring(num + 1);
			return true;
		}
		schemaName = (sqlObjectName = null);
		return false;
	}

	public static bool TryParseSchemaAndObjectName(string databaseObjectName, out DataStoreEnum schema, out string sqlObjectName)
	{
		int num = databaseObjectName.IndexOf('.');
		if (num > 0 && num < databaseObjectName.Length - 1)
		{
			string text = databaseObjectName.Substring(0, num).ToLowerInvariant();
			if (text.StartsWith("[") && text.EndsWith("]"))
			{
				text = text.Substring(1, text.Length - 2);
			}
			schema = s_storeEnumsByName[text];
			sqlObjectName = databaseObjectName.Substring(num + 1);
			return true;
		}
		schema = DataStoreEnum.WorkingStore;
		sqlObjectName = null;
		return false;
	}

	public static string ConvertObjectToTVFFormat(string databaseObjectName)
	{
		if (IsDatabaseObjectSchemaQualified(databaseObjectName))
		{
			if (TryParseSchemaAndObjectName(databaseObjectName, out string schemaName, out string sqlObjectName))
			{
				if (!IsDatabaseObjectATempTable(sqlObjectName) && !DoesObjectNeedTVF(sqlObjectName))
				{
					return databaseObjectName;
				}
				string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(sqlObjectName);
				return EnsureDatabaseObjectIsSchemaQualified(schemaName, siteSelectionSqlFunctionCall);
			}
		}
		else if (IsDatabaseObjectATempTable(databaseObjectName) || !DoesObjectNeedTVF(databaseObjectName))
		{
			return databaseObjectName;
		}
		return PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(databaseObjectName);
	}

	private static bool DoesObjectNeedTVF(string databaseObjectName)
	{
		if ((databaseObjectName.StartsWith("MSP_TVF_", StringComparison.OrdinalIgnoreCase) && databaseObjectName.EndsWith("(@siteId)", StringComparison.OrdinalIgnoreCase)) || !databaseObjectName.StartsWith("MSP_", StringComparison.OrdinalIgnoreCase) || (databaseObjectName.StartsWith("MSP_", StringComparison.OrdinalIgnoreCase) && databaseObjectName.Contains("(@siteId")))
		{
			return false;
		}
		return true;
	}

	public static string ConvertToSqlTableForm(string tvfDatabaseObjectName)
	{
		if (IsDatabaseObjectSchemaQualified(tvfDatabaseObjectName))
		{
			if (TryParseSchemaAndObjectName(tvfDatabaseObjectName, out string schemaName, out string sqlObjectName))
			{
				string text = ConvertSimpleObjectToSqlTableForm(sqlObjectName);
				if (!text.Equals(sqlObjectName, StringComparison.OrdinalIgnoreCase))
				{
					return EnsureDatabaseObjectIsSchemaQualified(schemaName, text);
				}
			}
			return tvfDatabaseObjectName;
		}
		return ConvertSimpleObjectToSqlTableForm(tvfDatabaseObjectName);
	}

	private static string ConvertSimpleObjectToSqlTableForm(string tvfDatabaseObjectName)
	{
		StringBuilder stringBuilder = new StringBuilder(tvfDatabaseObjectName.Length);
		if (tvfDatabaseObjectName.StartsWith("MSP_TVF_", StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.Append("MSP_");
			if (tvfDatabaseObjectName.EndsWith("(@siteId)", StringComparison.OrdinalIgnoreCase))
			{
				stringBuilder.Append(tvfDatabaseObjectName.Substring(8, tvfDatabaseObjectName.Length - 17));
			}
			else
			{
				stringBuilder.Append(tvfDatabaseObjectName.Substring(8));
			}
			return stringBuilder.ToString();
		}
		return TrimEndingTVFFunctionCall(tvfDatabaseObjectName);
	}

	public static string TrimEndingTVFFunctionCall(string sqlFunctionCall)
	{
		if (sqlFunctionCall.EndsWith("(@siteId)", StringComparison.OrdinalIgnoreCase))
		{
			return sqlFunctionCall.Substring(0, sqlFunctionCall.Length - "(@siteId)".Length);
		}
		return sqlFunctionCall;
	}

	private static IEnumerable<string> SchemaQualifiedVariations(string schemaName)
	{
		yield return string.Format(CultureInfo.InvariantCulture, "{0}.", new object[1] { schemaName.ToUpperInvariant() });
		yield return string.Format(CultureInfo.InvariantCulture, "[{0}].", new object[1] { schemaName.ToUpperInvariant() });
		yield return "TEMPDB..";
	}
}
