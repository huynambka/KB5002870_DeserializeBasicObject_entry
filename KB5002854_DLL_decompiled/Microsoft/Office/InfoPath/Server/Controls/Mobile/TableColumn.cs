using System.Web.UI;

namespace Microsoft.Office.InfoPath.Server.Controls.Mobile;

internal class TableColumn : MobileBase
{
	internal TableColumn()
	{
		base.HtmlStyle.EnsureStyle("border-top", "black solid 1px");
		base.HtmlStyle.EnsureStyle("border-bottom", "black solid 1px");
	}

	protected override void OnRender(HtmlTextWriter writer)
	{
		if (base.DeviceSupportsHtmlRendering)
		{
			writer.Write("<td style=\"");
			writer.Write(base.HtmlStyle.ToString());
			writer.Write("\" >");
			base.OnRender(writer);
			writer.Write("</td>");
		}
		else
		{
			base.OnRender(writer);
		}
	}
}
