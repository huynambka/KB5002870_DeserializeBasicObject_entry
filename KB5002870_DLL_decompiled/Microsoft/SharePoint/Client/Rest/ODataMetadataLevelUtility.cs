using System;
using System.Diagnostics;

namespace Microsoft.SharePoint.Client.Rest;

internal static class ODataMetadataLevelUtility
{
	internal static ODataMetadataLevel GetMetadataLevel(string contentType, ClientServiceHost serviceHost)
	{
		if (string.IsNullOrEmpty(contentType))
		{
			serviceHost.SendTraceTag(6555613u, TraceLevel.Error, "Null or empty content type");
			throw new InvalidOperationException(Resources.GetString("InvalidContentType", contentType));
		}
		if (contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
		{
			if (contentType.IndexOf("odata", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (contentType.IndexOf("nometadata", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ODataMetadataLevel.NoMetadata;
				}
				if (contentType.IndexOf("minimalmetadata", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ODataMetadataLevel.MinimalMetadata;
				}
				if (contentType.IndexOf("fullmetadata", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ODataMetadataLevel.FullMetadata;
				}
				if (contentType.IndexOf("verbose", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return ODataMetadataLevel.Default;
				}
				serviceHost.SendTraceTag(6555614u, TraceLevel.Error, "Invalid content type {0}", contentType);
				throw new InvalidOperationException(Resources.GetString("InvalidContentType", contentType));
			}
			return ODataMetadataLevel.MinimalMetadata;
		}
		return ODataMetadataLevel.Default;
	}
}
