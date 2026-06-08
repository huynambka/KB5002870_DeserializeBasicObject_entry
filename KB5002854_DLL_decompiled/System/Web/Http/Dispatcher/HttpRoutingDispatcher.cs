using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Hosting;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Dispatcher;

public class HttpRoutingDispatcher : HttpMessageHandler
{
	private readonly HttpConfiguration _configuration;

	private readonly HttpMessageInvoker _defaultInvoker;

	public HttpRoutingDispatcher(HttpConfiguration configuration)
		: this(configuration, new HttpControllerDispatcher(configuration))
	{
	}

	public HttpRoutingDispatcher(HttpConfiguration configuration, HttpMessageHandler defaultHandler)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (defaultHandler == null)
		{
			throw Error.ArgumentNull("defaultHandler");
		}
		_configuration = configuration;
		_defaultInvoker = new HttpMessageInvoker(defaultHandler);
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		IHttpRouteData routeData = request.GetRouteData();
		if (routeData == null)
		{
			routeData = _configuration.Routes.GetRouteData(request);
			if (routeData != null)
			{
				request.SetRouteData(routeData);
			}
		}
		if (routeData == null || (routeData.Route != null && routeData.Route.Handler is StopRoutingHandler))
		{
			request.Properties.Add(HttpPropertyKeys.NoRouteMatched, true);
			return Task.FromResult(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, request.RequestUri), SRResources.NoRouteData));
		}
		routeData.RemoveOptionalRoutingParameters();
		HttpMessageInvoker httpMessageInvoker = ((routeData.Route == null || routeData.Route.Handler == null) ? _defaultInvoker : new HttpMessageInvoker(routeData.Route.Handler, disposeHandler: false));
		return httpMessageInvoker.SendAsync(request, cancellationToken);
	}
}
