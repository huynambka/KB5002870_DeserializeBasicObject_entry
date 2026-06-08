using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPLoginIssuerNameRegistry : SPTrustedIssuerNameRegistry<SPTrustedLoginProvider>
{
	public SPLoginIssuerNameRegistry()
		: base((SPTrustedProviderCollection<SPTrustedLoginProvider>)SPSecurityTokenServiceManager.LocalOrThrow.TrustedLoginProviders)
	{
	}
}
