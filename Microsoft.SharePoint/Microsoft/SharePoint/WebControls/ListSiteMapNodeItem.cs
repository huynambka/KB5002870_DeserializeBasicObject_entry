using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002425 RID: 9253
	public class ListSiteMapNodeItem : SiteMapNodeItem
	{
		// Token: 0x06016BF7 RID: 93175 RVA: 0x008AEF0C File Offset: 0x008AD10C
		public ListSiteMapNodeItem(int itemIndex, SiteMapNodeItemType itemType)
			: base(itemIndex, itemType)
		{
		}

		// Token: 0x06016BF8 RID: 93176 RVA: 0x008AEF16 File Offset: 0x008AD116
		protected override void Render(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}
	}
}
