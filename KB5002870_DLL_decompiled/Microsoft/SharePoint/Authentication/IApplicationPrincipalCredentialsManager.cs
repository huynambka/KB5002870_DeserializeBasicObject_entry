using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication;

internal interface IApplicationPrincipalCredentialsManager
{
	void AddApplicationPrincipalCredential(string nameIdentifier, SPApplicationPrincipalCredential credential);

	IEnumerable<SPApplicationPrincipalCredentialReference> GetApplicationPrincipalCredentials(string nameIdentifier);

	void DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference);
}
