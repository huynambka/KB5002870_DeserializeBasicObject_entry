using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security;

public interface IAuthenticationManager
{
	ClaimsPrincipal User { get; set; }

	AuthenticationResponseChallenge AuthenticationResponseChallenge { get; set; }

	AuthenticationResponseGrant AuthenticationResponseGrant { get; set; }

	AuthenticationResponseRevoke AuthenticationResponseRevoke { get; set; }

	IEnumerable<AuthenticationDescription> GetAuthenticationTypes();

	IEnumerable<AuthenticationDescription> GetAuthenticationTypes(Func<AuthenticationDescription, bool> predicate);

	Task<AuthenticateResult> AuthenticateAsync(string authenticationType);

	Task<IEnumerable<AuthenticateResult>> AuthenticateAsync(string[] authenticationTypes);

	void Challenge(AuthenticationProperties properties, params string[] authenticationTypes);

	void Challenge(params string[] authenticationTypes);

	void SignIn(AuthenticationProperties properties, params ClaimsIdentity[] identities);

	void SignIn(params ClaimsIdentity[] identities);

	void SignOut(AuthenticationProperties properties, params string[] authenticationTypes);

	void SignOut(params string[] authenticationTypes);
}
