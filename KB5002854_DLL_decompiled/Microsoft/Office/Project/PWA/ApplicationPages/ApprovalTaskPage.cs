using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class ApprovalTaskPage : PJWebPage
{
	protected SPList List;

	protected SPListItem m_task;

	protected string m_taskData;

	protected string m_taskName;

	protected SPWorkflowAssociation assocTemplate;

	protected PageProperty idPageProperty;

	protected Guid projectUid = Guid.Empty;

	protected InputFormTextBox Comments;

	protected Literal litInstructions;

	protected HtmlInputHidden isPopup;

	protected HtmlInputHidden txtComments;

	protected HtmlInputHidden commandName;

	private bool bReadOnly;

	private Hashtable htExtended;

	private string redirectUrl = string.Empty;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ApprovalTask;
		}
	}

	protected string RedirectUrl => redirectUrl;

	protected string IsReadOnly
	{
		get
		{
			if (!bReadOnly)
			{
				return "0";
			}
			return "1";
		}
	}

	public override void PJWebPage_OnLoad(EventArgs ea)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		string text = ((Page)(object)this).Request.QueryString["List"];
		if (text != null)
		{
			List = base.PjContext.Web.Lists[new Guid(text)];
			try
			{
				m_task = List.GetItemById(Convert.ToInt32(((Page)(object)this).Request.Params["ID"]));
			}
			catch
			{
				throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
			}
			try
			{
				new Guid((string)((SPItem)m_task)["WorkflowInstanceID"]);
			}
			catch
			{
				throw new SPException(PJUtility.GetLocalizedString("WORKFLOW_TASK_APPROVAL_INVALID_CONTENT_TYPE"));
			}
			PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_APPROVALTASK");
			InitRibbon();
			htExtended = SPWorkflowTask.GetExtendedPropertiesAsHashtable(m_task);
			m_taskName = (string)((SPItem)m_task)["Title"];
			idPageProperty.Title = m_taskName;
			if (!((Control)(object)this).Page.IsPostBack)
			{
				FetchTaskInfo();
			}
			else
			{
				if (SPContext.Current.IsPopUI)
				{
					redirectUrl = "Close";
				}
				else
				{
					redirectUrl = "Default.aspx";
				}
				DoAction();
				if (SPContext.Current.IsPopUI)
				{
					CloseForm();
				}
			}
			LogUserEngagement("ApprovalTask");
			return;
		}
		throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
	}

	private void InitRibbon()
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.projectmanagers.js"), false);
		InitRibbon(RibbonTab.Ribbon_Tabs_ApprovalTask_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ApprovalTask_Home }, null);
	}

	protected void DoAction()
	{
		switch (commandName.Value.Trim())
		{
		case "Save":
			BtnSave_Click();
			break;
		case "Approve":
			BtnApprove_Click();
			break;
		case "Reject":
			BtnReject_Click();
			break;
		}
	}

	private void CloseForm()
	{
		((Page)(object)this).Response.Clear();
		((Page)(object)this).Response.Write("<script type='text/javascript'>window.frameElement.commonModalDialogClose(1, 'Close');</script>");
		((Page)(object)this).Response.End();
	}

	private void FetchTaskInfo()
	{
		GetTaskComments();
		GetProjectUid();
		string text = string.Empty;
		if (!projectUid.Equals(Guid.Empty))
		{
			text = PJUtility.BuildSiteRelativeUrl("ProjectDrillDown.aspx", new NameValueCollection { 
			{
				"ProjUid",
				projectUid.ToString()
			} }, base.PjContext.Web).ToString();
		}
		litInstructions.Text = string.Format(CultureInfo.InvariantCulture, PJUtility.GetLocalizedString("WORKFLOW_TASK_APPROVAL_PAGE_INSTRUCTIONS"), new object[1] { text });
		string strA = m_task[SPBuiltInFieldId.TaskStatus].ToString();
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,Tasks_Completed;", "core", (uint)base.PjContext.LanguageCulture.LCID);
		if (string.Compare(strA, localizedString, ignoreCase: true, base.PjContext.LocaleCulture) == 0)
		{
			bReadOnly = true;
		}
		else
		{
			bReadOnly = false;
		}
	}

	private void GetTaskComments()
	{
		try
		{
			string text = (string)((SPItem)m_task)["Comments"];
			if (text != null && text.Length > 0)
			{
				((TextBox)(object)Comments).Text = text;
			}
		}
		catch (ArgumentException)
		{
			if (htExtended.ContainsKey("Comments"))
			{
				((TextBox)(object)Comments).Text = (string)htExtended["Comments"];
			}
		}
	}

	private void GetProjectUid()
	{
		try
		{
			projectUid = new Guid(((SPItem)m_task)["ProjectUid"] as string);
		}
		catch (ArgumentException)
		{
			if (htExtended.ContainsKey("ProjectUid"))
			{
				projectUid = new Guid(htExtended["ProjectUid"].ToString());
			}
		}
	}

	private CultureInfo GetWebCulture()
	{
		return CultureInfo.GetCultureInfo((int)base.PjContext.Web.Language);
	}

	public void BtnSave_Click()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["Comments"] = txtComments.Value;
		SaveComments();
		SPWorkflowTask.AlterTask(m_task, hashtable, true);
	}

	public void BtnApprove_Click()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["Comments"] = txtComments.Value;
		hashtable[SPBuiltInFieldId.TaskStatus] = PJUtility.GetLocalizedString("WORKFLOW_TASK_APPROVAL_OUTCOME_APPROVED", GetWebCulture());
		SaveComments();
		SPWorkflowTask.AlterTask(m_task, hashtable, true);
	}

	public void BtnReject_Click()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["Comments"] = txtComments.Value;
		hashtable[SPBuiltInFieldId.TaskStatus] = PJUtility.GetLocalizedString("WORKFLOW_TASK_APPROVAL_OUTCOME_REJECTED", GetWebCulture());
		SaveComments();
		SPWorkflowTask.AlterTask(m_task, hashtable, true);
	}

	private void SaveComments()
	{
		try
		{
			GetProjectUid();
			WorkflowDataSet workflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadWorkflowStatus(projectUid, readAllStagesAndPhases: false);
			List<Guid> list = (from row in workflowDataSet.WorkflowStatus.OfType<WorkflowDataSet.WorkflowStatusRow>()
				where Workflow.IsInStage((Workflow.StageStatus)row.STAGE_STATUS)
				select row.STAGE_UID).ToList();
			if (list.Count > 0)
			{
				base.PjContext.PSI.WorkflowWebService.SetWorkflowStageStatusInformation(projectUid, list[0], txtComments.Value, 3, append: false);
			}
		}
		catch (SoapException e)
		{
			PSClientError pSClientError = new PSClientError(e);
			if (pSClientError.HasErrors)
			{
				PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
				for (int num = 0; num < allErrors.Length; num++)
				{
					PJUtility.SendTraceTag(1717646391u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, allErrors[num].ErrId.ToString());
				}
			}
		}
	}
}
