using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SpellCheckToolbarButton : FormButton
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((Control)this).OnInit(e);
		SPWeb contextualWeb = ConsoleUtilities.ContextualWeb;
		string url = contextualWeb.Url;
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(CommonUtilities.ConcatUrls(url, "/_vti_bin/SpellCheck.asmx"));
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetWebLayoutsFolder(contextualWeb) + "SpellChecker.aspx");
		((SPLinkButton)this).ImageUrl = "/_layouts/" + SPContext.Current.Web.Language.ToString(CultureInfo.InvariantCulture) + "/images/rte2spchk.gif";
		((SPLinkButton)this).NavigateUrl = "javascript:SpellCheckEntirePageWithExplicitLanguage('" + text + "', '" + text2 + "', false, " + SpellerLanguages.Default + ");";
		((SPLinkButton)this).Text = string.Format(CultureInfo.CurrentCulture, Resources.GetString("CheckSpelling"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((FormButton)this).OnLoad(e);
		if (SPContext.Current.Web.UIVersion > 3)
		{
			((Control)(object)this).Controls.Add(new SpellCheckV4Action());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((FormButton)this).OnPreRender(e);
		ScriptLink.Register(((Control)(object)this).Page, "SpellCheckEntirePage.js", SPUtility.ContextCompatibilityLevel < 15);
	}
}
