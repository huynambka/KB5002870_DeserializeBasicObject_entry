using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE3 RID: 3043
	internal static class SPRUMConstants
	{
		// Token: 0x0400499B RID: 18843
		internal const string RUMUsageProviderName = "RUMUsage";

		// Token: 0x0400499C RID: 18844
		internal static List<string> TeamNames = new List<string> { "Global" };

		// Token: 0x0400499D RID: 18845
		internal static Dictionary<uint, List<RUMColl>> TsNames = new Dictionary<uint, List<RUMColl>> { 
		{
			0U,
			new List<RUMColl>
			{
				new RUMColl("NavigationStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("UnloadEventStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("UnloadEventEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("FetchStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("RedirectStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("RedirectEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("DomainLookupStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("DomainLookupEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ConnectStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("SecureConnectStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ConnectEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("RequestStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ResponseStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ResponseEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("DomLoading", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("DomLoadEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("LoadEventStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("LoadEventEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("TTLBFirst", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("TTLBLast", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("DownloadStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ParseDeltaStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ParseDeltaEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("GCStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("GCEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("CSSStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("CSSEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("InnerHTMLStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ScriptLoaderStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ScriptLoaderEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("AnimationStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("AnimationEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("PageTransitionType", SqlDbType.Int, 0, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseIntOrDefaultValue)),
				new RUMColl("ClientPLT", SqlDbType.Int, 0, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseIntOrDefaultValue)),
				new RUMColl("ParallelDownloadStart", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue)),
				new RUMColl("ParallelDownloadEnd", SqlDbType.BigInt, 0UL, new RUMColl.TryParseTypeOrDefaultValue(RUMUsageProvider.TryParseULongOrDefaultValue))
			}
		} };
	}
}
