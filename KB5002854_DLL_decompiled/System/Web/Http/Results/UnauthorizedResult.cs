using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class UnauthorizedResult : IHttpActionResult
{
	private readonly IEnumerable<AuthenticationHeaderValue> _challenges;

	private readonly StatusCodeResult.IDependencyProvider _dependencies;

	public IEnumerable<AuthenticationHeaderValue> Challenges => _challenges;

	public HttpRequestMessage Request => _dependencies.Request;

	public UnauthorizedResult(IEnumerable<AuthenticationHeaderValue> challenges, HttpRequestMessage request)
		: this(challenges, new StatusCodeResult.DirectDependencyProvider(request))
	{
	}

	public UnauthorizedResult(IEnumerable<AuthenticationHeaderValue> challenges, ApiController controller)
		: this(challenges, new StatusCodeResult.ApiControllerDependencyProvider(controller))
	{
	}

	private UnauthorizedResult(IEnumerable<AuthenticationHeaderValue> challenges, StatusCodeResult.IDependencyProvider dependencies)
	{
		if (challenges == null)
		{
			throw new ArgumentNullException("challenges");
		}
		_challenges = challenges;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.Unauthorized);
		try
		{
			foreach (AuthenticationHeaderValue challenge in _challenges)
			{
				httpResponseMessage.Headers.WwwAuthenticate.Add(challenge);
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
