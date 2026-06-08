using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D42 RID: 7490
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IIdentityClaimsResolver
	{
		// Token: 0x060128A6 RID: 75942
		byte[] GetIdentityKey(IEnumerable<Claim> claims);

		// Token: 0x060128A7 RID: 75943
		IEnumerable<Claim> GetIdentityClaims(byte[] key);
	}
}
