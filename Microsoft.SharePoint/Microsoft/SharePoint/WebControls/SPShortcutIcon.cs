using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002250 RID: 8784
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPShortcutIcon : SPControl
	{
		// Token: 0x1700662D RID: 26157
		// (get) Token: 0x0601583C RID: 88124 RVA: 0x0084354A File Offset: 0x0084174A
		// (set) Token: 0x0601583D RID: 88125 RVA: 0x00843552 File Offset: 0x00841752
		public Uri IconUrl { get; set; }

		// Token: 0x0601583E RID: 88126 RVA: 0x0084355B File Offset: 0x0084175B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(SPShortcutIcon)] = this;
		}

		// Token: 0x0601583F RID: 88127 RVA: 0x0084357F File Offset: 0x0084177F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ImageLink.AddImageToPage(this.IconUrl.ToString());
		}

		// Token: 0x06015840 RID: 88128 RVA: 0x00843598 File Offset: 0x00841798
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("SPShortcutIcon Control Render"))
			{
				if (this.Visible && this.IconUrl != null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "<link rel=\"shortcut icon\" href=\"{0}\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />", new object[] { SPHttpUtility.HtmlEncode(this.IconUrl.ToString()) });
					writer.Write(text);
				}
			}
		}

		// Token: 0x06015841 RID: 88129 RVA: 0x00843614 File Offset: 0x00841814
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPShortcutIcon GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPShortcutIcon)] as SPShortcutIcon;
		}

		// Token: 0x0400DE9C RID: 56988
		private const string c_linkMarkup = "<link rel=\"shortcut icon\" href=\"{0}\" type=\"image/vnd.microsoft.icon\" id=\"favicon\" />";
	}
}
