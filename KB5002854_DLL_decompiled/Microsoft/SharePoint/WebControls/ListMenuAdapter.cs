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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ListMenuAdapter : MenuAdapter
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (new SPMonitoredScope("ListMenuAdapter Control Render", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (!(base.Control is ListMenu listMenu))
			{
				ULS.SendTraceTag(1647864419u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ListMenuAdapter.Control is not a ListMenu");
				return;
			}
			ArrayList arrayList = new ArrayList(base.Control.Items.Count);
			foreach (MenuItem item in base.Control.Items)
			{
				arrayList.Add(item);
			}
			if (listMenu.TextDirection == "rtl")
			{
				arrayList.Reverse();
			}
			RenderItems(writer, arrayList, isRoot: true);
		}
	}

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
		foreach (MenuItem item in items)
		{
			RenderItem(writer, item, 0);
		}
		writer.WriteEndTag("ul");
	}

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
			RenderItems(writer, item.ChildItems, isRoot: false);
		}
		writer.WriteEndTag("li");
	}
}
