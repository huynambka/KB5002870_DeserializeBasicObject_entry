using System;
using System.Data;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ReportingWorkflowDal : ReportingWorkflowDalBase
{
	internal ReportingWorkflowDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
		if (store != DataStoreEnum.ReportingStore)
		{
			throw new ArgumentException("ReportingWorkflowDal can only be created on Reporting Store. This is a request to create ReportingWorkflowDal on " + store);
		}
	}

	public void SetWorkflowPhases(ReportingWorkflowPhaseDataSet phasesData)
	{
		if (phasesData.WorkflowPhase.Count > 0)
		{
			TransferDataTableUsingSproc(phasesData.WorkflowPhase, "MSP_Epm_UpdateWorkflowPhase");
		}
	}

	public void SetWorkflowStages(ReportingWorkflowStageDataSet stagesData)
	{
		if (stagesData.WorkflowStage.Count > 0)
		{
			TransferDataTableUsingSproc(stagesData.WorkflowStage, "MSP_Epm_UpdateWorkflowStage");
		}
	}

	public void SetEnterpriseProjectTypes(ReportingEnterpriseProjectTypeDataSet eptData)
	{
		if (eptData.EnterpriseProjectType.Count > 0)
		{
			TransferDataTableUsingSproc(eptData.EnterpriseProjectType, "MSP_Epm_UpdateEnterpriseProjectType");
		}
	}

	public void SetWorkflowStatusInformation(ReportingWorkflowStatusInformationDataSet workflowStatusInformation)
	{
		if (workflowStatusInformation.WorkflowStatusInformation.Count > 0)
		{
			TransferDataTableUsingSproc(workflowStatusInformation.WorkflowStatusInformation, "MSP_Epm_InsertWorkflowStatusInformation");
		}
	}

	public ReportingWorkflowPhaseDataSet GetWorkflowPhaseData(Guid phaseUID)
	{
		if (phaseUID == Guid.Empty)
		{
			throw new ArgumentException($"Invalid argument passed: phaseUID={phaseUID}");
		}
		ReportingWorkflowPhaseDataSet reportingWorkflowPhaseDataSet = new ReportingWorkflowPhaseDataSet();
		FillTypedDataSet(reportingWorkflowPhaseDataSet, new string[1] { "WorkflowPhase" }, "MSP_Epm_GetReportingPhaseData", DAL.SubDal.CreateStoredProcedureParameter("@PhaseUID", phaseUID, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowPhaseDataSet;
	}

	public ReportingWorkflowPhaseDataSet GetAllWorkflowPhasesData()
	{
		ReportingWorkflowPhaseDataSet reportingWorkflowPhaseDataSet = new ReportingWorkflowPhaseDataSet();
		FillTypedDataSet(reportingWorkflowPhaseDataSet, new string[1] { "WorkflowPhase" }, "MSP_Epm_GetReportingPhaseData", DAL.SubDal.CreateStoredProcedureParameter("@PhaseUID", Guid.Empty, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowPhaseDataSet;
	}

	public ReportingWorkflowStageDataSet GetWorkflowStageData(Guid stageUID)
	{
		if (stageUID == Guid.Empty)
		{
			throw new ArgumentException($"Invalid argument passed: stageUID={stageUID}");
		}
		ReportingWorkflowStageDataSet reportingWorkflowStageDataSet = new ReportingWorkflowStageDataSet();
		FillTypedDataSet(reportingWorkflowStageDataSet, new string[1] { "WorkflowStage" }, "MSP_Epm_GetReportingStageData", DAL.SubDal.CreateStoredProcedureParameter("@StageUID", stageUID, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowStageDataSet;
	}

	public ReportingWorkflowStageDataSet GetAllWorkflowStagesData()
	{
		ReportingWorkflowStageDataSet reportingWorkflowStageDataSet = new ReportingWorkflowStageDataSet();
		FillTypedDataSet(reportingWorkflowStageDataSet, new string[1] { "WorkflowStage" }, "MSP_Epm_GetReportingStageData", DAL.SubDal.CreateStoredProcedureParameter("@StageUID", Guid.Empty, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowStageDataSet;
	}

	public ReportingEnterpriseProjectTypeDataSet GetEptData(Guid eptUID)
	{
		if (eptUID == Guid.Empty)
		{
			throw new ArgumentException($"Invalid argument passed: eptUID={eptUID}");
		}
		ReportingEnterpriseProjectTypeDataSet reportingEnterpriseProjectTypeDataSet = new ReportingEnterpriseProjectTypeDataSet();
		FillTypedDataSet(reportingEnterpriseProjectTypeDataSet, new string[1] { "EnterpriseProjectType" }, "MSP_Epm_GetReportingEnterpriseProjectTypeData", DAL.SubDal.CreateStoredProcedureParameter("@EnterpriseProjectTypeUID", eptUID, DbType.Guid, ParameterDirection.Input));
		return reportingEnterpriseProjectTypeDataSet;
	}

	public ReportingEnterpriseProjectTypeDataSet GetAllEptsData()
	{
		ReportingEnterpriseProjectTypeDataSet reportingEnterpriseProjectTypeDataSet = new ReportingEnterpriseProjectTypeDataSet();
		FillTypedDataSet(reportingEnterpriseProjectTypeDataSet, new string[1] { "EnterpriseProjectType" }, "MSP_Epm_GetReportingEnterpriseProjectTypeData", DAL.SubDal.CreateStoredProcedureParameter("@EnterpriseProjectTypeUID", Guid.Empty, DbType.Guid, ParameterDirection.Input));
		return reportingEnterpriseProjectTypeDataSet;
	}

	public ReportingWorkflowStatusInformationDataSet GetWorkflowStatusInformationForProject(Guid projUID)
	{
		ReportingWorkflowStatusInformationDataSet reportingWorkflowStatusInformationDataSet = new ReportingWorkflowStatusInformationDataSet();
		FillTypedDataSet(reportingWorkflowStatusInformationDataSet, new string[1] { "WorkflowStatusInformation" }, "MSP_Epm_GetReportingWorkflowStatusInformation", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", projUID, DbType.Guid, ParameterDirection.Input));
		return reportingWorkflowStatusInformationDataSet;
	}
}
