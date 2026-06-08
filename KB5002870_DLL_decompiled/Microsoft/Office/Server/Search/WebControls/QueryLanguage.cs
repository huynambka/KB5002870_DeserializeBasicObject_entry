using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public enum QueryLanguage
{
	[Resources("", "", "DualChineseSearch_BROWSER_TEXT")]
	ByBrowser,
	[Resources("", "", "DualChineseSearch_TRADITIONAL_CHINESE")]
	TraditionalChinese,
	[Resources("", "", "DualChineseSearch_SIMPLIFIED_CHINESE")]
	SimplifiedChinese
}
