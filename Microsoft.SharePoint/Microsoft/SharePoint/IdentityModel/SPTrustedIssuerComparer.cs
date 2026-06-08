using System;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B8F RID: 7055
	internal static class SPTrustedIssuerComparer
	{
		// Token: 0x06011908 RID: 71944 RVA: 0x006D0908 File Offset: 0x006CEB08
		public static bool Matches(string issuerA, string issuerB)
		{
			if (issuerA == "*" || issuerB == "*")
			{
				return true;
			}
			if (issuerA == null || issuerB == null)
			{
				return issuerA == null && issuerB == null;
			}
			if (issuerA.EndsWith("*", StringComparison.Ordinal) || issuerB.EndsWith("*", StringComparison.Ordinal))
			{
				int num;
				if (issuerA.EndsWith("*", StringComparison.Ordinal) && issuerB.EndsWith("*", StringComparison.Ordinal))
				{
					num = Math.Min(issuerA.Length, issuerB.Length) - 1;
				}
				else if (issuerA.EndsWith("*", StringComparison.Ordinal))
				{
					num = issuerA.Length - 1;
				}
				else
				{
					num = issuerB.Length - 1;
				}
				return 0 == string.Compare(issuerA, 0, issuerB, 0, num, StringComparison.Ordinal);
			}
			return StringComparer.Ordinal.Equals(issuerA, issuerB);
		}

		// Token: 0x06011909 RID: 71945 RVA: 0x006D09CC File Offset: 0x006CEBCC
		public static bool MatchesWildCardAnyWhere(string issuerA, string issuerB)
		{
			if (issuerA == "*" || issuerB == "*")
			{
				return true;
			}
			if (issuerA == null || issuerB == null)
			{
				return issuerA == null && issuerB == null;
			}
			int num = issuerA.IndexOf("*", StringComparison.Ordinal);
			int num2 = issuerB.IndexOf("*", StringComparison.Ordinal);
			if (-1 != num || -1 != num2)
			{
				int num3 = issuerA.Length - num - 1;
				int num4 = issuerB.Length - num2 - 1;
				int num5;
				int num6;
				if (-1 != num && -1 != num2)
				{
					num5 = Math.Min(num, num2);
					num6 = Math.Min(num3, num4);
				}
				else if (-1 != num)
				{
					num5 = num;
					num6 = num3;
				}
				else
				{
					num5 = num2;
					num6 = num4;
				}
				bool flag = 0 == string.Compare(issuerA, 0, issuerB, 0, num5, StringComparison.Ordinal);
				return flag & (0 == string.Compare(issuerA, issuerA.Length - num6, issuerB, issuerB.Length - num6, num6, StringComparison.Ordinal));
			}
			return StringComparer.Ordinal.Equals(issuerA, issuerB);
		}
	}
}
