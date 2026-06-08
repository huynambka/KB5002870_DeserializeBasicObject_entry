using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer.Generated;

internal abstract class ReportingWorkflowDalBase : DAL.SubDal
{
	internal ReportingWorkflowDalBase(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	public void DeleteEnterpriseProjectType(Guid eptUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@EptUID", eptUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteEnterpriseProjectType", sqlParameter);
	}

	public void DeleteWorkflowPhase(Guid phaseUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PhaseUID", phaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteWorkflowPhase", sqlParameter);
	}

	public void DeleteWorkflowStage(Guid stageUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@StageUID", stageUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteWorkflowStage", sqlParameter);
	}

	public void DeleteProjectWorkflowInformation(Guid projectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_DeleteWorkflowStatusInformation", sqlParameter);
	}

	public void SetEnterpriseProjectTypeForProject(Guid projectUid, Guid enterpriseProjectTypeUid, string enterpriseProjectTypeName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projectUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@EnterpriseProjectTypeUID", enterpriseProjectTypeUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@EnterpriseProjectTypeName", enterpriseProjectTypeName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_SetEnterpriseProjectType", sqlParameter, sqlParameter2, sqlParameter3);
	}

	public void UpdateWorkflowPhase(Guid phaseUid, string phaseName, string phaseDescription)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PhaseUID", phaseUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PhaseName", phaseName, SqlDbType.NVarChar, 255, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@PhaseDescription", phaseDescription, SqlDbType.NVarChar, 1000, ParameterDirection.Input);
		ExecuteStoredProcedureNoResult("MSP_Epm_UpdateWorkflowPhase", sqlParameter, sqlParameter2, sqlParameter3);
	}
}
