using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002564 RID: 9572
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class Link : HyperLink
	{
		// Token: 0x1700709C RID: 28828
		// (get) Token: 0x0601778D RID: 96141 RVA: 0x008F2135 File Offset: 0x008F0335
		// (set) Token: 0x0601778C RID: 96140 RVA: 0x008F212C File Offset: 0x008F032C
		public bool BreakAfter
		{
			get
			{
				return this.m_breakAfter;
			}
			set
			{
				this.m_breakAfter = value;
			}
		}

		// Token: 0x1700709D RID: 28829
		// (get) Token: 0x0601778F RID: 96143 RVA: 0x008F2146 File Offset: 0x008F0346
		// (set) Token: 0x0601778E RID: 96142 RVA: 0x008F213D File Offset: 0x008F033D
		public new string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1700709E RID: 28830
		// (get) Token: 0x06017790 RID: 96144 RVA: 0x008F214E File Offset: 0x008F034E
		public AttributeCollection CustomAttributes
		{
			get
			{
				return base.Attributes;
			}
		}

		// Token: 0x06017791 RID: 96145 RVA: 0x008F2156 File Offset: 0x008F0356
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (this.m_breakAfter)
			{
				writer.WriteBreak();
			}
		}

		// Token: 0x0400F1EA RID: 61930
		private bool m_breakAfter = true;
	}
}
