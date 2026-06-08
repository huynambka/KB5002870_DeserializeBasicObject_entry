using System;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B91 RID: 7057
	internal sealed class SPLoginIssuerNameRegistry : SPTrustedIssuerNameRegistry<SPTrustedLoginProvider>
	{
		// Token: 0x0601190E RID: 71950 RVA: 0x006D0C3C File Offset: 0x006CEE3C
		public SPLoginIssuerNameRegistry()
			: base(SPSecurityTokenServiceManager.LocalOrThrow.TrustedLoginProviders)
		{
		}
	}
}
