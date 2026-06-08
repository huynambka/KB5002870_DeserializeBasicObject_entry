using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class RedirectResult : IHttpActionResult
{
	private readonly Uri _location;

	private readonly StatusCodeResult.IDependencyProvider _dependencies;

	public Uri Location => _location;

	public HttpRequestMessage Request => _dependencies.Request;

	public RedirectResult(Uri location, HttpRequestMessage request)
		: this(location, new StatusCodeResult.DirectDependencyProvider(request))
	{
	}

	public RedirectResult(Uri location, ApiController controller)
		: this(location, new StatusCodeResult.ApiControllerDependencyProvider(controller))
	{
	}

	private RedirectResult(Uri location, StatusCodeResult.IDependencyProvider dependencies)
	{
		if (location == null)
		{
			throw new ArgumentNullException("location");
		}
		_location = location;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.Found);
		try
		{
			httpResponseMessage.Headers.Location = _location;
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
