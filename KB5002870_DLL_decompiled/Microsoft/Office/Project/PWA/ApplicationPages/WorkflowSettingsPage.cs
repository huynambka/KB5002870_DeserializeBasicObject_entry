using System;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class WorkflowSettingsPage : PJWebPage
{
	protected InputFormSection idFormSectionWorkflowProxy;

	protected PWAButton BtnSave;

	protected PWAButton BtnCancel;

	protected TextBox idProxyUserAcct;

	protected HtmlInputHidden idPreviousProxy;

	protected HtmlInputHidden idError;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.WorkflowSettings;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_WORKFLOWSETTINGS");
		if (!base.PjContext.IsCentralAdmin)
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		AddClientIDReferences();
		if (string.IsNullOrEmpty(idProxyUserAcct.Text))
		{
			base.PjContext.TryPSITag(1122714u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				ResourceDataSet resourceDataSet = (base.PjContext.IsCentralAdmin ? base.PjContext.InProc.Workflow.ElevatedReadWorkflowProxyUser() : psi.WorkflowWebService.ReadWorkflowProxyUser());
				if (resourceDataSet != null && resourceDataSet.Resources.Count == 1)
				{
					HtmlInputHidden htmlInputHidden = idPreviousProxy;
					string value = (idProxyUserAcct.Text = resourceDataSet.Resources[0].WRES_ACCOUNT);
					htmlInputHidden.Value = value;
				}
			}, delegate(PSI psi, PSClientError errors)
			{
				if (errors.HasErrors)
				{
					PSErrorInfo[] allErrors = errors.GetAllErrors();
					for (int i = 0; i < allErrors.Length; i++)
					{
						HtmlInputHidden htmlInputHidden = idError;
						htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					}
				}
			}, () => false);
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idProxyUserAcct.DataBind();
		}
		BtnSave.AccessKey = "S";
		BtnCancel.AccessKey = "C";
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("WorkflowSettings");
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e == null || !(e.CommandName == "Save"))
		{
			return;
		}
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string newProxy = idProxyUserAcct.Text;
		if (string.Compare(newProxy, idPreviousProxy.Value, StringComparison.OrdinalIgnoreCase) == 0)
		{
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
		}
		base.PjContext.TryPSITag(1122715u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			Guid guid = Guid.Empty;
			ResourceDataSet resourceDataSet = (base.PjContext.IsCentralAdmin ? base.PjContext.InProc.PWA.ElevatedResourceReadUserListAll() : psi.PWAWebService.ResourceReadUserListAll());
			foreach (ResourceDataSet.ResourcesRow row in resourceDataSet.Resources.Rows)
			{
				if (string.Compare(row.WRES_ACCOUNT, newProxy, StringComparison.OrdinalIgnoreCase) == 0)
				{
					guid = row.RES_UID;
					break;
				}
			}
			if (guid != Guid.Empty)
			{
				if (base.PjContext.IsCentralAdmin)
				{
					base.PjContext.InProc.Workflow.ElevatedUpdateWorkflowProxyUser(guid);
				}
				else
				{
					psi.WorkflowWebService.UpdateWorkflowProxyUser(guid);
				}
				base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
			}
			HtmlInputHidden htmlInputHidden = idError;
			htmlInputHidden.Value = htmlInputHidden.Value + 2000 + ",";
		}, delegate(PSI psi, PSClientError errors)
		{
			if (errors.HasErrors)
			{
				PSErrorInfo[] allErrors = errors.GetAllErrors();
				for (int i = 0; i < allErrors.Length; i++)
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
				}
			}
		}, () => false);
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference((Control)(object)idFormSectionWorkflowProxy);
		AddClientIDReference(BtnCancel);
		AddClientIDReference(BtnSave);
		AddClientIDReference(idProxyUserAcct);
		AddClientIDReference(idPreviousProxy);
		AddClientIDReference(idError);
	}
}
