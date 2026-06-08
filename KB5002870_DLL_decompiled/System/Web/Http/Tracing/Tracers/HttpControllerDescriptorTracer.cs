using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class HttpControllerDescriptorTracer : HttpControllerDescriptor, IDecorator<HttpControllerDescriptor>
{
	private const string CreateControllerMethodName = "CreateController";

	private readonly HttpControllerDescriptor _innerDescriptor;

	private readonly ITraceWriter _traceWriter;

	public HttpControllerDescriptor Inner => _innerDescriptor;

	public override ConcurrentDictionary<object, object> Properties => _innerDescriptor.Properties;

	public HttpControllerDescriptorTracer(HttpControllerDescriptor innerDescriptor, ITraceWriter traceWriter)
	{
		base.Configuration = innerDescriptor.Configuration;
		base.ControllerName = innerDescriptor.ControllerName;
		base.ControllerType = innerDescriptor.ControllerType;
		_innerDescriptor = innerDescriptor;
		_traceWriter = traceWriter;
	}

	public override Collection<T> GetCustomAttributes<T>()
	{
		return _innerDescriptor.GetCustomAttributes<T>();
	}

	public override Collection<T> GetCustomAttributes<T>(bool inherit)
	{
		return _innerDescriptor.GetCustomAttributes<T>(inherit);
	}

	public override Collection<IFilter> GetFilters()
	{
		return _innerDescriptor.GetFilters();
	}

	public override IHttpController CreateController(HttpRequestMessage request)
	{
		IHttpController controller = null;
		_traceWriter.TraceBeginEnd(request, TraceCategories.ControllersCategory, TraceLevel.Info, _innerDescriptor.GetType().Name, "CreateController", null, delegate
		{
			controller = _innerDescriptor.CreateController(request);
		}, delegate(TraceRecord tr)
		{
			tr.Message = ((controller == null) ? SRResources.TraceNoneObjectMessage : HttpControllerTracer.ActualControllerType(controller).FullName);
		}, null);
		if (controller != null && !(controller is HttpControllerTracer))
		{
			return new HttpControllerTracer(request, controller, _traceWriter);
		}
		return controller;
	}
}
