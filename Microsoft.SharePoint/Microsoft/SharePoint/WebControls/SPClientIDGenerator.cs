using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002257 RID: 8791
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPClientIDGenerator : SPControl
	{
		// Token: 0x17006632 RID: 26162
		// (get) Token: 0x0601585A RID: 88154 RVA: 0x00843C85 File Offset: 0x00841E85
		// (set) Token: 0x0601585B RID: 88155 RVA: 0x00843C8D File Offset: 0x00841E8D
		public string ServerControlID
		{
			get
			{
				return this.m_serverControlID;
			}
			set
			{
				this.m_serverControlID = value;
			}
		}

		// Token: 0x0601585C RID: 88156 RVA: 0x00843C98 File Offset: 0x00841E98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("SPClientIDGenerator Control Render"))
			{
				if (!base.InDesign)
				{
					string[] array = this.ServerControlID.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text in array)
					{
						Control control = this.Page.Master.FindControl(text);
						if (control != null)
						{
							stringBuilder.AppendLine(string.Concat(new string[] { "var g_clientId", text, " = \"", control.ClientID, "\";" }));
						}
					}
					SPPageContentManager.RegisterStartupScript(this, typeof(SPClientIDGenerator), "SPClientIDGenerator", stringBuilder.ToString());
				}
			}
		}

		// Token: 0x0400DEA3 RID: 56995
		private string m_serverControlID;
	}
}
