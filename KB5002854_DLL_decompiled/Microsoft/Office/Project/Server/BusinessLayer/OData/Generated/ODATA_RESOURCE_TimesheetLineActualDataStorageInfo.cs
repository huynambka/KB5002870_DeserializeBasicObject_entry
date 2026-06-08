using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimesheetLineActualDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TimesheetLineActualDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TimesheetLineActualDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_TimesheetLineActualData", "MSP_TimesheetActual", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimesheetLineId",
			ColumnName = "TimesheetLineUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_AdjustmentIndex",
			ColumnName = "AdjustmentIndex"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimeByDay",
			ColumnName = "TimeByDay"
		}));
	}

	public override bool TryGetColumnRef(string propertyName, out SqlColumnReferenceBase sqlColumnRef)
	{
		if (base.TryGetColumnRef(propertyName, out sqlColumnRef))
		{
			return true;
		}
		IOdataResourceManager instance = OdataResourceManager.Instance;
		switch (instance.GetResourceIdForString(propertyName, context.LanguageCulture))
		{
		case "ODATA_RESOURCE_TimesheetLineId":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetLineUID", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_AdjustmentIndex":
			sqlColumnRef = AddPropertyReference(propertyName, "AdjustmentIndex", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_ActualOvertimeWorkBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualOvertimeWorkBillable", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_ActualOvertimeWorkNonBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualOvertimeWorkNonBillable", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_ActualWorkBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualWorkBillable", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_ActualWorkNonBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualWorkNonBillable", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_Comment":
			sqlColumnRef = AddPropertyReference(propertyName, "Comment", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_LastChangedResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_TimesheetResource", null);
			break;
		case "ODATA_RESOURCE_PlannedWork":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannedWork", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_ResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_TimeByDay_DayOfMonth":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay_DayOfMonth", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_TimeByDay_DayOfWeek":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay_DayOfWeek", "MSP_TimesheetActual", null);
			break;
		case "ODATA_RESOURCE_TimesheetLineModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetLineModifiedDate", "MSP_TimesheetActual", null);
			break;
		default:
			sqlColumnRef = null;
			return false;
		}
		return true;
	}

	public override void ExecuteForEachProperty(Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkNonBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualWorkBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualWorkNonBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AdjustmentIndex", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Comment", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_LastChangedResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeByDay_DayOfMonth", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeByDay_DayOfWeek", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetLineId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetLineModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("LastChangedResourceNameUID", "MSP_TimesheetActual", null), BuildColumnReference("ResourceNameUID", "MSP_TimesheetResource", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_TimesheetResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetResource", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_TimesheetResource", out var joinsPath);
		foreach (SqlJoinReference item in joinsPath)
		{
			instance.AppendJoinToPath("MSP_EpmResource", item);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_TimesheetResource", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResource", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceNameUID", "MSP_TimesheetResource", null), BuildColumnReference("LastChangedResourceNameUID", "MSP_TimesheetActual", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_TimesheetActual", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_LastChangedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_TimesheetResource", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_LastChangedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimeByDay", "MSP_TimeByDay", null), BuildColumnReference("TimeByDay", "MSP_TimesheetActual", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetActual", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetLineUID", "MSP_TimesheetLine", null), BuildColumnReference("TimesheetLineUID", "MSP_TimesheetActual", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetActual", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_TimesheetLine", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
