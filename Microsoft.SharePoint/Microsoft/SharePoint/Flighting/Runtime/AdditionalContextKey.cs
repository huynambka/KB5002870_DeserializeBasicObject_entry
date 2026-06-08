using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AA4 RID: 6820
	internal static class AdditionalContextKey
	{
		// Token: 0x06011093 RID: 69779 RVA: 0x00697C31 File Offset: 0x00695E31
		public static string GetVariantName(string keyName)
		{
			if (AdditionalContextKey.KeyToVariantMap.ContainsKey(keyName))
			{
				return AdditionalContextKey.KeyToVariantMap[keyName];
			}
			return keyName;
		}

		// Token: 0x0400AEB8 RID: 44728
		public const string CompanyId = "CompanyId";

		// Token: 0x0400AEB9 RID: 44729
		private static Dictionary<string, string> KeyToVariantMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "CompanyId", "tenant" } };
	}
}
