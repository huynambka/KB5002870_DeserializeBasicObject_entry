using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class IdentityHelper
{
	internal static string GetUserPrincipalName()
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null || !((IIdentity)val).IsAuthenticated)
		{
			throw new UnauthorizedAccessException("Unable to get UserPrincipalName. Current user unauthorized.");
		}
		Claim val2 = ((IEnumerable<Claim>)val.Claims).FirstOrDefault((Claim p) => SPClaimTypes.Equals(SPClaimTypes.UserPrincipalName, p.ClaimType));
		if (val2 == null)
		{
			throw new UnauthorizedAccessException("UserPrincipalName claim cannot be found");
		}
		return val2.Value;
	}

	internal static string GetAuthenticationRealm()
	{
		string empty = string.Empty;
		if (string.IsNullOrEmpty(empty))
		{
			throw new ArgumentNullException("AuthenticationRealm cannot be empty");
		}
		ULS.SendTraceTag(25041101u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Authentication realm = {0}", empty);
		return empty;
	}

	internal static bool IsRegularIntranetUser(out bool isRegularIntranetUser)
	{
		bool result = false;
		isRegularIntranetUser = false;
		return result;
	}

	internal static bool IsAppOnlyQuery()
	{
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (current != null)
		{
			return current.IsAppOnlyRequest;
		}
		return false;
	}

	internal static string GetSerializedClaimSet()
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		ClaimsIdentity val = (ClaimsIdentity)((identity is ClaimsIdentity) ? identity : null);
		if (val == null)
		{
			ULS.SendTraceTag(25700440u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "GetSerializedClaimSet: Null Claims Identity.");
			return string.Empty;
		}
		return ExternalUtils.SerializeClaimSet(val.Claims);
	}
}
