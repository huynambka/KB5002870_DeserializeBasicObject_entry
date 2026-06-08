using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingTimesheetDalBase : DAL.SubDal
{
	internal ReportingTimesheetDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public ReportingCustomFieldVariantDataSet GetTimesheetCustomFieldValues(Guid timesheetUid)
	{
		ReportingCustomFieldVariantDataSet reportingCustomFieldVariantDataSet = new ReportingCustomFieldVariantDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingCustomFieldVariantDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingCustomFieldVariantDataSet, new string[1] { "CustomFieldValueData" }, "MSP_Epm_GetReportingTimesheetCustomFieldValues", sqlParameter);
		return reportingCustomFieldVariantDataSet;
	}

	public DataSet ExportUserReportingTimesheetDetails(ISet<Guid> timesheetList)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@TimesheetList", DAL.SubDal.IEnumerableToSqlDataRecords(timesheetList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray");
		FillTypedDataSet(dataSet, new string[0], "MSP_TS_ExportUserReportingTimesheetDetails", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["TimesheetUID"] };
		dataSet.Tables[1].PrimaryKey = new DataColumn[2]
		{
			dataSet.Tables[1].Columns["TimesheetUID"],
			dataSet.Tables[1].Columns["TimesheetLineId"]
		};
		dataSet.Tables[0].TableName = "Timesheets";
		dataSet.Tables[1].TableName = "Lines";
		dataSet.Tables[2].TableName = "Actuals";
		dataSet.Tables[3].TableName = "CustomFields";
		return dataSet;
	}

	public DataSet ExportUserReportingTimesheetList(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_TS_ExportUserReportingTimesheetList", sqlParameter);
		return dataSet;
	}

	public DataSet ExportUserReportingTimesheets(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_TS_ExportUserReportingTimesheets", sqlParameter);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["TimesheetUID"] };
		dataSet.Tables[1].PrimaryKey = new DataColumn[2]
		{
			dataSet.Tables[1].Columns["TimesheetUID"],
			dataSet.Tables[1].Columns["TimesheetLineId"]
		};
		dataSet.Tables[0].TableName = "Timesheets";
		dataSet.Tables[1].TableName = "Lines";
		dataSet.Tables[2].TableName = "Actuals";
		dataSet.Tables[3].TableName = "CustomFields";
		return dataSet;
	}

	public ReportingEntitiesListDataSet GetAllTimesheetsList()
	{
		ReportingEntitiesListDataSet reportingEntitiesListDataSet = new ReportingEntitiesListDataSet();
		reportingEntitiesListDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingEntitiesListDataSet, new string[1] { "ListOfEntities" }, "MSP_TS_GetAllTimesheetsList");
		return reportingEntitiesListDataSet;
	}

	public ReportingTimesheetClassDataSet GetReportingAllTimesheetClassesData()
	{
		ReportingTimesheetClassDataSet reportingTimesheetClassDataSet = new ReportingTimesheetClassDataSet();
		reportingTimesheetClassDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetClassDataSet, new string[1] { "TimesheetClassData" }, "MSP_TS_GetReportingAllTimesheetClassesData");
		return reportingTimesheetClassDataSet;
	}

	public ReportingTimesheetLineDataSet GetReportingAllTimesheetLinesData(Guid timesheetUid)
	{
		ReportingTimesheetLineDataSet reportingTimesheetLineDataSet = new ReportingTimesheetLineDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetLineDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetLineDataSet, new string[1] { "TimesheetLineData" }, "MSP_TS_GetReportingAllTimesheetLinesData", sqlParameter);
		return reportingTimesheetLineDataSet;
	}

	public ReportingTimesheetPeriodDataSet GetReportingAllTimesheetPeriodsData()
	{
		ReportingTimesheetPeriodDataSet reportingTimesheetPeriodDataSet = new ReportingTimesheetPeriodDataSet();
		reportingTimesheetPeriodDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetPeriodDataSet, new string[1] { "TimesheetPeriodData" }, "MSP_TS_GetReportingAllTimesheetPeriodsData");
		return reportingTimesheetPeriodDataSet;
	}

	public ReportingTimesheetPeriodStatusDataSet GetReportingAllTimesheetPeriodStatusData()
	{
		ReportingTimesheetPeriodStatusDataSet reportingTimesheetPeriodStatusDataSet = new ReportingTimesheetPeriodStatusDataSet();
		reportingTimesheetPeriodStatusDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetPeriodStatusDataSet, new string[1] { "TimesheetPeriodStatusData" }, "MSP_TS_GetReportingAllTimesheetPeriodStatusData");
		return reportingTimesheetPeriodStatusDataSet;
	}

	public ReportingTimesheetStatusDataSet GetReportingAllTimesheetStatusesData()
	{
		ReportingTimesheetStatusDataSet reportingTimesheetStatusDataSet = new ReportingTimesheetStatusDataSet();
		reportingTimesheetStatusDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetStatusDataSet, new string[1] { "TimesheetStatusData" }, "MSP_TS_GetReportingAllTimesheetStatusesData");
		return reportingTimesheetStatusDataSet;
	}

	public ReportingTimesheetActualDataSet GetReportingTimesheetActualData2(Guid timesheetUid)
	{
		ReportingTimesheetActualDataSet reportingTimesheetActualDataSet = new ReportingTimesheetActualDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetActualDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetActualDataSet, new string[1] { "TimesheetActualData" }, "MSP_TS_GetReportingTimesheetActualData2", sqlParameter);
		return reportingTimesheetActualDataSet;
	}

	public ReportingTimesheetAdjustmentDataSet GetReportingTimesheetAdjustmentData2(Guid timesheetUid)
	{
		ReportingTimesheetAdjustmentDataSet reportingTimesheetAdjustmentDataSet = new ReportingTimesheetAdjustmentDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetAdjustmentDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetAdjustmentDataSet, new string[1] { "TimesheetAdjustmentData" }, "MSP_TS_GetReportingTimesheetAdjustmentData2", sqlParameter);
		return reportingTimesheetAdjustmentDataSet;
	}

	public ReportingTimesheetDataSet GetReportingTimesheetData(Guid timesheetUid)
	{
		ReportingTimesheetDataSet reportingTimesheetDataSet = new ReportingTimesheetDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingTimesheetDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimesheetDataSet, new string[1] { "TimesheetData" }, "MSP_TS_GetReportingTimesheetData", sqlParameter);
		return reportingTimesheetDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(SaveTimesheetAddModifiedDateDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public int SaveTimesheet_Obsolete(Guid timesheetUid, string timesheetName, DateTime createdDate, Guid ownerResourceUid, string ownerResourceName, Guid lastStatusChangeResourceUid, string lastStatusChangeResourceName, Guid periodUid, string timesheetComment, byte timesheetStatusId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetName", timesheetName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CreatedDate", createdDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@OwnerResourceUID", ownerResourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@OwnerResourceName", ownerResourceName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@LastStatusChangeResourceUID", lastStatusChangeResourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@LastStatusChangeResourceName", lastStatusChangeResourceName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetComment", timesheetComment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetStatusID", timesheetStatusId, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_TS_SaveTimesheet2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11);
		return (int)sqlParameter11.Value;
	}

	public int SaveTimesheet2(Guid timesheetUid, string timesheetName, DateTime createdDate, DateTime modifiedDate, Guid ownerResourceUid, string ownerResourceName, Guid lastStatusChangeResourceUid, string lastStatusChangeResourceName, Guid periodUid, string timesheetComment, byte timesheetStatusId)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetUID", timesheetUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetName", timesheetName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CreatedDate", createdDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@ModifiedDate", modifiedDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@OwnerResourceUID", ownerResourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@OwnerResourceName", ownerResourceName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@LastStatusChangeResourceUID", lastStatusChangeResourceUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@LastStatusChangeResourceName", lastStatusChangeResourceName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@PeriodUID", periodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetComment", timesheetComment, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@TimesheetStatusID", timesheetStatusId, SqlDbType.TinyInt, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@ResultValue", SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_TS_SaveTimesheet3", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12);
		return (int)sqlParameter12.Value;
	}
}
