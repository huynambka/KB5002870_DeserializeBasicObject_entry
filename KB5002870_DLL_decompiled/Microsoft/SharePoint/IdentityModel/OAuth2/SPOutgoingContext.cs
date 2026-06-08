using Microsoft.SharePoint.ApplicationServices;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

internal class SPOutgoingContext
{
	public string ScpClaim;

	public string RoleClaim;

	public string ClientAppId;

	public SPIncomingOAuthIdentityType IdentityType;

	public string IPAddress;
}
