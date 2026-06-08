using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRibbonButton : Button
{
	private string m_strCmd;

	public string RibbonCommand
	{
		get
		{
			return m_strCmd;
		}
		set
		{
			m_strCmd = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("if (typeof(_v_rg_spbutton) == 'undefined')\r\nvar _v_rg_spbutton = new Array(); \r\n_v_rg_spbutton['{0}'] = '{1}';", m_strCmd, ClientID);
		base.OnPreRender(e);
		SPPageContentManager.RegisterStartupScript(Page, typeof(SPRibbonButton), ClientID, stringBuilder.ToString());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (new SPMonitoredScope("SPRibbonButton Control Render", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			output.Write("<div style='display:none'>");
			base.Render(output);
			output.Write("</div>");
		}
	}
}
