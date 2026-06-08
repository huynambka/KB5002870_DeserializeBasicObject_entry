using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class DriverDalBase : DAL.SubDal
{
	[Serializable]
	private class GetDriverDriverDataSet : DriverDataSet, ISerializable
	{
		public GetDriverDriverDataSet()
		{
			DataColumnCollection columns = base.DriverImpactStatements.Columns;
			columns.Remove("PROJECT_IMPACT_CF_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(DriverDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetDriverImpactStatementsDriverDataSet : DriverDataSet, ISerializable
	{
		public GetDriverImpactStatementsDriverDataSet()
		{
			DataColumnCollection columns = base.Driver.Columns;
			columns.Remove("DRIVER_IS_USED_IN_PRIORITIZATION");
			columns.Remove("DRIVER_IS_USED_IN_ANALYSIS");
			columns.Remove("LAST_UPDATED_BY_RES_UID");
			columns.Remove("LAST_UPDATED_BY_RES_NAME");
			columns.Remove("CREATED_BY_RES_UID");
			columns.Remove("CREATED_BY_RES_NAME");
			DataColumnCollection columns2 = base.DriverImpactStatements.Columns;
			columns2.Remove("PROJECT_IMPACT_CF_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(DriverDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class GetOptimizerImpactStatementsDriverDataSet : DriverDataSet, ISerializable
	{
		public GetOptimizerImpactStatementsDriverDataSet()
		{
			DataColumnCollection columns = base.DriverImpactStatements.Columns;
			columns.Remove("PROJECT_IMPACT_CF_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(DriverDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadPrioritizationSessionDriverPrioritizationDataSet : DriverPrioritizationDataSet, ISerializable
	{
		public ReadPrioritizationSessionDriverPrioritizationDataSet()
		{
			DataColumnCollection columns = base.Prioritization.Columns;
			columns.Remove("RELATIVE_IMPORTANCE_CF_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(DriverPrioritizationDataSet));
			base.GetObjectData(info, context);
		}
	}

	[Serializable]
	private class ReadPrioritizationSessionListDriverPrioritizationDataSet : DriverPrioritizationDataSet, ISerializable
	{
		public ReadPrioritizationSessionListDriverPrioritizationDataSet()
		{
			DataColumnCollection columns = base.Prioritization.Columns;
			columns.Remove("RELATIVE_IMPORTANCE_CF_NAME");
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.SetType(typeof(DriverPrioritizationDataSet));
			base.GetObjectData(info, context);
		}
	}

	internal DriverDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public DataSet ExportDrivers(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportDrivers", sqlParameter);
		dataSet.Tables[0].TableName = "Drivers";
		dataSet.Tables[1].TableName = "Departments";
		return dataSet;
	}

	public DataSet ExportPrioritizations(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportPrioritizations", sqlParameter);
		dataSet.Tables[0].TableName = "Prioritizations";
		dataSet.Tables[1].TableName = "BusinessDrivers";
		dataSet.Tables[2].TableName = "DriverRankings";
		return dataSet;
	}

	public DataSet ExportUserPrioritizationDriverRanking(Guid resUid)
	{
		DataSet dataSet = new DataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		FillTypedDataSet(dataSet, new string[0], "MSP_ExportUserPrioritizationDriverRanking", sqlParameter);
		return dataSet;
	}

	public void DeleteDrivers(string driverUids)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@DriverUIDs", driverUids, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeleteDrivers", sqlParameter);
	}

	public void DeleteOptimizerImpactStatement(Guid driverUid, Guid ltStructUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@driverUid", driverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ltStructUid", ltStructUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeleteOptimizerImpactStatement", sqlParameter, sqlParameter2);
	}

	public void DeletePrioritizationSessions(string sessionsList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@SESSIONS_LIST", sessionsList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_OPTIMIZER_DeletePrioritizationSessions", sqlParameter);
	}

	public DriverDataSet GetAllDrivers()
	{
		DriverDataSet driverDataSet = new DriverDataSet();
		driverDataSet.EnforceConstraints = false;
		FillTypedDataSet(driverDataSet, new string[2] { "Driver", "DriverDepartments" }, "MSP_OPTIMIZER_GetAllDrivers");
		return driverDataSet;
	}

	public DriverDataSet GetDriver(Guid driverUid)
	{
		DriverDataSet driverDataSet = new GetDriverDriverDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@driverUid", driverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		driverDataSet.EnforceConstraints = false;
		FillTypedDataSet(driverDataSet, new string[3] { "Driver", "DriverImpactStatements", "DriverDepartments" }, "MSP_OPTIMIZER_GetDriver", sqlParameter);
		return driverDataSet;
	}

	public DriverDataSet GetDriverImpactStatements(string driverUidList)
	{
		DriverDataSet driverDataSet = new GetDriverImpactStatementsDriverDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@driver_uid_list", driverUidList, SqlDbType.NVarChar, -1, ParameterDirection.Input);
		driverDataSet.EnforceConstraints = false;
		FillTypedDataSet(driverDataSet, new string[2] { "Driver", "DriverImpactStatements" }, "MSP_OPTIMIZER_GetDriverImpactStatements", sqlParameter);
		return driverDataSet;
	}

	public DataSet GetDriverUidsWithProjectImpactValues()
	{
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], "MSP_OPTIMIZER_GetDriverUidsWithProjectImpactValues");
		return dataSet;
	}

	public DriverDataSet GetOptimizerImpactStatements(Guid driverUid)
	{
		DriverDataSet driverDataSet = new GetOptimizerImpactStatementsDriverDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@driverUid", driverUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		driverDataSet.EnforceConstraints = false;
		FillTypedDataSet(driverDataSet, new string[1] { "DriverImpactStatements" }, "MSP_OPTIMIZER_GetOptimizerImpactStatements", sqlParameter);
		return driverDataSet;
	}

	public DriverPrioritizationDataSet ReadPrioritizationSession(Guid prioritizationUid)
	{
		DriverPrioritizationDataSet driverPrioritizationDataSet = new ReadPrioritizationSessionDriverPrioritizationDataSet();
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@prioritizationUid", prioritizationUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		driverPrioritizationDataSet.EnforceConstraints = false;
		FillTypedDataSet(driverPrioritizationDataSet, new string[3] { "Prioritization", "PrioritizationEntries", "DriverRelations" }, "MSP_OPTIMIZER_ReadPrioritizationSession", sqlParameter);
		return driverPrioritizationDataSet;
	}

	public DriverPrioritizationDataSet ReadPrioritizationSessionList()
	{
		DriverPrioritizationDataSet driverPrioritizationDataSet = new ReadPrioritizationSessionListDriverPrioritizationDataSet();
		driverPrioritizationDataSet.EnforceConstraints = false;
		FillTypedDataSet(driverPrioritizationDataSet, new string[1] { "Prioritization" }, "MSP_OPTIMIZER_ReadPrioritizationSessionList");
		return driverPrioritizationDataSet;
	}
}
