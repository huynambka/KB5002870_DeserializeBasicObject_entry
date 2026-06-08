using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IIdentityClaimsResolver
{
	byte[] GetIdentityKey(IEnumerable<Claim> claims);

	IEnumerable<Claim> GetIdentityClaims(byte[] key);
}
