using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class WinProjDalBase : DAL.SubDal
{
	protected class TaskCustFieldValuesChangesUdtRecord
	{
		internal int OPERATION_TYPE;

		internal Guid CUSTOM_FIELD_UID;

		internal Guid PROJ_UID;

		internal Guid TASK_UID;

		internal Guid MD_PROP_UID;

		internal int MD_PROP_ID;

		internal int FIELD_TYPE_ENUM;

		internal bool? FLAG_VALUE;

		internal int? DUR_VALUE;

		internal decimal? NUM_VALUE;

		internal int? DUR_FMT;

		internal DateTime? DATE_VALUE;

		internal Guid? CODE_VALUE;

		internal string TEXT_VALUE;

		internal int? INDICATOR_VALUE;

		internal DateTime? CREATED_DATE;

		internal int? CREATED_REV_COUNTER;

		internal DateTime? MOD_DATE;

		internal int? MOD_REV_COUNTER;

		internal DateTime? DELETED_DATE;

		internal int? DELETED_REV_COUNTER;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<TaskCustFieldValuesChangesUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("OPERATION_TYPE", SqlDbType.Int), new SqlMetaData("CUSTOM_FIELD_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("TASK_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_ID", SqlDbType.Int), new SqlMetaData("FIELD_TYPE_ENUM", SqlDbType.Int), new SqlMetaData("FLAG_VALUE", SqlDbType.Bit), new SqlMetaData("DUR_VALUE", SqlDbType.Int), new SqlMetaData("NUM_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("DUR_FMT", SqlDbType.Int), new SqlMetaData("DATE_VALUE", SqlDbType.DateTime), new SqlMetaData("CODE_VALUE", SqlDbType.UniqueIdentifier), new SqlMetaData("TEXT_VALUE", SqlDbType.NVarChar, 255L), new SqlMetaData("INDICATOR_VALUE", SqlDbType.Int), new SqlMetaData("CREATED_DATE", SqlDbType.DateTime), new SqlMetaData("CREATED_REV_COUNTER", SqlDbType.Int), new SqlMetaData("MOD_DATE", SqlDbType.DateTime), new SqlMetaData("MOD_REV_COUNTER", SqlDbType.Int), new SqlMetaData("DELETED_DATE", SqlDbType.DateTime), new SqlMetaData("DELETED_REV_COUNTER", SqlDbType.Int));
			foreach (TaskCustFieldValuesChangesUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.OPERATION_TYPE, udtRecord.CUSTOM_FIELD_UID, udtRecord.PROJ_UID, udtRecord.TASK_UID, udtRecord.MD_PROP_UID, udtRecord.MD_PROP_ID, udtRecord.FIELD_TYPE_ENUM, udtRecord.FLAG_VALUE, udtRecord.DUR_VALUE, udtRecord.NUM_VALUE, udtRecord.DUR_FMT, udtRecord.DATE_VALUE, udtRecord.CODE_VALUE, udtRecord.TEXT_VALUE, udtRecord.INDICATOR_VALUE, udtRecord.CREATED_DATE, udtRecord.CREATED_REV_COUNTER, udtRecord.MOD_DATE, udtRecord.MOD_REV_COUNTER, udtRecord.DELETED_DATE, udtRecord.DELETED_REV_COUNTER);
				yield return sqlRecord;
			}
		}
	}

	protected class AssnCustFieldValuesChangesUdtRecord
	{
		internal int OPERATION_TYPE;

		internal Guid CUSTOM_FIELD_UID;

		internal Guid PROJ_UID;

		internal Guid ASSN_UID;

		internal Guid MD_PROP_UID;

		internal int MD_PROP_ID;

		internal int FIELD_TYPE_ENUM;

		internal bool? FLAG_VALUE;

		internal int? DUR_VALUE;

		internal decimal? NUM_VALUE;

		internal int? DUR_FMT;

		internal DateTime? DATE_VALUE;

		internal Guid? CODE_VALUE;

		internal string TEXT_VALUE;

		internal int? INDICATOR_VALUE;

		internal DateTime? CREATED_DATE;

		internal int? CREATED_REV_COUNTER;

		internal DateTime? MOD_DATE;

		internal int? MOD_REV_COUNTER;

		internal DateTime? DELETED_DATE;

		internal int? DELETED_REV_COUNTER;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<AssnCustFieldValuesChangesUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("OPERATION_TYPE", SqlDbType.Int), new SqlMetaData("CUSTOM_FIELD_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("PROJ_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("ASSN_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_UID", SqlDbType.UniqueIdentifier), new SqlMetaData("MD_PROP_ID", SqlDbType.Int), new SqlMetaData("FIELD_TYPE_ENUM", SqlDbType.Int), new SqlMetaData("FLAG_VALUE", SqlDbType.Bit), new SqlMetaData("DUR_VALUE", SqlDbType.Int), new SqlMetaData("NUM_VALUE", SqlDbType.Decimal, 25, 6), new SqlMetaData("DUR_FMT", SqlDbType.Int), new SqlMetaData("DATE_VALUE", SqlDbType.DateTime), new SqlMetaData("CODE_VALUE", SqlDbType.UniqueIdentifier), new SqlMetaData("TEXT_VALUE", SqlDbType.NVarChar, 255L), new SqlMetaData("INDICATOR_VALUE", SqlDbType.Int), new SqlMetaData("CREATED_DATE", SqlDbType.DateTime), new SqlMetaData("CREATED_REV_COUNTER", SqlDbType.Int), new SqlMetaData("MOD_DATE", SqlDbType.DateTime), new SqlMetaData("MOD_REV_COUNTER", SqlDbType.Int), new SqlMetaData("DELETED_DATE", SqlDbType.DateTime), new SqlMetaData("DELETED_REV_COUNTER", SqlDbType.Int));
			foreach (AssnCustFieldValuesChangesUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.OPERATION_TYPE, udtRecord.CUSTOM_FIELD_UID, udtRecord.PROJ_UID, udtRecord.ASSN_UID, udtRecord.MD_PROP_UID, udtRecord.MD_PROP_ID, udtRecord.FIELD_TYPE_ENUM, udtRecord.FLAG_VALUE, udtRecord.DUR_VALUE, udtRecord.NUM_VALUE, udtRecord.DUR_FMT, udtRecord.DATE_VALUE, udtRecord.CODE_VALUE, udtRecord.TEXT_VALUE, udtRecord.INDICATOR_VALUE, udtRecord.CREATED_DATE, udtRecord.CREATED_REV_COUNTER, udtRecord.MOD_DATE, udtRecord.MOD_REV_COUNTER, udtRecord.DELETED_DATE, udtRecord.DELETED_REV_COUNTER);
				yield return sqlRecord;
			}
		}
	}

	protected class CustomFieldsMetadataUdtRecord
	{
		internal Guid EntityTypeUid;

		internal int ContainerId;

		internal static IEnumerable<SqlDataRecord> ToSqlDataRecords(IEnumerable<CustomFieldsMetadataUdtRecord> udtRecords)
		{
			if (udtRecords == null)
			{
				yield break;
			}
			SqlDataRecord sqlRecord = new SqlDataRecord(new SqlMetaData("EntityTypeUid", SqlDbType.UniqueIdentifier), new SqlMetaData("ContainerId", SqlDbType.Int));
			foreach (CustomFieldsMetadataUdtRecord udtRecord in udtRecords)
			{
				sqlRecord.SetValues(udtRecord.EntityTypeUid, udtRecord.ContainerId);
				yield return sqlRecord;
			}
		}
	}

	public sealed class GetLatestEGlobalRevisionCounters_BatchResult : BatchResultForQuery<DataSet>
	{
		public int RevSeed => GetOutParameterValue<int>("@rev_seed");

		public int RevRank => GetOutParameterValue<int>("@rev_rank");
	}

	public sealed class GetProjectTaskAndResMaxUniqueId_BatchResult : BatchResultForNonQuery
	{
		public int TaskMaxUniqueId => GetOutParameterValue<int>("@TASK_MAX_UNIQUE_ID");

		public int ResourceMaxUniqueId => GetOutParameterValue<int>("@RESOURCE_MAX_UNIQUE_ID");
	}

	[Serializable]
	private class ReadEnterpriseCustomFieldForPropIdCustomFieldDataSet : CustomFieldDataSet, ISerializable
	{
		public ReadEnterpriseCustomFieldForPropIdCustomFieldDataSet()
		{
			DataColumnCollection columns = base.CustomFields.Columns;
			columns.Remove("MD_PROP_UID_SECONDARY");
			columns.Remove("MD_PROP_ID_SECONDARY");
			columns.Remove("MD_PROP_IS_WORKFLOW_CONTROLLED");
			columns.Remove("MD_PROP_IS_EDITABLE_IN_VISIBILITY");
			columns.Remove("MD_PROP_IS_REQUIRED");
			columns.Remove("MD_AGGREGATION_TYPE_ENUM");
			columns.Remove("MD_PROP_DEFAULT_VALUE");
			columns.Remove("MD_PROP_IS_LEAF_NODE_ONLY");
			columns.Remove("MD_PROP_IS_MULTILINE_TEXT");
			columns.Remove("MD_PROP_DESCRIPTION");
			columns.Remove("MD_PROP_MAX_VALUES");
			columns.Remove("MD_PROP_USE_FOR_MATCHING");
			columns.Remove("MD_PROP_FORMULA");
			columns.Remove("MD_PROP_GRAPHICAL_INDICATOR");
			columns.Remove("MD_PROP_SUMM_GRAPHICAL_INDICATOR");
			columns.Remove("MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR");
			columns.Remove("MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP");
			columns.Remove("MD_PROP_ROLLDOWN_TO_ASSN");
			columns.Remove("MD_PROP_DEPARTMENT_UID");
			columns.Remove("MD_PROP_COPY_ON_REASSIGNMENT");
			columns.Remove("MD_PROP_CHECKOUTBY");
			columns.Remove("MD_PROP_CHECKOUTDATE");
			columns.Remove("MOD_DATE");
			columns.Remove("APP_ENTITY_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CustomFieldDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadProjectLookupTableValuesForPropGuidWinProjProjectLookupTableValuesDataSet : WinProjProjectLookupTableValuesDataSet, ISerializable
	{
		public ReadProjectLookupTableValuesForPropGuidWinProjProjectLookupTableValuesDataSet()
		{
			DataColumnCollection columns = base.WinProjProjectLookupTableValues.Columns;
			columns.Remove("LT_VALUE_PHONETIC");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(WinProjProjectLookupTableValuesDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal WinProjDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet GetLatestEGlobalRevisionCounters(out int revSeed, out int revRank)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", SqlDbType.Int, ParameterDirection.Output);
		FillTypedDataSet(dataSet, new string[0], "MSP_COUNTER_GetLatestEGlobalRevisionCounter", sqlParameter, sqlParameter2);
		revSeed = (int)sqlParameter.Value;
		revRank = (int)sqlParameter2.Value;
		return dataSet;
	}

	public GetLatestEGlobalRevisionCounters_BatchResult GetLatestEGlobalRevisionCounters(ISqlBatchRequest batch, Action<GetLatestEGlobalRevisionCounters_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", SqlDbType.Int, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_COUNTER_GetLatestEGlobalRevisionCounter", sqlParameter, sqlParameter2);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	protected void UpdateAssnCustomFieldsValues(IEnumerable<AssnCustFieldValuesChangesUdtRecord> cfChanges)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@cfChanges", AssnCustFieldValuesChangesUdtRecord.ToSqlDataRecords(cfChanges), "AssnCustFieldValuesChanges");
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_ASSN_CUSTOM_FIELD_VALUES_BATCH_UPDATE", sqlParameter);
	}

	public void CreatePlaceholderProjectRow(Guid projUid, string projName, int projType, Guid projCheckoutby, Guid projSessionUid, string projSessionDescription, bool wprojAdminProject, int createdRevCounter, int modRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CHECKOUTBY", projCheckoutby, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_UID", projSessionUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_SESSION_DESCRIPTION", projSessionDescription, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@WPROJ_ADMIN_PROJECT", wprojAdminProject, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@CREATED_REV_COUNTER", createdRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_CREATE_PLACEHOLDER_PROJECT_ROW_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9);
	}

	public void DeleteEGlobalProject(bool deleteProjectRow, bool deleteFrontEndObjects, bool deleteCalendars)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DELETE_PROJECT_ROW", deleteProjectRow, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETE_FRONT_END_OBJECTS", deleteFrontEndObjects, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETE_CALENDARS", deleteCalendars, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_EGLOBAL_PROJECT", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public DataSet ProjectDeleteMarkedAndGetIgnoredResources(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_DELETE_MARKED_AND_GET_IGNORED_PROJECT_RESOURCES", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public void DeleteOldProjectAssignments(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_ASSIGNMENTS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectAssignmentBaselines(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_ASSN_BASELINES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldAssignmentCustomFieldValues(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_ASSN_CUSTOM_FILED_VALUES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectLinks(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_LINKS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectResourceBaselines(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJ_RES_BASELINES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectResourceCustomFieldValues(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJ_RES_CUSTOM_FILED_VALUES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectCalendars(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_CALENDARS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectCustomFields(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_CUSTOM_FIELDS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectFrontEnds(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_FRONT_ENDS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectLookupTableMasks(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_LOOKUP_TABLE_MASKS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectLookupTableStructures(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_LOOKUP_TABLE_STRUCTURES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectLookupTables(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_LOOKUP_TABLES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectProjectCustomFieldValues(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_PROJECT_CUSTOM_FILED_VALUES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectResources(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_PROJECT_RESOURCES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectTaskBaselines(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_TASK_BASELINES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldTaskCustomFieldValues(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_TASK_CUSTOM_FILED_VALUES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOldProjectTasks(Guid projUid, DateTime deletedDate, int deletedRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", deletedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_OLD_TASKS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteOrphanProject(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_DELETE_ORPHAN_PROJECT", sqlParameter);
	}

	public void FinishEnterpriseGlobalProjectUpdate(Guid projUidMain, int projCurrentRevRank, int projCurrentRevCounter, DateTime modDate, bool isNewProject)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID_MAIN", projUidMain, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CURRENT_REV_RANK", projCurrentRevRank, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CURRENT_REV_COUNTER", projCurrentRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", modDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@IS_NEW_PROJECT", isNewProject, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_FINISH_EGLOBAL_PROJ_UPDATE", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void FinishProjectSave(Guid projUid, int projType, int projFlags, int projCurrentRevRank, int projCurrentRevCounter, bool isOverwriteSave, decimal projWinprojVersionNumber)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_TYPE", projType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_FLAGS", projFlags, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CURRENT_REV_RANK", projCurrentRevRank, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_CURRENT_REV_COUNTER", projCurrentRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@IS_OVERWRITE_SAVE", isOverwriteSave, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_WINPROJ_VERSION_NUMBER", projWinprojVersionNumber, SqlDbType.Decimal, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_FINISH_PROJECT_SAVE_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
	}

	public void FixupAssignmentTrackingMode(Guid projUid, int assnTrackingMode, string assnUidCsv, DateTime modDate, int modRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_TRACKING_MODE", assnTrackingMode, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_UID_CSV", assnUidCsv, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", modDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_FIXUP_ASSN_TRACKING_MODE", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public void FixupInsertedProjectTypes(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_FIXUP_INSERTED_PROJECT_TYPES", sqlParameter);
	}

	public void FixupProjectHierarchies(Guid projUid, DateTime modDate, int modRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", modDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_FIXUP_PROJECT_HIERARCHIES", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public DataSet GetAssignmentsWithIncorrectTrackingMode(Guid projUid, int assnTrackingMode)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_TRACKING_MODE", assnTrackingMode, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_ASSIGNMENTS_WITH_INCORRECT_TRACKING_MODE", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetLatestBaseCalendarRevisionCounters()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_LATEST_BASE_CALENDAR_REVISION_COUNTERS");
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetLatestBaseCalendarRevisionCounters(ISqlBatchRequest batch, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WINPROJ_GET_LATEST_BASE_CALENDAR_REVISION_COUNTERS");
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetLatestCustomFieldRevisionCounters()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_LATEST_CUSTOM_FIELD_REVISION_COUNTERS");
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetLatestCustomFieldRevisionCounters(ISqlBatchRequest batch, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WINPROJ_GET_LATEST_CUSTOM_FIELD_REVISION_COUNTERS");
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetLatestEnterpriseResourceRevisionCounters(ISet<Guid> resUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@RES_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_LATEST_ENTERPRISE_RESOURCE_REVISION_COUNTERS", sqlParameter);
		return dataSet;
	}

	public DataSet GetLatestLookupTableRevisionCounters(int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_LATEST_LOOKUP_TABLE_REVISION_COUNTERS", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetLatestLookupTableRevisionCounters(ISqlBatchRequest batch, int lcid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WINPROJ_GET_LATEST_LOOKUP_TABLE_REVISION_COUNTERS", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public DataSet GetLatestServerSRARevisionCounters(ISet<Guid> resUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@RES_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_LATEST_SERVER_SRA_REVISION_COUNTERS", sqlParameter);
		return dataSet;
	}

	public void GetProjectTaskAndResMaxUniqueId(Guid projUid, out int taskMaxUniqueId, out int resourceMaxUniqueId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TASK_MAX_UNIQUE_ID", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RESOURCE_MAX_UNIQUE_ID", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_GET_MAX_TASK_AND_RES_MAX_UNIQUE_ID", sqlParameter, sqlParameter2, sqlParameter3);
		taskMaxUniqueId = (int)sqlParameter2.Value;
		resourceMaxUniqueId = (int)sqlParameter3.Value;
	}

	public GetProjectTaskAndResMaxUniqueId_BatchResult GetProjectTaskAndResMaxUniqueId(ISqlBatchRequest batch, Guid projUid, Action<GetProjectTaskAndResMaxUniqueId_BatchResult> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TASK_MAX_UNIQUE_ID", SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RESOURCE_MAX_UNIQUE_ID", SqlDbType.Int, ParameterDirection.Output);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WINPROJ_GET_MAX_TASK_AND_RES_MAX_UNIQUE_ID", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteNonQuery(command, callback);
	}

	public DataSet GetMultiLevelProjectLookupTableValues(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_MULTI_LEVEL_PROJECT_LOOKUP_TABLE_VALUES", sqlParameter);
		return dataSet;
	}

	public DataSet GetOldProjectNotDeletedResourceGuids(Guid projUid, int deletedRevCounter)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", deletedRevCounter, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_OLD_PROJECT_RESOURCE_NOT_DELETED_GUIDS", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetProjectAssignmentGuids(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_ASSIGNMENT_GUIDS", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectCalendarGuids(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_CALENDAR_GUIDS", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectFrontEndObjectGuids(Guid projUid, Guid mdEntTypeUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MD_ENT_TYPE_UID", mdEntTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_FRONT_END_OBJECT_GUIDS", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet GetChildProjects(Guid parentProjUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PARENT_PROJ_UID", parentProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_HIERARCHIES", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectLinkGuids(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_LINK_GUIDS", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectLookupTableStructureGuids(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_LOOKUP_TABLE_STRUCTURE_GUIDS", sqlParameter);
		return dataSet;
	}

	public Guid GetProjectOwner(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_GET_PROJECT_OWNER", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	public DataSet GetProjectResourceGuids(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_RESOURCE_GUIDS", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectTaskGuids(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_TASK_GUIDS", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectTasksForFieldCalculations(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_TASKS_FOR_FIELD_CALCULATIONS", sqlParameter);
		return dataSet;
	}

	public int GetProjectTrackingMode(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASSN_TRACKING_MODE", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_GET_PROJECT_TRACKING_MODE", sqlParameter, sqlParameter2);
		return (int)sqlParameter2.Value;
	}

	public DataSet GetProjectWBSLevelSeparators(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_WBS_LEVEL_SEPARATORS", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectWBSPrefix(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECT_WBS_PREFIX", sqlParameter);
		return dataSet;
	}

	public DataSet GetProjectsWithNoPermissionsForSRA(ISet<string> claims, Guid resUid, ISet<Guid> resUids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@RES_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_PROJECTS_WITH_NO_PERMISSIONS_FOR_SRA", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	public DataSet GetWinProjInitializationData(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_GET_WINPROJ_INITIALIZATION_DATA", sqlParameter);
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetWinProjInitializationData(ISqlBatchRequest batch, Guid resUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WINPROJ_GET_WINPROJ_INITIALIZATION_DATA", sqlParameter);
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public IProjectServerDataReader ReadAllEnterpriseBaseCalendars()
	{
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_ALL_ENTERPRISE_BASE_CALENDARS");
	}

	public DataSet ReadBaselineForProject(Guid projUid, int modRevCounter, bool getResData, bool getTaskData, bool getAssnData, bool getDeletions, short maxBaselineNum)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@GET_RES_DATA", getResData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@GET_TASK_DATA", getTaskData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@GET_ASSN_DATA", getAssnData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@GET_DELETIONS", getDeletions, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@MAX_BASELINE_NUM", maxBaselineNum, SqlDbType.SmallInt, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_READ_BASELINES_FOR_PROJECT", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return dataSet;
	}

	public IProjectServerDataReader ReadCoreDataForProject(Guid projUid, int modRevCounter, bool getProjectData, bool getCalData, bool getResData, bool getTaskData, bool getAssnData, bool getLinkData, bool getLookupTableStructureData, bool getLookupTableMaskData, bool getLookupTableData, bool getCustomFieldMetadata, Guid getPfeEditDb, Guid getPfeMap, Guid getPfeUdm, Guid getPfeVba, Guid getPfeTable, Guid getPfeView, Guid getPfeFilter, Guid getPfeReport, Guid getPfeGroup, Guid getPfeCommandBar, Guid getPfeDrawing, bool getDeletions)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PROJECT_DATA", getProjectData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@GET_CAL_DATA", getCalData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@GET_RES_DATA", getResData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@GET_TASK_DATA", getTaskData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@GET_ASSN_DATA", getAssnData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@GET_LINK_DATA", getLinkData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@GET_LOOKUP_TABLE_STRUCTURE_DATA", getLookupTableStructureData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@GET_LOOKUP_TABLE_MASK_DATA", getLookupTableMaskData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@GET_LOOKUP_TABLE_DATA", getLookupTableData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@GET_CUSTOM_FIELD_METADATA", getCustomFieldMetadata, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter13 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_EDIT_DB", getPfeEditDb, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter14 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_MAP", getPfeMap, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter15 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_UDM", getPfeUdm, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter16 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_VBA", getPfeVba, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter17 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_TABLE", getPfeTable, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter18 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_VIEW", getPfeView, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter19 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_FILTER", getPfeFilter, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter20 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_REPORT", getPfeReport, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter21 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_GROUP", getPfeGroup, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter22 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_COMMAND_BAR", getPfeCommandBar, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter23 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PFE_DRAWING", getPfeDrawing, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter24 = DAL.SubDal.CreateStoredProcedureParameter("@GET_DELETIONS", getDeletions, SqlDbType.Bit, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_CORE_DATA_FOR_PROJECT", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12, sqlParameter13, sqlParameter14, sqlParameter15, sqlParameter16, sqlParameter17, sqlParameter18, sqlParameter19, sqlParameter20, sqlParameter21, sqlParameter22, sqlParameter23, sqlParameter24);
	}

	public IProjectServerDataReader ReadEnterpriseBaseCalendars(string calUids, string calRevCounters, bool getDeletions)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CAL_UIDS", calUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CAL_REV_COUNTERS", calRevCounters, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@GET_DELETIONS", getDeletions, SqlDbType.Bit, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_ENTERPRISE_BASE_CALENDARS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public CustomFieldDataSet ReadEnterpriseCustomFieldForPropId(int mdPropId)
	{
		CustomFieldDataSet customFieldDataSet = new ReadEnterpriseCustomFieldForPropIdCustomFieldDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@MD_PROP_ID", mdPropId, SqlDbType.Int, ParameterDirection.Input);
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_WINPROJ_READ_ENTERPRISE_CUSTOM_FIELD_FOR_PROP_ID", sqlParameter);
		return customFieldDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadFromProjectWithNoLockDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public IProjectServerDataReader ReadEnterpriseCustomFields_Obsolete(ISet<Guid> mdEntTypeUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@MD_ENT_TYPE_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(mdEntTypeUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_ENTERPRISE_CUSTOM_FIELDS", sqlParameter);
	}

	public IProjectServerDataReader ReadEnterpriseCustomFieldsNoLock(ISet<Guid> mdEntTypeUids)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@MD_ENT_TYPE_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(mdEntTypeUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_ENTERPRISE_CUSTOM_FIELDS_NOLOCK", sqlParameter);
	}

	public IProjectServerDataReader ReadEnterpriseLookupTables(bool getLookupTableStructureData, bool getLookupTableMaskData, bool getLookupTableData, bool getDeletions, string ltUids, string ltRevCounters, string ltLcids, int lcid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@GET_LOOKUP_TABLE_STRUCTURE_DATA", getLookupTableStructureData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@GET_LOOKUP_TABLE_MASK_DATA", getLookupTableMaskData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@GET_LOOKUP_TABLE_DATA", getLookupTableData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@GET_DELETIONS", getDeletions, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@LT_UIDS", ltUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@LT_REV_COUNTERS", ltRevCounters, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@LT_LCIDS", ltLcids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_ENTERPRISE_LOOKUP_TABLES", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8);
	}

	public DataSet ReadEnterpriseResourceTypes(ISet<Guid> resUidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@RES_UID_LIST", DAL.SubDal.IEnumerableToSqlDataRecords(resUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_READ_ENTERPRISE_RESOURCE_TYPES", sqlParameter);
		return dataSet;
	}

	public IProjectServerDataReader ReadEnterpriseResources(string resUidList, string resRevCountersList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID_LIST", resUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_REV_COUNTERS_LIST", resRevCountersList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_ENTERPRISE_RESOURCES", sqlParameter, sqlParameter2);
	}

	public IProjectServerDataReader ReadNonCoreDataForProject(Guid projUid, int modRevCounter, bool getProjectData, bool getResData, bool getTaskData, bool getAssnData, bool getDeletions, bool getBaselines, short maxBaselineNum, bool getCustomFieldValues, bool bcm)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PROJECT_DATA", getProjectData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@GET_RES_DATA", getResData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@GET_TASK_DATA", getTaskData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@GET_ASSN_DATA", getAssnData, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@GET_DELETIONS", getDeletions, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@GET_BASELINES", getBaselines, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@MAX_BASELINE_NUM", maxBaselineNum, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@GET_CUSTOM_FIELD_VALUES", getCustomFieldValues, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@BCM", bcm, SqlDbType.Bit, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_NON_CORE_DATA_FOR_PROJECT", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11);
	}

	public DataSet ReadProjectLookupTableMasks(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_READ_PROJECT_LOOKUP_TABLE_MASKS", sqlParameter);
		return dataSet;
	}

	public WinProjProjectLookupTableValuesDataSet ReadProjectLookupTableValuesForPropGuid(Guid mdPropUid, int lcid)
	{
		WinProjProjectLookupTableValuesDataSet winProjProjectLookupTableValuesDataSet = new ReadProjectLookupTableValuesForPropGuidWinProjProjectLookupTableValuesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@MD_PROP_UID", mdPropUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		winProjProjectLookupTableValuesDataSet.EnforceConstraints = false;
		FillTypedDataSet(winProjProjectLookupTableValuesDataSet, new string[1] { "WinProjProjectLookupTableValues" }, "MSP_WINPROJ_READ_PROJECT_LOOKUP_TABLE_VALUES_FOR_PROP_GUID", sqlParameter, sqlParameter2);
		return winProjProjectLookupTableValuesDataSet;
	}

	protected DataSet ReadSelectedCustomFieldsMetadata(Guid projUid, IEnumerable<CustomFieldsMetadataUdtRecord> localCfMetadata, IEnumerable<CustomFieldsMetadataUdtRecord> enterpriseCfMetadata)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@LOCAL_CF_METADATA", CustomFieldsMetadataUdtRecord.ToSqlDataRecords(localCfMetadata), "CustomFieldsMetadata");
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@ENTERPRISE_CF_METADATA", CustomFieldsMetadataUdtRecord.ToSqlDataRecords(enterpriseCfMetadata), "CustomFieldsMetadata");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_READ_SELECTED_CUSTOM_FIELDS_METADATA", sqlParameter, sqlParameter2, sqlParameter3);
		return dataSet;
	}

	protected DataSet ReadSelectedGlobalCustomFieldsMetadata(IEnumerable<CustomFieldsMetadataUdtRecord> cfMetadata)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@CF_METADATA", CustomFieldsMetadataUdtRecord.ToSqlDataRecords(cfMetadata), "CustomFieldsMetadata");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_READ_SELECTED_GLOBAL_CUSTOM_FIELDS_METADATA", sqlParameter);
		return dataSet;
	}

	protected DataSet ReadSelectedLocalCustomFieldsMetadata(Guid projUid, IEnumerable<CustomFieldsMetadataUdtRecord> cfMetadata)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@CF_METADATA", CustomFieldsMetadataUdtRecord.ToSqlDataRecords(cfMetadata), "CustomFieldsMetadata");
		FillTypedDataSet(dataSet, new string[0], "MSP_WINPROJ_READ_SELECTED_LOCAL_CUSTOM_FIELDS_METADATA", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public IProjectServerDataReader ReadSummaryResourceAssignmentsForAllProjects(ISet<string> claims, Guid resUid, ISet<Guid> resUidsTable)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@RES_UIDS_TABLE", DAL.SubDal.IEnumerableToSqlDataRecords(resUidsTable, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_SUMMARY_RESOURCE_ASSIGNMENTS_FOR_ALL_PROJECTS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public IProjectServerDataReader ReadSummaryResourceAssignmentsForTwoProjects(Guid projUid1, Guid projUid2, ISet<Guid> resUidsTable)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID1", projUid1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID2", projUid2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = CreateStoredProcedureTableParameter("@RES_UIDS_TABLE", DAL.SubDal.IEnumerableToSqlDataRecords(resUidsTable, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		return ExecuteStoredProcedureDataReader("MSP_WINPROJ_READ_SUMMARY_RESOURCE_ASSIGNMENTS_FOR_TWO_PROJECTS", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void RollbackProjectHierarchyChanges(Guid parentProjUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PARENT_PROJ_UID", parentProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_ROLLBACK_PROJECT_HIERARCHY_CHANGES", sqlParameter);
	}

	public void RollupStaleFlagsToMaster(Guid projUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_ROLLUP_STALE_FLAGS_TO_MASTER", sqlParameter);
	}

	public void SetProjectName(Guid projUid, string projName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME", projName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_SET_PROJECT_NAME", sqlParameter, sqlParameter2);
	}

	public void SetProjectOwner(Guid projUid, Guid resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_SET_PROJECT_OWNER", sqlParameter, sqlParameter2);
	}

	public void StartProjectSave(Guid projUid, DateTime modDate, int revRank, int modRevCounter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", modDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@REV_RANK", revRank, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_START_PROJECT_SAVE", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	protected void UpdateTaskCustomFieldsValues(IEnumerable<TaskCustFieldValuesChangesUdtRecord> cfChanges)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@cfChanges", TaskCustFieldValuesChangesUdtRecord.ToSqlDataRecords(cfChanges), "TaskCustFieldValuesChanges");
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_TASK_CUSTOM_FIELD_VALUES_BATCH_UPDATE", sqlParameter);
	}

	[DAL.BuildVersionClassReference(typeof(GetAllUpdateHierarchiesDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public void UpdateProjectHierarchies_Obsolete(Guid parentProjUid, string childrenProjUidsList, int modRevCounter, DateTime modDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PARENT_PROJ_UID", parentProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CHILDREN_PROJ_UIDS_LIST", childrenProjUidsList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", modDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_UPDATE_PROJECT_HIERARCHIES", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void UpdateProjectHierarchies(Guid parentProjUid, string childrenProjUidsList, int modRevCounter, DateTime modDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PARENT_PROJ_UID", parentProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CHILDREN_PROJ_UIDS_LIST", childrenProjUidsList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", modDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_UPDATE_PROJECT_HIERARCHIES2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void UpdateProjectIdentifier(Guid projUid, string projIdentifier)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_IDENTIFIER", projIdentifier, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINPROJ_UPDATE_PROJECT_IDENTIFIER", sqlParameter, sqlParameter2);
	}

	public DataSet GetProjectsWithGhostTasks(Guid projUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WINRPOJ_GET_PROJECTS_WITH_GHOST_TASKS", sqlParameter);
		return dataSet;
	}

	public void UpdateGhostTasksStaleFlags(string projUidCsv)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID_CSV", projUidCsv, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WINRPOJ_UPDATE_GHOST_TASKS_STALE_FLAGS", sqlParameter);
	}
}
