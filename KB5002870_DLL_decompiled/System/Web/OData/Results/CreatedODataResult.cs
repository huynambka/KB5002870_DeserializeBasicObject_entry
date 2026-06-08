using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;

namespace System.Web.OData.Results;

public class CreatedODataResult<T> : IHttpActionResult
{
	private readonly NegotiatedContentResult<T> _innerResult;

	private Uri _locationHeader;

	private Uri _entityIdHeader;

	public T Entity => _innerResult.Content;

	public IContentNegotiator ContentNegotiator => _innerResult.ContentNegotiator;

	public HttpRequestMessage Request => _innerResult.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _innerResult.Formatters;

	public Uri LocationHeader
	{
		get
		{
			_locationHeader = _locationHeader ?? GenerateLocationHeader();
			return _locationHeader;
		}
	}

	internal Uri EntityId
	{
		get
		{
			_entityIdHeader = _entityIdHeader ?? ResultHelpers.GenerateODataLink(Request, Entity, isEntityId: true);
			return _entityIdHeader;
		}
	}

	public CreatedODataResult(T entity, ApiController controller)
		: this(new NegotiatedContentResult<T>(HttpStatusCode.Created, CheckNull(entity), controller))
	{
	}

	public CreatedODataResult(T entity, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters, Uri locationHeader)
		: this(new NegotiatedContentResult<T>(HttpStatusCode.Created, CheckNull(entity), contentNegotiator, request, formatters))
	{
		if (locationHeader == null)
		{
			throw Error.ArgumentNull("locationHeader");
		}
		_locationHeader = locationHeader;
	}

	private CreatedODataResult(NegotiatedContentResult<T> innerResult)
	{
		_innerResult = innerResult;
	}

	public virtual async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		IHttpActionResult result = GetInnerActionResult();
		HttpResponseMessage response = await result.ExecuteAsync(cancellationToken);
		response.Headers.Location = LocationHeader;
		ResultHelpers.AddEntityId(response, () => EntityId);
		return response;
	}

	internal IHttpActionResult GetInnerActionResult()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (RequestPreferenceHelpers.RequestPrefersReturnNoContent(Request))
		{
			return (IHttpActionResult)new StatusCodeResult(HttpStatusCode.NoContent, Request);
		}
		return (IHttpActionResult)(object)_innerResult;
	}

	internal Uri GenerateLocationHeader()
	{
		return ResultHelpers.GenerateODataLink(Request, Entity, isEntityId: false);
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
