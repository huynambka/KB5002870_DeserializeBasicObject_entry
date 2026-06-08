using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA;

internal static class VisibilityModeHelper
{
	internal static void UpdateProjectMode(SPWeb web, bool isVisibility)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(web.AllProperties["PWAURL"] as string);
					using DAL dAL = DAL.GetInstanceWithReadWriteAccess(context);
					Guid projUid = new Guid(web.AllProperties["MSPWAPROJUID"] as string);
					dAL.Operational.Project.UpdateProjectMode(projUid, isVisibility);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1650851u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Unable to update project mode {0}", ex);
		}
	}

	internal static SPWeb GetWeb(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		return val;
	}

	internal static bool ValidateSwitchingAllowed(SPWeb web, bool newModeIsManaged, out string message)
	{
		message = null;
		if (((StringDictionary)(object)web.Properties)["PWAMODE_BYPASS_VALIDATION"] != null)
		{
			return true;
		}
		int projectEntityType = 3;
		string text = web.AllProperties["MSPWAPROJUID"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		Guid guid = new Guid(text);
		ProjectDataSet projectDataSet = null;
		WorkflowDataSet workflowDataSet = null;
		if (HttpContext.Current != null && HttpContext.Current.Items["MANAGEWSS_CALL"] != null)
		{
			projectDataSet = PJContext.Current.PSI.PWAWebService.ProjectReadProjectEntities(guid, projectEntityType, DataStoreEnum.WorkingStore);
			if (!newModeIsManaged)
			{
				workflowDataSet = PJContext.Current.PSI.WorkflowWebService.ReadWorkflowStatus(guid, readAllStagesAndPhases: true);
			}
		}
		else
		{
			try
			{
				string text2 = web.AllProperties["PWAURL"] as string;
				if (string.IsNullOrEmpty(text2))
				{
					return true;
				}
				using IPlatformContext context = ContextFactory.CreatePlatformContextAsSystemAccount(text2);
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(context);
				projectDataSet = project.ReadProjectEntities(guid, projectEntityType, DataStoreEnum.WorkingStore);
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(context);
				if (!newModeIsManaged)
				{
					workflowDataSet = workflow.ReadWorkflowStatus(guid, readAllStagesAndPhases: true);
				}
			}
			catch (ApplicationException)
			{
				ULS.SendTraceTag(3965001u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Associated PWA instance for web {0} is no longer present or the web app can not be found. Allowing switching.", web.Url);
				return true;
			}
			catch (ProjectInstanceNotFoundException)
			{
				ULS.SendTraceTag(1943685u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Associated PWA instance for web {0} is no longer present. Allowing switching.", web.Url);
				return true;
			}
			catch (FileNotFoundException ex3)
			{
				ULS.SendTraceTag(2487883u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "The web app can not be found: {0}", ex3);
				return true;
			}
		}
		if (projectDataSet != null && projectDataSet.Project.Count > 0)
		{
			if (projectDataSet.Project[0].PROJ_TYPE == 6 || projectDataSet.Project[0].PROJ_TYPE == 5)
			{
				message = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_MASTERPROJECTNOTALLOWED");
				return false;
			}
			if (!projectDataSet.Project[0].IsPROJ_CHECKOUTBYNull())
			{
				message = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_CANNOTCHANGEMODE");
				return false;
			}
			if (AdminProjectSiteAllocator.HasMppInDocLib(web))
			{
				message = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_PROJECTHASMPPPENDINGIMPORT");
				return false;
			}
			if (!newModeIsManaged && workflowDataSet != null && workflowDataSet.WorkflowInstance.Count > 0 && !workflowDataSet.WorkflowInstance[0].IsWORKFLOW_INSTANCE_UIDNull())
			{
				message = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_PROJECTHASWORKFLOW");
				return false;
			}
			if (newModeIsManaged && HasPendingChangesInTheList(web, projectDataSet))
			{
				message = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_PENDING_CHANGES");
				return false;
			}
			if (!newModeIsManaged && HasInactiveTasks(projectDataSet))
			{
				message = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_HASINACTIVETASKS");
				return false;
			}
			message = null;
			return true;
		}
		message = PSResourceManager.PSI.GetString("VISIBILITY_ERRMSG_PROJECTNOTFOUND");
		return false;
	}

	internal static void RemoveProjectServerWebPropertiesIfServiceIsGone(SPWeb teamSite)
	{
		if (!IsReferencedProjectServiceAvailable(teamSite))
		{
			AdminProjectSiteAllocator.DisassociatedWorkspaceFromProjectServer(teamSite);
		}
	}

	private static bool HasInactiveTasks(ProjectDataSet proj)
	{
		return (from row in proj.Task.OfType<ProjectDataSet.TaskRow>()
			where !row.TASK_IS_ACTIVE
			select row).Any();
	}

	private static bool HasPendingChangesInTheList(SPWeb web, ProjectDataSet proj)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		string text = proj.Project[0].Field<string>("PROJ_LAST_CHANGE_TOKEN");
		if (!string.IsNullOrEmpty(text))
		{
			SPChangeToken startToken = new SPChangeToken(text);
			SPList taskList = AdminProjectSiteAllocator.GetTaskList(web);
			IChangeCollection instanceWithUnvalidatedToken = SPChangeCollectionAdapter.GetInstanceWithUnvalidatedToken(taskList, startToken);
			if (instanceWithUnvalidatedToken.Count != 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsReferencedProjectServiceAvailable(SPWeb teamSite)
	{
		string text = teamSite.AllProperties["PWAURL"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		try
		{
			using (ContextFactory.CreatePlatformContextAsSystemAccount(text))
			{
				return true;
			}
		}
		catch (ApplicationException)
		{
			ULS.SendTraceTag(3965002u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PlatformContext could not be created [Web={0}]", text);
			return false;
		}
		catch (ProjectInstanceNotFoundException)
		{
			return false;
		}
		catch (FileNotFoundException)
		{
			return false;
		}
	}
}
