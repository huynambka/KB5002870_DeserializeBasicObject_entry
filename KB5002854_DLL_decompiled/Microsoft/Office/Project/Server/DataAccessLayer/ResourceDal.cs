using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ResourceDal : ResourceDalBase
{
	public static readonly TableInfo _ResourcesUserAuthenticationTableInfo = new TableInfo("Resources", "MSP_RESOURCES", new ColumnInfo[4]
	{
		new ColumnInfo("WRES_ACCOUNT", ValidationType.SkipInternal),
		new ColumnInfo("WRES_CLAIMS_ACCOUNT", ValidationType.SkipInternal),
		new ColumnInfo("RES_IS_WINDOWS_USER", ValidationType.GeneralBoolValid),
		new ColumnInfo("WRES_AD_GUID", ValidationType.SkipInternal)
	}, new string[1] { "RES_UID" }, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ManageUsersAndGroups, hasShadowTable: false, hasTimestamps: true);

	private static readonly DataStoreEnum _resourceStore = DataStoreEnum.PublishedStore;

	private static TableInfo _resourcesTableInfo = InitResourcesTableInfo();

	private static TableInfo _resourcesTableInfoNew = InitResourcesTableInfoNew();

	private static TableInfo _resourcesTableInfoWithWinprojFields = new TableInfo("Resources", "MSP_RESOURCES", new string[25]
	{
		"RES_UID", "RES_TYPE", "RES_HAS_NOTES", "RES_CAN_LEVEL", "RES_ACCRUE_AT", "RES_WORKGROUP_MESSAGING", "RES_BOOKING_TYPE", "RES_NAME", "RES_INITIALS", "RES_PHONETICS",
		"RES_MATERIAL_LABEL", "RES_RTF_NOTES", "WRES_EMAIL", "WRES_LAST_CONNECT_DATE", "WRES_AD_GUID", "RES_HYPERLINK_FRIENDLY_NAME", "RES_HYPERLINK_ADDRESS", "RES_HYPERLINK_SUB_ADDRESS", "RES_CODE", "RES_GROUP",
		"RES_HIRE_DATE", "RES_TERMINATION_DATE", "RES_COST_CENTER", "RES_IS_TEAM", "RES_REQUIRES_ENGAGEMENTS"
	}, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _resCustomFieldsTableInfo = new TableInfo("ResourceCustomFields", "MSP_RES_CUSTOM_FIELD_VALUES", new string[13]
	{
		"CUSTOM_FIELD_UID", "RES_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "DUR_VALUE", "NUM_VALUE", "DUR_FMT", "DATE_VALUE",
		"CODE_VALUE", "TEXT_VALUE", "MOD_REV_COUNTER"
	}, new string[1] { "CUSTOM_FIELD_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _resAvailOnly = new TableInfo("Resources", "MSP_RESOURCES", new string[3] { "RES_UID", "RES_AVAILABILITY", "RES_MAX_UNITS" }, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _hireDateOnly = new TableInfo("MSP_RESOURCES", new string[2] { "RES_UID", "RES_HIRE_DATE" }, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _terminationDateOnly = new TableInfo("MSP_RESOURCES", new string[2] { "RES_UID", "RES_TERMINATION_DATE" }, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _resRatesOnly = new TableInfo("MSP_RESOURCES", new string[5] { "RES_UID", "RES_RATES_TABLE", "RES_STD_RATE", "RES_OVT_RATE", "RES_COST_PER_USE" }, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _currentRevisionCounter = new TableInfo("MSP_RESOURCES", new string[4] { "RES_UID", "RES_CURRENT_REV_COUNTER", "RES_CURRENT_REV_RANK", "MOD_REV_COUNTER" }, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal ResourceDal(DAL dal)
		: base(dal, _resourceStore)
	{
	}

	internal ResourceDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	private static TableInfo InitResourcesTableInfo()
	{
		TableInfo tableInfo = new TableInfo("Resources", "MSP_RESOURCES", new string[32]
		{
			"RES_UID", "RES_TYPE", "RES_HAS_NOTES", "RES_CAN_LEVEL", "RES_ACCRUE_AT", "RES_WORKGROUP_MESSAGING", "RES_BOOKING_TYPE", "RES_NAME", "RES_INITIALS", "RES_PHONETICS",
			"RES_MATERIAL_LABEL", "RES_RTF_NOTES", "WRES_EMAIL", "WRES_EMAIL_LANGUAGE", "WRES_LAST_CONNECT_DATE", "WRES_AD_GUID", "RES_HYPERLINK_FRIENDLY_NAME", "RES_HYPERLINK_ADDRESS", "RES_HYPERLINK_SUB_ADDRESS", "RES_CODE",
			"RES_GROUP", "RES_EXTERNAL_ID", "RES_HIRE_DATE", "RES_TERMINATION_DATE", "RES_COST_CENTER", "RES_DEF_ASSN_OWNER", "RES_TIMESHEET_MGR_UID", "RES_IS_TEAM", "RES_EXCHANGE_SYNC", "RES_EXCHANGE_EWS_URL",
			"WRES_CLAIMS_ACCOUNT", "RES_CAL_OOF_EXCHANGE_SYNC"
		}, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);
		tableInfo.DeletesHandledElsewhere = true;
		return tableInfo;
	}

	private static TableInfo InitResourcesTableInfoNew()
	{
		TableInfo tableInfo = new TableInfo("Resources", "MSP_RESOURCES", new string[32]
		{
			"RES_UID", "RES_TYPE", "RES_HAS_NOTES", "RES_CAN_LEVEL", "RES_ACCRUE_AT", "RES_WORKGROUP_MESSAGING", "RES_BOOKING_TYPE", "RES_NAME", "RES_INITIALS", "RES_PHONETICS",
			"RES_MATERIAL_LABEL", "RES_RTF_NOTES", "WRES_EMAIL", "WRES_EMAIL_LANGUAGE", "WRES_LAST_CONNECT_DATE", "WRES_AD_GUID", "RES_HYPERLINK_FRIENDLY_NAME", "RES_HYPERLINK_ADDRESS", "RES_HYPERLINK_SUB_ADDRESS", "RES_CODE",
			"RES_GROUP", "RES_EXTERNAL_ID", "RES_HIRE_DATE", "RES_TERMINATION_DATE", "RES_COST_CENTER", "RES_DEF_ASSN_OWNER", "RES_TIMESHEET_MGR_UID", "RES_IS_TEAM", "RES_EXCHANGE_SYNC", "RES_EXCHANGE_EWS_URL",
			"RES_CAL_OOF_EXCHANGE_SYNC", "RES_REQUIRES_ENGAGEMENTS"
		}, new string[1] { "RES_UID" }, hasShadowTable: false, hasTimestamps: true);
		tableInfo.DeletesHandledElsewhere = true;
		return tableInfo;
	}

	public void WriteResourcesViaADONET(ResourceDataSet rds, bool isFromWinproj)
	{
		if (isFromWinproj)
		{
			UpdateDataTables(new TableInfo[2] { _resourcesTableInfoWithWinprojFields, _resCustomFieldsTableInfo }, rds);
		}
		else
		{
			UpdateDataTables(new TableInfo[2] { _resourcesTableInfoNew, _resCustomFieldsTableInfo }, rds);
		}
	}

	private static void SetAllRowsModified(DataTable dt)
	{
		for (int i = 0; i < dt.Rows.Count; i++)
		{
			dt.Rows[i].AcceptChanges();
			dt.Rows[i].SetModified();
		}
	}

	public void WriteAvailabilityAndRatesOnly(DataSet dsAvailabilityAndRates, DataSet independentHireDateMods, DataSet independentTerminationDateMods)
	{
		DataTable dataTable = dsAvailabilityAndRates.Tables["Rates"];
		if (dataTable != null)
		{
			SetAllRowsModified(dataTable);
			UpdateDataTable(_resRatesOnly, dataTable);
		}
		DataTable dataTable2 = dsAvailabilityAndRates.Tables["Availability"];
		if (dataTable2 != null)
		{
			SetAllRowsModified(dataTable2);
			UpdateDataTable(_resAvailOnly, dataTable2);
		}
		if (independentHireDateMods.Tables[0].Rows.Count > 0)
		{
			SetAllRowsModified(independentHireDateMods.Tables[0]);
			UpdateDataTable(_hireDateOnly, independentHireDateMods.Tables[0]);
		}
		if (independentTerminationDateMods.Tables[0].Rows.Count > 0)
		{
			SetAllRowsModified(independentTerminationDateMods.Tables[0]);
			UpdateDataTable(_terminationDateOnly, independentTerminationDateMods.Tables[0]);
		}
	}

	public void WriteCurrentRevisionCounter(DataTable currentRevisionCounterTable)
	{
		if (currentRevisionCounterTable.Rows.Count > 0)
		{
			SetAllRowsModified(currentRevisionCounterTable);
			UpdateDataTableIgnoreNullValues(_currentRevisionCounter, currentRevisionCounterTable, DataRowState.Modified);
		}
	}

	public DataSet AcquireNextRevisionCounter(string resources)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uids", resources, DbType.String, ParameterDirection.Input);
		return ExecuteStoredProcedureDataSet("MSP_COUNTER_AcquireNextEnterpriseResourceRevisionCounter", sqlParameter);
	}

	public bool IsHumanResource(Guid resUid, bool includeInactive)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_RESOURCE_IsHumanResource", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@include_inactive", includeInactive, DbType.Boolean, ParameterDirection.Input));
		return num == 1;
	}

	public bool ResUidIsInShadowTable(Guid resUid)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_RESOURCE_ResUidIsInShadowTable", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	public void UpdateAlternateResUniqueIdentifiers(List<ProjectModeVisibility.ResourceIdentifierUpdate> resourceIdentifierUpdates)
	{
		UpdateAlternateResUniqueIdentifiers(ToResIdentifierUpdateUdtRecord(resourceIdentifierUpdates));
	}

	private IEnumerable<ResIdentifierUpdateItemsUdtRecord> ToResIdentifierUpdateUdtRecord(List<ProjectModeVisibility.ResourceIdentifierUpdate> resourceIdentifierUpdates)
	{
		ResIdentifierUpdateItemsUdtRecord resIdentifierUdtRecord = new ResIdentifierUpdateItemsUdtRecord();
		foreach (ProjectModeVisibility.ResourceIdentifierUpdate update in resourceIdentifierUpdates)
		{
			resIdentifierUdtRecord.RES_UID = update.RES_UID;
			resIdentifierUdtRecord.RES_IDENTIFIER = update.RES_IDENTIFIER;
			yield return resIdentifierUdtRecord;
		}
	}

	public void UpdateUserAuthorizations(ResourceAuthorizationDataSet user)
	{
		UpdateDataTable(_ResourcesUserAuthenticationTableInfo, user.Resources);
	}

	public void ActivateResources(Guid[] resUids)
	{
		if (resUids.Length > 0)
		{
			ActivateResources(DAL.SubDal.GuidArrayToDbStringList(resUids));
		}
	}

	public void DeactivateResources(Guid[] resUids)
	{
		if (resUids.Length > 0)
		{
			DeactivateResources(DAL.SubDal.GuidArrayToDbStringList(resUids));
		}
	}

	public ResourceDataSet ReadMatchingResourceInfo(Guid? res_uid, string res_name)
	{
		ResourceDataSet resourceDataSet = null;
		resourceDataSet = new ResourceDataSet();
		FillTypedDataSet(resourceDataSet, new string[1] { "Resources" }, "MSP_ReadMatchingResourceInfo", DAL.SubDal.CreateStoredProcedureParameter("@res_uid", res_uid.HasValue ? ((object)res_uid.Value) : DBNull.Value, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@res_name", res_name, DbType.String, ParameterDirection.Input));
		return resourceDataSet;
	}

	public bool IsAccountUnique(string ntAccount, Guid uid)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_RESOURCE_IsAccountUnique", DAL.SubDal.CreateStoredProcedureParameter("@claim", ntAccount, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@id", uid, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	public bool IsAdGuidUnique(Guid adGuid, Guid uid)
	{
		int num = ExecuteStoredProcedureReturnVal("MSP_RESOURCE_IsAdGuidUnique", DAL.SubDal.CreateStoredProcedureParameter("@adGuid", adGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@id", uid, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	internal bool ResourceExists(Guid resourceUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ResourceExists", false, SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_REPORTING_RESOURCE_EXISTS", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public void GetCustomFieldDataValuesTyped(Guid resourceUid, NonTimephasedResourceData data)
	{
		ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("Resource:GetCustomFieldDataValuesTyped");
		BatchResultForQuery<ReportingCustomFieldCodeDataSet> batchResultForQuery = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldCodeDataSet>, ReportingCustomFieldCodeDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_RESOURCE_CF_CODE_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldCodeData" });
		BatchResultForQuery<ReportingCustomFieldDateTimeDataSet> batchResultForQuery2 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldDateTimeDataSet>, ReportingCustomFieldDateTimeDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_RESOURCE_CF_DATE_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldDateTimeData" });
		BatchResultForQuery<ReportingCustomFieldDecimalDataSet> batchResultForQuery3 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldDecimalDataSet>, ReportingCustomFieldDecimalDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_RESOURCE_CF_DURATION_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldDecimalData" });
		BatchResultForQuery<ReportingCustomFieldBooleanDataSet> batchResultForQuery4 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldBooleanDataSet>, ReportingCustomFieldBooleanDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_RESOURCE_CF_FLAG_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldBooleanData" });
		BatchResultForQuery<ReportingCustomFieldDecimalDataSet> batchResultForQuery5 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldDecimalDataSet>, ReportingCustomFieldDecimalDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_RESOURCE_CF_NUMBER_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldDecimalData" });
		BatchResultForQuery<ReportingCustomFieldStringDataSet> batchResultForQuery6 = sqlBatchRequest.RequestExecuteTypedDataSet<BatchResultForQuery<ReportingCustomFieldStringDataSet>, ReportingCustomFieldStringDataSet>(CreateStoredProcedureCommand("MSP_REPORTING_GET_RESOURCE_CF_TEXT_VALUES", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, DbType.Guid, ParameterDirection.Input)), new string[1] { "CustomFieldStringData" });
		sqlBatchRequest.ProcessRequests();
		data.m_customFieldValuesCode = batchResultForQuery.DataSet;
		data.m_customFieldValuesDate = batchResultForQuery2.DataSet;
		data.m_customFieldValuesDuration = batchResultForQuery3.DataSet;
		data.m_customFieldValuesFlag = batchResultForQuery4.DataSet;
		data.m_customFieldValuesNumber = batchResultForQuery5.DataSet;
		data.m_customFieldValuesText = batchResultForQuery6.DataSet;
	}

	public virtual void GetResourceReportingDataTyped(Guid ResourceUID, ReportingResourceDataSet resourceDataset)
	{
		FillTypedDataSet(resourceDataset, new string[1] { "ResourceData" }, "MSP_REPORTING_GET_RESOURCE_DATA", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", ResourceUID, DbType.Guid, ParameterDirection.Input));
	}

	public void ReadUsersAndResourcesForAdSync(out ResourceAuthorizationDataSet users, out ResourceDataSet resources)
	{
		users = new ResourceAuthorizationDataSet();
		users.Resources.Columns.Add("RES_NAME", typeof(string));
		users.Resources.Columns.Add("RES_TYPE", typeof(int));
		users.Resources.Columns.Add("WRES_CLAIMS_ACCOUNT", typeof(string));
		users.Resources.Columns.Add("WRES_EMAIL", typeof(string));
		for (int num = users.Tables.Count - 1; num >= 0; num--)
		{
			if (users.Tables[num] != users.Resources)
			{
				users.Tables.RemoveAt(num);
			}
		}
		resources = _dal.Operational.Resource.ReadUsersAndResourcesForAdSync();
		resources.Resources.Columns.Add(resources.Resources.RES_IS_WINDOWS_USERColumn);
		resources.Resources.Columns.Add(resources.Resources.RES_EXCHANGE_SYNCColumn);
		resources.Resources.Columns.Add(resources.Resources.RES_EXCHANGE_EWS_URLColumn);
		resources.Resources.Columns.Add(resources.Resources.RES_CAL_OOF_EXCHANGE_SYNCColumn);
		resources.Resources.Columns.Add(resources.Resources.RES_NOTESColumn);
		resources.Resources.Columns.Add(resources.Resources.BaseCalendarUniqueIdColumn);
		resources.Resources.WRES_ACCOUNTColumn.ReadOnly = false;
		foreach (ResourceDataSet.ResourcesRow resource in resources.Resources)
		{
			ResourceAuthorizationDataSet.ResourcesRow resourcesRow2 = users.Resources.NewResourcesRow();
			resourcesRow2["RES_UID"] = resource["RES_UID"];
			resourcesRow2["RES_NAME"] = resource["RES_NAME"];
			resourcesRow2["RES_TYPE"] = resource["RES_TYPE"];
			resourcesRow2["WRES_ACCOUNT"] = resource["WRES_ACCOUNT"];
			resourcesRow2["WRES_CLAIMS_ACCOUNT"] = resource["WRES_CLAIMS_ACCOUNT"];
			resourcesRow2["WRES_EMAIL"] = resource["WRES_EMAIL"];
			resourcesRow2["WRES_AD_GUID"] = resource["WRES_AD_GUID"];
			users.Resources.AddResourcesRow(resourcesRow2);
			resource.SetField<string>("WRES_ACCOUNT", null);
		}
		resources.Resources.Columns.Remove("WRES_CLAIMS_ACCOUNT");
		resources.Resources.Columns.Remove("WRES_AD_GUID");
		resources.Resources.WRES_ACCOUNTColumn.ReadOnly = true;
		users.AcceptChanges();
		resources.AcceptChanges();
	}

	public void DeleteResources_Published(List<ResourceDeletionInfo> resources, bool bKeepUser)
	{
		DeleteResources_Published(ToResourceDeletionInfoUdtEnumerable(resources), bKeepUser);
	}

	private IEnumerable<ResourceDeletionInfoUdtRecord> ToResourceDeletionInfoUdtEnumerable(List<ResourceDeletionInfo> resources)
	{
		foreach (ResourceDeletionInfo resourceDeletionInfo in resources)
		{
			yield return new ResourceDeletionInfoUdtRecord
			{
				RES_UID = resourceDeletionInfo.RES_UID,
				DELETED_REV_COUNTER = resourceDeletionInfo.DELETED_REV_COUNTER
			};
		}
	}

	public bool DeleteCustomFieldValuesForDeletedResourceCustomFields(Guid resUID, int DELETED_REV_COUNTER, DateTime DELETED_DATE)
	{
		int num = 0;
		num = ExecuteStoredProcedureReturnVal("MSP_RESOURCE_DELETE_CUSTOM_FIELD_VALUES_FOR_DELETED_RES_CUSTOM_FIELDS", DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DELETED_REV_COUNTER", DELETED_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@DELETED_DATE", DELETED_DATE, DbType.DateTime, ParameterDirection.Input));
		return num == 1;
	}

	public List<ProjectResourceCalendarInfoUdtRecord> GetResourceCalendarInfoForAllProjects(Guid resourceUid)
	{
		DataSet resourceCalInfoForAllProjects = GetResourceCalInfoForAllProjects(resourceUid);
		IList<ProjectResourceCalendarInfoUdtRecord> collection = ProjectResourceCalendarInfoUdtRecord.FromTable(resourceCalInfoForAllProjects.Tables["CAL_INFO"], new string[0]);
		return new List<ProjectResourceCalendarInfoUdtRecord>(collection);
	}
}
