using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001094 RID: 4244
	internal class SPClientWebPartManifestBuilder : IClientWebPartManifestBuilder
	{
		// Token: 0x0600AB58 RID: 43864 RVA: 0x0044E720 File Offset: 0x0044C920
		internal static SPClientSideWebPartManifest BuildObject(List<ClientWebPart> clientWebParts, SPClientSideWebPartManifest manifestTemplate)
		{
			if (clientWebParts == null)
			{
				throw new ArgumentNullException("clientWebParts");
			}
			if (manifestTemplate == null)
			{
				throw new ArgumentNullException("manifestTemplate");
			}
			if (manifestTemplate.PreConfiguredEntries == null || manifestTemplate.PreConfiguredEntries.Length == 0)
			{
				ULS.SendTraceTag(19948502U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideWebPartManifest.BuildObject] Malformed manifest template. It doesn't  have any preconfigured entry.");
				throw new ArgumentException("Malformed manifest template. It doesn't  have any preconfigured entry.", "manifestTemplate");
			}
			List<SPClientSideWebPartManifestEntry> list = new List<SPClientSideWebPartManifestEntry>();
			SPClientSideWebPartManifestEntry spclientSideWebPartManifestEntry = manifestTemplate.PreConfiguredEntries[0];
			foreach (ClientWebPart clientWebPart in clientWebParts)
			{
				SPClientWebPartElement clientWebPartElement = clientWebPart.ClientWebPartElement;
				SPClientSideWebPartManifestEntry spclientSideWebPartManifestEntry2 = JsonDeepCloner.Clone<SPClientSideWebPartManifestEntry>(spclientSideWebPartManifestEntry);
				spclientSideWebPartManifestEntry2.Title = new Dictionary<string, string> { { "default", clientWebPartElement.Title } };
				spclientSideWebPartManifestEntry2.Description = new Dictionary<string, string> { { "default", clientWebPartElement.Description } };
				spclientSideWebPartManifestEntry2.Properties["clientWebPartId"] = clientWebPart.ComponentId.ToString();
				spclientSideWebPartManifestEntry2.Properties["clientWebPartProperties"] = SPClientWebPartPropertiesBuilder.Build(clientWebPart);
				spclientSideWebPartManifestEntry2.Properties["commonProperties"] = SPClientWebPartPropertiesBuilder.BuildCommonProperties(clientWebPart);
				list.Add(spclientSideWebPartManifestEntry2);
			}
			manifestTemplate.PreConfiguredEntries = list.ToArray();
			return manifestTemplate;
		}

		// Token: 0x0600AB59 RID: 43865 RVA: 0x0044E890 File Offset: 0x0044CA90
		string IClientWebPartManifestBuilder.BuildJson(List<ClientWebPart> clientWebParts, SPClientSideWebPartManifest manifestTemplate)
		{
			return JsonConvert.SerializeObject(SPClientWebPartManifestBuilder.BuildObject(clientWebParts, manifestTemplate));
		}

		// Token: 0x04006231 RID: 25137
		private const string ClientWebPartIdName = "clientWebPartId";

		// Token: 0x04006232 RID: 25138
		private const string ClientWebPartPropertiesName = "clientWebPartProperties";

		// Token: 0x04006233 RID: 25139
		private const string CommonPropertiesName = "commonProperties";
	}
}
