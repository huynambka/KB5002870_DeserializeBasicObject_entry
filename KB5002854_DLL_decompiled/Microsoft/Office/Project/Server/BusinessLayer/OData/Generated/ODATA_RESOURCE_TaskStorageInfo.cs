using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TaskStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TaskStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TaskStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Task", "MSP_EpmTask", context, "TaskUID", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TaskId",
			ColumnName = "TaskUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ParentTaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskParentUID", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_ParentTaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_EpmTask", "TaskParentTable");
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_TaskActualCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskActualDuration":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualDuration", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskActualFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualFinishDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskActualFixedCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualFixedCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskActualOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualOvertimeCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskActualOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualOvertimeWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskActualRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskActualRegularCost", "TaskActualRegularCost", "{0} - {1}", BuildColumnReference("TaskActualCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskActualRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskActualRegularWork", "TaskActualRegularWork", "{0} - {1}", BuildColumnReference("TaskActualWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskActualStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualStartDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskActualWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskActualWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskACWP":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskACWP", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskBCWP":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBCWP", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskBCWS":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBCWS", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBudgetCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBudgetWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskClientUniqueId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskClientUniqueId", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskCostVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCostVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskCPI":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCPI", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCreatedDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskCreatedRevisionCounter":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCreatedRevisionCounter", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskCV":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskCV", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskCVP":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskCVP", "TaskCVP", "CASE {0} WHEN 0 THEN 0 ELSE {1}/{0} END", BuildColumnReference("TaskBCWP", "MSP_EpmTask", null), BuildColumnReference("TaskCV", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskDeadline":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDeadline", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskDeliverableFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDeliverableFinishDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskDeliverableStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDeliverableStartDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskDuration":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDuration", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskDurationIsEstimated":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDurationIsEstimated", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskDurationString":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDurationString", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskDurationVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskDurationVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskEAC":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskEAC", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskEarlyFinish":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskEarlyFinish", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskEarlyStart":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskEarlyStart", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskFinishDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskFinishDateString":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskFinishDateString", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskFinishVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskFinishVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskFixedCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskFixedCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskFixedCostAssignmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "FixedCostAssignmentUID", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskFreeSlack":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskFreeSlack", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskHyperLinkAddress":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskHyperLinkAddress", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskHyperLinkFriendlyName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskHyperLinkFriendlyName", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskHyperLinkSubAddress":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskHyperLinkSubAddress", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIgnoresResourceCalendar":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIgnoresResourceCalendar", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIndex":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIndex", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsActive":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsActive", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsCritical":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsCritical", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsEffortDriven":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsEffortDriven", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsExternal":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsExternal", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsManuallyScheduled":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsManuallyScheduled", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsMarked":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsMarked", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsMilestone":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsMilestone", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsOverallocated":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsOverallocated", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsProjectSummary":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsProjectSummary", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsRecurring":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsRecurring", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskIsSummary":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsSummary", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskLateFinish":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskLateFinish", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskLateStart":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskLateStart", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskLevelingDelay":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskLevelingDelay", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskModifiedDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskModifiedRevisionCounter":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskModifiedRevisionCounter", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskOutlineLevel":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskOutlineLevel", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskOutlineNumber":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskOutlineNumber", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskOvertimeCost", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskOvertimeWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskPercentCompleted":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskPercentCompleted", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskPercentWorkCompleted":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskPercentWorkCompleted", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskPhysicalPercentCompleted":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskPhysicalPercentCompleted", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskPriority":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskPriority", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRegularCost", "TaskRegularCost", "{0} - {1}", BuildColumnReference("TaskCost", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRegularWork", "TaskRegularWork", "{0} - {1}", BuildColumnReference("TaskWork", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRemainingCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRemainingCost", "TaskRemainingCost", "{0} - {1}", BuildColumnReference("TaskCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRemainingDuration":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRemainingDuration", "TaskRemainingDuration", "{0} - {1}", BuildColumnReference("TaskDuration", "MSP_EpmTask", null), BuildColumnReference("TaskActualDuration", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRemainingOvertimeCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRemainingOvertimeCost", "TaskRemainingOvertimeCost", "{0} - {1}", BuildColumnReference("TaskOvertimeCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRemainingOvertimeWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRemainingOvertimeWork", "TaskRemainingOvertimeWork", "{0} - {1}", BuildColumnReference("TaskOvertimeWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRemainingRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRemainingRegularCost", "TaskRemainingRegularCost", "({0} - {1}) - ({2} - {3})", BuildColumnReference("TaskCost", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualCost", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeCost", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRemainingRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRemainingRegularWork", "TaskRemainingRegularWork", "({0} - {1}) - ({2} - {3})", BuildColumnReference("TaskWork", "MSP_EpmTask", null), BuildColumnReference("TaskOvertimeWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualOvertimeWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskRemainingWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskRemainingWork", "TaskRemainingWork", "{0} - {1}", BuildColumnReference("TaskWork", "MSP_EpmTask", null), BuildColumnReference("TaskActualWork", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskResourcePlanWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskResourcePlanWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskSPI":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskSPI", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskStartDate", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskStartDateString":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskStartDateString", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskStartVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskStartVariance", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskStatusManagerUID":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskStatusManagerUID", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskSV":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskSV", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskSVP":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskSVP", "TaskSVP", "CASE {0} WHEN 0 THEN 0 ELSE {1}/{0} END", BuildColumnReference("TaskBCWS", "MSP_EpmTask", null), BuildColumnReference("TaskSV", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskTCPI":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskTCPI", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskTotalSlack":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskTotalSlack", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskVAC":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskVAC", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskWBS":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_TaskWBS", "Comment", "CAST({0} AS NVARCHAR(MAX))", BuildColumnReference("TaskWBS", "MSP_EpmTask", null));
			break;
		case "ODATA_RESOURCE_TaskWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskWork", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TaskWorkVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskWorkVariance", "MSP_EpmTask", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ParentTaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ParentTaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualFixedCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskActualWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskACWP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBCWP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBCWS", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskClientUniqueId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCostVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCPI", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCreatedRevisionCounter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCV", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskCVP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskDeadline", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskDeliverableFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskDeliverableStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskDurationIsEstimated", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskDurationString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskDurationVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskEAC", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskEarlyFinish", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskEarlyStart", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskFinishDateString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskFinishVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskFixedCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskFixedCostAssignmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskFreeSlack", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskHyperLinkAddress", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskHyperLinkFriendlyName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskHyperLinkSubAddress", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIgnoresResourceCalendar", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIndex", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsActive", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsCritical", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsEffortDriven", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsExternal", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsManuallyScheduled", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsMarked", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsMilestone", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsOverallocated", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsProjectSummary", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsRecurring", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsSummary", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskLateFinish", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskLateStart", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskLevelingDelay", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskModifiedRevisionCounter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskOutlineLevel", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskOutlineNumber", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskPercentCompleted", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskPercentWorkCompleted", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskPhysicalPercentCompleted", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskPriority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRemainingCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRemainingDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRemainingOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRemainingOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRemainingRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRemainingRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskRemainingWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskResourcePlanWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskSPI", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskStartDateString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskStartVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskStatusManagerUID", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskSV", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskSVP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskTCPI", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskTotalSlack", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskVAC", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskWBS", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskWorkVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		if (!context.CustomFieldDataFactory.TryGetCustomFieldData(new Guid("ebad93e7-2149-410d-9a39-a8680738329d"), out var customFieldData))
		{
			return null;
		}
		return customFieldData;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskParentUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmTask", "TaskParentTable"));
		sqlJoinReference = BuildJoin("TaskParentTable", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("TaskParentTable", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Assignments", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_AssignmentsBaselines", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_AssignmentsBaselines", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaselineByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_AssignmentsBaselineTimephasedData", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTaskBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Baselines", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTaskBaselineByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_BaselinesTimephasedDataSet", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND (({2} = 0) OR ({2} = 1) OR ({2} = 2))", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("IssueUniqueID", "MSP_WssIssue", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Issues", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Issues", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND (({2} = 5) OR ({2} = 6) OR ({2} = 7) OR ({2} = 8))", BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("RiskUniqueID", "MSP_WssRisk", null), BuildColumnReference("RelationshipTypeID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_WssListItemAssociation", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Risks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("RelatedItemUID", "MSP_WssListItemAssociation", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("ListItemUID", "MSP_WssListItemAssociation", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Risks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("TaskUID", "MSP_EpmTaskByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("ProjectUID", "MSP_EpmTaskByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_TimephasedInfo", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
