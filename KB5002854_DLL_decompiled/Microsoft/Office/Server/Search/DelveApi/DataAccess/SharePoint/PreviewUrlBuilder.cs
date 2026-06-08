using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class PreviewUrlBuilder : IPreviewUrlBuilder
{
	private readonly IDelveApiContext apiContext;

	public PreviewUrlBuilder(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
	}

	public string BuildPreviewUrl(string siteId, string webId, string uniqueId, ulong docId, string token, string path)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = ((apiContext.Fabric != HostFabric.Ols && apiContext.ClientPlatform.IsAndroidOrIosMobileClient()) ? apiContext.ApiRootUrl.AbsoluteUri : apiContext.ApiRootUrl.AbsolutePath);
		stringBuilder.Append(value);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "/documents/preview?siteid={0}&webid={1}&uniqueid={2}&docid={3}&token={4}&path={5}&clienttype={6}", WebUtility.UrlEncode(siteId), WebUtility.UrlEncode(webId), WebUtility.UrlEncode(uniqueId), docId.ToString(CultureInfo.InvariantCulture), WebUtility.UrlEncode(token), MiddleTierUtils.UrlEncodeWithPercent20(path), WebUtility.UrlEncode(apiContext.ClientType));
		return stringBuilder.ToString();
	}
}
