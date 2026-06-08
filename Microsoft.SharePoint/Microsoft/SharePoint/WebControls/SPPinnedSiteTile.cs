using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200225C RID: 8796
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPPinnedSiteTile : SPControl
	{
		// Token: 0x1700663E RID: 26174
		// (get) Token: 0x0601587F RID: 88191 RVA: 0x00844321 File Offset: 0x00842521
		// (set) Token: 0x06015880 RID: 88192 RVA: 0x00844329 File Offset: 0x00842529
		public Uri TileUrl { get; set; }

		// Token: 0x1700663F RID: 26175
		// (get) Token: 0x06015881 RID: 88193 RVA: 0x00844332 File Offset: 0x00842532
		// (set) Token: 0x06015882 RID: 88194 RVA: 0x0084433A File Offset: 0x0084253A
		public string TileColor { get; set; }

		// Token: 0x06015883 RID: 88195 RVA: 0x00844343 File Offset: 0x00842543
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(SPPinnedSiteTile)] = this;
		}

		// Token: 0x06015884 RID: 88196 RVA: 0x00844368 File Offset: 0x00842568
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			using (SPControl.NewSPMonitoredScope("SPPinnedSiteTile Control CreateChildControls"))
			{
				if (this.Visible && this.TileUrl != null)
				{
					HtmlMeta htmlMeta = new HtmlMeta();
					htmlMeta.Name = "msapplication-TileImage";
					htmlMeta.Content = this.TileUrl.ToString();
					this.Controls.Add(htmlMeta);
					if (!string.IsNullOrWhiteSpace(this.TileColor))
					{
						HtmlMeta htmlMeta2 = new HtmlMeta();
						htmlMeta2.Name = "msapplication-TileColor";
						htmlMeta2.Content = this.TileColor;
						this.Controls.Add(htmlMeta2);
					}
				}
			}
		}

		// Token: 0x06015885 RID: 88197 RVA: 0x00844424 File Offset: 0x00842624
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPPinnedSiteTile GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPPinnedSiteTile)] as SPPinnedSiteTile;
		}
	}
}
