using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.DocumentPreview;

internal class SupportedTypesRegistry
{
	private const string ULSPrefix = "SupportedTypesRegistry::";

	internal static SupportedTypes GetSupportedTypes(SPWebApplication webApp)
	{
		if (webApp == null)
		{
			throw new ArgumentNullException("webApp");
		}
		if (webApp.WebService == null)
		{
			throw new ArgumentException("webApp.WebService");
		}
		IDictionary<SPAlternateStreamProviderKey, SPAlternateStreamProvider> alternateStreamProviders = webApp.WebService.AlternateStreamProviders;
		if (alternateStreamProviders == null)
		{
			ULS.SendTraceTag(5248860u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SupportedTypesRegistry::AlternateProviders is null");
			return null;
		}
		IEnumerable<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> enumerable = alternateStreamProviders.Where((KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> x) => x.Key.StreamType.Equals(PartitionDefinition.DocVizPreview.Id.ToString("D"), StringComparison.OrdinalIgnoreCase));
		SupportedTypes supportedTypes = new SupportedTypes();
		supportedTypes.DocumentTypes = new List<DocumentType>();
		SupportedTypes supportedTypes2 = supportedTypes;
		foreach (KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> item in enumerable)
		{
			string text = item.Key.Extension;
			if (!text.StartsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				text = "." + text;
			}
			supportedTypes2.DocumentTypes.Add(new DocumentType
			{
				FileExtension = text,
				Always = item.Value.CanFallBack,
				MultiPreview = item.Value.SupportsMultipleStreams
			});
		}
		return supportedTypes2;
	}
}
