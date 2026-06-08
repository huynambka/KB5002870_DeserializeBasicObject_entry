using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class DirectoryAccess : IDisposable
{
	private const string claimsAuthRoleProviderPrefix = "c:";

	private const string claimsAuthMembershipProviderPrefix = "i:";

	private static string federatedDirectoryClaimProviderIssuerName;

	private readonly SPClaimProviderManager claimProviderManager = SPClaimProviderManager.Local;

	private static string securityTokenServiceIssuerName;

	internal static string FederatedDirectoryClaimProviderIssuerName
	{
		get
		{
			if (federatedDirectoryClaimProviderIssuerName == null)
			{
				federatedDirectoryClaimProviderIssuerName = SPOriginalIssuers.Format((SPOriginalIssuerType)99, "federateddirectoryclaimprovider");
			}
			return federatedDirectoryClaimProviderIssuerName;
		}
	}

	internal static string SecurityTokenServiceIssuerName
	{
		get
		{
			if (securityTokenServiceIssuerName == null)
			{
				securityTokenServiceIssuerName = SPOriginalIssuers.Format((SPOriginalIssuerType)115, string.Empty);
			}
			return securityTokenServiceIssuerName;
		}
	}

	internal abstract void Open(string siteUrl);

	internal abstract Guid GetUserId(string principalName);

	internal abstract IEnumerable<Guid> GetMembership(string principalName);

	internal bool IsFederatedDirectoryUserId(Claim claim)
	{
		if (claim != null && FederatedDirectoryClaimProviderIssuerName.Equals(claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase))
		{
			return SPClaimTypes.FederatedDirectoryUserId.Equals(claim.ClaimType, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static Claim ModernGroupClaim(Guid groupId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		return new Claim(SPClaimTypes.ModernGroupClaimType, groupId.ToString(), "http://www.w3.org/2001/XMLSchema#string", SecurityTokenServiceIssuerName, FederatedDirectoryClaimProviderIssuerName);
	}

	internal SPClaim TryDecodeClaim(string principalName)
	{
		if (string.IsNullOrEmpty(principalName))
		{
			return null;
		}
		if (principalName.StartsWith("c:", StringComparison.OrdinalIgnoreCase))
		{
			return TryDecodeFormsSuffix(principalName.Substring("c:".Length));
		}
		if (principalName.StartsWith("i:", StringComparison.OrdinalIgnoreCase))
		{
			return TryDecodeFormsSuffix(principalName.Substring("i:".Length));
		}
		return null;
	}

	internal SPClaim TryDecodeFormsSuffix(string principalName)
	{
		if (string.IsNullOrEmpty(principalName))
		{
			return null;
		}
		try
		{
			return claimProviderManager.DecodeClaimFromFormsSuffix(principalName);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal Guid GetDirectoryUserId(IIdentity userIdentity)
	{
		Guid guid = Guid.Empty;
		IClaimsIdentity val = (IClaimsIdentity)((userIdentity is IClaimsIdentity) ? userIdentity : null);
		if (val == null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(5595716u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "DirectoryAccess: User <name>{0}</name> doesn't have a claims identity", userIdentity);
			}
		}
		else
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				foreach (Claim claim in val.Claims)
				{
					ULS.SendTraceTag(5595717u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DirectoryAccess: Claim from identity: <name>{0}</name>", claim);
				}
			}
			foreach (Claim claim2 in val.Claims)
			{
				if (!IsFederatedDirectoryUserId(claim2))
				{
					continue;
				}
				Guid guid2 = new Guid(claim2.Value);
				if (Guid.Empty.Equals(guid2))
				{
					ULS.SendTraceTag(5595718u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DirectoryAccess: Invalid GUID in federated directory user ID claim: <name>{0}</name>", claim2);
				}
				else if (!Guid.Empty.Equals(guid))
				{
					if (!guid.Equals(guid2))
					{
						ULS.SendTraceTag(5595719u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DirectoryAccess: User <name>{0}</name> has multiple federated directory user IDs: <name>{1}</name> and <name>{2}</name>, ignoring last one.", userIdentity.Name, guid, guid2);
					}
				}
				else
				{
					guid = guid2;
					ULS.SendTraceTag(5595720u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "DirectoryAccess: Directory user ID: <name>{0}</name> from federated directory User ID claim", guid);
				}
			}
		}
		return guid;
	}

	internal IEnumerable<Guid> LookupMembership(string principalName)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		SPClaim val = TryDecodeClaim(principalName);
		if (val != null)
		{
			ULS.SendTraceTag(5595721u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DirectoryAccess: Detected claims encoded principal name <name>{0}</name>, decoded to <name>{1}</name>", principalName, val);
			principalName = val.Value;
		}
		else
		{
			val = TryDecodeFormsSuffix(principalName);
			if (val != null)
			{
				ULS.SendTraceTag(5595722u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "DirectoryAccess: Detected forms suffix encoded principal name <name>{0}</name>, decoded to <name>{1}</name>", principalName, val);
				principalName = val.Value;
			}
		}
		long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
		IEnumerable<Guid> membership = GetMembership(principalName);
		ULS.SendTraceTag(5595725u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "DirectoryAccess: establish session: {0} ms, lookup user: {1} ms, load groups: {2} ms", elapsedMilliseconds, elapsedMilliseconds2 - elapsedMilliseconds, stopwatch.ElapsedMilliseconds - elapsedMilliseconds2);
		return membership;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected abstract void Dispose(bool disposing);
}
