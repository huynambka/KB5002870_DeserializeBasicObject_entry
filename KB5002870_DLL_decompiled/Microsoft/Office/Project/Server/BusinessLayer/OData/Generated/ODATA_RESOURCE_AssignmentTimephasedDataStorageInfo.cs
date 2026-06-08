using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_AssignmentTimephasedDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_AssignmentTimephasedDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_AssignmentTimephasedDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_AssignmentTimephasedData", "MSP_EpmAssignmentByDay", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_AssignmentId",
			ColumnName = "AssignmentUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentUID", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualCost", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualOvertimeCost", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualOvertimeWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentActualRegularCost", "AssignmentActualRegularCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentActualCost", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualOvertimeCost", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentActualRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentActualRegularWork", "AssignmentActualRegularWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentActualWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualOvertimeWork", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentActualWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBudgetCost", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBudgetMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBudgetMaterialWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBudgetWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentCombinedWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentCombinedWork", "AssignmentRemainingRegularWork", "CASE ISNULL({0}, 0) WHEN 0 THEN {1} WHEN 1 THEN {2} ELSE CASE WHEN {0} > {3} THEN {1} ELSE {2} END END", BuildColumnReference("ResourcePlanUtilizationType", "MSP_EpmProject", null), BuildColumnReference("AssignmentWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentResourcePlanWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("TimeByDay", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentCost", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentMaterialActualWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentMaterialActualWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentMaterialWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentModifiedDate", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentOvertimeCost", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentOvertimeWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRegularCost", "AssignmentRegularCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentCost", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentOvertimeCost", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRegularWork", "AssignmentRegularWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentOvertimeWork", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingCost", "AssignmentRemainingCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentCost", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualCost", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingOvertimeCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingOvertimeCost", "AssignmentRemainingOvertimeCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentOvertimeCost", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualOvertimeCost", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingOvertimeWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingOvertimeWork", "AssignmentRemainingOvertimeWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentOvertimeWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualOvertimeWork", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingRegularCost", "AssignmentRemainingRegularCost", "ISNULL(({0} - {1}) - ({2} - {3}), 0)", BuildColumnReference("AssignmentCost", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentOvertimeCost", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualCost", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualOvertimeCost", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingRegularWork", "AssignmentRemainingRegularWork", "ISNULL(({0} - {1}) - ({2} - {3}), 0)", BuildColumnReference("AssignmentWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentOvertimeWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualOvertimeWork", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingWork", "AssignmentRemainingWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentWork", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentActualWork", "MSP_EpmAssignmentByDay", null));
			break;
		case "ODATA_RESOURCE_AssignmentResourcePlanWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentResourcePlanWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentWork", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodUID", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_TaskIsActive":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsActive", "MSP_EpmAssignmentByDay", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_EpmTask", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBudgetMaterialWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentCombinedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentMaterialActualWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentMaterialWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentResourcePlanWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsActive", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmAssignment", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTask", sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmAssignmentByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_TimeByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimeByDay", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentByDay", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmAssignmentByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Assignment", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmAssignmentByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
