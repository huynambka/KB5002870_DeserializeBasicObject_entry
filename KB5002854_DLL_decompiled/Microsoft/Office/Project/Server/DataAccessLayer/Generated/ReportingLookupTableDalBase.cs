using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingLookupTableDalBase : DAL.SubDal
{
	internal ReportingLookupTableDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public ReportingLookupTableMetadataDataSet GetAllLookupTablesMetadata()
	{
		ReportingLookupTableMetadataDataSet reportingLookupTableMetadataDataSet = new ReportingLookupTableMetadataDataSet();
		reportingLookupTableMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingLookupTableMetadataDataSet, new string[1] { "LookupTableMetadata" }, "MSP_Epm_GetReportingAllLookupTablesMetadata");
		return reportingLookupTableMetadataDataSet;
	}

	public ReportingLookupTableDataSet GetLookupTableMembersData(Guid lookupTableUid)
	{
		ReportingLookupTableDataSet reportingLookupTableDataSet = new ReportingLookupTableDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingLookupTableDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingLookupTableDataSet, new string[1] { "LookupTableData" }, "MSP_Epm_GetReportingLookupTableMembersData", sqlParameter);
		return reportingLookupTableDataSet;
	}

	public ReportingLookupTableMetadataDataSet GetLookupTableMetadata(Guid lookupTableUid)
	{
		ReportingLookupTableMetadataDataSet reportingLookupTableMetadataDataSet = new ReportingLookupTableMetadataDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingLookupTableMetadataDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingLookupTableMetadataDataSet, new string[1] { "LookupTableMetadata" }, "MSP_Epm_GetReportingLookupTableMetadata", sqlParameter);
		return reportingLookupTableMetadataDataSet;
	}
}
