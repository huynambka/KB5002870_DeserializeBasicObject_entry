using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class FormatterParameterBindingTracer : FormatterParameterBinding, IDecorator<FormatterParameterBinding>
{
	private const string ExecuteBindingAsyncMethodName = "ExecuteBindingAsync";

	private readonly FormatterParameterBinding _innerBinding;

	private readonly ITraceWriter _traceWriter;

	public FormatterParameterBinding Inner => _innerBinding;

	public override string ErrorMessage => _innerBinding.ErrorMessage;

	public override bool WillReadBody => _innerBinding.WillReadBody;

	public FormatterParameterBindingTracer(FormatterParameterBinding innerBinding, ITraceWriter traceWriter)
		: base(innerBinding.Descriptor, innerBinding.Formatters, innerBinding.BodyModelValidator)
	{
		_innerBinding = innerBinding;
		_traceWriter = traceWriter;
	}

	public override Task<object> ReadContentAsync(HttpRequestMessage request, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
	{
		return _innerBinding.ReadContentAsync(request, type, CreateFormatterTracers(request, formatters), formatterLogger);
	}

	public override Task<object> ReadContentAsync(HttpRequestMessage request, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger, CancellationToken cancellationToken)
	{
		return _innerBinding.ReadContentAsync(request, type, formatters, formatterLogger, cancellationToken);
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		return _traceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.ModelBindingCategory, TraceLevel.Info, _innerBinding.GetType().Name, "ExecuteBindingAsync", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceBeginParameterBind, _innerBinding.Descriptor.ParameterName);
		}, () => _innerBinding.ExecuteBindingAsync(metadataProvider, actionContext, cancellationToken), delegate(TraceRecord tr)
		{
			string parameterName = _innerBinding.Descriptor.ParameterName;
			tr.Message = (actionContext.ActionArguments.ContainsKey(parameterName) ? Error.Format(SRResources.TraceEndParameterBind, parameterName, FormattingUtilities.ValueToString(actionContext.ActionArguments[parameterName], CultureInfo.CurrentCulture)) : Error.Format(SRResources.TraceEndParameterBindNoBind, parameterName));
		}, null);
	}

	private IEnumerable<MediaTypeFormatter> CreateFormatterTracers(HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
	{
		List<MediaTypeFormatter> list = new List<MediaTypeFormatter>();
		foreach (MediaTypeFormatter formatter in formatters)
		{
			list.Add(MediaTypeFormatterTracer.CreateTracer(formatter, _traceWriter, request));
		}
		return list;
	}
}
