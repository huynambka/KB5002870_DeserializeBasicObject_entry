using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossResources : IResources
{
	private string m_MicrosoftAjaxJs = "inc/accsvc/MicrosoftAjax.js";

	private string m_JsGrid = "JsGrid.js";

	private string m_RteJs = "form.js";

	private string m_RteCss = "styles/forms.css";

	private string m_JsGridRes = "SP.JsGrid.Res.resx?All";

	private string m_SpRes = "SP.Res.resx";

	private string m_AccsrvImageCluster = "images/accsrv.png";

	private string m_defaultResourceFile = "AccsrvWss";

	public string MicrosoftAjaxJs => m_MicrosoftAjaxJs;

	public string JsGrid => m_JsGrid;

	public string RteJs => m_RteJs;

	public string RteCss => m_RteCss;

	public string JsGridRes => m_JsGridRes;

	public string SpRes => m_SpRes;

	public string GridScriptUrl => Encoding.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl(JsGrid, false), allowHashParameter: true);

	public string GridResourceUrl => Encoding.UrlPathEncode(SPUtility.MakeBrowserCacheSafeScriptResourceUrl(JsGridRes), allowHashParameter: true);

	public string RteScriptUrl => Encoding.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl(RteJs, true), allowHashParameter: true);

	public string RteCssUrl => Encoding.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl(RteCss, true), allowHashParameter: true);

	public string ImageClusterUrl => Encoding.HtmlUrlAttributeEncode(Encoding.UrlPathEncode(SPUtility.MakeBrowserCacheSafeLayoutsUrl(m_AccsrvImageCluster, false), allowHashParameter: true));

	public string DefaultResourceFile => m_defaultResourceFile;

	public string GetResourceUrl(string resourceName, bool localizable)
	{
		return SPUtility.MakeBrowserCacheSafeLayoutsUrl(resourceName, localizable);
	}
}
