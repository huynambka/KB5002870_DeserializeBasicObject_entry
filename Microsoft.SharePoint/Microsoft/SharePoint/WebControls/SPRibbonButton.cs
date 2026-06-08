using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002248 RID: 8776
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPRibbonButton : Button
	{
		// Token: 0x17006628 RID: 26152
		// (get) Token: 0x0601581C RID: 88092 RVA: 0x00842E75 File Offset: 0x00841075
		// (set) Token: 0x0601581D RID: 88093 RVA: 0x00842E7D File Offset: 0x0084107D
		public string RibbonCommand
		{
			get
			{
				return this.m_strCmd;
			}
			set
			{
				this.m_strCmd = value;
			}
		}

		// Token: 0x0601581E RID: 88094 RVA: 0x00842E88 File Offset: 0x00841088
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("if (typeof(_v_rg_spbutton) == 'undefined')\r\nvar _v_rg_spbutton = new Array(); \r\n_v_rg_spbutton['{0}'] = '{1}';", this.m_strCmd, this.ClientID);
			base.OnPreRender(e);
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPRibbonButton), this.ClientID, stringBuilder.ToString());
		}

		// Token: 0x0601581F RID: 88095 RVA: 0x00842EDC File Offset: 0x008410DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (new SPMonitoredScope("SPRibbonButton Control Render", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				output.Write("<div style='display:none'>");
				base.Render(output);
				output.Write("</div>");
			}
		}

		// Token: 0x0400DE8A RID: 56970
		private string m_strCmd;
	}
}
