using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingLookupTableDal : ReportingLookupTableDalBase
{
	internal ReportingLookupTableDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingLookupTableDal can only be created on Reporting Store. This is a request to create ReportingLookupTableDal on " + store);
		}
	}

	public void UpdateLookupTableData(Guid lookupTableUID, ReportingLookupTableData lookupTableData)
	{
		DeleteAllLookupTableMembers(lookupTableUID);
		if (lookupTableData.m_lookupTableData.LookupTableData.Count > 0)
		{
			TransferDataTableUsingSproc(lookupTableData.m_lookupTableData.LookupTableData, "MSP_Epm_InsertLookupTable");
		}
		SaveReportingLastKnownLookupTableRevision(lookupTableUID, lookupTableData.m_transferRevision);
	}

	public void DeleteAllLookupTableMembers(Guid lookupTableUID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupTableUID", lookupTableUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteAllLookupTableMembers", sqlParameter);
	}

	public DBRevision GetReportingLastKnownLookupTableRevision(Guid lookupUID)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupUID", lookupUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionRank", 0, SqlDbType.Int, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionCounter", 0, SqlDbType.Int, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_Epm_GetLastKnownLookupRevision", sqlParameter, sqlParameter2, sqlParameter3);
		if (sqlParameter2.Value == DBNull.Value || sqlParameter3.Value == DBNull.Value)
		{
			return new DBRevision(0, -1, -1);
		}
		return new DBRevision((int)sqlParameter2.Value, (int)sqlParameter3.Value, -1);
	}

	private void SaveReportingLastKnownLookupTableRevision(Guid lookupUID, DBRevision transferRevision)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@LookupUID", lookupUID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionRank", transferRevision.RevisionRank, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@RevisionCounter", transferRevision.RevisionCounter, SqlDbType.Int, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetLastKnownLookupRevision", sqlParameter, sqlParameter2, sqlParameter3);
	}
}
