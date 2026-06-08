using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class FormUrlEncodedMediaTypeFormatterTracer : FormUrlEncodedMediaTypeFormatter, IFormatterTracer, IDecorator<FormUrlEncodedMediaTypeFormatter>
{
	private readonly FormUrlEncodedMediaTypeFormatter _inner;

	private MediaTypeFormatterTracer _innerTracer;

	HttpRequestMessage IFormatterTracer.Request => _innerTracer.Request;

	public FormUrlEncodedMediaTypeFormatter Inner => _inner;

	public MediaTypeFormatter InnerFormatter => _innerTracer.InnerFormatter;

	public override IRequiredMemberSelector RequiredMemberSelector
	{
		get
		{
			return ((MediaTypeFormatter)_innerTracer).RequiredMemberSelector;
		}
		set
		{
			((MediaTypeFormatter)_innerTracer).RequiredMemberSelector = value;
		}
	}

	public FormUrlEncodedMediaTypeFormatterTracer(FormUrlEncodedMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
		: base(innerFormatter)
	{
		_inner = innerFormatter;
		_innerTracer = new MediaTypeFormatterTracer((MediaTypeFormatter)(object)innerFormatter, traceWriter, request);
	}

	public override bool CanReadType(Type type)
	{
		return ((MediaTypeFormatter)_innerTracer).CanReadType(type);
	}

	public override bool CanWriteType(Type type)
	{
		return ((MediaTypeFormatter)_innerTracer).CanWriteType(type);
	}

	public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
	{
		return ((MediaTypeFormatter)_innerTracer).GetPerRequestFormatterInstance(type, request, mediaType);
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger, CancellationToken cancellationToken)
	{
		return ((MediaTypeFormatter)_innerTracer).ReadFromStreamAsync(type, readStream, content, formatterLogger, cancellationToken);
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		return ((MediaTypeFormatter)_innerTracer).ReadFromStreamAsync(type, readStream, content, formatterLogger);
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext, CancellationToken cancellationToken)
	{
		return ((MediaTypeFormatter)_innerTracer).WriteToStreamAsync(type, value, writeStream, content, transportContext, cancellationToken);
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
	{
		return ((MediaTypeFormatter)_innerTracer).WriteToStreamAsync(type, value, writeStream, content, transportContext);
	}

	public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
	{
		((MediaTypeFormatter)_innerTracer).SetDefaultContentHeaders(type, headers, mediaType);
	}
}
