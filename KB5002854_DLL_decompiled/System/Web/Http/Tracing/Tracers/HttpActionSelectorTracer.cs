using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpActionSelectorTracer : IHttpActionSelector, IDecorator<IHttpActionSelector>
{
	private const string SelectActionMethodName = "SelectAction";

	private readonly IHttpActionSelector _innerSelector;

	private readonly ITraceWriter _traceWriter;

	public IHttpActionSelector Inner => _innerSelector;

	public HttpActionSelectorTracer(IHttpActionSelector innerSelector, ITraceWriter traceWriter)
	{
		_innerSelector = innerSelector;
		_traceWriter = traceWriter;
	}

	public ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor)
	{
		return _innerSelector.GetActionMapping(controllerDescriptor);
	}

	HttpActionDescriptor IHttpActionSelector.SelectAction(HttpControllerContext controllerContext)
	{
		HttpActionDescriptor actionDescriptor = null;
		_traceWriter.TraceBeginEnd(controllerContext.Request, TraceCategories.ActionCategory, TraceLevel.Info, _innerSelector.GetType().Name, "SelectAction", null, delegate
		{
			actionDescriptor = _innerSelector.SelectAction(controllerContext);
		}, delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceActionSelectedMessage, FormattingUtilities.ActionDescriptorToString(actionDescriptor));
		}, null);
		if (actionDescriptor != null && !(actionDescriptor is HttpActionDescriptorTracer))
		{
			return new HttpActionDescriptorTracer(controllerContext, actionDescriptor, _traceWriter);
		}
		return actionDescriptor;
	}
}
