using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal class DocumentPreviewDataSourceRestApi : IDocumentPreviewDataSource
{
	private readonly IHttpClient sharePointHttpClient;

	private readonly PreviewUrlBuilderDocViz previewUrlBuilder;

	public DocumentPreviewDataSourceRestApi(IDelveApiContext apiContext, IHttpClient sharePointHttpClient)
	{
		this.sharePointHttpClient = sharePointHttpClient;
		previewUrlBuilder = new PreviewUrlBuilderDocViz(apiContext);
	}

	public async Task<HttpResponseMessage> GetPreviewAsync(string siteId, string webId, string uniqueId, ulong docId, string metadataToken, uint imageIndex, string resolution, string path)
	{
		string requestUrl = previewUrlBuilder.BuildPreviewUrl(siteId, webId, uniqueId, docId, metadataToken, path);
		if (imageIndex != 0)
		{
			requestUrl = requestUrl + "&index=" + imageIndex;
		}
		if (!string.IsNullOrEmpty(resolution))
		{
			requestUrl = requestUrl + "&resolution=" + WebUtility.UrlEncode(resolution);
		}
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveApi-DocumentPreviewDataSourceRestApi-GetDocumentPreview", TaggingUtilities.ReserveTag(8714401u), TaggingUtilities.ReserveTag(8714402u), TaggingUtilities.ReserveTag(8714403u), (SPLogType)0);
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			using HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, requestUrl);
			requestMessage.Headers.Add("Accept", "image/*");
			HttpResponseMessage response = await sharePointHttpClient.SendAsyncAndWrapResponse(requestMessage).ConfigureAwait(continueOnCapturedContext: false);
			monitor.Success();
			return response;
		}
		catch (Exception e)
		{
			monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(8714432u), TaggingUtilities.ReserveTag(8714433u));
			throw;
		}
	}
}
