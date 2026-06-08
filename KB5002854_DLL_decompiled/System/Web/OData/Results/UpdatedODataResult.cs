using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;

namespace System.Web.OData.Results;

public class UpdatedODataResult<T> : IHttpActionResult
{
	private readonly NegotiatedContentResult<T> _innerResult;

	public T Entity => _innerResult.Content;

	public IContentNegotiator ContentNegotiator => _innerResult.ContentNegotiator;

	public HttpRequestMessage Request => _innerResult.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _innerResult.Formatters;

	public UpdatedODataResult(T entity, ApiController controller)
		: this(new NegotiatedContentResult<T>(HttpStatusCode.OK, CheckNull(entity), controller))
	{
	}

	public UpdatedODataResult(T entity, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(new NegotiatedContentResult<T>(HttpStatusCode.OK, CheckNull(entity), contentNegotiator, request, formatters))
	{
	}

	private UpdatedODataResult(NegotiatedContentResult<T> innerResult)
	{
		_innerResult = innerResult;
	}

	public virtual async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		IHttpActionResult result = GetInnerActionResult();
		return await result.ExecuteAsync(cancellationToken);
	}

	internal IHttpActionResult GetInnerActionResult()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (RequestPreferenceHelpers.RequestPrefersReturnContent(_innerResult.Request))
		{
			return (IHttpActionResult)(object)_innerResult;
		}
		return (IHttpActionResult)new StatusCodeResult(HttpStatusCode.NoContent, _innerResult.Request);
	}

	private static T CheckNull(T entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		return entity;
	}
}
