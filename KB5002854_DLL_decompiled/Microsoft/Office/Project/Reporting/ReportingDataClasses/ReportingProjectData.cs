using System.Data;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Reporting.ReportingDataClasses;

internal class ReportingProjectData
{
	public bool m_fullSyncIsNeeded;

	public ReportingProjectCoreDataset m_projectData;

	public ReportingAssignmentCoreDataSet m_insertedAssignmentsData;

	public ReportingAssignmentCoreDataSet m_updatedAssignmentsData;

	public ReportingAssignmentBudgetDataSet m_changedAssignmentsBudgetData;

	public ReportingAssignmentListDataSet m_assignmentGuidListForTimephasedDataChanges;

	public ReportingAssignmentListDataSet m_projSummaryAssignmentGuidListForTimephasedDataChanges;

	public ReportingAssignmentUidPKListDataSet m_deletedRegularAssignmentsList;

	public ReportingTaskUidPKListDataSet m_resetedFixedCostAssignmentsList;

	public ReportingAssignmentFixedCostDataSet m_fixedCostAssignmentsData;

	public ReportingTaskCoreDataSet m_insertedTasksData;

	public ReportingTaskCoreDataSet m_updatedTasksData;

	public ReportingTaskCoreDataSet m_updatedTaskStatusManagerData;

	public ReportingTaskUidPKListDataSet m_taskWithFixedCost;

	public ReportingTaskBudgetDataSet m_changedTasksBudgetData;

	public ReportingTaskListDataSet m_taskGuidListForTimephasedDataChanges;

	public ReportingTaskDeletedDataSet m_deletedTasksList;

	public ReportingAssignmentCoreBaselineDataSet m_insertedAssignmentBaselineData;

	public ReportingAssignmentCoreBaselineDataSet m_updatedAssignmentBaselineData;

	public ReportingBaselineAssignmentUidListDataSet m_assignmentGuidListForTimephasedBaselineDataChanges;

	public ReportingAssignmentFixedCostBaselineDataSet m_fixedCostAssignmentBaselineData;

	public ReportingBaselineDeletedDataSet m_deletedRegularAssignmentBaselineData;

	public ReportingBaselineDeletedDataSet m_resetedFixedCostAssignmentBaselineData;

	public ReportingTaskCoreBaselineDataSet m_insertedTaskBaselineData;

	public ReportingTaskCoreBaselineDataSet m_updatedTaskBaselineData;

	public ReportingBaselineDeletedDataSet m_deletedTaskBaselineData;

	public ReportingBaselineTaskUidListDataSet m_taskGuidListForTimephasedBaselineDataChanges;

	public ReportingBaselineTaskUidPKListDataSet m_taskBaselineWithFixedCost;

	public ReportingTaskPositionalFieldsDataSet m_updatedTaskPositionalFields;

	public ReportingAssignmentCoreBudgetBaselineDataSet m_changedAssignmentBudgetBaselineData;

	public ReportingTaskBudgetBaselineDataSet m_changedTaskBudgetBaselineData;

	public ReportingCustomFieldValueDeleteDataSet m_customFieldValuesDeletedProjectCode;

	public ReportingCustomFieldValueDeleteDataSet m_customFieldValuesDeletedAssignmentCode;

	public ReportingCustomFieldValueDeleteDataSet m_customFieldValuesDeletedTaskCode;

	public ReportingCustomFieldCodeDataSet m_customFieldValuesProjectCode;

	public ReportingCustomFieldDateTimeDataSet m_customFieldValuesProjectDate;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesProjectDuration;

	public ReportingCustomFieldBooleanDataSet m_customFieldValuesProjectFlag;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesProjectNumber;

	public ReportingCustomFieldStringDataSet m_customFieldValuesProjectText;

	public ReportingCustomFieldCodeDataSet m_customFieldValuesAssignmentCode;

	public ReportingCustomFieldDateTimeDataSet m_customFieldValuesAssignmentDate;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesAssignmentDuration;

	public ReportingCustomFieldBooleanDataSet m_customFieldValuesAssignmentFlag;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesAssignmentNumber;

	public ReportingCustomFieldStringDataSet m_customFieldValuesAssignmentText;

	public ReportingCustomFieldCodeDataSet m_customFieldValuesTaskCode;

	public ReportingCustomFieldDateTimeDataSet m_customFieldValuesTaskDate;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesTaskDuration;

	public ReportingCustomFieldBooleanDataSet m_customFieldValuesTaskFlag;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesTaskNumber;

	public ReportingCustomFieldStringDataSet m_customFieldValuesTaskText;

	public DataSet m_projectHierarchyData;

	public DataSet m_projectHierarchyDeletedData;

	public ReportingProjectData()
	{
	}

	public ReportingProjectData(DBRevision transferRevision)
	{
		m_fullSyncIsNeeded = false;
	}

	public void FreeCustomFieldsDataSets()
	{
		m_customFieldValuesTaskFlag = null;
		m_customFieldValuesTaskDuration = null;
		m_customFieldValuesTaskDate = null;
		m_customFieldValuesTaskCode = null;
		m_customFieldValuesDeletedTaskCode = null;
		m_customFieldValuesAssignmentText = null;
		m_customFieldValuesAssignmentNumber = null;
		m_customFieldValuesAssignmentFlag = null;
		m_customFieldValuesAssignmentDuration = null;
		m_customFieldValuesAssignmentDate = null;
		m_customFieldValuesAssignmentCode = null;
		m_customFieldValuesDeletedAssignmentCode = null;
		m_customFieldValuesProjectText = null;
		m_customFieldValuesProjectFlag = null;
		m_customFieldValuesProjectDuration = null;
		m_customFieldValuesProjectDate = null;
		m_customFieldValuesProjectCode = null;
		m_customFieldValuesDeletedProjectCode = null;
		m_customFieldValuesProjectNumber = null;
		m_customFieldValuesTaskNumber = null;
		m_customFieldValuesTaskText = null;
	}
}
