using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingTimesheetDal : ReportingTimesheetDalBase
{
	internal class DimensionItem
	{
		private Guid? m_elementUid;

		private string m_elementName;

		private DateTime m_elementCreatedDate;

		internal Guid? ElementUid => m_elementUid;

		internal string ElementName => m_elementName;

		internal DateTime ElementCreatedDate => m_elementCreatedDate;

		internal DimensionItem(Guid? elementUid, string elementName, DateTime elementCreatedDate)
		{
			m_elementUid = elementUid;
			m_elementName = elementName;
			m_elementCreatedDate = elementCreatedDate;
		}

		public override bool Equals(object obj)
		{
			if (obj is DimensionItem)
			{
				return this == (DimensionItem)obj;
			}
			return false;
		}

		public static bool operator !=(DimensionItem d1, DimensionItem d2)
		{
			return !(d1 == d2);
		}

		public static bool operator ==(DimensionItem d1, DimensionItem d2)
		{
			if (object.ReferenceEquals(d1, d2))
			{
				return true;
			}
			if ((object)d1 == null || (object)d2 == null)
			{
				return false;
			}
			if (object.Equals(d1.ElementUid, d2.ElementUid) && object.Equals(d1.ElementName, d2.ElementName))
			{
				return d1.m_elementCreatedDate == d2.m_elementCreatedDate;
			}
			return false;
		}

		public override int GetHashCode()
		{
			int num = 0;
			num = ((m_elementName != null) ? (num ^ m_elementName.GetHashCode()) : num);
			num = (m_elementUid.HasValue ? (num ^ m_elementUid.GetHashCode()) : num);
			return num ^ m_elementCreatedDate.GetHashCode();
		}
	}

	internal ReportingTimesheetDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingTimesheetDal can only be created on Reporting Store. This is a request to create ReportingTimesheetDal on " + store);
		}
	}

	public void TimesheetSave(Guid timesheetUid, ReportingTimesheetSaveDataSet timesheetSaveDataset, TimesheetCustomFieldData timesheetCustomFieldData, ReportingTimesheetCustomFieldMetadataDataSet timesheetCustomFieldsMetadataData, out bool refreshTimesheetLineUserView)
	{
		List<Guid> failedTimesheetCF;
		Dictionary<Guid, Guid> timesheetCustomFieldMappingUidList = EnsureHostingForCustomFields(timesheetCustomFieldsMetadataData, out refreshTimesheetLineUserView, out failedTimesheetCF);
		RemoveFailedGuidsFromTimesheetData(timesheetCustomFieldData, failedTimesheetCF);
		CorrectCustomFieldUidInTimesheetData(timesheetCustomFieldData, timesheetCustomFieldMappingUidList);
		ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("TimesheetSavePrepareDimensions");
		PrepareDimension(sqlBatchRequest, timesheetSaveDataset.TimesheetLineData, "MSP_TS_GetProjectEntry", "ProjectUID", timesheetSaveDataset.TimesheetLineData.ProjectUIDColumn.Ordinal, "ProjectName", timesheetSaveDataset.TimesheetLineData.ProjectNameColumn.Ordinal, "RequestCreatedDate", timesheetSaveDataset.TimesheetLineData.CreatedDateColumn.Ordinal, "ProjectNameUID");
		PrepareDimension(sqlBatchRequest, timesheetSaveDataset.TimesheetLineData, "MSP_TS_GetTaskEntry", "TaskUID", timesheetSaveDataset.TimesheetLineData.TaskUIDColumn.Ordinal, "TaskName", timesheetSaveDataset.TimesheetLineData.TaskNameColumn.Ordinal, "RequestCreatedDate", timesheetSaveDataset.TimesheetLineData.CreatedDateColumn.Ordinal, "TaskNameUID");
		PrepareDimension(sqlBatchRequest, timesheetSaveDataset.TimesheetData, "MSP_TS_GetResourceEntry", "ResourceUID", timesheetSaveDataset.TimesheetData.OwnerResourceUIDColumn.Ordinal, "ResourceName", timesheetSaveDataset.TimesheetData.OwnerResourceNameColumn.Ordinal, "RequestCreatedDate", timesheetSaveDataset.TimesheetData.CreatedDateColumn.Ordinal, "ResourceNameUID");
		PrepareDimension(sqlBatchRequest, timesheetSaveDataset.TimesheetActualsData, "MSP_TS_GetResourceEntry", "ResourceUID", timesheetSaveDataset.TimesheetActualsData.SubmitterResourceUIDColumn.Ordinal, "ResourceName", timesheetSaveDataset.TimesheetActualsData.SubmitterResourceNameColumn.Ordinal, "RequestCreatedDate", timesheetSaveDataset.TimesheetActualsData.CreatedDateColumn.Ordinal, "ResourceNameUID");
		PrepareDimension(sqlBatchRequest, timesheetSaveDataset.TimesheetLineData, "MSP_TS_GetResourceEntry", "ResourceUID", timesheetSaveDataset.TimesheetLineData.ApproverResourceUIDColumn.Ordinal, "ResourceName", timesheetSaveDataset.TimesheetLineData.ApproverResourceNameColumn.Ordinal, "RequestCreatedDate", timesheetSaveDataset.TimesheetLineData.CreatedDateColumn.Ordinal, "ResourceNameUID");
		sqlBatchRequest.ProcessRequests();
		TransferTimesheetSaveData(timesheetUid, timesheetSaveDataset, timesheetCustomFieldData);
	}

	private Dictionary<Guid, Guid> EnsureHostingForCustomFields(ReportingTimesheetCustomFieldMetadataDataSet timesheetCustomFieldsMetadataData, out bool refreshTimesheetLineUserView, out List<Guid> failedTimesheetCF)
	{
		ReportingMetadataDal reportingMetadata = _dal.Reporting.ReportingMetadata;
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		try
		{
			refreshTimesheetLineUserView = false;
			failedTimesheetCF = new List<Guid>();
			using DAL.IAppLockScope appLockScope = _dal.GetAppLockScope();
			_dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Metadata, DAL.AppLockMode.Shared);
			foreach (ReportingTimesheetCustomFieldMetadataDataSet.CustomFieldMetadataRow row in timesheetCustomFieldsMetadataData.CustomFieldMetadata.Rows)
			{
				Guid timesheetCustomFieldTypeUid;
				bool timesheetCustomFieldAlreadyExists;
				try
				{
					reportingMetadata.SetTimesheetCustomFieldMetadata(row, out timesheetCustomFieldTypeUid, out timesheetCustomFieldAlreadyExists);
				}
				catch (SqlException ex)
				{
					bool flag = false;
					foreach (SqlError error in ex.Errors)
					{
						if (string.Compare(error.Message, "CPMaxCapacityReached", StringComparison.OrdinalIgnoreCase) == 0)
						{
							_dal.Context.Error.SendTraceTag(3147730u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "Cannot save more TimeSheet Custom Fields. Max Capacity reached. Exception : {0}", error);
							failedTimesheetCF.Add(row.CustomFieldTypeUID);
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
					throw;
				}
				if (!timesheetCustomFieldAlreadyExists)
				{
					refreshTimesheetLineUserView = true;
				}
				dictionary.Add(row.CustomFieldTypeUID, timesheetCustomFieldTypeUid);
			}
			_dal.CommitTransaction();
			return dictionary;
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	private void RemoveFailedGuidsFromTimesheetData(TimesheetCustomFieldData customFieldValuesData, List<Guid> failedTimesheetGuids)
	{
		if (failedTimesheetGuids != null && failedTimesheetGuids.Count != 0)
		{
			RemoveFailedGuidsFromTimesheetData(customFieldValuesData.CustomFieldValuesCode, failedTimesheetGuids);
			RemoveFailedGuidsFromTimesheetData(customFieldValuesData.CustomFieldValuesDate, failedTimesheetGuids);
			RemoveFailedGuidsFromTimesheetData(customFieldValuesData.CustomFieldValuesDuration, failedTimesheetGuids);
			RemoveFailedGuidsFromTimesheetData(customFieldValuesData.CustomFieldValuesFlag, failedTimesheetGuids);
			RemoveFailedGuidsFromTimesheetData(customFieldValuesData.CustomFieldValuesNumber, failedTimesheetGuids);
			RemoveFailedGuidsFromTimesheetData(customFieldValuesData.CustomFieldValuesText, failedTimesheetGuids);
		}
	}

	private void RemoveFailedGuidsFromTimesheetData(DataSet customFieldValuesDate, List<Guid> failedTimesheetGuids)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		List<DataRow> list = new List<DataRow>();
		if (customFieldValuesDate.Tables[0].Columns[2].ColumnName != "CustomFieldTypeUID")
		{
			throw new ReportException($"Invalid call to CorrectCustomFieldUidDataSet. Typed dataset '{customFieldValuesDate.DataSetName}' does not contain in column with index {2} the column [CustomFieldTypeUID]. Instead it contains column '{customFieldValuesDate.Tables[0].Columns[2].ColumnName}'");
		}
		for (int i = 0; i < customFieldValuesDate.Tables[0].Rows.Count; i++)
		{
			Guid item = (Guid)customFieldValuesDate.Tables[0].Rows[i][2];
			if (failedTimesheetGuids.Contains(item))
			{
				list.Add(customFieldValuesDate.Tables[0].Rows[i]);
			}
		}
		foreach (DataRow item2 in list)
		{
			customFieldValuesDate.Tables[0].Rows.Remove(item2);
		}
	}

	private void PrepareDimension(ISqlBatchRequest batchRequest, DataTable dataTable, string sprocName, string elementUidParameterName, int uidIndex, string elementNameParameterName, int nameIndex, string elementCreatedDateParameterName, int createdDateIndex, string elementNameUidParameterName)
	{
		HashSet<DimensionItem> hashSet = BuildDimensionList(dataTable, uidIndex, nameIndex, createdDateIndex);
		foreach (DimensionItem item in hashSet)
		{
			SqlParameter value = DAL.SubDal.CreateStoredProcedureParameter("@" + elementUidParameterName, item.ElementUid.HasValue ? ((object)item.ElementUid.Value) : DBNull.Value, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter value2 = DAL.SubDal.CreateStoredProcedureParameter("@" + elementNameParameterName, (item.ElementName != null) ? ((IConvertible)item.ElementName) : ((IConvertible)DBNull.Value), SqlDbType.NVarChar, 255, ParameterDirection.Input);
			SqlParameter value3 = DAL.SubDal.CreateStoredProcedureParameter("@" + elementCreatedDateParameterName, item.ElementCreatedDate, SqlDbType.DateTime, ParameterDirection.Input);
			SqlParameter value4 = DAL.SubDal.CreateStoredProcedureParameter("@" + elementNameUidParameterName, SqlDbType.UniqueIdentifier, ParameterDirection.Output);
			SqlCommand sqlCommand = CreateStoredProcedureCommand(sprocName);
			sqlCommand.Parameters.Add(value);
			sqlCommand.Parameters.Add(value2);
			sqlCommand.Parameters.Add(value3);
			sqlCommand.Parameters.Add(value4);
			batchRequest.RequestExecuteNonQuery(sqlCommand);
		}
	}

	internal static HashSet<DimensionItem> BuildDimensionList(DataTable dataTable, int uidIndex, int nameIndex, int createdDateIndex)
	{
		HashSet<DimensionItem> hashSet = new HashSet<DimensionItem>();
		foreach (DataRow row in dataTable.Rows)
		{
			DimensionItem item = new DimensionItem(row.Field<Guid?>(uidIndex), row.Field<string>(nameIndex), row.Field<DateTime>(createdDateIndex));
			hashSet.Add(item);
		}
		return hashSet;
	}

	internal void AddPeriodToTimesheetProject(Guid periodUid, string periodName)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodName", periodName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		int num = ExecuteStoredProcedureReturnVal("MSP_Epm_AddPeriodInTimesheetProject", sqlParameter, sqlParameter2);
		if (num != 0)
		{
			throw new ReportException("Stored Procedure MSP_Epm_AddPeriodInTimesheetProject failed. Return code = " + num);
		}
	}

	internal void SyncPeriodInTimesheetProject(Guid periodUid, string periodName)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodName", periodName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		int num = ExecuteStoredProcedureReturnVal("MSP_Epm_SyncPeriodInTimesheetProject", sqlParameter, sqlParameter2);
		if (num != 0)
		{
			throw new ReportException("Stored Procedure MSP_Epm_SyncPeriodInTimesheetProject failed. Return code = " + num);
		}
	}

	internal void DeletePeriodFromTimesheetProject(Guid periodUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeletePeriodFromTimesheetProject", sqlParameter);
	}

	internal bool GetTimesheetListForResource(Guid resourceUid, out ReportingEntitiesListDataSet timesheetUidListDataset)
	{
		timesheetUidListDataset = new ReportingEntitiesListDataSet();
		FillTypedDataSet(timesheetUidListDataset, new string[1] { "ListOfEntities" }, "MSP_TS_GetTimesheetListForResource", DAL.SubDal.CreateStoredProcedureParameter("@ResourceUID", resourceUid, DbType.Guid, ParameterDirection.Input));
		return timesheetUidListDataset.ListOfEntities.Rows.Count > 0;
	}

	internal void TransferTimesheetAssignments(Guid timesheetUid)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		_dal.Context.Error.SendTraceTag(895710261u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, $"[RDS] Transfer the working admin timesheet lines in the timesheet project. Timesheet UID: {timesheetUid}.");
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		int num = ExecuteStoredProcedureReturnVal("MSP_EpmSetTimesheetAdminAssignments2", sqlParameter);
		switch (num)
		{
		case 2:
			_dal.Context.Error.SendTraceTag(1718366824u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, $"[RDS] The owner resource of the timesheet with UID = {timesheetUid} doesn't exist in MSP_EpmResource table, so no assignments are created for it.");
			break;
		default:
			throw new ReportException("Stored Procedure MSP_EpmSetTimesheetAdminAssignments failed. Return code = " + num);
		case 0:
			break;
		}
	}

	private void TransferTimesheetSaveData(Guid timesheetUid, ReportingTimesheetSaveDataSet timesheetSaveDataset, TimesheetCustomFieldData timesheetCustomFieldData)
	{
		try
		{
			_dal.BeginTransaction();
			_dal.Reporting.ReportingCustomFieldValues.DeleteCustomFieldValuesForTimesheet(timesheetUid);
			SetTimesheet(timesheetSaveDataset.TimesheetData);
			SetTimesheetLines(timesheetSaveDataset.TimesheetLineData);
			SetTimesheetActuals(timesheetSaveDataset.TimesheetActualsData);
			SetTimesheetCustomFieldValues(timesheetUid, timesheetCustomFieldData);
			_dal.CommitTransaction();
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	private void SetTimesheet(ReportingTimesheetSaveDataSet.TimesheetDataDataTable timesheetDataTable)
	{
		ReportingTimesheetSaveDataSet.TimesheetDataRow timesheetDataRow = timesheetDataTable[0];
		if (TimesheetDal.IsModifiedDateDatabaseUpgradeInstalled(_dal))
		{
			SaveTimesheet2(timesheetDataRow.TimesheetUID, timesheetDataRow.TimesheetName, timesheetDataRow.CreatedDate, timesheetDataRow.ModifiedDate, timesheetDataRow.OwnerResourceUID, timesheetDataRow.OwnerResourceName, timesheetDataRow.LastStatusChangeResourceUID, timesheetDataRow.LastStatusChangeResourceName, timesheetDataRow.PeriodUID, timesheetDataRow.Comment, timesheetDataRow.TimesheetStatusID);
		}
		else
		{
			SaveTimesheet_Obsolete(timesheetDataRow.TimesheetUID, timesheetDataRow.TimesheetName, timesheetDataRow.CreatedDate, timesheetDataRow.OwnerResourceUID, timesheetDataRow.OwnerResourceName, timesheetDataRow.LastStatusChangeResourceUID, timesheetDataRow.LastStatusChangeResourceName, timesheetDataRow.PeriodUID, timesheetDataRow.Comment, timesheetDataRow.TimesheetStatusID);
		}
	}

	private void SetTimesheetLines(ReportingTimesheetSaveDataSet.TimesheetLineDataDataTable timesheetLineDataTable)
	{
		TransferDataTableUsingSproc(timesheetLineDataTable, "MSP_TS_SaveTimesheetLine");
	}

	private void SetTimesheetActuals(ReportingTimesheetSaveDataSet.TimesheetActualsDataDataTable timesheetActualsDataTable)
	{
		TransferDataTableUsingSproc(timesheetActualsDataTable, "MSP_TS_SaveTimesheetActuals2");
	}

	private static void CorrectCustomFieldUidInTimesheetData(TimesheetCustomFieldData timesheetCustomFieldData, Dictionary<Guid, Guid> timesheetCustomFieldMappingUidList)
	{
		CorrectCustomFieldUidDataSet(timesheetCustomFieldData.CustomFieldValuesCode, timesheetCustomFieldMappingUidList);
		CorrectCustomFieldUidDataSet(timesheetCustomFieldData.CustomFieldValuesDate, timesheetCustomFieldMappingUidList);
		CorrectCustomFieldUidDataSet(timesheetCustomFieldData.CustomFieldValuesDuration, timesheetCustomFieldMappingUidList);
		CorrectCustomFieldUidDataSet(timesheetCustomFieldData.CustomFieldValuesFlag, timesheetCustomFieldMappingUidList);
		CorrectCustomFieldUidDataSet(timesheetCustomFieldData.CustomFieldValuesNumber, timesheetCustomFieldMappingUidList);
		CorrectCustomFieldUidDataSet(timesheetCustomFieldData.CustomFieldValuesText, timesheetCustomFieldMappingUidList);
	}

	private static void CorrectCustomFieldUidDataSet(DataSet customFieldValuesDate, Dictionary<Guid, Guid> timesheetCustomFieldMappingUidList)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (customFieldValuesDate.Tables[0].Columns[2].ColumnName != "CustomFieldTypeUID")
		{
			throw new ReportException($"Invalid call to CorrectCustomFieldUidDataSet. Typed dataset '{customFieldValuesDate.DataSetName}' does not contain in column with index {2} the column [CustomFieldTypeUID]. Instead it contains column '{customFieldValuesDate.Tables[0].Columns[2].ColumnName}'");
		}
		for (int i = 0; i < customFieldValuesDate.Tables[0].Rows.Count; i++)
		{
			Guid key = (Guid)customFieldValuesDate.Tables[0].Rows[i][2];
			if (!timesheetCustomFieldMappingUidList.TryGetValue(key, out var value))
			{
				throw new ReportException("We detected a custom field value stored in pub DB in table MSP_TIMESHEET_CUSTOM_FIELD_VALUES that does not have the custom field described in table MSP_TIMESHEET_CUSTOM_FIELD_DEFINITION.");
			}
			customFieldValuesDate.Tables[0].Rows[i][2] = value;
		}
	}

	private void SetTimesheetCustomFieldValues(Guid timesheetUid, TimesheetCustomFieldData timesheetCustomFieldData)
	{
		ReportingCustomFieldValuesDal reportingCustomFieldValues = _dal.Reporting.ReportingCustomFieldValues;
		if (timesheetCustomFieldData.CustomFieldValuesCode.CustomFieldCodeData.Count > 0)
		{
			reportingCustomFieldValues.TransferCustomFieldCodeData(timesheetCustomFieldData.CustomFieldValuesCode);
		}
		if (timesheetCustomFieldData.CustomFieldValuesDate.CustomFieldDateTimeData.Count > 0)
		{
			reportingCustomFieldValues.TransferCustomFieldScalarData(timesheetCustomFieldData.CustomFieldValuesDate);
		}
		if (timesheetCustomFieldData.CustomFieldValuesDuration.CustomFieldDecimalData.Count > 0)
		{
			reportingCustomFieldValues.TransferCustomFieldScalarData(timesheetCustomFieldData.CustomFieldValuesDuration);
		}
		if (timesheetCustomFieldData.CustomFieldValuesFlag.CustomFieldBooleanData.Count > 0)
		{
			reportingCustomFieldValues.TransferCustomFieldScalarData(timesheetCustomFieldData.CustomFieldValuesFlag);
		}
		if (timesheetCustomFieldData.CustomFieldValuesNumber.CustomFieldDecimalData.Count > 0)
		{
			reportingCustomFieldValues.TransferCustomFieldScalarData(timesheetCustomFieldData.CustomFieldValuesNumber);
		}
		if (timesheetCustomFieldData.CustomFieldValuesText.CustomFieldStringData.Count > 0)
		{
			reportingCustomFieldValues.TransferCustomFieldScalarData(timesheetCustomFieldData.CustomFieldValuesText);
		}
	}

	public void TimesheetAdjust(Guid timesheetUid, ReportingTimesheetAdjustDataSet timesheetAdjustData, TimesheetCustomFieldData timesheetCustomFieldData, ReportingTimesheetCustomFieldMetadataDataSet timesheetCustomFieldsMetadataData, out bool refreshTimesheetLineUserView)
	{
		List<Guid> failedTimesheetCF;
		Dictionary<Guid, Guid> timesheetCustomFieldMappingUidList = EnsureHostingForCustomFields(timesheetCustomFieldsMetadataData, out refreshTimesheetLineUserView, out failedTimesheetCF);
		RemoveFailedGuidsFromTimesheetData(timesheetCustomFieldData, failedTimesheetCF);
		CorrectCustomFieldUidInTimesheetData(timesheetCustomFieldData, timesheetCustomFieldMappingUidList);
		ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("TimesheetAdjustPrepareDimensions");
		PrepareDimension(sqlBatchRequest, timesheetAdjustData.TimesheetLineData, "MSP_TS_GetProjectEntry", "ProjectUID", timesheetAdjustData.TimesheetLineData.ProjectUIDColumn.Ordinal, "ProjectName", timesheetAdjustData.TimesheetLineData.ProjectNameColumn.Ordinal, "RequestCreatedDate", timesheetAdjustData.TimesheetLineData.CreatedDateColumn.Ordinal, "ProjectNameUID");
		PrepareDimension(sqlBatchRequest, timesheetAdjustData.TimesheetLineData, "MSP_TS_GetTaskEntry", "TaskUID", timesheetAdjustData.TimesheetLineData.TaskUIDColumn.Ordinal, "TaskName", timesheetAdjustData.TimesheetLineData.TaskNameColumn.Ordinal, "RequestCreatedDate", timesheetAdjustData.TimesheetLineData.CreatedDateColumn.Ordinal, "TaskNameUID");
		PrepareDimension(sqlBatchRequest, timesheetAdjustData.TimesheetAdjustActualsData, "MSP_TS_GetResourceEntry", "ResourceUID", timesheetAdjustData.TimesheetAdjustActualsData.SubmitterResourceUIDColumn.Ordinal, "ResourceName", timesheetAdjustData.TimesheetAdjustActualsData.SubmitterResourceNameColumn.Ordinal, "RequestCreatedDate", timesheetAdjustData.TimesheetAdjustActualsData.CreatedDateColumn.Ordinal, "ResourceNameUID");
		PrepareDimension(sqlBatchRequest, timesheetAdjustData.TimesheetLineData, "MSP_TS_GetResourceEntry", "ResourceUID", timesheetAdjustData.TimesheetLineData.ApproverResourceUIDColumn.Ordinal, "ResourceName", timesheetAdjustData.TimesheetLineData.ApproverResourceNameColumn.Ordinal, "RequestCreatedDate", timesheetAdjustData.TimesheetLineData.ModifiedDateColumn.Ordinal, "ResourceNameUID");
		sqlBatchRequest.ProcessRequests();
		TransferTimesheetAdjustData(timesheetUid, timesheetAdjustData, timesheetCustomFieldData);
	}

	private void TransferTimesheetAdjustData(Guid timesheetUid, ReportingTimesheetAdjustDataSet timesheetAdjustData, TimesheetCustomFieldData timesheetCustomFieldData)
	{
		try
		{
			_dal.BeginTransaction();
			_dal.Reporting.ReportingCustomFieldValues.DeleteCustomFieldValuesForTimesheet(timesheetUid);
			AdjustTimesheetLines(timesheetAdjustData.TimesheetLineData);
			AdjustTimesheetActuals(timesheetAdjustData.TimesheetAdjustActualsData);
			SetTimesheetCustomFieldValues(timesheetUid, timesheetCustomFieldData);
			_dal.CommitTransaction();
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	private void AdjustTimesheetLines(ReportingTimesheetAdjustDataSet.TimesheetLineDataDataTable timesheetLineDataTable)
	{
		TransferDataTableUsingSproc(timesheetLineDataTable, "MSP_TS_AdjustTimesheetLine");
	}

	private void AdjustTimesheetActuals(ReportingTimesheetAdjustDataSet.TimesheetAdjustActualsDataDataTable timesheetAdjustActualsDataTable)
	{
		TransferDataTableUsingSproc(timesheetAdjustActualsDataTable, "MSP_TS_AdjustTimesheetActuals2");
	}

	public void TimesheetDelete(Guid timeseetUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timeseetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TS_DeleteTimesheet", sqlParameter);
	}

	public void CreateClass(ReportTimesheetClassSyncMessageEx timesheetClassCreateMessage)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ClassUID", timesheetClassCreateMessage.ClassUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ClassType", (int)timesheetClassCreateMessage.ClassType, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ClassName", timesheetClassCreateMessage.ClassName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ClassDescription", timesheetClassCreateMessage.ClassDescription, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TS_CreateClass", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void UpdateTimesheetClassInEpm(ReportTimesheetClassSyncMessageEx timesheetClassCreateMessage)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ClassUID", timesheetClassCreateMessage.ClassUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ClassType", (int)timesheetClassCreateMessage.ClassType, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ClassName", timesheetClassCreateMessage.ClassName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ClassDescription", timesheetClassCreateMessage.ClassDescription, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_UpdateAdminClass", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	public void PeriodDelete(Guid periodUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TS_DeletePeriod", sqlParameter);
	}

	public void ModifyPeriod(ReportTimesheetPeriodSyncMessageEx timesheetPeriodModifyMessage)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", timesheetPeriodModifyMessage.PeriodUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodStartDate", timesheetPeriodModifyMessage.PeriodStartDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodEndDate", timesheetPeriodModifyMessage.PeriodEndDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodName", timesheetPeriodModifyMessage.PeriodName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodStatus", (int)timesheetPeriodModifyMessage.PeriodStatus, SqlDbType.TinyInt, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TS_PeriodModify", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
	}

	public bool PeriodExists(Guid periodUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsKnownPeriod", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_TS_IsAKnownPeriod", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public Guid GetPeriodForTimesheet(Guid timesheetUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_TS_GetPeriodForTimesheet", sqlParameter, sqlParameter2);
		return (Guid)sqlParameter2.Value;
	}

	public void SetAllPeriodsNotInTimesheetProject()
	{
		ExecuteStoredProcedureNoResult("MSP_EnsureAllPeriodsInTimesheetProject");
	}

	public void StatusChange(ReportTimesheetStatusSyncMessageEx timesheetStatusChangeMessage)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetStatusChangeMessage.TimesheetUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetStatusID", (byte)timesheetStatusChangeMessage.TimesheetStatus, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ModifiedDate", timesheetStatusChangeMessage.ModifiedDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TS_ChangeTimesheetStatus", sqlParameter, sqlParameter2, sqlParameter3);
	}
}
