using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingFiscalPeriodDalBase : DAL.SubDal
{
	internal ReportingFiscalPeriodDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet MSP_Epm_DeleteFiscalPeriods_Obsolete(string yearsToDelete)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@yearsToDelete", yearsToDelete, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_Epm_DeleteFiscalPeriods", sqlParameter);
		return dataSet;
	}

	public void MSP_Epm_DeleteFiscalPeriods2(ISet<int> yearsToDelete)
	{
		SqlParameter sqlParameter = CreateStoredProcedureTableParameter("@yearsToDelete", DAL.SubDal.IEnumerableToSqlDataRecords(yearsToDelete, new SqlMetaData("Item", SqlDbType.Int)), "UniqueInt32Array");
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteFiscalPeriods2", sqlParameter);
	}

	public ReportingTimeByDayDataSet GetTimeData()
	{
		ReportingTimeByDayDataSet reportingTimeByDayDataSet = new ReportingTimeByDayDataSet();
		reportingTimeByDayDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingTimeByDayDataSet, new string[1] { "TimeByDay" }, "MSP_Epm_GetReportingTimeTable");
		return reportingTimeByDayDataSet;
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet MSP_Epm_ResetFiscalPeriods_Obsolete(string fiscalYear, string fiscalQuarter, string fiscalPeriodName, DateTime fiscalPeriodStartDate, DateTime fiscalPeriodEndDate)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@FiscalYear", fiscalYear, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalQuarter", fiscalQuarter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodName", fiscalPeriodName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodStartDate", fiscalPeriodStartDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodEndDate", fiscalPeriodEndDate, SqlDbType.DateTime, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_Epm_ResetFiscalPeriods", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return dataSet;
	}

	public void MSP_Epm_ResetFiscalPeriods2(Guid fiscalPeriodUid, string fiscalYear, string fiscalQuarter, string fiscalPeriodName, DateTime fiscalPeriodStartDate, DateTime fiscalPeriodEndDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodUID", fiscalPeriodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalYear", fiscalYear, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalQuarter", fiscalQuarter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodName", fiscalPeriodName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodStartDate", fiscalPeriodStartDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodEndDate", fiscalPeriodEndDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_ResetFiscalPeriods2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}

	[DAL.BuildVersionClassReference(typeof(TimephasedReportingSyncModeDatabaseUpgrade))]
	[Obsolete("This method will disappear when the database back-compat window is moved up.")]
	public DataSet MSP_Epm_UpdateFiscalPeriods_Obsolete(string fiscalYear, string fiscalQuarter, string fiscalPeriodName, DateTime fiscalPeriodStartDate, DateTime fiscalPeriodEndDate)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@FiscalYear", fiscalYear, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalQuarter", fiscalQuarter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodName", fiscalPeriodName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodStartDate", fiscalPeriodStartDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodEndDate", fiscalPeriodEndDate, SqlDbType.DateTime, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_Epm_UpdateFiscalPeriods", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5);
		return dataSet;
	}

	public void MSP_Epm_UpdateFiscalPeriods2(Guid fiscalPeriodUid, string fiscalYear, string fiscalQuarter, string fiscalPeriodName, DateTime fiscalPeriodStartDate, DateTime fiscalPeriodEndDate)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodUID", fiscalPeriodUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalYear", fiscalYear, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalQuarter", fiscalQuarter, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodName", fiscalPeriodName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodStartDate", fiscalPeriodStartDate, SqlDbType.DateTime, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@FiscalPeriodEndDate", fiscalPeriodEndDate, SqlDbType.DateTime, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_UpdateFiscalPeriods2", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6);
	}
}
