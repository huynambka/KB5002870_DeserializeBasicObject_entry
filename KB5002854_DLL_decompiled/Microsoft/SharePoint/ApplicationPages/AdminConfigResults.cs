using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdminConfigResults : GlobalAdminPageBase
{
	private const string DOWNLOAD_LINK_ANCHOR = "https://go.microsoft.com/fwlink/?linkid={0}";

	private const string HYBRID_DOWNLOAD_CLICKONCE_INSTALLER = "867177";

	private const string HYBRID_DOWNLOAD_STANDALONE_INSTALLER = "867176";

	protected ContentPlaceHolder PlaceHolderPageTitleInTitleArea;

	protected Label SiteName;

	protected Label ConfigurationWizardText;

	protected Label HybridSolutionCenterText;

	protected HyperLink hlSiteURL;

	protected BulletedList blServicesThatAreRunning;

	protected FeatureLinkSections UpgradeLinks;

	protected Panel PanelHybridTable;

	protected Panel PanelClickFinishLabel;

	protected Button BtnOkBottom;

	protected override void OnInit(EventArgs e)
	{
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		SPAdminConfigData configData = SPAdminConfigUtil.GetConfigData((Page)this);
		if (Page.IsPostBack)
		{
			return;
		}
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		Control master = Page.Master;
		if (context != null && master != null)
		{
			Control control = master.FindControl("PlaceHolderPageTitleInTitleArea");
			if (control.Controls.Count > 1 && control.Controls[1] is Literal)
			{
				Literal literal = control.Controls[1] as Literal;
				literal.Text = context.ScenarioTitle;
			}
			string text;
			if (!string.IsNullOrEmpty(configData.SiteName) && !string.IsNullOrEmpty(configData.SiteURL))
			{
				SiteName.Text = SPEncode.HtmlEncode(configData.SiteName);
				text = configData.SiteURL;
			}
			else
			{
				SiteName.Text = SPResource.GetString("farmconfigurationwizard_sitena", new object[0]);
				text = SPResource.GetString("farmconfigurationwizard_sitena", new object[0]);
				hlSiteURL.Enabled = false;
			}
			hlSiteURL.Text = text;
			hlSiteURL.NavigateUrl = text;
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId=533372\">{0}</a>", new object[1] { SPHttpUtility.HtmlEncode(GetResource("configurationwizards_hybridsolutioncenter")) });
		HybridSolutionCenterText.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("farmconfigurationwizard_hybridsolutioncenter", new object[0]), new object[1] { text2 });
		string text3 = string.Format(CultureInfo.InvariantCulture, "<a href=\"/configurationwizards.aspx\">{0}</a>", new object[1] { SPHttpUtility.HtmlDecode(GetResource("configurationwizards_pagetitle")) });
		ConfigurationWizardText.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("farmconfigurationwizard_morewizards", new object[0]), new object[1] { text3 });
		List<ListItem> list = new List<ListItem>();
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)item.Applications)
			{
				if ((int)((SPPersistedObject)item2).Status == 0)
				{
					list.Add(new ListItem(((SPPersistedObject)item2).TypeName));
				}
			}
		}
		list.Sort(new ListItemComparer());
		foreach (ListItem item3 in list)
		{
			blServicesThatAreRunning.Items.Add(item3);
		}
		BtnOkBottom.Text = SPResource.GetString("ButtonTextScenarioFinish", new object[0]);
		PanelHybridTable.Visible = !SPGlobal.IsSPO;
		PanelClickFinishLabel.Visible = SPGlobal.IsSPO;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			SPAdminConfigData configData = SPAdminConfigUtil.GetConfigData((Page)this);
			((Control)(object)UpgradeLinks).Visible = configData.IsUpgrade;
		}
	}

	protected void BtnOk_Click(object sender, EventArgs args)
	{
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context != null)
		{
			context.TransitionToNextPage(true);
		}
		else
		{
			SPUtility.Redirect("/", (SPRedirectFlags)1, HttpContext.Current);
		}
	}
}
