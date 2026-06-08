using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

public interface IPeople
{
	PrincipalInfo[] ResolvePrincipals(string[] principalKeys, SPPrincipalType principalType, bool addToUserInfoList);

	PrincipalInfo[] SearchPrincipals(string searchText, int maxResults, SPPrincipalType principalType);
}
