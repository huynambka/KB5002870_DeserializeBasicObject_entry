using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace System.Web.Http.Controllers;

internal class AuthorizationFilterResult : IHttpActionResult
{
	private readonly HttpActionContext _context;

	private readonly IAuthorizationFilter[] _filters;

	private readonly IHttpActionResult _innerResult;

	public AuthorizationFilterResult(HttpActionContext context, IAuthorizationFilter[] filters, IHttpActionResult innerResult)
	{
		_context = context;
		_filters = filters;
		_innerResult = innerResult;
	}

	public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		Func<Task<HttpResponseMessage>> func = () => _innerResult.ExecuteAsync(cancellationToken);
		for (int num = _filters.Length - 1; num >= 0; num--)
		{
			IAuthorizationFilter arg = _filters[num];
			Func<Func<Task<HttpResponseMessage>>, IAuthorizationFilter, Func<Task<HttpResponseMessage>>> func2 = (Func<Task<HttpResponseMessage>> continuation, IAuthorizationFilter innerFilter) => () => innerFilter.ExecuteAuthorizationFilterAsync(_context, cancellationToken, continuation);
			func = func2(func, arg);
		}
		return func();
	}
}
