using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019FE RID: 6654
	internal class SupportedTypesRegistry
	{
		// Token: 0x06010C30 RID: 68656 RVA: 0x0067C708 File Offset: 0x0067A908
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
				ULS.SendTraceTag(5248860U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SupportedTypesRegistry::AlternateProviders is null");
				return null;
			}
			IEnumerable<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> enumerable = alternateStreamProviders.Where<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>>((KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> x) => x.Key.StreamType.Equals(PartitionDefinition.DocVizPreview.Id.ToString("D"), StringComparison.OrdinalIgnoreCase));
			SupportedTypes supportedTypes = new SupportedTypes
			{
				DocumentTypes = new List<DocumentType>()
			};
			foreach (KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> keyValuePair in enumerable)
			{
				string text = keyValuePair.Key.Extension;
				if (!text.StartsWith(".", StringComparison.OrdinalIgnoreCase))
				{
					text = "." + text;
				}
				supportedTypes.DocumentTypes.Add(new DocumentType
				{
					FileExtension = text,
					Always = keyValuePair.Value.CanFallBack,
					MultiPreview = keyValuePair.Value.SupportsMultipleStreams
				});
			}
			return supportedTypes;
		}

		// Token: 0x0400ABE1 RID: 44001
		private const string ULSPrefix = "SupportedTypesRegistry::";
	}
}
