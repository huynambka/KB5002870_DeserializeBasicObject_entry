using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingWssDal : ReportingWssDalBase
{
	internal ReportingWssDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingWssDal can only be created on Reporting Store. This is a request to create ReportingWssDal on " + store);
		}
	}

	public void UpdateWSSObjectLinkData(Guid projectUid, int editingType, ReportingWSSObjectLinkDataSet wssObjectLinkData, bool deleteReferencingItems)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EditingType", editingType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@DeleteReferencingItems", deleteReferencingItems, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WSS_DeleteListItemAssociations", sqlParameter, sqlParameter2, sqlParameter3);
		if (wssObjectLinkData != null)
		{
			TransferDataTableUsingSproc(wssObjectLinkData.WSSObjectLinkData, "MSP_WSS_InsertObjectLinkData");
		}
	}

	public bool ProjectWorspaceExists(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsKnownProject", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WSS_IsAKnownProject", sqlParameter, sqlParameter2);
		return (bool)sqlParameter2.Value;
	}

	public string GetSPQueryChangeToken(Guid projectUid, int wssListType)
	{
		string result = null;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WssListType", wssListType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@LastSPQueryChangeToken", DBNull.Value, SqlDbType.NVarChar, 1024, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WSS_GetSPQueryChangeToken", sqlParameter, sqlParameter2, sqlParameter3);
		if (sqlParameter3.Value != DBNull.Value)
		{
			result = (string)sqlParameter3.Value;
		}
		return result;
	}

	public DateTime GetSPListLastSyncDate(Guid projectUid, int wssListType)
	{
		DateTime result = DateTime.MinValue;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WssListType", wssListType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@LastSPListSyncDate", DBNull.Value, SqlDbType.DateTime, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WSS_GetSPListLastSyncDate", sqlParameter, sqlParameter2, sqlParameter3);
		if (sqlParameter3.Value != DBNull.Value)
		{
			result = (DateTime)sqlParameter3.Value;
		}
		return result;
	}

	internal bool DetectFolderElements(Guid projectUid, WSSListMetadata wssListMetadata, Hashtable spListItemsList)
	{
		if (spListItemsList.Count == 0)
		{
			return false;
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ItemUID", SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(wssListMetadata.RDBTableName);
		string sqlCommandString = "SELECT IsFolder FROM " + Utils.SchemaQualifiedRDBTableName(siteSelectionSqlFunctionCall, _dal) + " WHERE ProjectUID = @ProjectUID AND [" + wssListMetadata.FieldUniqueIDColumnName + "] = @ItemUID";
		using (SqlCommand sqlCommand = CreateSqlCommand(sqlCommandString, sqlParameter, sqlParameter2))
		{
			foreach (Guid key in spListItemsList.Keys)
			{
				sqlParameter2.Value = key;
				if ((bool)ExecuteCommandScalar(sqlCommand))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void TransferData(ArrayList sqlCommandDescriptionArray, ArrayList transferElementArray)
	{
		try
		{
			foreach (SqlCommandDescription item in sqlCommandDescriptionArray)
			{
				item.SetSqlCommand(CreateSqlCommand(item.CommandString, item.Parameters));
			}
			foreach (TransferElement item2 in transferElementArray)
			{
				SqlCommand command = item2.Command;
				for (int i = 0; i < item2.FieldsCount; i++)
				{
					command.Parameters[i].Value = item2[i];
				}
				ExecuteSqlCommandNoResult(command);
			}
		}
		finally
		{
			foreach (SqlCommandDescription item3 in sqlCommandDescriptionArray)
			{
				item3.GetSqlCommand().Dispose();
				item3.SetSqlCommand(null);
			}
		}
	}

	internal void ValidateRDBWSSTable(string rdbTableName, ArrayList wssFieldMetadataArray, int spListType, WssSyncError wssSyncError)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RDBTableName", rdbTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@SchemaName", _store.GetSchemaName(_dal), SqlDbType.NVarChar, 255, ParameterDirection.Input);
		using (SqlCommand sqlCommand = CreateStoredProcedureCommand("MSP_WSS_DoesTableExist", sqlParameter, sqlParameter2))
		{
			int num = (int)ExecuteCommandScalar(sqlCommand);
			if (num <= 0)
			{
				wssSyncError.SetFatalLevel(spListType);
				throw new ReportException("WSS transfer metadata validation failed for SP list. " + spListType.ToString(CultureInfo.InvariantCulture) + "Table '" + rdbTableName + "' is indicated for transfering SP list data but was not found on report database. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB");
			}
		}
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RDBTableName", rdbTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@DBColumnName", SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@DBColumnType", SqlDbType.NVarChar, 255, ParameterDirection.Output);
		using SqlCommand sqlCommand2 = CreateStoredProcedureCommand("MSP_WSS_GetColumnTypeData", sqlParameter3, sqlParameter4, sqlParameter5);
		for (int i = 0; i < wssFieldMetadataArray.Count; i++)
		{
			WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)wssFieldMetadataArray[i];
			sqlParameter4.Value = wSSFieldMetadata.DBColumnName;
			ExecuteSqlCommandNoResult(sqlCommand2);
			if (sqlParameter5.Value == DBNull.Value)
			{
				wssSyncError.SetFatalLevel(spListType);
				throw new ReportException("WSS transfer metadata validation failed for SP list. " + spListType.ToString(CultureInfo.InvariantCulture) + "Column " + rdbTableName + "." + wSSFieldMetadata.DBColumnName + " in Reporting DB is indicated as hosting the SP field with internal name " + wSSFieldMetadata.SPInternalName + ". No such column was found on Reporting DB. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB");
			}
			string text = (string)sqlParameter5.Value;
			if (!text.Equals(wSSFieldMetadata.SQLType.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				wssSyncError.SetFatalLevel(spListType);
				throw new ReportException(string.Concat("WSS transfer metadata validation failed for SP list. ", spListType.ToString(CultureInfo.InvariantCulture), "Column ", rdbTableName, ".", wSSFieldMetadata.DBColumnName, " in Reporting DB is indicated as hosting the SP field with internal name ", wSSFieldMetadata.SPInternalName, ". The WSS transfer metadata column indicates type ", wSSFieldMetadata.SQLType, " but on the Reporting DB this column has type ", text, " Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB"));
			}
		}
	}

	internal void SaveTransferResults(Guid projectUid, int spListType, Guid spListUniqueId, DateTime dtStartSyncTime, string strCurrentChangeToken, int syncItemsCount, bool syncWasIncremental)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID ", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WssListType ", spListType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@SPListUID", spListUniqueId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ChangeToken", strCurrentChangeToken, SqlDbType.NVarChar, 1024, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@SyncDate", dtStartSyncTime, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@SyncItemsCount", syncItemsCount, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@SyncWasIncremental", syncWasIncremental, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WSS_SaveTransferResults", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
	}

	internal void SaveTransferTime(Guid projectUid, int spListType, int syncTimeMilisec, bool syncWasIncremental)
	{
		try
		{
			SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID ", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
			SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WssListType ", spListType, SqlDbType.Int, ParameterDirection.Input);
			SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@SyncTimeMilisec", syncTimeMilisec, SqlDbType.Int, ParameterDirection.Input);
			SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@SyncWasIncremental", syncWasIncremental, SqlDbType.Bit, ParameterDirection.Input);
			ExecuteStoredProcedureNoResult("MSP_WSS_SaveTransferTime", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		}
		catch (SqlException ex)
		{
			_dal.Context.Error.SendTraceTag(947154543u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to save WSS transfer statistics. This failure occured after the SP list data was successfully commited. SP list {0}. Error: {1}", spListType, ex);
		}
	}

	internal void DeleteWssListData(Guid projectUid, WSSListMetadata wssListMetadata)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RDBTableName", wssListMetadata.RDBTableName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		using SqlCommand sqlCommand = CreateStoredProcedureCommand("MSP_WSS_DeleteWssListData", sqlParameter, sqlParameter2);
		ExecuteSqlCommandNoResult(sqlCommand);
	}

	internal void DeleteWssData(Guid projectUid, WSSTransferMetadata wssTransferMetadata)
	{
		foreach (WSSListMetadata wSSList in wssTransferMetadata.WSSLists)
		{
			DeleteWssListData(projectUid, wSSList);
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WSS_DeleteWssData", sqlParameter);
	}

	public DataSet GetReportingProjectWSSListData(Guid projectUID, DataSet wssListDataSet)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(wssListDataSet.Tables[0].TableName);
		DataSet dataSet = wssListDataSet.Clone();
		using SqlCommand sqlCommand = CreateSqlCommand(string.Format(CultureInfo.InvariantCulture, "SELECT * FROM [{0}].{1} WHERE ProjectUID = '{2}'", new object[3]
		{
			_store.GetSchemaName(_dal),
			siteSelectionSqlFunctionCall,
			projectUID.ToString(string.Empty, CultureInfo.InvariantCulture)
		}));
		FillTypedDataSet(dataSet, new string[1] { wssListDataSet.Tables[0].TableName }, sqlCommand);
		string[] array = new string[5] { "AssignedToUserClaimsAccount", "CreateByUserClaimsAccount", "ModifiedByUserClaimsAccount", "OwnerUserClaimsAccount", "SiteId" };
		foreach (string name in array)
		{
			if (dataSet.Tables[0].Columns.Contains(name))
			{
				dataSet.Tables[0].Columns.Remove(name);
			}
		}
		return dataSet;
	}
}
