using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.IdentityModel.Extensions;

internal static class IClaimsIdentityExtension
{
	private class ClaimEqualityComparer : IEqualityComparer<Claim>
	{
		public bool Equals(Claim x, Claim y)
		{
			if (x == null || y == null)
			{
				if (y == x)
				{
					return true;
				}
				return false;
			}
			if (string.Equals(x.ClaimType, y.ClaimType, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Value, y.Value, StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(x.ValueType, y.ValueType, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		public int GetHashCode(Claim claim)
		{
			return claim.ClaimType.GetHashCode() + claim.Value.GetHashCode() + claim.ValueType.GetHashCode();
		}
	}
}
