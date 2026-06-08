using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingFiscalPeriodDal : ReportingFiscalPeriodDalBase
{
	internal ReportingFiscalPeriodDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingFiscalPeriodDal can only be created on Reporting Store. This is a request to create ReportingFiscalPeriodDal on " + store);
		}
	}

	public void DeleteFiscalPeriods(int[] iFiscalYears, bool reportingFeatureEnabled)
	{
		if (reportingFeatureEnabled)
		{
			_dal.Reporting.ReportingFiscalPeriod.MSP_Epm_DeleteFiscalPeriods2(iFiscalYears.ToSafeIntSet());
			return;
		}
		string objectValue = PSDBUtility.IntArrayToCommaDelimitedString(iFiscalYears);
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@YearsToDelete", objectValue, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteFiscalPeriods", sqlParameter);
	}

	public void TransferFiscalPeriodsData(ReportingFiscalPeriodsData repFiscalPeriodsData, bool reportingFeatureEnabled)
	{
		if (reportingFeatureEnabled)
		{
			TransferDataTableUsingSproc(repFiscalPeriodsData.m_fiscalPeriodsDataset.FiscalPeriods, "MSP_Epm_ResetFiscalPeriods2");
			TransferDataTableUsingSproc(repFiscalPeriodsData.m_fiscalPeriodsDataset.FiscalPeriods, "MSP_Epm_UpdateFiscalPeriods2");
			return;
		}
		TransferDataTableUsingSproc(repFiscalPeriodsData.m_fiscalPeriodsDataset.FiscalPeriods, "MSP_Epm_ResetFiscalPeriods", new List<string> { repFiscalPeriodsData.m_fiscalPeriodsDataset.FiscalPeriods.FiscalPeriodUIDColumn.ColumnName });
		TransferDataTableUsingSproc(repFiscalPeriodsData.m_fiscalPeriodsDataset.FiscalPeriods, "MSP_Epm_UpdateFiscalPeriods", new List<string> { repFiscalPeriodsData.m_fiscalPeriodsDataset.FiscalPeriods.FiscalPeriodUIDColumn.ColumnName });
	}
}
