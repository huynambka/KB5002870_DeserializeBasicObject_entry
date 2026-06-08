using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Results;

public class ExceptionResult : IHttpActionResult
{
	internal interface IDependencyProvider
	{
		bool IncludeErrorDetail { get; }

		IContentNegotiator ContentNegotiator { get; }

		HttpRequestMessage Request { get; }

		IEnumerable<MediaTypeFormatter> Formatters { get; }
	}

	internal sealed class DirectDependencyProvider : IDependencyProvider
	{
		private readonly bool _includeErrorDetail;

		private readonly IContentNegotiator _contentNegotiator;

		private readonly HttpRequestMessage _request;

		private readonly IEnumerable<MediaTypeFormatter> _formatters;

		public bool IncludeErrorDetail => _includeErrorDetail;

		public IContentNegotiator ContentNegotiator => _contentNegotiator;

		public HttpRequestMessage Request => _request;

		public IEnumerable<MediaTypeFormatter> Formatters => _formatters;

		public DirectDependencyProvider(bool includeErrorDetail, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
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
			_includeErrorDetail = includeErrorDetail;
			_contentNegotiator = contentNegotiator;
			_request = request;
			_formatters = formatters;
		}
	}

	internal sealed class ApiControllerDependencyProvider : IDependencyProvider
	{
		private readonly ApiController _controller;

		private IDependencyProvider _resolvedDependencies;

		public bool IncludeErrorDetail
		{
			get
			{
				EnsureResolved();
				return _resolvedDependencies.IncludeErrorDetail;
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
				HttpRequestContext requestContext = _controller.RequestContext;
				bool includeErrorDetail = requestContext.IncludeErrorDetail;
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
				_resolvedDependencies = new DirectDependencyProvider(includeErrorDetail, contentNegotiator, request, formatters);
			}
		}
	}

	private readonly Exception _exception;

	private readonly IDependencyProvider _dependencies;

	public Exception Exception => _exception;

	public bool IncludeErrorDetail => _dependencies.IncludeErrorDetail;

	public IContentNegotiator ContentNegotiator => _dependencies.ContentNegotiator;

	public HttpRequestMessage Request => _dependencies.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _dependencies.Formatters;

	public ExceptionResult(Exception exception, bool includeErrorDetail, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(exception, new DirectDependencyProvider(includeErrorDetail, contentNegotiator, request, formatters))
	{
	}

	public ExceptionResult(Exception exception, ApiController controller)
		: this(exception, new ApiControllerDependencyProvider(controller))
	{
	}

	private ExceptionResult(Exception exception, IDependencyProvider dependencies)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		_exception = exception;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		HttpError content = new HttpError(_exception, _dependencies.IncludeErrorDetail);
		return NegotiatedContentResult<HttpError>.Execute(HttpStatusCode.InternalServerError, content, _dependencies.ContentNegotiator, _dependencies.Request, _dependencies.Formatters);
	}
}
