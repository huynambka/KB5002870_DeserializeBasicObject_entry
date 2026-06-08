using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Administration;

internal static class ThumbnailUrlPropertiesGenerator
{
	internal static bool IsQueryTimeThumbnailUrlsEnabled(SPContext context, VariantConfigurationSnapshot snapshot)
	{
		return false;
	}

	internal static List<string> EnsureThumbnailUrlProperties(KeywordQueryProperties keywordQueryProperties)
	{
		return new List<string>();
	}

	internal static void GenerateThumbnailUrlProperties(SPContext context, VariantConfigurationSnapshot snapshot, ResultTableCollection resultTables)
	{
	}
}
