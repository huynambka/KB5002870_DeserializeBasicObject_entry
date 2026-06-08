using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x0200256A RID: 9578
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class ImageBase : Image
	{
		// Token: 0x170070A5 RID: 28837
		// (get) Token: 0x060177A6 RID: 96166 RVA: 0x008F230B File Offset: 0x008F050B
		public AttributeCollection CustomAttributes
		{
			get
			{
				return base.Attributes;
			}
		}

		// Token: 0x170070A6 RID: 28838
		// (get) Token: 0x060177A8 RID: 96168 RVA: 0x008F231C File Offset: 0x008F051C
		// (set) Token: 0x060177A7 RID: 96167 RVA: 0x008F2313 File Offset: 0x008F0513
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

		// Token: 0x170070A7 RID: 28839
		// (get) Token: 0x060177AA RID: 96170 RVA: 0x008F232D File Offset: 0x008F052D
		// (set) Token: 0x060177A9 RID: 96169 RVA: 0x008F2324 File Offset: 0x008F0524
		public string NavigateUrl { get; set; }

		// Token: 0x060177AB RID: 96171 RVA: 0x008F2338 File Offset: 0x008F0538
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (!string.IsNullOrEmpty(this.NavigateUrl))
			{
				writer.WriteBeginTag("a");
				writer.WriteAttribute("href", this.NavigateUrl);
				writer.Write('>');
			}
			base.Render(writer);
			if (!string.IsNullOrEmpty(this.NavigateUrl))
			{
				writer.WriteEndTag("a");
			}
			if (this.m_breakAfter)
			{
				writer.WriteBreak();
				return;
			}
			writer.WriteLine("&nbsp;");
		}

		// Token: 0x0400F1F3 RID: 61939
		private const string c_anchorTag = "a";

		// Token: 0x0400F1F4 RID: 61940
		private const string c_linkAttribute = "href";

		// Token: 0x0400F1F5 RID: 61941
		private const string c_anchorNamePrefix = "#";

		// Token: 0x0400F1F6 RID: 61942
		private bool m_breakAfter;
	}
}
