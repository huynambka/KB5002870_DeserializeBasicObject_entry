using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D7F RID: 11647
	internal class ReplacementTokens
	{
		// Token: 0x0601C3A5 RID: 115621 RVA: 0x0099EAAE File Offset: 0x0099CCAE
		internal static string MakeTokenString(string token)
		{
			return "_" + token + "_";
		}

		// Token: 0x04017850 RID: 96336
		public const string StorageKey = "WPID";

		// Token: 0x04017851 RID: 96337
		public const string WebPartQualifierID = "WPQ";

		// Token: 0x04017852 RID: 96338
		public const string WebPartResourcePath = "WPR";

		// Token: 0x04017853 RID: 96339
		public const string WebPartServerRelativeResourcePath = "WPSRR";

		// Token: 0x04017854 RID: 96340
		public const string LogonUser = "LogonUser";

		// Token: 0x04017855 RID: 96341
		public const string WebLocaleId = "WebLocaleId";

		// Token: 0x04017856 RID: 96342
		internal const string ReplacementTokensPrefix = "_";

		// Token: 0x02002D80 RID: 11648
		internal interface ITokenLookup
		{
			// Token: 0x0601C3A7 RID: 115623
			bool LookupToken(string token, out string value);
		}
	}
}
