using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class QuickLinksDialogRedirect : WebControl
{
	protected override void OnInit(EventArgs a)
	{
		string text = SPRequestParameterUtility.GetValue<string>(Page.Request, "Mode");
		if (string.IsNullOrEmpty(text))
		{
			text = "Link";
		}
		bool flag = false;
		if (text.Equals("Link", StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
			SPPageContentManager.RegisterHiddenField(Page, "QuickLinksTitle", "");
			SPPageContentManager.RegisterHiddenField(Page, "QuickLinksUrl", "");
			SPPageContentManager.RegisterHiddenField(Page, "ServerTemplate", "");
		}
		else
		{
			SPPageContentManager.RegisterHiddenField(Page, "AddColleaguesId", "");
			SPPageContentManager.RegisterHiddenField(Page, "QuickLinksType", "urn:content-class:SPSPeople");
		}
		string text2 = UrlUtility.EnsureNoTrailingSlash(ServerApplication.GetMappedUrl(SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority))) + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "QuickLinksDialog2.aspx?Close=1");
		SPPageContentManager.RegisterHiddenField(Page, "QuickLinksReturnUrl", text2);
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		string mySiteHostUrl = userProfile.UserProfileManager.MySiteHostUrl;
		string text3 = PersonalSpaceGlobal.EnsureTrailingSlash(mySiteHostUrl) + "_layouts/QuickLinksDialogForm.aspx?" + SPHttpUtility.UrlKeyValueEncode("Mode", text) + "&Dialog=1";
		string text4 = null;
		text4 = ((SPRequestParameterUtility.GetValue<string>(Page.Request, "Close") != null) ? "window.parent.close();" : ((!flag) ? ("\r\nvar form = document.forms[0];\r\nvar args = window.parent.frameElement.dialogArgs;\r\nif (args != null)\r\n{\r\n\tform.AddColleaguesId.value = args[0];\r\n}\r\nform.action = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "';\r\nform.submit();\r\n") : ("\r\nvar form = document.forms[0];\r\nvar args = window.parent.frameElement.dialogArgs;\r\nif (args != null)\r\n{\r\n\tform.QuickLinksTitle.value = args[0];\r\n\tform.QuickLinksUrl.value = args[1];\r\n\tif (args[2])\r\n\t\tform.ServerTemplate.value = args[2];\r\n}\r\nform.action = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "';\r\nform.submit();\r\n")));
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__QUICKLINKSDIALOGREDIRECT__", text4);
	}
}
