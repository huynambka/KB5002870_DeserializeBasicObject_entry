using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ViewDalBase : DAL.SubDal
{
	[Serializable]
	private class ReadViewSummariesAllPWAViewReportsDataSet : PWAViewReportsDataSet, ISerializable
	{
		public ReadViewSummariesAllPWAViewReportsDataSet()
		{
			DataColumnCollection columns = base.ViewReports.Columns;
			columns.Remove("WVIEW_DISPLAY_TYPE");
			columns.Remove("WGANTT_SCHEME_UID");
			columns.Remove("WVIEW_FILTER");
			columns.Remove("WVIEW_PATH");
			columns.Remove("WGROUP_SCHEME_UID");
			columns.Remove("WVIEW_TIMESTAMP");
			columns.Remove("WVIEW_GROUPING_SORTING_PARAMS");
			columns.Remove("WVIEW_FILTER_BY_RBS");
			columns.Remove("WVIEW_OUTLINE_LEVEL");
			columns.Remove("WVIEW_SPLITTER_POS");
			columns.Remove("WVIEW_DEFAULT_LAYOUT");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PWAViewReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetGanttSchemesForTypeGanttSchemesDataSet : GanttSchemesDataSet, ISerializable
	{
		public GetGanttSchemesForTypeGanttSchemesDataSet()
		{
			DataColumnCollection columns = base.GanttSchemes.Columns;
			columns.Remove("WGANTT_SCHEME_ORDER");
			columns.Remove("WGANTT_SCHEME_TYPE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(GanttSchemesDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetViewReportAndFieldsForTimesheetViewUIDPWAViewReportsDataSet : PWAViewReportsDataSet, ISerializable
	{
		public GetViewReportAndFieldsForTimesheetViewUIDPWAViewReportsDataSet()
		{
			DataColumnCollection columns = base.ViewReportFields.Columns;
			columns.Remove("WFIELD_NAME_CONV_VALUE");
			columns.Remove("WFIELD_IS_MULTI_VALUE");
			columns.Remove("WFIELD_LOOKUP_TABLE_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PWAViewReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetViewReportAndFieldsForTimesheetViewUIDWithFallbackPWAViewReportsDataSet : PWAViewReportsDataSet, ISerializable
	{
		public GetViewReportAndFieldsForTimesheetViewUIDWithFallbackPWAViewReportsDataSet()
		{
			DataColumnCollection columns = base.ViewReportFields.Columns;
			columns.Remove("WFIELD_NAME_CONV_VALUE");
			columns.Remove("WFIELD_IS_MULTI_VALUE");
			columns.Remove("WFIELD_LOOKUP_TABLE_UID");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PWAViewReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetViewReportAndFieldsForViewUID_ObsoletePWAViewReportsDataSet : PWAViewReportsDataSet, ISerializable
	{
		public GetViewReportAndFieldsForViewUID_ObsoletePWAViewReportsDataSet()
		{
			DataColumnCollection columns = base.ViewReportFields.Columns;
			columns.Remove("WFIELD_NAME_CONV_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PWAViewReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetViewReportAndFieldsForViewUID3PWAViewReportsDataSet : PWAViewReportsDataSet, ISerializable
	{
		public GetViewReportAndFieldsForViewUID3PWAViewReportsDataSet()
		{
			DataColumnCollection columns = base.ViewReportFields.Columns;
			columns.Remove("WFIELD_NAME_CONV_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PWAViewReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetViewReportAndFieldsUserCanSeeForViewUID_ObsoletePWAViewReportsDataSet : PWAViewReportsDataSet, ISerializable
	{
		public GetViewReportAndFieldsUserCanSeeForViewUID_ObsoletePWAViewReportsDataSet()
		{
			DataColumnCollection columns = base.ViewReportFields.Columns;
			columns.Remove("WFIELD_NAME_CONV_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PWAViewReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetViewReportAndFieldsUserCanSeeForViewUID3PWAViewReportsDataSet : PWAViewReportsDataSet, ISerializable
	{
		public GetViewReportAndFieldsUserCanSeeForViewUID3PWAViewReportsDataSet()
		{
			DataColumnCollection columns = base.ViewReportFields.Columns;
			columns.Remove("WFIELD_NAME_CONV_VALUE");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(PWAViewReportsDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetAllCFViewFieldsViewFieldsDataSet : ViewFieldsDataSet, ISerializable
	{
		public GetAllCFViewFieldsViewFieldsDataSet()
		{
			DataColumnCollection columns = base.ViewFields.Columns;
			columns.Remove("CONV_STRING");
			columns.Remove("MD_PROP_NAME");
			columns.Remove("WFIELD_IS_CUSTOM_FIELD");
			columns.Remove("WFIELD_IN_PROJECT_VIEW");
			columns.Remove("WFIELD_IN_PORTFOLIO_VIEW");
			columns.Remove("WFIELD_IN_WEBCLIENT_VIEW");
			columns.Remove("WFIELD_IN_RESPLAN_VIEW");
			columns.Remove("WFIELD_IS_GANTT_DEFAULT");
			columns.Remove("WFIELD_IS_ENTRES_FIELD");
			columns.Remove("WFIELD_GROUP");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(ViewFieldsDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal ViewDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public PWAViewReportsDataSet ReadViewSummariesAll()
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new ReadViewSummariesAllPWAViewReportsDataSet();
		pWAViewReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(pWAViewReportsDataSet, new string[1] { "ViewReports" }, "MSP_VIEW_ReadViewSummariesAll");
		return pWAViewReportsDataSet;
	}

	public int CopyViewReportsForViewID(Guid viewUid, string viewNewName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@view_new_name", viewNewName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_CopyViewReportsForViewID", sqlParameter, sqlParameter2);
	}

	public void DeleteViewReportsForViewID(Guid viewUid, out int status)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@status", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_DeleteViewReportsForViewID2", sqlParameter, sqlParameter2);
		status = (int)sqlParameter2.Value;
	}

	public DataSet GetAllOutlineCodesForViews(Guid projUid, Guid viewUid, int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@viewUID", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetAllOutlineCodesForViews", sqlParameter, sqlParameter2, sqlParameter3);
		dataSet.Tables[0].TableName = "LookupMask";
		dataSet.Tables[1].TableName = "LookupValues";
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(SecurityAvailableViewsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public Guid GetAvailableViewForType_Obsolete(ISet<string> claims, Guid resUid, int viewType)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@view_type", viewType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@viewUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_GetAvailableViewForType", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return (Guid)sqlParameter4.Value;
	}

	public Guid GetAvailableViewForType2(ISet<string> claims, Guid resUid, int viewType)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@view_type", viewType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@viewUid", SqlDbType.UniqueIdentifier, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_GetAvailableViewForType2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		return (Guid)sqlParameter4.Value;
	}

	public GanttSchemesDataSet GetGanttSchemesForType(int schemeType)
	{
		GanttSchemesDataSet ganttSchemesDataSet = new GetGanttSchemesForTypeGanttSchemesDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@scheme_type", schemeType, SqlDbType.Int, ParameterDirection.Input);
		ganttSchemesDataSet.EnforceConstraints = false;
		FillTypedDataSet(ganttSchemesDataSet, new string[1] { "GanttSchemes" }, "MSP_WEB_SP_QRY_GetGanttSchemesForType", sqlParameter);
		return ganttSchemesDataSet;
	}

	public DataSet GetOutlineCodesForViews(Guid viewUid, int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@viewUID", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetOutlineCodesForViews", sqlParameter, sqlParameter2);
		dataSet.Tables[0].TableName = "LookupMask";
		dataSet.Tables[1].TableName = "LookupValues";
		return dataSet;
	}

	public PWAViewReportsDataSet GetViewReportAndFieldsForTimesheetViewUID(Guid tsUid, Guid viewUid)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new GetViewReportAndFieldsForTimesheetViewUIDPWAViewReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ts_uid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		pWAViewReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(pWAViewReportsDataSet, new string[3] { "ViewReports", "ViewReportFields", "SecurityCategoryObjects" }, "MSP_WEB_SP_QRY_GetViewReportAndFieldsForTimesheetViewUID2", sqlParameter, sqlParameter2);
		return pWAViewReportsDataSet;
	}

	public PWAViewReportsDataSet GetViewReportAndFieldsForTimesheetViewUIDWithFallback(Guid tsUid, Guid viewUid)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new GetViewReportAndFieldsForTimesheetViewUIDWithFallbackPWAViewReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ts_uid", tsUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		pWAViewReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(pWAViewReportsDataSet, new string[3] { "ViewReports", "ViewReportFields", "SecurityCategoryObjects" }, "MSP_WEB_SP_QRY_GetViewReportAndFieldsForTimesheetViewUIDWithFallback", sqlParameter, sqlParameter2);
		return pWAViewReportsDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(OptimizeSelectViewFieldsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public PWAViewReportsDataSet GetViewReportAndFieldsForViewUID_Obsolete(Guid viewUid)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new GetViewReportAndFieldsForViewUID_ObsoletePWAViewReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		pWAViewReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(pWAViewReportsDataSet, new string[3] { "ViewReports", "ViewReportFields", "SecurityCategoryObjects" }, "MSP_WEB_SP_QRY_GetViewReportAndFieldsForViewUID2", sqlParameter);
		return pWAViewReportsDataSet;
	}

	public PWAViewReportsDataSet GetViewReportAndFieldsForViewUID3(Guid viewUid)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new GetViewReportAndFieldsForViewUID3PWAViewReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		pWAViewReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(pWAViewReportsDataSet, new string[3] { "ViewReports", "ViewReportFields", "SecurityCategoryObjects" }, "MSP_WEB_SP_QRY_GetViewReportAndFieldsForViewUID3", sqlParameter);
		return pWAViewReportsDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(SecurityAvailableViewsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public PWAViewReportsDataSet GetViewReportAndFieldsUserCanSeeForViewUID_Obsolete(Guid viewUid, ISet<string> claims, Guid resUid, out int status)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new GetViewReportAndFieldsUserCanSeeForViewUID_ObsoletePWAViewReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@status", SqlDbType.Int, ParameterDirection.Output);
		pWAViewReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(pWAViewReportsDataSet, new string[3] { "ViewReports", "ViewReportFields", "SecurityCategoryObjects" }, "MSP_WEB_SP_QRY_GetViewReportAndFieldsUserCanSeeForViewUID2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		status = (int)sqlParameter4.Value;
		return pWAViewReportsDataSet;
	}

	public PWAViewReportsDataSet GetViewReportAndFieldsUserCanSeeForViewUID3(Guid viewUid, ISet<string> claims, Guid resUid, out int status)
	{
		PWAViewReportsDataSet pWAViewReportsDataSet = new GetViewReportAndFieldsUserCanSeeForViewUID3PWAViewReportsDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@view_uid", viewUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@status", SqlDbType.Int, ParameterDirection.Output);
		pWAViewReportsDataSet.EnforceConstraints = false;
		FillTypedDataSet(pWAViewReportsDataSet, new string[3] { "ViewReports", "ViewReportFields", "SecurityCategoryObjects" }, "MSP_WEB_SP_QRY_GetViewReportAndFieldsUserCanSeeForViewUID3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		status = (int)sqlParameter4.Value;
		return pWAViewReportsDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(SecurityAvailableViewsDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet GetViewReportsByType_Obsolete(ISet<string> claims, Guid resUid, int viewType, Guid tsUidprojUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@viewType", viewType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@tsUIDprojUID", tsUidprojUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetViewReportsByType", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["WVIEW_UID"] };
		dataSet.Tables[0].TableName = "MSP_WEB_VIEW_REPORTS";
		return dataSet;
	}

	[DAL.BuildVersionClassReference(typeof(RestrictViewDropdownDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet GetViewReportsByType2_Obsolete(ISet<string> claims, Guid resUid, int viewType, Guid tsUidprojUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@viewType", viewType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@tsUIDprojUID", tsUidprojUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetViewReportsByType2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["WVIEW_UID"] };
		dataSet.Tables[0].TableName = "MSP_WEB_VIEW_REPORTS";
		return dataSet;
	}

	public DataSet GetViewReportsByType3(ISet<string> claims, Guid resUid, int viewType, Guid tsUidprojUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@claims", DAL.SubDal.IEnumerableToSqlDataRecords(claims, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@viewType", viewType, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@tsUIDprojUID", tsUidprojUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_GetViewReportsByType3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["WVIEW_UID"] };
		dataSet.Tables[0].TableName = "MSP_WEB_VIEW_REPORTS";
		return dataSet;
	}

	public ViewFieldsDataSet GetAllCFViewFields()
	{
		ViewFieldsDataSet viewFieldsDataSet = new GetAllCFViewFieldsViewFieldsDataSet();
		viewFieldsDataSet.EnforceConstraints = false;
		FillTypedDataSet(viewFieldsDataSet, new string[1] { "ViewFields" }, "MSP_WEB_SP_QRY_ReadCustomFieldViewFields");
		return viewFieldsDataSet;
	}

	public BatchResultForQuery<ViewFieldsDataSet> GetAllCFViewFields(ISqlBatchRequest batch, Action<BatchResultForQuery<ViewFieldsDataSet>> callback = null)
	{
		string[] tableNames = new string[1] { "ViewFields" };
		using SqlCommand command = CreateStoredProcedureCommand("MSP_WEB_SP_QRY_ReadCustomFieldViewFields");
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ViewFieldsDataSet>, ViewFieldsDataSet>(command, tableNames, callback);
	}

	public DataSet ReadFieldNameFromSqlName(ISet<string> fieldList, int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@field_list", DAL.SubDal.IEnumerableToSqlDataRecords(fieldList, new SqlMetaData("Item", SqlDbType.NVarChar, -1L)), "UniqueStringArray");
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadFieldNameFromSqlName", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public DataSet ReadLocalCustomFieldsByMdPropUids(string uidList, int lcid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@uid_list", uidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@lcid", lcid, SqlDbType.Int, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_WEB_SP_QRY_ReadLocalCustomFieldsByMdPropUids", sqlParameter, sqlParameter2);
		return dataSet;
	}

	public int RemoveFieldsFromAllViews(ISet<Guid> fieldUidsList)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@field_uids_list", DAL.SubDal.IEnumerableToSqlDataRecords(fieldUidsList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		return ExecuteStoredProcedureNoResult("MSP_WEB_SP_QRY_RemoveFieldsFromAllViews", sqlParameter);
	}
}
