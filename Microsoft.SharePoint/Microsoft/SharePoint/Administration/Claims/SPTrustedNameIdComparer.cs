using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B9A RID: 7066
	internal static class SPTrustedNameIdComparer
	{
		// Token: 0x06011949 RID: 72009 RVA: 0x006D1DF8 File Offset: 0x006CFFF8
		public static bool Matches(string nameIdA, string nameIdB)
		{
			return nameIdA.Equals(nameIdB, StringComparison.Ordinal);
		}
	}
}
