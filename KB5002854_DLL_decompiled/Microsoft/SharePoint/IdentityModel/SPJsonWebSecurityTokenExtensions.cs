using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IdentityModel.Tokens;
using System.Linq;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPJsonWebSecurityTokenExtensions
{
	public static JsonWebTokenClaim GetSingleClaim(this ReadOnlyCollection<JsonWebTokenClaim> self, string claimType)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		if (string.IsNullOrWhiteSpace(claimType))
		{
			throw new ArgumentException(null, "claimType");
		}
		JsonWebTokenClaim val = null;
		IEnumerable<JsonWebTokenClaim> source = self.Where((JsonWebTokenClaim claim) => string.Equals(claim.ClaimType, claimType));
		return source.FirstOrDefault();
	}

	public static void LogDump(this JsonWebSecurityToken self)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (!ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100))
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("Dumping Security Token", (TraceSeverity)100, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ULS.SendTraceTag(1676611u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPSecurityTokenExtensions: Audience:{0}.", new object[1] { self.Audience });
			ULS.SendTraceTag(1676612u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPSecurityTokenExtensions: Not Valid Before:{0}, Valid To:{1}.", new object[2]
			{
				((SecurityToken)(object)self).ValidFrom.ToUniversalTime(),
				((SecurityToken)(object)self).ValidTo.ToUniversalTime()
			});
			ULS.SendTraceTag(1676613u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPSecurityTokenExtensions: Issuer:{0}.", new object[1] { self.Issuer });
			foreach (JsonWebTokenClaim claim in self.Claims)
			{
				ULS.SendTraceTag(1676614u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPSecurityTokenExtensions: Claim['{0}':'{1}'].", new object[2] { claim.ClaimType, claim.Value });
			}
			if (self.ActorToken != null)
			{
				self.ActorToken.LogDump();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
