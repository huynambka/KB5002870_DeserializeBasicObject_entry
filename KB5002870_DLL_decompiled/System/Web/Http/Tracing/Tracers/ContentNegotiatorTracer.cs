using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class ContentNegotiatorTracer : IContentNegotiator, IDecorator<IContentNegotiator>
{
	private const string NegotiateMethodName = "Negotiate";

	private readonly IContentNegotiator _innerNegotiator;

	private readonly ITraceWriter _traceWriter;

	public IContentNegotiator Inner => _innerNegotiator;

	public ContentNegotiatorTracer(IContentNegotiator innerNegotiator, ITraceWriter traceWriter)
	{
		_innerNegotiator = innerNegotiator;
		_traceWriter = traceWriter;
	}

	public ContentNegotiationResult Negotiate(Type type, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
	{
		ContentNegotiationResult result = null;
		_traceWriter.TraceBeginEnd(request, TraceCategories.FormattingCategory, TraceLevel.Info, ((object)_innerNegotiator).GetType().Name, "Negotiate", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceNegotiateFormatter, type.Name, FormattingUtilities.FormattersToString(formatters));
		}, delegate
		{
			result = _innerNegotiator.Negotiate(type, request, formatters);
		}, delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceSelectedFormatter, (result == null) ? SRResources.TraceNoneObjectMessage : ((object)MediaTypeFormatterTracer.ActualMediaTypeFormatter(result.Formatter)).GetType().Name, (result == null || result.MediaType == null) ? SRResources.TraceNoneObjectMessage : result.MediaType.ToString());
		}, null);
		if (result != null)
		{
			result.Formatter = MediaTypeFormatterTracer.CreateTracer(result.Formatter, _traceWriter, request);
		}
		return result;
	}
}
