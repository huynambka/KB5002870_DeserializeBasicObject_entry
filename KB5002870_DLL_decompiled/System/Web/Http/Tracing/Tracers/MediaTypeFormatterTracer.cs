using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class MediaTypeFormatterTracer : MediaTypeFormatter, IFormatterTracer, IDecorator<MediaTypeFormatter>
{
	private const string ReadFromStreamAsyncMethodName = "ReadFromStreamAsync";

	private const string WriteToStreamAsyncMethodName = "WriteToStreamAsync";

	private const string GetPerRequestFormatterInstanceMethodName = "GetPerRequestFormatterInstance";

	private readonly MediaTypeFormatter _inner;

	public MediaTypeFormatter Inner => _inner;

	public MediaTypeFormatter InnerFormatter { get; private set; }

	public ITraceWriter TraceWriter { get; set; }

	public HttpRequestMessage Request { get; set; }

	public override IRequiredMemberSelector RequiredMemberSelector
	{
		get
		{
			return InnerFormatter.RequiredMemberSelector;
		}
		set
		{
			InnerFormatter.RequiredMemberSelector = value;
		}
	}

	public MediaTypeFormatterTracer(MediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
		: base(innerFormatter)
	{
		InnerFormatter = innerFormatter;
		TraceWriter = traceWriter;
		Request = request;
		_inner = innerFormatter;
	}

	public static MediaTypeFormatter ActualMediaTypeFormatter(MediaTypeFormatter formatter)
	{
		if (formatter is IFormatterTracer formatterTracer)
		{
			return formatterTracer.InnerFormatter;
		}
		return formatter;
	}

	public static MediaTypeFormatter CreateTracer(MediaTypeFormatter formatter, ITraceWriter traceWriter, HttpRequestMessage request)
	{
		if (formatter is IFormatterTracer formatterTracer)
		{
			if (formatterTracer.Request == request)
			{
				return formatter;
			}
			formatter = formatterTracer.InnerFormatter;
		}
		MediaTypeFormatter val = null;
		XmlMediaTypeFormatter val2 = (XmlMediaTypeFormatter)(object)((formatter is XmlMediaTypeFormatter) ? formatter : null);
		JsonMediaTypeFormatter val3 = (JsonMediaTypeFormatter)(object)((formatter is JsonMediaTypeFormatter) ? formatter : null);
		FormUrlEncodedMediaTypeFormatter val4 = (FormUrlEncodedMediaTypeFormatter)(object)((formatter is FormUrlEncodedMediaTypeFormatter) ? formatter : null);
		BufferedMediaTypeFormatter val5 = (BufferedMediaTypeFormatter)(object)((formatter is BufferedMediaTypeFormatter) ? formatter : null);
		if (val2 != null)
		{
			return (MediaTypeFormatter)(object)new XmlMediaTypeFormatterTracer(val2, traceWriter, request);
		}
		if (val3 != null)
		{
			return (MediaTypeFormatter)(object)new JsonMediaTypeFormatterTracer(val3, traceWriter, request);
		}
		if (val4 != null)
		{
			return (MediaTypeFormatter)(object)new FormUrlEncodedMediaTypeFormatterTracer(val4, traceWriter, request);
		}
		if (val5 != null)
		{
			return (MediaTypeFormatter)(object)new BufferedMediaTypeFormatterTracer(val5, traceWriter, request);
		}
		return (MediaTypeFormatter)(object)new MediaTypeFormatterTracer(formatter, traceWriter, request);
	}

	public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
	{
		MediaTypeFormatter formatter = null;
		TraceWriter.TraceBeginEnd(request, TraceCategories.FormattingCategory, TraceLevel.Info, ((object)InnerFormatter).GetType().Name, "GetPerRequestFormatterInstance", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceGetPerRequestFormatterMessage, ((object)InnerFormatter).GetType().Name, type.Name, mediaType);
		}, delegate
		{
			formatter = InnerFormatter.GetPerRequestFormatterInstance(type, request, mediaType);
		}, delegate(TraceRecord tr)
		{
			if (formatter == null)
			{
				tr.Message = SRResources.TraceGetPerRequestNullFormatterEndMessage;
			}
			else
			{
				string format = (object.ReferenceEquals(ActualMediaTypeFormatter(formatter), InnerFormatter) ? SRResources.TraceGetPerRequestFormatterEndMessage : SRResources.TraceGetPerRequestFormatterEndMessageNew);
				tr.Message = Error.Format(format, ((object)formatter).GetType().Name);
			}
		}, null);
		if (formatter != null && !(formatter is IFormatterTracer))
		{
			formatter = CreateTracer(formatter, TraceWriter, request);
		}
		return formatter;
	}

	public override bool CanReadType(Type type)
	{
		return InnerFormatter.CanReadType(type);
	}

	public override bool CanWriteType(Type type)
	{
		return InnerFormatter.CanWriteType(type);
	}

	public override bool Equals(object obj)
	{
		return ((object)InnerFormatter).Equals(obj);
	}

	public override int GetHashCode()
	{
		return ((object)InnerFormatter).GetHashCode();
	}

	public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
	{
		InnerFormatter.SetDefaultContentHeaders(type, headers, mediaType);
	}

	public override string ToString()
	{
		return ((object)InnerFormatter).ToString();
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		return ReadFromStreamAsyncCore(type, readStream, content, formatterLogger, null);
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger, CancellationToken cancellationToken)
	{
		return ReadFromStreamAsyncCore(type, readStream, content, formatterLogger, cancellationToken);
	}

	private Task<object> ReadFromStreamAsyncCore(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger, CancellationToken? cancellationToken)
	{
		MediaTypeHeaderValue contentType = ((content == null) ? null : content.Headers)?.ContentType;
		IFormatterLogger formatterLoggerTraceWrapper = (IFormatterLogger)(object)((formatterLogger == null) ? null : new FormatterLoggerTraceWrapper(formatterLogger, TraceWriter, Request, ((object)InnerFormatter).GetType().Name, "ReadFromStreamAsync"));
		return TraceWriter.TraceBeginEndAsync(Request, TraceCategories.FormattingCategory, TraceLevel.Info, ((object)InnerFormatter).GetType().Name, "ReadFromStreamAsync", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceReadFromStreamMessage, type.Name, (contentType == null) ? SRResources.TraceNoneObjectMessage : contentType.ToString());
		}, () => cancellationToken.HasValue ? InnerFormatter.ReadFromStreamAsync(type, readStream, content, formatterLoggerTraceWrapper, cancellationToken.Value) : InnerFormatter.ReadFromStreamAsync(type, readStream, content, formatterLoggerTraceWrapper), delegate(TraceRecord tr, object value)
		{
			tr.Message = Error.Format(SRResources.TraceReadFromStreamValueMessage, FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture));
		}, null);
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
	{
		return WriteToStreamAsyncCore(type, value, writeStream, content, transportContext);
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext, CancellationToken cancellationToken)
	{
		return WriteToStreamAsyncCore(type, value, writeStream, content, transportContext, cancellationToken);
	}

	private Task WriteToStreamAsyncCore(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext, CancellationToken? cancellationToken = null)
	{
		MediaTypeHeaderValue contentType = ((content == null) ? null : content.Headers)?.ContentType;
		return TraceWriter.TraceBeginEndAsync(Request, TraceCategories.FormattingCategory, TraceLevel.Info, ((object)InnerFormatter).GetType().Name, "WriteToStreamAsync", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceWriteToStreamMessage, FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture), type.Name, (contentType == null) ? SRResources.TraceNoneObjectMessage : contentType.ToString());
		}, () => cancellationToken.HasValue ? InnerFormatter.WriteToStreamAsync(type, value, writeStream, content, transportContext, cancellationToken.Value) : InnerFormatter.WriteToStreamAsync(type, value, writeStream, content, transportContext), null, null);
	}
}
