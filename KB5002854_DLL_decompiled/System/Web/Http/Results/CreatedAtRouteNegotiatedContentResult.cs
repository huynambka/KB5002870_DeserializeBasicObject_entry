using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Results;

public class CreatedAtRouteNegotiatedContentResult<T> : IHttpActionResult
{
	private interface IDependencyProvider
	{
		UrlHelper UrlFactory { get; }

		IContentNegotiator ContentNegotiator { get; }

		HttpRequestMessage Request { get; }

		IEnumerable<MediaTypeFormatter> Formatters { get; }
	}

	private sealed class DirectDependencyProvider : IDependencyProvider
	{
		private readonly UrlHelper _urlFactory;

		private readonly IContentNegotiator _contentNegotiator;

		private readonly HttpRequestMessage _request;

		private readonly IEnumerable<MediaTypeFormatter> _formatters;

		public UrlHelper UrlFactory => _urlFactory;

		public IContentNegotiator ContentNegotiator => _contentNegotiator;

		public HttpRequestMessage Request => _request;

		public IEnumerable<MediaTypeFormatter> Formatters => _formatters;

		public DirectDependencyProvider(UrlHelper urlFactory, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		{
			if (urlFactory == null)
			{
				throw new ArgumentNullException("urlFactory");
			}
			if (contentNegotiator == null)
			{
				throw new ArgumentNullException("contentNegotiator");
			}
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (formatters == null)
			{
				throw new ArgumentNullException("formatters");
			}
			_urlFactory = urlFactory;
			_contentNegotiator = contentNegotiator;
			_request = request;
			_formatters = formatters;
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

		public IContentNegotiator ContentNegotiator
		{
			get
			{
				EnsureResolved();
				return _resolvedDependencies.ContentNegotiator;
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

		public IEnumerable<MediaTypeFormatter> Formatters
		{
			get
			{
				EnsureResolved();
				return _resolvedDependencies.Formatters;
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
				HttpConfiguration configuration = _controller.Configuration;
				if (configuration == null)
				{
					throw new InvalidOperationException(SRResources.HttpControllerContext_ConfigurationMustNotBeNull);
				}
				ServicesContainer services = configuration.Services;
				IContentNegotiator contentNegotiator = services.GetContentNegotiator();
				if (contentNegotiator == null)
				{
					throw new InvalidOperationException(Error.Format(SRResources.HttpRequestMessageExtensions_NoContentNegotiator, typeof(IContentNegotiator)));
				}
				IEnumerable<MediaTypeFormatter> formatters = (IEnumerable<MediaTypeFormatter>)configuration.Formatters;
				_resolvedDependencies = new DirectDependencyProvider(urlFactory, contentNegotiator, request, formatters);
			}
		}
	}

	private readonly string _routeName;

	private readonly IDictionary<string, object> _routeValues;

	private readonly T _content;

	private readonly IDependencyProvider _dependencies;

	public string RouteName => _routeName;

	public IDictionary<string, object> RouteValues => _routeValues;

	public T Content => _content;

	public UrlHelper UrlFactory => _dependencies.UrlFactory;

	public IContentNegotiator ContentNegotiator => _dependencies.ContentNegotiator;

	public HttpRequestMessage Request => _dependencies.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _dependencies.Formatters;

	public CreatedAtRouteNegotiatedContentResult(string routeName, IDictionary<string, object> routeValues, T content, UrlHelper urlFactory, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(routeName, routeValues, content, (IDependencyProvider)new DirectDependencyProvider(urlFactory, contentNegotiator, request, formatters))
	{
	}

	public CreatedAtRouteNegotiatedContentResult(string routeName, IDictionary<string, object> routeValues, T content, ApiController controller)
		: this(routeName, routeValues, content, (IDependencyProvider)new ApiControllerDependencyProvider(controller))
	{
	}

	private CreatedAtRouteNegotiatedContentResult(string routeName, IDictionary<string, object> routeValues, T content, IDependencyProvider dependencies)
	{
		if (routeName == null)
		{
			throw new ArgumentNullException("routeName");
		}
		_routeName = routeName;
		_routeValues = routeValues;
		_content = content;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		ContentNegotiationResult val = _dependencies.ContentNegotiator.Negotiate(typeof(T), _dependencies.Request, _dependencies.Formatters);
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
		try
		{
			if (val == null)
			{
				httpResponseMessage.StatusCode = HttpStatusCode.NotAcceptable;
			}
			else
			{
				httpResponseMessage.StatusCode = HttpStatusCode.Created;
				string text = _dependencies.UrlFactory.Link(_routeName, _routeValues);
				if (text == null)
				{
					throw new InvalidOperationException(SRResources.UrlHelper_LinkMustNotReturnNull);
				}
				httpResponseMessage.Headers.Location = new Uri(text);
				httpResponseMessage.Content = (HttpContent)(object)new ObjectContent<T>(_content, val.Formatter, val.MediaType);
			}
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
