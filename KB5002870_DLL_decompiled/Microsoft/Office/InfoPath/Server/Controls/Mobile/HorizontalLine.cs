using System.Web.UI;

namespace Microsoft.Office.InfoPath.Server.Controls.Mobile;

internal class HorizontalLine : MobileBase
{
	protected override void OnRender(HtmlTextWriter writer)
	{
		if (base.DeviceSupportsHtmlRendering)
		{
			writer.Write("<HR />");
		}
	}
}
