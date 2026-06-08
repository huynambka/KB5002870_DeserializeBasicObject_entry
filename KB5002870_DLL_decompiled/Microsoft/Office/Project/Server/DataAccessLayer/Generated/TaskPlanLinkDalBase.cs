using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class TaskPlanLinkDalBase : DAL.SubDal
{
	public class TaskPlanLinkInfoUdtRecord
	{
		internal Guid PROJ_UID;

		internal Guid TASK_UID;

		internal Guid GROUP_UID;

		internal string PLAN_UID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TaskPlanLinkInfoUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("GROUP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PLAN_UID", SqlDbType.NVarChar, 255L));
			foreach (TaskPlanLinkInfoUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.PROJ_UID, udtRecord.TASK_UID, udtRecord.GROUP_UID, udtRecord.PLAN_UID);
				yield return sqlRecord;
			}
		}
	}

	public sealed class CreateTaskPlanLinks_BatchResult : BatchResultForQuery<DataSet>
	{
		public bool Status => GetOutParameterValue<bool>("@status");
	}

	internal TaskPlanLinkDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet CreateTaskPlanLinks(IEnumerable<TaskPlanLinkInfoUdtRecord> taskPlanLinkInfo, out bool status)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@task_plan_link_info", TaskPlanLinkInfoUdtRecord.ToSqlDataRecords(taskPlanLinkInfo), "TaskPlanLinkInfo");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@status", SqlDbType.Bit, ParameterDirection.Output);
		FillTypedDataSet(dataSet, new string[0], "MSP_TASK_PLAN_LINKS_CreateTaskPlanLinks", sqlParameter, sqlParameter2);
		status = (bool)sqlParameter2.Value;
		return dataSet;
	}

	public CreateTaskPlanLinks_BatchResult CreateTaskPlanLinks(ISqlBatchRequest batch, IEnumerable<TaskPlanLinkInfoUdtRecord> taskPlanLinkInfo, Action<CreateTaskPlanLinks_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@task_plan_link_info", TaskPlanLinkInfoUdtRecord.ToSqlDataRecords(taskPlanLinkInfo), "TaskPlanLinkInfo");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@status", SqlDbType.Bit, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_TASK_PLAN_LINKS_CreateTaskPlanLinks", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet DeleteTaskPlanLinks(ISet<Guid> taskUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@task_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(taskUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_TASK_PLAN_LINKS_DeleteTaskPlanLinks", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> DeleteTaskPlanLinks(ISqlBatchRequest batch, ISet<Guid> taskUidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@task_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(taskUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_TASK_PLAN_LINKS_DeleteTaskPlanLinks", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public TaskPlanLinksDataSet ReadTaskPlanLinksByProjectUids(ISet<Guid> projUidList)
	{
		TaskPlanLinksDataSet taskPlanLinksDataSet = new TaskPlanLinksDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(projUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		taskPlanLinksDataSet.EnforceConstraints = false;
		FillTypedDataSet(taskPlanLinksDataSet, new string[1] { "TaskPlanLinks" }, "MSP_TASK_PLAN_LINKS_ReadTaskPlanLinksByProjectUids", sqlParameter);
		return taskPlanLinksDataSet;
	}

	public BatchResultForQuery<TaskPlanLinksDataSet> ReadTaskPlanLinksByProjectUids(ISqlBatchRequest batch, ISet<Guid> projUidList, Action<BatchResultForQuery<TaskPlanLinksDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(projUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "TaskPlanLinks" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_TASK_PLAN_LINKS_ReadTaskPlanLinksByProjectUids", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<TaskPlanLinksDataSet>, TaskPlanLinksDataSet>(command, tableNames, callback);
	}

	public TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUids(ISet<Guid> taskUidList)
	{
		TaskPlanLinksDataSet taskPlanLinksDataSet = new TaskPlanLinksDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@task_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(taskUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		taskPlanLinksDataSet.EnforceConstraints = false;
		FillTypedDataSet(taskPlanLinksDataSet, new string[1] { "TaskPlanLinks" }, "MSP_TASK_PLAN_LINKS_ReadTaskPlanLinksByTaskUids", sqlParameter);
		return taskPlanLinksDataSet;
	}

	public BatchResultForQuery<TaskPlanLinksDataSet> ReadTaskPlanLinksByTaskUids(ISqlBatchRequest batch, ISet<Guid> taskUidList, Action<BatchResultForQuery<TaskPlanLinksDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@task_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(taskUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "TaskPlanLinks" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_TASK_PLAN_LINKS_ReadTaskPlanLinksByTaskUids", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<TaskPlanLinksDataSet>, TaskPlanLinksDataSet>(command, tableNames, callback);
	}
}
