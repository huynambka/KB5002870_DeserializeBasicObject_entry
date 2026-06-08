using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Security;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserProfileIdentityClaimMapper : SPIdentityClaimMapper
{
	internal enum ConnectedAccountUserType
	{
		All = 3,
		Guest = 2,
		Internal = 1,
		None = 0
	}

	internal const string LiveDotComPuidSuffix = "@live.com";

	public override Claim GetMappedIdentityClaim(Uri context, IEnumerable<Claim> identityClaims)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetSingleUserProfileFromClaimsList(UserProfileManager upManager, IEnumerable<Claim> identityClaims, SPServiceContext context = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
