using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPSymmetricKeyStore : ISPSymmetricKeyStore
{
	private static readonly Guid s_HashSeed = new Guid("8e2b27be-3570-4b25-be19-34a189c92399");

	public byte[] GetKeyForHashedProofToken(IDictionary<string, string> header, IDictionary<string, string> payload)
	{
		byte[] result = null;
		string value3;
		if (!header.TryGetValue("alg", out var value) || !string.Equals(value, "HS256") || !payload.TryGetValue("ver", out var value2) || !string.Equals(value2, SPServerToServerProtocolConstants.HashedProofToken, StringComparison.OrdinalIgnoreCase))
		{
			result = null;
		}
		else if (payload.TryGetValue(SPServerToServerProtocolConstants.SiteIdClaimType, out value3))
		{
			Guid result2;
			bool flag = Guid.TryParse(value3, out result2);
			if (!flag)
			{
				string input = SPHttpUtility.Base64UrlDecode(value3);
				flag = Guid.TryParse(input, out result2);
			}
			if (flag && result2 != Guid.Empty)
			{
				result = GetSPSiteKey(result2);
			}
			else
			{
				ULS.SendTraceTag(539092876u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "[SPSymmetricKeyStore] Failed to parse site id claim in the hashed proof token. Value: '{0}'.", new object[1] { value3 });
			}
		}
		else
		{
			ULS.SendTraceTag(539092877u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "[SPSymmetricKeyStore] There is no site id claim in the hashed proof token.");
		}
		return result;
	}

	public byte[] GetSPSiteKey(Guid siteId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException("Empty site id", "siteId");
		}
		byte[] array = null;
		try
		{
			SPSite val = new SPSite(siteId);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					return val2.GenerateHashByteArray(siteId.ToByteArray(), s_HashSeed, (DateTime?)null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(539100371u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "[SPSymmetricKeyStore] Failed to fetch site key for site '{0}'. Error message: '{1}'", new object[2] { siteId, ex.Message });
			throw;
		}
	}
}
