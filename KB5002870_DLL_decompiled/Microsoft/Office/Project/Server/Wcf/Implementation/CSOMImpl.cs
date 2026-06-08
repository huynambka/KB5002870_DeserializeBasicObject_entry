using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "CSOM")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CSOM/", Name = "CSOM", Description = "Contains the CSOM web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class CSOMImpl : BusinessObjectWrapperBase, ICSOM
{
	internal CSOMImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "CSOM", errorConversionDelegate)
	{
	}

	internal CSOMImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "CSOM", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetDataSet ReadTimesheet(Guid tsUID)
	{
		TimesheetDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheet", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheet(tsUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select)
	{
		TimesheetListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheetList(resUID, startDate, finishDate, select);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SubmitTimesheetLines(Guid[] timesheetLines, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("SubmitTimesheetLines", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.SubmitTimesheetLines(timesheetLines, comment);
			}
		});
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
	public WorkflowDataSet ReadEPTsByProjectUidList(Guid[] projectUids)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEPTsByProjectUidList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadEPTsByProjectUidList(projectUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowPhasesByProjectUidList(Guid[] projectUids)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowPhasesByProjectUidList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowPhasesByProjectUidList(projectUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowStagesByProjectUidList(Guid[] projectUids)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowStagesByProjectUidList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowStagesByProjectUidList(projectUids);
			}
		});
		return retval;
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
	public Guid RestartWorkflow(Guid projectUid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("RestartWorkflow", new Action[4]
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
				retval = workflow.RestartWorkflow(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid RestartWorkflowSkipToStage(Guid projectUid, Guid stageGuid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("RestartWorkflowSkipToStage", new Action[4]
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
				retval = workflow.RestartWorkflowSkipToStage(projectUid, stageGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowInstancesForProjects(Guid[] projectUids)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowInstancesForProjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowInstancesForProjects(projectUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WorkflowDataSet ReadWorkflowInstancesWithFilter(string filterXml)
	{
		WorkflowDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkflowInstancesWithFilter", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadWorkflowInstancesWithFilter(filterXml);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateWssSite2(Guid projectUID, string wssWebName)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateWssSite2", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.CreateWssSite2(projectUID, wssWebName);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectWSSInfoDataSet ReadWssData(Guid projectUID)
	{
		ProjectWSSInfoDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssData(projectUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateProjectNoScheduling(Guid jobUid, Guid sessionUid, ProjectDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProjectNoScheduling", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdateProjectNoScheduling(jobUid, sessionUid, dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet ReadEngagementMetadataForProjects(Guid[] projectUID)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEngagementMetadataForProjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.ReadEngagementMetadataForProjects(projectUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet ReadEngagementMetadataForResources(Guid[] resourceUIDs)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEngagementMetadataForResources", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.ReadEngagementMetadataForResources(resourceUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet ReadCommentsForEngagements(Guid[] engagementUIDs)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCommentsForEngagements", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.ReadCommentsForEngagements(engagementUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet ReadTimephasedDataForEngagements(Guid[] engagementUIDs, DateTime rangeStart, DateTime rangeEnd, TimeScaleClass.TimeScale timescale, ResourceEngagements.Status[] contourTypes)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimephasedDataForEngagements", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.ReadTimephasedDataForEngagements(engagementUIDs, rangeStart, rangeEnd, timescale, contourTypes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet UpdateEngagementsForProject(EngagementDataSet dataSet, TrackedUpdatesInfo[] schedulePropertyUpdates, Guid[] engagementUIDsToSubmit)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateEngagementsForProject", new Action[4]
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
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.UpdateEngagementsForProject(dataSet, schedulePropertyUpdates, engagementUIDsToSubmit);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet UpdateEngagementsForResources(EngagementDataSet dataSet, TrackedUpdatesInfo[] schedulePropertyUpdates)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateEngagementsForResources", new Action[4]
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
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.UpdateEngagementsForResources(dataSet, schedulePropertyUpdates);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public LocalCustomFieldDataSet ReadLocalCustomFieldDefinitions(Guid[] projectUids, DataStoreEnum dataStore)
	{
		LocalCustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLocalCustomFieldDefinitions", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadLocalCustomFieldDefinitions(projectUids, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public LocalLookupTableDataSet ReadLocalLookupTables(Guid[] projectUids, DataStoreEnum dataStore)
	{
		LocalLookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLocalLookupTables", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLocalLookupTables(projectUids, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EntityLinksDataSet ReadEntityLinksForEntities(Guid[] entityUids)
	{
		EntityLinksDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEntityLinksForEntities", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.EntityLinks entityLinks = new Microsoft.Office.Project.Server.BusinessLayer.EntityLinks(base.Context);
				retval = entityLinks.ReadEntityLinksForEntities(entityUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AddDeleteEntityLinksForProjects(EntityLinksDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("AddDeleteEntityLinksForProjects", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.EntityLinks entityLinks = new Microsoft.Office.Project.Server.BusinessLayer.EntityLinks(base.Context);
				entityLinks.AddDeleteEntityLinksForProjects(dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void AddDeleteEntityLinksForChildEntitiesOfProject(Guid project, EntityLinksDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("AddDeleteEntityLinksForChildEntitiesOfProject", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.EntityLinks entityLinks = new Microsoft.Office.Project.Server.BusinessLayer.EntityLinks(base.Context);
				entityLinks.AddDeleteEntityLinksForChildEntitiesOfProject(project, dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateServerConfigSettings(WebAdminDataSet settings)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateServerConfigSettings", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateServerConfigSettings(settings);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SetServerCurrency(string sCurrency)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetServerCurrency", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetServerCurrency(sCurrency);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WebAdminDataSet ReadServerConfigSettings()
	{
		WebAdminDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadServerConfigSettings", new Action[3]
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
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadServerConfigSettings();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUids(Guid[] taskUids)
	{
		TaskPlanLinksDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskPlanLinksByTaskUids", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TaskPlanLinks taskPlanLinks = new TaskPlanLinks(base.Context);
				retval = taskPlanLinks.ReadTaskPlanLinksByTaskUids(taskUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TaskPlanLinksDataSet ReadTaskPlanLinksByProjectUids(Guid[] projUids)
	{
		TaskPlanLinksDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskPlanLinksByProjectUids", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TaskPlanLinks taskPlanLinks = new TaskPlanLinks(base.Context);
				retval = taskPlanLinks.ReadTaskPlanLinksByProjectUids(projUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AddTaskPlanLink(TaskPlanLinksDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("AddTaskPlanLink", new Action[4]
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
				TaskPlanLinks taskPlanLinks = new TaskPlanLinks(base.Context);
				taskPlanLinks.AddTaskPlanLink(dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteTaskPlanLink(Guid projUid, Guid taskUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteTaskPlanLink", new Action[4]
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
				TaskPlanLinks taskPlanLinks = new TaskPlanLinks(base.Context);
				taskPlanLinks.DeleteTaskPlanLink(projUid, taskUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutCalendars(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutCalendars", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.CheckOutCalendars(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInCalendars(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInCalendars", new Action[4]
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
				Calendar calendar = new Calendar(base.Context);
				calendar.CheckInCalendars(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateCalendars", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.CreateCalendars(calendarDataSet, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteCalendars(Guid[] calendarGuids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteCalendars", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.DeleteCalendars(calendarGuids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public CalendarDataSet ReadCalendarsForCurrentUser(string filterXml)
	{
		CalendarDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCalendarsForCurrentUser", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				retval = calendar.ReadCalendarsForCurrentUser(filterXml);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCalendars(CalendarDataSet calendarDataSet, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCalendars", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.UpdateCalendars(calendarDataSet, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutCustomFields(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutCustomFields", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.CheckOutCustomFields(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInCustomFields(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInCustomFields", new Action[4]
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
				CustomFields customFields = new CustomFields(base.Context);
				customFields.CheckInCustomFields(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFieldsByProjectUidList(Guid[] projectUids)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFieldsByProjectUidList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFieldsByProjectUidList(projectUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFieldsByResoucesResCanView()
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFieldsByResoucesResCanView", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				retval = customFields.ReadCustomFieldsByResoucesResCanView();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCustomFields", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.UpdateCustomFields(cfds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCustomFields2", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.UpdateCustomFields2(cfds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public EventsDataSet ReadEventsList()
	{
		EventsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEventsList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadEventsList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateEventHandlerAssociations", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.CreateEventHandlerAssociations(eventHandlers);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateEventHandlerAssociations(EventHandlersDataSet eventHandlers)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateEventHandlerAssociations", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateEventHandlerAssociations(eventHandlers);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public EventHandlersDataSet ReadEventHandlerAssociation(Guid eventHandlerUid)
	{
		EventHandlersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEventHandlerAssociation", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadEventHandlerAssociation(eventHandlerUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EventHandlersDataSet ReadEventHandlerAssociations()
	{
		EventHandlersDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEventHandlerAssociations", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadEventHandlerAssociations();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteEventHandlerAssociations(Guid[] eventHandlerUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteEventHandlerAssociations", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerEvents);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.DeleteEventHandlerAssociations(eventHandlerUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutLookupTables(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutLookupTables", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CheckOutLookupTables(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInLookupTables(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInLookupTables", new Action[4]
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
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CheckInLookupTables(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableDataSet ReadLookupTablesByProjectUidList(Guid[] projectUids, int language)
	{
		LookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTablesByProjectUidList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLookupTablesByProjectUidList(projectUids, language);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableDataSet ReadLookupTablesByResourcesResCanView(int language)
	{
		LookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTablesByResourcesResCanView", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLookupTablesByResourcesResCanView(language);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateLookupTables", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.UpdateLookupTables(ltds, validateOnly, autoCheckIn, language);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] AdminGetUsedWorkspacesIds()
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetUsedWorkspacesIds", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetUsedWorkspacesIds();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectCheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInVisibilityMode(projectUid);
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.CheckOutProject(projectUid, sessionUid, sessionDescription);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCheckInProject", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueCheckInProject(jobUid, projectUid, force, sessionUid, sessionDescription);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateProject_WithoutRequiredCF", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueCreateProject_WithoutRequiredCF(jobUid, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueCreateProjectAndCheckOut(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateProjectAndCheckOut_WithoutRequiredCF", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueCreateProjectAndCheckOut_WithoutRequiredCF(jobUid, sessionUid, sessionDescription, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteProjects", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueDeleteProjects(jobUid, deleteWSS, projectUids, deleteBoth);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectRelationsDataSet ProjectQueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL)
	{
		ProjectRelationsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueuePublish", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueuePublish(jobUid, projectUid, fullPublish, WssURL);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectRelationsDataSet ProjectQueuePublishSummary(Guid jobUid, Guid projectUid)
	{
		ProjectRelationsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueuePublishSummary", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueuePublishSummary(jobUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueUpdateProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProject_WithoutRequiredCF", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInVisibilityMode(dataset);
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdateProject_WithoutRequiredCF(jobUid, sessionUid, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProject2_WithoutRequiredCF", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInVisibilityMode(dataset);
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdateProject2_WithoutRequiredCF(jobUid, sessionUid, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueUpdateProjectTeam(Guid JobUid, Guid sessionUid, Guid projectUid, ProjectTeamDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProjectTeam", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInVisibilityMode(projectUid);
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdateProjectTeam(JobUid, sessionUid, projectUid, dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProject(Guid projectUid, DataStoreEnum dataStore)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectForCSOM", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectForCSOM(projectUid, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjects(Guid[] projectUids, DataStoreEnum dataStore)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjects(projectUids, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectReadProjectSummariesWithFilter(out ProjectDataSet draftProjects, out ProjectDataSet publishedProjects, Guid[] projectUids, Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum[] stores, string filterXml)
	{
		ProjectDataSet draftProjects_ = null;
		ProjectDataSet publishedProjects_ = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSummariesWithFilter", new Action[3]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.ReadProjectSummariesWithFilter(out draftProjects_, out publishedProjects_, projectUids, projectTypes, stores, filterXml);
			}
		});
		draftProjects = draftProjects_;
		publishedProjects = publishedProjects_;
	}

	[OperationBehavior]
	[WebMethod]
	public ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo)
	{
		ImportResult[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueueImportTaskLists", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueueImportTaskLists(taskListImportInfo);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdatePDPProjectVisibilityMode", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdatePDPProjectVisibilityMode(jobUid, projectUid, dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate)
	{
		DeletedAssignmentsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDeletedAssignments", new Action[3]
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
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadDeletedAssignments(deletedDate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId)
	{
		CreateProjectFromListItemResultInfo retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CreateProjectFromListItem", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.CreateProjectFromListItem(webId, listId, itemId, eptId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateIdeaListItemStatus(Guid projectId, string status)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateIdeaListItemStatus", new Action[4]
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
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.UpdateIdeaListItemStatus(projectId, status);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid)
	{
		object retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectProperty", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.ReadProjectProperty(projectId, propertyName, mdPropUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void EnterProjectStage(Guid projectId, Guid stageId)
	{
		base.Invoker.InvokeBusinessObjectMethod("EnterProjectStage", new Action[5]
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
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.EnterProjectStage(projectId, stageId);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectStageStatus", new Action[4]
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
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.UpdateProjectStageStatus(projectId, stageId, statusInformation, stageStatusValue, append);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int ReadyToLeaveProjectStage(Guid projectId)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("ReadyToLeaveProjectStage", new Action[3]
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
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.ReadyToLeaveProjectStage(projectId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted)
	{
		base.Invoker.InvokeBusinessObjectMethod("LeaveProjectStage", new Action[5]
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
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.LeaveProjectStage(projectId, bUseWorkflowCompleted);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectProperty", new Action[4]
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
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.UpdateProjectProperty(projectId, propertyName, mdPropUid, propertyValue, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SecurityLinkResourceWithUser(Guid resUid, string account)
	{
		base.Invoker.InvokeBusinessObjectMethod("LinkResourceWithUser", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.LinkResourceWithUser(resUid, account);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UserDelegationActivateDelegation(Guid delegationUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("ActivateDelegation", new Action[4]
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
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.ActivateDelegation(delegationUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UserDelegationDeactivateDelegation(Guid resUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeactivateDelegation", new Action[4]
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
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.DeactivateDelegation(resUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CancelJobAndCorrelation(Guid jobUID, bool cancelSendIncompleteJobs)
	{
		base.Invoker.InvokeBusinessObjectMethod("CancelJobAndCorrelation", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.CancelJobAndCorrelation(jobUID, cancelSendIncompleteJobs);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadJobStatusSimple", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadJobStatusSimple(jobUIDs, includeWaitTime);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectJobStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadProjectJobStatus(projectGUIDs, messageTypes, JobCompletionStates, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutResourcePlans(Guid[] projectUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutResourcePlans", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				resourcePlan.CheckOutResourcePlans(projectUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCheckInResourcePlans", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				resourcePlan.QueueCheckInResourcePlans(projectUids, force, jobUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateResourcePlan", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				resourcePlan.QueueCreateResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ResourcePlanDataSet ReadResourcePlan(string filter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut)
	{
		ResourcePlanDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcePlan", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				retval = resourcePlan.ReadResourcePlan(filter, projectUid, startDate, endDate, timeScale, timephasedFTE, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateResourcePlan", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				resourcePlan.QueueUpdateResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteResourcePlan", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				resourcePlan.QueueDeleteResourcePlan(projectUids, jobUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueuePublishResourcePlan(Guid projectUid, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueuePublishResourcePlan", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				resourcePlan.QueuePublishResourcePlan(projectUid, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid)
	{
		Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus retval = Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcePlanStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				retval = resourcePlan.ReadResourcePlanStatus(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutResources(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutResources", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.CheckOutResources(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInResources(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInResources", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.CheckInResources(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ReadResourcesByProjectUidList(Guid[] projectUids, string xmlFilter)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcesByProjectUidList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourcesByProjectUidList(projectUids, xmlFilter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ReadResourceByLoginName(string loginName, Guid projectUid, out ResourceDataSet result)
	{
		bool retval = false;
		ResourceDataSet result_ = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceByLoginName", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourceByLoginName(loginName, projectUid, out result_);
			}
		});
		result = result_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCustomFields)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CreateResources", new Action[5]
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
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.NewResource, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.CreateResources(rds, validateOnly, autoCheckIn, validateRequiredCustomFields);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool validateRequiredCFs)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateResources", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.UpdateResources(rds, validateOnly, autoCheckIn, validateRequiredCFs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteResources(Guid[] arrayRes, string deletionComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteResources", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.DeleteResources(arrayRes, deletionComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateNewAssignmentWithWork", new Action[4]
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
				Statusing statusing = new Statusing(base.Context);
				statusing.CreateNewAssignmentWithWork(sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusingCreateNewAssignmentWithWorkForResource(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateNewAssignmentWithWork2", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.CreateNewAssignmentWithWork2(resGuid, sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId)
	{
		AssnHistoryDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAssignmentHistoryForResource", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadAssignmentHistoryForResource(itemid, itemtype, resourceId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate)
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatus(assnid, mindate, maxdate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate)
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusForResource", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusForResource(resid, assnid, mindate, maxdate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet ReadStatusForResources(Guid[] resourceIds)
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusForResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusForResources(resourceIds);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("SubmitStatusForResource", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.SubmitStatusForResource(resid, updateGuids, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SubmitStatus(Guid[] updateGuids, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("SubmitStatus", new Action[4]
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
				Statusing statusing = new Statusing(base.Context);
				statusing.SubmitStatus(updateGuids, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes)
	{
		StatusingTimephasedActualsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusTimephasedData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusTimephasedData(projid, assnid, start, end, intervalInMinutes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateStatus(string changexml)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateStatus", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.UpdateStatus(changexml);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.CreateTimesheet(dsDelta, preloadType);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill)
	{
		TimesheetDataSet dsDelta_ = dsDelta;
		base.Invoker.InvokeBusinessObjectMethod("PrepareTimesheetLine", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.PrepareTimesheetLine(tsUID, ref dsDelta_, tlsNeedFill);
			}
		});
		dsDelta = dsDelta_;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteTimesheet(Guid jobUID, Guid tsUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueDeleteTimesheet(jobUID, tsUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueSubmitTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueSubmitTimesheet(jobUID, tsUID, approverUID, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRecallTimesheet(Guid jobUID, Guid tsUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRecallTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueRecallTimesheet(jobUID, tsUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueUpdateTimesheet(jobUID, tsUID, dsDelta);
			}
		});
	}
}
