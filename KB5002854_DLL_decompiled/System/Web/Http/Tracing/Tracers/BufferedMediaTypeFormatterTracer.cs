using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class BufferedMediaTypeFormatterTracer : BufferedMediaTypeFormatter, IFormatterTracer, IDecorator<BufferedMediaTypeFormatter>
{
	private const string OnReadFromStreamMethodName = "ReadFromStream";

	private const string OnWriteToStreamMethodName = "WriteToStream";

	private readonly BufferedMediaTypeFormatter _inner;

	private MediaTypeFormatterTracer _innerTracer;

	HttpRequestMessage IFormatterTracer.Request => _innerTracer.Request;

	public BufferedMediaTypeFormatter Inner => _inner;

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

	public BufferedMediaTypeFormatterTracer(BufferedMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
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

	public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
	{
		((MediaTypeFormatter)_innerTracer).SetDefaultContentHeaders(type, headers, mediaType);
	}

	public override object ReadFromStream(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		return ReadFromStreamCore(type, readStream, content, formatterLogger);
	}

	public override object ReadFromStream(Type type, Stream stream, HttpContent content, IFormatterLogger formatterLogger, CancellationToken cancellationToken)
	{
		return ReadFromStreamCore(type, stream, content, formatterLogger, cancellationToken);
	}

	private object ReadFromStreamCore(Type type, Stream stream, HttpContent content, IFormatterLogger formatterLogger, CancellationToken? cancellationToken = null)
	{
		BufferedMediaTypeFormatter innerFormatter = default(BufferedMediaTypeFormatter);
		ref BufferedMediaTypeFormatter reference = ref innerFormatter;
		MediaTypeFormatter innerFormatter2 = InnerFormatter;
		reference = (BufferedMediaTypeFormatter)(object)((innerFormatter2 is BufferedMediaTypeFormatter) ? innerFormatter2 : null);
		MediaTypeHeaderValue contentType = ((content == null) ? null : content.Headers)?.ContentType;
		object value = null;
		_innerTracer.TraceWriter.TraceBeginEnd(_innerTracer.Request, TraceCategories.FormattingCategory, TraceLevel.Info, ((object)_innerTracer.InnerFormatter).GetType().Name, "ReadFromStream", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceReadFromStreamMessage, type.Name, (contentType == null) ? SRResources.TraceNoneObjectMessage : contentType.ToString());
		}, delegate
		{
			if (cancellationToken.HasValue)
			{
				value = innerFormatter.ReadFromStream(type, stream, content, formatterLogger, cancellationToken.Value);
			}
			else
			{
				value = innerFormatter.ReadFromStream(type, stream, content, formatterLogger);
			}
		}, delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceReadFromStreamValueMessage, FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture));
		}, null);
		return value;
	}

	public override void WriteToStream(Type type, object value, Stream writeStream, HttpContent content)
	{
		WriteToStreamCore(type, value, writeStream, content);
	}

	public override void WriteToStream(Type type, object value, Stream writeStream, HttpContent content, CancellationToken cancellationToken)
	{
		WriteToStreamCore(type, value, writeStream, content, cancellationToken);
	}

	private void WriteToStreamCore(Type type, object value, Stream writeStream, HttpContent content, CancellationToken? cancellationToken = null)
	{
		BufferedMediaTypeFormatter innerFormatter = default(BufferedMediaTypeFormatter);
		ref BufferedMediaTypeFormatter reference = ref innerFormatter;
		MediaTypeFormatter innerFormatter2 = InnerFormatter;
		reference = (BufferedMediaTypeFormatter)(object)((innerFormatter2 is BufferedMediaTypeFormatter) ? innerFormatter2 : null);
		MediaTypeHeaderValue contentType = ((content == null) ? null : content.Headers)?.ContentType;
		_innerTracer.TraceWriter.TraceBeginEnd(_innerTracer.Request, TraceCategories.FormattingCategory, TraceLevel.Info, ((object)_innerTracer.InnerFormatter).GetType().Name, "WriteToStream", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceWriteToStreamMessage, FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture), type.Name, (contentType == null) ? SRResources.TraceNoneObjectMessage : contentType.ToString());
		}, delegate
		{
			if (cancellationToken.HasValue)
			{
				innerFormatter.WriteToStream(type, value, writeStream, content, cancellationToken.Value);
			}
			else
			{
				innerFormatter.WriteToStream(type, value, writeStream, content);
			}
		}, null, null);
	}
}
