using System;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B93 RID: 7059
	internal sealed class SPTrustedSecurityTokenServiceNameRegistery : SPTrustedIssuerNameRegistry<SPTrustedSecurityTokenService>
	{
		// Token: 0x06011910 RID: 71952 RVA: 0x006D0C60 File Offset: 0x006CEE60
		public SPTrustedSecurityTokenServiceNameRegistery()
			: base(SPSecurityTokenServiceManager.LocalOrThrow.TrustedSecurityTokenServices)
		{
		}
	}
}
