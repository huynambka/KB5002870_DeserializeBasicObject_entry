using Microsoft.IdentityModel.Claims;

namespace Microsoft.Office.Server.Search.ContentProcessing.Util;

public interface IContentPushHelperSPCompactClaimEncoder
{
	string EncodeSPCompactClaim(Claim claim);
}
