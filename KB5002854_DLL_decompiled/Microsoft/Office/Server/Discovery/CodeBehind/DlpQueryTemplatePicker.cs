using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class DlpQueryTemplatePicker : LayoutsPageBase
{
	private const string DlpSearchPage = "/DlpDiscoverySearch.aspx";

	private const string MachCountInitial = "9";

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected Button nextButton;

	protected CustomValidator customValidator;

	private ListBox TemplateBox => (ListBox)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "templateListBox");

	private TextBox MatchTextBox => (TextBox)DiscoveryHelper.FindControlRecursive(((Control)(object)this).Page.Controls, "matchTextBox");

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			MatchTextBox.Text = "9";
		}
		nextButton.Click += NextButton_Click;
	}

	private void NextButton_Click(object sender, EventArgs e)
	{
		int selectedIndex = TemplateBox.SelectedIndex;
		string text = MatchTextBox.Text;
		string url = SPContext.Current.Web.Url + "/DlpDiscoverySearch.aspx";
		string kqlTerm = GetKqlTerm(selectedIndex, text);
		CloseForm(url, kqlTerm);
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

	private string GetKqlTerm(int templateIndex, string minCount)
	{
		List<SensitiveInformationType> sensitiveInformationType = DlpPolicyTemplatesHelper.PolicyTemplates[templateIndex].dlpRuleTemplate.conditions.contentContainsSensitiveInformation.SensitiveInformationType;
		string text = "";
		string text2 = "SensitiveType=";
		bool flag = false;
		foreach (SensitiveInformationType item in sensitiveInformationType)
		{
			if (flag)
			{
				text = $"{text} OR ";
			}
			flag = true;
			text = $"{text}{text2}\"{item.Name}|{minCount}..\"";
		}
		return text;
	}

	private string GetJavascriptBlock()
	{
		return "function ensureSP()\r\n            {\r\n                EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('ensureSP');\r\n            ";
	}

	private void CloseForm(string url, string kqlterm)
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                {   \r\n                    var results = {};\r\n                    results['kqlterm'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(kqlterm) + "';\r\n                    results['url'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(url) + "';\r\n                    SP.UI.ModalDialog.commonModalDialogClose(SP.UI.DialogResult.OK, results);\r\n                }\r\n                ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
	}
}
