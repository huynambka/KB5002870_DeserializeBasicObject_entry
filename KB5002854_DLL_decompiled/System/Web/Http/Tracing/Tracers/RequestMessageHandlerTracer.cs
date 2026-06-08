using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers;

internal class RequestMessageHandlerTracer : DelegatingHandler
{
	private readonly ITraceWriter _traceWriter;

	public RequestMessageHandlerTracer(ITraceWriter traceWriter)
	{
		_traceWriter = traceWriter;
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return _traceWriter.TraceBeginEndAsync(request, TraceCategories.RequestCategory, TraceLevel.Info, string.Empty, string.Empty, delegate(TraceRecord tr)
		{
			tr.Message = ((request.RequestUri == null) ? SRResources.TraceNoneObjectMessage : request.RequestUri.ToString());
		}, () => base.SendAsync(request, cancellationToken), delegate(TraceRecord tr, HttpResponseMessage response)
		{
			MediaTypeHeaderValue mediaTypeHeaderValue = ((response == null) ? null : ((response.Content == null) ? null : response.Content.Headers.ContentType));
			long? num = ((response == null) ? ((long?)null) : ((response.Content == null) ? ((long?)null) : response.Content.Headers.ContentLength));
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
			tr.Message = Error.Format(SRResources.TraceRequestCompleteMessage, (mediaTypeHeaderValue == null) ? SRResources.TraceNoneObjectMessage : mediaTypeHeaderValue.ToString(), num.HasValue ? num.Value.ToString(CultureInfo.CurrentCulture) : SRResources.TraceUnknownMessage);
		}, null);
	}
}
