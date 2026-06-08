using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class ClaimsHelper
{
	internal const string SystemAccountNameProperty = "SystemAccountName";

	private static string[] systemAccountNames = new string[0];

	internal static bool ContainsCommonClaims(IList<SecureStoreServiceClaim> claimsFirst, IList<SecureStoreServiceClaim> claimsSecond)
	{
		IList<SecureStoreServiceClaim> list;
		IList<SecureStoreServiceClaim> list2;
		if (claimsFirst.Count > claimsSecond.Count)
		{
			list = claimsSecond;
			list2 = claimsFirst;
		}
		else
		{
			list = claimsFirst;
			list2 = claimsSecond;
		}
		Dictionary<string, SecureStoreServiceClaim> dictionary = new Dictionary<string, SecureStoreServiceClaim>(list.Count);
		foreach (SecureStoreServiceClaim item in list)
		{
			string encodedString = item.GetEncodedString(null);
			dictionary[encodedString] = item;
		}
		foreach (SecureStoreServiceClaim item2 in list2)
		{
			string encodedString2 = item2.GetEncodedString(null);
			if (dictionary.TryGetValue(encodedString2, out var value) && SecureStoreServiceClaim.Compare(value, item2))
			{
				return true;
			}
		}
		return false;
	}

	internal static void InitializeSystemAccountNames()
	{
		SPFarm local = SPFarm.Local;
		if (((SPPersistedObject)local).Properties.ContainsKey("SystemAccountName") && ((SPPersistedObject)local).Properties["SystemAccountName"] != null)
		{
			string text = ((SPPersistedObject)local).Properties["SystemAccountName"].ToString();
			ULS.SendTraceTag(2433546u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "System account names list is being initialized to : '" + text + "'");
			systemAccountNames = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		}
		else
		{
			ULS.SendTraceTag(2433547u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "System account names property not set");
		}
	}

	internal static bool CheckForSystemClaims(IClaimsIdentity claimsIdentity)
	{
		Claim singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.UserLogonName);
		bool result = singleClaim != null && systemAccountNames.Contains(singleClaim.Value, StringComparer.OrdinalIgnoreCase);
		ULS.SendTraceTag(2433548u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "System claim found = '" + result + "'");
		return result;
	}

	internal static Claim GetSingleClaim(this ClaimCollection self, string claimType)
	{
		Claim result = null;
		if (claimType == null)
		{
			throw new ArgumentNullException("claimType");
		}
		IEnumerable<Claim> source = ((IEnumerable<Claim>)self).Where((Claim claim) => string.Equals(claim.ClaimType, claimType));
		int num = source.Count();
		if (num > 0)
		{
			result = source.ElementAt(0);
		}
		return result;
	}

	internal static bool IsSystemOnlyClaim(IList<SecureStoreServiceClaim> claims)
	{
		if (claims.Count == 1)
		{
			return SecureStoreServiceClaim.IsSystemClaim(claims[0]);
		}
		return false;
	}
}
