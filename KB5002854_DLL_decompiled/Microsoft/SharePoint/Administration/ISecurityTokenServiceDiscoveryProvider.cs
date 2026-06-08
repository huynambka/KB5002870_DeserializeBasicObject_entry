namespace Microsoft.SharePoint.Administration;

internal interface ISecurityTokenServiceDiscoveryProvider
{
	SPSecurityTokenServiceConnectionInformation DiscoverSecurityTokenService(string homeRealm);
}
