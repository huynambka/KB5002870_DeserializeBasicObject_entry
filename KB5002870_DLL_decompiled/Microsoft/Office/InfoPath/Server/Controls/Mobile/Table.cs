using System;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Controls.Mobile;

internal class Table : MobileBase
{
	internal Table()
	{
		base.HtmlStyle.EnsureStyle("border", "black solid 2px");
		base.HtmlStyle.EnsureStyle("border-collapse", "collapse");
		base.HtmlStyle.EnsureStyle("width", "100%");
	}

	protected override void OnRender(HtmlTextWriter writer)
	{
		if (base.DeviceSupportsHtmlRendering)
		{
			writer.Write("<table style=\"");
			writer.Write(base.HtmlStyle.ToString());
			writer.Write("\" >");
			base.OnRender(writer);
			writer.Write("</table>");
		}
		else
		{
			base.OnRender(writer);
		}
	}

	protected override void AddedControl(Control control, int index)
	{
		if (base.DeviceSupportsHtmlRendering)
		{
			TableRow tableRow = control as TableRow;
			if (tableRow == null)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileTableArgumentException));
			}
		}
		base.AddedControl(control, index);
	}
}
