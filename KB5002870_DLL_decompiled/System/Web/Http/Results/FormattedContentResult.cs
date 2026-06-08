using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class FormattedContentResult<T> : IHttpActionResult
{
	private readonly HttpStatusCode _statusCode;

	private readonly T _content;

	private readonly MediaTypeFormatter _formatter;

	private readonly MediaTypeHeaderValue _mediaType;

	private readonly StatusCodeResult.IDependencyProvider _dependencies;

	public HttpStatusCode StatusCode => _statusCode;

	public T Content => _content;

	public MediaTypeFormatter Formatter => _formatter;

	public MediaTypeHeaderValue MediaType => _mediaType;

	public HttpRequestMessage Request => _dependencies.Request;

	public FormattedContentResult(HttpStatusCode statusCode, T content, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType, HttpRequestMessage request)
		: this(statusCode, content, formatter, mediaType, (StatusCodeResult.IDependencyProvider)new StatusCodeResult.DirectDependencyProvider(request))
	{
	}

	public FormattedContentResult(HttpStatusCode statusCode, T content, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType, ApiController controller)
		: this(statusCode, content, formatter, mediaType, (StatusCodeResult.IDependencyProvider)new StatusCodeResult.ApiControllerDependencyProvider(controller))
	{
	}

	private FormattedContentResult(HttpStatusCode statusCode, T content, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType, StatusCodeResult.IDependencyProvider dependencies)
	{
		if (formatter == null)
		{
			throw new ArgumentNullException("formatter");
		}
		_statusCode = statusCode;
		_content = content;
		_formatter = formatter;
		_mediaType = mediaType;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		return Execute(_statusCode, _content, _formatter, _mediaType, _dependencies.Request);
	}

	internal static HttpResponseMessage Execute(HttpStatusCode statusCode, T content, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType, HttpRequestMessage request)
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(statusCode);
		try
		{
			httpResponseMessage.Content = (HttpContent)(object)new ObjectContent<T>(content, formatter, mediaType);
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
