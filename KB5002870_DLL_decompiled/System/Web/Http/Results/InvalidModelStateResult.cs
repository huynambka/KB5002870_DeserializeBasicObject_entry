using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Results;

public class InvalidModelStateResult : IHttpActionResult
{
	private readonly ModelStateDictionary _modelState;

	private readonly ExceptionResult.IDependencyProvider _dependencies;

	public ModelStateDictionary ModelState => _modelState;

	public bool IncludeErrorDetail => _dependencies.IncludeErrorDetail;

	public IContentNegotiator ContentNegotiator => _dependencies.ContentNegotiator;

	public HttpRequestMessage Request => _dependencies.Request;

	public IEnumerable<MediaTypeFormatter> Formatters => _dependencies.Formatters;

	public InvalidModelStateResult(ModelStateDictionary modelState, bool includeErrorDetail, IContentNegotiator contentNegotiator, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		: this(modelState, new ExceptionResult.DirectDependencyProvider(includeErrorDetail, contentNegotiator, request, formatters))
	{
	}

	public InvalidModelStateResult(ModelStateDictionary modelState, ApiController controller)
		: this(modelState, new ExceptionResult.ApiControllerDependencyProvider(controller))
	{
	}

	private InvalidModelStateResult(ModelStateDictionary modelState, ExceptionResult.IDependencyProvider dependencies)
	{
		if (modelState == null)
		{
			throw new ArgumentNullException("modelState");
		}
		_modelState = modelState;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		HttpError content = new HttpError(_modelState, _dependencies.IncludeErrorDetail);
		return NegotiatedContentResult<HttpError>.Execute(HttpStatusCode.BadRequest, content, _dependencies.ContentNegotiator, _dependencies.Request, _dependencies.Formatters);
	}
}
