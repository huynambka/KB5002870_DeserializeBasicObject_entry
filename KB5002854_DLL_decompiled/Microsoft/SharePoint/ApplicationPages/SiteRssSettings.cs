using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteRssSettings : RssFeedPage
{
	protected CheckBox CheckEnableRssFeeds;

	protected CheckBox CheckSiteColRss;

	protected TextBox TxtRssCopyright;

	protected TextBox TxtManagingEditor;

	protected TextBox TxtWebMaster;

	protected TextBox TxtTimeToLive;

	protected Button BtnApply;

	protected InputFormSection SiteColRssSection;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	protected bool ShowSiteColSettings
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser != null)
			{
				return ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAuditor;
			}
			return false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			BtnApply.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
			if (!((UnsecuredLayoutsPageBase)this).Site.AllowRssFeeds && (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb || ((UnsecuredLayoutsPageBase)this).Web.CurrentUser == null || !((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAuditor))
			{
				throw new SPException((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "siterss_exception_rssdisabled"));
			}
			((Control)(object)SiteColRssSection).Visible = ShowSiteColSettings;
			LoadControls();
		}
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Format", (SPRequestParameterSource)2);
			if (value == "rss20")
			{
				CheckEnableRssFeeds.Checked = true;
			}
		}
		catch (Exception)
		{
		}
	}

	protected void ApplySiteRssSettings(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		ReadControls();
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			UpdateWebProperties();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void LoadControls()
	{
		GetWebPropertyOrDefault("FeedFormat");
		object webPropertyOrDefault = GetWebPropertyOrDefault("Copyright");
		object webPropertyOrDefault2 = GetWebPropertyOrDefault("ManagingEditor");
		object webPropertyOrDefault3 = GetWebPropertyOrDefault("WebMaster");
		object webPropertyOrDefault4 = GetWebPropertyOrDefault("TimeToLive");
		CheckEnableRssFeeds.Checked = ((UnsecuredLayoutsPageBase)this).Web.SyndicationEnabled;
		TxtRssCopyright.Text = webPropertyOrDefault.ToString();
		TxtManagingEditor.Text = webPropertyOrDefault2.ToString();
		TxtWebMaster.Text = webPropertyOrDefault3.ToString();
		string text = webPropertyOrDefault4.ToString();
		TxtTimeToLive.Text = ((text == "-1") ? string.Empty : text);
		if (ShowSiteColSettings)
		{
			CheckSiteColRss.Checked = ((UnsecuredLayoutsPageBase)this).Site.SyndicationEnabled;
		}
	}

	private void ReadControls()
	{
		bool flag = CheckEnableRssFeeds.Checked;
		bool syndicationEnabled = CheckSiteColRss.Checked;
		string text = TxtRssCopyright.Text;
		string text2 = TxtManagingEditor.Text;
		string text3 = TxtWebMaster.Text;
		string text4 = TxtTimeToLive.Text;
		((UnsecuredLayoutsPageBase)this).Web.SyndicationEnabled = flag;
		if (ShowSiteColSettings)
		{
			((UnsecuredLayoutsPageBase)this).Site.SyndicationEnabled = syndicationEnabled;
		}
		((UnsecuredLayoutsPageBase)this).Web.Update();
		if (flag)
		{
			SetWebProperty("FeedFormat", "Rss20");
			SetWebProperty("Copyright", text);
			SetWebProperty("ManagingEditor", text2);
			SetWebProperty("WebMaster", text3);
			text4 = ((text4 == string.Empty) ? "-1" : text4);
			SetWebProperty("TimeToLive", Convert.ToInt32(text4));
		}
	}
}
