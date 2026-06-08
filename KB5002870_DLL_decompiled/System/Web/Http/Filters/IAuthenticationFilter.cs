using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Filters;

public interface IAuthenticationFilter : IFilter
{
	Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken);

	Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken);
}
