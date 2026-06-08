using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Workflow")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Workflow/", Name = "Workflow", Description = "Contains the Workflow web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class WorkflowImpl : BusinessObjectWrapperBase, IWorkflow
{
	internal WorkflowImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Workflow", errorConversionDelegate)
	{
	}

	internal WorkflowImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Workflow", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowPhaseList()
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowPhaseList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowPhaseList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowPhase(Guid workflowPhaseUid)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowPhase", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowPhase(workflowPhaseUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateWorkflowPhase", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.CreateWorkflowPhase(workflowDS);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateWorkflowPhase", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.UpdateWorkflowPhase(workflowDS);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteWorkflowPhases(Guid[] workflowPhaseUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteWorkflowPhases", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.DeleteWorkflowPhases(workflowPhaseUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowStageList()
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowStageList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowStageList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowStage(Guid workflowStageUid)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowStage", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowStage(workflowStageUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateWorkflowStage(WorkflowDataSet workflowDS)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateWorkflowStage", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.CreateWorkflowStage(workflowDS);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateWorkflowStage", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.UpdateWorkflowStage(workflowDS);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteWorkflowStages(Guid[] workflowStageUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteWorkflowStages", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.DeleteWorkflowStages(workflowStageUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void RunProjectWorkflow(Guid projectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("RunProjectWorkflow", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.RunProjectWorkflow(projectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflows()
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflows", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflows();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowStatus(Guid projUid, bool readAllStagesAndPhases)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowStatus(projUid, readAllStagesAndPhases);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ReadWorkflowProxyUser()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowProxyUser", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowProxyUser();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateWorkflowProxyUser(Guid resUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateWorkflowProxyUser", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.UpdateWorkflowProxyUser(resUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadEnterpriseProjectTypeList()
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEnterpriseProjectTypeList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.ChangeWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadEnterpriseProjectTypeList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadEnterpriseProjectTypeListByDepartment(Guid? departmentUid)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEnterpriseProjectTypeListByDepartment", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.ChangeWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadEnterpriseProjectTypeListByDepartment(departmentUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadEnterpriseProjectType(Guid enterpriseProjectTypeUid)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEnterpriseProjectType", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadEnterpriseProjectType(enterpriseProjectTypeUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateEnterpriseProjectType", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.CreateEnterpriseProjectType(workflowDS);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateEnterpriseProjectType", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.UpdateEnterpriseProjectType(workflowDS);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteEnterpriseProjectTypes", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.DeleteEnterpriseProjectTypes(enterpriseProjectTypeUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SetWorkflowStageStatusInformation(Guid projUid, Guid workflowStageUid, string statusInformation, int stageStatusValue, bool append)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetWorkflowStageStatusInformation", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.SetWorkflowStageStatusInformation(projUid, workflowStageUid, statusInformation, stageStatusValue, append);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectWorkflow", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.UpdateProjectWorkflow(projectUid, enterpriseProjectTypeUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int ReadStrategicImpactBehaviorForCurrentWorkflowStage(Guid projectUid)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("ReadStrategicImpactBehaviorForCurrentWorkflowStage", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadStrategicImpactBehaviorForCurrentWorkflowStage(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateProjectWorkflows(WorkflowDataSet dsWorkflow)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProjectWorkflows", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.QueueUpdateProjectWorkflows(dsWorkflow);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadAvailableEnterpriseProjectTypes()
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAvailableEnterpriseProjectTypes", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.ChangeWorkflow, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadAvailableEnterpriseProjectTypes();
			}
		});
		return retval;
	}
}
