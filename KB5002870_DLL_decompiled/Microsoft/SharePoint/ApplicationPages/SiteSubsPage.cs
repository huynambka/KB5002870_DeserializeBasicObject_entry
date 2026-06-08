using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteSubsPage : SubsManageBasePage
{
	private const string KEY_Login = "Login";

	protected DropDownList DdlUserName;

	protected PlaceHolder PanelImmediate;

	protected PlaceHolder PanelDaily;

	protected PlaceHolder PanelWeekly;

	protected PlaceHolder PanelNoAlerts;

	protected Repeater RepeaterImmediate;

	protected Repeater RepeaterDaily;

	protected Repeater RepeaterWeekly;

	private string strLogin;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)274877906944L;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).CheckRights();
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string[] array = default(string[]);
		string[] array2 = default(string[]);
		contextWeb.Alerts.GetUniqueUsers(ref array, ref array2);
		int num = 1 + ((array != null) ? array.Length : 0);
		string[] array3 = new string[num];
		array3[0] = SPResource.GetString("AlertUserNone", new object[0]);
		if (array != null && array2 != null && array.Length > 0 && array2.Length > 0)
		{
			for (int i = 1; i < array3.Length; i++)
			{
				if (!string.IsNullOrEmpty(array2[i - 1]))
				{
					array3[i] = array2[i - 1] + " (" + array[i - 1] + ")";
				}
				else
				{
					array3[i] = array[i - 1];
				}
			}
		}
		strLogin = ((DdlUserName.SelectedIndex > 0 && array != null && array.Length > DdlUserName.SelectedIndex - 1) ? array[DdlUserName.SelectedIndex - 1] : null);
		int selectedIndex = DdlUserName.SelectedIndex;
		DdlUserName.DataSource = array3;
		DdlUserName.DataBind();
		if (DdlUserName.Items.Count > selectedIndex)
		{
			DdlUserName.SelectedIndex = selectedIndex;
		}
		((Control)(object)this).Page.SetFocus(DdlUserName);
	}

	protected void BtnUpdateAlerts_Click(object sender, EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		if (!string.IsNullOrEmpty(strLogin))
		{
			SPUser user = contextWeb.SiteUsers[strLogin];
			UpdateAlerts(user, bSiteSubs: true, PanelImmediate, PanelDaily, PanelWeekly, PanelNoAlerts, RepeaterImmediate, RepeaterDaily, RepeaterWeekly);
		}
		else
		{
			PanelImmediate.Visible = false;
			PanelDaily.Visible = false;
			PanelWeekly.Visible = false;
			PanelNoAlerts.Visible = true;
		}
		((Control)(object)this).ViewState["Login"] = strLogin;
	}

	protected void BtnDeleteAlerts_Click(object sender, EventArgs e)
	{
		string text = (string)((Control)(object)this).ViewState["Login"];
		if (text != null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			SPUser user = contextWeb.SiteUsers[text];
			DeleteAlerts(user, bSiteSubs: true, PanelImmediate, PanelDaily, PanelWeekly, PanelNoAlerts, RepeaterImmediate, RepeaterDaily, RepeaterWeekly);
			UpdateAlerts(user, bSiteSubs: true, PanelImmediate, PanelDaily, PanelWeekly, PanelNoAlerts, RepeaterImmediate, RepeaterDaily, RepeaterWeekly);
		}
	}
}
