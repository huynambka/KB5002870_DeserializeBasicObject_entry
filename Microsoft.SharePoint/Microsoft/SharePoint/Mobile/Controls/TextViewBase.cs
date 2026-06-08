using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002567 RID: 9575
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class TextViewBase : Literal
	{
		// Token: 0x170070A1 RID: 28833
		// (get) Token: 0x0601779B RID: 96155 RVA: 0x008F21DC File Offset: 0x008F03DC
		// (set) Token: 0x0601779A RID: 96154 RVA: 0x008F21D3 File Offset: 0x008F03D3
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

		// Token: 0x170070A2 RID: 28834
		// (get) Token: 0x0601779D RID: 96157 RVA: 0x008F21ED File Offset: 0x008F03ED
		// (set) Token: 0x0601779C RID: 96156 RVA: 0x008F21E4 File Offset: 0x008F03E4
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

		// Token: 0x170070A3 RID: 28835
		// (get) Token: 0x0601779E RID: 96158 RVA: 0x008F21F5 File Offset: 0x008F03F5
		// (set) Token: 0x0601779F RID: 96159 RVA: 0x008F21FD File Offset: 0x008F03FD
		public bool BoldFont { get; set; }

		// Token: 0x170070A4 RID: 28836
		// (get) Token: 0x060177A0 RID: 96160 RVA: 0x008F2206 File Offset: 0x008F0406
		// (set) Token: 0x060177A1 RID: 96161 RVA: 0x008F220E File Offset: 0x008F040E
		public Color ForeColor { get; set; }

		// Token: 0x060177A2 RID: 96162 RVA: 0x008F2218 File Offset: 0x008F0418
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.ForeColor != Color.Empty)
			{
				writer.WriteBeginTag(this.c_fontTag);
				writer.WriteAttribute(this.c_colorAttribute, ColorTranslator.ToHtml(this.ForeColor));
				writer.Write('>');
			}
			if (this.BoldFont)
			{
				writer.WriteFullBeginTag(this.c_boldTag);
			}
			base.Render(writer);
			if (this.BoldFont)
			{
				writer.WriteEndTag(this.c_boldTag);
			}
			if (this.ForeColor != Color.Empty)
			{
				writer.WriteEndTag(this.c_fontTag);
			}
			if (this.m_breakAfter)
			{
				writer.WriteBreak();
			}
		}

		// Token: 0x0400F1ED RID: 61933
		private string c_fontTag = "font";

		// Token: 0x0400F1EE RID: 61934
		private string c_boldTag = "b";

		// Token: 0x0400F1EF RID: 61935
		private string c_colorAttribute = "color";

		// Token: 0x0400F1F0 RID: 61936
		private bool m_breakAfter = true;
	}
}
