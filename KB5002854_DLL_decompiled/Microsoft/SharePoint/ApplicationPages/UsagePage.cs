using System;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UsagePage : WebAdminPageBase
{
	protected Label LabelDiskUsed;

	protected Label LabelPercentUsedByDiscussions;

	protected Label LabelDiskQuota;

	protected Label LabelBWUsed;

	protected Label LabelHits;

	protected Label LabelUserQuota;

	protected Label LabelUsers;

	protected Panel PanelADModeSection;

	protected DataGrid DgUsageDetails;

	protected SPSite m_site;

	protected SPWeb m_web;

	protected SPWeb m_rootWeb;

	protected UsageInfo ui;

	protected SPQuota q;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2097152;

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (SPUsageService.IsUsageReportingEnabled())
		{
			if (m_site == null)
			{
				m_site = SPControl.GetContextSite(((Control)(object)this).Context);
			}
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
			}
			if (m_rootWeb == null)
			{
				m_rootWeb = m_site.RootWeb;
			}
			ui = m_site.Usage;
			q = m_site.Quota;
			string text = SPResource.GetString("NotApplicable", new object[0]);
			string text2 = SPResource.GetString("MegaBytes", new object[0]);
			LabelDiskQuota.Text = ((q.StorageMaximumLevel == 0) ? text : (q.StorageMaximumLevel / 1048576 + text2));
			LabelUserQuota.Text = ((q.InvitedUserMaximumLevel == 0) ? text : (q.InvitedUserMaximumLevel + SPResource.GetString("Users", new object[0])));
			PanelADModeSection.Visible = SPWebService.ContentService.CreateActiveDirectoryAccounts;
			int num = 0;
			try
			{
				num = (int)((double)ui.DiscussionStorage / (double)ui.Storage * 100.0 + 0.5);
			}
			catch (DivideByZeroException)
			{
			}
			catch (OverflowException)
			{
			}
			string text3 = ((StringDictionary)(object)m_web.Properties)["vti_siteusagetotalbandwidth"];
			text3 = ((text3 == null) ? "0" : text3);
			string text4 = ((StringDictionary)(object)m_rootWeb.Properties)["vti_siteusagetotalvisits"];
			text4 = ((text4 == null) ? "0" : text4);
			long num2 = Convert.ToInt64(text3);
			LabelPercentUsedByDiscussions.Text = num.ToString();
			LabelDiskUsed.Text = (ui.Storage + 524288) / 1048576 + text2;
			LabelBWUsed.Text = (num2 + 524288) / 1048576 + SPResource.GetString("MegaBytesPerDay", new object[0]);
			LabelHits.Text = text4;
			LabelUsers.Text = (((SPBaseCollection)m_site.RootWeb.SiteUsers).Count - 1).ToString();
		}
	}
}
