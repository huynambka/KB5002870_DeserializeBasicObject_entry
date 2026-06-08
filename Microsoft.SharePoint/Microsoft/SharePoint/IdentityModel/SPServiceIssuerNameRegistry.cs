using System;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B92 RID: 7058
	internal sealed class SPServiceIssuerNameRegistry : SPTrustedIssuerNameRegistry<SPTrustedAccessProvider>
	{
		// Token: 0x0601190F RID: 71951 RVA: 0x006D0C4E File Offset: 0x006CEE4E
		public SPServiceIssuerNameRegistry()
			: base(SPSecurityTokenServiceManager.LocalOrThrow.TrustedAccessProviders)
		{
		}
	}
}
