using System;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPTrustedIssuerComparer
{
	public static bool Matches(string issuerA, string issuerB)
	{
		if (issuerA == "*" || issuerB == "*")
		{
			return true;
		}
		if (issuerA == null || issuerB == null)
		{
			if (issuerA == null)
			{
				return issuerB == null;
			}
			return false;
		}
		if (issuerA.EndsWith("*", StringComparison.Ordinal) || issuerB.EndsWith("*", StringComparison.Ordinal))
		{
			int length = ((issuerA.EndsWith("*", StringComparison.Ordinal) && issuerB.EndsWith("*", StringComparison.Ordinal)) ? (Math.Min(issuerA.Length, issuerB.Length) - 1) : ((!issuerA.EndsWith("*", StringComparison.Ordinal)) ? (issuerB.Length - 1) : (issuerA.Length - 1)));
			return 0 == string.Compare(issuerA, 0, issuerB, 0, length, StringComparison.Ordinal);
		}
		return StringComparer.Ordinal.Equals(issuerA, issuerB);
	}

	public static bool MatchesWildCardAnyWhere(string issuerA, string issuerB)
	{
		if (issuerA == "*" || issuerB == "*")
		{
			return true;
		}
		if (issuerA == null || issuerB == null)
		{
			if (issuerA == null)
			{
				return issuerB == null;
			}
			return false;
		}
		int num = issuerA.IndexOf("*", StringComparison.Ordinal);
		int num2 = issuerB.IndexOf("*", StringComparison.Ordinal);
		if (-1 != num || -1 != num2)
		{
			int num3 = issuerA.Length - num - 1;
			int num4 = issuerB.Length - num2 - 1;
			int length;
			int num5;
			if (-1 != num && -1 != num2)
			{
				length = Math.Min(num, num2);
				num5 = Math.Min(num3, num4);
			}
			else if (-1 != num)
			{
				length = num;
				num5 = num3;
			}
			else
			{
				length = num2;
				num5 = num4;
			}
			bool flag = 0 == string.Compare(issuerA, 0, issuerB, 0, length, StringComparison.Ordinal);
			return flag & (0 == string.Compare(issuerA, issuerA.Length - num5, issuerB, issuerB.Length - num5, num5, StringComparison.Ordinal));
		}
		return StringComparer.Ordinal.Equals(issuerA, issuerB);
	}
}
