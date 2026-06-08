using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class BadRequestErrorMessageResult : IHttpActionResult
{
	private readonly string _message;

	private readonly NegotiatedContentResult<HttpError>.IDependencyProvider _dependencies;

	public string Message => _message;

	public IContentNegotiator ContentNegotiator => _dependencies.ContentNegotiator;

	public HttpRequestMessage Request => _dependencies.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _dependencies.Formatters;

	public BadRequestErrorMessageResult(string message, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(message, new NegotiatedContentResult<HttpError>.DirectDependencyProvider(contentNegotiator, request, formatters))
	{
	}

	public BadRequestErrorMessageResult(string message, ApiController controller)
		: this(message, new NegotiatedContentResult<HttpError>.ApiControllerDependencyProvider(controller))
	{
	}

	private BadRequestErrorMessageResult(string message, NegotiatedContentResult<HttpError>.IDependencyProvider dependencies)
	{
		if (message == null)
		{
			throw new ArgumentNullException("message");
		}
		_message = message;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		HttpError content = new HttpError(_message);
		return NegotiatedContentResult<HttpError>.Execute(HttpStatusCode.BadRequest, content, _dependencies.ContentNegotiator, _dependencies.Request, _dependencies.Formatters);
	}
}
