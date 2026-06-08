using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class SPFollowPromotedActionButton : SPPromotedActionButton
{
	private const int MySitePersonalSiteWebTemplateID = 21;

	private const int MySiteHostWebTemplateID = 54;

	private const string FollowSiteQuery = "FollowSite";

	private const string SiteNameQuery = "SiteName";

	private static readonly Guid SiteNameEcmaScriptEncodeKillSwitch = new Guid("bc5cebca-594a-4d28-9cfc-b6250ae20c60");

	protected override void OnInit(EventArgs e)
	{
		((Control)this).OnInit(e);
		if (SPContext.Current != null && SPContext.Current.Site != null && (SPPersistedObject)(object)SPContext.Current.Site.WebApplication != (SPPersistedObject)null && (SPPersistedObject)(object)((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm != (SPPersistedObject)null && (!((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm.UserLicensingEnabled || !SPContext.Current.Site.WebApplication.IsUserLicensedForEntity("PersonalSiteRestriction")))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "/{0}/images/{1}", new object[2]
			{
				SPUtility.ContextLayoutsFolder,
				"spcommon.png"
			});
			string text2 = StringResourceManager.GetString((LocStringId)1757);
			string toolTip = StringResourceManager.GetString((LocStringId)1758);
			((Control)(object)this).ClientIDMode = ClientIDMode.Static;
			((Control)(object)this).ID = "site_follow_button";
			((SPPromotedActionButton)this).ThemeKey = "spcommon";
			((SPPromotedActionButton)this).ImageUrl = SPUtility.GetThemedImageUrl(text, "spcommon");
			((SPPromotedActionButton)this).OffsetX = 218;
			((SPPromotedActionButton)this).OffsetY = 48;
			((SPPromotedActionButton)this).HoverOffsetX = 217;
			((SPPromotedActionButton)this).HoverOffsetY = 192;
			((WebControl)(object)this).Width = 16;
			((WebControl)(object)this).Height = 16;
			((LinkButton)(object)this).Text = text2;
			((SPPromotedActionButton)this).AlternateText = text2;
			((WebControl)(object)this).ToolTip = toolTip;
			((LinkButton)(object)this).OnClientClick = "SP.SOD.executeFunc('followingcommon.js', 'FollowSite', function() { FollowSite(); }); return false;";
			if (!ServerApplication.IsSPO && !((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)131072))
			{
				((Control)(object)this).Visible = false;
			}
			int webTemplateId = SPContext.Current.Web.WebTemplateId;
			if (webTemplateId == 21 || webTemplateId == 54 || SPContext.Current.Web.Features[Guid.Parse("25C934E9-FAF5-49FD-9BB5-4EEB1571EF64")] != null)
			{
				((Control)(object)this).Visible = false;
			}
			((Control)(object)this).Page.Items[typeof(SPFollowPromotedActionButton)] = this;
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SiteName");
			if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FollowSite") != null && value != null)
			{
				string text3 = (SPKillSwitch.IsActivated(SiteNameEcmaScriptEncodeKillSwitch, "2/21/2017", "SiteNameEcmaScriptEncode") ? value : SPHttpUtility.EcmaScriptStringLiteralEncode(value));
				string text4 = "SP.SOD.executeFunc('followingcommon.js', 'FollowSiteFromEmail', function() { FollowSiteFromEmail('" + text3 + "'); });";
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "_SHOWFOLLOWDIALOG_", text4);
			}
		}
	}

	public static SPFollowPromotedActionButton GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPFollowPromotedActionButton)] as SPFollowPromotedActionButton;
	}
}
