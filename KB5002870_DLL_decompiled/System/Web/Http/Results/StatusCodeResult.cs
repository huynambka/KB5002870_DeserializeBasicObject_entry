using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Results;

public class StatusCodeResult : IHttpActionResult
{
	internal interface IDependencyProvider
	{
		HttpRequestMessage Request { get; }
	}

	internal sealed class DirectDependencyProvider : IDependencyProvider
	{
		private readonly HttpRequestMessage _request;

		public HttpRequestMessage Request => _request;

		public DirectDependencyProvider(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			_request = request;
		}
	}

	internal sealed class ApiControllerDependencyProvider : IDependencyProvider
	{
		private readonly ApiController _controller;

		private HttpRequestMessage _request;

		public HttpRequestMessage Request
		{
			get
			{
				EnsureResolved();
				return _request;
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
			if (_request == null)
			{
				HttpRequestMessage request = _controller.Request;
				if (request == null)
				{
					throw new InvalidOperationException(SRResources.ApiController_RequestMustNotBeNull);
				}
				_request = request;
			}
		}
	}

	private readonly HttpStatusCode _statusCode;

	private readonly IDependencyProvider _dependencies;

	public HttpStatusCode StatusCode => _statusCode;

	public HttpRequestMessage Request => _dependencies.Request;

	public StatusCodeResult(HttpStatusCode statusCode, HttpRequestMessage request)
		: this(statusCode, new DirectDependencyProvider(request))
	{
	}

	public StatusCodeResult(HttpStatusCode statusCode, ApiController controller)
		: this(statusCode, new ApiControllerDependencyProvider(controller))
	{
	}

	private StatusCodeResult(HttpStatusCode statusCode, IDependencyProvider dependencies)
	{
		_statusCode = statusCode;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		return Execute(_statusCode, _dependencies.Request);
	}

	internal static HttpResponseMessage Execute(HttpStatusCode statusCode, HttpRequestMessage request)
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(statusCode);
		try
		{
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
