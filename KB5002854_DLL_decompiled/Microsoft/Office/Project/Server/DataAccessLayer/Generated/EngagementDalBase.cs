using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class EngagementDalBase : DAL.SubDal
{
	public class Engagements2UdtRecord
	{
		internal Guid EGMT_UID;

		internal string EGMT_NAME;

		internal Guid PROJ_UID;

		internal Guid RES_UID;

		internal Guid LAST_MODIFIED_BY_RES_UID;

		internal byte STATUS;

		internal bool EGMT_PROPOSED_CUSTOM_CONTOUR;

		internal bool EGMT_COMMITTED_CUSTOM_CONTOUR;

		internal int DRAFT_REV_COUNTER;

		internal int PROPOSED_REV_COUNTER;

		internal int COMMITTED_REV_COUNTER;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<Engagements2UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("EGMT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("EGMT_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("LAST_MODIFIED_BY_RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("STATUS", SqlDbType.TinyInt), new SqlMetaData("EGMT_PROPOSED_CUSTOM_CONTOUR", SqlDbType.Bit), new SqlMetaData("EGMT_COMMITTED_CUSTOM_CONTOUR", SqlDbType.Bit), new SqlMetaData("DRAFT_REV_COUNTER", SqlDbType.Int), new SqlMetaData("PROPOSED_REV_COUNTER", SqlDbType.Int), new SqlMetaData("COMMITTED_REV_COUNTER", SqlDbType.Int));
			foreach (Engagements2UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.EGMT_UID, udtRecord.EGMT_NAME, udtRecord.PROJ_UID, udtRecord.RES_UID, udtRecord.LAST_MODIFIED_BY_RES_UID, udtRecord.STATUS, udtRecord.EGMT_PROPOSED_CUSTOM_CONTOUR, udtRecord.EGMT_COMMITTED_CUSTOM_CONTOUR, udtRecord.DRAFT_REV_COUNTER, udtRecord.PROPOSED_REV_COUNTER, udtRecord.COMMITTED_REV_COUNTER);
				yield return sqlRecord;
			}
		}
	}

	public class Engagements3UdtRecord
	{
		internal Guid EGMT_UID;

		internal string EGMT_NAME;

		internal Guid PROJ_UID;

		internal Guid RES_UID;

		internal Guid LAST_MODIFIED_BY_RES_UID;

		internal byte STATUS;

		internal bool EGMT_DRAFT_CUSTOM_CONTOUR;

		internal bool EGMT_PROPOSED_CUSTOM_CONTOUR;

		internal bool EGMT_COMMITTED_CUSTOM_CONTOUR;

		internal int DRAFT_REV_COUNTER;

		internal int PROPOSED_REV_COUNTER;

		internal int COMMITTED_REV_COUNTER;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<Engagements3UdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("EGMT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("EGMT_NAME", SqlDbType.NVarChar, 255L), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("LAST_MODIFIED_BY_RES_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("STATUS", SqlDbType.TinyInt), new SqlMetaData("EGMT_DRAFT_CUSTOM_CONTOUR", SqlDbType.Bit), new SqlMetaData("EGMT_PROPOSED_CUSTOM_CONTOUR", SqlDbType.Bit), new SqlMetaData("EGMT_COMMITTED_CUSTOM_CONTOUR", SqlDbType.Bit), new SqlMetaData("DRAFT_REV_COUNTER", SqlDbType.Int), new SqlMetaData("PROPOSED_REV_COUNTER", SqlDbType.Int), new SqlMetaData("COMMITTED_REV_COUNTER", SqlDbType.Int));
			foreach (Engagements3UdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.EGMT_UID, udtRecord.EGMT_NAME, udtRecord.PROJ_UID, udtRecord.RES_UID, udtRecord.LAST_MODIFIED_BY_RES_UID, udtRecord.STATUS, udtRecord.EGMT_DRAFT_CUSTOM_CONTOUR, udtRecord.EGMT_PROPOSED_CUSTOM_CONTOUR, udtRecord.EGMT_COMMITTED_CUSTOM_CONTOUR, udtRecord.DRAFT_REV_COUNTER, udtRecord.PROPOSED_REV_COUNTER, udtRecord.COMMITTED_REV_COUNTER);
				yield return sqlRecord;
			}
		}
	}

	public class EngagementSegmentsUdtRecord
	{
		internal Guid EGMT_UID;

		internal byte SEGMENT_TYPE;

		internal DateTime SEGMENT_START_DATE;

		internal DateTime SEGMENT_FINISH_DATE;

		internal decimal SEGMENT_MAX_UNITS;

		internal decimal SEGMENT_WORK;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<EngagementSegmentsUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("EGMT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("SEGMENT_TYPE", SqlDbType.TinyInt), new SqlMetaData("SEGMENT_START_DATE", SqlDbType.DateTime), new SqlMetaData("SEGMENT_FINISH_DATE", SqlDbType.DateTime), new SqlMetaData("SEGMENT_MAX_UNITS", SqlDbType.Decimal, 25, 6), new SqlMetaData("SEGMENT_WORK", SqlDbType.Decimal, 25, 6));
			foreach (EngagementSegmentsUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.EGMT_UID, udtRecord.SEGMENT_TYPE, udtRecord.SEGMENT_START_DATE, udtRecord.SEGMENT_FINISH_DATE, udtRecord.SEGMENT_MAX_UNITS, udtRecord.SEGMENT_WORK);
				yield return sqlRecord;
			}
		}
	}

	public class EngagementCommentsUdtRecord
	{
		internal Guid COMMENT_UID;

		internal Guid EGMT_UID;

		internal string COMMENT_MESSAGE;

		internal Guid COMMENT_AUTHOR_RES_UID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<EngagementCommentsUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("COMMENT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("EGMT_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("COMMENT_MESSAGE", SqlDbType.NVarChar, -1L), new SqlMetaData("COMMENT_AUTHOR_RES_UID", SqlDbType.UniqueIdentifier));
			foreach (EngagementCommentsUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.COMMENT_UID, udtRecord.EGMT_UID, udtRecord.COMMENT_MESSAGE, udtRecord.COMMENT_AUTHOR_RES_UID);
				yield return sqlRecord;
			}
		}
	}

	public class EngagementManagersUdtRecord
	{
		internal Guid RES_MANAGER_UID;

		internal Guid TEAM_MEMBER_UID;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<EngagementManagersUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("RES_MANAGER_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TEAM_MEMBER_UID", SqlDbType.UniqueIdentifier));
			foreach (EngagementManagersUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.RES_MANAGER_UID, udtRecord.TEAM_MEMBER_UID);
				yield return sqlRecord;
			}
		}
	}

	[Serializable]
	private class ReadEngagementsForResourcesEngagementDataSet : EngagementDataSet, ISerializable
	{
		public ReadEngagementsForResourcesEngagementDataSet()
		{
			DataColumnCollection columns = base.Engagements.Columns;
			columns.Remove("DRAFT_START_DATE");
			columns.Remove("DRAFT_FINISH_DATE");
			columns.Remove("DRAFT_MAX_UNITS");
			columns.Remove("DRAFT_WORK");
			columns.Remove("EGMT_DRAFT_CUSTOM_CONTOUR");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(EngagementDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadEngagementsMetaDataForResourcesEngagementDataSet : EngagementDataSet, ISerializable
	{
		public ReadEngagementsMetaDataForResourcesEngagementDataSet()
		{
			DataColumnCollection columns = base.Engagements.Columns;
			columns.Remove("DRAFT_START_DATE");
			columns.Remove("DRAFT_FINISH_DATE");
			columns.Remove("DRAFT_MAX_UNITS");
			columns.Remove("DRAFT_WORK");
			columns.Remove("EGMT_DRAFT_CUSTOM_CONTOUR");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(EngagementDataSet));
			base.GetObjectData(info, context);
		}
	}

	public sealed class UpdateProjectUtilizationSetting_BatchResult : BatchResultForNonQuery
	{
		public int Result => GetOutParameterValue<int>("@result");
	}

	internal EngagementDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	protected DataSet GetProjectDataForResPlanMigrationForProject(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ADMIN_GetProjectDataForResPlanMigrationForProject", sqlParameter);
		return dataSet;
	}

	public DataSet AddEngagementComments(IEnumerable<EngagementCommentsUdtRecord> insertedComments)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@inserted_comments", EngagementCommentsUdtRecord.ToSqlDataRecords(insertedComments), "EngagementComments");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_AddEngagementComments2", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> AddEngagementComments(ISqlBatchRequest batch, IEnumerable<EngagementCommentsUdtRecord> insertedComments, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@inserted_comments", EngagementCommentsUdtRecord.ToSqlDataRecords(insertedComments), "EngagementComments");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_AddEngagementComments2", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet AddEngagements(IEnumerable<Engagements3UdtRecord> insertedEngagements, IEnumerable<EngagementSegmentsUdtRecord> insertedSegments, IEnumerable<EngagementCommentsUdtRecord> insertedComments, ISet<Guid> submitEngagementUids, bool isResourcePlanMigration, Guid userResId)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@inserted_engagements", Engagements3UdtRecord.ToSqlDataRecords(insertedEngagements), "Engagements3");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@inserted_segments", EngagementSegmentsUdtRecord.ToSqlDataRecords(insertedSegments), "EngagementSegments");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@inserted_comments", EngagementCommentsUdtRecord.ToSqlDataRecords(insertedComments), "EngagementComments");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@submit_engagement_uids", DAL.SubDal.IEnumerableToSqlDataRecords(submitEngagementUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@isResourcePlanMigration", isResourcePlanMigration, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@userResId", userResId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_AddEngagements4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> AddEngagements(ISqlBatchRequest batch, IEnumerable<Engagements3UdtRecord> insertedEngagements, IEnumerable<EngagementSegmentsUdtRecord> insertedSegments, IEnumerable<EngagementCommentsUdtRecord> insertedComments, ISet<Guid> submitEngagementUids, bool isResourcePlanMigration, Guid userResId, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@inserted_engagements", Engagements3UdtRecord.ToSqlDataRecords(insertedEngagements), "Engagements3");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@inserted_segments", EngagementSegmentsUdtRecord.ToSqlDataRecords(insertedSegments), "EngagementSegments");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@inserted_comments", EngagementCommentsUdtRecord.ToSqlDataRecords(insertedComments), "EngagementComments");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@submit_engagement_uids", DAL.SubDal.IEnumerableToSqlDataRecords(submitEngagementUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@isResourcePlanMigration", isResourcePlanMigration, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@userResId", userResId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_AddEngagements4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet AddSelectedEngagementSubscription(IEnumerable<EngagementManagersUdtRecord> insertedSubscription)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@inserted_subscription", EngagementManagersUdtRecord.ToSqlDataRecords(insertedSubscription), "EngagementManagers");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_AddSelectedEngagementSubscription", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> AddSelectedEngagementSubscription(ISqlBatchRequest batch, IEnumerable<EngagementManagersUdtRecord> insertedSubscription, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@inserted_subscription", EngagementManagersUdtRecord.ToSqlDataRecords(insertedSubscription), "EngagementManagers");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_AddSelectedEngagementSubscription", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected DataSet DeleteAllEngagementSubscription(Guid managerUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@managerUid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_DeleteAllEngagementSubscription", sqlParameter);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> DeleteAllEngagementSubscription(ISqlBatchRequest batch, Guid managerUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@managerUid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_DeleteAllEngagementSubscription", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected DataSet DeleteEngagements(ISet<Guid> engagementUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_DeleteEngagements2", sqlParameter);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> DeleteEngagements(ISqlBatchRequest batch, ISet<Guid> engagementUidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_DeleteEngagements2", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected DataSet DeleteEngagementsForProject(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_DeleteEngagementsForProject2", sqlParameter);
		return dataSet;
	}

	protected DataSet DeleteEngagementsForResources(ISet<Guid> resUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_DeleteEngagementsForResources2", sqlParameter);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> DeleteEngagementsForResources(ISqlBatchRequest batch, ISet<Guid> resUidList, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_DeleteEngagementsForResources2", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected DataSet DeleteSelectedEngagementSubscription(Guid managerUid, ISet<Guid> deletedSubscription)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@managerUid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@deleted_subscription", DAL.SubDal.IEnumerableToSqlDataRecords(deletedSubscription, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_DeleteSelectedEngagementSubscription", sqlParameter, sqlParameter2);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> DeleteSelectedEngagementSubscription(ISqlBatchRequest batch, Guid managerUid, ISet<Guid> deletedSubscription, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@managerUid", managerUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@deleted_subscription", DAL.SubDal.IEnumerableToSqlDataRecords(deletedSubscription, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_DeleteSelectedEngagementSubscription", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetResourcePlanMigrateInfo(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_GetResourcePlanMigrateInfo", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetResourcePlanMigrateInfo(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_GetResourcePlanMigrateInfo", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public int GetResourcePlanMigrationStatusSummary(out int totalResourcePlanCount, out int migratedResourcePlanCount)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@totalResourcePlanCount", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@migratedResourcePlanCount", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@result", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ENGAGEMENT_GetResourcePlanMigrationStatusSummary", sqlParameter, sqlParameter2, sqlParameter3);
		totalResourcePlanCount = (int)sqlParameter.Value;
		migratedResourcePlanCount = (int)sqlParameter2.Value;
		return (int)sqlParameter3.Value;
	}

	protected EngagementDataSet ReadEngagements(ISet<Guid> engagementUidList)
	{
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		engagementDataSet.EnforceConstraints = false;
		FillTypedDataSet(engagementDataSet, new string[3] { "Engagements", "EngagementSegments", "EngagementComments" }, "MSP_ENGAGEMENT_ReadEngagements", sqlParameter);
		return engagementDataSet;
	}

	protected BatchResultForQuery<EngagementDataSet> ReadEngagements(ISqlBatchRequest batch, ISet<Guid> engagementUidList, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[3] { "Engagements", "EngagementSegments", "EngagementComments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReadEngagements", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EngagementDataSet>, EngagementDataSet>(command, tableNames, callback);
	}

	protected EngagementDataSet ReadEngagementsComments(ISet<Guid> engagementUidList)
	{
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		engagementDataSet.EnforceConstraints = false;
		FillTypedDataSet(engagementDataSet, new string[2] { "Engagements", "EngagementComments" }, "MSP_ENGAGEMENT_ReadEngagementsComments", sqlParameter);
		return engagementDataSet;
	}

	protected BatchResultForQuery<EngagementDataSet> ReadEngagementsComments(ISqlBatchRequest batch, ISet<Guid> engagementUidList, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[2] { "Engagements", "EngagementComments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReadEngagementsComments", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EngagementDataSet>, EngagementDataSet>(command, tableNames, callback);
	}

	protected EngagementDataSet ReadEngagementsForProject(Guid projUid)
	{
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		engagementDataSet.EnforceConstraints = false;
		FillTypedDataSet(engagementDataSet, new string[3] { "Engagements", "EngagementSegments", "EngagementComments" }, "MSP_ENGAGEMENT_ReadEngagementsForProject", sqlParameter);
		return engagementDataSet;
	}

	protected BatchResultForQuery<EngagementDataSet> ReadEngagementsForProject(ISqlBatchRequest batch, Guid projUid, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[3] { "Engagements", "EngagementSegments", "EngagementComments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReadEngagementsForProject", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EngagementDataSet>, EngagementDataSet>(command, tableNames, callback);
	}

	protected EngagementDataSet ReadEngagementsForResources(ISet<Guid> resUidList)
	{
		EngagementDataSet engagementDataSet = new ReadEngagementsForResourcesEngagementDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		engagementDataSet.EnforceConstraints = false;
		FillTypedDataSet(engagementDataSet, new string[3] { "Engagements", "EngagementSegments", "EngagementComments" }, "MSP_ENGAGEMENT_ReadEngagementsForResources", sqlParameter);
		return engagementDataSet;
	}

	protected BatchResultForQuery<EngagementDataSet> ReadEngagementsForResources(ISqlBatchRequest batch, ISet<Guid> resUidList, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[3] { "Engagements", "EngagementSegments", "EngagementComments" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReadEngagementsForResources", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EngagementDataSet>, EngagementDataSet>(command, tableNames, callback);
	}

	protected EngagementDataSet ReadEngagementsMetaData(ISet<Guid> engagementUidList)
	{
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		engagementDataSet.EnforceConstraints = false;
		FillTypedDataSet(engagementDataSet, new string[1] { "Engagements" }, "MSP_ENGAGEMENT_ReadEngagementsMetaData", sqlParameter);
		return engagementDataSet;
	}

	protected BatchResultForQuery<EngagementDataSet> ReadEngagementsMetaData(ISqlBatchRequest batch, ISet<Guid> engagementUidList, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagement_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(engagementUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "Engagements" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReadEngagementsMetaData", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EngagementDataSet>, EngagementDataSet>(command, tableNames, callback);
	}

	public EngagementDataSet ReadEngagementsMetaDataForProjects(ISet<Guid> projUids)
	{
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		engagementDataSet.EnforceConstraints = false;
		FillTypedDataSet(engagementDataSet, new string[1] { "Engagements" }, "MSP_ENGAGEMENT_ReadEngagementsMetaDataForProjects", sqlParameter);
		return engagementDataSet;
	}

	public BatchResultForQuery<EngagementDataSet> ReadEngagementsMetaDataForProjects(ISqlBatchRequest batch, ISet<Guid> projUids, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@projUids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "Engagements" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReadEngagementsMetaDataForProjects", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EngagementDataSet>, EngagementDataSet>(command, tableNames, callback);
	}

	protected EngagementDataSet ReadEngagementsMetaDataForResources(ISet<Guid> resUidList)
	{
		EngagementDataSet engagementDataSet = new ReadEngagementsMetaDataForResourcesEngagementDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		engagementDataSet.EnforceConstraints = false;
		FillTypedDataSet(engagementDataSet, new string[1] { "Engagements" }, "MSP_ENGAGEMENT_ReadEngagementsMetaDataForResources", sqlParameter);
		return engagementDataSet;
	}

	protected BatchResultForQuery<EngagementDataSet> ReadEngagementsMetaDataForResources(ISqlBatchRequest batch, ISet<Guid> resUidList, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "Engagements" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReadEngagementsMetaDataForResources", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<EngagementDataSet>, EngagementDataSet>(command, tableNames, callback);
	}

	[DAL.BuildVersionClassReference(typeof(EngagementsRemoveResUidForeignKeyDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	protected DataSet ReplaceEngagementResources_Obsolete(ISet<Guid> resUidList, Guid resUidReplacement)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid_replacement", resUidReplacement, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_ReplaceEngagementResources2", sqlParameter, sqlParameter2);
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(EngagementsRemoveResUidForeignKeyDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	protected BatchResultForQuery<DataSet> ReplaceEngagementResources_Obsolete(ISqlBatchRequest batch, ISet<Guid> resUidList, Guid resUidReplacement, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid_replacement", resUidReplacement, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReplaceEngagementResources2", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected DataSet ReplaceEngagementResources(ISet<Guid> resUidList, Guid resUidReplacement)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid_replacement", resUidReplacement, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_ReplaceEngagementResources3", sqlParameter, sqlParameter2);
		return dataSet;
	}

	protected BatchResultForQuery<DataSet> ReplaceEngagementResources(ISqlBatchRequest batch, ISet<Guid> resUidList, Guid resUidReplacement, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid_replacement", resUidReplacement, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_ReplaceEngagementResources3", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet UpdateEngagements(IEnumerable<Engagements3UdtRecord> updatedEngagements, IEnumerable<EngagementSegmentsUdtRecord> updatedSegments, IEnumerable<EngagementCommentsUdtRecord> insertedComments, ISet<Guid> replaceDraftSegments, ISet<Guid> replaceCommittedSegments, ISet<Guid> submitEngagementUids, Guid userResId)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updated_engagements", Engagements3UdtRecord.ToSqlDataRecords(updatedEngagements), "Engagements3");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updated_segments", EngagementSegmentsUdtRecord.ToSqlDataRecords(updatedSegments), "EngagementSegments");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@inserted_comments", EngagementCommentsUdtRecord.ToSqlDataRecords(insertedComments), "EngagementComments");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@replace_draft_segments", DAL.SubDal.IEnumerableToSqlDataRecords(replaceDraftSegments, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@replace_committed_segments", DAL.SubDal.IEnumerableToSqlDataRecords(replaceCommittedSegments, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter6 = CreateStoredProcedureTableParameter("@submit_engagement_uids", DAL.SubDal.IEnumerableToSqlDataRecords(submitEngagementUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@userResId", userResId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ENGAGEMENT_UpdateEngagements4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> UpdateEngagements(ISqlBatchRequest batch, IEnumerable<Engagements3UdtRecord> updatedEngagements, IEnumerable<EngagementSegmentsUdtRecord> updatedSegments, IEnumerable<EngagementCommentsUdtRecord> insertedComments, ISet<Guid> replaceDraftSegments, ISet<Guid> replaceCommittedSegments, ISet<Guid> submitEngagementUids, Guid userResId, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@updated_engagements", Engagements3UdtRecord.ToSqlDataRecords(updatedEngagements), "Engagements3");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@updated_segments", EngagementSegmentsUdtRecord.ToSqlDataRecords(updatedSegments), "EngagementSegments");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@inserted_comments", EngagementCommentsUdtRecord.ToSqlDataRecords(insertedComments), "EngagementComments");
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@replace_draft_segments", DAL.SubDal.IEnumerableToSqlDataRecords(replaceDraftSegments, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@replace_committed_segments", DAL.SubDal.IEnumerableToSqlDataRecords(replaceCommittedSegments, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter6 = CreateStoredProcedureTableParameter("@submit_engagement_uids", DAL.SubDal.IEnumerableToSqlDataRecords(submitEngagementUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@userResId", userResId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_UpdateEngagements4", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public int UpdateProjectUtilizationSetting(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@result", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ENGAGEMENT_UpdateProjectUtilizationSetting", sqlParameter, sqlParameter2);
		return (int)sqlParameter2.Value;
	}

	public UpdateProjectUtilizationSetting_BatchResult UpdateProjectUtilizationSetting(ISqlBatchRequest batch, Guid projUid, Action<UpdateProjectUtilizationSetting_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@result", SqlDbType.Int, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ENGAGEMENT_UpdateProjectUtilizationSetting", sqlParameter, sqlParameter2);
		return batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet ExportUserEngagementList(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserEngagementList", sqlParameter);
		return dataSet;
	}

	public DataSet ExportUserEngagementsDetails(ISet<Guid> engagmentList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@engagmentList", DAL.SubDal.IEnumerableToSqlDataRecords(engagmentList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserEngagementsDetails", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["EngagementUID"] };
		dataSet.Tables[1].PrimaryKey = new DataColumn[1] { dataSet.Tables[1].Columns["CommentUID"] };
		dataSet.Tables[0].TableName = "Engagements";
		dataSet.Tables[1].TableName = "EngagementSegments";
		dataSet.Tables[2].TableName = "EngagementComments";
		return dataSet;
	}

	public int UpdateResourcePlanMigrateStatus(Guid projUid, bool status, string errorInfo)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@status", status, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@errorInfo", errorInfo, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@result", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_UPDATE_RESOURCE_PLAN_MIGRATE_STATUS2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return (int)sqlParameter4.Value;
	}
}
