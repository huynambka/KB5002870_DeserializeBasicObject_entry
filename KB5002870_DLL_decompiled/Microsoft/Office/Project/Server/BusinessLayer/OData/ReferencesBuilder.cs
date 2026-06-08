using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ReferencesBuilder
{
	private Dictionary<string, SqlTableReference> sqlTableNameToSqlTableRefMapping = new Dictionary<string, SqlTableReference>();

	private Dictionary<string, SqlColumnReferenceBase> colIdToSqlColumnRefMapping = new Dictionary<string, SqlColumnReferenceBase>();

	private string entityName;

	private string schema;

	private IProjectServerSqlSessionProvider sessionProvider;

	public string EntityName => entityName;

	public SqlTableReference MainSqlTable { get; private set; }

	public SqlColumnReferenceBase[] KeyColumnsReference { get; private set; }

	public string[] KeyPropertyNames { get; private set; }

	public SqlColumnReferenceBase CustomFieldJoinColumnReference { get; private set; }

	protected ReferencesBuilder(string entityName, string schema, string mainTableName, IODataContext context, string customFieldJoinColumn, KeyPropertyInfo[] keys)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		this.entityName = instance.GetStringValue(entityName, context.LanguageCulture);
		this.schema = schema;
		sessionProvider = context.SessionProvider;
		MainSqlTable = BuildSqlTableReference(mainTableName, null, context.SessionProvider);
		KeyColumnsReference = new SqlColumnReferenceBase[keys.Length];
		KeyPropertyNames = new string[keys.Length];
		for (int i = 0; i < keys.Length; i++)
		{
			KeyPropertyNames[i] = instance.GetStringValue(keys[i].PropertyName, context.LanguageCulture);
			KeyColumnsReference[i] = BuildSqlColumnReference(keys[i].ColumnName, MainSqlTable);
		}
		if (!string.IsNullOrWhiteSpace(customFieldJoinColumn))
		{
			CustomFieldJoinColumnReference = BuildSqlColumnReference(customFieldJoinColumn, MainSqlTable);
		}
	}

	public static ReferencesBuilder GetInstance(string entityName, string mainTableName, IODataContext context, string customFieldJoinColumn, params KeyPropertyInfo[] keyReferences)
	{
		if (keyReferences == null || keyReferences.Length == 0)
		{
			throw new ArgumentException("The list of keys cannot be empty or null");
		}
		return new ReferencesBuilder(entityName, context.ReportingSchema, mainTableName, context, customFieldJoinColumn, keyReferences);
	}

	public SqlColumnReferenceBase BuildSqlColumnReference(string columnName, SqlTableReference tableRef)
	{
		string key = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2] { columnName, tableRef.TableAlias });
		if (!colIdToSqlColumnRefMapping.TryGetValue(key, out var value))
		{
			value = SqlColumnReference.GetInstance(columnName, tableRef);
			colIdToSqlColumnRefMapping.Add(key, value);
		}
		return value;
	}

	public SqlColumnReferenceBase BuildSqlColumnReference(string columnName, string tableName, string tableAlias)
	{
		SqlTableReference tableRef = BuildSqlTableReference(tableName, tableAlias, sessionProvider);
		return BuildSqlColumnReference(columnName, tableRef);
	}

	public SqlColumnReferenceBase BuildSqlFormulaColumnReference(string colId, string formula, params SqlColumnReferenceBase[] columnsReferencedByFormula)
	{
		string key = ((columnsReferencedByFormula != null) ? (string.Format(CultureInfo.InvariantCulture, formula, columnsReferencedByFormula.Select((SqlColumnReferenceBase col) => col.GetSqlString()).ToArray()) + ":" + colId) : string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { colId, formula }));
		if (!colIdToSqlColumnRefMapping.TryGetValue(key, out var value))
		{
			SqlFormulaColumnReference instance = SqlFormulaColumnReference.GetInstance(formula);
			value = instance;
			if (columnsReferencedByFormula != null)
			{
				foreach (SqlColumnReferenceBase colRef in columnsReferencedByFormula)
				{
					instance.AddColumnReference(colRef);
				}
			}
			colIdToSqlColumnRefMapping.Add(key, value);
		}
		return value;
	}

	public SqlColumnReferenceBase BuildSqlColumnReferenceForCustomField(CfInfo cfInfo)
	{
		string key = (string.IsNullOrWhiteSpace(cfInfo.ValueTableAlias) ? cfInfo.ValueTableName : cfInfo.ValueTableAlias);
		if (!sqlTableNameToSqlTableRefMapping.TryGetValue(key, out var value))
		{
			value = SqlTableReferenceForCustomField.GetInstance(schema, cfInfo, sessionProvider);
			sqlTableNameToSqlTableRefMapping.Add(key, value);
		}
		if (CustomFieldJoinProvider.HasPrimaryCustomField(cfInfo))
		{
			string key2 = (string.IsNullOrWhiteSpace(cfInfo.PrimaryCustomField.ValueTableAlias) ? cfInfo.PrimaryCustomField.ValueTableName : cfInfo.PrimaryCustomField.ValueTableAlias);
			if (!sqlTableNameToSqlTableRefMapping.TryGetValue(key2, out var value2))
			{
				value2 = SqlTableReferenceForCustomField.GetInstance(schema, cfInfo.PrimaryCustomField, sessionProvider);
				sqlTableNameToSqlTableRefMapping.Add(key2, value2);
			}
			string formula = BuildSqlFormulaCaseFromType(cfInfo.SqlType, CastIsNecessaryForCustomField(cfInfo));
			return BuildSqlFormulaColumnReference(cfInfo.LookupTableUid.HasValue ? cfInfo.LookupTableUid.Value.ToString("D") : cfInfo.ValueColumnName, formula, SqlColumnReference.GetInstance(cfInfo.ValueColumnName, value), SqlColumnReference.GetInstance(cfInfo.PrimaryCustomField.ValueColumnName, value2));
		}
		if (CastIsNecessaryForCustomField(cfInfo))
		{
			string formula2 = BuildSqlFormulaCastFromType(cfInfo.SqlType);
			return BuildSqlFormulaColumnReference(cfInfo.LookupTableUid.HasValue ? cfInfo.LookupTableUid.Value.ToString("D") : cfInfo.ValueColumnName, formula2, SqlColumnReference.GetInstance(cfInfo.ValueColumnName, value));
		}
		return BuildSqlColumnReference(cfInfo.ValueColumnName, value);
	}

	public SqlConditionPart BuildCustomOnClause(string conditionTemplate, params SqlColumnReferenceBase[] referencedColumnsList)
	{
		return SqlConditionPart.GetInstance(conditionTemplate, referencedColumnsList);
	}

	public SqlJoinReference BuildJoin(SqlTableReference tableRef, JoinType joinType, SqlConditionPart onClause)
	{
		return SqlJoinReference.GetInstance(tableRef, joinType, onClause);
	}

	public SqlJoinReference BuildJoin(string tableName, string tableAlias, JoinType joinType, SqlConditionPart onClause)
	{
		SqlTableReference tableRef = BuildSqlTableReference(tableName, tableAlias, sessionProvider);
		return SqlJoinReference.GetInstance(tableRef, joinType, onClause);
	}

	private SqlTableReference BuildSqlTableReference(string tableName, string alias, IProjectServerSqlSessionProvider sessionProvider)
	{
		string key = (string.IsNullOrWhiteSpace(alias) ? tableName : alias);
		if (!sqlTableNameToSqlTableRefMapping.TryGetValue(key, out var value))
		{
			value = SqlTableReference.GetInstance(schema, tableName, alias, sessionProvider);
			sqlTableNameToSqlTableRefMapping.Add(value.TableKey, value);
		}
		return value;
	}

	private bool CastIsNecessaryForCustomField(CfInfo cfInfo)
	{
		if (!cfInfo.LookupTableUid.HasValue && cfInfo.SqlType == SqlDbType.NVarChar)
		{
			return false;
		}
		return true;
	}

	private static string BuildSqlFormulaCastFromType(SqlDbType sqlType)
	{
		return sqlType switch
		{
			SqlDbType.NVarChar => "CAST({0} as NVARCHAR(MAX))", 
			SqlDbType.Decimal => "CAST({0} as DECIMAL(25,6))", 
			_ => string.Format(CultureInfo.InvariantCulture, "CAST({{0}} as [{0}])", new object[1] { sqlType }), 
		};
	}

	private static string BuildSqlFormulaCaseFromType(SqlDbType sqlType, bool castNeeded)
	{
		string text = "(CASE WHEN {0} IS NOT NULL THEN {0} ELSE {1} END)";
		if (castNeeded)
		{
			return string.Format(BuildSqlFormulaCastFromType(sqlType), text);
		}
		return text;
	}
}
