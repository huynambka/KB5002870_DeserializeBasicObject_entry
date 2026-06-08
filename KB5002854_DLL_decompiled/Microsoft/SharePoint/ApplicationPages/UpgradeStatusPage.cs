using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class UpgradeStatusPage : UpgradePage
{
	protected Label UpgradeStatusLabel;

	protected Label UpgradeDetailLabel;

	protected DetailsView DvUpgradeDetail;

	protected GridView GvUpgradeStatus;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		UpgradeStatusLabel.Text = SPResource.GetString("UpgradeSessions", new object[0]);
		UpgradeDetailLabel.Text = SPResource.GetString("UpgradeSessionDetails", new object[0]);
	}

	protected void GvUpgradeStatus_SelectedIndexChanged(object sender, EventArgs e)
	{
		DvUpgradeDetail.DataBind();
	}

	protected void GvUpgradeStatus_OnDataBound(object sender, EventArgs e)
	{
		DvUpgradeDetail.DataBind();
	}

	internal static string UpgradeSessionStatus(SPUpgradeSession session)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)session).Status == 0)
		{
			return SPResource.GetString("UpgradeRunning", new object[0]);
		}
		if (session.ErrorCount == 0)
		{
			return string.Format("<span class='ms-successcolor'>{0}</span>", SPHttpUtility.HtmlEncode(SPResource.GetString("UpgradeSucceeded", new object[0])));
		}
		return string.Format("<span class='ms-errorcolor'>{0}</span>", SPHttpUtility.HtmlEncode(SPResource.GetString("UpgradeFailed", new object[0])));
	}
}
