using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.WebControls;

public class DlpTemplatePicker : UserControl
{
	private const int unSelectedIndex = -1;

	protected internal ListBox templateListBox;

	protected internal Label templateName;

	protected internal Label templateDescription;

	protected internal Label templateProtectionType;

	protected internal TextBox matchTextBox;

	protected internal HtmlGenericControl templatePickerHead;

	protected internal HtmlGenericControl templateDescriptionArea;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		int selectedIndex = templateListBox.SelectedIndex;
		if (selectedIndex != -1)
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:dlccore,DLPTemplateDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:dlccore,DLPTemplateProtectionType;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string localizedString3 = SPUtility.GetLocalizedString(DlpPolicyTemplatesHelper.PolicyTemplates[selectedIndex].Name, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			templateName.Text = "<strong>" + SPHttpUtility.HtmlEncode(localizedString3) + "</strong>";
			string localizedString4 = SPUtility.GetLocalizedString(DlpPolicyTemplatesHelper.PolicyTemplates[selectedIndex].shortDescription, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			templateDescription.Text = "<strong>" + SPHttpUtility.HtmlEncode(localizedString) + "</strong>" + SPHttpUtility.HtmlEncode(localizedString4);
			string localizedString5 = SPUtility.GetLocalizedString(DlpPolicyTemplatesHelper.PolicyTemplates[selectedIndex].supportedContent, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			templateProtectionType.Text = "<strong>" + SPHttpUtility.HtmlEncode(localizedString2) + "</strong>" + SPHttpUtility.HtmlEncode(localizedString5);
		}
		if (!Page.IsPostBack)
		{
			templateDescriptionArea.Attributes.CssStyle.Value = "width:598px;height:140px;border:1px solid #ABABAB;padding:0px 0px 10px 2px;";
			DlpPolicyTemplatesHelper.PolicyTemplates.ForEach(delegate(DlpPolicyTemplate dlpPolicyTemplate)
			{
				string localizedString6 = SPUtility.GetLocalizedString(dlpPolicyTemplate.Name, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				templateListBox.Items.Add(new ListItem(localizedString6, localizedString6));
			});
			templateListBox.Attributes["onchange"] = "javascript:selectedIndexChanged()";
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string text = "EnsureListChanged";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), text, GetJavascriptBlock());
		}
	}

	private string GetJavascriptBlock()
	{
		string templateNames = "templateNames = [];\r\n            ";
		string templateDescriptions = "templateDescriptions = [];\r\n                ";
		string templateProtectionTypes = "templateProtectionTypes = [];\r\n            ";
		string templateNameString;
		string templateDescriptionString;
		string templateProtectionTypeString;
		DlpPolicyTemplatesHelper.PolicyTemplates.ForEach(delegate(DlpPolicyTemplate dlpPolicyTemplate)
		{
			templateNameString = SPUtility.GetLocalizedString(dlpPolicyTemplate.Name, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			templateNames = templateNames + "templateNames.push('<strong>" + SPHttpUtility.EcmaScriptStringLiteralEncode(templateNameString) + "</strong>');\r\n                ";
			templateDescriptionString = SPUtility.GetLocalizedString(dlpPolicyTemplate.shortDescription, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string text = templateDescriptions;
			templateDescriptions = text + "templateDescriptions.push('<strong>" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetLocalizedString("$Resources:dlccore,DLPTemplateDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)) + "</strong>" + SPHttpUtility.EcmaScriptStringLiteralEncode(templateDescriptionString) + "');\r\n                ";
			templateProtectionTypeString = SPUtility.GetLocalizedString(dlpPolicyTemplate.supportedContent, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			string text2 = templateProtectionTypes;
			templateProtectionTypes = text2 + "templateProtectionTypes.push('<strong>" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetLocalizedString("$Resources:dlccore,DLPTemplateProtectionType;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)) + "</strong>" + SPHttpUtility.EcmaScriptStringLiteralEncode(templateProtectionTypeString) + "');\r\n                ";
		});
		return "function selectedIndexChanged()\r\n            {\r\n                " + templateNames + templateDescriptions + templateProtectionTypes + "\r\n                var listbox = $get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(templateListBox.ClientID) + "');\r\n                var templatename = $get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(templateName.ClientID) + "');\r\n                templatename.innerHTML = templateNames[listbox.selectedIndex];\r\n                var templatedescription = $get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(templateDescription.ClientID) + "');\r\n                templatedescription.innerHTML = templateDescriptions[listbox.selectedIndex];\r\n                var templateprotectiontype = $get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(templateProtectionType.ClientID) + "');\r\n                templateprotectiontype.innerHTML = templateProtectionTypes[listbox.selectedIndex];\r\n            }";
	}
}
