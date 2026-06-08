using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class PeopleWebPart : WebPartLoc, IDesignTimeHtmlProvider
{
	private const string ScriptFile = "SP.UI.People.js";

	private UserProfile m_pageProfile;

	protected override void OnInit(object sender, EventArgs e)
	{
		base.OnInit(sender, e);
		if (!SocialUtility.CanUseSocialFeatures(SPContext.Current))
		{
			SPUserEngagement.WriteLog("S0UserPeopleWebPartAccessAttempt", (Dictionary<string, object>)null);
			throw new UnauthorizedAccessException("User is not licensed for MySites");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			((Control)(object)this).Visible = false;
			return;
		}
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			ScriptLink.EnableScriptGlobalization = true;
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.UI.People.js", false, true);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "callout.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "clienttemplates.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Microfeed.js", false);
			if (YammerSwitch.IsEnabled)
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(PeopleWebPart), (string)null, "SP._yam=true;");
			}
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.DateTimeUtil.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.Ribbon.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "followingcommon.js", false);
			CssRegistration.Register("Themable/portal.css");
			m_pageProfile = ProfilePropertyLoader.GetPageProfile(((Control)(object)this).Page);
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			return;
		}
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			writer.Write("<div id=\"PeopleListView\">");
			writer.Write("</div>");
			string text = "SP.SOD.executeFunc('SP.UI.People.js', 'SP.UI.People.PeopleListViewPane', function() { ";
			if (m_pageProfile != null && !m_pageProfile.IsSelf)
			{
				string text2 = text;
				text = text2 + "SP.UI.People.PeopleListViewPane.setListsForPerson('" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_pageProfile.AccountName) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_pageProfile.DisplayName) + "');";
			}
			else
			{
				text += "SP.UI.People.PeopleListViewPane.setListsForSelf();";
			}
			text += " });";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__PeopleWebpartScript__", text);
			base.RenderWebPart(writer);
			WritePeopleWebPartJsonData(writer);
		}
		else
		{
			base.RenderWebPart(writer);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private void WritePeopleWebPartJsonData(HtmlTextWriter htmlWriter)
	{
		string[] propertyOptions = new string[2] { "EditProfileLink", "IsMyPeopleListPublic" };
		string[] propertyOptions2 = new string[7] { "DisplayName", "AccountName", "UserUrl", "PictureUrl", "Email", "LatestPost", "IsFollowed" };
		htmlWriter.Write("<div id=\"PeopleWebPartJsonDataID\" style=\"display: none;\">");
		JsonSerializationOptions jsonOptions = HtmlJsonUtil.GetJsonOptions(propertyOptions, isForCollection: false);
		JsonSerializationOptions jsonOptions2 = HtmlJsonUtil.GetJsonOptions(propertyOptions2, isForCollection: false);
		PeopleManager peopleManager = new PeopleManager();
		HtmlJsonUtil.WriteHtmlJsonData(peopleManager, htmlWriter, jsonOptions, "PeopleManagerJsonDataID");
		PersonProperties myProperties = peopleManager.GetMyProperties();
		if (myProperties != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(myProperties, htmlWriter, jsonOptions2, "CurrentUserPropertiesJsonDataID");
		}
		List<PersonProperties> list = null;
		List<PersonProperties> list2 = null;
		List<PersonProperties> list3 = null;
		if (m_pageProfile != null && !m_pageProfile.IsSelf)
		{
			string accountName = m_pageProfile.AccountName;
			peopleManager.LoadData(accountName, PeopleDataTypes.Following | PeopleDataTypes.Followers);
			list = peopleManager.GetPeopleFollowedBy(accountName);
			list2 = peopleManager.GetFollowersFor(accountName);
		}
		else
		{
			peopleManager.LoadMyData(PeopleDataTypes.Following | PeopleDataTypes.Followers | PeopleDataTypes.FollowSuggestions);
			list = peopleManager.GetPeopleFollowedByMe();
			list2 = peopleManager.GetMyFollowers();
			list3 = peopleManager.GetMySuggestions();
		}
		jsonOptions2 = HtmlJsonUtil.GetJsonOptions(propertyOptions2, isForCollection: true);
		if (list != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(list, htmlWriter, jsonOptions2, "FollowingJsonDataID");
		}
		if (list2 != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(list2, htmlWriter, jsonOptions2, "FollowersJsonDataID");
		}
		if (list3 != null)
		{
			HtmlJsonUtil.WriteHtmlJsonData(list3, htmlWriter, jsonOptions2, "SuggestionsJsonDataID");
		}
		htmlWriter.Write("</div>");
	}
}
