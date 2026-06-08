using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class MybraryStatusTextControl : WebControl
{
	internal const int StatusTextDismissedFlag = 31;

	private const string statusTextFormat = "{0}<a href=\"#\" class=\"ms-mysite-dismissbutton\" aria-label=\"{3}\" onclick=\"{1}\">{2}</a>";

	private const string strScriptFormat = "var myBraryStatusBarID = addStatus('', '{0}', false, true);\r\n\t        setStatusPriColor(myBraryStatusBarID, 'blue'); function DismissText(){{SP.SOD.executeFunc('portal.js', 'MySite_RenderInCommonManager', function(){{DismissStatusText()}});}}";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(Page);
		if (pageProfile == null || !pageProfile.IsSelf)
		{
			return;
		}
		string text = string.Empty;
		checked
		{
			if (pageProfile.IsPersonalSiteHybridRemote)
			{
				text = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:spscore,Mybrary_StatusBarText_BoxCutter_Unmigrated", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[2] { "<a href=\"javascript:HelpWindowKey('WSSEndUser_SDPMigrateFilesOnPremToO365')\" >", "</a>" }));
			}
			if (string.IsNullOrEmpty(text) && Context != null && Context.Request != null && SPContext.Current != null && SPContext.Current.Web != null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder");
				if (!string.IsNullOrEmpty(value))
				{
					string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithEveryoneFolderName", (string)null, SPContext.Current.Web.Language);
					string text2 = SPUrlUtility.CombineUrl(SPContext.Current.Web.ServerRelativeUrl, "Documents");
					text2 = SPUrlUtility.CombineUrl(text2, localizedString);
					if (value.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
					{
						text = SPUtility.GetLocalizedString("$Resources:spscore,Mybrary_FolderStatusBarText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					}
				}
			}
			if (string.IsNullOrEmpty(text) && (pageProfile.IsPlaceHolder || pageProfile.O15FirstRunExperience != 31))
			{
				string localizedString2 = SPUtility.GetLocalizedString("$Resources:spscore,Mybrary_StatusBarText2;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string localizedString3 = SPUtility.GetLocalizedString("$Resources:spscore,Mybrary_DismissStatusText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				string localizedString4 = SPUtility.GetLocalizedString("$Resources:spscore,Mybrary_DismissStatusAriaLabel;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				text = string.Format(CultureInfo.InvariantCulture, "{0}<a href=\"#\" class=\"ms-mysite-dismissbutton\" aria-label=\"{3}\" onclick=\"{1}\">{2}</a>", localizedString2, "DismissText();return false;", localizedString3, SPHttpUtility.HtmlEncode(localizedString4));
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (pageProfile.IsPlaceHolder)
				{
					SPPageContentManager.RegisterStartupScript(Page, GetType(), "__MybraryStatusTextControl__", "var mybraryStatusText = '" + text + "';");
					return;
				}
				string text3 = string.Format(CultureInfo.InvariantCulture, "var myBraryStatusBarID = addStatus('', '{0}', false, true);\r\n\t        setStatusPriColor(myBraryStatusBarID, 'blue'); function DismissText(){{SP.SOD.executeFunc('portal.js', 'MySite_RenderInCommonManager', function(){{DismissStatusText()}});}}", new object[1] { text });
				SPPageContentManager.RegisterStartupScript(Page, GetType(), "__MybraryStatusTextControl__", text3);
			}
			else
			{
				Visible = false;
			}
		}
	}
}
