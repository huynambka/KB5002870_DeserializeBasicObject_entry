using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TaskTimephasedDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TaskTimephasedDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TaskTimephasedDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_TaskTimephasedData", "MSP_EpmTaskByDay", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TaskId",
			ColumnName = "TaskUID"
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
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmTaskByDay", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_EpmTaskByDay", null);
			break;
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay", "MSP_EpmTaskByDay", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodUID", "MSP_EpmTaskByDay", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_TaskActualCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualCost", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskActualCost", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
			break;
		case "ODATA_RESOURCE_TaskActualWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualWork", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskActualWork", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
			break;
		case "ODATA_RESOURCE_TaskBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBudgetCost", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskBudgetCost", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
			break;
		case "ODATA_RESOURCE_TaskBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBudgetWork", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskBudgetWork", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
			break;
		case "ODATA_RESOURCE_TaskCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCost", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskCost", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
			break;
		case "ODATA_RESOURCE_TaskIsActive":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsActive", "MSP_EpmTaskByDay", null);
			break;
		case "ODATA_RESOURCE_TaskIsProjectSummary":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsProjectSummary", "MSP_EpmTaskByDay", null);
			break;
		case "ODATA_RESOURCE_TaskModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskModifiedDate", "MSP_EpmTaskByDay", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskOvertimeWork", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskOvertimeWork", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
			break;
		case "ODATA_RESOURCE_TaskResourcePlanWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskResourcePlanWork", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskResourcePlanWork", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
			break;
		case "ODATA_RESOURCE_TaskWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskWork", "MSP_EpmTaskByDay_ODATAView", "MSP_EpmTaskByDay_ODATAView", "TaskWork", "MSP_EpmTaskByDay", "MSP_EpmTaskByDay", "ProjectServer_UpdateTaskByDayTable");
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsActive", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsProjectSummary", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskResourcePlanWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("ProjectUID", "MSP_EpmTaskByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmTaskByDay_ODATAView", null), BuildColumnReference("TaskUID", "MSP_EpmTaskByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTaskByDay_ODATAView", null), BuildColumnReference("TimeByDay", "MSP_EpmTaskByDay", null), BuildColumnReference("TimeByDay", "MSP_EpmTaskByDay_ODATAView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmTaskByDay_ODATAView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTaskByDay_ODATAView", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmTaskByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTaskByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTask", sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmTaskByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_TimeByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimeByDay", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmTaskByDay", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmTaskByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("ProjectUID", "MSP_EpmTaskByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmTaskByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmTaskByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmTaskByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmTaskByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
