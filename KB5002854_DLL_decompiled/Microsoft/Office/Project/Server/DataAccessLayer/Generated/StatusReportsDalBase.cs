using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class StatusReportsDalBase : DAL.SubDal
{
	[Serializable]
	private class ReadRequestsStatusReportsDataSet : StatusReportsDataSet, ISerializable
	{
		public ReadRequestsStatusReportsDataSet()
		{
			DataColumnCollection columns = base.Requests.Columns;
			columns.Remove("SR_REQ_DUE_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadResponsesStatusReportsDataSet : StatusReportsDataSet, ISerializable
	{
		public ReadResponsesStatusReportsDataSet()
		{
			DataColumnCollection columns = base.Requests.Columns;
			columns.Remove("SR_REQ_DUE_DATE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReportGetActiveForMgrUidStatusReportsDataSet : StatusReportsDataSet, ISerializable
	{
		public ReportGetActiveForMgrUidStatusReportsDataSet()
		{
			DataColumnCollection columns = base.Reports.Columns;
			columns.Remove("SR_IS_ENABLED");
			columns.Remove("SR_IS_UNREQUESTED");
			columns.Remove("SR_FORMAT");
			columns.Remove("RES_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class RequestGetActiveForResUidStatusReportsDataSet : StatusReportsDataSet, ISerializable
	{
		public RequestGetActiveForResUidStatusReportsDataSet()
		{
			DataColumnCollection columns = base.Reports.Columns;
			columns.Remove("SR_IS_ENABLED");
			columns.Remove("SR_IS_UNREQUESTED");
			columns.Remove("SR_FORMAT");
			DataColumnCollection columns2 = base.Requests.Columns;
			columns2.Remove("SR_REQ_IS_ENABLED");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ResponseGetForUnmatchingStatusReportsDataSet : StatusReportsDataSet, ISerializable
	{
		public ResponseGetForUnmatchingStatusReportsDataSet()
		{
			DataColumnCollection columns = base.Responses.Columns;
			columns.Remove("SR_UID");
			columns.Remove("RES_UID");
			columns.Remove("SR_RESP_SUBMIT_STATUS");
			columns.Remove("SR_RESP_SUBMIT_DATE");
			columns.Remove("SR_RESP_SENT_UID");
			columns.Remove("SR_RESP_NUM_SECTIONS");
			columns.Remove("SR_RESP_IS_NEW_RESPONSE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ResponseGetLeafResponsesStatusReportsDataSet : StatusReportsDataSet, ISerializable
	{
		public ResponseGetLeafResponsesStatusReportsDataSet()
		{
			DataColumnCollection columns = base.Reports.Columns;
			columns.Remove("SR_MGR_RES_UID");
			columns.Remove("SR_IS_ENABLED");
			columns.Remove("SR_FORMAT");
			columns.Remove("RES_NAME");
			DataColumnCollection columns2 = base.Responses.Columns;
			columns2.Remove("RES_UID");
			columns2.Remove("SR_RESP_NUM_SECTIONS");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(StatusReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal StatusReportsDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet ExportUserStatusReports(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserStatusReports", sqlParameter);
		dataSet.Tables[0].TableName = "StatusReports";
		dataSet.Tables[1].TableName = "StatusReportRequests";
		dataSet.Tables[2].TableName = "StatusReportResponses";
		dataSet.Tables[3].TableName = "StatusReportSections";
		dataSet.Tables[4].TableName = "StatusReportFrequency";
		dataSet.Tables[5].TableName = "StatusReportDistribution";
		return dataSet;
	}

	public BatchResultForQuery<DataSet> ExportUserStatusReports(ISqlBatchRequest batch, Guid resUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		string[] tableNames = new string[6] { "StatusReports", "StatusReportRequests", "StatusReportResponses", "StatusReportSections", "StatusReportFrequency", "StatusReportDistribution" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_ExportUserStatusReports", sqlParameter);
		return batch.RequestExecuteDataSet(command, tableNames, null, callback);
	}

	public void DisableUserData(string resUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_WEB_SR_DisableUserData", sqlParameter);
	}

	public DataSet FrequencyGetAllForSr(Guid srUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_UID", srUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_FrequencyGetAllForSr", sqlParameter);
		return dataSet;
	}

	public DataSet GetRequestCreatedDate(Guid srUid, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_UID", srUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_GetRequestCreatedDate", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet IsReportOwner(Guid resUid, string csv)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@csv", csv, SqlDbType.VarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_IsReportOwner", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet ReadDefaultSections(int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LCID", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_ReadDefaultSections", sqlParameter);
		return dataSet;
	}

	public DataSet ReadMergedResponses(string csv, Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@CSV", csv, SqlDbType.VarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_ReadMergedResponses", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public StatusReportsDataSet ReadRequests(string srUid, Guid resUid, int readMode, int readScope)
	{
		StatusReportsDataSet statusReportsDataSet = new ReadRequestsStatusReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_UID", srUid, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@READ_MODE", readMode, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@READ_SCOPE", readScope, SqlDbType.Int, ParameterDirection.Input);
		statusReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusReportsDataSet, new string[3] { "Reports", "Frequencies", "Requests" }, "MSP_WEB_SR_ReadRequests", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return statusReportsDataSet;
	}

	public StatusReportsDataSet ReadResponses(string srRespUid)
	{
		StatusReportsDataSet statusReportsDataSet = new ReadResponsesStatusReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_RESP_UID", srRespUid, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		statusReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusReportsDataSet, new string[6] { "Reports", "Frequencies", "Requests", "Responses", "Distribution", "Sections" }, "MSP_WEB_SR_ReadResponses", sqlParameter);
		return statusReportsDataSet;
	}

	public StatusReportsDataSet ReportGetActiveForMgrUid(Guid srMgrResUid)
	{
		StatusReportsDataSet statusReportsDataSet = new ReportGetActiveForMgrUidStatusReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_MGR_RES_UID", srMgrResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusReportsDataSet, new string[1] { "Reports" }, "MSP_WEB_SR_ReportGetActiveForMgrUid", sqlParameter);
		return statusReportsDataSet;
	}

	public StatusReportsDataSet RequestGetActiveForResUid(Guid srReqReceiverResUid)
	{
		StatusReportsDataSet statusReportsDataSet = new RequestGetActiveForResUidStatusReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_REQ_RECEIVER_RES_UID", srReqReceiverResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusReportsDataSet, new string[2] { "Reports", "Requests" }, "MSP_WEB_SR_RequestGetActiveForResUid", sqlParameter);
		return statusReportsDataSet;
	}

	public StatusReportsDataSet ResponseGetAllForSrRes(Guid srUid, Guid resUid)
	{
		StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_UID", srUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusReportsDataSet, new string[1] { "Responses" }, "MSP_WEB_SR_ResponseGetAllForSrRes", sqlParameter, sqlParameter2);
		return statusReportsDataSet;
	}

	public StatusReportsDataSet ResponseGetForUnmatching(Guid srUid)
	{
		StatusReportsDataSet statusReportsDataSet = new ResponseGetForUnmatchingStatusReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_UID", srUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusReportsDataSet, new string[1] { "Responses" }, "MSP_WEB_SR_ResponseGetForUnmatching", sqlParameter);
		return statusReportsDataSet;
	}

	public StatusReportsDataSet ResponseGetLeafResponses(Guid resUid)
	{
		StatusReportsDataSet statusReportsDataSet = new ResponseGetLeafResponsesStatusReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@RES_UID", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		statusReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(statusReportsDataSet, new string[3] { "Reports", "Frequencies", "Responses" }, "MSP_WEB_SR_ResponseGetLeafResponses", sqlParameter);
		return statusReportsDataSet;
	}

	public DataSet ResponseGetMatching(Guid srUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_UID", srUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_ResponseGetMatching", sqlParameter);
		return dataSet;
	}

	public DataSet ResponseGetMisc(Guid srDistrRecipResUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_DISTR_RECIP_RES_UID", srDistrRecipResUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_ResponseGetMisc", sqlParameter);
		return dataSet;
	}

	public DataSet ResponseGetUnmatched(Guid srUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SR_UID", srUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SR_ResponseGetUnmatched", sqlParameter);
		return dataSet;
	}
}
