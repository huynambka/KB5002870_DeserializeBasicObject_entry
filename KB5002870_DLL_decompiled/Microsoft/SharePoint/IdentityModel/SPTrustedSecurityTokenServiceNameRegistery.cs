using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPTrustedSecurityTokenServiceNameRegistery : SPTrustedIssuerNameRegistry<SPTrustedSecurityTokenService>
{
	public SPTrustedSecurityTokenServiceNameRegistery()
		: base((SPTrustedProviderCollection<SPTrustedSecurityTokenService>)SPSecurityTokenServiceManager.LocalOrThrow.TrustedSecurityTokenServices)
	{
	}
}
