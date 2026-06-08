using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSpaceView : ToolBar
{
	public PersonalSpaceView()
	{
		base.Title = StringResourceManager.GetString((LocStringId)4440);
		base.Orientation = ToolBarOrientation.Vertical;
		base.PreRender += PreRenderControl;
		ID = "MySiteSelectView";
	}

	protected void PreRenderControl(object sender, EventArgs e)
	{
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return;
		}
		if (1 == 0)
		{
			Visible = false;
			return;
		}
		if (((IPersonalPage)Page).IsPersonal)
		{
			UserProfile myProfile = ((IPersonalPage)Page).MyProfile;
			string text = "<img alt=\"\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "trans.gif")) + "\" ";
			Controls.Add(new LiteralControl("<tr height=3><td>" + text + " width=1 height=3></td></tr>"));
			Controls.Add(new LiteralControl("<tr><td colspan=2><table width=\"100%\" class='ms-selectednav' cellspacing=0 cellpadding=0><tr><td><table cellspacing=0 cellpadding=0 width=\"100%\"><tr><td width=9>" + text + "height=1 width=9></td><td width=\"100%\"><a id=\"viewprivate\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4442)) + "</a></td><td width=2>" + text + "height=1 width=2></td></tr></table></td></tr></table></td></tr>"));
			Controls.Add(new LiteralControl("<tr><td colspan=2><table width=\"100%\" class='ms-unselectednav' cellspacing=0 cellpadding=0><tr><td><table cellspacing=0 cellpadding=0 width=\"100%\"><tr><td width=9>" + text + "height=1 width=9></td><td width=\"100%\"><a id=\"viewpublic\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(UserProfileGlobal.GetUserProfileURL("?accountname=", (string)myProfile["AccountName"].Value)) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4443)) + "</a></td><td width=2>" + text + "height=1 width=2></td></tr></table></td></tr></table></td></tr>"));
			return;
		}
		UserProfile profile = ((IPersonalPage)Page).Profile;
		if (((IPersonalPage)Page).IsProfileError || !profile.IsSelf)
		{
			Visible = false;
			return;
		}
		string text2 = "<img alt=\"\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "trans.gif")) + "\" ";
		Controls.Add(new LiteralControl("<tr height=3><td>" + text2 + " width=1 height=3></td></tr>"));
		Controls.Add(new LiteralControl("<tr><td colspan=2><table width=\"100%\" class='ms-unselectednav' cellspacing=0 cellpadding=0><tr><td><table cellspacing=0 cellpadding=0 width=\"100%\"><tr><td width=9>" + text2 + "height=1 width=9></td><td width=\"100%\"><a id=\"viewprivate\" href=\"" + SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4442)) + "</a></td><td width=2>" + text2 + "height=1 width=2></td></tr></table></td></tr></table></td></tr>"));
		Controls.Add(new LiteralControl("<tr><td colspan=2><table width=\"100%\" class='ms-selectednav' cellspacing=0 cellpadding=0><tr><td><table cellspacing=0 cellpadding=0 width=\"100%\"><tr><td width=9>" + text2 + "height=1 width=9></td><td width=\"100%\"><a id=\"viewpublic\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(UserProfileGlobal.GetUserProfileURL("?accountname=", (string)profile["AccountName"].Value)) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4443)) + "</a></td><td width=2>" + text2 + "height=1 width=2></td></tr></table></td></tr></table></td></tr>"));
	}
}
