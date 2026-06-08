using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TimesheetLineStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TimesheetLineStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TimesheetLineStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_TimesheetLine", "MSP_TimesheetLine", context, "TimesheetLineUID", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimesheetLineId",
			ColumnName = "TimesheetLineUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetLineUID", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_ActualOvertimeWorkBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualOvertimeWorkBillable", "MSP_TimesheetLine_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ActualOvertimeWorkNonBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualOvertimeWorkNonBillable", "MSP_TimesheetLine_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ActualWorkBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualWorkBillable", "MSP_TimesheetLine_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ActualWorkNonBillable":
			sqlColumnRef = AddPropertyReference(propertyName, "ActualWorkNonBillable", "MSP_TimesheetLine_ODATAView", null);
			break;
		case "ODATA_RESOURCE_AssignmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentUID", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_LastSavedWork":
			sqlColumnRef = AddPropertyReference(propertyName, "LastSavedWork", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_LCID":
			sqlColumnRef = AddPropertyReference(propertyName, "LCID", "MSP_TimesheetLineStatus", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_PeriodEndDate":
			sqlColumnRef = AddPropertyReference(propertyName, "EndDate", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_PeriodStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "StartDate", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_PlannedWork":
			sqlColumnRef = AddPropertyReference(propertyName, "PlannedWork", "MSP_TimesheetLine_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_TimesheetProject", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_TimesheetProject", null);
			break;
		case "ODATA_RESOURCE_TaskHierarchy":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskHierarchy", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_TimesheetTask", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_TimesheetTask", null);
			break;
		case "ODATA_RESOURCE_TimesheetApproverResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_TimesheetResource", "R1");
			break;
		case "ODATA_RESOURCE_TimesheetApproverResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_TimesheetResource", "R1");
			break;
		case "ODATA_RESOURCE_TimesheetClassDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetClass", null);
			break;
		case "ODATA_RESOURCE_TimesheetClassId":
			sqlColumnRef = AddPropertyReference(propertyName, "ClassUID", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_TimesheetClassName":
			sqlColumnRef = AddPropertyReference(propertyName, "ClassName", "MSP_TimesheetClass", null);
			break;
		case "ODATA_RESOURCE_TimesheetClassType":
			sqlColumnRef = AddPropertyReference(propertyName, "Type", "MSP_TimesheetClass", null);
			break;
		case "ODATA_RESOURCE_TimesheetId":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetUID", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_TimesheetLineComment":
			sqlColumnRef = AddPropertyReference(propertyName, "Comment", "MSP_TimesheetLine", null);
			break;
		case "ODATA_RESOURCE_TimesheetLineStatus":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetLineStatus", null);
			break;
		case "ODATA_RESOURCE_TimesheetLineStatusId":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetLineStatusID", "MSP_TimesheetLineStatus", null);
			break;
		case "ODATA_RESOURCE_TimesheetName":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetName", "MSP_Timesheet", null);
			break;
		case "ODATA_RESOURCE_TimesheetOwner":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_TimesheetResource", "R2");
			break;
		case "ODATA_RESOURCE_TimesheetOwnerId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_TimesheetResource", "R2");
			break;
		case "ODATA_RESOURCE_TimesheetPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodUID", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_TimesheetPeriodName":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodName", "MSP_TimesheetPeriod", null);
			break;
		case "ODATA_RESOURCE_TimesheetPeriodStatus":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetPeriodStatus", null);
			break;
		case "ODATA_RESOURCE_TimesheetPeriodStatusId":
			sqlColumnRef = AddPropertyReference(propertyName, "PeriodStatusID", "MSP_TimesheetPeriodStatus", null);
			break;
		case "ODATA_RESOURCE_TimesheetStatus":
			sqlColumnRef = AddPropertyReference(propertyName, "Description", "MSP_TimesheetStatus", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualOvertimeWorkNonBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualWorkBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ActualWorkNonBillable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_LastSavedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_LCID", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodEndDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PeriodStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlannedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskHierarchy", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetApproverResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetApproverResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetLineComment", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetLineId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetLineStatus", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetLineStatusId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetOwner", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetOwnerId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetPeriodName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetPeriodStatus", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetPeriodStatusId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetStatus", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetStatusId", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		if (!context.CustomFieldDataFactory.TryGetCustomFieldData(new Guid("bcc4636c-a59f-42c5-9da0-bf081b7cc2dc"), out var customFieldData))
		{
			return null;
		}
		return customFieldData;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ClassUID", "MSP_TimesheetLine", null), BuildColumnReference("ClassUID", "MSP_TimesheetClass", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_TimesheetClass", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetClass", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetLineStatus", "MSP_TimesheetLine", null), BuildColumnReference("TimesheetLineStatusID", "MSP_TimesheetLineStatus", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetLineStatus", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetLineStatus", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskNameUID", "MSP_TimesheetLine", null), BuildColumnReference("TaskNameUID", "MSP_TimesheetTask", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetTask", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ApproverResourceNameUID", "MSP_TimesheetLine", null), BuildColumnReference("ResourceNameUID", "MSP_TimesheetResource", "R1"));
		sqlJoinReference = BuildJoin("R1", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("R1", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetUID", "MSP_TimesheetLine", null), BuildColumnReference("TimesheetUID", "MSP_Timesheet", null));
		sqlJoinReference = BuildJoin("MSP_Timesheet", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_Timesheet", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectNameUID", "MSP_TimesheetLine", null), BuildColumnReference("ProjectNameUID", "MSP_TimesheetProject", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetLineUID", "MSP_TimesheetLine", null), BuildColumnReference("TimesheetLineUID", "MSP_TimesheetLine_ODATAView", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetLine_ODATAView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetLine_ODATAView", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ApproverResourceNameUID", "MSP_TimesheetLine", null), BuildColumnReference("ResourceNameUID", "MSP_TimesheetResource", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetResource", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_Timesheet", out var joinsPath);
		foreach (SqlJoinReference item in joinsPath)
		{
			instance.AppendJoinToPath("R2", item);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("OwnerResourceNameUID", "MSP_Timesheet", null), BuildColumnReference("ResourceNameUID", "MSP_TimesheetResource", "R2"));
		sqlJoinReference = BuildJoin("R2", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("R2", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_Timesheet", out joinsPath);
		foreach (SqlJoinReference item2 in joinsPath)
		{
			instance.AppendJoinToPath("MSP_TimesheetPeriod", item2);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("PeriodUID", "MSP_Timesheet", null), BuildColumnReference("PeriodUID", "MSP_TimesheetPeriod", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetPeriod", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetPeriod", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_Timesheet", out joinsPath);
		foreach (SqlJoinReference item3 in joinsPath)
		{
			instance.AppendJoinToPath("MSP_TimesheetStatus", item3);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetStatusID", "MSP_Timesheet", null), BuildColumnReference("TimesheetStatusID", "MSP_TimesheetStatus", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetStatus", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimesheetStatus", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_TimesheetResource", out joinsPath);
		foreach (SqlJoinReference item4 in joinsPath)
		{
			instance.AppendJoinToPath("MSP_EpmResource", item4);
		}
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_TimesheetResource", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResource", sqlJoinReference);
		instance.TryGetJoinsPath("MSP_TimesheetPeriod", out joinsPath);
		foreach (SqlJoinReference item5 in joinsPath)
		{
			instance.AppendJoinToPath("MSP_TimesheetPeriodStatus", item5);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetLineUID", "MSP_TimesheetActual", null), BuildColumnReference("TimesheetLineUID", "MSP_TimesheetLine", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_TimesheetLine", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Actuals", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ResourceUID", "MSP_TimesheetResource", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ApproverResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceNameUID", "MSP_TimesheetResource", null), BuildColumnReference("ApproverResourceNameUID", "MSP_TimesheetLine", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetLine", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ApproverResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimesheetUID", "MSP_Timesheet", null), BuildColumnReference("TimesheetUID", "MSP_TimesheetLine", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetLine", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Timesheet", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ClassUID", "MSP_TimesheetLine", null), BuildColumnReference("ClassUID", "MSP_TimesheetClass", null));
		sqlJoinReference = BuildJoin("MSP_TimesheetLine", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_TimesheetClass", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
