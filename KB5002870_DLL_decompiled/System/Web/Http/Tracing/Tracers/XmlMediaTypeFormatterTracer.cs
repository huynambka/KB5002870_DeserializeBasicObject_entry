using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Services;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Http.Tracing.Tracers;

internal class XmlMediaTypeFormatterTracer : XmlMediaTypeFormatter, IFormatterTracer, IDecorator<XmlMediaTypeFormatter>
{
	private readonly XmlMediaTypeFormatter _inner;

	private readonly MediaTypeFormatterTracer _innerTracer;

	HttpRequestMessage IFormatterTracer.Request => _innerTracer.Request;

	public XmlMediaTypeFormatter Inner => _inner;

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

	public XmlMediaTypeFormatterTracer(XmlMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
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

	public override XmlSerializer CreateXmlSerializer(Type type)
	{
		return _inner.CreateXmlSerializer(type);
	}

	public override DataContractSerializer CreateDataContractSerializer(Type type)
	{
		return _inner.CreateDataContractSerializer(type);
	}

	protected override XmlReader CreateXmlReader(Stream readStream, HttpContent content)
	{
		return _inner.InvokeCreateXmlReader(readStream, content);
	}

	protected override XmlWriter CreateXmlWriter(Stream writeStream, HttpContent content)
	{
		return _inner.InvokeCreateXmlWriter(writeStream, content);
	}

	protected override object GetDeserializer(Type type, HttpContent content)
	{
		return _inner.InvokeGetDeserializer(type, content);
	}

	protected override object GetSerializer(Type type, object value, HttpContent content)
	{
		return _inner.InvokeGetSerializer(type, value, content);
	}
}
