using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.Services;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpParameterBindingTracer : HttpParameterBinding, IValueProviderParameterBinding, IDecorator<HttpParameterBinding>
{
	private const string ExecuteBindingAsyncMethodName = "ExecuteBindingAsync";

	public HttpParameterBinding Inner => InnerBinding;

	protected HttpParameterBinding InnerBinding { get; private set; }

	protected ITraceWriter TraceWriter { get; private set; }

	public override string ErrorMessage => InnerBinding.ErrorMessage;

	public override bool WillReadBody => InnerBinding.WillReadBody;

	public IEnumerable<ValueProviderFactory> ValueProviderFactories
	{
		get
		{
			if (!(InnerBinding is IValueProviderParameterBinding valueProviderParameterBinding))
			{
				return Enumerable.Empty<ValueProviderFactory>();
			}
			return valueProviderParameterBinding.ValueProviderFactories;
		}
	}

	public HttpParameterBindingTracer(HttpParameterBinding innerBinding, ITraceWriter traceWriter)
		: base(innerBinding.Descriptor)
	{
		InnerBinding = innerBinding;
		TraceWriter = traceWriter;
	}

	public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		return TraceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.ModelBindingCategory, TraceLevel.Info, InnerBinding.GetType().Name, "ExecuteBindingAsync", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceBeginParameterBind, InnerBinding.Descriptor.ParameterName);
		}, () => InnerBinding.ExecuteBindingAsync(metadataProvider, actionContext, cancellationToken), delegate(TraceRecord tr)
		{
			string parameterName = InnerBinding.Descriptor.ParameterName;
			if (!actionContext.ModelState.IsValid && actionContext.ModelState.ContainsKey(parameterName))
			{
				tr.Message = Error.Format(SRResources.TraceModelStateInvalidMessage, FormattingUtilities.ModelStateToString(actionContext.ModelState));
			}
			else
			{
				tr.Message = (actionContext.ActionArguments.ContainsKey(parameterName) ? Error.Format(SRResources.TraceEndParameterBind, parameterName, FormattingUtilities.ValueToString(actionContext.ActionArguments[parameterName], CultureInfo.CurrentCulture)) : Error.Format(SRResources.TraceEndParameterBindNoBind, parameterName));
			}
		}, null);
	}
}
