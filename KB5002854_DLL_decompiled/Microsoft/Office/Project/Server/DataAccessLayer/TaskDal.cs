using System;
using System.Data;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class TaskDal : TaskDalBase
{
	internal enum TaskFieldEnum
	{
		AllFields
	}

	internal TaskDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public virtual ReportingTaskDeletedDataSet GetDeletedTasksPostRevisionTyped(Guid? ProjectUID, int LastKnownRevisionCounter)
	{
		ReportingTaskDeletedDataSet reportingTaskDeletedDataSet = null;
		reportingTaskDeletedDataSet = new ReportingTaskDeletedDataSet();
		FillTypedDataSet(reportingTaskDeletedDataSet, new string[1] { "DeletedTaskData" }, "MSP_REPORTING_GET_DELETED_TASKS_POST_REVISION_COUNTER", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", ProjectUID.HasValue ? ((object)ProjectUID.Value) : DBNull.Value, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@LastKnownRevisionCounter", LastKnownRevisionCounter, DbType.Int32, ParameterDirection.Input));
		return reportingTaskDeletedDataSet;
	}

	public ReportingTaskDataSet GetTimesheetProjectTaskDataTyped()
	{
		ReportingTaskDataSet reportingTaskDataSet = null;
		reportingTaskDataSet = new ReportingTaskDataSet();
		FillTypedDataSet(reportingTaskDataSet, new string[1] { "taskData" }, "MSP_ReportingGetTimesheetProjectTaskData");
		return reportingTaskDataSet;
	}
}
