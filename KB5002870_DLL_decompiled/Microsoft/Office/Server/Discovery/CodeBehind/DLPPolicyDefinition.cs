using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class DLPPolicyDefinition : LayoutsPageBase
{
	protected const int MaxFieldLength = 70;

	protected const int MaxDescriptionFieldRows = 6;

	protected const int MaxDescriptionFieldLength = 255;

	private const string MatchCountInitial = "2";

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected TextBox nameTextBox;

	protected RequiredFieldValidator nameValidator;

	protected TextBox emailTextBox;

	protected CheckBox policyTipsCheckBox;

	protected CheckBox blockAccessCheckBox;

	protected Button btnSave;

	protected Button btnCancel;

	protected CustomValidator customValidator;

	private SPPolicyDefinition m_policyDefinition;

	private SPPolicyRule m_policyRule;

	private SPPolicyStore m_policyStore;

	private HtmlGenericControl TemplatePickerHead => (HtmlGenericControl)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "templatePickerHead");

	private ListBox TemplateBox => (ListBox)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "templateListBox");

	private Label TemplateName => (Label)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "templateName");

	private Label TemplateDescription => (Label)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "templateDescription");

	private Label TemplateProtectionType => (Label)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "templateProtectionType");

	private RequiredFieldValidator TemplateListBoxValidator => (RequiredFieldValidator)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "templateListBoxValidator");

	private TextBox MatchTextBox => (TextBox)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "matchTextBox");

	private SPPolicyDefinition PolicyDefinition
	{
		get
		{
			if (m_policyDefinition == null)
			{
				m_policyDefinition = GetPolicyDefinition();
				if (m_policyDefinition == null)
				{
					m_policyDefinition = CreatePolicyDefinition();
				}
			}
			return m_policyDefinition;
		}
	}

	private SPPolicyRule DLPPolicyRule
	{
		get
		{
			if (m_policyRule == null)
			{
				if (PolicyDefinition.DefaultPolicyRuleConfigId.HasValue)
				{
					m_policyRule = PolicyStore.GetPolicyRule(PolicyDefinition.DefaultPolicyRuleConfigId.Value);
					m_policyRule.MarkAsUpdated();
				}
				else
				{
					m_policyRule = new SPPolicyRule
					{
						Identity = Guid.NewGuid(),
						Mode = Mode.Enforce,
						Scenario = PolicyScenario.Dlp,
						Source = PolicySource.Local,
						Enabled = true,
						Workload = Workload.SharePointOnPremises,
						Rule = new PolicyRule
						{
							ImmutableId = Guid.NewGuid(),
							Mode = RuleMode.Enforce,
							Enabled = RuleState.Enabled
						}
					};
				}
			}
			return m_policyRule;
		}
	}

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
		nameTextBox.MaxLength = 70;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (PolicyDefinition.ObjectState != ChangeType.Add)
			{
				Literal literal = dlgTitleLiteral;
				Literal literal2 = windowTitleLiteral;
				string text = (nameTextBox.Text = SPHttpUtility.HtmlEncode(PolicyDefinition.Name));
				string text3 = (literal2.Text = text);
				literal.Text = text3;
				TemplateBox.Visible = false;
				TemplatePickerHead.Visible = false;
				TemplateListBoxValidator.Visible = false;
				SetPageElementValues();
			}
			else
			{
				MatchTextBox.Text = "2";
			}
		}
		else
		{
			nameTextBox.Focus();
		}
		if (policyTipsCheckBox.Checked)
		{
			blockAccessCheckBox.Enabled = true;
		}
		else
		{
			blockAccessCheckBox.Enabled = false;
		}
		btnSave.Click += btnSave_Click;
		btnCancel.Click += btnCancel_Click;
	}

	private SPPolicyDefinition GetPolicyDefinition()
	{
		if (int.TryParse(((Page)this).Request.QueryString["ID"], out var result))
		{
			SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)PolicyStore.GetPolicyDefinition(result);
			sPPolicyDefinition.MarkAsUpdated();
			return sPPolicyDefinition;
		}
		return null;
	}

	private static SPPolicyDefinition CreatePolicyDefinition()
	{
		SPPolicyDefinition sPPolicyDefinition = SPPolicyStore.CreatePolicyDefinition();
		sPPolicyDefinition.Identity = Guid.NewGuid();
		sPPolicyDefinition.Mode = Mode.Enforce;
		sPPolicyDefinition.Source = PolicySource.Local;
		sPPolicyDefinition.Scenario = PolicyScenario.Dlp;
		sPPolicyDefinition.Enabled = true;
		sPPolicyDefinition.Workload = Workload.SharePointOnPremises;
		return sPPolicyDefinition;
	}

	private void SetPageElementValues()
	{
		int num = DlpPolicyTemplatesHelper.PolicyTemplates.FindIndex((DlpPolicyTemplate dlppolicytemplate) => string.Equals(dlppolicytemplate.Id, DLPPolicyRule.Description, StringComparison.OrdinalIgnoreCase));
		string localizedString = SPUtility.GetLocalizedString("$Resources:dlccore,DLPTemplateDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		string localizedString2 = SPUtility.GetLocalizedString("$Resources:dlccore,DLPTemplateProtectionType;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		if (num != -1)
		{
			string localizedString3 = SPUtility.GetLocalizedString(DlpPolicyTemplatesHelper.PolicyTemplates[num].Name, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string localizedString4 = SPUtility.GetLocalizedString(DlpPolicyTemplatesHelper.PolicyTemplates[num].supportedContent, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			TemplateName.Text = "<strong>" + SPHttpUtility.HtmlEncode(localizedString3) + "</strong>";
			TemplateDescription.Text = "<strong>" + SPHttpUtility.HtmlEncode(localizedString) + "</strong>" + SPHttpUtility.HtmlEncode(PolicyDefinition.Description);
			TemplateProtectionType.Text = "<strong>" + SPHttpUtility.HtmlEncode(localizedString2) + "</strong>" + SPHttpUtility.HtmlEncode(localizedString4);
		}
		AndCondition andCondition = (AndCondition)DLPPolicyRule.Rule.Condition;
		object parsedValue = ((ContentContainsSensitiveInformationPredicate)andCondition.SubConditions[0]).Value.ParsedValue;
		List<List<KeyValuePair<string, string>>> list = (List<List<KeyValuePair<string, string>>>)parsedValue;
		MatchTextBox.Text = list[0][1].Value;
		object parsedValue2 = ((Value)DLPPolicyRule.Rule.Actions[0].Arguments[0]).ParsedValue;
		List<string> list2 = (List<string>)parsedValue2;
		emailTextBox.Text = list2[0];
		SetCheckBoxes();
	}

	private void SetCheckBoxes()
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		foreach (Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action action in DLPPolicyRule.Rule.Actions)
		{
			hashSet.Add(action.GetType());
		}
		policyTipsCheckBox.Checked = false;
		blockAccessCheckBox.Checked = false;
		if (hashSet.Contains(typeof(SPNotifyUserAction)))
		{
			policyTipsCheckBox.Checked = true;
			if (hashSet.Contains(typeof(SPBlockAccessAction)))
			{
				blockAccessCheckBox.Checked = true;
			}
		}
	}

	private void SetConditions()
	{
		AndCondition andCondition = (AndCondition)DLPPolicyRule.Rule.Condition;
		foreach (Condition subCondition in andCondition.SubConditions)
		{
			if (!(subCondition is ContentContainsSensitiveInformationPredicate))
			{
				continue;
			}
			object parsedValue = ((ContentContainsSensitiveInformationPredicate)subCondition).Value.ParsedValue;
			List<List<KeyValuePair<string, string>>> list = (List<List<KeyValuePair<string, string>>>)parsedValue;
			foreach (List<KeyValuePair<string, string>> item in list)
			{
				string key = item[1].Key;
				item[1] = new KeyValuePair<string, string>(key, MatchTextBox.Text);
			}
		}
	}

	private void CreateConditions()
	{
		AndCondition andCondition = new AndCondition();
		List<SensitiveInformationType> sensitiveInformationType = DlpPolicyTemplatesHelper.PolicyTemplates[TemplateBox.SelectedIndex].dlpRuleTemplate.conditions.contentContainsSensitiveInformation.SensitiveInformationType;
		List<Tuple<string, List<KeyValuePair<string, string>>>> list = new List<Tuple<string, List<KeyValuePair<string, string>>>>();
		foreach (SensitiveInformationType item3 in sensitiveInformationType)
		{
			List<KeyValuePair<string, string>> list2 = new List<KeyValuePair<string, string>>();
			list2.Add(new KeyValuePair<string, string>("id", item3.Name));
			list2.Add(new KeyValuePair<string, string>("minCount", MatchTextBox.Text));
			List<KeyValuePair<string, string>> item = list2;
			list.Add(Tuple.Create(DLPPolicyRule.Identity.ToString(), item));
		}
		Condition item2 = new ContentContainsSensitiveInformationPredicate(list, null, new ClassificationRuleStoreImpl());
		andCondition.SubConditions.Add(item2);
		DLPPolicyRule.Rule.Condition = andCondition;
	}

	private void ResetActions()
	{
		List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action> list = new List<Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action>();
		SPPolicyParserFactory sPPolicyParserFactory = new SPPolicyParserFactory();
		string value = DateTime.UtcNow.ToString("G", DateTimeFormatInfo.InvariantInfo);
		Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action item = sPPolicyParserFactory.CreateAction("GenerateIncidentReport", new List<Argument>
		{
			new Value(new List<string> { emailTextBox.Text }),
			new Value(value),
			new Value(GirContentOptions.All.ToString())
		}, nameTextBox.Text);
		list.Add(item);
		if (policyTipsCheckBox.Checked)
		{
			RuleOverrideOptions ruleOverrideOptions = RuleOverrideOptions.AllowFalsePositiveOverride | RuleOverrideOptions.AllowOverrideWithJustification;
			Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action item2 = sPPolicyParserFactory.CreateAction("NotifyUser", new List<Argument>
			{
				new Value(new List<string> { "Owner", "LastModifier", "SiteAdmin" }),
				new Value(value),
				new Value(ruleOverrideOptions.ToString())
			}, nameTextBox.Text);
			list.Add(item2);
		}
		if (policyTipsCheckBox.Checked && blockAccessCheckBox.Checked)
		{
			list.Add(sPPolicyParserFactory.CreateAction("BlockAccess", new List<Argument>(), nameTextBox.Text));
		}
		DLPPolicyRule.Rule.Actions = list;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		CloseForm();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_017e: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		PolicyDefinition.Name = nameTextBox.Text;
		DLPPolicyRule.Name = PolicyDefinition.Name;
		DLPPolicyRule.Rule.Name = DLPPolicyRule.Name;
		DLPPolicyRule.PolicyDefinitionConfigId = PolicyDefinition.Identity;
		if (DLPPolicyRule.ObjectState == ChangeType.Add)
		{
			string text = SPUtility.GetLocalizedString(DlpPolicyTemplatesHelper.PolicyTemplates[TemplateBox.SelectedIndex].shortDescription, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			if (text.Length > 255)
			{
				text = text.Substring(0, 255);
			}
			PolicyDefinition.Description = text;
			DLPPolicyRule.Description = DlpPolicyTemplatesHelper.PolicyTemplates[TemplateBox.SelectedIndex].Id;
			ResetActions();
			CreateConditions();
		}
		else
		{
			PolicyRule rule = DLPPolicyRule.Rule;
			DLPPolicyRule.Rule = null;
			DLPPolicyRule.Rule = rule;
			ResetActions();
			SetConditions();
		}
		try
		{
			PolicyStore.UpdatePolicyDefinition(PolicyDefinition);
			PolicyStore.UpdatePolicyRule(DLPPolicyRule);
			PolicyDefinition.DefaultPolicyRuleConfigId = DLPPolicyRule.Identity;
			PolicyDefinition.MarkAsUpdated();
			PolicyStore.UpdatePolicyDefinition(PolicyDefinition);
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

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		string text = "EnsureSP";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, GetJavascriptBlock());
		}
	}

	private string GetJavascriptBlock()
	{
		return "function ensureSP()\r\n            {\r\n                EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('ensureSP');\r\n            ";
	}

	private void CloseForm()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    {\r\n                        var results = {};\r\n                        results['url'] = " + SPHttpUtility.AddQuote(HttpUtility.JavaScriptStringEncode(((Page)this).Request.QueryString["Source"])) + ";\r\n                        SP.UI.ModalDialog.commonModalDialogClose(SP.UI.DialogResult.OK, results);\r\n                    } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
		}
		else
		{
			SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
	}
}
