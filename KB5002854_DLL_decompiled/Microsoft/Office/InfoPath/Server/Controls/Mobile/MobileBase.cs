using System.Web.Mobile;
using System.Web.UI.MobileControls;

namespace Microsoft.Office.InfoPath.Server.Controls.Mobile;

internal class MobileBase : MobileControl
{
	private bool? _deviceSupportsHtmlRendering;

	private MobileHtmlStyle _htmlStyle;

	internal bool DeviceSupportsHtmlRendering
	{
		get
		{
			if (!_deviceSupportsHtmlRendering.HasValue)
			{
				MobileCapabilities mobileCapabilities = Page.Request.Browser as MobileCapabilities;
				_deviceSupportsHtmlRendering = mobileCapabilities != null && mobileCapabilities.PreferredRenderingMime == "text/html";
			}
			return _deviceSupportsHtmlRendering.Value;
		}
	}

	internal MobileHtmlStyle HtmlStyle => _htmlStyle;

	internal MobileBase()
	{
		_htmlStyle = new MobileHtmlStyle();
	}
}
