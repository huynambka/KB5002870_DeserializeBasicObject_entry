using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "PSAutomation")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/", Name = "PSAutomation", Description = "Contains the PSAutomation web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class PSAutomationImpl : BusinessObjectWrapperBase, IPSAutomation
{
	internal PSAutomationImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "PSAutomation", errorConversionDelegate)
	{
	}

	internal PSAutomationImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "PSAutomation", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public bool IsWorkerAlive(Guid serverUid, Guid workerGuid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsWorkerAlive", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewProjectCenter);
			},
			delegate
			{
				PcsManagerWeb pcsManagerWeb = new PcsManagerWeb(base.Context);
				retval = pcsManagerWeb.IsWorkerAlive(serverUid, workerGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PcsWorkerData GetWorkerInfo(Guid workerGuid)
	{
		PcsWorkerData retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWorkerInfo", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewProjectCenter);
			},
			delegate
			{
				PcsManagerWeb pcsManagerWeb = new PcsManagerWeb(base.Context);
				retval = pcsManagerWeb.GetWorkerInfo(workerGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PcsWorkerData[] GetAllActiveWorkers()
	{
		PcsWorkerData[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllActiveWorkers", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewProjectCenter);
			},
			delegate
			{
				PcsManagerWeb pcsManagerWeb = new PcsManagerWeb(base.Context);
				retval = pcsManagerWeb.GetAllActiveWorkers();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetWorkerInRecoveryMode(Guid projectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetWorkerInRecoveryMode", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewProjectCenter);
			},
			delegate
			{
				PcsManagerWeb pcsManagerWeb = new PcsManagerWeb(base.Context);
				pcsManagerWeb.SetWorkerInRecoveryMode(projectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteWorkerCache(Guid projectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteWorkerCache", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewProjectCenter);
			},
			delegate
			{
				PcsManagerWeb pcsManagerWeb = new PcsManagerWeb(base.Context);
				pcsManagerWeb.DeleteWorkerCache(projectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteSharePointUser(string accountName)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteSharePointUser", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.DeleteSharePointUser(accountName);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCreateProjectAndCheckOut(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateProjectAndCheckOut", new Action[4]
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
				project.QueueCreateProjectAndCheckOut(jobUid, sessionUid, sessionDescription, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueAddToProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueAddToProject", new Action[4]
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
				project.QueueAddToProject(jobUid, sessionUid, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteFromProject(Guid jobUid, Guid sessionUid, Guid projectUid, Guid[] projectEntityUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteFromProject", new Action[4]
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
				project.QueueDeleteFromProject(jobUid, sessionUid, projectUid, projectEntityUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateProjectTeam(Guid JobUid, Guid sessionUid, Guid projectUid, ProjectTeamDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProjectTeam", new Action[4]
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
				project.QueueUpdateProjectTeam(JobUid, sessionUid, projectUid, dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueSynchronizeProjectWorkspace(Guid jobUid, Guid projectUid, bool forceFullSync)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueSynchronizeProjectWorkspace", new Action[4]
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
				project.QueueSynchronizeProjectWorkspace(jobUid, projectUid, forceFullSync);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateProject", new Action[4]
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
				project.QueueCreateProject(jobUid, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ReadProject(Guid projectUid, DataStoreEnum dataStore)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProject(projectUid, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectTeamDataSet ReadProjectTeam(Guid projectUid)
	{
		ProjectTeamDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectTeam", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectTeam(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProject", new Action[4]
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
				project.QueueUpdateProject(jobUid, sessionUid, dataset, validateOnly);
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
	public ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL)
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
	public void QueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription)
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
	public void QueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth)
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
}
