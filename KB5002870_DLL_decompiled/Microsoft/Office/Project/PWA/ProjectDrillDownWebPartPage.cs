using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ProjectDrillDownWebPartPage : PJBaseWebPartPage
{
	public override Guid PageUID => PageGuid.ProjectDrilldown;

	private string GetLastPageToClearIfNeeded(Guid projectUID)
	{
		if (((Control)(object)this).Page.Request["ClearLastPage"] != null)
		{
			return "PDPPages_LastViewed_PDP_For_" + projectUID.ToString("D");
		}
		return string.Empty;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!TryGetProjectUidFromQueryString(out var projectUid))
		{
			base.PjContext.RedirectWebPartPage("Projects.aspx");
			return;
		}
		if (!TryGetUseProjectVisibilityModeFromQueryString(out var useProjectVisibilityMode))
		{
			useProjectVisibilityMode = false;
		}
		ProjectDrillDownInfo projectDrilldownInformation = base.PjContext.PSI.PWAWebService.GetProjectDrilldownInformation(projectUid, GetLastPageToClearIfNeeded(projectUid), GetReturnLocationIdFromQueryString(), useProjectVisibilityMode);
		if (!projectDrilldownInformation.HasPermission)
		{
			PJUtility.HandleFailedPwaAuth();
		}
		else if (CheckProjectForValidWorkflowState(projectUid, projectDrilldownInformation.WorkflowState, projectDrilldownInformation.HasCurrentStage))
		{
			if (!string.IsNullOrEmpty(projectDrilldownInformation.LandingUrl))
			{
				SPUtility.Redirect(projectDrilldownInformation.LandingUrl, (SPRedirectFlags)64, base.PjContext.HttpContext);
			}
			else
			{
				AlertUserRegardingInvalidProject(projectUid, "PDP_CANNOT_FIND_PDP_FOR_PROJECT");
			}
		}
	}

	private int GetReturnLocationIdFromQueryString()
	{
		if (int.TryParse(((Control)(object)this).Page.Request["ret"], out var result))
		{
			return result;
		}
		return 0;
	}

	private bool TryGetProjectUidFromQueryString(out Guid projectUid)
	{
		projectUid = Guid.Empty;
		if (Guid.TryParse(((Control)(object)this).Page.Request["projUID"], out projectUid) || Guid.TryParse(((Control)(object)this).Page.Request["_projectUID"], out projectUid))
		{
			return projectUid != Guid.Empty;
		}
		return false;
	}

	private bool TryGetUseProjectVisibilityModeFromQueryString(out bool useProjectVisibilityMode)
	{
		useProjectVisibilityMode = false;
		return bool.TryParse(((Control)(object)this).Page.Request["useProjectVisibilityFlag"], out useProjectVisibilityMode);
	}

	private bool CheckProjectForValidWorkflowState(Guid projectUid, Workflow.WorkflowState workflowState, bool bHasCurrentStage)
	{
		switch (workflowState)
		{
		case Workflow.WorkflowState.None:
			AlertUserRegardingInvalidProject(projectUid, "PDP_WORKFLOW_NOT_STARTED_OR_FOUND");
			return false;
		case Workflow.WorkflowState.Failed:
			if (!bHasCurrentStage)
			{
				AlertUserRegardingInvalidProject(projectUid, "PDP_WORKFLOW_TERMINATED_BEFORE_START");
				return false;
			}
			break;
		}
		return true;
	}

	private void AlertUserRegardingInvalidProject(Guid projectUid, string alertResourceId)
	{
		PJUtility.SendTraceTag(22045902u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Cannot open projectUid: {0}; error message is {1}", projectUid, alertResourceId);
		ScriptLink.Register(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("var alertMsg = \"{0}\";", PJUtility.GetLocalizedString(alertResourceId));
		stringBuilder.Append("WCAlert(alertMsg);");
		stringBuilder.Append("window.location.href = \"projects.aspx\";");
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "InvalidProjectRedirect", stringBuilder.ToString(), addScriptTags: true);
	}
}
