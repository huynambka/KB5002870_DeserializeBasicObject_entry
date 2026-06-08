using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveEmbed.DataModel;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataAccess.DocViz;

internal class SharePointDocVizDataSource
{
	private const string PREVIEW_PARTITION_ID = "74508fd7-9820-49b3-9c40-d4047c957104";

	private readonly SharePointHttpClient httpClient;

	private readonly Uri sharePointServerUri;

	private HttpContext httpContext;

	public SharePointDocVizDataSource(Uri sharePointUrl)
	{
		sharePointServerUri = sharePointUrl;
		httpClient = new SharePointHttpClient(HttpContext.Current, sharePointUrl);
		httpContext = HttpContext.Current;
	}

	public List<string> GetSupportedTypes()
	{
		return null;
	}

	public async Task<Preview> GetDocVizPreview(DocVizParameters docvizData)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string clientType = "DelveEmbed";
			Preview preview;
			using (HttpRequestMessage outgoingRequestMessage = new HttpRequestMessage(requestUri: ConstructDocVizRequestUrl(docvizData, clientType), method: HttpMethod.Get))
			{
				preview = await GetImage(outgoingRequestMessage).ConfigureAwait(continueOnCapturedContext: false);
			}
			return preview;
		}
		catch (Exception ex)
		{
			if (ex is DelveEmbedException)
			{
				throw;
			}
			ULS.SendTraceTag(8708130u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.High, "Exception occured when trying to get Document preview : {0}, with DocViz parameters GuidSite: {1}, GuidWeb :{2}, GuidFile: {3}, DocId :{4}, MetadataToken :{5}", ex, docvizData.GuidSite, docvizData.GuidWeb, docvizData.GuidFile, docvizData.DocId, docvizData.MetadataToken);
			return new Preview();
		}
	}

	internal Uri ConstructDocVizRequestUrl(DocVizParameters queryParameters, string clientType)
	{
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}_layouts/15/getpreview.ashx?guidSite={1}&guidWeb={2}&guidFile={3}&docId={4}&metadataToken={5}&clienttype={6}", sharePointServerUri, queryParameters.GuidSite, queryParameters.GuidWeb, queryParameters.GuidFile, queryParameters.DocId, queryParameters.MetadataToken, clientType));
	}

	private static void WriteLogsOnFailures(HttpResponseMessage outgoingResponseMessage, long elapsedMilliseconds)
	{
		HttpStatusCode statusCode = outgoingResponseMessage.StatusCode;
		ULS.SendTraceTag(output: (statusCode != HttpStatusCode.NotFound && statusCode != HttpStatusCode.NotModified) ? string.Format(CultureInfo.InvariantCulture, "Image download failed: {0}; and request took {1}ms", new object[2] { outgoingResponseMessage.ReasonPhrase, elapsedMilliseconds }) : string.Format(CultureInfo.InvariantCulture, "Status code from DocViz is {0}; and request took {1}ms", new object[2] { statusCode, elapsedMilliseconds }), tagID: 8409751u, categoryID: ULSCat.msoulscat_SEARCH_Events, level: ULSTraceLevel.Medium);
	}

	private async Task<Preview> GetImage(HttpRequestMessage outgoingRequestMessage)
	{
		Stopwatch watch = Stopwatch.StartNew();
		ULS.SendTraceTag(8409752u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Requesting preview from docviz: {0}", outgoingRequestMessage.RequestUri);
		outgoingRequestMessage.Headers.Add("Accept", "image/*");
		string[] ifNoneMatchHeaders = httpContext.Request.Headers.GetValues("If-None-Match");
		if (ifNoneMatchHeaders != null)
		{
			string[] array = ifNoneMatchHeaders;
			foreach (string tag in array)
			{
				outgoingRequestMessage.Headers.IfNoneMatch.Add(new EntityTagHeaderValue(tag));
			}
		}
		Guid originalCorrelationId = ULS.CorrelationGet();
		try
		{
			using HttpResponseMessage outgoingResponseMessage = await httpClient.SendAsync(outgoingRequestMessage, followRedirects: false).ConfigureAwait(continueOnCapturedContext: false);
			if (outgoingResponseMessage.IsSuccessStatusCode)
			{
				using Stream stream = await outgoingResponseMessage.Content.ReadAsStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
				byte[] array2 = new byte[stream.Length];
				if (stream.Read(array2, 0, array2.Length) > 0)
				{
					Preview preview = new Preview();
					preview.Url = null;
					preview.ContentType = outgoingResponseMessage.Content.Headers.ContentType.MediaType;
					preview.ImageInBase64 = Convert.ToBase64String(array2);
					Preview result = preview;
					if (originalCorrelationId != ULS.CorrelationGet())
					{
						ULS.CorrelationStart(originalCorrelationId);
					}
					watch.Stop();
					ULS.SendTraceTag(8409753u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Downloaded preview length {0}b; type: {1}; request took: {2}ms", stream.Length, outgoingResponseMessage.Content.Headers.ContentType.MediaType, watch.ElapsedMilliseconds);
					return result;
				}
			}
			watch.Stop();
			WriteLogsOnFailures(outgoingResponseMessage, watch.ElapsedMilliseconds);
			return new Preview();
		}
		catch (Exception ex)
		{
			if (originalCorrelationId != ULS.CorrelationGet())
			{
				ULS.CorrelationStart(originalCorrelationId);
			}
			ULS.SendTraceTag(8409754u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Unexpected, "Exception while requesting and downloading a preview: {0}", ex);
			return null;
		}
		finally
		{
			if (originalCorrelationId != ULS.CorrelationGet())
			{
				ULS.CorrelationStart(originalCorrelationId);
			}
		}
	}
}
