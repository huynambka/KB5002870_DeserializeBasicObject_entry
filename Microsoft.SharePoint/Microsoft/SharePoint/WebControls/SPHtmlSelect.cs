using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E3 RID: 9187
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPHtmlSelect : HtmlSelect
	{
		// Token: 0x17006C36 RID: 27702
		// (get) Token: 0x0601691C RID: 92444 RVA: 0x008A1550 File Offset: 0x0089F750
		// (set) Token: 0x0601691D RID: 92445 RVA: 0x008A1558 File Offset: 0x0089F758
		public int Width
		{
			get
			{
				return this.m_width;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_width = value;
			}
		}

		// Token: 0x17006C37 RID: 27703
		// (get) Token: 0x0601691E RID: 92446 RVA: 0x008A156B File Offset: 0x0089F76B
		// (set) Token: 0x0601691F RID: 92447 RVA: 0x008A1573 File Offset: 0x0089F773
		public int Height
		{
			get
			{
				return this.m_height;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.m_height = value;
			}
		}

		// Token: 0x06016920 RID: 92448 RVA: 0x008A1588 File Offset: 0x0089F788
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ScriptLink.Register(this, this.Page, "groupeditempicker.js", false);
			base.Attributes.CssStyle.Add(SPFarm.Local.UseMinWidthForHtmlPicker ? "min-width" : "width", this.m_width + "px");
			base.Attributes.CssStyle.Add(HtmlTextWriterStyle.Height, this.m_height + "px");
			base.Attributes.CssStyle.Add(HtmlTextWriterStyle.Overflow, "auto");
		}

		// Token: 0x0400E6C6 RID: 59078
		private int m_width = 190;

		// Token: 0x0400E6C7 RID: 59079
		private int m_height = 150;
	}
}
