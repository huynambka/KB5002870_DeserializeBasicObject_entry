using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Properties;
using System.Web.Http.Services;

namespace System.Web.Http.Tracing.Tracers;

internal class AuthenticationFilterTracer : FilterTracer, IAuthenticationFilter, IFilter, IDecorator<IAuthenticationFilter>
{
	private const string AuthenticateAsyncMethodName = "AuthenticateAsync";

	private const string ChallengeAsyncMethodName = "ChallengeAsync";

	private readonly IAuthenticationFilter _innerFilter;

	public new IAuthenticationFilter Inner => _innerFilter;

	public AuthenticationFilterTracer(IAuthenticationFilter innerFilter, ITraceWriter traceWriter)
		: base(innerFilter, traceWriter)
	{
		_innerFilter = innerFilter;
	}

	public Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
	{
		IPrincipal originalPrincipal = null;
		return base.TraceWriter.TraceBeginEndAsync((context != null) ? context.Request : null, TraceCategories.FiltersCategory, TraceLevel.Info, _innerFilter.GetType().Name, "AuthenticateAsync", delegate
		{
			if (context != null)
			{
				originalPrincipal = context.Principal;
			}
		}, () => _innerFilter.AuthenticateAsync(context, cancellationToken), delegate(TraceRecord tr)
		{
			if (context != null)
			{
				if (context.ErrorResult != null)
				{
					tr.Message = string.Format(CultureInfo.CurrentCulture, SRResources.AuthenticationFilterErrorResult, new object[1] { context.ErrorResult });
				}
				else if (context.Principal != originalPrincipal)
				{
					if (context.Principal == null || context.Principal.Identity == null)
					{
						tr.Message = SRResources.AuthenticationFilterSetPrincipalToUnknownIdentity;
					}
					else
					{
						tr.Message = string.Format(CultureInfo.CurrentCulture, SRResources.AuthenticationFilterSetPrincipalToKnownIdentity, new object[2]
						{
							context.Principal.Identity.Name,
							context.Principal.Identity.AuthenticationType
						});
					}
				}
				else
				{
					tr.Message = SRResources.AuthenticationFilterDidNothing;
				}
			}
		}, null);
	}

	public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
	{
		return base.TraceWriter.TraceBeginEndAsync((context != null) ? context.Request : null, TraceCategories.FiltersCategory, TraceLevel.Info, _innerFilter.GetType().Name, "ChallengeAsync", null, () => _innerFilter.ChallengeAsync(context, cancellationToken), null, null);
	}
}
