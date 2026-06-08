using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001AFB RID: 6907
	internal static class SPClaimsIdentityExtensionMethods
	{
		// Token: 0x060112F4 RID: 70388 RVA: 0x006AA7CC File Offset: 0x006A89CC
		public static string GetUniqueIssuerName(this IClaimsIdentity identity)
		{
			string text = null;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (Claim claim in identity.Claims)
			{
				hashSet.Add(claim.Issuer);
			}
			if (hashSet.Count == 1)
			{
				text = hashSet.ElementAt<string>(0);
			}
			return text;
		}
	}
}
