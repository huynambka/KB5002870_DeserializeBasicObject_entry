using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class ConflictResult : IHttpActionResult
{
	private readonly StatusCodeResult.IDependencyProvider _dependencies;

	public HttpRequestMessage Request => _dependencies.Request;

	public ConflictResult(HttpRequestMessage request)
		: this(new StatusCodeResult.DirectDependencyProvider(request))
	{
	}

	public ConflictResult(ApiController controller)
		: this(new StatusCodeResult.ApiControllerDependencyProvider(controller))
	{
	}

	private ConflictResult(StatusCodeResult.IDependencyProvider dependencies)
	{
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(StatusCodeResult.Execute(HttpStatusCode.Conflict, _dependencies.Request));
	}
}
