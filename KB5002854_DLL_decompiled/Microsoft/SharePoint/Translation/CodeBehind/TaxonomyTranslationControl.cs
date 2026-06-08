using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Translation.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TaxonomyTranslationControl : UserControl
{
	private const string OnLoadJavascript = "\r\n        function TaxonomyTranslationTab_registerTab()\r\n        {\r\n            var translationTab = new Microsoft.SharePoint.Translation.TaxonomyTranslationTab('TranslationTab');\r\n            Microsoft.SharePoint.Taxonomy.TermStoreManager.addCustomPropertyTab(translationTab);\r\n        }\r\n        function TaxonomyTranslationTab_loadScript()\r\n        {\r\n            EnsureScript('TaxonomyTranslation.js', typeof(Translation), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_registerTab, 'TaxonomyTranslation.js');\r\n        }\r\n        function TaxonomyTranslationTab_loadTermStoreManagerScript()\r\n        {\r\n            EnsureScript('TermStoreManager.js', typeof(Microsoft.SharePoint.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_loadScript, 'TermStoreManager.js');\r\n        }\r\n        function TaxonomyTranslationTab_loadTaxonomyScript()\r\n        {\r\n            EnsureScript('SP.Taxonomy.js', typeof(SP.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_loadTermStoreManagerScript, 'SP.Taxonomy.js');\r\n        }\r\n        function TaxonomyTranslationTab_loadSPScript()\r\n        {\r\n            EnsureScript('SP.js', typeof(SP), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_loadTaxonomyScript, 'SP.js');\r\n        }\r\n        _spBodyOnLoadFunctionNames.push('TaxonomyTranslationTab_loadSPScript');\r\n        ";

	private const string GetAspNetPrefixJavascript = "\r\n        function TaxonomyTranslationTab_getAspNetPrefix() {{ return '{0}'; }}\r\n        ";

	protected RadioButton vendorRadioButton;

	protected RadioButton machineRadioButton;

	protected RadioButton uploadRadioButton;

	protected HiddenField translationTermSetIdHiddenField;

	protected HiddenField translationTermStoreIdHiddenField;

	protected Button continueButton;

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!SPAlternateUrl.ContextUri.ToString().Contains("Postback.FormServer.aspx"))
		{
			ScriptLink.RegisterOnDemand(Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(Page, "SP.Taxonomy.js", false);
			ScriptLink.RegisterOnDemand(Page, "TermStoreManager.js", false);
			ScriptLink.RegisterOnDemand(Page, "TaxonomyTranslation.js", false);
			string text = "TaxonomyTranslationTab_getAspNetPrefix";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), text))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "\r\n        function TaxonomyTranslationTab_getAspNetPrefix() {{ return '{0}'; }}\r\n        ", new object[1] { ClientID + "_" });
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), text, text2);
			}
			text = "loadTaxonomyTranslationScript";
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), text, "\r\n        function TaxonomyTranslationTab_registerTab()\r\n        {\r\n            var translationTab = new Microsoft.SharePoint.Translation.TaxonomyTranslationTab('TranslationTab');\r\n            Microsoft.SharePoint.Taxonomy.TermStoreManager.addCustomPropertyTab(translationTab);\r\n        }\r\n        function TaxonomyTranslationTab_loadScript()\r\n        {\r\n            EnsureScript('TaxonomyTranslation.js', typeof(Translation), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_registerTab, 'TaxonomyTranslation.js');\r\n        }\r\n        function TaxonomyTranslationTab_loadTermStoreManagerScript()\r\n        {\r\n            EnsureScript('TermStoreManager.js', typeof(Microsoft.SharePoint.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_loadScript, 'TermStoreManager.js');\r\n        }\r\n        function TaxonomyTranslationTab_loadTaxonomyScript()\r\n        {\r\n            EnsureScript('SP.Taxonomy.js', typeof(SP.Taxonomy), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_loadTermStoreManagerScript, 'SP.Taxonomy.js');\r\n        }\r\n        function TaxonomyTranslationTab_loadSPScript()\r\n        {\r\n            EnsureScript('SP.js', typeof(SP), null);\r\n            ExecuteOrDelayUntilScriptLoaded(TaxonomyTranslationTab_loadTaxonomyScript, 'SP.js');\r\n        }\r\n        _spBodyOnLoadFunctionNames.push('TaxonomyTranslationTab_loadSPScript');\r\n        ");
			}
		}
	}
}
