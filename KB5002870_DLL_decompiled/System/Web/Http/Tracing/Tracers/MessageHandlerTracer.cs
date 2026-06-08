using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class MessageHandlerTracer : DelegatingHandler, IDecorator<DelegatingHandler>
{
	private const string SendAsyncMethodName = "SendAsync";

	private readonly DelegatingHandler _innerHandler;

	private readonly ITraceWriter _traceWriter;

	public DelegatingHandler Inner => _innerHandler;

	public MessageHandlerTracer(DelegatingHandler innerHandler, ITraceWriter traceWriter)
	{
		_innerHandler = innerHandler;
		_traceWriter = traceWriter;
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return _traceWriter.TraceBeginEndAsync(request, TraceCategories.MessageHandlersCategory, TraceLevel.Info, _innerHandler.GetType().Name, "SendAsync", null, () => base.SendAsync(request, cancellationToken), delegate(TraceRecord tr, HttpResponseMessage response)
		{
			if (response != null)
			{
				tr.Status = response.StatusCode;
			}
		}, null);
	}
}
