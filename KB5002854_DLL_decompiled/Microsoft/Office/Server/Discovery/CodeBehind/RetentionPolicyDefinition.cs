using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.SiteRetention.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class RetentionPolicyDefinition : LayoutsPageBase
{
	protected const int MaxFieldLength = 70;

	protected const int MaxDescriptionFieldRows = 3;

	protected const int MaxDescriptionFieldLength = 255;

	protected HtmlTextArea nameTextBox;

	protected HtmlTextArea descriptionTextBox;

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected Button btnSave;

	protected Button btnCancel;

	protected TableViewerControl tableViewer;

	protected CustomValidator customValidator;

	protected RequiredFieldValidator nameValidator;

	private SPPolicyDefinition m_policyDefinition;

	private SPPolicyStore m_policyStore;

	private SPPolicyStore PolicyStore
	{
		get
		{
			if (m_policyStore == null)
			{
				m_policyStore = new SPPolicyStore(SPContext.Current.Web);
			}
			return m_policyStore;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		nameTextBox.Attributes["maxlength"] = 70.ToString();
		HtmlTextArea htmlTextArea = nameTextBox;
		int cols = (descriptionTextBox.Cols = 70);
		htmlTextArea.Cols = cols;
		descriptionTextBox.Rows = 3;
		descriptionTextBox.Attributes["maxlength"] = 255.ToString(CultureInfo.InvariantCulture);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		m_policyDefinition = GetPolicyDefinition();
		if (m_policyDefinition == null)
		{
			m_policyDefinition = CreatePolicyDefinition();
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (m_policyDefinition.ObjectState != ChangeType.Add)
			{
				Literal literal = dlgTitleLiteral;
				Literal literal2 = windowTitleLiteral;
				string text = (nameTextBox.Value = SPHttpUtility.HtmlEncode(m_policyDefinition.Name));
				string text3 = (literal2.Text = text);
				literal.Text = text3;
				descriptionTextBox.Value = SPHttpUtility.HtmlEncode(m_policyDefinition.Description);
			}
		}
		else
		{
			nameTextBox.Focus();
		}
		tableViewer.Data = new RetentionTableViewerData(PolicyStore.GetPolicyRules(m_policyDefinition.Identity), m_policyDefinition.DefaultPolicyRuleConfigId);
		btnSave.Click += btnSave_Click;
		btnCancel.Click += btnCancel_Click;
	}

	private SPPolicyDefinition GetPolicyDefinition()
	{
		if (int.TryParse(((Page)this).Request.QueryString["ID"], out var result))
		{
			SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)PolicyStore.GetPolicyDefinition(result);
			sPPolicyDefinition.ResetChangeTracking();
			return sPPolicyDefinition;
		}
		return null;
	}

	private static SPPolicyDefinition CreatePolicyDefinition()
	{
		SPPolicyDefinition sPPolicyDefinition = SPPolicyStore.CreatePolicyDefinition();
		sPPolicyDefinition.Identity = Guid.NewGuid();
		sPPolicyDefinition.WhenCreatedUTC = DateTime.UtcNow;
		sPPolicyDefinition.Mode = Mode.Enforce;
		sPPolicyDefinition.Source = PolicySource.Local;
		sPPolicyDefinition.Workload = Workload.SharePoint;
		return sPPolicyDefinition;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		CloseForm();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_012f: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		m_policyDefinition.Name = nameTextBox.Value;
		m_policyDefinition.Description = descriptionTextBox.Value.Substring(0, Math.Min(descriptionTextBox.Value.Length, 255));
		m_policyDefinition.WhenChangedUTC = DateTime.UtcNow;
		m_policyDefinition.Scenario = PolicyScenario.Retention;
		RetentionTableViewerData retentionTableViewerData = (RetentionTableViewerData)tableViewer.Data;
		if (!retentionTableViewerData.Rows.Any())
		{
			ShowError(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionNoRulesSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			return;
		}
		try
		{
			PolicyStore.UpdatePolicyDefinition(m_policyDefinition);
			foreach (IPolicyRuleAction action in retentionTableViewerData.Actions)
			{
				action.ApplyToPolicyStore(PolicyStore, m_policyDefinition.Identity);
			}
			m_policyDefinition.DefaultPolicyRuleConfigId = retentionTableViewerData.GetDefaultRuleId();
			m_policyDefinition.MarkAsUpdated();
			PolicyStore.UpdatePolicyDefinition(m_policyDefinition);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			SPException ex3 = (SPException)((!(((Exception)(object)ex2).InnerException is SPException)) ? ((object)ex2) : ((object)(SPException)((Exception)(object)ex2).InnerException));
			if (ex3 is SPDuplicateValuesFoundException)
			{
				ShowErrorWithName(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefinitionDuplicateName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			}
			else
			{
				ShowError(((Exception)(object)ex3).Message);
			}
			return;
		}
		CloseForm();
	}

	private void ShowErrorWithName(string message)
	{
		nameValidator.IsValid = false;
		nameValidator.Text = message;
	}

	private void ShowError(string message)
	{
		customValidator.IsValid = false;
		customValidator.ErrorMessage = message;
	}

	private void CloseForm()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { SP.UI.ModalDialog.commonModalDialogClose(1, null); } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
		}
		else
		{
			SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
	}
}
