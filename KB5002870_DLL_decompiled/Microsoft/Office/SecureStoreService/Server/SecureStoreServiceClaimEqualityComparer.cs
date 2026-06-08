using System.Collections.Generic;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SecureStoreServiceClaimEqualityComparer : IEqualityComparer<SecureStoreServiceClaim>
{
	public bool Equals(SecureStoreServiceClaim x, SecureStoreServiceClaim y)
	{
		return SecureStoreServiceClaim.Compare(x, y);
	}

	public int GetHashCode(SecureStoreServiceClaim obj)
	{
		return obj?.GetEncodedString(null).GetHashCode() ?? (-1);
	}
}
