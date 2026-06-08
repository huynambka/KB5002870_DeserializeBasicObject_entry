using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class WorkflowPhaseDetailsPage : PJWebPage
{
	protected PageProperty idPageProperty;

	protected InputFormSection idFormSectionNameAndDescription;

	protected InputFormSection idFormSectionSystemIdentificationData;

	protected TextBox idName;

	protected HtmlTextArea idDescription;

	protected string sPhaseUid;

	protected Guid phaseUid;

	protected string phaseName;

	protected string phaseNameTruncated;

	protected bool phaseIsNew;

	protected WorkflowDataSet dsWorkflowDataSet;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idDataSet;

	protected string origPhaseName;

	protected string origPhaseDescription;

	protected PWAButton BtnSaveTop;

	protected PWAButton BtnCancelTop;

	protected PWAButton BtnSaveBottom;

	protected PWAButton BtnCancelBottom;

	protected Literal lblGuidValue;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.WorkflowPhaseDetails;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_WORKFLOWPHASEDETAILS");
		AddClientIDReferences();
		phaseUid = Guid.Empty;
		sPhaseUid = GetQS("phaseUid");
		if (string.IsNullOrEmpty(sPhaseUid))
		{
			phaseIsNew = true;
		}
		else
		{
			phaseIsNew = false;
		}
		if (phaseIsNew)
		{
			phaseNameTruncated = string.Empty;
			idPageProperty.Title = PJUtility.GetLocalizedString("ADMIN_WORKFLOW_PHASE_DETAILS_PAGE_TITLE");
			if (!((Control)(object)this).Page.IsPostBack)
			{
				lblGuidValue.Text = PSUtility.NewSequentialUid().ToString("D");
			}
		}
		else
		{
			if (!LoadGuid(sPhaseUid, out phaseUid))
			{
				throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
			}
			base.PjContext.TryPSITag(1906462u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				if (!((Control)(object)this).Page.IsPostBack)
				{
					dsWorkflowDataSet = psi.WorkflowWebService.ReadWorkflowPhase(phaseUid);
				}
				else
				{
					RebuildDataSetFromXml();
				}
				if (dsWorkflowDataSet.WorkflowPhase.Count == 0)
				{
					throw new ProjectServerUnauthorizedAccessException();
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
			lblGuidValue.Text = phaseUid.ToString("D");
			if (!Guid.Empty.Equals(phaseUid))
			{
				WorkflowDataSet.WorkflowPhaseRow row = dsWorkflowDataSet.WorkflowPhase[0];
				if (!((Control)(object)this).Page.IsPostBack)
				{
					idName.Text = PSDataTable.GetColumnAsString(row, "PHASE_NAME");
					idDescription.Value = PSDataTable.GetColumnAsString(row, "PHASE_DESCRIPTION");
				}
				phaseName = (origPhaseName = PSDataTable.GetColumnAsString(row, "PHASE_NAME"));
				origPhaseDescription = PSDataTable.GetColumnAsString(row, "PHASE_DESCRIPTION");
				phaseNameTruncated = ((phaseName.Length > 60) ? (phaseName.Substring(0, 60) + "...") : phaseName);
				idPageProperty.Title = phaseNameTruncated;
			}
		}
		BtnSaveTop.AccessKey = "S";
		BtnCancelTop.AccessKey = "C";
		idFormSectionSystemIdentificationData.Collapsed = true;
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("WorkflowPhaseDetails");
	}

	private static bool LoadGuid(string sGuid, out Guid guid)
	{
		guid = Guid.Empty;
		try
		{
			guid = new Guid(sGuid);
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		return true;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(BtnSaveTop);
		AddClientIDReference(BtnCancelTop);
		AddClientIDReference(BtnSaveBottom);
		AddClientIDReference(BtnCancelBottom);
		AddClientIDReference(idName);
		AddClientIDReference(idDescription);
		AddClientIDReference(idError);
		AddClientIDReference(idOperation);
		AddClientIDReference(idDataSet);
		AddClientIDReference(lblGuidValue);
		AddClientIDReference((Control)(object)idFormSectionSystemIdentificationData);
	}

	private void SavePhase()
	{
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		base.PjContext.TryPSITag(1906463u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			Guid guid = Guid.Empty;
			if (phaseIsNew)
			{
				if (lblGuidValue.Text.Length > 0 && !LoadGuid(lblGuidValue.Text, out guid))
				{
					guid = PSUtility.NewSequentialUid();
				}
			}
			else
			{
				guid = phaseUid;
			}
			WorkflowDataSet.WorkflowPhaseRow workflowPhaseRow;
			if (phaseIsNew)
			{
				dsWorkflowDataSet = new WorkflowDataSet();
				workflowPhaseRow = dsWorkflowDataSet.WorkflowPhase.NewWorkflowPhaseRow();
				workflowPhaseRow.PHASE_UID = guid;
			}
			else
			{
				workflowPhaseRow = dsWorkflowDataSet.WorkflowPhase[0];
			}
			workflowPhaseRow.PHASE_NAME = PJUtility.RemoveUnsafeControlCharacters(idName.Text.Trim());
			workflowPhaseRow.PHASE_DESCRIPTION = PJUtility.RemoveUnsafeControlCharacters(idDescription.Value.Trim());
			if (phaseIsNew)
			{
				dsWorkflowDataSet.WorkflowPhase.AddWorkflowPhaseRow(workflowPhaseRow);
			}
			if (phaseIsNew)
			{
				psi.WorkflowWebService.CreateWorkflowPhase(dsWorkflowDataSet);
			}
			else
			{
				psi.WorkflowWebService.UpdateWorkflowPhase(dsWorkflowDataSet);
			}
			base.PjContext.RedirectPWAPage("Admin/WorkflowPhases.aspx");
		}, delegate(PSI psi, PSClientError errors)
		{
			PSErrorInfo[] allErrors = errors.GetAllErrors();
			Dictionary<int, int> dictionary = new Dictionary<int, int>(allErrors.Length);
			for (int i = 0; i < allErrors.Length; i++)
			{
				if (!dictionary.ContainsKey((int)allErrors[i].ErrId))
				{
					HtmlInputHidden htmlInputHidden = idError;
					htmlInputHidden.Value = htmlInputHidden.Value + (int)allErrors[i].ErrId + ",";
					dictionary.Add((int)allErrors[i].ErrId, 1);
				}
			}
		}, () => false);
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (e != null && e.CommandName == "Save")
		{
			SavePhase();
		}
	}

	protected string GetPhasesDataSet()
	{
		if (dsWorkflowDataSet == null)
		{
			return string.Empty;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		dsWorkflowDataSet.WriteXml(stringWriter);
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	private void RebuildDataSetFromXml()
	{
		string value = idDataSet.Value;
		dsWorkflowDataSet = new WorkflowDataSet();
		if (value.Length > 0)
		{
			using (StringReader reader = new StringReader(value))
			{
				dsWorkflowDataSet.ReadXml(reader);
				dsWorkflowDataSet.AcceptChanges();
			}
		}
	}
}
