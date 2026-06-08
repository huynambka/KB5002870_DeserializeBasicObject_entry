using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

public class ProjectPolicyConfig : LayoutsPageBase
{
	private const string ResourceNameSpace = "dlcpolicy";

	private const string DisplayStyleNone = "none";

	protected TextBox textBoxName;

	protected TextBox textBoxDescription;

	protected CustomValidator policyNameCustomValidator;

	protected RadioButton radioButtonNoCloseDelete;

	protected RadioButton radioButtonDelete;

	protected RadioButton radioButtonCloseDelete;

	protected RadioButton radioButtonWorkflow;

	protected HtmlControl sectionDelete;

	protected DropDownList dropDownListFieldOnDelete;

	protected TextBox textBoxTimePeriodOnDelete;

	protected DropDownList dropDownListTimePeriodOnDelete;

	protected HtmlControl sectionClose;

	protected TextBox textBoxTimePeriodOnClose;

	protected DropDownList dropDownListTimePeriodOnClose;

	protected HtmlControl sectionWorkflow;

	protected DropDownList dropDownListWorkflow;

	protected TextBox textBoxTimePeriodOnWorkflow;

	protected DropDownList dropDownListTimePeriodOnWorkflow;

	protected CheckBox checkBoxWorkflowRecur;

	protected HtmlControl sectionWorkflowRecur;

	protected TextBox textBoxTimePeriodOnWorkflowRecur;

	protected DropDownList dropDownListTimePeriodOnWorkflowRecur;

	protected HtmlControl sectionDeleteOnClose;

	protected TextBox textBoxTimePeriodOnCloseDelete;

	protected DropDownList dropDownListTimePeriodOnCloseDelete;

	protected HtmlControl sectionEmailNotification;

	protected CheckBox checkBoxEmailNotification;

	protected HtmlControl sectionEmailNotificationOption;

	protected TextBox textBoxTimePeriodOnEmailNotification;

	protected DropDownList dropDownListTimePeriodOnEmailNotification;

	protected CheckBox checkBoxEmailFollowUp;

	protected HtmlControl sectionEmailFollowUpOption;

	protected TextBox textBoxTimePeriodOnEmailFollowUp;

	protected DropDownList dropDownListTimePeriodOnEmailFollowUp;

	protected HtmlControl sectionPostpone;

	protected CheckBox checkBoxPostpone;

	protected HtmlControl sectionPostponeOption;

	protected TextBox textBoxTimePeriodOnPostpone;

	protected DropDownList dropDownListTimePeriodOnPostpone;

	protected CheckBox checkBoxCloseToReadOnly;

	protected Button buttonDelete;

	protected CustomValidator deletePolicyCustomValidator;

	private string strCTId;

	private SPContentType ctype;

	private ProjectPolicy projectPolicy;

	protected bool isNewProjectPolicyValue;

	protected bool isNewProjectPolicyInit;

	private bool isDeleteButtonClicked;

	protected override bool RequireSiteAdministrator => true;

	public override string PageToRedirectOnCancel => "ProjectPolicies.aspx";

	protected bool IsNewProjectPolicy
	{
		get
		{
			if (!isNewProjectPolicyInit)
			{
				strCTId = ((Page)this).Request.QueryString["ctype"];
				isNewProjectPolicyValue = string.IsNullOrEmpty(strCTId);
				isNewProjectPolicyInit = true;
			}
			return isNewProjectPolicyValue;
		}
	}

