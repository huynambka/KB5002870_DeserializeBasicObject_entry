using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingWssDalBase : DAL.SubDal
{
	internal ReportingWssDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public ReportingWSSListItemAssociationDataSet GetReportingWSSListItemAssociationData(Guid projectUid)
	{
		ReportingWSSListItemAssociationDataSet reportingWSSListItemAssociationDataSet = new ReportingWSSListItemAssociationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		reportingWSSListItemAssociationDataSet.EnforceConstraints = false;
		FillTypedDataSet(reportingWSSListItemAssociationDataSet, new string[1] { "WSSListItemAssociationData" }, "MSP_WSS_GetReportingWSSListItemAssociationData", sqlParameter);
		return reportingWSSListItemAssociationDataSet;
	}
}
