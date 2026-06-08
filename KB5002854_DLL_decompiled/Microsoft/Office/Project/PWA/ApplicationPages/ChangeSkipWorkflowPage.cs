using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ChangeSkipWorkflowPage : PJWebPage
{
	protected PWAButton BtnOKTop;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnOKBottom;

	protected PWAButton BtnCancelBottom;

	protected DropDownList cboSourceEPT;

	protected DropDownList cboDestinationEPT;

	protected DropDownList cboDestinationStage;

	protected RichItemSwapper idRichItemSwapper;

	protected HtmlInputHidden idSelectedProjectList;

	protected HtmlInputHidden idSourceEPT;

	protected HtmlInputHidden idDestinationEPT;

	protected HtmlInputHidden bSameEPT;

	protected HtmlInputHidden idDestinationStage;

	protected HtmlInputHidden bSameStage;

	private WorkflowDataSet dsWorkflowEPT;

	private WorkflowDataSet dsWorkflowStages;

	protected IEnumerable<Guid> noWFEPTs;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ChangeSkipWorkflow;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_CHANGESKIPWORKFLOW");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadDataFromServer();
			BindControls();
		}
		BtnCancelTop.AccessKey = "C";
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("ChangeSkipWorkflow");
	}

	private void LoadDataFromServer()
	{
		LoadEnterpriseProjectTypes();
		LoadWorkflowStages();
	}

	private void LoadEnterpriseProjectTypes()
	{
		base.PjContext.TryPSITag(914516u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			dsWorkflowEPT = psi.WorkflowWebService.ReadEnterpriseProjectTypeList();
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					PJUtility.SendTraceTag(930772530u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, allErrors[i].ErrId.ToString());
				}
			}
		}, () => false);
	}

	private void LoadWorkflowStages()
	{
		base.PjContext.TryPSITag(914517u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			dsWorkflowStages = psi.WorkflowWebService.ReadWorkflowStageList();
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					PJUtility.SendTraceTag(930772531u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, allErrors[i].ErrId.ToString());
				}
			}
		}, () => false);
	}

	private void BindControls()
	{
		DataView defaultView = dsWorkflowEPT.EnterpriseProjectType.DefaultView;
		defaultView.Sort = "ENTERPRISE_PROJECT_TYPE_NAME";
		cboSourceEPT.DataSource = defaultView;
		cboSourceEPT.DataValueField = "ENTERPRISE_PROJECT_TYPE_UID";
		cboSourceEPT.DataTextField = "ENTERPRISE_PROJECT_TYPE_NAME";
		cboSourceEPT.DataBind();
		ListItem item = new ListItem(PJUtility.GetLocalizedString("ADMIN_CHANGE_SKIP_WORKFLOW_NO_EPT_PROJECTS"), Guid.Empty.ToString());
		cboSourceEPT.Items.Add(item);
		cboDestinationEPT.DataSource = defaultView;
		cboDestinationEPT.DataValueField = "ENTERPRISE_PROJECT_TYPE_UID";
		cboDestinationEPT.DataTextField = "ENTERPRISE_PROJECT_TYPE_NAME";
		cboDestinationEPT.DataBind();
		defaultView = dsWorkflowStages.WorkflowStage.DefaultView;
		defaultView.Sort = "STAGE_NAME";
		cboDestinationStage.DataSource = defaultView;
		cboDestinationStage.DataTextField = "STAGE_NAME";
		cboDestinationStage.DataValueField = "STAGE_UID";
		cboDestinationStage.DataBind();
		noWFEPTs = (from row in dsWorkflowEPT.EnterpriseProjectType.OfType<WorkflowDataSet.EnterpriseProjectTypeRow>()
			where row.IsWORKFLOW_ASSOCIATION_UIDNull()
			select row.ENTERPRISE_PROJECT_TYPE_UID).ToList();
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e != null && e.CommandName == "Save")
		{
			SaveData();
		}
	}

	protected string GetNoWorkflowEPTs()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('{');
		stringBuilder.AppendFormat("\"{0}\":1", Guid.Empty.ToString());
		foreach (Guid noWFEPT in noWFEPTs)
		{
			stringBuilder.AppendFormat(",\"{0}\":1", noWFEPT.ToString());
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	private void SaveData()
	{
		if (string.IsNullOrEmpty(idSelectedProjectList.Value))
		{
			return;
		}
		WorkflowDataSet dsUpdate = new WorkflowDataSet();
		bool flag = bSameEPT.Value == "1";
		bool flag2 = bSameStage.Value == "1";
		Guid guid = PJUtility.ParseGuid(idSourceEPT.Value);
		Guid guid2 = PJUtility.ParseGuid(idDestinationEPT.Value);
		Guid sTAGE_UID = PJUtility.ParseGuid(idDestinationStage.Value);
		string[] array = idSelectedProjectList.Value.Split(',');
		List<Guid> list = new List<Guid>(array.Length);
		string[] array2 = array;
		foreach (string g in array2)
		{
			list.Add(new Guid(g));
		}
		if (flag)
		{
			AuditLogger.LogAudit(base.PjContext, base.PjContext.ContextInfo, (SharePointAuditOperation)220, (ProjectEntity)13, (ProjectAction)16);
		}
		else
		{
			AuditLogger.LogAudit(base.PjContext, base.PjContext.ContextInfo, (SharePointAuditOperation)218, (ProjectEntity)5, (ProjectAction)12);
		}
		foreach (Guid item in list)
		{
			WorkflowDataSet.UpdateProjectWorkflowsRow updateProjectWorkflowsRow = dsUpdate.UpdateProjectWorkflows.NewUpdateProjectWorkflowsRow();
			updateProjectWorkflowsRow.JOB_UID = PSUtility.NewSequentialUid();
			updateProjectWorkflowsRow.PROJ_UID = item;
			if (guid == Guid.Empty)
			{
				updateProjectWorkflowsRow.ENTERPRISE_PROJECT_TYPE_UID = guid2;
				updateProjectWorkflowsRow.SKIP_TO_CURRENT_STAGE = false;
				updateProjectWorkflowsRow.SetSTAGE_UIDNull();
			}
			else
			{
				updateProjectWorkflowsRow.ENTERPRISE_PROJECT_TYPE_UID = (flag ? guid : guid2);
				updateProjectWorkflowsRow.SKIP_TO_CURRENT_STAGE = flag2;
				if (flag2)
				{
					updateProjectWorkflowsRow.SetSTAGE_UIDNull();
				}
				else
				{
					updateProjectWorkflowsRow.STAGE_UID = sTAGE_UID;
				}
			}
			dsUpdate.UpdateProjectWorkflows.AddUpdateProjectWorkflowsRow(updateProjectWorkflowsRow);
		}
		base.PjContext.TryPSITag(914518u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.WorkflowWebService.QueueUpdateProjectWorkflows(dsUpdate);
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
		}, delegate(PSI psi, PSClientError errors)
		{
			SetPageErrorHeader(PJUtility.GetLocalizedString("ADMIN_CHANGE_SKIP_WORKFLOW_ERROR_TITLE"));
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int j = 0; j < allErrors.Length; j++)
				{
					PJUtility.SendTraceTag(930772532u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, allErrors[j].ErrId.ToString());
					_ = allErrors[j].ErrId;
					AddPageError(PJUtility.GetLocalizedString("SHARED_UNKNOWN_ERROR"));
				}
			}
			LoadDataFromServer();
			BindControls();
		}, () => false);
	}
}