	public ProjectPolicyConfig()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (!IsNewProjectPolicy)
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(strCTId);
			ctype = ((UnsecuredLayoutsPageBase)this).Site.RootWeb.ContentTypes[val];
			projectPolicy = ProjectPolicy.GetProjectPolicy(ctype);
			buttonDelete.Visible = true;
		}
		else
		{
			buttonDelete.Visible = false;
		}
		if (projectPolicy != null)
		{
			textBoxName.Text = projectPolicy.Name;
			textBoxDescription.Text = projectPolicy.Description;
			checkBoxCloseToReadOnly.Checked = projectPolicy.CloseToReadOnly;
		}
		else
		{
			checkBoxCloseToReadOnly.Checked = false;
		}
		PopulateCloseAndDeleteSection();
	}

	private void PopulateCloseAndDeleteSection()
	{
		PopulateFieldDropDownList(dropDownListFieldOnDelete);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnDelete);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnClose);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnWorkflow);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnWorkflowRecur);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnCloseDelete);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnEmailNotification);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnEmailFollowUp);
		PopulateTimePeriodDropDownList(dropDownListTimePeriodOnPostpone);
		if (projectPolicy == null)
		{
			SetRadioButtons(isNoCloseDelete: true, isDelete: false, isCloseDelete: false, isWorkflow: false);
			SetCloseDeleteSections("none", "none", "none", "none", "none", "none");
			SetIndexOnDropDownLists(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			SetTextBoxes(0, 0, 0, 0, 0, 3, 14, 1);
			PopulateEmailSection(allowEmailNotification: true, allowEmailFollowup: true, showEmailSection: false);
			PopulateWorkflowSection(allowWorkflowRecur: false, string.Empty);
			PopulatePostponeSection(allowPostpone: true);
			return;
		}
		if (projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.Delete)
		{
			SetRadioButtons(isNoCloseDelete: false, isDelete: true, isCloseDelete: false, isWorkflow: false);
			SetCloseDeleteSections(string.Empty, "none", "none", "none", string.Empty, string.Empty);
			SetIndexOnDropDownLists(projectPolicy.FieldNameOnDelete, projectPolicy.TimePeriodOnDelete, string.Empty, string.Empty, string.Empty, string.Empty, projectPolicy.TimePeriodOnEmailNotification, projectPolicy.TimePeriodOnEmailFollowUp, projectPolicy.TimePeriodOnPostpone);
			SetTextBoxes(projectPolicy.NumberOfTimePeriodOnDelete, 0, 0, 0, 0, projectPolicy.NumberOfTimePeriodOnEmailNotification, projectPolicy.NumberOfTimePeriodOnEmailFollowUp, projectPolicy.NumberOfTimePeriodOnPostpone);
			PopulateEmailSection(projectPolicy.AllowEmailNotification, projectPolicy.AllowEmailFollowUp, showEmailSection: true);
		}
		else if (projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.CloseDelete)
		{
			SetRadioButtons(isNoCloseDelete: false, isDelete: false, isCloseDelete: true, isWorkflow: false);
			SetCloseDeleteSections("none", string.Empty, "none", string.Empty, string.Empty, string.Empty);
			SetIndexOnDropDownLists(string.Empty, string.Empty, projectPolicy.TimePeriodOnClose, string.Empty, string.Empty, projectPolicy.TimePeriodOnDelete, projectPolicy.TimePeriodOnEmailNotification, projectPolicy.TimePeriodOnEmailFollowUp, projectPolicy.TimePeriodOnPostpone);
			SetTextBoxes(0, projectPolicy.NumberOfTimePeriodOnClose, 0, 0, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.NumberOfTimePeriodOnEmailNotification, projectPolicy.NumberOfTimePeriodOnEmailFollowUp, projectPolicy.NumberOfTimePeriodOnPostpone);
			PopulateEmailSection(projectPolicy.AllowEmailNotification, projectPolicy.AllowEmailFollowUp, showEmailSection: true);
		}
		else if (projectPolicy.CloseDeleteOption == ProjectClosureDeletionOption.Workflow)
		{
			SetRadioButtons(isNoCloseDelete: false, isDelete: false, isCloseDelete: false, isWorkflow: true);
			SetCloseDeleteSections("none", "none", string.Empty, string.Empty, string.Empty, string.Empty);
			SetIndexOnDropDownLists(string.Empty, string.Empty, string.Empty, projectPolicy.TimePeriodOnWorkflow, projectPolicy.TimePeriodOnWorkflowRecur, projectPolicy.TimePeriodOnDelete, projectPolicy.TimePeriodOnEmailNotification, projectPolicy.TimePeriodOnEmailFollowUp, projectPolicy.TimePeriodOnPostpone);
			SetTextBoxes(0, 0, projectPolicy.NumberOfTimePeriodOnWorkflow, projectPolicy.NumberOfTimePeriodOnWorkflowRecur, projectPolicy.NumberOfTimePeriodOnDelete, projectPolicy.NumberOfTimePeriodOnEmailNotification, projectPolicy.NumberOfTimePeriodOnEmailFollowUp, projectPolicy.NumberOfTimePeriodOnPostpone);
			PopulateEmailSection(projectPolicy.AllowEmailNotification, projectPolicy.AllowEmailFollowUp, showEmailSection: true);
		}
		else
		{
			SetRadioButtons(isNoCloseDelete: true, isDelete: false, isCloseDelete: false, isWorkflow: false);
			SetCloseDeleteSections("none", "none", "none", "none", "none", "none");
			SetIndexOnDropDownLists(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
			SetTextBoxes(0, 0, 0, 0, 0, 3, 14, 1);
			PopulateEmailSection(allowEmailNotification: true, allowEmailFollowup: true, showEmailSection: false);
		}
		PopulateWorkflowSection(projectPolicy.AllowWorkflowRecur, projectPolicy.WorkflowId);
		PopulatePostponeSection(projectPolicy.AllowPostpone);
	}

	private void SetRadioButtons(bool isNoCloseDelete, bool isDelete, bool isCloseDelete, bool isWorkflow)
	{
		radioButtonNoCloseDelete.Checked = isNoCloseDelete;
		radioButtonDelete.Checked = isDelete;
		radioButtonCloseDelete.Checked = isCloseDelete;
		radioButtonWorkflow.Checked = isWorkflow;
	}

	private void SetCloseDeleteSections(string deleteStyle, string closeStyle, string workflowStyle, string deleteOnCloseStyle, string emailStyle, string postponeStyle)
	{
		sectionDelete.Style.Add(HtmlTextWriterStyle.Display, deleteStyle);
		sectionClose.Style.Add(HtmlTextWriterStyle.Display, closeStyle);
		sectionWorkflow.Style.Add(HtmlTextWriterStyle.Display, workflowStyle);
		sectionDeleteOnClose.Style.Add(HtmlTextWriterStyle.Display, deleteOnCloseStyle);
		sectionEmailNotification.Style.Add(HtmlTextWriterStyle.Display, emailStyle);
		sectionPostpone.Style.Add(HtmlTextWriterStyle.Display, postponeStyle);
	}

	private void SetIndexOnDropDownLists(string fieldOnDelete, string timePeriodOnDelete, string timePeriodOnClose, string timePeriodOnWorkflow, string timePeriodOnWorkflowRecur, string timePeriodOnCloseDelete, string timePeriodOnEmailNotification, string timePeriodOnEmailFollowUp, string timePeriodOnPostpone)
	{
		SetSelectedIndexOnDropDownList(dropDownListFieldOnDelete, fieldOnDelete, ProjectPolicyFieldNames.ProjectCloseDate);
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnDelete, timePeriodOnDelete, "months");
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnClose, timePeriodOnClose, "years");
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnWorkflow, timePeriodOnWorkflow, "months");
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnWorkflowRecur, timePeriodOnWorkflowRecur, "months");
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnCloseDelete, timePeriodOnCloseDelete, "months");
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnEmailNotification, timePeriodOnEmailNotification, "months");
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnEmailFollowUp, timePeriodOnEmailFollowUp, "days");
		SetSelectedIndexOnDropDownList(dropDownListTimePeriodOnPostpone, timePeriodOnPostpone, "months");
	}

	private void SetTextBoxes(int timePeriodOnDelete, int timePeriodOnClose, int timePeriodOnWorkflow, int timePeriodOnWorkflowRecur, int timePeriodOnCloseDelete, int timePeriodOnEmailNotification, int timePeriodOnEmailFollowUp, int timePeriodOnPostpone)
	{
		textBoxTimePeriodOnDelete.Text = timePeriodOnDelete.ToString(NumberFormatInfo.InvariantInfo);
		textBoxTimePeriodOnClose.Text = timePeriodOnClose.ToString(NumberFormatInfo.InvariantInfo);
		textBoxTimePeriodOnWorkflow.Text = timePeriodOnWorkflow.ToString(NumberFormatInfo.InvariantInfo);
		textBoxTimePeriodOnWorkflowRecur.Text = timePeriodOnWorkflowRecur.ToString(NumberFormatInfo.InvariantInfo);
		textBoxTimePeriodOnCloseDelete.Text = timePeriodOnCloseDelete.ToString(NumberFormatInfo.InvariantInfo);
		textBoxTimePeriodOnEmailNotification.Text = timePeriodOnEmailNotification.ToString(NumberFormatInfo.InvariantInfo);
		textBoxTimePeriodOnEmailFollowUp.Text = timePeriodOnEmailFollowUp.ToString(NumberFormatInfo.InvariantInfo);
		textBoxTimePeriodOnPostpone.Text = timePeriodOnPostpone.ToString(NumberFormatInfo.InvariantInfo);
	}

	private void PopulateWorkflowSection(bool allowWorkflowRecur, string workflowId)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		if (allowWorkflowRecur)
		{
			checkBoxWorkflowRecur.Checked = true;
			sectionWorkflowRecur.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
		}
		else
		{
			checkBoxWorkflowRecur.Checked = false;
			sectionWorkflowRecur.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
		dropDownListWorkflow.Items.Clear();
		dropDownListWorkflow.SelectedIndex = 0;
		Guid result = Guid.Empty;
		bool flag = false;
		if (!string.IsNullOrEmpty(workflowId))
		{
			flag = Guid.TryParse(workflowId, out result);
		}
		int num = 0;
		foreach (SPWorkflowAssociation item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Site.RootWeb.WorkflowAssociations)
		{
			SPWorkflowAssociation val = item;
			dropDownListWorkflow.Items.Add(new ListItem(val.Name, val.Id.ToString()));
			if (flag && result.Equals(val.Id))
			{
				dropDownListWorkflow.SelectedIndex = num;
			}
			num++;
		}
	}

	private void PopulateEmailSection(bool allowEmailNotification, bool allowEmailFollowup, bool showEmailSection)
	{
		checkBoxEmailNotification.Checked = allowEmailNotification;
		checkBoxEmailFollowUp.Checked = allowEmailFollowup;
		if (showEmailSection && allowEmailNotification)
		{
			sectionEmailNotificationOption.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			if (allowEmailFollowup)
			{
				sectionEmailFollowUpOption.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
			}
			else
			{
				sectionEmailFollowUpOption.Style.Add(HtmlTextWriterStyle.Display, "none");
			}
		}
		else
		{
			sectionEmailNotificationOption.Style.Add(HtmlTextWriterStyle.Display, "none");
			sectionEmailFollowUpOption.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
	}

	private void PopulatePostponeSection(bool allowPostpone)
	{
		if (allowPostpone)
		{
			checkBoxPostpone.Checked = true;
			sectionPostponeOption.Style.Add(HtmlTextWriterStyle.Display, string.Empty);
		}
		else
		{
			checkBoxPostpone.Checked = false;
			sectionPostponeOption.Style.Add(HtmlTextWriterStyle.Display, "none");
		}
	}

	protected void BtnOK_Click(object o, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (!((Page)this).IsValid)
		{
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			bool flag = false;
			if (projectPolicy == null)
			{
				projectPolicy = ProjectPolicy.CreateProjectPolicy(((UnsecuredLayoutsPageBase)this).Site, textBoxName.Text.Trim());
				flag = true;
			}
			bool flag2 = SaveProjectPolicy();
			if (!flag && flag2)
			{
				ProjectPolicyItemListUtility.UpdateProjectPolicyItemsOnProjectPolicyChange(((UnsecuredLayoutsPageBase)this).Site, projectPolicy);
			}
			val.End(((UnsecuredLayoutsPageBase)this).PageToRedirectOnCancel, (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void BtnDelete_Click(object o, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		isDeleteButtonClicked = true;
		deletePolicyCustomValidator.Validate();
		isDeleteButtonClicked = false;
		if (deletePolicyCustomValidator.IsValid)
		{
			if (projectPolicy != null)
			{
				SPList projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(((UnsecuredLayoutsPageBase)this).Site);
				ProjectPolicy.DeleteProjectPolicy(((UnsecuredLayoutsPageBase)this).Site, projectPolicyItemList, projectPolicy);
			}
			SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).PageToRedirectOnCancel, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	private bool SaveProjectPolicy()
	{
		bool flag = false;
		if (radioButtonDelete.Checked)
		{
			flag |= projectPolicy.CloseDeleteOption != ProjectClosureDeletionOption.Delete;
			projectPolicy.CloseDeleteOption = ProjectClosureDeletionOption.Delete;
			projectPolicy.WorkflowId = string.Empty;
			projectPolicy.NumberOfTimePeriodOnWorkflow = 0;
			projectPolicy.TimePeriodOnWorkflow = "months";
			projectPolicy.AllowWorkflowRecur = false;
			projectPolicy.NumberOfTimePeriodOnWorkflowRecur = 0;
			projectPolicy.TimePeriodOnWorkflowRecur = "months";
			projectPolicy.NumberOfTimePeriodOnClose = 0;
			projectPolicy.TimePeriodOnClose = "years";
			flag |= projectPolicy.FieldNameOnDelete != dropDownListFieldOnDelete.SelectedValue;
			projectPolicy.FieldNameOnDelete = dropDownListFieldOnDelete.SelectedValue;
			int integerFromString = GetIntegerFromString(textBoxTimePeriodOnDelete.Text, 0);
			flag |= projectPolicy.NumberOfTimePeriodOnDelete != integerFromString;
			projectPolicy.NumberOfTimePeriodOnDelete = integerFromString;
			flag |= projectPolicy.TimePeriodOnDelete != dropDownListTimePeriodOnDelete.SelectedValue;
			projectPolicy.TimePeriodOnDelete = dropDownListTimePeriodOnDelete.SelectedValue;
			flag |= SaveProjectPolicyHelper();
		}
		else if (radioButtonCloseDelete.Checked)
		{
			flag |= projectPolicy.CloseDeleteOption != ProjectClosureDeletionOption.CloseDelete;
			projectPolicy.CloseDeleteOption = ProjectClosureDeletionOption.CloseDelete;
			projectPolicy.WorkflowId = string.Empty;
			projectPolicy.NumberOfTimePeriodOnWorkflow = 0;
			projectPolicy.TimePeriodOnWorkflow = "months";
			projectPolicy.AllowWorkflowRecur = false;
			projectPolicy.NumberOfTimePeriodOnWorkflowRecur = 0;
			projectPolicy.TimePeriodOnWorkflowRecur = "months";
			int integerFromString2 = GetIntegerFromString(textBoxTimePeriodOnClose.Text, 0);
			flag |= projectPolicy.NumberOfTimePeriodOnClose != integerFromString2;
			projectPolicy.NumberOfTimePeriodOnClose = integerFromString2;
			flag |= projectPolicy.TimePeriodOnClose != dropDownListTimePeriodOnClose.SelectedValue;
			projectPolicy.TimePeriodOnClose = dropDownListTimePeriodOnClose.SelectedValue;
			projectPolicy.FieldNameOnDelete = ProjectPolicyFieldNames.ProjectCloseDate;
			int integerFromString3 = GetIntegerFromString(textBoxTimePeriodOnCloseDelete.Text, 0);
			flag |= projectPolicy.NumberOfTimePeriodOnDelete != integerFromString3;
			projectPolicy.NumberOfTimePeriodOnDelete = integerFromString3;
			flag |= projectPolicy.TimePeriodOnDelete != dropDownListTimePeriodOnCloseDelete.SelectedValue;
			projectPolicy.TimePeriodOnDelete = dropDownListTimePeriodOnCloseDelete.SelectedValue;
			flag |= SaveProjectPolicyHelper();
		}
		else if (radioButtonWorkflow.Checked)
		{
			flag |= projectPolicy.CloseDeleteOption != ProjectClosureDeletionOption.Workflow;
			projectPolicy.CloseDeleteOption = ProjectClosureDeletionOption.Workflow;
			if (dropDownListWorkflow.Items.Count > 0)
			{
				flag |= projectPolicy.WorkflowId != dropDownListWorkflow.SelectedValue;
				projectPolicy.WorkflowId = dropDownListWorkflow.SelectedValue;
			}
			else
			{
				projectPolicy.WorkflowId = string.Empty;
			}
			int integerFromString4 = GetIntegerFromString(textBoxTimePeriodOnWorkflow.Text, 0);
			flag |= projectPolicy.NumberOfTimePeriodOnWorkflow != integerFromString4;
			projectPolicy.NumberOfTimePeriodOnWorkflow = integerFromString4;
			flag |= projectPolicy.TimePeriodOnWorkflow != dropDownListTimePeriodOnWorkflow.SelectedValue;
			projectPolicy.TimePeriodOnWorkflow = dropDownListTimePeriodOnWorkflow.SelectedValue;
			flag |= projectPolicy.AllowWorkflowRecur == checkBoxWorkflowRecur.Checked;
			projectPolicy.AllowWorkflowRecur = checkBoxWorkflowRecur.Checked;
			int integerFromString5 = GetIntegerFromString(textBoxTimePeriodOnWorkflowRecur.Text, 0);
			flag |= projectPolicy.NumberOfTimePeriodOnWorkflowRecur != integerFromString5;
			projectPolicy.NumberOfTimePeriodOnWorkflowRecur = integerFromString5;
			flag |= projectPolicy.TimePeriodOnWorkflowRecur != dropDownListTimePeriodOnWorkflowRecur.SelectedValue;
			projectPolicy.TimePeriodOnWorkflowRecur = dropDownListTimePeriodOnWorkflowRecur.SelectedValue;
			projectPolicy.NumberOfTimePeriodOnClose = 0;
			projectPolicy.TimePeriodOnClose = "years";
			projectPolicy.FieldNameOnDelete = ProjectPolicyFieldNames.ProjectCloseDate;
			int integerFromString6 = GetIntegerFromString(textBoxTimePeriodOnCloseDelete.Text, 0);
			flag |= projectPolicy.NumberOfTimePeriodOnDelete != integerFromString6;
			projectPolicy.NumberOfTimePeriodOnDelete = integerFromString6;
			flag |= projectPolicy.TimePeriodOnDelete != dropDownListTimePeriodOnCloseDelete.SelectedValue;
			projectPolicy.TimePeriodOnDelete = dropDownListTimePeriodOnCloseDelete.SelectedValue;
			flag |= SaveProjectPolicyHelper();
		}
		else
		{
			flag |= projectPolicy.CloseDeleteOption != ProjectClosureDeletionOption.NoCloseDelete;
			projectPolicy.CloseDeleteOption = ProjectClosureDeletionOption.NoCloseDelete;
			projectPolicy.WorkflowId = string.Empty;
			projectPolicy.NumberOfTimePeriodOnWorkflow = 0;
			projectPolicy.TimePeriodOnWorkflow = "months";
			projectPolicy.AllowWorkflowRecur = false;
			projectPolicy.NumberOfTimePeriodOnWorkflowRecur = 0;
			projectPolicy.TimePeriodOnWorkflowRecur = "months";
			projectPolicy.NumberOfTimePeriodOnClose = 0;
			projectPolicy.TimePeriodOnClose = "years";
			projectPolicy.FieldNameOnDelete = ProjectPolicyFieldNames.ProjectCloseDate;
			projectPolicy.NumberOfTimePeriodOnDelete = 0;
			projectPolicy.TimePeriodOnDelete = "months";
			projectPolicy.AllowEmailNotification = true;
			projectPolicy.NumberOfTimePeriodOnEmailNotification = 3;
			projectPolicy.TimePeriodOnEmailNotification = "months";
			projectPolicy.AllowEmailFollowUp = true;
			projectPolicy.NumberOfTimePeriodOnEmailFollowUp = 14;
			projectPolicy.TimePeriodOnEmailFollowUp = "days";
			projectPolicy.AllowPostpone = false;
			projectPolicy.NumberOfTimePeriodOnPostpone = 0;
			projectPolicy.TimePeriodOnPostpone = "months";
		}
		projectPolicy.CloseToReadOnly = checkBoxCloseToReadOnly.Checked;
		projectPolicy.Save();
		projectPolicy.Name = textBoxName.Text.Trim();
		projectPolicy.Description = textBoxDescription.Text.Trim();
		projectPolicy.Update();
		return flag;
	}

	private bool SaveProjectPolicyHelper()
	{
		bool flag = false;
		flag |= projectPolicy.AllowEmailNotification == checkBoxEmailNotification.Checked;
		projectPolicy.AllowEmailNotification = checkBoxEmailNotification.Checked;
		int integerFromString = GetIntegerFromString(textBoxTimePeriodOnEmailNotification.Text, 0);
		flag |= projectPolicy.NumberOfTimePeriodOnEmailNotification != integerFromString;
		projectPolicy.NumberOfTimePeriodOnEmailNotification = integerFromString;
		flag |= projectPolicy.TimePeriodOnEmailNotification != dropDownListTimePeriodOnEmailNotification.SelectedValue;
		projectPolicy.TimePeriodOnEmailNotification = dropDownListTimePeriodOnEmailNotification.SelectedValue;
		flag |= projectPolicy.AllowEmailFollowUp == checkBoxEmailFollowUp.Checked;
		projectPolicy.AllowEmailFollowUp = checkBoxEmailFollowUp.Checked;
		int integerFromString2 = GetIntegerFromString(textBoxTimePeriodOnEmailFollowUp.Text, 0);
		flag |= projectPolicy.NumberOfTimePeriodOnEmailFollowUp != integerFromString2;
		projectPolicy.NumberOfTimePeriodOnEmailFollowUp = integerFromString2;
		flag |= projectPolicy.TimePeriodOnEmailFollowUp != dropDownListTimePeriodOnEmailFollowUp.SelectedValue;
		projectPolicy.TimePeriodOnEmailFollowUp = dropDownListTimePeriodOnEmailFollowUp.SelectedValue;
		flag |= projectPolicy.AllowPostpone == checkBoxPostpone.Checked;
		projectPolicy.AllowPostpone = checkBoxPostpone.Checked;
		int integerFromString3 = GetIntegerFromString(textBoxTimePeriodOnPostpone.Text, 0);
		flag |= projectPolicy.NumberOfTimePeriodOnPostpone != integerFromString3;
		projectPolicy.NumberOfTimePeriodOnPostpone = integerFromString3;
		flag |= projectPolicy.TimePeriodOnPostpone != dropDownListTimePeriodOnPostpone.SelectedValue;
		projectPolicy.TimePeriodOnPostpone = dropDownListTimePeriodOnPostpone.SelectedValue;
		return flag;
	}

	protected void ValidateProjectPolicyName(object source, ServerValidateEventArgs args)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		if (args == null)
		{
			return;
		}
		args.IsValid = true;
		string text = textBoxName.Text.Trim();
		try
		{
			SPContentType.ValidateName(text);
		}
		catch (SPException)
		{
			args.IsValid = false;
			policyNameCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyconfig_nameanddescription_policyname_error_nameisinvalid"));
		}
		if (!args.IsValid || (projectPolicy != null && text.Equals(projectPolicy.Name, StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}
		foreach (SPContentType item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Site.RootWeb.ContentTypes)
		{
			SPContentType val = item;
			if (text.Equals(val.Name, StringComparison.OrdinalIgnoreCase))
			{
				args.IsValid = false;
				policyNameCustomValidator.ErrorMessage = SPHttpUtility.HtmlEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyconfig_nameanddescription_policyname_error_nameisused"));
				break;
			}
		}
	}

	protected void ValidateDeleteProjectPolicy(object source, ServerValidateEventArgs args)
	{
		if (args != null)
		{
			args.IsValid = true;
			if (isDeleteButtonClicked && projectPolicy != null)
			{
				SPList projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(((UnsecuredLayoutsPageBase)this).Site);
				args.IsValid = !ProjectPolicyItemListUtility.IsProjectPolicyInUse(projectPolicyItemList, projectPolicy);
			}
		}
	}

	private void PopulateTimePeriodDropDownList(DropDownList list)
	{
		list.Items.Clear();
		list.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_days"), "days"));
		list.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_months"), "months"));
		list.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_years"), "years"));
	}

	private void PopulateFieldDropDownList(DropDownList list)
	{
		list.Items.Clear();
		list.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyconfig_projectfield_datecreated"), ProjectPolicyFieldNames.ProjectCreateDate));
		list.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "projectpolicyconfig_projectfield_dateclosed"), ProjectPolicyFieldNames.ProjectCloseDate));
	}

	private static void SetSelectedIndexOnDropDownList(DropDownList list, string selectedValue, string defaultValue)
	{
		if (string.IsNullOrEmpty(selectedValue))
		{
			selectedValue = defaultValue;
		}
		for (int i = 0; i < list.Items.Count; i++)
		{
			string value = list.Items[i].Value;
			if (value.Equals(selectedValue, StringComparison.OrdinalIgnoreCase))
			{
				list.SelectedIndex = i;
				break;
			}
		}
	}

	private static int GetIntegerFromString(string value, int defaultValue)
	{
		if (!int.TryParse(value, out var result))
		{
			return defaultValue;
		}
		return result;
	}
}
