using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class TaskDalBase : DAL.SubDal
{
	[Serializable]
	private class GetUpdatedTaskStatusManagerDataPostRevisionReportingTaskCoreDataSet : ReportingTaskCoreDataSet, ISerializable
	{
		public GetUpdatedTaskStatusManagerDataPostRevisionReportingTaskCoreDataSet()
		{
			DataColumnCollection columns = base.TaskData.Columns;
			columns.Remove("TaskName");
			columns.Remove("TaskParentUID");
			columns.Remove("TaskOutlineLevel");
			columns.Remove("TaskIsProjectSummary");
			columns.Remove("TaskIsOverallocated");
			columns.Remove("TaskIsMilestone");
			columns.Remove("TaskIsCritical");
			columns.Remove("TaskIsSummary");
			columns.Remove("TaskFixedCost");
			columns.Remove("TaskActualFixedCost");
			columns.Remove("TaskCost");
			columns.Remove("TaskOvertimeCost");
			columns.Remove("TaskActualCost");
			columns.Remove("TaskActualOvertimeCost");
			columns.Remove("TaskWork");
			columns.Remove("TaskOvertimeWork");
			columns.Remove("TaskActualWork");
			columns.Remove("TaskActualOvertimeWork");
			columns.Remove("TaskDurationVariance");
			columns.Remove("TaskStartVariance");
			columns.Remove("TaskFinishVariance");
			columns.Remove("TaskTotalSlack");
			columns.Remove("TaskFreeSlack");
			columns.Remove("TaskDuration");
			columns.Remove("TaskDurationString");
			columns.Remove("TaskActualDuration");
			columns.Remove("TaskStartDate");
			columns.Remove("TaskStartDateString");
			columns.Remove("TaskFinishDate");
			columns.Remove("TaskFinishDateString");
			columns.Remove("TaskDeliverableStartDate");
			columns.Remove("TaskDeliverableFinishDate");
			columns.Remove("TaskActualStartDate");
			columns.Remove("TaskActualFinishDate");
			columns.Remove("TaskPercentCompleted");
			columns.Remove("TaskPercentWorkCompleted");
			columns.Remove("TaskPhysicalPercentCompleted");
			columns.Remove("TaskACWP");
			columns.Remove("TaskBCWP");
			columns.Remove("TaskBCWS");
			columns.Remove("TaskLevelingDelay");
			columns.Remove("TaskPriority");
			columns.Remove("TaskSPI");
			columns.Remove("TaskTCPI");
			columns.Remove("TaskVAC");
			columns.Remove("TaskDeadline");
			columns.Remove("TaskDurationIsEstimated");
			columns.Remove("TaskEAC");
			columns.Remove("TaskIsEffortDriven");
			columns.Remove("TaskIsExternal");
			columns.Remove("TaskIsRecurring");
			columns.Remove("TaskCostVariance");
			columns.Remove("TaskCV");
			columns.Remove("TaskCPI");
			columns.Remove("TaskEarlyFinish");
			columns.Remove("TaskEarlyStart");
			columns.Remove("TaskLateFinish");
			columns.Remove("TaskLateStart");
			columns.Remove("TaskSV");
			columns.Remove("TaskWorkVariance");
			columns.Remove("TaskIgnoresResourceCalendar");
			columns.Remove("TaskClientUniqueId");
			columns.Remove("TaskIsMarked");
			columns.Remove("TaskIsActive");
			columns.Remove("TaskIsManuallyScheduled");
			columns.Remove("TaskCreatedRevisionCounter");
			columns.Remove("TaskModifiedRevisionCounter");
			columns.Remove("TaskCreatedDate");
			columns.Remove("TaskModifiedDate");
			columns.Remove("TaskHyperLinkFriendlyName");
			columns.Remove("TaskHyperLinkAddress");
			columns.Remove("TaskHyperLinkSubAddress");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingTaskCoreDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal TaskDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public ReportingBaselineTaskUidListDataSet GetTaskBaselineBudgetRows(Guid projectUid)
	{
		ReportingBaselineTaskUidListDataSet reportingBaselineTaskUidListDataSet = new ReportingBaselineTaskUidListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingBaselineTaskUidListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingBaselineTaskUidListDataSet, new string[1] { "TaskBaselineDataset" }, "MSP_GetTaskBaselineBudgetRows", sqlParameter);
		return reportingBaselineTaskUidListDataSet;
	}

	public ReportingTaskBaselineDataSet GetTaskBaselineNonTimephasedData2(Guid projectUid)
	{
		ReportingTaskBaselineDataSet reportingTaskBaselineDataSet = new ReportingTaskBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTaskBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskBaselineDataSet, new string[1] { "TaskBaselineData" }, "MSP_GetTaskBaselineNonTimephasedData2", sqlParameter);
		return reportingTaskBaselineDataSet;
	}

	public IProjectServerDataReader GetTaskCustomFieldValues(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_GetTaskCustomFieldValues", sqlParameter);
	}

	public ReportingTaskDataSet GetTaskNonTimephasedData(Guid projectUid)
	{
		ReportingTaskDataSet reportingTaskDataSet = new ReportingTaskDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTaskDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskDataSet, new string[1] { "TaskData" }, "MSP_GetTaskNonTimephasedData", sqlParameter);
		return reportingTaskDataSet;
	}

	public ReportingTaskDataSet GetTaskNonTimephasedDataWithoutResPlanWork(Guid projectUid)
	{
		ReportingTaskDataSet reportingTaskDataSet = new ReportingTaskDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTaskDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskDataSet, new string[1] { "TaskData" }, "MSP_GetTaskNonTimephasedDataWithoutResPlanWork", sqlParameter);
		return reportingTaskDataSet;
	}

	public ReportingTaskBudgetBaselineDataSet GetChangedTaskBudgetBaselineDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskBudgetBaselineDataSet reportingTaskBudgetBaselineDataSet = new ReportingTaskBudgetBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskBudgetBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskBudgetBaselineDataSet, new string[1] { "TaskBaselineData" }, "MSP_REPORTING_GET_CHANGED_TASK_BUDGET_BASELINE_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingTaskBudgetBaselineDataSet;
	}

	public ReportingBaselineDeletedDataSet GetDeletedTaskBaselineDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingBaselineDeletedDataSet reportingBaselineDeletedDataSet = new ReportingBaselineDeletedDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingBaselineDeletedDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingBaselineDeletedDataSet, new string[1] { "DeletedBaselineDataset" }, "MSP_REPORTING_GET_DELETED_TASK_BASELINE_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingBaselineDeletedDataSet;
	}

	public ReportingTaskCoreBaselineDataSet GetInsertedTaskBaselineDataPostRevision2(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskCoreBaselineDataSet reportingTaskCoreBaselineDataSet = new ReportingTaskCoreBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskCoreBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskCoreBaselineDataSet, new string[1] { "TaskBaselineData" }, "MSP_REPORTING_GET_INSERTED_TASK_BASELINE_DATA_POST_REVISION_COUNTER2", sqlParameter, sqlParameter2);
		return reportingTaskCoreBaselineDataSet;
	}

	public ReportingTaskCoreDataSet GetInsertedTaskDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskCoreDataSet reportingTaskCoreDataSet = new ReportingTaskCoreDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskCoreDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskCoreDataSet, new string[1] { "TaskData" }, "MSP_REPORTING_GET_INSERTED_TASK_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingTaskCoreDataSet;
	}

	public ReportingCustomFieldCodeDataSet GetTaskCF_CODEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldCodeDataSet reportingCustomFieldCodeDataSet = new ReportingCustomFieldCodeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldCodeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldCodeDataSet, new string[1] { "CustomFieldCodeData" }, "MSP_REPORTING_GET_TASK_CF_CODE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldCodeDataSet;
	}

	public ReportingCustomFieldDateTimeDataSet GetTaskCF_DATEValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDateTimeDataSet reportingCustomFieldDateTimeDataSet = new ReportingCustomFieldDateTimeDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDateTimeDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDateTimeDataSet, new string[1] { "CustomFieldDateTimeData" }, "MSP_REPORTING_GET_TASK_CF_DATE_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDateTimeDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetTaskCF_DURATIONValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_TASK_CF_DURATION_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldBooleanDataSet GetTaskCF_FLAGValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldBooleanDataSet reportingCustomFieldBooleanDataSet = new ReportingCustomFieldBooleanDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldBooleanDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldBooleanDataSet, new string[1] { "CustomFieldBooleanData" }, "MSP_REPORTING_GET_TASK_CF_FLAG_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldBooleanDataSet;
	}

	public ReportingCustomFieldDecimalDataSet GetTaskCF_NUMBERValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldDecimalDataSet reportingCustomFieldDecimalDataSet = new ReportingCustomFieldDecimalDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldDecimalDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldDecimalDataSet, new string[1] { "CustomFieldDecimalData" }, "MSP_REPORTING_GET_TASK_CF_NUMBER_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldDecimalDataSet;
	}

	public ReportingCustomFieldStringDataSet GetTaskCF_TEXTValues(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldStringDataSet reportingCustomFieldStringDataSet = new ReportingCustomFieldStringDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldStringDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldStringDataSet, new string[1] { "CustomFieldStringData" }, "MSP_REPORTING_GET_TASK_CF_TEXT_VALUES_CHANGED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldStringDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(NewReportingSprocToReadNullCustomFieldValuesAsDeletedDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public ReportingCustomFieldValueDeleteDataSet GetTaskCF_ValueDeleted_Obsolete(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldValueDeleteDataSet reportingCustomFieldValueDeleteDataSet = new ReportingCustomFieldValueDeleteDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldValueDeleteDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldValueDeleteDataSet, new string[1] { "CustomFieldDeletedData" }, "MSP_REPORTING_GET_TASK_CF_VALUES_DELETED_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingCustomFieldValueDeleteDataSet;
	}

	public ReportingCustomFieldValueDeleteDataSet GetTaskCF_ValueDeleted(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingCustomFieldValueDeleteDataSet reportingCustomFieldValueDeleteDataSet = new ReportingCustomFieldValueDeleteDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingCustomFieldValueDeleteDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldValueDeleteDataSet, new string[1] { "CustomFieldDeletedData" }, "MSP_REPORTING_GET_TASK_CF_VALUES_DELETED_POST_REVISION_COUNTER2", sqlParameter, sqlParameter2);
		return reportingCustomFieldValueDeleteDataSet;
	}

	public ReportingTaskListDataSet GetTaskUIDListForTPDataChangesPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskListDataSet reportingTaskListDataSet = new ReportingTaskListDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskListDataSet, new string[1] { "TaskUidList" }, "MSP_REPORTING_GET_TASK_UID_LIST_FOR_TIMEPHASED_DATACHANGES", sqlParameter, sqlParameter2);
		return reportingTaskListDataSet;
	}

	public ReportingTaskCoreBaselineDataSet GetUpdatedTaskBaselineDataPostRevision2(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskCoreBaselineDataSet reportingTaskCoreBaselineDataSet = new ReportingTaskCoreBaselineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskCoreBaselineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskCoreBaselineDataSet, new string[1] { "TaskBaselineData" }, "MSP_REPORTING_GET_UPDATED_TASK_BASELINE_DATA_POST_REVISION_COUNTER2", sqlParameter, sqlParameter2);
		return reportingTaskCoreBaselineDataSet;
	}

	public ReportingTaskBudgetDataSet GetChangedTaskBudgetDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskBudgetDataSet reportingTaskBudgetDataSet = new ReportingTaskBudgetDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskBudgetDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskBudgetDataSet, new string[1] { "TaskData" }, "MSP_REPORTING_GET_UPDATED_TASK_BUDGET_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingTaskBudgetDataSet;
	}

	public ReportingTaskCoreDataSet GetUpdatedTaskDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskCoreDataSet reportingTaskCoreDataSet = new ReportingTaskCoreDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskCoreDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskCoreDataSet, new string[1] { "TaskData" }, "MSP_REPORTING_GET_UPDATED_TASK_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingTaskCoreDataSet;
	}

	public ReportingTaskCoreDataSet GetUpdatedTaskStatusManagerDataPostRevision(Guid projectUid, int lastKnownRevisionCounter)
	{
		ReportingTaskCoreDataSet reportingTaskCoreDataSet = new GetUpdatedTaskStatusManagerDataPostRevisionReportingTaskCoreDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", lastKnownRevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		reportingTaskCoreDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTaskCoreDataSet, new string[1] { "TaskData" }, "MSP_REPORTING_GET_UPDATED_TASK_STATUS_MANAGER_DATA_POST_REVISION_COUNTER", sqlParameter, sqlParameter2);
		return reportingTaskCoreDataSet;
	}

	public SummaryTaskPathDataSet GetSummaryTaskPath(Guid p0)
	{
		SummaryTaskPathDataSet summaryTaskPathDataSet = new SummaryTaskPathDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		summaryTaskPathDataSet.EnforceConstraints = false;
		FillTypedDataSet(summaryTaskPathDataSet, new string[1] { "SummaryTaskPath" }, "MSP_WEB_SP_QRY_GetSummaryTaskPath", sqlParameter);
		return summaryTaskPathDataSet;
	}

	public BatchResultForQuery<SummaryTaskPathDataSet> GetSummaryTaskPath(ISqlBatchRequest batch, Guid p0, Action<BatchResultForQuery<SummaryTaskPathDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p0", p0, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[1] { "SummaryTaskPath" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_GetSummaryTaskPath", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<SummaryTaskPathDataSet>, SummaryTaskPathDataSet>(command, tableNames, callback);
	}

	public void UpdateTask(DataTable table)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@added", TaskDataTableRecords(table, DataRowState.Added), "TVP_Task_Data");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updated", TaskDataTableRecords(table, DataRowState.Modified), "TVP_Task_Data");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@deleted", TaskKeyTableRecords(table, DataRowState.Deleted), "TVP_Task_Keys");
		ExecuteStoredProcedureNoResult("MSP_UpdateTable_Task", sqlParameter, sqlParameter2, sqlParameter3);
	}

	private IEnumerable<SqlDataRecord> TaskDataTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_PUBLISHED_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_PARENT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_ACWP", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_BCWP", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_BCWS", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_DUR_VAR", SqlDbType.Int), new SqlMetaData("TASK_FINISH_VAR", SqlDbType.Int), new SqlMetaData("TASK_OUTLINE_NUM", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_START_VAR", SqlDbType.Int), new SqlMetaData("TASK_IS_OVERALLOCATED", SqlDbType.Bit), new SqlMetaData("TASK_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_VAC", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_REG_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_TOTAL_SLACK", SqlDbType.Int), new SqlMetaData("TASK_ID", SqlDbType.Int), new SqlMetaData("TASK_HAS_LINKED_FIELDS", SqlDbType.Bit), new SqlMetaData("TASK_IS_MILESTONE", SqlDbType.Bit), new SqlMetaData("TASK_IS_CRITICAL", SqlDbType.Bit), new SqlMetaData("TASK_IS_SUMMARY", SqlDbType.Bit), new SqlMetaData("TASK_IS_SUBPROJ", SqlDbType.Bit), new SqlMetaData("TASK_IS_MARKED", SqlDbType.Bit), new SqlMetaData("TASK_IGNORES_RES_CAL", SqlDbType.Bit), new SqlMetaData("TASK_IS_ROLLED_UP", SqlDbType.Bit), new SqlMetaData("TASK_IS_FROM_FINISH_SUBPROJ", SqlDbType.Bit), new SqlMetaData("TASK_BAR_IS_HIDDEN", SqlDbType.Bit), new SqlMetaData("TASK_IS_RECURRING", SqlDbType.Bit), new SqlMetaData("TASK_IS_RECURRING_SUMMARY", SqlDbType.Bit), new SqlMetaData("TASK_IS_EXTERNAL", SqlDbType.Bit), new SqlMetaData("TASK_IS_EFFORT_DRIVEN", SqlDbType.Bit), new SqlMetaData("TASK_IS_COLLAPSED", SqlDbType.Bit), new SqlMetaData("TASK_HAS_NOTES", SqlDbType.Bit), new SqlMetaData("TASK_IS_READONLY_SUBPROJ", SqlDbType.Bit), new SqlMetaData("TASK_LEVELING_CAN_SPLIT", SqlDbType.Bit), new SqlMetaData("TASK_LEVELING_ADJUSTS_ASSN", SqlDbType.Bit), new SqlMetaData("TASK_DUR_IS_EST", SqlDbType.Bit), new SqlMetaData("TASK_EARLY_FINISH", SqlDbType.DateTime), new SqlMetaData("TASK_LATE_START", SqlDbType.DateTime), new SqlMetaData("TASK_STOP_DATE", SqlDbType.DateTime), new SqlMetaData("TASK_RESUME_DATE", SqlDbType.DateTime), new SqlMetaData("TASK_COMPLETE_THROUGH", SqlDbType.DateTime), new SqlMetaData("TASK_FREE_SLACK", SqlDbType.Int), new SqlMetaData("TASK_OUTLINE_LEVEL", SqlDbType.SmallInt), new SqlMetaData("TASK_SCHED_DUR", SqlDbType.Int), new SqlMetaData("TASK_SCHED_DUR_FMT", SqlDbType.SmallInt), new SqlMetaData("TASK_ACT_DUR", SqlDbType.Int), new SqlMetaData("TASK_REM_DUR", SqlDbType.Int), new SqlMetaData("TASK_CONSTRAINT_TYPE", SqlDbType.SmallInt), new SqlMetaData("TASK_LEVELING_DELAY", SqlDbType.Int), new SqlMetaData("TASK_LEVELING_DELAY_FMT", SqlDbType.SmallInt), new SqlMetaData("TASK_SCHED_START", SqlDbType.DateTime), new SqlMetaData("TASK_SCHED_FINISH", SqlDbType.DateTime), new SqlMetaData("TASK_ACT_START", SqlDbType.DateTime), new SqlMetaData("TASK_ACT_FINISH", SqlDbType.DateTime), new SqlMetaData("TASK_CONSTRAINT_DATE", SqlDbType.DateTime), new SqlMetaData("TASK_PRIORITY", SqlDbType.SmallInt), new SqlMetaData("TASK_PCT_COMP", SqlDbType.SmallInt), new SqlMetaData("TASK_PCT_WORK_COMP", SqlDbType.SmallInt), new SqlMetaData("TASK_TYPE", SqlDbType.SmallInt), new SqlMetaData("TASK_FIXED_COST_ACCRUAL", SqlDbType.SmallInt), new SqlMetaData("TASK_PRELEVELED_START", SqlDbType.DateTime), new SqlMetaData("TASK_PRELEVELED_FINISH", SqlDbType.DateTime), new SqlMetaData("TASK_EARLY_START", SqlDbType.DateTime), new SqlMetaData("TASK_LATE_FINISH", SqlDbType.DateTime), new SqlMetaData("TASK_CAL_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_DEADLINE", SqlDbType.DateTime), new SqlMetaData("TASK_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_ACT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_REM_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_FIXED_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_ACT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_REM_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_ACT_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_REM_OVT_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_ACT_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_REM_OVT_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_WBS", SqlDbType.NVarChar, -1L), new SqlMetaData("TASK_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_WBS_RIGHTMOST_LEVEL", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_RTF_NOTES", SqlDbType.VarBinary, -1L), new SqlMetaData("TASK_PHY_PCT_COMP", SqlDbType.SmallInt), new SqlMetaData("TASK_EAC", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_EVMETHOD", SqlDbType.SmallInt), new SqlMetaData("TASK_CONTOUR_DATA", SqlDbType.VarBinary, -1L), new SqlMetaData("TASK_BINARY_DATA", SqlDbType.VarBinary, -1L), new SqlMetaData("TASK_TD_MOD_DATE", SqlDbType.DateTime), new SqlMetaData("TASK_TD_MOD_COUNTER", SqlDbType.Int), new SqlMetaData("TASK_START_OFFSET", SqlDbType.Int), new SqlMetaData("RESERVED_DATA", SqlDbType.Char, 1L), new SqlMetaData("TASK_OPTINDX", SqlDbType.Decimal, 25, 10), new SqlMetaData("TASK_SUMMARY_PROGRESS_DATE", SqlDbType.DateTime), new SqlMetaData("TASK_IS_NULL", SqlDbType.Bit), new SqlMetaData("TASK_DELETED_IN_PROJ", SqlDbType.Bit), new SqlMetaData("TASK_COST_IS_VALID", SqlDbType.Bit), new SqlMetaData("DELETED_FLAG", SqlDbType.Bit), new SqlMetaData("TASK_IS_ROLLUP_ASSN", SqlDbType.Bit), new SqlMetaData("TASK_LOCKDOWN_BY_MANAGER", SqlDbType.Bit), new SqlMetaData("TASK_EXT_TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_EXT_PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_CONTACT", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_CPI", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_CV", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_HYPERLINK_FRIENDLY_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_HYPERLINK_ADDRESS", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_HYPERLINK_SUB_ADDRESS", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_NOTES", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_SPI", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_SV", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_TCPI", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_WORK_VAR", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_COST_VAR", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_FINISH_SLACK", SqlDbType.Int), new SqlMetaData("TASK_BUDGET_WORK", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_BUDGET_COST", SqlDbType.Decimal, 25, 6), new SqlMetaData("TASK_WINPROJ_UNIQUE_ID", SqlDbType.Int), new SqlMetaData("TASK_START_SLACK", SqlDbType.Int), new SqlMetaData("TASK_COMMITMENT_TYPE", SqlDbType.Int), new SqlMetaData("TASK_COMMITMENT_GUID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_COMMITMENT_START", SqlDbType.DateTime), new SqlMetaData("TASK_COMMITMENT_FINISH", SqlDbType.DateTime), new SqlMetaData("TASK_IS_ACTIVE", SqlDbType.Bit), new SqlMetaData("TASK_IS_DISPSUMMARY", SqlDbType.Bit), new SqlMetaData("TASK_IS_MANUAL", SqlDbType.Bit), new SqlMetaData("TASK_DUR", SqlDbType.Int), new SqlMetaData("TASK_DUR_FMT", SqlDbType.SmallInt), new SqlMetaData("TASK_START_DATE", SqlDbType.DateTime), new SqlMetaData("TASK_FINISH_DATE", SqlDbType.DateTime), new SqlMetaData("TASK_DUR_TXT", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_FINISH_TXT", SqlDbType.NVarChar, 255L), new SqlMetaData("TASK_START_TXT", SqlDbType.NVarChar, 255L), new SqlMetaData("CREATED_DATE", SqlDbType.DateTime), new SqlMetaData("MOD_DATE", SqlDbType.DateTime), new SqlMetaData("CREATED_REV_COUNTER", SqlDbType.Int), new SqlMetaData("MOD_REV_COUNTER", SqlDbType.Int), new SqlMetaData("WSS_LISTITEM_UID", SqlDbType.UniqueIdentifier));
	}

	private IEnumerable<SqlDataRecord> TaskKeyTableRecords(DataTable table, DataRowState rowState)
	{
		return DataTableToSqlDataRecords(table, rowState, new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier));
	}
}
