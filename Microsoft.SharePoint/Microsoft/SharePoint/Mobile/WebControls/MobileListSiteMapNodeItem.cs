using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025A4 RID: 9636
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class MobileListSiteMapNodeItem : SiteMapNodeItem
	{
		// Token: 0x060178C5 RID: 96453 RVA: 0x008F76F3 File Offset: 0x008F58F3
		public MobileListSiteMapNodeItem(int itemIndex, SiteMapNodeItemType itemType)
			: base(itemIndex, itemType)
		{
		}

		// Token: 0x060178C6 RID: 96454 RVA: 0x008F76FD File Offset: 0x008F58FD
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}
	}
}
