using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class OkNegotiatedContentResult<T> : IHttpActionResult
{
	private readonly T _content;

	private readonly NegotiatedContentResult<T>.IDependencyProvider _dependencies;

	public T Content => _content;

	public IContentNegotiator ContentNegotiator => _dependencies.ContentNegotiator;

	public HttpRequestMessage Request => _dependencies.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _dependencies.Formatters;

	public OkNegotiatedContentResult(T content, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(content, (NegotiatedContentResult<T>.IDependencyProvider)new NegotiatedContentResult<T>.DirectDependencyProvider(contentNegotiator, request, formatters))
	{
	}

	public OkNegotiatedContentResult(T content, ApiController controller)
		: this(content, (NegotiatedContentResult<T>.IDependencyProvider)new NegotiatedContentResult<T>.ApiControllerDependencyProvider(controller))
	{
	}

	private OkNegotiatedContentResult(T content, NegotiatedContentResult<T>.IDependencyProvider dependencies)
	{
		_content = content;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(NegotiatedContentResult<T>.Execute(HttpStatusCode.OK, _content, _dependencies.ContentNegotiator, _dependencies.Request, _dependencies.Formatters));
	}
}
