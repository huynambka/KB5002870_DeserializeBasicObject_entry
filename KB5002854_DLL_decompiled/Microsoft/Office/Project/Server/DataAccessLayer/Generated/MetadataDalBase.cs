using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class MetadataDalBase : DAL.SubDal
{
	[Serializable]
	private class ReadCustomFieldsForValidateCustomFieldDataSet : CustomFieldDataSet, ISerializable
	{
		public ReadCustomFieldsForValidateCustomFieldDataSet()
		{
			DataColumnCollection columns = base.CustomFields.Columns;
			columns.Remove("MD_PROP_IS_EDITABLE_IN_VISIBILITY");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CustomFieldDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadCustomFieldsBySecondaryGuidListCustomFieldDataSet : CustomFieldDataSet, ISerializable
	{
		public ReadCustomFieldsBySecondaryGuidListCustomFieldDataSet()
		{
			DataColumnCollection columns = base.CustomFields.Columns;
			columns.Remove("MOD_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(CustomFieldDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetReportingMetadataAttributeOlapSettingsReportingMetadataOlapSettingsDataSet : ReportingMetadataOlapSettingsDataSet, ISerializable
	{
		public GetReportingMetadataAttributeOlapSettingsReportingMetadataOlapSettingsDataSet()
		{
			DataColumnCollection columns = base.OlapSettings.Columns;
			columns.Remove("LookupTableUID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ReportingMetadataOlapSettingsDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal MetadataDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet GetEnterpriseCustomFieldGuids()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_CustomField_GetEnterpriseCustomFieldGuids");
		return dataSet;
	}

	public CustomFieldDataSet ReadAllCustomFields()
	{
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_Read_All");
		return customFieldDataSet;
	}

	public BatchResultForQuery<CustomFieldDataSet> ReadAllCustomFields(ISqlBatchRequest batch, Action<BatchResultForQuery<CustomFieldDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "CustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_CustomField_Read_All");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<CustomFieldDataSet>, CustomFieldDataSet>(command, tableNames, callback);
	}

	public CustomFieldDataSet ReadCustomFieldsByEntityUid(Guid entityUid)
	{
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@entity_uid", entityUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_Read_ByEntity", sqlParameter);
		return customFieldDataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsByProjectUIDList(ISet<Guid> projUids)
	{
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_Read_ByProjectUIDList", sqlParameter);
		return customFieldDataSet;
	}

	public BatchResultForQuery<CustomFieldDataSet> ReadCustomFieldsByProjectUIDList(ISqlBatchRequest batch, ISet<Guid> projUids, Action<BatchResultForQuery<CustomFieldDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@proj_uids", DAL.SubDal.IEnumerableToSqlDataRecords(projUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "CustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_CustomField_Read_ByProjectUIDList", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<CustomFieldDataSet>, CustomFieldDataSet>(command, tableNames, callback);
	}

	public CustomFieldDataSet ReadCustomFieldsByResourceUIDList(ISet<Guid> resUids)
	{
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_Read_ByResourceUIDList", sqlParameter);
		return customFieldDataSet;
	}

	public BatchResultForQuery<CustomFieldDataSet> ReadCustomFieldsByResourceUIDList(ISqlBatchRequest batch, ISet<Guid> resUids, Action<BatchResultForQuery<CustomFieldDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@res_uids", DAL.SubDal.IEnumerableToSqlDataRecords(resUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "CustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_CustomField_Read_ByResourceUIDList", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<CustomFieldDataSet>, CustomFieldDataSet>(command, tableNames, callback);
	}

	public CustomFieldDataSet ReadCustomFieldsByGuidList(ISet<Guid> uidList)
	{
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(uidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_Read2", sqlParameter);
		return customFieldDataSet;
	}

	public BatchResultForQuery<CustomFieldDataSet> ReadCustomFieldsByGuidList(ISqlBatchRequest batch, ISet<Guid> uidList, Action<BatchResultForQuery<CustomFieldDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(uidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		string[] tableNames = new string[1] { "CustomFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_CustomField_Read2", sqlParameter);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<CustomFieldDataSet>, CustomFieldDataSet>(command, tableNames, callback);
	}

	public CustomFieldDataSet ReadCustomFieldsForValidate(ISet<Guid> uidList, ISet<int> idList, Guid entityUid, ISet<Guid> entityPKs, ISet<Guid> cfUidList, Guid projUid)
	{
		CustomFieldDataSet customFieldDataSet = new ReadCustomFieldsForValidateCustomFieldDataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(uidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@id_list", DAL.SubDal.IEnumerableToSqlDataRecords(idList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@entity_uid", entityUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@entity_PKs", DAL.SubDal.IEnumerableToSqlDataRecords(entityPKs, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@cf_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(cfUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[3] { "CustomFields", "CustomFieldScope", "CustomFieldValues" }, "MSP_CustomField_ReadForValidate_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return customFieldDataSet;
	}

	public BatchResultForQuery<CustomFieldDataSet> ReadCustomFieldsForValidate(ISqlBatchRequest batch, ISet<Guid> uidList, ISet<int> idList, Guid entityUid, ISet<Guid> entityPKs, ISet<Guid> cfUidList, Guid projUid, Action<BatchResultForQuery<CustomFieldDataSet>> callback = null)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(uidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@id_list", DAL.SubDal.IEnumerableToSqlDataRecords(idList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@entity_uid", entityUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = CreateStoredProcedureTableParameter("@entity_PKs", DAL.SubDal.IEnumerableToSqlDataRecords(entityPKs, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter5 = CreateStoredProcedureTableParameter("@cf_uid_list", DAL.SubDal.IEnumerableToSqlDataRecords(cfUidList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[3] { "CustomFields", "CustomFieldScope", "CustomFieldValues" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_CustomField_ReadForValidate_2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<CustomFieldDataSet>, CustomFieldDataSet>(command, tableNames, callback);
	}

	public DataSet ReadOlapInformation(string uidList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_CustomField_ReadOlapInformation", sqlParameter);
		return dataSet;
	}

	public CustomFieldDataSet ReadCustomFieldsBySecondaryGuidList(string uidList)
	{
		CustomFieldDataSet customFieldDataSet = new ReadCustomFieldsBySecondaryGuidListCustomFieldDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		customFieldDataSet.EnforceConstraints = false;
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_CustomField_ReadSecondary", sqlParameter);
		return customFieldDataSet;
	}

	public DataSet GetCustomFieldMetaDataCheckedOutByUser(Guid userUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@UserUID", userUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_USER_CUSTOM_FIELD_METADATA", sqlParameter);
		dataSet.Tables[0].TableName = "CustomFieldData";
		return dataSet;
	}

	public DataSet GetAllCustomFieldsMetadata()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_GetAllCustomFieldsMetadata");
		return dataSet;
	}

	public ReportingLookupTableMetadataDataSet GetAllLookupTablesMetadata()
	{
		ReportingLookupTableMetadataDataSet reportingLookupTableMetadataDataSet = new ReportingLookupTableMetadataDataSet();
		reportingLookupTableMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingLookupTableMetadataDataSet, new string[1] { "LookupTableMetadata" }, "MSP_GetAllLookupTablesMetadata");
		return reportingLookupTableMetadataDataSet;
	}

	public DataSet GetCustomFieldMetadata(Guid customFieldUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldUID", customFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_GetCustomFieldMetadata", sqlParameter);
		return dataSet;
	}

	public ReportingLookupTableMetadataDataSet GetLookupTableMetadata(Guid lookupTableUid)
	{
		ReportingLookupTableMetadataDataSet reportingLookupTableMetadataDataSet = new ReportingLookupTableMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingLookupTableMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingLookupTableMetadataDataSet, new string[1] { "LookupTableMetadata" }, "MSP_GetLookupTableMetadata", sqlParameter);
		return reportingLookupTableMetadataDataSet;
	}

	public ReportingWSSListItemAssociationDataSet GetReportingWSSListItemAssociations(Guid projectUid)
	{
		ReportingWSSListItemAssociationDataSet reportingWSSListItemAssociationDataSet = new ReportingWSSListItemAssociationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingWSSListItemAssociationDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingWSSListItemAssociationDataSet, new string[1] { "WSSListItemAssociationData" }, "MSP_GetReportingWSSListItemAssociations", sqlParameter);
		return reportingWSSListItemAssociationDataSet;
	}

	public ReportingCustomFieldMetadataDataSet GetAllCustomFieldsReportingMetadata()
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		reportingCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_REPORTING_GET_ALL_CUSTOM_FIELDS_METADATA");
		return reportingCustomFieldMetadataDataSet;
	}

	public ReportingCustomFieldMetadataDataSet GetCustomFieldReportingMetadata(Guid customFieldTypeGuid, bool retriveSecondaryCustomField)
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeGuid", customFieldTypeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RetriveSecondaryCustomField", retriveSecondaryCustomField, SqlDbType.Bit, ParameterDirection.Input);
		reportingCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_REPORTING_GET_CUSTOM_FIELD_METADATA", sqlParameter, sqlParameter2);
		return reportingCustomFieldMetadataDataSet;
	}

	public ReportingEntitiesListDataSet GetListOfAllPrimaryCustomFields()
	{
		ReportingEntitiesListDataSet reportingEntitiesListDataSet = new ReportingEntitiesListDataSet();
		reportingEntitiesListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingEntitiesListDataSet, new string[1] { "ListOfEntities" }, "MSP_REPORTING_GET_LIST_OF_ALL_PRIMARY_CUSTOM_FIELDS");
		return reportingEntitiesListDataSet;
	}

	public ReportingMetadataOlapSettingsDataSet GetReportingMetadataAttributeOlapSettings(Guid attributeTypeGuid)
	{
		ReportingMetadataOlapSettingsDataSet reportingMetadataOlapSettingsDataSet = new GetReportingMetadataAttributeOlapSettingsReportingMetadataOlapSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AttributeTypeGuid", attributeTypeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingMetadataOlapSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingMetadataOlapSettingsDataSet, new string[1] { "OlapSettings" }, "MSP_REPORTING_GET_METADATA_ATTRIBUTE_OLAP_SETTINGS", sqlParameter);
		return reportingMetadataOlapSettingsDataSet;
	}

	public ReportingTimesheetCustomFieldMetadataDataSet GetAllTimesheetCustomFieldMetadata()
	{
		ReportingTimesheetCustomFieldMetadataDataSet reportingTimesheetCustomFieldMetadataDataSet = new ReportingTimesheetCustomFieldMetadataDataSet();
		reportingTimesheetCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_REPORTING_TS_GetAllTimesheetCustomFieldMetadata");
		return reportingTimesheetCustomFieldMetadataDataSet;
	}

	public ReportingTimeByDayDataSet GetTimeData()
	{
		ReportingTimeByDayDataSet reportingTimeByDayDataSet = new ReportingTimeByDayDataSet();
		reportingTimeByDayDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimeByDayDataSet, new string[1] { "TimeByDay" }, "MSP_VAL_GetTimeData");
		return reportingTimeByDayDataSet;
	}

	public DataSet CheckOutCustomFields(Guid[] arrayToCheckOut, bool checkOnly)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkout_CustomFields", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckOut), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckOut.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@current_date", DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@check_only", checkOnly, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInCustomFields(Guid[] arrayToCheckIn, Guid spuid, bool force)
	{
		return ExecuteStoredProcedureDataSet("MSP_Checkin_CustomFields", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", spuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToCheckIn), DbType.AnsiString, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@item_count", arrayToCheckIn.Length, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@force", force, DbType.Boolean, ParameterDirection.Input));
	}

	public DataSet CheckInCustomFields(Guid[] arrayToCheckIn, bool force)
	{
		return CheckInCustomFields(arrayToCheckIn, _dal.Context.ResId, force);
	}

	public DataSet VerifyCheckedOutCustomFields(Guid[] arrayToVerify)
	{
		return ExecuteStoredProcedureDataSet("MSP_VerifyCheckedOut_CustomFields", DAL.SubDal.CreateStoredProcedureParameter("@user_res_uid", _dal.Context.ResId, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@uid_list", PSDBUtility.GuidArrayToCommaDelimitedString(arrayToVerify), DbType.AnsiString, ParameterDirection.Input));
	}
}
