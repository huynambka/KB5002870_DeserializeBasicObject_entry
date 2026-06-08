using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal abstract class SPPrincipalResolver
{
	public abstract string Information { get; }

	public abstract bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources);

	public abstract SPPrincipalInfo ResolvePrincipal(string input, bool inputIsEmailOnly, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer);

	public abstract List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount);
}
