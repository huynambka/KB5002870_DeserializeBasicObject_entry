using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class InternalServerErrorResult : IHttpActionResult
{
	private readonly StatusCodeResult.IDependencyProvider _dependencies;

	public HttpRequestMessage Request => _dependencies.Request;

	public InternalServerErrorResult(HttpRequestMessage request)
		: this(new StatusCodeResult.DirectDependencyProvider(request))
	{
	}

	public InternalServerErrorResult(ApiController controller)
		: this(new StatusCodeResult.ApiControllerDependencyProvider(controller))
	{
	}

	private InternalServerErrorResult(StatusCodeResult.IDependencyProvider dependencies)
	{
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(StatusCodeResult.Execute(HttpStatusCode.InternalServerError, _dependencies.Request));
	}
}
