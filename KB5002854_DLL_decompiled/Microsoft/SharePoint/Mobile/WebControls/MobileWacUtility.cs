using System;
using System.Globalization;
using System.Web;

namespace Microsoft.SharePoint.Mobile.WebControls;

internal static class MobileWacUtility
{
	public static string GetMobileViewportMetatTagContent(HttpContext httpContext)
	{
		return "width=device-width, user-scalable=no, initial-scale=1.0, minimum-scale=1.0, maximum-scale=1.0";
	}

	public static string GetMobileInitScript(HttpContext httpContext, string frameName)
	{
		string text = "if(document.documentMode && document.documentMode>=10){document.body.style.msContentZooming='none';var iframe=document.getElementById('" + frameName + "');if(iframe){iframe.style.msTouchAction='none';}}if (\"onpageshow\" in window){window.onpageshow=function(e){if (e.persisted){document.body.style.display=\"none\";location.reload();}};}";
		string text2 = httpContext.Request.UserAgent.ToUpper(CultureInfo.InvariantCulture) ?? string.Empty;
		if (text2.IndexOf("IPHONE", StringComparison.Ordinal) >= 0 || text2.IndexOf("IPOD", StringComparison.Ordinal) >= 0)
		{
			text = text + "function hideAddressbar(){if((typeof hideAddressbar.iframe)==\"undefined\"){hideAddressbar.iframe=document.getElementById(\"" + frameName + "\");hideAddressbar.windowWidth=hideAddressbar.windowHeight=0;}if((hideAddressbar.windowWidth!= window.innerWidth)||(hideAddressbar.windowHeight!=window.innerHeight)){var iFrameStyle=hideAddressbar.iframe.style;iFrameStyle.width=screen.width+\"px\";iFrameStyle.height=screen.height+\"px\";window.scrollTo(0,1);hideAddressbar.windowWidth=window.innerWidth;hideAddressbar.windowHeight=window.innerHeight;iFrameStyle.width=hideAddressbar.windowWidth+\"px\";iFrameStyle.height=hideAddressbar.windowHeight+\"px\";}}function delayHideAddressbar(){setTimeout('hideAddressbar()', 0);}function init(){hideAddressbar();window.addEventListener(\"resize\",delayHideAddressbar,true);}if((\"ontouchstart\" in document)&&window.innerWidth&&window.innerHeight&&window.addEventListener)window.addEventListener(\"load\",init,true);";
		}
		return text;
	}
}
