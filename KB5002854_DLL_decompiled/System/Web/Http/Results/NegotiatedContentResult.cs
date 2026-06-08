using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Results;

public class NegotiatedContentResult<T> : IHttpActionResult
{
	internal interface IDependencyProvider
	{
		IContentNegotiator ContentNegotiator { get; }

		HttpRequestMessage Request { get; }

		IEnumerable<MediaTypeFormatter> Formatters { get; }
	}

	internal sealed class DirectDependencyProvider : IDependencyProvider
	{
		private readonly IContentNegotiator _contentNegotiator;

		private readonly HttpRequestMessage _request;

		private readonly IEnumerable<MediaTypeFormatter> _formatters;

		public IContentNegotiator ContentNegotiator => _contentNegotiator;

		public HttpRequestMessage Request => _request;

		public IEnumerable<MediaTypeFormatter> Formatters => _formatters;

		public DirectDependencyProvider(IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		{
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
			_contentNegotiator = contentNegotiator;
			_request = request;
			_formatters = formatters;
		}
	}

	internal sealed class ApiControllerDependencyProvider : IDependencyProvider
	{
		private readonly ApiController _controller;

		private IDependencyProvider _resolvedDependencies;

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
				HttpRequestMessage request = _controller.Request;
				if (request == null)
				{
					throw new InvalidOperationException(SRResources.ApiController_RequestMustNotBeNull);
				}
				IEnumerable<MediaTypeFormatter> formatters = (IEnumerable<MediaTypeFormatter>)configuration.Formatters;
				_resolvedDependencies = new DirectDependencyProvider(contentNegotiator, request, formatters);
			}
		}
	}

	private readonly HttpStatusCode _statusCode;

	private readonly T _content;

	private readonly IDependencyProvider _dependencies;

	public HttpStatusCode StatusCode => _statusCode;

	public T Content => _content;

	public IContentNegotiator ContentNegotiator => _dependencies.ContentNegotiator;

	public HttpRequestMessage Request => _dependencies.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _dependencies.Formatters;

	public NegotiatedContentResult(HttpStatusCode statusCode, T content, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(statusCode, content, (IDependencyProvider)new DirectDependencyProvider(contentNegotiator, request, formatters))
	{
	}

	public NegotiatedContentResult(HttpStatusCode statusCode, T content, ApiController controller)
		: this(statusCode, content, (IDependencyProvider)new ApiControllerDependencyProvider(controller))
	{
	}

	private NegotiatedContentResult(HttpStatusCode statusCode, T content, IDependencyProvider dependencies)
	{
		_statusCode = statusCode;
		_content = content;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		return Execute(_statusCode, _content, _dependencies.ContentNegotiator, _dependencies.Request, _dependencies.Formatters);
	}

	internal static HttpResponseMessage Execute(HttpStatusCode statusCode, T content, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
	{
		ContentNegotiationResult val = contentNegotiator.Negotiate(typeof(T), request, formatters);
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
		try
		{
			if (val == null)
			{
				httpResponseMessage.StatusCode = HttpStatusCode.NotAcceptable;
			}
			else
			{
				httpResponseMessage.StatusCode = statusCode;
				httpResponseMessage.Content = (HttpContent)(object)new ObjectContent<T>(content, val.Formatter, val.MediaType);
			}
			httpResponseMessage.RequestMessage = request;
			return httpResponseMessage;
		}
		catch
		{
			httpResponseMessage.Dispose();
			throw;
		}
	}
}
