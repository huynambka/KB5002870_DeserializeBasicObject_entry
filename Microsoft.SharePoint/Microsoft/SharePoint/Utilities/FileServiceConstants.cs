using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FBB RID: 8123
	internal class FileServiceConstants
	{
		// Token: 0x0400D1CE RID: 53710
		internal const int SizeOfGuid = 16;

		// Token: 0x0400D1CF RID: 53711
		internal const int ItemIdLength = 34;

		// Token: 0x0400D1D0 RID: 53712
		internal const int ItemIdPrefixLength = 2;

		// Token: 0x0400D1D1 RID: 53713
		internal const string ItemIdPrefix_V1 = "01";

		// Token: 0x0400D1D2 RID: 53714
		internal const string DriveCompositeIdPrefix = "b!";

		// Token: 0x0400D1D3 RID: 53715
		internal const string Base64EncodedUrlPrefix = "u!";

		// Token: 0x0400D1D4 RID: 53716
		internal const string V20 = "2.0";

		// Token: 0x0400D1D5 RID: 53717
		internal const string FileServiceV2UrlPathPartition = "v2.0";

		// Token: 0x0400D1D6 RID: 53718
		internal const string ApiEndPointWithV2UrlPathPartition = "/_api/v2.0/";

		// Token: 0x0400D1D7 RID: 53719
		internal const string ClientSvcEndPointWithV2UrlPathPartition = "/_vti_bin/client.svc/v2.0/";

		// Token: 0x0400D1D8 RID: 53720
		internal const string V21 = "2.1";

		// Token: 0x0400D1D9 RID: 53721
		internal const string FileServiceV21UrlPathPartition = "v2.1";

		// Token: 0x0400D1DA RID: 53722
		internal const string ApiEndPointWithV21UrlPathPartition = "/_api/v2.1/";

		// Token: 0x0400D1DB RID: 53723
		internal const string ClientSvcEndPointWithV21UrlPathPartition = "/_vti_bin/client.svc/v2.1/";

		// Token: 0x0400D1DC RID: 53724
		internal const string TokenParamName = "token";

		// Token: 0x0400D1DD RID: 53725
		internal const string UrlSegment_Items = "items";

		// Token: 0x0400D1DE RID: 53726
		internal const string UrlSegment_Shares = "shares";

		// Token: 0x0400D1DF RID: 53727
		internal const string UrlSegment_Root = "root";

		// Token: 0x0400D1E0 RID: 53728
		internal const string UrlSegment_Delta = "/view.delta";

		// Token: 0x0400D1E1 RID: 53729
		internal static string FileItemRoot = "root";

		// Token: 0x0400D1E2 RID: 53730
		internal static string FileItemRootId = "EA8CC6BE-FFDB-43D7-976F-BC7DA445C639";

		// Token: 0x0400D1E3 RID: 53731
		internal static readonly Guid FileItemRootIdGuid = new Guid(FileServiceConstants.FileItemRootId);

		// Token: 0x02001FBC RID: 8124
		internal static class ODataOptions
		{
			// Token: 0x0400D1E4 RID: 53732
			internal const char Prefix = '$';

			// Token: 0x0400D1E5 RID: 53733
			internal const string PrefixAsString = "$";

			// Token: 0x0400D1E6 RID: 53734
			internal const string EncodedPrefixAsString = "%24";

			// Token: 0x0400D1E7 RID: 53735
			internal const string InstanceAnnotationPrefix = "@";

			// Token: 0x0400D1E8 RID: 53736
			internal const string EncodedInstanceAnnotationPrefix = "%40";

			// Token: 0x0400D1E9 RID: 53737
			internal const string Count = "count";

			// Token: 0x0400D1EA RID: 53738
			internal const string Expand = "expand";

			// Token: 0x0400D1EB RID: 53739
			internal const string Filter = "filter";

			// Token: 0x0400D1EC RID: 53740
			internal const string Levels = "levels";

			// Token: 0x0400D1ED RID: 53741
			internal const string OrderBy = "orderby";

			// Token: 0x0400D1EE RID: 53742
			internal const string Search = "search";

			// Token: 0x0400D1EF RID: 53743
			internal const string Select = "select";

			// Token: 0x0400D1F0 RID: 53744
			internal const string Skip = "skip";

			// Token: 0x0400D1F1 RID: 53745
			internal const string SkipToken = "skiptoken";

			// Token: 0x0400D1F2 RID: 53746
			internal const string Top = "top";

			// Token: 0x0400D1F3 RID: 53747
			internal const string Value = "value";

			// Token: 0x0400D1F4 RID: 53748
			internal const string DeltaToken = "deltatoken";

			// Token: 0x0400D1F5 RID: 53749
			internal const string PrefixedCount = "$count";

			// Token: 0x0400D1F6 RID: 53750
			internal const string PrefixedExpand = "$expand";

			// Token: 0x0400D1F7 RID: 53751
			internal const string PrefixedFilter = "$filter";

			// Token: 0x0400D1F8 RID: 53752
			internal const string PrefixedLevels = "$levels";

			// Token: 0x0400D1F9 RID: 53753
			internal const string PrefixedOrderBy = "$orderby";

			// Token: 0x0400D1FA RID: 53754
			internal const string PrefixedSearch = "$search";

			// Token: 0x0400D1FB RID: 53755
			internal const string PrefixedSelect = "$select";

			// Token: 0x0400D1FC RID: 53756
			internal const string PrefixedSkip = "$skip";

			// Token: 0x0400D1FD RID: 53757
			internal const string PrefixedSkipToken = "$skiptoken";

			// Token: 0x0400D1FE RID: 53758
			internal const string PrefixedTop = "$top";

			// Token: 0x0400D1FF RID: 53759
			internal const string PrefixedValue = "$value";

			// Token: 0x0400D200 RID: 53760
			internal const string PrefixedDeltaToken = "$deltatoken";

			// Token: 0x0400D201 RID: 53761
			internal const string EncodedPrefixedCount = "%24count";

			// Token: 0x0400D202 RID: 53762
			internal const string EncodedPrefixedExpand = "%24expand";

			// Token: 0x0400D203 RID: 53763
			internal const string EncodedPrefixedFilter = "%24filter";

			// Token: 0x0400D204 RID: 53764
			internal const string EncodedPrefixedLevels = "%24levels";

			// Token: 0x0400D205 RID: 53765
			internal const string EncodedPrefixedOrderBy = "%24orderby";

			// Token: 0x0400D206 RID: 53766
			internal const string EncodedPrefixedSearch = "%24search";

			// Token: 0x0400D207 RID: 53767
			internal const string EncodedPrefixedSelect = "%24select";

			// Token: 0x0400D208 RID: 53768
			internal const string EncodedPrefixedSkip = "%24skip";

			// Token: 0x0400D209 RID: 53769
			internal const string EncodedPrefixedSkipToken = "%24skiptoken";

			// Token: 0x0400D20A RID: 53770
			internal const string EncodedPrefixedTop = "%24top";

			// Token: 0x0400D20B RID: 53771
			internal const string EncodedPrefixedValue = "%24value";

			// Token: 0x0400D20C RID: 53772
			internal const string EncodedPrefixedDeltaToken = "%24deltatoken";

			// Token: 0x0400D20D RID: 53773
			internal static readonly string[] All = new string[]
			{
				"count", "expand", "filter", "levels", "orderby", "search", "select", "skip", "skiptoken", "top",
				"deltatoken"
			};

			// Token: 0x0400D20E RID: 53774
			internal static readonly string[] PrefixedAll = new string[]
			{
				"$count", "$expand", "$filter", "$levels", "$orderby", "$search", "$select", "$skip", "$skiptoken", "$top",
				"$deltatoken"
			};

			// Token: 0x0400D20F RID: 53775
			internal static readonly HashSet<string> PrefixedAllowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "$deltatoken", "$expand", "$filter", "$orderby", "$search", "$select", "$skiptoken", "$top" };
		}
	}
}
