using System.Net.Http.Headers;
using System.Security.Principal;

namespace Microsoft.Office.Server.Search.Query.Chameleon.Authentication;

public interface IBearerAuthenticationProvider
{
	IPrincipal Authenticate(AuthenticationHeaderValue authHeaderValue);
}
