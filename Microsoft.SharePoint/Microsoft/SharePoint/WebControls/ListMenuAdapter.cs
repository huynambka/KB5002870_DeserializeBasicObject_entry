using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.Adapters;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002226 RID: 8742
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListMenuAdapter : MenuAdapter
	{
		// Token: 0x0601575F RID: 87903 RVA: 0x0083FE8C File Offset: 0x0083E08C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (new SPMonitoredScope("ListMenuAdapter Control Render", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				ListMenu listMenu = base.Control as ListMenu;
				if (listMenu == null)
				{
					ULS.SendTraceTag(1647864419U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ListMenuAdapter.Control is not a ListMenu");
				}
				else
				{
					ArrayList arrayList = new ArrayList(base.Control.Items.Count);
					foreach (object obj in base.Control.Items)
					{
						MenuItem menuItem = (MenuItem)obj;
						arrayList.Add(menuItem);
					}
					if (listMenu.TextDirection == "rtl")
					{
						arrayList.Reverse();
					}
					this.RenderItems(writer, arrayList, true);
				}
			}
		}

		// Token: 0x06015760 RID: 87904 RVA: 0x0083FF94 File Offset: 0x0083E194
		private void RenderItems(HtmlTextWriter writer, ICollection items, bool isRoot)
		{
			if (items.Count == 0)
			{
				return;
			}
			writer.WriteBeginTag("ul");
			if (isRoot)
			{
				string cssClass = base.Control.ControlStyle.CssClass;
				if (!string.IsNullOrEmpty(cssClass))
				{
					writer.WriteAttribute("class", cssClass);
				}
			}
			writer.Write('>');
			foreach (object obj in items)
			{
				MenuItem menuItem = (MenuItem)obj;
				this.RenderItem(writer, menuItem, 0);
			}
			writer.WriteEndTag("ul");
		}

		// Token: 0x06015761 RID: 87905 RVA: 0x0084003C File Offset: 0x0083E23C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderItem(HtmlTextWriter writer, MenuItem item, int pos)
		{
			ListMenu listMenu = base.Control as ListMenu;
			writer.WriteBeginTag("li");
			if (!string.IsNullOrEmpty(listMenu.SelectedCssClass) && item.Selected)
			{
				writer.WriteAttribute("class", listMenu.SelectedCssClass);
			}
			writer.Write('>');
			if (!string.IsNullOrEmpty(item.NavigateUrl) && item.Selectable)
			{
				writer.WriteBeginTag("a");
				writer.WriteAttribute("href", base.Page.ResolveUrl(SPEncode.UrlEncodeAsUrl(item.NavigateUrl)));
				writer.Write('>');
				writer.Write(item.Text);
				writer.WriteEndTag("a");
			}
			else
			{
				writer.WriteBeginTag("span");
				writer.Write('>');
				writer.Write(item.Text);
				writer.WriteEndTag("span");
				item.Selectable = false;
			}
			if (item.ChildItems != null && item.ChildItems.Count > 0)
			{
				this.RenderItems(writer, item.ChildItems, false);
			}
			writer.WriteEndTag("li");
		}
	}
}
