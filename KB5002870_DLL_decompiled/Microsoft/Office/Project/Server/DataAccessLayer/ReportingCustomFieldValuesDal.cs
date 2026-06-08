using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.PI.CBSCommon;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingCustomFieldValuesDal : ReportingCustomFieldValuesDalBase
{
	private ReportingMetadataDal m_reportingMetadataDal;

	internal ReportingCustomFieldValuesDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingCustomFieldValuesDal can only be created on Reporting Store. This is a request to create ReportingCustomFieldValuesDal on " + store);
		}
		m_reportingMetadataDal = dal.Reporting.ReportingMetadata;
	}

	public void TransferCustomFieldScalarData(DataSet sourceCustomFieldDataSet)
	{
		int i = 0;
		int count = sourceCustomFieldDataSet.Tables[0].Rows.Count;
		_dal.Context.Error.SendTraceTag(22074318u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Calling TransferCustomFieldScalarData for {0} values", count);
		SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("TransferCustomFieldScalarData", string.Empty, _store, _dal);
		try
		{
			try
			{
				ISqlBatchRequest sqlBatchRequest = (ReportingProjectDal.IsFastReportingPublishEnabled() ? _dal.GetSqlBatchRequest("TransferCustomFieldScalarData") : null);
				while (i < count)
				{
					Guid guid = (Guid)sourceCustomFieldDataSet.Tables[0].Rows[i][2];
					CustomField customField = m_reportingMetadataDal.GetCustomField(guid);
					if (customField != null)
					{
						UpdateScalarCustomField(sqlBatchRequest, customField, sourceCustomFieldDataSet, ref i);
						continue;
					}
					for (i++; i < count && !((Guid)sourceCustomFieldDataSet.Tables[0].Rows[i][2] != guid); i++)
					{
					}
				}
				sqlBatchRequest?.ProcessRequests();
			}
			catch (Exception ex)
			{
				_dal.Context.Error.SendTraceTag(22074319u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Monitorable, "Exception calling TransferCustomFieldScalarData for {0} values. {1}", count, ex);
				throw;
			}
			_dal.Context.Error.SendTraceTag(22074320u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Done calling TransferCustomFieldScalarData for {0} values", count);
		}
		finally
		{
			((IDisposable)instance)?.Dispose();
		}
	}

	private void UpdateScalarCustomField(ISqlBatchRequest batch, CustomField customField, DataSet sourceCustomFieldDataSet, ref int nRowIndex)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(customField.m_strColumnPoolTableName);
		string text = "IF EXISTS (SELECT EntityUID FROM [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " WHERE EntityUID = @ParentEntityUID) ";
		string text2 = "";
		SqlDbType dbType = SqlDbType.Variant;
		switch (customField.m_customFieldDataType)
		{
		case CustomField.Type.COST:
			dbType = SqlDbType.Decimal;
			text2 = " / 100.0";
			break;
		case CustomField.Type.DURATION:
			dbType = SqlDbType.Decimal;
			text2 = " / 600.0";
			break;
		case CustomField.Type.TEXT:
			dbType = SqlDbType.NVarChar;
			break;
		}
		string text3 = "UPDATE [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " SET " + customField.m_strColumnNameInPoolTable + " = @ColumnPoolValue" + text2 + " WHERE EntityUID = @ParentEntityUID";
		string text4 = "INSERT INTO [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " (SiteId, EntityUID, " + customField.m_strColumnNameInPoolTable + ") VALUES (@siteId, @ParentEntityUID, @ColumnPoolValue " + text2 + ")";
		string text5 = "IF NOT EXISTS ( SELECT EntityUID FROM [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId) WHERE EntityTypeUID = '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "' AND EntityUID = @ParentEntityUID AND CustomFieldTypeUID = '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "') INSERT INTO [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId) (SiteId, EntityTypeUID, EntityUID, CustomFieldTypeUID, CustomFieldValueUID) VALUES (@siteId, '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "', @ParentEntityUID, '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "', @CustomFieldValueUID)";
		string sqlCommandString = text + " " + text3 + " ELSE " + text4 + " ; " + text5;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@siteId", _dal.Context.Site.ID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ColumnPoolValue", dbType, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldValueUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		DataRowCollection rows = sourceCustomFieldDataSet.Tables[0].Rows;
		int count = rows.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		while (nRowIndex < count && !((Guid)rows[nRowIndex][2] != customFieldTypeGuid))
		{
			sqlParameter2.Value = rows[nRowIndex][0];
			sqlParameter3.Value = rows[nRowIndex][1];
			sqlParameter4.Value = rows[nRowIndex][3];
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlCommand.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlCommand);
			}
			nRowIndex++;
		}
	}

	internal void DeleteCustomFieldValuesForTimesheet(Guid timesheetUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_TS_DeleteCustomFieldValuesForTimesheet", sqlParameter);
	}

	public void DeleteCustomFieldValuesForEntities(Guid entityTypeUid, Guid[] entityUidArray)
	{
		_dal.Context.Error.SendTraceTag(22074321u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Calling DeleteCustomFieldValuesForEntities for {0} entities", entityUidArray.Length);
		SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("DeleteCustomFieldValues", string.Empty, _store, _dal);
		try
		{
			ISqlBatchRequest sqlBatchRequest = (ReportingProjectDal.IsFastReportingPublishEnabled() ? _dal.GetSqlBatchRequest("DeleteCustomFieldValuesForEntities") : null);
			using (SqlCommand sqlCommand = CreateSqlCommand("IF object_id('tempdb..#TBL_CFDeleteEntityUidArray', 'U') IS NOT NULL  BEGIN DROP TABLE #TBL_CFDeleteEntityUidArray END   CREATE TABLE #TBL_CFDeleteEntityUidArray (EntityUID uniqueidentifier PRIMARY KEY)"))
			{
				if (sqlBatchRequest != null)
				{
					sqlBatchRequest.RequestExecuteNonQuery(sqlCommand.Clone());
				}
				else
				{
					ExecuteSqlCommandNoResult(sqlCommand);
				}
			}
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			using (SqlCommand sqlCommand2 = CreateStoredProcedureCommand("MSP_Epm_AddTo_TBL_CFDeleteEntityUidArray", sqlParameter))
			{
				for (int i = 0; i < entityUidArray.Length; i++)
				{
					sqlParameter.Value = entityUidArray[i];
					if (sqlBatchRequest != null)
					{
						sqlBatchRequest.RequestExecuteNonQuery(sqlCommand2.Clone());
					}
					else
					{
						ExecuteSqlCommandNoResult(sqlCommand2);
					}
				}
			}
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", entityTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			using (SqlCommand sqlCommand3 = CreateStoredProcedureCommand("MSP_Epm_DeleteCustomFieldValues", sqlParameter2))
			{
				if (sqlBatchRequest != null)
				{
					sqlBatchRequest.RequestExecuteNonQuery(sqlCommand3.Clone());
					sqlBatchRequest.ProcessRequests();
				}
				else
				{
					ExecuteSqlCommandNoResult(sqlCommand3);
				}
			}
			_dal.Context.Error.SendTraceTag(22074322u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Done calling DeleteCustomFieldValuesForEntities for {0} entitites", entityUidArray.Length);
		}
		catch (Exception exception)
		{
			_dal.Context.Error.SendExceptionTag(22074323u, ULSCat.msoulscat_PS_ProjectReporting, exception, "Exception calling DeleteCustomFieldValuesForEntities for {0} values", entityUidArray.Length);
			throw;
		}
		finally
		{
			((IDisposable)instance)?.Dispose();
		}
	}

	public void DeleteCustomFieldValues(ReportingCustomFieldValueDeleteDataSet customFieldValuesDeletedData)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected I4, but got Unknown
		SqlCommand sqlCommand = null;
		int i = 0;
		int count = customFieldValuesDeletedData.CustomFieldDeletedData.Count;
		_dal.Context.Error.SendTraceTag(22074324u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Calling DeleteCustomFieldValues for {0} values", count);
		SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("DeleteCustomFieldValues", string.Empty, _store, _dal);
		try
		{
			try
			{
				ISqlBatchRequest sqlBatchRequest = (ReportingProjectDal.IsFastReportingPublishEnabled() ? _dal.GetSqlBatchRequest("DeleteCustomFieldValues") : null);
				while (i < count)
				{
					Guid customFieldTypeUID = customFieldValuesDeletedData.CustomFieldDeletedData[i].CustomFieldTypeUID;
					CustomField customField = m_reportingMetadataDal.GetCustomField(customFieldTypeUID);
					if (customField != null)
					{
						CustomFieldType customFieldType = CustomField.GetCustomFieldType(customField.m_fCustomFieldIsMultiValueEnabled, customField.m_fCustomFieldHasWeights, customField.m_fIsScalar);
						CustomFieldType val = customFieldType;
						switch (val - 1)
						{
						case 3:
						case 4:
							if (sqlCommand == null)
							{
								sqlCommand = PrepareDeleteMultiValueLinkStatement(customField.m_parentEntityTypeGuid);
							}
							DeleteCustomFieldMultiValueAndWeights(sqlBatchRequest, sqlCommand, customField, customFieldValuesDeletedData, ref i);
							break;
						case 2:
							DeleteCustomFieldSingleValueAndWeights(sqlBatchRequest, customField, customFieldValuesDeletedData, ref i);
							break;
						case 0:
						case 1:
							DeleteCustomFieldSingleValueNoWeights(sqlBatchRequest, customField, customFieldValuesDeletedData, ref i);
							break;
						}
					}
					else
					{
						for (i++; i < count && !(customFieldValuesDeletedData.CustomFieldDeletedData[i].CustomFieldTypeUID != customFieldTypeUID); i++)
						{
						}
					}
				}
				sqlBatchRequest?.ProcessRequests();
				_dal.Context.Error.SendTraceTag(22074325u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Done calling DeleteCustomFieldValues for {0} values", count);
			}
			catch (Exception exception)
			{
				_dal.Context.Error.SendExceptionTag(22074326u, ULSCat.msoulscat_PS_ProjectReporting, exception, "Exception calling DeleteCustomFieldValues for {0} values", count);
				throw;
			}
			finally
			{
				sqlCommand?.Dispose();
			}
		}
		finally
		{
			((IDisposable)instance)?.Dispose();
		}
	}

	private SqlCommand PrepareDeleteMultiValueLinkStatement(Guid entityTypeGuid)
	{
		string sqlCommandString = "DELETE FROM " + ((entityTypeGuid == Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID) ? ("[" + _store.GetSchemaName(_dal) + "].MSP_TVF_TimesheetCustomFieldAssociation(@siteId)") : ("[" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCustomFieldAssociation(@siteId)")) + " WHERE  EntityTypeUID = @EntityTypeUID AND EntityUID = @ParentEntityUID AND CustomFieldTypeUID = @CustomFieldTypeUID AND CustomFieldValueUID = @CustomFieldValueUID";
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldValueUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return CreateSqlCommand(sqlCommandString, sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
	}

	private void DeleteCustomFieldMultiValueAndWeights(ISqlBatchRequest batch, SqlCommand sqlDeleteMultiValueAndWeightLink, CustomField customField, ReportingCustomFieldValueDeleteDataSet customFieldValuesDeletedData, ref int nRowIndex)
	{
		int count = customFieldValuesDeletedData.CustomFieldDeletedData.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		while (nRowIndex < count && !(customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
		{
			sqlDeleteMultiValueAndWeightLink.Parameters["@EntityTypeUID"].Value = customField.m_parentEntityTypeGuid;
			sqlDeleteMultiValueAndWeightLink.Parameters["@ParentEntityUID"].Value = customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].EntityUID;
			sqlDeleteMultiValueAndWeightLink.Parameters["@CustomFieldTypeUID"].Value = customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].CustomFieldTypeUID;
			sqlDeleteMultiValueAndWeightLink.Parameters["@CustomFieldValueUID"].Value = customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].CustomFieldValueUID;
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlDeleteMultiValueAndWeightLink.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlDeleteMultiValueAndWeightLink);
			}
			nRowIndex++;
		}
	}

	private void DeleteCustomFieldSingleValueAndWeights(ISqlBatchRequest batch, CustomField customField, ReportingCustomFieldValueDeleteDataSet customFieldValuesDeletedData, ref int nRowIndex)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(customField.m_strColumnPoolTableName);
		string siteSelectionSqlFunctionCall2 = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(customField.m_strColumnPoolTableNameForWeight);
		string text = "UPDATE [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " SET " + customField.m_strColumnNameInPoolTable + " = NULL WHERE EntityUID = @ParentEntityUID";
		string text2 = "DELETE [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId) WHERE EntityTypeUID = '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "' AND EntityUID = @ParentEntityUID AND CustomFieldTypeUID = '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'";
		string text3 = "UPDATE [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall2 + " SET " + customField.m_strColumnNameInPoolTableForWeight + " = NULL  WHERE EntityUID = @ParentEntityUID";
		string sqlCommandString = text + " ; " + text2 + " ; " + text3;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, sqlParameter);
		int count = customFieldValuesDeletedData.CustomFieldDeletedData.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		while (nRowIndex < count && !(customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
		{
			sqlParameter.Value = customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].EntityUID;
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlCommand.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlCommand);
			}
			nRowIndex++;
		}
	}

	private void DeleteCustomFieldSingleValueNoWeights(ISqlBatchRequest batch, CustomField customField, ReportingCustomFieldValueDeleteDataSet customFieldValuesDeletedData, ref int nRowIndex)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(customField.m_strColumnPoolTableName);
		string text = "UPDATE [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " SET " + customField.m_strColumnNameInPoolTable + " = NULL WHERE EntityUID = @ParentEntityUID";
		string text2 = "DELETE [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId)  WHERE EntityTypeUID = '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "' AND EntityUID = @ParentEntityUID AND CustomFieldTypeUID = '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'";
		string sqlCommandString = text + " ; " + text2;
		int count = customFieldValuesDeletedData.CustomFieldDeletedData.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, sqlParameter);
		while (nRowIndex < count && !(customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
		{
			sqlParameter.Value = customFieldValuesDeletedData.CustomFieldDeletedData[nRowIndex].EntityUID;
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlCommand.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlCommand);
			}
			nRowIndex++;
		}
	}

	public void TransferCustomFieldCodeData(ReportingCustomFieldCodeDataSet sourceCustomFieldCodeDataSet)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected I4, but got Unknown
		SqlCommand sqlCommand = null;
		SqlCommand sqlCommand2 = null;
		int i = 0;
		int count = sourceCustomFieldCodeDataSet.CustomFieldCodeData.Count;
		_dal.Context.Error.SendTraceTag(22074327u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Calling TransferCustomFieldCodeData for {0} values", count);
		SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("TransferCustomFieldCodeData", string.Empty, _store, _dal);
		try
		{
			try
			{
				ISqlBatchRequest sqlBatchRequest = (ReportingProjectDal.IsFastReportingPublishEnabled() ? _dal.GetSqlBatchRequest("TransferCustomFieldCodeData") : null);
				while (i < count)
				{
					Guid customFieldTypeUID = sourceCustomFieldCodeDataSet.CustomFieldCodeData[i].CustomFieldTypeUID;
					CustomField customField = m_reportingMetadataDal.GetCustomField(customFieldTypeUID);
					if (customField != null)
					{
						CustomFieldType customFieldType = CustomField.GetCustomFieldType(customField.m_fCustomFieldIsMultiValueEnabled, customField.m_fCustomFieldHasWeights, customField.m_fIsScalar);
						CustomFieldType val = customFieldType;
						switch (val - 2)
						{
						case 3:
							if (sqlCommand2 == null)
							{
								sqlCommand2 = PrepareSetMultiValueLinkAndWeightStatement(customField.m_parentEntityTypeGuid);
							}
							SetCustomFieldMultiValueAndWeights(sqlBatchRequest, sqlCommand2, customField, sourceCustomFieldCodeDataSet, ref i);
							break;
						case 2:
							if (sqlCommand == null)
							{
								sqlCommand = PrepareSetMultiValueLinkNoWeightStatement(customField.m_parentEntityTypeGuid);
							}
							SetCustomFieldMultiValueNoWeights(sqlBatchRequest, sqlCommand, customField, sourceCustomFieldCodeDataSet, ref i);
							break;
						case 1:
							UpdateCustomFieldSingleValueAndWeights(sqlBatchRequest, customField, sourceCustomFieldCodeDataSet, ref i);
							break;
						case 0:
							UpdateCustomFieldSingleValueNoWeights(sqlBatchRequest, customField, sourceCustomFieldCodeDataSet, ref i);
							break;
						}
					}
					else
					{
						for (i++; i < count && !(sourceCustomFieldCodeDataSet.CustomFieldCodeData[i].CustomFieldTypeUID != customFieldTypeUID); i++)
						{
						}
					}
				}
				sqlBatchRequest?.ProcessRequests();
				_dal.Context.Error.SendTraceTag(22074328u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, "Done calling TransferCustomFieldCodeData for {0} values", count);
			}
			catch (Exception exception)
			{
				_dal.Context.Error.SendExceptionTag(22074329u, ULSCat.msoulscat_PS_ProjectReporting, exception, "Exception calling TransferCustomFieldCodeData for {0} values", count);
				throw;
			}
			finally
			{
				sqlCommand?.Dispose();
				sqlCommand2?.Dispose();
			}
		}
		finally
		{
			((IDisposable)instance)?.Dispose();
		}
	}

	private void UpdateCustomFieldSingleValueNoWeights(ISqlBatchRequest batch, CustomField customField, ReportingCustomFieldCodeDataSet sourceCustomFieldCodeDataSet, ref int nRowIndex)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(customField.m_strColumnPoolTableName);
		string text = "IF EXISTS (SELECT EntityUID FROM [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " WHERE EntityUID = @ParentEntityUID) ";
		string text2 = "UPDATE [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " SET " + customField.m_strColumnNameInPoolTable + " = @ColumnPoolValue WHERE EntityUID = @ParentEntityUID";
		string text3 = "INSERT INTO [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " (SiteId, EntityUID, " + customField.m_strColumnNameInPoolTable + ") VALUES (@siteId, @ParentEntityUID, @ColumnPoolValue)";
		string text4 = "IF NOT EXISTS (SELECT EntityTypeUID FROM [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId) WHERE EntityTypeUID = '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'  AND EntityUID = @ParentEntityUID AND CustomFieldTypeUID = '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "')INSERT INTO [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId) (SiteId, EntityTypeUID, EntityUID, CustomFieldTypeUID, CustomFieldValueUID) VALUES (@siteId, '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "', @ParentEntityUID, '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "', @CustomFieldValueUID)";
		string sqlCommandString = text + " " + text2 + " ELSE " + text3 + " ; " + text4;
		int count = sourceCustomFieldCodeDataSet.CustomFieldCodeData.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@siteId", _dal.Context.Site.ID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ColumnPoolValue", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldValueUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		while (nRowIndex < count && !(sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
		{
			sqlParameter2.Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValue;
			sqlParameter3.Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].EntityUID;
			sqlParameter4.Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValueUid;
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlCommand.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlCommand);
			}
			nRowIndex++;
		}
	}

	private SqlCommand PrepareSetMultiValueLinkNoWeightStatement(Guid entityTypeGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldValueUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@EntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@LookupMemberUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string storedProcedureName = ((entityTypeGuid == Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID) ? "MSP_Timesheet_SetMultiValueLinkNoWeightCustomFieldValue" : "MSP_Epm_SetMultiValueLinkNoWeightCustomFieldValue");
		return CreateStoredProcedureCommand(storedProcedureName, sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}

	private void SetCustomFieldMultiValueNoWeights(ISqlBatchRequest batch, SqlCommand sqlSetMultiValueNoWeightLink, CustomField customField, ReportingCustomFieldCodeDataSet sourceCustomFieldCodeDataSet, ref int nRowIndex)
	{
		int count = sourceCustomFieldCodeDataSet.CustomFieldCodeData.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		while (nRowIndex < count && !(sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
		{
			sqlSetMultiValueNoWeightLink.Parameters["@EntityTypeUID"].Value = customField.m_parentEntityTypeGuid;
			sqlSetMultiValueNoWeightLink.Parameters["@CustomFieldValueUID"].Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValueUid;
			sqlSetMultiValueNoWeightLink.Parameters["@EntityUID"].Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].EntityUID;
			sqlSetMultiValueNoWeightLink.Parameters["@CustomFieldTypeUID"].Value = customFieldTypeGuid;
			sqlSetMultiValueNoWeightLink.Parameters["@LookupMemberUID"].Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValue;
			sqlSetMultiValueNoWeightLink.Parameters["@LookupTableUID"].Value = customField.m_lookupTableUID;
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlSetMultiValueNoWeightLink.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlSetMultiValueNoWeightLink);
			}
			nRowIndex++;
		}
	}

	private void UpdateCustomFieldSingleValueAndWeights(ISqlBatchRequest batch, CustomField customField, ReportingCustomFieldCodeDataSet sourceCustomFieldCodeDataSet, ref int nRowIndex)
	{
		int num = nRowIndex;
		int count = sourceCustomFieldCodeDataSet.CustomFieldCodeData.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(customField.m_strColumnPoolTableName);
		string siteSelectionSqlFunctionCall2 = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(customField.m_strColumnPoolTableNameForWeight);
		string text = "IF EXISTS (SELECT EntityUID FROM [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " WHERE EntityUID = @ParentEntityUID) ";
		string text2 = "UPDATE [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " SET " + customField.m_strColumnNameInPoolTable + " = @ColumnPoolValue WHERE EntityUID = @ParentEntityUID";
		string text3 = "INSERT INTO [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall + " (SiteId, EntityUID, " + customField.m_strColumnNameInPoolTable + ") VALUES (@siteId, @ParentEntityUID, @ColumnPoolValue)";
		string text4 = "IF NOT EXISTS (SELECT CustomFieldValueUID FROM [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId) WHERE EntityTypeUID = '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "' AND EntityUID = @ParentEntityUID AND CustomFieldTypeUID = '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "')INSERT INTO [" + _store.GetSchemaName(_dal) + "].MSP_TVF_EpmCFValueUID(@siteId) (SiteId, EntityTypeUID, EntityUID, CustomFieldTypeUID, CustomFieldValueUID) VALUES (@siteId, '" + customField.m_parentEntityTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "', @ParentEntityUID, '" + customField.m_customFieldTypeGuid.ToString(string.Empty, CultureInfo.InvariantCulture) + "', @CustomFieldValueUID)";
		string sqlCommandString = text + " " + text2 + " ELSE " + text3 + " ; " + text4;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@siteId", _dal.Context.Site.ID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ColumnPoolValue", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldValueUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using (SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4))
		{
			while (nRowIndex < count && !(sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
			{
				sqlParameter2.Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValue;
				sqlParameter3.Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].EntityUID;
				sqlParameter4.Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValueUid;
				if (batch != null)
				{
					batch.RequestExecuteNonQuery(sqlCommand.Clone());
				}
				else
				{
					ExecuteSqlCommandNoResult(sqlCommand);
				}
				nRowIndex++;
			}
		}
		string text5 = "IF EXISTS (SELECT EntityUID FROM [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall2 + " WHERE EntityUID = @ParentEntityUID) ";
		string text6 = "UPDATE [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall2 + " SET " + customField.m_strColumnNameInPoolTableForWeight + " = @ColumnPoolWeight WHERE EntityUID = @ParentEntityUID";
		string text7 = "INSERT INTO [" + _store.GetSchemaName(_dal) + "]." + siteSelectionSqlFunctionCall2 + " (SiteId, EntityUID, " + customField.m_strColumnNameInPoolTableForWeight + ") VALUES (@siteId, @ParentEntityUID, @ColumnPoolWeight)";
		string sqlCommandString2 = text5 + " " + text6 + " ELSE " + text7;
		sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@siteId", _dal.Context.Site.ID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@ColumnPoolWeight", SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@ParentEntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		using SqlCommand sqlCommand2 = CreateSqlCommand(sqlCommandString2, sqlParameter, sqlParameter5, sqlParameter6);
		nRowIndex = num;
		while (nRowIndex < count && !(sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
		{
			sqlParameter5.Value = 0;
			sqlParameter6.Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].EntityUID;
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlCommand2.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlCommand2);
			}
			nRowIndex++;
		}
	}

	private SqlCommand PrepareSetMultiValueLinkAndWeightStatement(Guid entityTypeGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EntityTypeUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldValueUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@EntityUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@LookupMemberUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@Weight", SqlDbType.Int, ParameterDirection.Input);
		string storedProcedureName = ((entityTypeGuid == Microsoft.Office.Project.Server.Library.Reporting.TimesheetEntityUID) ? "MSP_Timesheet_SetMultiValueLinkAndWeightCustomFieldValue" : "MSP_Epm_SetMultiValueLinkAndWeightCustomFieldValue");
		return CreateStoredProcedureCommand(storedProcedureName, sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
	}

	private void SetCustomFieldMultiValueAndWeights(ISqlBatchRequest batch, SqlCommand sqlSetMultiValueAndWeightLink, CustomField customField, ReportingCustomFieldCodeDataSet sourceCustomFieldCodeDataSet, ref int nRowIndex)
	{
		int count = sourceCustomFieldCodeDataSet.CustomFieldCodeData.Count;
		Guid customFieldTypeGuid = customField.m_customFieldTypeGuid;
		while (nRowIndex < count && !(sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldTypeUID != customFieldTypeGuid))
		{
			sqlSetMultiValueAndWeightLink.Parameters["@EntityTypeUID"].Value = customField.m_parentEntityTypeGuid;
			sqlSetMultiValueAndWeightLink.Parameters["@CustomFieldValueUID"].Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValueUid;
			sqlSetMultiValueAndWeightLink.Parameters["@EntityUID"].Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].EntityUID;
			sqlSetMultiValueAndWeightLink.Parameters["@CustomFieldTypeUID"].Value = customFieldTypeGuid;
			sqlSetMultiValueAndWeightLink.Parameters["@LookupMemberUID"].Value = sourceCustomFieldCodeDataSet.CustomFieldCodeData[nRowIndex].CustomFieldValue;
			sqlSetMultiValueAndWeightLink.Parameters["@LookupTableUID"].Value = customField.m_lookupTableUID;
			sqlSetMultiValueAndWeightLink.Parameters["@Weight"].Value = 0;
			if (batch != null)
			{
				batch.RequestExecuteNonQuery(sqlSetMultiValueAndWeightLink.Clone());
			}
			else
			{
				ExecuteSqlCommandNoResult(sqlSetMultiValueAndWeightLink);
			}
			nRowIndex++;
		}
	}
}
