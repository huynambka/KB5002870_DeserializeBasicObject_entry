using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class DriverDal : DriverDalBase
{
	private static readonly TableInfo driverTableInfo = new TableInfo("Driver", "MSP_DRIVERS", new string[7] { "DRIVER_UID", "DRIVER_NAME", "DRIVER_DESCRIPTION", "DRIVER_IS_ACTIVE", "MOD_DATE", "LAST_UPDATED_BY_RES_UID", "CREATED_BY_RES_UID" }, new string[1] { "DRIVER_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static readonly TableInfo driverImpactStatementsTableInfo = new TableInfo("DriverImpactStatements", "MSP_DRIVER_IMPACT_STATEMENTS", new string[1] { "DESCRIPTION" }, new string[3] { "DRIVER_UID", "PROJECT_IMPACT_CF_UID", "LT_STRUCT_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static readonly TableInfo driverDepartmentsTableInfo = new TableInfo("DriverDepartments", "MSP_DRIVER_DEPARTMENTS", new string[2] { "DRIVER_UID", "DEPARTMENT_UID" }, new string[2] { "DRIVER_UID", "DEPARTMENT_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _optimizerPrioritization = new TableInfo("Prioritization", "MSP_PRIORITIZATION_SESSIONS", new string[11]
	{
		"PRIORITIZATION_UID", "DEPARTMENT_UID", "RELATIVE_IMPORTANCE_CF_UID", "PRIORITIZATION_NAME", "PRIORITIZATION_DESCRIPTION", "PRIORITIZATION_IS_MANUAL", "PRIORITIZATION_IS_COMPLETE", "CONSISTENCY_RATIO", "MOD_DATE", "LAST_UPDATED_BY_RES_UID",
		"CREATED_BY_RES_UID"
	}, new string[1] { "PRIORITIZATION_UID" }, hasShadowTable: false, hasTimestamps: true);

	private static TableInfo _optimizerPrioritizationEntries = new TableInfo("PrioritizationEntries", "MSP_PRIORITIZATION_SESSION_ENTRIES", new string[3] { "PRIORITIZATION_UID", "DRIVER_UID", "DRIVER_PRIORITY" }, new string[2] { "PRIORITIZATION_UID", "DRIVER_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _optimizerDriverRelations = new TableInfo("DriverRelations", "MSP_DRIVER_RELATION_VALUES", new string[4] { "PRIORITIZATION_UID", "DRIVER1_UID", "DRIVER2_UID", "LT_STRUCT_UID" }, new string[3] { "PRIORITIZATION_UID", "DRIVER1_UID", "DRIVER2_UID" }, hasShadowTable: false, hasTimestamps: false);

	internal DriverDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public bool CheckDuplicateDriverName(string driverName, Guid driveruid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_CheckDuplicateDriverName", DAL.SubDal.CreateStoredProcedureParameter("@driverName", driverName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@driverUid", driveruid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	public bool CheckDuplicatePrioritizationName(string prioritizationName, Guid prioritizationuid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@retval", -1, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_CheckDuplicatePrioritizationName", DAL.SubDal.CreateStoredProcedureParameter("@prioritizationName", prioritizationName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@prioritizationUid", prioritizationuid, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value == 0;
	}

	public DataSet GetPrioritizationsForDriver(Guid[] driverUids)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_OPTIMIZER_GetPrioritizationsForDriver", DAL.SubDal.CreateStoredProcedureParameter("@driver_uids", PSDBUtility.GuidArrayToCommaDelimitedString(driverUids), DbType.AnsiString, ParameterDirection.Input));
		return dataSet;
	}

	public void UpdateDriversViaADONET(DriverDataSet driverDataSet)
	{
		try
		{
			_store = DataStoreEnum.PublishedStore;
			_dal.BeginTransaction();
			UpdateDataTables(new TableInfo[3] { driverTableInfo, driverImpactStatementsTableInfo, driverDepartmentsTableInfo }, driverDataSet);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void UpdateDriverPrioritizationSessionsViaADONET(DriverPrioritizationDataSet ds)
	{
		_dal.BeginTransaction();
		try
		{
			UpdateDataTables(new TableInfo[3] { _optimizerPrioritization, _optimizerPrioritizationEntries, _optimizerDriverRelations }, ds);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}
}
