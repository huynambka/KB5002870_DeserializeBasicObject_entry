using System.Globalization;
using System.Web.UI;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class UserAgentInfo
{
	private UserAgentInfo()
	{
	}

	internal static void Render(Page page, Document document)
	{
		Render(page, document.Browser, document.BrowserRmj);
	}

	internal static void Render(Page page, Browser browser, int browserRmj)
	{
		int num = (int)browser.Type;
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
		if (val != null && val.CompatibilityLevel == 14)
		{
			num = browser.O14CompatibleType;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "function UserAgentInfo() {{}} UserAgentInfo.strBrowser = {0};UserAgentInfo.strBrowserType = {1};UserAgentInfo.intBrowserRmj = {2};", new object[3] { browser.ClientSideId, num, browserRmj });
		SPPageContentManager.RegisterStartupScript(page, typeof(XmlFormView), "InfoPath_UserAgentInfo", text);
	}
}
