using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class MySubsPage : SubsManageBasePage
{
	private const string UserIdentityPropertyName = "UserIdentity";

	internal const string UpgradeNotificationScriptFormat = "SP.SOD.executeFunc('core.js', 'SP.UI.Notify.addNotification', function() {{addNotification('{0}', false);}});";

	protected PlaceHolder PanelImmediate;

	protected PlaceHolder PanelDaily;

	protected PlaceHolder PanelWeekly;

	protected PlaceHolder PanelNoAlerts;

	protected Repeater RepeaterImmediate;

	protected Repeater RepeaterDaily;

	protected Repeater RepeaterWeekly;

	protected SPLinkButton idNewAlert;

	private bool UpgradeSearchAlerts(SPAlertCollection userAlerts)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		bool flag = true;
		foreach (SPAlert item in (SPBaseCollection)userAlerts)
		{
			SPAlert val = item;
			if (!flag)
			{
				break;
			}
			if (!string.IsNullOrEmpty(((StringDictionary)(object)val.Properties)["UserIdentity"]))
			{
				continue;
			}
			try
			{
				val.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2376713u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Alerts, (ULSTraceLevel)10, "{0}", new object[1] { ex.Message });
				if (ex is SPException)
				{
					throw;
				}
				flag = false;
			}
		}
		return flag;
	}

	private void CheckUpgradeSearchAlerts(SPWeb web)
	{
		if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "UpgradeSearchAlerts"))
		{
			bool flag = false;
			if (!web.AllowUnsafeUpdates)
			{
				flag = true;
				web.AllowUnsafeUpdates = true;
			}
			bool flag2 = UpgradeSearchAlerts(web.CurrentUser.Alerts);
			if (flag)
			{
				web.AllowUnsafeUpdates = false;
			}
			string text = "$Resources:" + (flag2 ? "rs_SearchAlertUpgradeNotificationSuccess" : "rs_SearchAlertUpgradeNotificationFailure") + ";";
			string text2 = string.Format(CultureInfo.InvariantCulture, "SP.SOD.executeFunc('core.js', 'SP.UI.Notify.addNotification', function() {{addNotification('{0}', false);}});", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(SPUtility.GetLocalizedString(text, "Microsoft.Office.Server.Search", (uint)web.UICulture.LCID)) });
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "MySubsSearchAlertsNotification", text2);
		}
	}

	private void DisableNewAlertForSearchRequest()
	{
		((Control)(object)idNewAlert).Visible = !SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "SearchAlerts");
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).CheckRights();
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			CheckUpgradeSearchAlerts(contextWeb);
			UpdateAlerts(contextWeb.CurrentUser, bSiteSubs: false, PanelImmediate, PanelDaily, PanelWeekly, PanelNoAlerts, RepeaterImmediate, RepeaterDaily, RepeaterWeekly);
			DisableNewAlertForSearchRequest();
		}
	}

	protected void BtnDeleteAlerts_Click(object sender, EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		DeleteAlerts(contextWeb.CurrentUser, bSiteSubs: false, PanelImmediate, PanelDaily, PanelWeekly, PanelNoAlerts, RepeaterImmediate, RepeaterDaily, RepeaterWeekly);
		SPUtility.Redirect("MySubs.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
