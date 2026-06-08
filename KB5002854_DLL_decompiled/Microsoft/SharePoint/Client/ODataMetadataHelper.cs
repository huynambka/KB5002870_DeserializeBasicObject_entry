using System;

namespace Microsoft.SharePoint.Client;

internal static class ODataMetadataHelper
{
	internal static bool IsJsonLight(string contentType)
	{
		if (contentType == null)
		{
			return false;
		}
		if (contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
		{
			return contentType.IndexOf("verbose", StringComparison.OrdinalIgnoreCase) == -1;
		}
		return false;
	}

	internal static bool IsJsonLight(ODataMetadataLevel metadataLevel)
	{
		return metadataLevel != ODataMetadataLevel.Default;
	}

	internal static bool ShouldAddTypeNameAnnotation(ODataMetadataLevel metadataLevel)
	{
		if (metadataLevel != ODataMetadataLevel.FullMetadata)
		{
			return metadataLevel == ODataMetadataLevel.MinimalMetadata;
		}
		return true;
	}

	internal static bool ShouldExcludeNavigationLinkFromDefaultRetrival(ODataMetadataLevel metadataLevel)
	{
		if (metadataLevel != ODataMetadataLevel.MinimalMetadata)
		{
			return metadataLevel == ODataMetadataLevel.NoMetadata;
		}
		return true;
	}
}
