using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPIssuerNameRegistry
{
	internal static IssuerNameRegistry LocalIssuerNameRegistry => (IssuerNameRegistry)(object)new SPLocalIssuerNameRegistry();

	internal static IssuerNameRegistry LoginIssuerNameRegistry => (IssuerNameRegistry)(object)new SPLoginIssuerNameRegistry();

	internal static IssuerNameRegistry TrustedSecurityTokenServiceIssuerNameRegistry => (IssuerNameRegistry)(object)new SPTrustedSecurityTokenServiceNameRegistery();

	internal static IssuerNameRegistry ServiceIssuerNameRegistry => (IssuerNameRegistry)(object)new SPServiceIssuerNameRegistry();
}
