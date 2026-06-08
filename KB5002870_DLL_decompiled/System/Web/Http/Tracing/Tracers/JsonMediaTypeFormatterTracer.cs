using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Services;
using Newtonsoft.Json;

namespace System.Web.Http.Tracing.Tracers;

internal class JsonMediaTypeFormatterTracer : JsonMediaTypeFormatter, IFormatterTracer, IDecorator<JsonMediaTypeFormatter>
{
	private readonly JsonMediaTypeFormatter _inner;

	private MediaTypeFormatterTracer _innerTracer;

	HttpRequestMessage IFormatterTracer.Request => _innerTracer.Request;

	public JsonMediaTypeFormatter Inner => _inner;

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

	public JsonMediaTypeFormatterTracer(JsonMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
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

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		return ((MediaTypeFormatter)_innerTracer).ReadFromStreamAsync(type, readStream, content, formatterLogger);
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger, CancellationToken cancellationToken)
	{
		return ((MediaTypeFormatter)_innerTracer).ReadFromStreamAsync(type, readStream, content, formatterLogger, cancellationToken);
	}

	public override object ReadFromStream(Type type, Stream readStream, Encoding effectiveEncoding, IFormatterLogger formatterLogger)
	{
		return ((BaseJsonMediaTypeFormatter)_inner).ReadFromStream(type, readStream, effectiveEncoding, formatterLogger);
	}

	public override JsonReader CreateJsonReader(Type type, Stream readStream, Encoding effectiveEncoding)
	{
		return ((BaseJsonMediaTypeFormatter)_inner).CreateJsonReader(type, readStream, effectiveEncoding);
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
	{
		return ((MediaTypeFormatter)_innerTracer).WriteToStreamAsync(type, value, writeStream, content, transportContext);
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext, CancellationToken cancellationToken)
	{
		return ((MediaTypeFormatter)_innerTracer).WriteToStreamAsync(type, value, writeStream, content, transportContext, cancellationToken);
	}

	public override void WriteToStream(Type type, object value, Stream writeStream, Encoding effectiveEncoding)
	{
		((BaseJsonMediaTypeFormatter)_inner).WriteToStream(type, value, writeStream, effectiveEncoding);
	}

	public override JsonWriter CreateJsonWriter(Type type, Stream writeStream, Encoding effectiveEncoding)
	{
		return ((BaseJsonMediaTypeFormatter)_inner).CreateJsonWriter(type, writeStream, effectiveEncoding);
	}

	public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
	{
		((MediaTypeFormatter)_innerTracer).SetDefaultContentHeaders(type, headers, mediaType);
	}

	public override JsonSerializer CreateJsonSerializer()
	{
		return ((BaseJsonMediaTypeFormatter)_inner).CreateJsonSerializer();
	}

	public override DataContractJsonSerializer CreateDataContractSerializer(Type type)
	{
		return _inner.CreateDataContractSerializer(type);
	}
}
