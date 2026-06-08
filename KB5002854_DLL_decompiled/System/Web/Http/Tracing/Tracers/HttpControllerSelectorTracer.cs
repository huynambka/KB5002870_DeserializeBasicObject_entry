using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpControllerSelectorTracer : IHttpControllerSelector, IDecorator<IHttpControllerSelector>
{
	private const string SelectControllerMethodName = "SelectController";

	private readonly IHttpControllerSelector _innerSelector;

	private readonly ITraceWriter _traceWriter;

	public IHttpControllerSelector Inner => _innerSelector;

	public HttpControllerSelectorTracer(IHttpControllerSelector innerSelector, ITraceWriter traceWriter)
	{
		_innerSelector = innerSelector;
		_traceWriter = traceWriter;
	}

	HttpControllerDescriptor IHttpControllerSelector.SelectController(HttpRequestMessage request)
	{
		HttpControllerDescriptor controllerDescriptor = null;
		_traceWriter.TraceBeginEnd(request, TraceCategories.ControllersCategory, TraceLevel.Info, _innerSelector.GetType().Name, "SelectController", delegate(TraceRecord tr)
		{
			tr.Message = Error.Format(SRResources.TraceRouteMessage, FormattingUtilities.RouteToString(request.GetRouteData()));
		}, delegate
		{
			controllerDescriptor = _innerSelector.SelectController(request);
		}, delegate(TraceRecord tr)
		{
			tr.Message = ((controllerDescriptor == null) ? SRResources.TraceNoneObjectMessage : controllerDescriptor.ControllerName);
		}, null);
		if (controllerDescriptor != null && !(controllerDescriptor is HttpControllerDescriptorTracer))
		{
			return new HttpControllerDescriptorTracer(controllerDescriptor, _traceWriter);
		}
		return controllerDescriptor;
	}

	IDictionary<string, HttpControllerDescriptor> IHttpControllerSelector.GetControllerMapping()
	{
		return _innerSelector.GetControllerMapping();
	}
}
