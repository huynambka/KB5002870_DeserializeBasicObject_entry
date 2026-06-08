using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002598 RID: 9624
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileControlContainer : Panel
	{
		// Token: 0x06017891 RID: 96401 RVA: 0x008F6A5B File Offset: 0x008F4C5B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
		}

		// Token: 0x06017892 RID: 96402 RVA: 0x008F6A6A File Offset: 0x008F4C6A
		protected override void Render(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x170070EB RID: 28907
		// (get) Token: 0x06017893 RID: 96403 RVA: 0x008F6A73 File Offset: 0x008F4C73
		// (set) Token: 0x06017894 RID: 96404 RVA: 0x008F6A7B File Offset: 0x008F4C7B
		public override ContentDirection Direction
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Direction;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_Direction = value;
			}
		}

		// Token: 0x0400F22D RID: 61997
		private ContentDirection m_Direction;
	}
}
