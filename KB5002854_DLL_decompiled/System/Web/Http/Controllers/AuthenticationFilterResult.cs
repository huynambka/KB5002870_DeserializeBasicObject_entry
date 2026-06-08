using System.Net.Http;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace System.Web.Http.Controllers;

internal class AuthenticationFilterResult : IHttpActionResult
{
	private readonly HttpActionContext _context;

	private readonly ApiController _controller;

	private readonly IAuthenticationFilter[] _filters;

	private readonly IHttpActionResult _innerResult;

	public AuthenticationFilterResult(HttpActionContext context, ApiController controller, IAuthenticationFilter[] filters, IHttpActionResult innerResult)
	{
		_context = context;
		_controller = controller;
		_filters = filters;
		_innerResult = innerResult;
	}

	public async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		IHttpActionResult result = _innerResult;
		IPrincipal originalPrincipal = _controller.User;
		HttpAuthenticationContext authenticationContext = new HttpAuthenticationContext(_context, originalPrincipal);
		for (int i = 0; i < _filters.Length; i++)
		{
			IAuthenticationFilter filter = _filters[i];
			await filter.AuthenticateAsync(authenticationContext, cancellationToken);
			IHttpActionResult error = authenticationContext.ErrorResult;
			if (error != null)
			{
				result = error;
				break;
			}
		}
		IPrincipal newPrincipal = authenticationContext.Principal;
		if (newPrincipal != originalPrincipal)
		{
			_controller.User = newPrincipal;
		}
		HttpAuthenticationChallengeContext challengeContext = new HttpAuthenticationChallengeContext(_context, result);
		for (int j = 0; j < _filters.Length; j++)
		{
			IAuthenticationFilter filter2 = _filters[j];
			await filter2.ChallengeAsync(challengeContext, cancellationToken);
		}
		result = challengeContext.Result;
		return await result.ExecuteAsync(cancellationToken);
	}
}
