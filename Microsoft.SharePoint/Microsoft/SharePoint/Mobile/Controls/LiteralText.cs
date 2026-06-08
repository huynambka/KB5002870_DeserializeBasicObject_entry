using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002566 RID: 9574
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class LiteralText : Literal
	{
		// Token: 0x170070A0 RID: 28832
		// (get) Token: 0x06017797 RID: 96151 RVA: 0x008F21A5 File Offset: 0x008F03A5
		// (set) Token: 0x06017796 RID: 96150 RVA: 0x008F219C File Offset: 0x008F039C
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

		// Token: 0x06017798 RID: 96152 RVA: 0x008F21AD File Offset: 0x008F03AD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (this.m_breakAfter)
			{
				writer.WriteBreak();
			}
		}

		// Token: 0x0400F1EC RID: 61932
		private bool m_breakAfter = true;
	}
}
