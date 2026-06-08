using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpActionBindingTracer : HttpActionBinding, IDecorator<HttpActionBinding>
{
	private const string ExecuteBindingAsyncMethodName = "ExecuteBindingAsync";

	private readonly HttpActionBinding _innerBinding;

	private readonly ITraceWriter _traceWriter;

	public HttpActionBinding Inner => _innerBinding;

	public HttpActionBindingTracer(HttpActionBinding innerBinding, ITraceWriter traceWriter)
	{
		_innerBinding = innerBinding;
		_traceWriter = traceWriter;
		if (_innerBinding.ParameterBindings != null)
		{
			base.ParameterBindings = _innerBinding.ParameterBindings;
		}
		if (_innerBinding.ActionDescriptor != null)
		{
			base.ActionDescriptor = _innerBinding.ActionDescriptor;
		}
	}

	public override Task ExecuteBindingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
	{
		return _traceWriter.TraceBeginEndAsync(actionContext.ControllerContext.Request, TraceCategories.ModelBindingCategory, TraceLevel.Info, _innerBinding.GetType().Name, "ExecuteBindingAsync", null, () => _innerBinding.ExecuteBindingAsync(actionContext, cancellationToken), delegate(TraceRecord tr)
		{
			if (!actionContext.ModelState.IsValid)
			{
				tr.Message = Error.Format(SRResources.TraceModelStateInvalidMessage, FormattingUtilities.ModelStateToString(actionContext.ModelState));
			}
			else if (actionContext.ActionDescriptor.GetParameters().Count > 0)
			{
				tr.Message = Error.Format(SRResources.TraceValidModelState, FormattingUtilities.ActionArgumentsToString(actionContext.ActionArguments));
			}
		}, null);
	}
}
