using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B48 RID: 6984
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPIdentityClaimMapper
	{
		// Token: 0x0601162C RID: 71212
		public abstract Claim GetMappedIdentityClaim(Uri context, IEnumerable<Claim> identityClaims);
	}
}
