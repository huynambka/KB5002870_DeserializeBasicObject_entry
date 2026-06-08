using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class HostAuthenticationAttribute : Attribute, IAuthenticationFilter, IFilter
{
	private readonly IAuthenticationFilter _innerFilter;

	private readonly string _authenticationType;

	public bool AllowMultiple => true;

	public string AuthenticationType => _authenticationType;

	internal IAuthenticationFilter InnerFilter => _innerFilter;

	public HostAuthenticationAttribute(string authenticationType)
		: this((IAuthenticationFilter)(object)new HostAuthenticationFilter(authenticationType))
	{
		_authenticationType = authenticationType;
	}

	internal HostAuthenticationAttribute(IAuthenticationFilter innerFilter)
	{
		if (innerFilter == null)
		{
			throw new ArgumentNullException("innerFilter");
		}
		_innerFilter = innerFilter;
	}

	public Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
	{
		return _innerFilter.AuthenticateAsync(context, cancellationToken);
	}

	public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
	{
		return _innerFilter.ChallengeAsync(context, cancellationToken);
	}
}
