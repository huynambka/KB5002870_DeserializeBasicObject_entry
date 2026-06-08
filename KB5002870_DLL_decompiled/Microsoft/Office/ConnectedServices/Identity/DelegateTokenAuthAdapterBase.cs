using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

public class DelegateTokenAuthAdapterBase : IDelegateTokenAuthAdapter
{
	public BaseUser GetBaseUserFromContext(HttpContextBase context, out DelegateAuthResult result, Scope scope, DelegateAuthProvider authProvider, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All, IEnumerable<string> allowedAudiences = null)
	{
		throw new NotImplementedException();
	}

	public BaseUser GetBaseUserFromToken(string userToken, out DelegateAuthResult result, Scope scope, DelegateAuthProvider authProvider, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All, IEnumerable<string> allowedAudiences = null)
	{
		throw new NotImplementedException();
	}

	public BaseUser GetBaseUserFromToken(string userToken, out DelegateAuthResult result, Scope scope, string actorConfig, string actorToken, byte[] actorCertificate, DelegateAuthProvider authProvider, ScopeItemMatches scopeMatchRequirements = ScopeItemMatches.All, IEnumerable<string> allowedAudiences = null)
	{
		throw new NotImplementedException();
	}
}
