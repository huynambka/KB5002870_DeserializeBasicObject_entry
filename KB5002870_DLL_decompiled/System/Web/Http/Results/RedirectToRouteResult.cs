using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Results;

public class RedirectToRouteResult : IHttpActionResult
{
	private interface IDependencyProvider
	{
		UrlHelper UrlFactory { get; }

		HttpRequestMessage Request { get; }
	}

	private sealed class DirectDependencyProvider : IDependencyProvider
	{
		private readonly UrlHelper _urlFactory;

		private readonly HttpRequestMessage _request;

		public UrlHelper UrlFactory => _urlFactory;

		public HttpRequestMessage Request => _request;

		public DirectDependencyProvider(UrlHelper urlFactory, HttpRequestMessage request)
		{
			if (urlFactory == null)
			{
				throw new ArgumentNullException("urlFactory");
			}
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			_urlFactory = urlFactory;
			_request = request;
		}
	}

	private sealed class ApiControllerDependencyProvider : IDependencyProvider
	{
		private readonly ApiController _controller;

		private IDependencyProvider _resolvedDependencies;

		public UrlHelper UrlFactory
		{
			get
			{
				EnsureResolved();
				return _resolvedDependencies.UrlFactory;
			}
		}

		public HttpRequestMessage Request
		{
			get
			{
				EnsureResolved();
				return _resolvedDependencies.Request;
			}
		}

		public ApiControllerDependencyProvider(ApiController controller)
		{
			if (controller == null)
			{
				throw new ArgumentNullException("controller");
			}
			_controller = controller;
		}

		private void EnsureResolved()
		{
			if (_resolvedDependencies == null)
			{
				HttpRequestMessage request = _controller.Request;
				if (request == null)
				{
					throw new InvalidOperationException(SRResources.ApiController_RequestMustNotBeNull);
				}
				UrlHelper urlFactory = _controller.Url ?? new UrlHelper(request);
				_resolvedDependencies = new DirectDependencyProvider(urlFactory, request);
			}
		}
	}

	private readonly string _routeName;

	private readonly IDictionary<string, object> _routeValues;

	private readonly IDependencyProvider _dependencies;

	public string RouteName => _routeName;

	public IDictionary<string, object> RouteValues => _routeValues;

	public UrlHelper UrlFactory => _dependencies.UrlFactory;

	public HttpRequestMessage Request => _dependencies.Request;

	public RedirectToRouteResult(string routeName, IDictionary<string, object> routeValues, UrlHelper urlFactory, HttpRequestMessage request)
		: this(routeName, routeValues, new DirectDependencyProvider(urlFactory, request))
	{
	}

	public RedirectToRouteResult(string routeName, IDictionary<string, object> routeValues, ApiController controller)
		: this(routeName, routeValues, new ApiControllerDependencyProvider(controller))
	{
	}

	private RedirectToRouteResult(string routeName, IDictionary<string, object> routeValues, IDependencyProvider dependencies)
	{
		if (routeName == null)
		{
			throw new ArgumentNullException("routeName");
		}
		_routeName = routeName;
		_routeValues = routeValues;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.Found);
		try
		{
			string text = _dependencies.UrlFactory.Link(_routeName, _routeValues);
			if (text == null)
			{
				throw new InvalidOperationException(SRResources.UrlHelper_LinkMustNotReturnNull);
			}
			httpResponseMessage.Headers.Location = new Uri(text);
			httpResponseMessage.RequestMessage = _dependencies.Request;
			return httpResponseMessage;
		}
		catch
		{
			httpResponseMessage.Dispose();
			throw;
		}
	}
}
