using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class CubeAdminDalBase : DAL.SubDal
{
	internal CubeAdminDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public int CreateOlapDatabaseSetting(Guid olapDatabaseGuid, string asServerName, string asdbName, string asCubeDescription, string asExtraNetAddress, int dateRangeChoice, int pastNum, int pastUnit, int nextNum, int nextUnit, DateTime fromDate, DateTime toDate, byte updateFreqChoice, int freqNumber, int freqUnit, bool isEnabled, bool isDefault, bool isInactiveTasksSelected, DateTime startDate, int startTime, Guid timerJobId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASServerName", asServerName, SqlDbType.NVarChar, 100, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ASDBName", asdbName, SqlDbType.NVarChar, 100, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ASCubeDescription", asCubeDescription, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@ASExtraNetAddress", asExtraNetAddress, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@dateRangeChoice", dateRangeChoice, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@pastNum", pastNum, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@pastUnit", pastUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@nextNum", nextNum, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@nextUnit", nextUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@FromDate", fromDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@ToDate", toDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter13 = DAL.SubDal.CreateStoredProcedureParameter("@updateFreqChoice", updateFreqChoice, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter14 = DAL.SubDal.CreateStoredProcedureParameter("@freqNumber", freqNumber, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter15 = DAL.SubDal.CreateStoredProcedureParameter("@freqUnit", freqUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter16 = DAL.SubDal.CreateStoredProcedureParameter("@IsEnabled", isEnabled, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter17 = DAL.SubDal.CreateStoredProcedureParameter("@IsDefault", isDefault, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter18 = DAL.SubDal.CreateStoredProcedureParameter("@IsInactiveTasksSelected", isInactiveTasksSelected, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter19 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter20 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter21 = DAL.SubDal.CreateStoredProcedureParameter("@timerJobId", timerJobId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_CreateOlapDatabaseSetting", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12, sqlParameter13, sqlParameter14, sqlParameter15, sqlParameter16, sqlParameter17, sqlParameter18, sqlParameter19, sqlParameter20, sqlParameter21);
	}

	public int DeleteOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_DeleteOlapDatabaseSetting", sqlParameter);
	}

	public CubeSettingsDataSet GetCalculatedMembers(Guid databaseUid)
	{
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DatabaseUID", databaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		cubeSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(cubeSettingsDataSet, new string[1] { "CalculatedMembers" }, "MSP_WEB_SP_QRY_CUBEADMIN_GetCalculatedMembers", sqlParameter);
		return cubeSettingsDataSet;
	}

	public CubeSettingsDataSet GetCubeFieldSettings(int langId)
	{
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@langID", langId, SqlDbType.Int, ParameterDirection.Input);
		cubeSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(cubeSettingsDataSet, new string[1] { "CubeFieldSettings" }, "MSP_WEB_SP_QRY_CUBEADMIN_GetCubeFieldSettings", sqlParameter);
		return cubeSettingsDataSet;
	}

	public DataSet GetCubeTimerJobId(Guid asCubeUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@asCubeUID", asCubeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CUBEADMIN_GetCubeTimerJobId", sqlParameter);
		return dataSet;
	}

	public CubeSettingsDataSet ReadOlapDatabaseSetting(Guid olapDatabaseGuid)
	{
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		cubeSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(cubeSettingsDataSet, new string[1] { "CubeSettings" }, "MSP_WEB_SP_QRY_CUBEADMIN_ReadOlapDatabaseSetting", sqlParameter);
		return cubeSettingsDataSet;
	}

	public CubeSettingsDataSet ReadOlapDatabaseSettingList()
	{
		CubeSettingsDataSet cubeSettingsDataSet = new CubeSettingsDataSet();
		cubeSettingsDataSet.EnforceConstraints = false;
		FillTypedDataSet(cubeSettingsDataSet, new string[1] { "CubeSettings" }, "MSP_WEB_SP_QRY_CUBEADMIN_ReadOlapDatabaseSettingList");
		return cubeSettingsDataSet;
	}

	public int SetDefaultOlapDatabase(Guid olapDatabaseGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_SetDefaultOlapDatabase", sqlParameter);
	}

	public bool UpdateDimensionMaskForCustomField(Guid customFieldTypeUid, int cubeId, bool inCube, int revCount)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CustomFieldTypeUID", customFieldTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@CubeID", cubeId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@InCube", inCube, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@RevCount", revCount, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@RetVal", SqlDbType.Bit, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_SetDimensionFlagForField", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return (bool)sqlParameter5.Value;
	}

	public void SetInactiveTasks(Guid olapDatabaseGuid, bool isSelected)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsSelected", isSelected, SqlDbType.Bit, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_SetInactiveTasks", sqlParameter, sqlParameter2);
	}

	public void SetLastRun(Guid asCubeUid, DateTime dtLastRun)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@asCubeUID", asCubeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@dtLastRun", dtLastRun, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_SetLastRun", sqlParameter, sqlParameter2);
	}

	public int SetOlapDatabaseEnabled(Guid olapDatabaseGuid, bool isEnabled)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@IsEnabled", isEnabled, SqlDbType.Bit, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_SetOlapDatabaseEnabled", sqlParameter, sqlParameter2);
	}

	public int UpdateOlapDatabaseSetting(Guid olapDatabaseGuid, string asServerName, string asdbName, string asCubeDescription, string asExtraNetAddress, int dateRangeChoice, int pastNum, int pastUnit, int nextNum, int nextUnit, DateTime fromDate, DateTime toDate, byte updateFreqChoice, int freqNumber, int freqUnit, bool isEnabled, bool isDefault, bool isInactiveTasksSelected, DateTime startDate, int startTime, Guid timerJobId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@OlapDatabaseGuid", olapDatabaseGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ASServerName", asServerName, SqlDbType.NVarChar, 100, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ASDBName", asdbName, SqlDbType.NVarChar, 100, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ASCubeDescription", asCubeDescription, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@ASExtraNetAddress", asExtraNetAddress, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@dateRangeChoice", dateRangeChoice, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@pastNum", pastNum, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@pastUnit", pastUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@nextNum", nextNum, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@nextUnit", nextUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@FromDate", fromDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@ToDate", toDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter13 = DAL.SubDal.CreateStoredProcedureParameter("@updateFreqChoice", updateFreqChoice, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter14 = DAL.SubDal.CreateStoredProcedureParameter("@freqNumber", freqNumber, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter15 = DAL.SubDal.CreateStoredProcedureParameter("@freqUnit", freqUnit, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter16 = DAL.SubDal.CreateStoredProcedureParameter("@IsEnabled", isEnabled, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter17 = DAL.SubDal.CreateStoredProcedureParameter("@IsDefault", isDefault, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter18 = DAL.SubDal.CreateStoredProcedureParameter("@IsInactiveTasksSelected", isInactiveTasksSelected, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter19 = DAL.SubDal.CreateStoredProcedureParameter("@startDate", startDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter20 = DAL.SubDal.CreateStoredProcedureParameter("@startTime", startTime, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter21 = DAL.SubDal.CreateStoredProcedureParameter("@timerJobId", timerJobId, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBEADMIN_UpdateOlapDatabaseSetting", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12, sqlParameter13, sqlParameter14, sqlParameter15, sqlParameter16, sqlParameter17, sqlParameter18, sqlParameter19, sqlParameter20, sqlParameter21);
	}

	public void DeletePriorRunStatus(Guid cubeGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cubeGuid", cubeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBESTATUS_DeletePriorRunStatus", sqlParameter);
	}

	public void DeleteAllStatus(Guid cubeGuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cubeGuid", cubeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBESTATUS_DeleteStatus", sqlParameter);
	}

	public DataSet GetCubeBuildStatus(Guid cubeGuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cubeGuid", cubeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CUBESTATUS_GetAllStatus", sqlParameter);
		dataSet.Tables[0].TableName = "MSP_WEB_CUBE_STATUS";
		return dataSet;
	}

	public DataSet GetLastStatus(Guid cubeGuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cubeGuid", cubeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CUBESTATUS_GetLastStatus", sqlParameter);
		dataSet.Tables[0].TableName = "MSP_WEB_CUBE_STATUS";
		return dataSet;
	}

	public DataSet GetTimeRange(Guid cubeGuid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cubeGuid", cubeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_CUBESTATUS_GetTimeRange", sqlParameter);
		dataSet.Tables[0].TableName = "MSP_WEB_CUBE_STATUS";
		return dataSet;
	}

	public void InsertStatus(Guid cubeGuid, int msgType, string msgText, int msgGroup, DateTime msgStart, int msgLevel)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cubeGuid", cubeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@msgType", msgType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@msgText", msgText, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@msgGroup", msgGroup, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@msgStart", msgStart, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@msgLevel", msgLevel, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBESTATUS_InsertStatus", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}

	public void SetEndTime(Guid cubeGuid, int msgGroup, DateTime msgEnd)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cubeGuid", cubeGuid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@msgGroup", msgGroup, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@msgEnd", msgEnd, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CUBESTATUS_SetEndTime", sqlParameter, sqlParameter2, sqlParameter3);
	}
}
