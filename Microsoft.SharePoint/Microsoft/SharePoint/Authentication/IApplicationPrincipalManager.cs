using System;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x020003A5 RID: 933
	internal interface IApplicationPrincipalManager
	{
		// Token: 0x06002CDA RID: 11482
		SPApplicationPrincipal CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters);

		// Token: 0x06002CDB RID: 11483
		SPApplicationPrincipal LookupApplicationPrincipal(string nameIdentifier);

		// Token: 0x06002CDC RID: 11484
		void DeleteApplicationPrincipal(string nameIdentifier);

		// Token: 0x06002CDD RID: 11485
		SPApplicationPrincipalConfiguration GetApplicationPrincipalConfiguration(string nameIdentifier);

		// Token: 0x06002CDE RID: 11486
		void SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration);
	}
}
