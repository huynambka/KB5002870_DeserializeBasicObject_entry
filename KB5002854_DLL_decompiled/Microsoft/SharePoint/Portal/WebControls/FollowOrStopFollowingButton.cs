using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FollowOrStopFollowingButton : WebControl
{
	private PersonProperties person;

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.A;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!SocialUtility.CanUseSocialFeatures(SPContext.Current))
		{
			Visible = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.RegisterOnDemand(Page, "SP.UI.MySiteCommon.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.Ribbon.js", false);
		ScriptLink.RegisterOnDemand(Page, "followingcommon.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.Core.js", false);
		bool flag = false;
		UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(Page);
		if (pageProfile == null || pageProfile.IsSelf)
		{
			flag = true;
		}
		else
		{
			ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(Page);
			UserProfile profileCurrentUser = profilePropertyLoader.ProfileCurrentUser;
			flag = profileCurrentUser.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Guest);
		}
		if (flag)
		{
			Visible = false;
			return;
		}
		PeopleManager peopleManager = new PeopleManager();
		person = peopleManager.GetPropertiesFor(pageProfile);
		if (person == null)
		{
			Visible = false;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (person != null)
		{
			string[] propertyOptions = new string[7] { "DisplayName", "AccountName", "UserUrl", "PictureUrl", "Email", "LatestPost", "IsFollowed" };
			JsonSerializationOptions jsonOptions = HtmlJsonUtil.GetJsonOptions(propertyOptions, isForCollection: false);
			HtmlJsonUtil.WriteHtmlJsonData(person, writer, jsonOptions, "ms-followButtonPersonProperties");
		}
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "__FollowPersonLinkInsertion__", "\r\n                SP.SOD.executeFunc('SP.UI.MySiteCommon.js', 'SP.UI.People.FollowOrStopFollowingButtonControl.createFollowLinkForPageUser', function() { SP.UI.People.FollowOrStopFollowingButtonControl.createFollowLinkForPageUser('" + ClientID + "'); });");
		base.Render(writer);
	}
}
