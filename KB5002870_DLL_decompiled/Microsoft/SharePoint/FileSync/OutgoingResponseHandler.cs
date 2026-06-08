using System.Collections.Specialized;
using System.IO;
using System.ServiceModel.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class OutgoingResponseHandler
{
	internal static Stream HandleOutgoingResponse(SyncResponseContext responseContext)
	{
		if (responseContext == null)
		{
			ULS.SendTraceTag(4485522u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "OutgoingResponseHandler.HandleOutgoingResponse: response context is null.");
			throw new ClientSyncInternalServerErrorException("OutgoingResponseHandler: response context is null.");
		}
		OutgoingWebResponseContext outgoingResponse = WebOperationContext.Current.OutgoingResponse;
		outgoingResponse.StatusCode = responseContext.StatusCode;
		NameValueCollection headers = responseContext.Headers;
		if (headers != null && headers.Count > 0)
		{
			outgoingResponse.Headers.Add(headers);
		}
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Site.ReadOnly && !SPContext.Current.Web.Site.ReadOnlyMode)
		{
			outgoingResponse.Headers.Add("X-TransientReadOnly", "True");
		}
		Stream contentStream = responseContext.ContentStream;
		if (contentStream != null)
		{
			outgoingResponse.ContentType = responseContext.ContentType;
			outgoingResponse.ContentLength = contentStream.Length;
		}
		return contentStream;
	}
}
