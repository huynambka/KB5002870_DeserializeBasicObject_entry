using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ObjectLinkProviderDalBase : DAL.SubDal
{
	internal ObjectLinkProviderDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public ReportingWSSObjectLinkDataSet GetWSSObjectLinks(Guid projectUid, int wssListType)
	{
		ReportingWSSObjectLinkDataSet reportingWSSObjectLinkDataSet = new ReportingWSSObjectLinkDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUid", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WSSListType", wssListType, SqlDbType.Int, ParameterDirection.Input);
		reportingWSSObjectLinkDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingWSSObjectLinkDataSet, new string[1] { "WSSObjectLinkData" }, "MSP_REPORTING_WSS_GetWSSObjectLinks", sqlParameter, sqlParameter2);
		return reportingWSSObjectLinkDataSet;
	}

	public int CreateWebObject(Guid wobjUid, int wobjType, Guid wobjProjUid, Guid wobjTaskUid, int wobjTpId, Guid wobjListName, string wobjDesc)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID", wobjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_TYPE", wobjType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_PROJ_UID", wobjProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_TASK_UID", wobjTaskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_TP_ID", wobjTpId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_LIST_NAME", wobjListName, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_DESC", wobjDesc, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CreateWebObject", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
	}

	public void CreateWebObjectLink(Guid wobjUid1, Guid wobjUid2, int wobjLinkType)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID1", wobjUid1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID2", wobjUid2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_LINK_TYPE", wobjLinkType, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CreateWebObjectLink", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void DeleteWebObjectLink(Guid wobjUid1, Guid wobjUid2)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID1", wobjUid1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID2", wobjUid2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteWebObjectLink", sqlParameter, sqlParameter2);
	}

	public DataSet GetCommitmentProjects(Guid projUid, bool includeAllVisibleProjects)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@INCLUDE_ALL_VISIBLE_PROJECTS", includeAllVisibleProjects, SqlDbType.Bit, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetCommitmentProjects", sqlParameter, sqlParameter2);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["PROJ_UID"] };
		dataSet.Tables[0].TableName = "MSP_PROJECTS";
		return dataSet;
	}

	public DataSet ReadAllProjectLinkedWebObjectsDenormalized(Guid projectUid, ISet<int> objectTypeList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJECT_UID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@objectTypeList", DAL.SubDal.IEnumerableToSqlDataRecords(objectTypeList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadAllProjectLinkedWebObjectsDenormalized", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public ObjectLinkProviderDataSet ReadAllProjectWebObjects(Guid wobjProjUid)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_PROJ_UID", wobjProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadAllProjectWebObjects", sqlParameter);
		return objectLinkProviderDataSet;
	}

	public ObjectLinkProviderDataSet ReadDescriptionWebObject(string wobjDesc)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_DESC", wobjDesc, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadDescriptionWebObject", sqlParameter);
		return objectLinkProviderDataSet;
	}

	public ObjectLinkProviderDataSet ReadDocumentLibraryWebObjects(Guid wobjListName)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_LIST_NAME", wobjListName, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadDocumentLibraryWebObjects", sqlParameter);
		return objectLinkProviderDataSet;
	}

	public ObjectLinkProviderDataSet ReadLinkedWebObjects(Guid wobjUid, string typeIdCommaDelimitedList)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID", wobjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TYPE_ID_COMMA_DELIMITED_LIST", typeIdCommaDelimitedList, SqlDbType.VarChar, 200, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[2] { "WebObjects", "WebObjectLinks" }, "MSP_WEB_SP_QRY_ReadLinkedWebObjects", sqlParameter, sqlParameter2);
		return objectLinkProviderDataSet;
	}

	public DataSet ReadLinkedWebObjectsDenormalized(Guid projectUid, Guid wobjUid, string typeIdCommaDelimitedList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJECT_UID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID", wobjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@TYPE_ID_COMMA_DELIMITED_LIST", typeIdCommaDelimitedList, SqlDbType.VarChar, 200, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadLinkedWebObjectsDenormalized", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].TableName = "WebObjects";
		return dataSet;
	}

	public ObjectLinkProviderDataSet ReadProjectLinkedWebObjects(Guid projUid, string typeIdCommaDelimitedList)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TYPE_ID_COMMA_DELIMITED_LIST", typeIdCommaDelimitedList, SqlDbType.VarChar, 200, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[2] { "WebObjects", "WebObjectLinks" }, "MSP_WEB_SP_QRY_ReadProjectLinkedWebObjects", sqlParameter, sqlParameter2);
		return objectLinkProviderDataSet;
	}

	public DataSet ReadProjectLinkedWebObjectsDenormalized(Guid projUid, string typeIdCommaDelimitedList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TYPE_ID_COMMA_DELIMITED_LIST", typeIdCommaDelimitedList, SqlDbType.VarChar, 200, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadProjectLinkedWebObjectsDenormalized", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "WebObjects";
		return dataSet;
	}

	public ObjectLinkProviderDataSet ReadProjectWebObject(Guid wobjProjUid)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_PROJ_UID", wobjProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadProjectWebObject", sqlParameter);
		return objectLinkProviderDataSet;
	}

	public ObjectLinkProviderDataSet ReadProjectWebObjectWithTasks(Guid wobjProjUid)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_PROJ_UID", wobjProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadProjectWebObjectWithTasks", sqlParameter);
		return objectLinkProviderDataSet;
	}

	public ObjectLinkProviderDataSet ReadSharePointWebObject(int wobjTpId, Guid wobjListName)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_TP_ID", wobjTpId, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_LIST_NAME", wobjListName, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadSharePointWebObject", sqlParameter, sqlParameter2);
		return objectLinkProviderDataSet;
	}

	public ObjectLinkProviderDataSet ReadTaskWebObject(Guid wobjTaskUid)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_TASK_UID", wobjTaskUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadTaskWebObject", sqlParameter);
		return objectLinkProviderDataSet;
	}

	public ObjectLinkProviderDataSet ReadWebObject(Guid wobjUid)
	{
		ObjectLinkProviderDataSet objectLinkProviderDataSet = new ObjectLinkProviderDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID", wobjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		objectLinkProviderDataSet.EnforceConstraints = false;
		FillTypedDataSet(objectLinkProviderDataSet, new string[1] { "WebObjects" }, "MSP_WEB_SP_QRY_ReadWebObject", sqlParameter);
		return objectLinkProviderDataSet;
	}

	public IProjectServerDataReader ReadWebObjectLinkType(Guid wobjlinkObject1, Guid wobjlinkObject2)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJLINK_OBJECT1", wobjlinkObject1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJLINK_OBJECT2", wobjlinkObject2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		return ExecuteStoredProcedureDataReader("MSP_WEB_SP_QRY_ReadWebObjectLinkType", sqlParameter, sqlParameter2);
	}

	public void RemoveAllProjectObjects(Guid wobjProjUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_PROJ_UID", wobjProjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RemoveAllProjectObjects", sqlParameter);
	}

	public void RemoveObject(Guid wobjUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID", wobjUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RemoveObject", sqlParameter);
	}

	public void RemoveProjectIssuesRisksDocsWebObjects(Guid projectUid, ISet<int> objectTypeList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJECT_UID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@objectTypeList", DAL.SubDal.IEnumerableToSqlDataRecords(objectTypeList, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RemoveProjectIssuesRisksDocsWebObjects", sqlParameter, sqlParameter2);
	}

	public void SetLinkType(Guid wobjUid1, Guid wobjUid2, int wobjlinkType)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID1", wobjUid1, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJ_UID2", wobjUid2, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@WOBJLINK_TYPE", wobjlinkType, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_SetLinkType", sqlParameter, sqlParameter2, sqlParameter3);
	}
}
