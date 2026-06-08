using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AddToColleaguesButton : WebControl
{
	private UserProfile objProfile;

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.A;

	protected override void OnLoad(EventArgs e)
	{
		QuickLinkCreator.Initialize(Page);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.Register(Page, "portal.js", false);
		objProfile = ProfilePropertyLoader.GetPageProfile(Page);
		if (objProfile == null || objProfile.IsSelf)
		{
			Visible = false;
			return;
		}
		UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		if (userProfile.Colleagues.IsColleague(objProfile.RecordId))
		{
			Visible = false;
			return;
		}
		string baseMySiteUrl = UserProfileGlobal.GetBaseMySiteUrl(userProfile);
		if (baseMySiteUrl == null)
		{
			Visible = false;
			return;
		}
		string strUrl = PersonalSpaceGlobal.EnsureTrailingSlash(baseMySiteUrl) + "_layouts/QuickLinksDialogForm.aspx";
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "Mode", "Person");
		strUrl = UrlUtility.SafeAppendQueryStringParameter(strUrl, "NTName", (string)objProfile["AccountName"].Value);
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(strUrl);
		string text2 = "AddToColleaguesDialog('" + text + "', null, AddToColleaguesDialogCallback);";
		base.Attributes["href"] = "#";
		AttributeCollection attributes;
		(attributes = base.Attributes)["onclick"] = attributes["onclick"] + text2 + "return false;";
		string format = StringResourceManager.GetString((LocStringId)8032);
		format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { (string)objProfile["PreferredName"].Value });
		base.Attributes["title"] = format;
		string format2 = StringResourceManager.GetString((LocStringId)8081);
		format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[1] { (string)objProfile["PreferredName"].Value });
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__DialogCallback__", "\r\n                function AddToColleaguesDialogCallback(dialogResult, returnValue)\r\n                {\r\n                    if (dialogResult == 1)\r\n                    {\r\n                        alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(format2) + "');\r\n                        var addColleagueLink = document.getElementById('" + ClientID + "');\r\n                        if (addColleagueLink) addColleagueLink.style.display = 'none';\r\n                    }\r\n                }\r\n                ");
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		string text = ResourceFilePath.SharedImageUrl("addcolleagues_16.png");
		writer.Write("<img style=\"padding-right:5px;\" align=\"absmiddle\" src='" + text + "'/>");
		writer.Write(WCUtil.Text((LocStringId)4370));
	}
}
