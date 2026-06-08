using System.Collections.Generic;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Query;

internal static class ExternalUtils
{
	internal static List<string> PropertiesToRemove(QueryProperties properties, SPContext context, VariantConfigurationSnapshot snapshot, out bool queryTimeThumbnailUrlsEnabled)
	{
		return SearchServiceApplicationProxy.PropertiesToRemove(properties, context, snapshot, out queryTimeThumbnailUrlsEnabled);
	}

	internal static void GeneratePreviewUrls(VariantConfigurationSnapshot snapshot, List<string> propertiesToRemove, bool queryTimeThumbnailUrlsEnabled, ResultTableCollection resultTableCollection)
	{
		if (!queryTimeThumbnailUrlsEnabled)
		{
			SearchServiceApplicationProxy.GenerateServerRedirectedProperties(resultTableCollection, propertiesToRemove);
			return;
		}
		SearchServiceApplicationProxy.GenerateServerRedirectedProperties(null, snapshot, null, resultTableCollection);
		SearchServiceApplicationProxy.GenerateThumbnailUrlProperties(null, snapshot, resultTableCollection);
		SearchServiceApplicationProxy.RemovePropertiesFromResultTable(propertiesToRemove, resultTableCollection);
	}

	internal static string SerializeClaimSet(ClaimCollection claims)
	{
		return SearchServiceApplicationProxy.SerializeClaimSet(claims);
	}
}
