using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002563 RID: 9571
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SelectionList : DropDownList
	{
		// Token: 0x1700709A RID: 28826
		// (get) Token: 0x06017787 RID: 96135 RVA: 0x008F20ED File Offset: 0x008F02ED
		// (set) Token: 0x06017786 RID: 96134 RVA: 0x008F20E4 File Offset: 0x008F02E4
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

		// Token: 0x1700709B RID: 28827
		// (get) Token: 0x06017789 RID: 96137 RVA: 0x008F20FE File Offset: 0x008F02FE
		// (set) Token: 0x06017788 RID: 96136 RVA: 0x008F20F5 File Offset: 0x008F02F5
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

		// Token: 0x0601778A RID: 96138 RVA: 0x008F2106 File Offset: 0x008F0306
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (this.m_breakAfter)
			{
				writer.WriteBreak();
			}
		}

		// Token: 0x0400F1E9 RID: 61929
		private bool m_breakAfter = true;
	}
}
