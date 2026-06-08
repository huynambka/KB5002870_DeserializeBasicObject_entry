using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x02001A02 RID: 6658
	internal class WACPreviewService : IRemotePreviewService
	{
		// Token: 0x06010C3E RID: 68670 RVA: 0x0067C8A8 File Offset: 0x0067AAA8
		public SPChunkedStream GetPreview(HttpContext httpContext, SPFile spFile, out string mimeType, params string[] args)
		{
			ULS.SendTraceTag(4544020U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WACPreviewService::Querying WAC for preview of a file: {0}", new object[] { "<PII spFile.Url>" });
			int num;
			SPChunkedStream spchunkedStream;
			using (Stream wacresponseStream = this.GetWACResponseStream(httpContext, spFile, out num, out mimeType, args))
			{
				if (wacresponseStream == null)
				{
					ULS.SendTraceTag(4544025U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService::Null response stream from WAC");
					spchunkedStream = null;
				}
				else
				{
					ULS.SendTraceTag(4571218U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WACPreviewService::Reading WAC response stream: {0} bytes", new object[] { num });
					if (num > 524288)
					{
						ULS.SendTraceTag(4544026U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService::Ignoring WAC response because of the too big length:{0}", new object[] { num });
						spchunkedStream = null;
					}
					else
					{
						SPChunkedStream spchunkedStream2 = new SPChunkedStream(num);
						wacresponseStream.CopyTo(spchunkedStream2);
						spchunkedStream = spchunkedStream2;
					}
				}
			}
			return spchunkedStream;
		}

		// Token: 0x06010C3F RID: 68671 RVA: 0x0067C998 File Offset: 0x0067AB98
		protected virtual Stream GetWACResponseStream(HttpContext httpContext, SPFile spFile, out int contentLength, out string mimeType, params string[] args)
		{
			return WACPreviewService.DoGetWacResponseStream(httpContext, spFile, SPWOPIAction.ImagePreview, string.Empty, out contentLength, out mimeType);
		}

		// Token: 0x06010C40 RID: 68672 RVA: 0x0067C9AC File Offset: 0x0067ABAC
		internal static Stream DoGetWacResponseStream(HttpContext httpContext, SPFile spFile, SPWOPIAction wopiAction, string extraUrlQueryString, out int contentLength, out string mimeType)
		{
			SPContext context = SPContext.GetContext(httpContext);
			SPWOPIAction spwopiaction = wopiAction;
			SPWeb web = spFile.Web;
			object obj = spFile;
			string text;
			string text2;
			string text3;
			long num;
			string text4;
			string text5;
			SPWOPIHost.GetWOPITargetInternal(context.HttpRequestContext, web, ref obj, ref spwopiaction, context.RegionalSettings, string.Empty, out text, out text2, out text3, out num, out text4, out text5);
			string text6 = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}&{3}={4}" + extraUrlQueryString, new object[]
			{
				text,
				"access_token",
				SPHttpUtility.UrlKeyValueEncode(text3),
				"access_token_ttl",
				num
			});
			Uri uri;
			try
			{
				uri = new Uri(text6);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4544021U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService::Creating WAC url failed, url:{0}", new object[] { "<PII endpoint>" });
				throw new RemotePreviewServiceException(ex);
			}
			ULS.SendTraceTag(5309269U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "WACPreviewService::Creating a request to WAC at:{0}", new object[] { "<PII endpointUrl.AbsoluteUri>" });
			return WACPreviewService.ReadWACResponseStream(uri, context, out contentLength, out mimeType);
		}

		// Token: 0x06010C41 RID: 68673 RVA: 0x0067CAC8 File Offset: 0x0067ACC8
		internal static Stream ReadWACResponseStream(Uri endpointUrl, SPContext spContext, out int contentLength, out string mimeType)
		{
			WebRequest webRequest = SPWebRequest.SafeCreate(endpointUrl, spContext);
			webRequest.Headers["X-CorrelationId"] = ULS.CorrelationGet().ToString();
			webRequest.Timeout = 10000;
			ULS.SendTraceTag(4544023U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "WACPreviewService::Sending request to the WAC endpoint at {0}", new object[] { "<PII request.RequestUri>" });
			Stream responseStream;
			try
			{
				WebResponse response = webRequest.GetResponse();
				contentLength = (int)response.ContentLength;
				mimeType = response.ContentType;
				HttpWebResponse httpWebResponse = response as HttpWebResponse;
				WACPreviewService.CheckWACResponseStatus(httpWebResponse);
				responseStream = response.GetResponseStream();
			}
			catch (WebException ex)
			{
				ULS.SendTraceTag(6034114U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "WACPreviewService:: WACs message: {0}.\nWebException querying WAC: {1}.", new object[]
				{
					(ex.Response != null && ex.Response.Headers != null) ? ex.Response.Headers["X-XLSMsgId"] : "<null>",
					ex.GetType()
				});
				throw new RemotePreviewServiceException(ex);
			}
			return responseStream;
		}

		// Token: 0x06010C42 RID: 68674 RVA: 0x0067CBE0 File Offset: 0x0067ADE0
		internal static void CheckWACResponseStatus(HttpWebResponse httpWebResponse)
		{
			if (httpWebResponse != null)
			{
				HttpStatusCode statusCode = httpWebResponse.StatusCode;
				ULS.SendTraceTag(7697305U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "WACPreviewService::WAC returned {0}.", new object[] { statusCode });
				if (statusCode.Equals(HttpStatusCode.Accepted))
				{
					throw new RemotePreviewServiceBadGatewayException(new Exception("WAC returned 202"));
				}
			}
		}

		// Token: 0x0400ABE7 RID: 44007
		private const string ULSPrefix = "WACPreviewService::";

		// Token: 0x0400ABE8 RID: 44008
		internal const string CorrelationIdHeaderName = "X-CorrelationId";

		// Token: 0x0400ABE9 RID: 44009
		private const int MaxWACResponseLength = 524288;

		// Token: 0x0400ABEA RID: 44010
		protected const int WACResponseTimeout = 10000;
	}
}
