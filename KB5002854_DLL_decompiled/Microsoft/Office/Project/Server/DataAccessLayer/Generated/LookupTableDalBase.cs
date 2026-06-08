using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class LookupTableDalBase : DAL.SubDal
{
	[Serializable]
	private class ReadCustomFieldsDependingOnLookupTablesCustomFieldDataSet : CustomFieldDataSet, ISerializable
	{
		public ReadCustomFieldsDependingOnLookupTablesCustomFieldDataSet()
		{
			DataColumnCollection columns = base.CustomFields.Columns;
			columns.Remove("MD_PROP_ROLLDOWN_TO_ASSN");
			columns.Remove("MD_PROP_COPY_ON_REASSIGNMENT");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CustomFieldDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal LookupTableDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet GetLatestLookupTableRevisionCounters(string uids)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UIDS", uids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_COUNTER_GetLatestLookupTableRevisionCounters", sqlParameter);
		return dataSet;
	}

	public DataSet GetLTMetaDataCheckedOutByUser(Guid userUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUID", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_USER_LOOKUP_TABLE_METADATA", sqlParameter);
		dataSet.Tables[0].TableName = "LookupTableData";
		return dataSet;
	}

	public ReportingLookupTableDataSet GetLookupTableData(Guid lookupTableUid)
	{
		ReportingLookupTableDataSet reportingLookupTableDataSet = new ReportingLookupTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingLookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingLookupTableDataSet, new string[1] { "LookupTableData" }, "MSP_GetLookupTableData", sqlParameter);
		return reportingLookupTableDataSet;
	}

	public DataSet GetEnterpriseLookupTableGuids()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_LookupTables_GetEnterpriseLookupTableGuids");
		return dataSet;
	}

	public LookupTableDataSet ReadLookupTablesByProjectUIDList(ISet<Guid> projUids, int language)
	{
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LANGUAGE", language, SqlDbType.Int, ParameterDirection.Input);
		lookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadLookupTables_ByProjectUIDList", sqlParameter, sqlParameter2);
		return lookupTableDataSet;
	}

	public LookupTableDataSet ReadLookupTablesByResourceUIDList(ISet<Guid> resUids, int language)
	{
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LANGUAGE", language, SqlDbType.Int, ParameterDirection.Input);
		lookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadLookupTables_ByResourceUIDList", sqlParameter, sqlParameter2);
		return lookupTableDataSet;
	}

	public LookupTableDataSet ReadLookupTablesSimple(int language)
	{
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LANGUAGE", language, SqlDbType.Int, ParameterDirection.Input);
		lookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadLookupTables_Simple", sqlParameter);
		return lookupTableDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadLookupDataByQueryDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public LookupTableDataSet ReadLookupTablesSimpleByUids_Obsolete(int language, ISet<Guid> ltUids, string query)
	{
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LANGUAGE", language, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@LT_UIDs", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", query, SqlDbType.VarChar, 255, ParameterDirection.Input);
		lookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadLookupTables_Simple_ByUids", sqlParameter, sqlParameter2, sqlParameter3);
		return lookupTableDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(ReadLookupDataByQueryDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public BatchResultForQuery<LookupTableDataSet> ReadLookupTablesSimpleByUids_Obsolete(ISqlBatchRequest batch, int language, ISet<Guid> ltUids, string query, Action<BatchResultForQuery<LookupTableDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LANGUAGE", language, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@LT_UIDs", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", query, SqlDbType.VarChar, 255, ParameterDirection.Input);
		string[] tableNames = new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Outline_ReadLookupTables_Simple_ByUids", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<LookupTableDataSet>, LookupTableDataSet>(command, tableNames, callback);
	}

	public LookupTableDataSet ReadLookupTablesSimpleByUids(int language, ISet<Guid> ltUids, string query)
	{
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LANGUAGE", language, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@LT_UIDs", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", query, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		lookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadLookupTables_Simple_ByUids2", sqlParameter, sqlParameter2, sqlParameter3);
		return lookupTableDataSet;
	}

	public BatchResultForQuery<LookupTableDataSet> ReadLookupTablesSimpleByUids(ISqlBatchRequest batch, int language, ISet<Guid> ltUids, string query, Action<BatchResultForQuery<LookupTableDataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LANGUAGE", language, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@LT_UIDs", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", query, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		string[] tableNames = new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_Outline_ReadLookupTables_Simple_ByUids2", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<LookupTableDataSet>, LookupTableDataSet>(command, tableNames, callback);
	}

	public CustomFieldDataSet ReadCustomFieldsDependingOnLookupTables(ISet<Guid> ltUidList)
	{
		CustomFieldDataSet customFieldDataSet = new ReadCustomFieldsDependingOnLookupTablesCustomFieldDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@lt_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(ltUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_Read_CustomFieldsDependingOnLookupTables2", sqlParameter);
		return customFieldDataSet;
	}

	public LookupTableMultiLangDataSet ReadLocalAndEnterpriseLookupTableInfoByUIDs(ISet<Guid> ltUids, ISet<Guid> structureUids, Guid projectUid)
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@lt_uids", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@structure_uids", DAL.SubDal.IEnumerableToSqlDataRecords(structureUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		lookupTableMultiLangDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableMultiLangDataSet, new string[3] { "LookupTables", "LookupTableMaskStructures", "LookupTableStructures" }, "MSP_ReadLocalAndEnterpriseLookupTableInfoByUIDs", sqlParameter, sqlParameter2, sqlParameter3);
		return lookupTableMultiLangDataSet;
	}

	public BatchResultForQuery<LookupTableMultiLangDataSet> ReadLocalAndEnterpriseLookupTableInfoByUIDs(ISqlBatchRequest batch, ISet<Guid> ltUids, ISet<Guid> structureUids, Guid projectUid, Action<BatchResultForQuery<LookupTableMultiLangDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@lt_uids", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@structure_uids", DAL.SubDal.IEnumerableToSqlDataRecords(structureUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@project_uid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[3] { "LookupTables", "LookupTableMaskStructures", "LookupTableStructures" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ReadLocalAndEnterpriseLookupTableInfoByUIDs", sqlParameter, sqlParameter2, sqlParameter3);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<LookupTableMultiLangDataSet>, LookupTableMultiLangDataSet>(command, tableNames, callback);
	}

	public LookupTableMultiLangDataSet ReadLookupTableInfoByUids(ISet<Guid> ltUids, ISet<Guid> structureUids)
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@lt_uids", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@structure_uids", DAL.SubDal.IEnumerableToSqlDataRecords(structureUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		lookupTableMultiLangDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableMultiLangDataSet, new string[3] { "LookupTables", "LookupTableMaskStructures", "LookupTableStructures" }, "MSP_ReadLookupTableInfoByUIDs_2", sqlParameter, sqlParameter2);
		return lookupTableMultiLangDataSet;
	}

	public BatchResultForQuery<LookupTableMultiLangDataSet> ReadLookupTableInfoByUids(ISqlBatchRequest batch, ISet<Guid> ltUids, ISet<Guid> structureUids, Action<BatchResultForQuery<LookupTableMultiLangDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@lt_uids", DAL.SubDal.IEnumerableToSqlDataRecords(ltUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@structure_uids", DAL.SubDal.IEnumerableToSqlDataRecords(structureUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[3] { "LookupTables", "LookupTableMaskStructures", "LookupTableStructures" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ReadLookupTableInfoByUIDs_2", sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<LookupTableMultiLangDataSet>, LookupTableMultiLangDataSet>(command, tableNames, callback);
	}

	public LookupTableMultiLangDataSet ReadLookupTablesByUID(string uidList, string structUidList)
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@struct_uid_list", structUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		lookupTableMultiLangDataSet.EnforceConstraints = false;
		FillTypedDataSet(lookupTableMultiLangDataSet, new string[6] { "LookupTables", "LookupTableStructures", "LookupTableValues", "LookupTableMaskStructures", "LookupTableMaskValues", "LookupTableLanguages" }, "MSP_ReadLookupTables_ByUID", sqlParameter, sqlParameter2);
		return lookupTableMultiLangDataSet;
	}

	public ReportingEntitiesListDataSet GetListOfAllLookupTables()
	{
		ReportingEntitiesListDataSet reportingEntitiesListDataSet = new ReportingEntitiesListDataSet();
		reportingEntitiesListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingEntitiesListDataSet, new string[1] { "ListOfEntities" }, "MSP_REPORTING_GET_LIST_OF_ALL_LOOKUP_TABLES");
		return reportingEntitiesListDataSet;
	}

	public ReportingLookupTableMetadataDataSet GetLookupTableReportingMetadata(Guid lookupTableUid)
	{
		ReportingLookupTableMetadataDataSet reportingLookupTableMetadataDataSet = new ReportingLookupTableMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingLookupTableMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingLookupTableMetadataDataSet, new string[1] { "LookupTableMetadata" }, "MSP_REPORTING_GET_LOOKUPTABLE_METADATA", sqlParameter);
		return reportingLookupTableMetadataDataSet;
	}

	public DataSet CheckOutLookupTables(Guid[] arrayToCheckOut, bool checkOnly)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkout_LookupTables", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckOut), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckOut.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@current_date", DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@check_only", checkOnly, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInLookupTables(Guid[] arrayToCheckIn, Guid spuid, bool force)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkin_LookupTables", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", spuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckIn), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckIn.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@force", force, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInLookupTables(Guid[] arrayToCheckIn, bool force)
	{
		return CheckInLookupTables(arrayToCheckIn, _dal.Context.ResId, force);
	}

	public DataSet VerifyCheckedOutLookupTables(Guid[] arrayToVerify)
	{
		return ExecuteStoredProcedureDataSet("MSP_VerifyCheckedOut_LookupTables", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToVerify), DbType.AnsiString, ParameterDirection.Input));
	}
}
