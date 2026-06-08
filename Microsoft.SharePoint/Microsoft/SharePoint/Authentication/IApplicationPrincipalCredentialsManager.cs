using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x020003B5 RID: 949
	internal interface IApplicationPrincipalCredentialsManager
	{
		// Token: 0x06002D55 RID: 11605
		void AddApplicationPrincipalCredential(string nameIdentifier, SPApplicationPrincipalCredential credential);

		// Token: 0x06002D56 RID: 11606
		IEnumerable<SPApplicationPrincipalCredentialReference> GetApplicationPrincipalCredentials(string nameIdentifier);

		// Token: 0x06002D57 RID: 11607
		void DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference);
	}
}
