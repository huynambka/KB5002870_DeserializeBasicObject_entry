using System;
using System.IdentityModel.Tokens;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPProofTokenCacheItem
{
	public string ProofTokenString { get; private set; }

	internal SymmetricSecurityKey SecurityKey { get; private set; }

	public DateTime Expiry { get; private set; }

	internal Guid IssuanceCorrelationId { get; private set; }

	private SPProofTokenCacheItem()
	{
	}

	public static SPProofTokenCacheItem Create(string proofTokenValue, SymmetricSecurityKey securityKey, DateTime expiry)
	{
		if (string.IsNullOrWhiteSpace(proofTokenValue))
		{
			throw new ArgumentNullException("proofTokenValue");
		}
		if (securityKey == null)
		{
			throw new ArgumentNullException("securityKey");
		}
		if (expiry < DateTime.UtcNow)
		{
			ULS.SendTraceTag(18116634u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIdentityProofTokenManager: Expiry date is less than current time. Expiry:{0} CurrentDateTime:{1}", new object[2]
			{
				DateTime.UtcNow.ToString(),
				expiry.ToString()
			});
		}
		SPProofTokenCacheItem sPProofTokenCacheItem = new SPProofTokenCacheItem();
		sPProofTokenCacheItem.ProofTokenString = proofTokenValue;
		sPProofTokenCacheItem.SecurityKey = securityKey;
		sPProofTokenCacheItem.Expiry = expiry;
		sPProofTokenCacheItem.IssuanceCorrelationId = ULS.CorrelationGetVisibleID();
		return sPProofTokenCacheItem;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		stringBuilder.AppendFormat("Issuance correlation id: '{0}'", IssuanceCorrelationId);
		stringBuilder.Append(",");
		stringBuilder.AppendFormat("Expiry: '{0}'", Expiry);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
