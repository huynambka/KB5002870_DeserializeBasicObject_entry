using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpControllerActivatorTracer : IHttpControllerActivator, IDecorator<IHttpControllerActivator>
{
	private const string CreateMethodName = "Create";

	private readonly IHttpControllerActivator _innerActivator;

	private readonly ITraceWriter _traceWriter;

	public IHttpControllerActivator Inner => _innerActivator;

	public HttpControllerActivatorTracer(IHttpControllerActivator innerActivator, ITraceWriter traceWriter)
	{
		_innerActivator = innerActivator;
		_traceWriter = traceWriter;
	}

	IHttpController IHttpControllerActivator.Create(HttpRequestMessage request, HttpControllerDescriptor controllerDescriptor, Type controllerType)
	{
		IHttpController controller = null;
		_traceWriter.TraceBeginEnd(request, TraceCategories.ControllersCategory, TraceLevel.Info, _innerActivator.GetType().Name, "Create", null, delegate
		{
			controller = _innerActivator.Create(request, controllerDescriptor, controllerType);
		}, delegate(TraceRecord tr)
		{
			tr.Message = ((controller == null) ? SRResources.TraceNoneObjectMessage : controller.GetType().FullName);
		}, null);
		if (controller != null && !(controller is HttpControllerTracer))
		{
			controller = new HttpControllerTracer(request, controller, _traceWriter);
		}
		return controller;
	}
}
