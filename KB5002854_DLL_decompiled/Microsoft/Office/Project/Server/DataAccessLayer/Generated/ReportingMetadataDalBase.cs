using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingMetadataDalBase : DAL.SubDal
{
	[Serializable]
	private class GetMetadataAttributeOlapSettingsReportingMetadataOlapSettingsDataSet : ReportingMetadataOlapSettingsDataSet, ISerializable
	{
		public GetMetadataAttributeOlapSettingsReportingMetadataOlapSettingsDataSet()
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

	internal ReportingMetadataDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public int CreateDynamicEpmOlapViews(Guid olapDatabaseId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@olapDatabaseId", olapDatabaseId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Create_LocalizedOlapViews", sqlParameter, sqlParameter2);
		return (int)sqlParameter2.Value;
	}

	public int CreateEpmFlagLookupTableDynamicOlapView(Guid olapDatabaseId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@olapDatabaseId", olapDatabaseId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Create_MSP_EpmFlagLookupTable_OlapView_OlapdatabaseUid", sqlParameter, sqlParameter2);
		return (int)sqlParameter2.Value;
	}

	public int CreateTimeByDayDynamicOlapView(Guid olapDatabaseId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@olapDatabaseId", olapDatabaseId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Create_MSP_TimeByDay_OlapView_OlapdatabaseUid", sqlParameter, sqlParameter2);
		return (int)sqlParameter2.Value;
	}

	public int AddCustomField(Guid entityTypeUid, Guid customFieldTypeUid, Guid secondaryCustomFieldTypeUid, string customFieldName, byte customFieldType, string lookupTableUid, bool customFieldHasWeights, bool assignmentRollDown, bool customFieldIsMultiValueEnabled, DateTime createdDate, DateTime modificationDate, Guid timesheetPrimaryCustomFieldTypeUid, byte timesheetCustomFieldOrigin, bool createUserViews)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", entityTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@SecondaryCustomFieldTypeUID", secondaryCustomFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldName", customFieldName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldType", customFieldType, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldHasWeights", customFieldHasWeights, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@AssignmentRollDown", assignmentRollDown, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldIsMultiValueEnabled", customFieldIsMultiValueEnabled, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@CreatedDate", createdDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetPrimaryCustomFieldTypeUID", timesheetPrimaryCustomFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter13 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetCustomFieldOrigin", timesheetCustomFieldOrigin, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter14 = DAL.SubDal.CreateStoredProcedureParameter("@CreateUserViews", createUserViews, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter15 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_AddCustomField2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12, sqlParameter13, sqlParameter14, sqlParameter15);
		return (int)sqlParameter15.Value;
	}

	public int AddLookupTable(Guid lookupTableUid, string lookupTableName, bool hasNoHierarchy, byte memberType, bool createUserViews, out string viewName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableName", lookupTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@HasNoHierarchy", hasNoHierarchy, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MemberType", memberType, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@CreateUserViews", createUserViews, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@ViewName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_AddLookupTable2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		viewName = (string)sqlParameter6.Value;
		return (int)sqlParameter7.Value;
	}

	public int AlterCustomFieldName(Guid customFieldTypeUid, string customFieldName, DateTime modificationDate, bool createUserViews)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldName", customFieldName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CreateUserViews", createUserViews, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_AlterCustomFieldName2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return (int)sqlParameter5.Value;
	}

	public int AlterCustomFieldSwitchToMultiValue(Guid customFieldTypeUid, DateTime modificationDate, bool createUserViews)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ModificationDate", modificationDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CreateUserViews", createUserViews, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_AlterCustomFieldSwitchToMultiValue2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return (int)sqlParameter4.Value;
	}

	public int AlterLookupTable(Guid lookupTableUid, string lookupTableName, bool hasNoHierarchy, byte memberType, bool createUserViews, out string viewName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableName", lookupTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@HasNoHierarchy", hasNoHierarchy, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@MemberType", memberType, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@CreateUserViews", createUserViews, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@ViewName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_AlterLookupTable2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		viewName = (string)sqlParameter6.Value;
		return (int)sqlParameter7.Value;
	}

	public int CheckReportingViews()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_CheckReportingViews", sqlParameter);
		return (int)sqlParameter.Value;
	}

	public int DeleteDynamicOlapLookupTableViews(Guid olapDatabaseUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUid", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteDynamicOlapLookupTableViews", sqlParameter, sqlParameter2);
		return (int)sqlParameter2.Value;
	}

	public int GenerateDynamicOlapLookupTableViews(Guid olapDatabaseUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseUid", olapDatabaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GenerateDynamicOlapLookupTableViews", sqlParameter, sqlParameter2);
		return (int)sqlParameter2.Value;
	}

	public bool GenerateLookupTableView(string lookupTableName, bool hasNoHierarchy, out string viewName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableName", lookupTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@HasNoHierarchy", hasNoHierarchy, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ViewName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@Result", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GenerateLookupTableView", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		viewName = (string)sqlParameter3.Value;
		return (bool)sqlParameter4.Value;
	}

	public DataSet GetAllColumnPoolTables()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_EPM_GetAllColumnPoolTables");
		return dataSet;
	}

	public BatchResultForQuery<DataSet> GetAllColumnPoolTables(ISqlBatchRequest batch, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		using SqlCommand command = CreateStoredProcedureCommand("MSP_EPM_GetAllColumnPoolTables");
		return batch.RequestExecuteDataSet(command, null, null, callback);
	}

	public string GetAvailableCPTable(Guid entityTypeUid, string columnPoolTableType)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", entityTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ColumnPoolTableType", columnPoolTableType, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ColumnPoolTableName", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetAvailableCPTable", sqlParameter, sqlParameter2, sqlParameter3);
		return sqlParameter3.Value as string;
	}

	public ReportingCustomFieldMetadataDataSet GetAllCustomFieldMetadata()
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		reportingCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_Epm_GetReportingAllCustomFieldMetadata");
		return reportingCustomFieldMetadataDataSet;
	}

	public ReportingCustomFieldMetadataDataSet GetCustomFieldMetadata(Guid customFieldTypeUid)
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_Epm_GetReportingCustomFieldMetadata", sqlParameter);
		return reportingCustomFieldMetadataDataSet;
	}

	public int GetSiteCollectionCount()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@Count", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetSiteCollectionCount", sqlParameter);
		return (int)sqlParameter.Value;
	}

	[DAL.BuildVersionClassReference(typeof(RepairReportingViewsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public int RepairReportingViews_Obsolete()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_RepairReportingViews", sqlParameter);
		return (int)sqlParameter.Value;
	}

	public int RepairReportingViews2()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_RepairReportingViews2", sqlParameter);
		return (int)sqlParameter.Value;
	}

	public void EpmRefreshCompleted(int refreshStatus)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RefreshStatus", refreshStatus, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_EpmRefreshModeCompleted", sqlParameter);
	}

	public void EpmRefreshModeStarted(bool refreshLockOnErrors)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RefreshLockOnErrors", refreshLockOnErrors, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_EpmRefreshModeStarted", sqlParameter);
	}

	public IProjectServerDataReader GetColumnInfoList(string databaseTableName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DatabaseTableName", databaseTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_GetColumnInfoList", sqlParameter);
	}

	public ReportingMetadataOlapSettingsDataSet GetMetadataAttributeOlapSettings(Guid attributeTypeGuid)
	{
		ReportingMetadataOlapSettingsDataSet reportingMetadataOlapSettingsDataSet = new GetMetadataAttributeOlapSettingsReportingMetadataOlapSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AttributeTypeGuid", attributeTypeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingMetadataOlapSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingMetadataOlapSettingsDataSet, new string[1] { "OlapSettings" }, "MSP_GetMetadataAttributeOlapSettings", sqlParameter);
		return reportingMetadataOlapSettingsDataSet;
	}

	public void RefreshModeCompleted(Guid adminItemTypeUid, int refreshStatus)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AdminItemTypeUID", adminItemTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RefreshStatus", refreshStatus, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RefreshModeCompleted", sqlParameter, sqlParameter2);
	}

	public void RefreshModeStarted(Guid adminItemTypeUid, bool lockOnErrors)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@AdminItemTypeUID", adminItemTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@LockOnErrors", lockOnErrors, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_RefreshModeStarted", sqlParameter, sqlParameter2);
	}

	public void TimesheetRefreshCompleted(int refreshStatus)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RefreshStatus", refreshStatus, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TimesheetRefreshModeCompleted", sqlParameter);
	}

	public void TimesheetRefreshModeStarted(bool refreshLockOnErrors)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RefreshLockOnErrors", refreshLockOnErrors, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TimesheetRefreshModeStarted", sqlParameter);
	}

	public ReportingCustomFieldMetadataDataSet GetTimesheetCustomFieldMetadata(Guid timesheetCustomFieldUid)
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetCustomFieldUID", timesheetCustomFieldUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_TS_GetTimesheetCustomFieldMetadata", sqlParameter);
		return reportingCustomFieldMetadataDataSet;
	}

	public ReportingCustomFieldMetadataDataSet GetAllTimesheetCustomFieldMetadata()
	{
		ReportingCustomFieldMetadataDataSet reportingCustomFieldMetadataDataSet = new ReportingCustomFieldMetadataDataSet();
		reportingCustomFieldMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldMetadataDataSet, new string[1] { "CustomFieldMetadata" }, "MSP_TS_GetTimesheetCustomFieldsMetadata");
		return reportingCustomFieldMetadataDataSet;
	}

	public void WssRefreshCompleted(int refreshStatus)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RefreshStatus", refreshStatus, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WssRefreshModeCompleted", sqlParameter);
	}

	public void WssRefreshModeStarted(bool refreshLockOnErrors)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RefreshLockOnErrors", refreshLockOnErrors, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WssRefreshModeStarted", sqlParameter);
	}
}
