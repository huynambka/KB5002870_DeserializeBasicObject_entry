using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal class FileServiceConstants
{
	internal static class ODataOptions
	{
		internal const char Prefix = '$';

		internal const string PrefixAsString = "$";

		internal const string EncodedPrefixAsString = "%24";

		internal const string InstanceAnnotationPrefix = "@";

		internal const string EncodedInstanceAnnotationPrefix = "%40";

		internal const string Count = "count";

		internal const string Expand = "expand";

		internal const string Filter = "filter";

		internal const string Levels = "levels";

		internal const string OrderBy = "orderby";

		internal const string Search = "search";

		internal const string Select = "select";

		internal const string Skip = "skip";

		internal const string SkipToken = "skiptoken";

		internal const string Top = "top";

		internal const string Value = "value";

		internal const string DeltaToken = "deltatoken";

		internal const string PrefixedCount = "$count";

		internal const string PrefixedExpand = "$expand";

		internal const string PrefixedFilter = "$filter";

		internal const string PrefixedLevels = "$levels";

		internal const string PrefixedOrderBy = "$orderby";

		internal const string PrefixedSearch = "$search";

		internal const string PrefixedSelect = "$select";

		internal const string PrefixedSkip = "$skip";

		internal const string PrefixedSkipToken = "$skiptoken";

		internal const string PrefixedTop = "$top";

		internal const string PrefixedValue = "$value";

		internal const string PrefixedDeltaToken = "$deltatoken";

		internal const string EncodedPrefixedCount = "%24count";

		internal const string EncodedPrefixedExpand = "%24expand";

		internal const string EncodedPrefixedFilter = "%24filter";

		internal const string EncodedPrefixedLevels = "%24levels";

		internal const string EncodedPrefixedOrderBy = "%24orderby";

		internal const string EncodedPrefixedSearch = "%24search";

		internal const string EncodedPrefixedSelect = "%24select";

		internal const string EncodedPrefixedSkip = "%24skip";

		internal const string EncodedPrefixedSkipToken = "%24skiptoken";

		internal const string EncodedPrefixedTop = "%24top";

		internal const string EncodedPrefixedValue = "%24value";

		internal const string EncodedPrefixedDeltaToken = "%24deltatoken";

		internal static readonly string[] All = new string[11]
		{
			"count", "expand", "filter", "levels", "orderby", "search", "select", "skip", "skiptoken", "top",
			"deltatoken"
		};

		internal static readonly string[] PrefixedAll = new string[11]
		{
			"$count", "$expand", "$filter", "$levels", "$orderby", "$search", "$select", "$skip", "$skiptoken", "$top",
			"$deltatoken"
		};

		internal static readonly HashSet<string> PrefixedAllowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "$deltatoken", "$expand", "$filter", "$orderby", "$search", "$select", "$skiptoken", "$top" };
	}

	internal const int SizeOfGuid = 16;

	internal const int ItemIdLength = 34;

	internal const int ItemIdPrefixLength = 2;

	internal const string ItemIdPrefix_V1 = "01";

	internal const string DriveCompositeIdPrefix = "b!";

	internal const string Base64EncodedUrlPrefix = "u!";

	internal const string V20 = "2.0";

	internal const string FileServiceV2UrlPathPartition = "v2.0";

	internal const string ApiEndPointWithV2UrlPathPartition = "/_api/v2.0/";

	internal const string ClientSvcEndPointWithV2UrlPathPartition = "/_vti_bin/client.svc/v2.0/";

	internal const string V21 = "2.1";

	internal const string FileServiceV21UrlPathPartition = "v2.1";

	internal const string ApiEndPointWithV21UrlPathPartition = "/_api/v2.1/";

	internal const string ClientSvcEndPointWithV21UrlPathPartition = "/_vti_bin/client.svc/v2.1/";

	internal const string TokenParamName = "token";

	internal const string UrlSegment_Items = "items";

	internal const string UrlSegment_Shares = "shares";

	internal const string UrlSegment_Root = "root";

	internal const string UrlSegment_Delta = "/view.delta";

	internal static string FileItemRoot = "root";

	internal static string FileItemRootId = "EA8CC6BE-FFDB-43D7-976F-BC7DA445C639";

	internal static readonly Guid FileItemRootIdGuid = new Guid(FileItemRootId);
}
