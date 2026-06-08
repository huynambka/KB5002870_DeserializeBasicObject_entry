using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class CreatedNegotiatedContentResult<T> : IHttpActionResult
{
	private readonly Uri _location;

	private readonly T _content;

	private readonly NegotiatedContentResult<T>.IDependencyProvider _dependencies;

	public Uri Location => _location;

	public T Content => _content;

	public IContentNegotiator ContentNegotiator => _dependencies.ContentNegotiator;

	public HttpRequestMessage Request => _dependencies.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _dependencies.Formatters;

	public CreatedNegotiatedContentResult(Uri location, T content, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(location, content, (NegotiatedContentResult<T>.IDependencyProvider)new NegotiatedContentResult<T>.DirectDependencyProvider(contentNegotiator, request, formatters))
	{
	}

	public CreatedNegotiatedContentResult(Uri location, T content, ApiController controller)
		: this(location, content, (NegotiatedContentResult<T>.IDependencyProvider)new NegotiatedContentResult<T>.ApiControllerDependencyProvider(controller))
	{
	}

	private CreatedNegotiatedContentResult(Uri location, T content, NegotiatedContentResult<T>.IDependencyProvider dependencies)
	{
		if (location == null)
		{
			throw new ArgumentNullException("location");
		}
		_location = location;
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
				httpResponseMessage.Headers.Location = _location;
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
