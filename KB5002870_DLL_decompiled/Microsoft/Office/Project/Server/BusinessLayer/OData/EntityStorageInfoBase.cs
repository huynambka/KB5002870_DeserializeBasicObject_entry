using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal abstract class EntityStorageInfoBase
{
	protected readonly IODataContext context;

	private ICustomFieldData cfData;

	private JoinProvider intrinsicPropertiesJoinProvider;

	private JoinProvider navigationalPropertiesJoinProvider;

	private CustomFieldJoinProvider customFieldJoinProvider;

	private ReferencesBuilder refBuilder;

	protected Dictionary<string, SqlColumnReferenceBase> propertyNameToColumnReferenceMapping = new Dictionary<string, SqlColumnReferenceBase>();

	public SqlTableReference MainSqlTable => refBuilder.MainSqlTable;

	public SqlColumnReferenceBase[] KeyColumnReferences => refBuilder.KeyColumnsReference;

	public string[] KeyPropertyNames => refBuilder.KeyPropertyNames;

	public bool HasCustomFieldData => CustomFieldData != null;

	protected ICustomFieldData CustomFieldData
	{
		get
		{
			if (cfData == null)
			{
				cfData = LazyInitializeCustomFieldData();
			}
			return cfData;
		}
	}

	private JoinProvider JoinProvider
	{
		get
		{
			if (intrinsicPropertiesJoinProvider == null)
			{
				intrinsicPropertiesJoinProvider = GetJoinProvider();
			}
			return intrinsicPropertiesJoinProvider;
		}
	}

	private JoinProvider NavigationalJoinProvider
	{
		get
		{
			if (navigationalPropertiesJoinProvider == null)
			{
				navigationalPropertiesJoinProvider = GetNavigationalJoinProvider();
			}
			return navigationalPropertiesJoinProvider;
		}
	}

	private CustomFieldJoinProvider CustomFieldJoinProvider
	{
		get
		{
			if (customFieldJoinProvider == null && CustomFieldData != null)
			{
				customFieldJoinProvider = CustomFieldJoinProvider.GetInstance(refBuilder, context.LanguageCulture);
			}
			return customFieldJoinProvider;
		}
	}

	protected EntityStorageInfoBase(IODataContext context, ReferencesBuilder refBuilder)
	{
		this.context = context;
		this.refBuilder = refBuilder;
	}

	public virtual bool TryGetColumnRef(string propertyName, out SqlColumnReferenceBase sqlColumnRef)
	{
		if (propertyNameToColumnReferenceMapping.TryGetValue(propertyName, out sqlColumnRef))
		{
			context.Error.SendTraceTag(82625u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Property '{0}' found in the cache, returning column reference '{1}'", propertyName, sqlColumnRef.GetSqlString());
			return true;
		}
		if (CustomFieldData != null && CustomFieldData.CustomFields.TryGetValue(propertyName, out var value))
		{
			sqlColumnRef = refBuilder.BuildSqlColumnReferenceForCustomField(value);
			context.Error.SendTraceTag(278944u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Property '{0}' resolved as a custom field, returning column reference '{1}'", propertyName, sqlColumnRef.GetSqlString());
			return true;
		}
		return false;
	}

	public IEnumerable<string> GetAllMultiValueProperties()
	{
		if (CustomFieldData == null)
		{
			return null;
		}
		return from cfData in CustomFieldData.CustomFields
			where cfData.Value.IsMultiValue
			select cfData.Key;
	}

	public virtual void ExecuteForEachProperty(Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		if (CustomFieldData == null)
		{
			return;
		}
		foreach (string key in CustomFieldData.CustomFields.Keys)
		{
			ExecuteForPropertyName(key, methodToExecuteForEachProperty);
		}
	}

	public IEnumerable<SqlJoinReference> GetJoinReferencePathForTable(SqlTableReference tableRef)
	{
		if (tableRef == MainSqlTable)
		{
			return new SqlJoinReference[0];
		}
		string text;
		if (tableRef is SqlTableReferenceForCustomField tableRef2)
		{
			if (!HasCustomFieldData)
			{
				text = string.Format(CultureInfo.InvariantCulture, "The argument ('{0}') is invalid. It is a custom field SqlTableReference and the current entity does not support custom fields", new object[1] { tableRef.TableAlias });
				context.Error.SendTraceTag(82627u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, text);
				throw new ArgumentException(text);
			}
			return CustomFieldJoinProvider.GetJoinsPath(tableRef2);
		}
		if (JoinProvider.TryGetJoinsPath(tableRef.TableKey, out var joinsPath))
		{
			return joinsPath;
		}
		text = string.Format(CultureInfo.InvariantCulture, "Cannot get JOIN path from '{0}' to '{1}'", new object[2] { MainSqlTable.TableAlias, tableRef.TableAlias });
		context.Error.SendTraceTag(82628u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, text);
		throw new ArgumentException(text);
	}

	public IEnumerable<SqlJoinReference> GetJoinReferencePathForNavigationalProperty(ResourceProperty navigationalProperty)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (navigationalProperty == null)
		{
			throw new ArgumentNullException("navigationalProperty");
		}
		if ((int)navigationalProperty.Kind != 8 && (int)navigationalProperty.Kind != 16)
		{
			throw new ArgumentException("navigationalProperty must reference a navigational property");
		}
		if (NavigationalJoinProvider.TryGetJoinsPath(navigationalProperty.Name, out var joinsPath))
		{
			return joinsPath;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "Cannot get JOIN path from '{0}' for navigational property '{1}'", new object[2] { MainSqlTable.TableAlias, navigationalProperty.Name });
		context.Error.SendTraceTag(106783u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, text);
		throw new ArgumentException(text);
	}

	protected abstract JoinProvider GetJoinProvider();

	protected abstract JoinProvider GetNavigationalJoinProvider();

	protected virtual ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected void ExecuteForPropertyName(string propertyName, Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		if (TryGetColumnRef(propertyName, out var sqlColumnRef))
		{
			methodToExecuteForEachProperty(propertyName, sqlColumnRef);
		}
	}

	protected SqlColumnReferenceBase AddPropertyReference(string propertyName, string columnName, string tableName, string tableAlias)
	{
		if (propertyNameToColumnReferenceMapping.ContainsKey(propertyName))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Property '{0}' is already added", new object[1] { propertyName }));
		}
		SqlColumnReferenceBase sqlColumnReferenceBase = refBuilder.BuildSqlColumnReference(columnName, tableName, tableAlias);
		propertyNameToColumnReferenceMapping.Add(propertyName, sqlColumnReferenceBase);
		return sqlColumnReferenceBase;
	}

	protected SqlColumnReferenceBase AddPropertyReference(string propertyName, string columnName1, string tableName1, string tableAlias1, string columnName2, string tableName2, string tableAlias2, string flightName)
	{
		if (propertyNameToColumnReferenceMapping.ContainsKey(propertyName))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Property '{0}' is already added", new object[1] { propertyName }));
		}
		ExpFeatureId result;
		SqlColumnReferenceBase sqlColumnReferenceBase = ((!Enum.TryParse<ExpFeatureId>(flightName, ignoreCase: true, out result) || !Flighting.IsFlightEnabled(context.Site, context.CorrelationId, result)) ? refBuilder.BuildSqlColumnReference(columnName1, tableName1, tableAlias1) : refBuilder.BuildSqlColumnReference(columnName2, tableName2, tableAlias2));
		propertyNameToColumnReferenceMapping.Add(propertyName, sqlColumnReferenceBase);
		return sqlColumnReferenceBase;
	}

	protected SqlColumnReferenceBase AddFormulaPropertyReference(string propertyName, string columnId, string formula, params SqlColumnReferenceBase[] referenceColumns)
	{
		if (propertyNameToColumnReferenceMapping.ContainsKey(propertyName))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Property '{0}' is already added", new object[1] { propertyName }));
		}
		return refBuilder.BuildSqlFormulaColumnReference(columnId, formula, referenceColumns);
	}

	protected SqlColumnReferenceBase BuildColumnReference(string columnName, string tableName, string tableAlias)
	{
		return refBuilder.BuildSqlColumnReference(columnName, tableName, tableAlias);
	}

	protected SqlConditionPart BuildOnClause(string onClauseTemplate, params SqlColumnReferenceBase[] colRefs)
	{
		return refBuilder.BuildCustomOnClause(onClauseTemplate, colRefs);
	}

	protected SqlJoinReference BuildJoin(string tableName, string tableAlias, JoinType joinType, SqlConditionPart onClause)
	{
		return refBuilder.BuildJoin(tableName, tableAlias, joinType, onClause);
	}
}
