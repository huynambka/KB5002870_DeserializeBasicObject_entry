using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPServiceIssuerNameRegistry : SPTrustedIssuerNameRegistry<SPTrustedAccessProvider>
{
	public SPServiceIssuerNameRegistry()
		: base((SPTrustedProviderCollection<SPTrustedAccessProvider>)SPSecurityTokenServiceManager.LocalOrThrow.TrustedAccessProviders)
	{
	}
}
