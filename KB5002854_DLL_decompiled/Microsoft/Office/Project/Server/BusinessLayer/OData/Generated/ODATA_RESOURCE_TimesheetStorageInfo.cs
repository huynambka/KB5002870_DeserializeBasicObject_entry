using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimesheetStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TimesheetStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TimesheetStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Timesheet", "MSP_Timesheet", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimesheetId",
			ColumnName = "TimesheetUID"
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
		case "ODATA_RESOURCE_TimesheetId":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetUID", "MSP_Timesheet", null);
			break;
		case "ODATA_RESOURCE_Comment":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_Comment", "Comment", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("Comment", "MSP_Timesheet", null));
			break;
		case "ODATA_RESOURCE_Description":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetPeriodStatus", null);
			break;
		case "ODATA_RESOURCE_EndDate":
			sqlColumnRef = AddPropertyReference(propertyName, "EndDate", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_Timesheet", null);
			break;
		case "ODATA_RESOURCE_PeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodUID", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_PeriodName":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodName", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_PeriodStatusId":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodStatusID", "MSP_TimesheetPeriodStatus", null);
			break;
		case "ODATA_RESOURCE_StartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StartDate", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_StatusDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetStatus", null);
			break;
		case "ODATA_RESOURCE_TimesheetName":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetName", "MSP_Timesheet", null);
			break;
		case "ODATA_RESOURCE_TimesheetOwner":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_TimesheetResource", null);
			break;
		case "ODATA_RESOURCE_TimesheetOwnerId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_TimesheetResource", null);
			break;
		case "ODATA_RESOURCE_TimesheetStatusId":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetStatusID", "MSP_Timesheet", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Comment", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Description", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EndDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodStatusId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_StatusDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetOwner", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetOwnerId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetStatusId", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("PeriodUID", "MSP_Timesheet", null), BuildColumnReference("PeriodUID", "MSP_TimesheetPeriod", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_TimesheetPeriod", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetPeriod", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetStatusID", "MSP_Timesheet", null), BuildColumnReference("TimesheetStatusID", "MSP_TimesheetStatus", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetStatus", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetStatus", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("OwnerResourceNameUID", "MSP_Timesheet", null), BuildColumnReference("ResourceNameUID", "MSP_TimesheetResource", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetResource", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_TimesheetPeriod", out var joinsPath);
		foreach (SqlJoinReference item in joinsPath)
		{
			instance.AppendJoinToPath("MSP_TimesheetPeriodStatus", item);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("PeriodStatusID", "MSP_TimesheetPeriod", null), BuildColumnReference("PeriodStatusID", "MSP_TimesheetPeriodStatus", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetPeriodStatus", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetPeriodStatus", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetUID", "MSP_TimesheetLine", null), BuildColumnReference("TimesheetUID", "MSP_Timesheet", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_Timesheet", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Lines", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("PeriodUID", "MSP_TimesheetPeriod", null), BuildColumnReference("PeriodUID", "MSP_Timesheet", null));
		sqlJoinReference = BuildJoin("MSP_Timesheet", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Periods", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
