using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SpellCheckEntirePageAction : ConsoleAction
{
	private const string MainFunctionName = "SpellCheckEntirePageWithExplicitLanguage";

	public override AuthoringStates RequiredStates => AuthoringStates.EmptyMask;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	public override string NavigateUrl
	{
		get
		{
			ScriptLink.RegisterOnDemand(Page, "SpellCheckEntirePage.js", SPUtility.ContextCompatibilityLevel < 15);
			SPWeb contextualWeb = ConsoleUtilities.ContextualWeb;
			string url = contextualWeb.Url;
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(CommonUtilities.ConcatUrls(url, "/_vti_bin/SpellCheck.asmx"));
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetWebLayoutsFolder(contextualWeb) + "SpellChecker.aspx");
			return "javascript:SpellCheckEntirePageWithExplicitLanguage('" + text + "', '" + text2 + "', true, " + SpellerLanguages.Default + ")";
		}
	}

	public SpellCheckEntirePageAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentCulture, Resources.GetString("CheckSpelling"));
	}
}
