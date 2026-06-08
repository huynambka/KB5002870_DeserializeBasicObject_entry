using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class ChangeWorkflowPage : PJWebPage
{
	private struct EPTInfo
	{
		public Guid Uid { get; set; }

		public string Name { get; set; }
	}

	protected DropDownList cboEnterpriseProjectTypes;

	protected PWAButton btnOK;

	protected HtmlInputHidden idSelectedProjectTypeUid;

	protected Panel pnlDivChange;

	protected Panel pnlDivRestart;

	protected Panel pnlErrorRestart;

	protected Literal litCurrentEPT;

	private Guid projectUid;

	protected bool bRestart;

	private string redirectUrl;

	private IEnumerable<string> myErrorMessages;

	private Guid currentEPTUid;

	protected bool WasProjectCheckedOut { get; private set; }

	protected bool IsProjectEditable { get; private set; }

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ChangeWorkflow;
		}
	}

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((PJDlgMasterPage)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
		((PJDlgMasterPage)((Control)(object)this).Page.Master).OkButton.OnClientClick = "OkButton_ClientClick();";
	}

	public override void PJWebPage_OnLoad(EventArgs ea)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_CHANGEWORKFLOW");
		string qS = GetQS("projUid");
		if (string.IsNullOrEmpty(qS))
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
		projectUid = PJUtility.ParseGuid(qS);
		if (projectUid == Guid.Empty)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_PAGE_LOAD_FAILURE"));
		}
		string qS2 = GetQS("Restart");
		int result;
		if (string.IsNullOrEmpty(qS2))
		{
			bRestart = false;
		}
		else if (int.TryParse(qS2, out result) && result == 1)
		{
			bRestart = true;
		}
		myErrorMessages = CheckCurrentProject();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadData();
		}
		LogUserEngagement("ChangeWorkflow");
	}

	private void LoadData()
	{
		bool flag = !IsProjectEditable;
		pnlDivChange.Visible = !bRestart;
		pnlDivRestart.Visible = !flag && bRestart;
		pnlErrorRestart.Visible = flag && bRestart;
		WorkflowDataSet workflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadWorkflowStatus(projectUid, readAllStagesAndPhases: false);
		if (workflowDataSet.WorkflowInstance.Count > 0)
		{
			litCurrentEPT.Text = HttpUtility.HtmlEncode(workflowDataSet.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_NAME);
			currentEPTUid = workflowDataSet.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
		}
		else
		{
			currentEPTUid = Guid.Empty;
		}
		IEnumerable<EPTInfo> dataSource = ReadDataFromServer();
		cboEnterpriseProjectTypes.DataSource = dataSource;
		cboEnterpriseProjectTypes.DataTextField = "Name";
		cboEnterpriseProjectTypes.DataValueField = "Uid";
		cboEnterpriseProjectTypes.DataBind();
		if (!IsProjectEditable)
		{
			pnlDivChange.Enabled = false;
			redirectUrl = "error";
			string clientErrorMessageArrayString = GetClientErrorMessageArrayString(myErrorMessages);
			((Page)(object)this).ClientScript.RegisterArrayDeclaration("errStrs", clientErrorMessageArrayString);
		}
	}

	private IEnumerable<EPTInfo> ReadDataFromServer()
	{
		WorkflowDataSet workflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadAvailableEnterpriseProjectTypes();
		if (currentEPTUid != Guid.Empty)
		{
			RemoveEPTFromDataSet(workflowDataSet, currentEPTUid);
		}
		return (from row in workflowDataSet.EnterpriseProjectType.OfType<WorkflowDataSet.EnterpriseProjectTypeRow>()
			select new EPTInfo
			{
				Uid = row.ENTERPRISE_PROJECT_TYPE_UID,
				Name = row.ENTERPRISE_PROJECT_TYPE_NAME
			}).OrderBy((EPTInfo row) => row.Name, StringComparer.Create(base.PjContext.LocaleCulture, ignoreCase: true));
	}

	private void RemoveEPTFromDataSet(WorkflowDataSet dsWorkflow, Guid eptUid)
	{
		foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in dsWorkflow.EnterpriseProjectTypePDPs)
		{
			if (enterpriseProjectTypePDP.ENTERPRISE_PROJECT_TYPE_UID == eptUid)
			{
				enterpriseProjectTypePDP.Delete();
			}
		}
		foreach (WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartment in dsWorkflow.EnterpriseProjectTypeDepartments)
		{
			if (enterpriseProjectTypeDepartment.ENTERPRISE_PROJECT_TYPE_UID == eptUid)
			{
				enterpriseProjectTypeDepartment.Delete();
			}
		}
		dsWorkflow.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(eptUid)?.Delete();
		dsWorkflow.AcceptChanges();
	}

	private void OkButton_Click(object sender, EventArgs e)
	{
		//IL_01aa: Expected O, but got Unknown
		try
		{
			Guid empty = Guid.Empty;
			if (bRestart)
			{
				WorkflowDataSet workflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadWorkflowStatus(projectUid, readAllStagesAndPhases: false);
				if (workflowDataSet.WorkflowInstance.Count == 0)
				{
					return;
				}
				empty = workflowDataSet.WorkflowInstance[0].ENTERPRISE_PROJECT_TYPE_UID;
			}
			else
			{
				string sGuid = idSelectedProjectTypeUid.Value.Trim();
				empty = PJUtility.ParseGuid(sGuid);
				if (empty == Guid.Empty)
				{
					return;
				}
			}
			if (IsProjectEditable)
			{
				if (!WasProjectCheckedOut)
				{
					base.PjContext.PSI.PWAWebService.ProjectCheckOutProject(projectUid, ProjectDetailPages.PDP_SESSION_GUID, "Check out project to update the workflow");
				}
				if (SPUtility.ValidateFormDigest())
				{
					base.PjContext.PSI.WorkflowWebService.UpdateProjectWorkflow(projectUid, empty);
				}
				if (!WasProjectCheckedOut)
				{
					base.PjContext.PSI.PWAWebService.ProjectQueueCheckInProject(PSUtility.NewSequentialUid(), projectUid, force: false, ProjectDetailPages.PDP_SESSION_GUID, "Check in project to update the workflow");
				}
			}
		}
		catch (SoapException e2)
		{
			List<string> list = new List<string>();
			HashSet<PSErrorID> hashSet = new HashSet<PSErrorID>();
			PSClientError pSClientError = new PSClientError(e2);
			if (pSClientError.HasErrors)
			{
				PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					if (!hashSet.Contains(allErrors[i].ErrId))
					{
						hashSet.Add(allErrors[i].ErrId);
						list.Add(ErrorInfo.GetErrorText(allErrors[i]));
					}
				}
			}
			string clientErrorMessageArrayString = GetClientErrorMessageArrayString(list);
			((Page)(object)this).ClientScript.RegisterArrayDeclaration("errStrs", clientErrorMessageArrayString);
			redirectUrl = "error";
			return;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			string arrayValue = $"[\"{((Exception)(object)ex2).Message}\"]";
			((Page)(object)this).ClientScript.RegisterArrayDeclaration("errStrs", arrayValue);
			redirectUrl = "error";
			return;
		}
		redirectUrl = base.PjContext.SitePath + "/ProjectDrillDown.aspx?projUid=" + projectUid.ToString();
	}

	private static string GetClientErrorMessageArrayString(IEnumerable<string> errorMessages)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		if (errorMessages != null)
		{
			foreach (string errorMessage in errorMessages)
			{
				stringBuilder.AppendFormat("\"{0}\",", errorMessage);
			}
		}
		if (stringBuilder.Length > 1)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	protected string GetRedirectUrl()
	{
		return redirectUrl;
	}

	protected int GetReadOnlyState()
	{
		if (!IsProjectEditable)
		{
			return 1;
		}
		return 0;
	}

	private IEnumerable<string> CheckCurrentProject()
	{
		List<string> list = new List<string>();
		ProjectDataSet projectDataSet = base.PjContext.PSI.PWAWebService.ProjectReadProjectEntities(projectUid, 1, DataStoreEnum.WorkingStore);
		if (projectDataSet.Project[0].IsPROJ_CHECKOUTBYNull())
		{
			WasProjectCheckedOut = false;
			IsProjectEditable = true;
		}
		else
		{
			Guid pROJ_CHECKOUTBY = projectDataSet.Project[0].PROJ_CHECKOUTBY;
			Guid guid = Guid.Empty;
			if (!projectDataSet.Project[0].IsPROJ_SESSION_UIDNull())
			{
				guid = projectDataSet.Project[0].PROJ_SESSION_UID;
			}
			if (pROJ_CHECKOUTBY == Guid.Empty)
			{
				WasProjectCheckedOut = false;
				IsProjectEditable = true;
			}
			else
			{
				WasProjectCheckedOut = true;
				if (pROJ_CHECKOUTBY == base.PjContext.UserGuid)
				{
					if (guid == ProjectDetailPages.PDP_SESSION_GUID)
					{
						IsProjectEditable = true;
					}
					else
					{
						IsProjectEditable = false;
						list.Add(PJUtility.PJEscape(PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOCHECKEDOUTINOTHERSESSION")));
					}
				}
				else
				{
					IsProjectEditable = false;
					list.Add(PJUtility.PJEscape(PJUtility.GetLocalizedString("WORKFLOW_CHANGE_WORKFLOW_PAGE_ERROR_PROJECT_CHECKED_OUT")));
				}
			}
		}
		return list;
	}
}
