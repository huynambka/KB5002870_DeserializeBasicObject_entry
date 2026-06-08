using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000379 RID: 889
	internal interface ISecurityTokenServiceDiscoveryProvider
	{
		// Token: 0x06002A6E RID: 10862
		SPSecurityTokenServiceConnectionInformation DiscoverSecurityTokenService(string homeRealm);
	}
}
