using System;
using System.Globalization;
using System.Net;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class PreviewUrlBuilderDocViz : IPreviewUrlBuilder
{
	private readonly IDelveApiContext apiContext;

	private string sharePointUri;

	private string SharePointUri
	{
		get
		{
			if (apiContext == null)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ContextNotSet, "Api context is not set.");
			}
			if (string.IsNullOrEmpty(sharePointUri))
			{
				Uri sharePointServerUrl = apiContext.SharePointServerUrl;
				sharePointUri = string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[2] { sharePointServerUrl.Scheme, sharePointServerUrl.Authority });
			}
			return sharePointUri;
		}
	}

	public PreviewUrlBuilderDocViz(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
	}

	public string BuildPreviewUrl(string siteId, string webId, string uniqueId, ulong docId, string token, string path)
	{
		string text = SharePointUri;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		if (string.IsNullOrEmpty(path))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_layouts/15/getpreview.ashx?guidSite={1}&guidWeb={2}&guidFile={3}&docId={4}&metadataToken={5}&clienttype={6}", text, WebUtility.UrlEncode(siteId), WebUtility.UrlEncode(webId), WebUtility.UrlEncode(uniqueId), docId, WebUtility.UrlEncode(token), apiContext.ClientType);
		}
		throw new NotImplementedException("Previews through the 'Path' parameter is currently not supported");
	}
}
