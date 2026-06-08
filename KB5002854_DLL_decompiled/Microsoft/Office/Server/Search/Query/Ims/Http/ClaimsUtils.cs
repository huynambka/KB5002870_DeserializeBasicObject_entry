using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.Ceres.Common.Utils;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Auth;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class ClaimsUtils
{
	private const string IdentityProvider3S = "3S";

	private const string PuidClaimSuffix = "@live.com";

	internal static Guid AddUnifiedGroupIdClaimsToIdentityKillSwitch = new Guid("E1DFF8A2-CC75-4568-B7BF-6ECFA7AE42B4");

	internal static Guid AddIdentityProviderClaimKillswitch = new Guid("FE5BF75B-0089-4694-9622-A57A62D0E39C");

	public static bool AllowHeartbeatTenantPassthrough()
	{
		return Flighting.IsFeatureEnabled("TWSAllowHeartbeatTenantPassthrough", TimeSpan.FromMinutes(5.0));
	}

	public static void VerifyPartitionId(HttpListenerContextBase context, Guid partitionId, SearchScope searchScope)
	{
		bool flag = context.Request.Headers.AllKeys.Contains("X-SP-TokenType") && context.Request.Headers.GetValues("X-SP-TokenType").FirstOrDefault() == "EVO";
		bool flag2 = AllowHeartbeatTenantPassthrough() && searchScope.PartitionId == Constants.HeartbeatTenant;
		if (partitionId != searchScope.PartitionId && !flag2 && flag)
		{
			if (partitionId != Guid.Empty)
			{
				throw AuthException.WithLoggableMessage((AuthenticationFailureReason)5, $"Query partition ID {partitionId} does not match authenticated tenant {searchScope.PartitionId}].", (Exception)null);
			}
			ULS.SendTraceTag(25809804u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Got empty partitionid in query for authenticated tenant {0}", searchScope.PartitionId);
		}
	}

	public static IPrincipal GetClaimsPrincipal(IList<Claim> claims, SecurityToken bootstrapToken)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ClaimsIdentity val = new ClaimsIdentity();
		val.Claims.AddRange((IEnumerable<Claim>)claims);
		val.BootstrapToken = bootstrapToken;
		val.NameClaimType = SPClaimTypes.UserIdentifier;
		return (IPrincipal)new ClaimsPrincipal((IEnumerable<IClaimsIdentity>)(object)new ClaimsIdentity[1] { val });
	}

	public static SecurityToken GetBootstrapToken(string rawToken)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(rawToken) && !SPKillSwitch.IsActivated(KillSwitches.BootstrapTokenClaimsIdentity, "19/3/2018", "BootstrapTokenClaimsIdentity"))
		{
			return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).ReadToken(rawToken);
		}
		return null;
	}

	public static SecurityToken GetBootstrapToken(IPrincipal principal, string rawToken)
	{
		if (!SPKillSwitch.IsActivated(KillSwitches.BootstrapTokenClaimsIdentity, "19/3/2018", "BootstrapTokenClaimsIdentity"))
		{
			ClaimsPrincipal val = (ClaimsPrincipal)((principal is ClaimsPrincipal) ? principal : null);
			if (val != null && val.Identities.Count > 0)
			{
				return ((IEnumerable<IClaimsIdentity>)val.Identities).First().BootstrapToken;
			}
			return GetBootstrapToken(rawToken);
		}
		return null;
	}

	public static SecurityToken GetBootstrapToken(IPrincipal principal)
	{
		return GetBootstrapToken(principal, string.Empty);
	}

	public static IPrincipal SetPrincipal(IPrincipal principal)
	{
		Thread.CurrentPrincipal = principal;
		return principal;
	}

	public static IList<Claim> GetUserIdentityClaims(AuthenticatedUser authenticatedUser)
	{
		List<Claim> list = new List<Claim>();
		list.Add(CreatePuidClaim(authenticatedUser.Puid, "Forms:membership"));
		list.Add(CreatePuidClaim(authenticatedUser.Puid, "ClaimProvider:Tenant"));
		return list;
	}

	private static void AddIdentityProviderClaim(List<Claim> claims)
	{
		if (!SPKillSwitch.IsActivated(AddIdentityProviderClaimKillswitch, "2017-11-14", "AddIdentityProviderClaimKillswitch"))
		{
			claims.Add(Create3SIdentityProviderClaim());
		}
	}

	public static IList<Claim> GetGroupIdClaims(IEnumerable<string> groupIdClaims)
	{
		List<Claim> list = new List<Claim>();
		list.AddRange(CreateGroupObjectIdClaims(groupIdClaims));
		if (!SPKillSwitch.IsActivated(AddUnifiedGroupIdClaimsToIdentityKillSwitch, "2017-10-02", "AddUnifiedGroupIdClaimsToIdentityKillSwitch"))
		{
			list.AddRange(CreateUnifiedGroupIdClaims(groupIdClaims));
		}
		return list;
	}

	private static IEnumerable<Claim> CreateUnifiedGroupIdClaims(IEnumerable<string> groupIds)
	{
		return groupIds.Select((Func<string, Claim>)((string id) => new Claim(SPClaimTypes.ModernGroupClaimType, id, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "ClaimProvider:federateddirectoryclaimprovider")));
	}

	private static IEnumerable<Claim> CreateGroupObjectIdClaims(IEnumerable<string> groupIds)
	{
		return groupIds.Select((Func<string, Claim>)((string id) => new Claim(SPClaimTypes.GroupObjectId, id, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "ClaimProvider:Tenant")));
	}

	public static Claim CreatePartitionIdClaim(Guid partitionId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		return new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", string.Format(CultureInfo.InvariantCulture, "spo-grid-all-users/{0}", new object[1] { partitionId }), "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "Forms:rolemanager");
	}

	public static Claim CreatePuidClaim(string puid, string originalIssuer)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (puid.IndexOf("@") < 0)
		{
			puid += "@live.com";
		}
		return new Claim(SPClaimTypes.ProviderUserKey, puid, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", originalIssuer);
	}

	public static Claim Create3SIdentityProviderClaim()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new Claim(SPClaimTypes.IdentityProvider, "3S", "http://www.w3.org/2001/XMLSchema#string", "searchinternal");
	}

	public static Claim CreateSPIdentityProviderClaim()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new Claim(SPClaimTypes.IdentityProvider, "SharePoint", "http://www.w3.org/2001/XMLSchema#string", "searchinternal");
	}

	public static Claim CreateEveryoneClaim()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		return new Claim("http://sharepoint.microsoft.com/claims/2009/08/isauthenticated", "true", "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "SecurityTokenService");
	}

	public static List<Claim> GetHeartbeatIdentityClaims()
	{
		Claim item = CreatePartitionIdClaim(Constants.HeartbeatTenant);
		Claim item2 = CreateEveryoneClaim();
		List<Claim> list = new List<Claim>();
		list.Add(item);
		list.Add(item2);
		List<Claim> list2 = list;
		AddIdentityProviderClaim(list2);
		return list2;
	}

	public static void SetAuthenticatedPrincipal(IPrincipal principal)
	{
		Thread.CurrentPrincipal = principal;
		if (HttpContext.Current != null)
		{
			HttpContext.Current.User = principal;
		}
	}
}
