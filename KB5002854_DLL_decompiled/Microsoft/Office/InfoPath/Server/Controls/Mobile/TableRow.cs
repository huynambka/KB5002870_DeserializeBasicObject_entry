using System;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Controls.Mobile;

internal class TableRow : MobileBase
{
	protected override void OnRender(HtmlTextWriter writer)
	{
		if (base.DeviceSupportsHtmlRendering)
		{
			writer.Write("<tr style=\"");
			writer.Write(base.HtmlStyle.ToString());
			writer.Write("\" >");
			base.OnRender(writer);
			writer.Write("</tr>");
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
			TableColumn tableColumn = control as TableColumn;
			if (tableColumn == null)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.TableColumnArgumentException));
			}
		}
		base.AddedControl(control, index);
	}
}
