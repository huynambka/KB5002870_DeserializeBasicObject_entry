using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class OkResult : IHttpActionResult
{
	private readonly StatusCodeResult.IDependencyProvider _dependencies;

	public HttpRequestMessage Request => _dependencies.Request;

	public OkResult(HttpRequestMessage request)
		: this(new StatusCodeResult.DirectDependencyProvider(request))
	{
	}

	public OkResult(ApiController controller)
		: this(new StatusCodeResult.ApiControllerDependencyProvider(controller))
	{
	}

	private OkResult(StatusCodeResult.IDependencyProvider dependencies)
	{
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(StatusCodeResult.Execute(HttpStatusCode.OK, _dependencies.Request));
	}
}
