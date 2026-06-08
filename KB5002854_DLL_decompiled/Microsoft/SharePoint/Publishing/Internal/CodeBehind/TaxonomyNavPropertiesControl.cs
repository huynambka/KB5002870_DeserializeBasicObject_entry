using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TaxonomyNavPropertiesControl : UserControl, IPostBackEventHandler
{
	private const string OnloadJavascript = "\r\nSP.SOD.executeFunc('TaxonomyNavProperties.js', 'Pub.Navigation.TaxonomyNavPropertiesTab', function() {\r\n    Microsoft.SharePoint.Taxonomy.TermStoreManager.addCustomPropertyTab(new Pub.Navigation.TaxonomyNavPropertiesTab('NavigationPropertiesTab'));\r\n});\r\n";

	private const string GetAspNetPrefixJavascript = "\r\nfunction TaxonomyNavPropertiesTab_getAspNetPrefix() {{ return '{0}'; }}\r\n";

	protected CheckBox inheritFromDefaultLanguageCheckBox;

	protected TextBox navNodeTitleTextBox;

	protected CheckBox customizeTitleCheckBox;

	protected TextBox navHoverTextTextBox;

	protected CheckBox showInGlobalNavCheckBox;

	protected CheckBox showInCurrentNavCheckBox;

	protected RadioButton simpleHyperlinkRadioButton;

	protected TextBox simpleHyperlinkTextBox;

	protected Button simpleHyperlinkBrowseButton;

	protected RadioButton termDrivenPageRadioButton;

	public void RaisePostBackEvent(string eventArgument)
	{
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!CommonUtilities.CurrentUri.ToString().Contains("Postback.FormServer.aspx"))
		{
			ScriptLink.RegisterOnDemand(Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(Page, "SP.Taxonomy.js", false);
			ScriptLink.RegisterOnDemand(Page, "SP.Publishing.js", false);
			ScriptLink.RegisterOnDemand(Page, "TermStoreManager.js", false);
			ScriptLink.RegisterOnDemand(Page, "TaxonomyNavProperties.js", false);
			string text = "TaxonomyNavPropertiesTab_getAspNetPrefix";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), text))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "\r\nfunction TaxonomyNavPropertiesTab_getAspNetPrefix() {{ return '{0}'; }}\r\n", new object[1] { ClientID + "_" });
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), text, text2);
			}
			text = "loadTaxonomyNavPropertiesScript";
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), text, "\r\nSP.SOD.executeFunc('TaxonomyNavProperties.js', 'Pub.Navigation.TaxonomyNavPropertiesTab', function() {\r\n    Microsoft.SharePoint.Taxonomy.TermStoreManager.addCustomPropertyTab(new Pub.Navigation.TaxonomyNavPropertiesTab('NavigationPropertiesTab'));\r\n});\r\n");
			}
		}
	}
}
