using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPDummySessionSecurityToken : SessionSecurityToken
{
	internal SPDummySessionSecurityToken()
		: base(ClaimsPrincipal.AnonymousPrincipal)
	{
	}
}
