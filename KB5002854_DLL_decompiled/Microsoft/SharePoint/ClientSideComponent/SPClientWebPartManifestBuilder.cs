using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal class SPClientWebPartManifestBuilder : IClientWebPartManifestBuilder
{
	private const string ClientWebPartIdName = "clientWebPartId";

	private const string ClientWebPartPropertiesName = "clientWebPartProperties";

	private const string CommonPropertiesName = "commonProperties";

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
			ULS.SendTraceTag(19948502u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[SPClientSideWebPartManifest.BuildObject] Malformed manifest template. It doesn't  have any preconfigured entry.");
			throw new ArgumentException("Malformed manifest template. It doesn't  have any preconfigured entry.", "manifestTemplate");
		}
		List<SPClientSideWebPartManifestEntry> list = new List<SPClientSideWebPartManifestEntry>();
		SPClientSideWebPartManifestEntry original = manifestTemplate.PreConfiguredEntries[0];
		foreach (ClientWebPart clientWebPart in clientWebParts)
		{
			SPClientWebPartElement clientWebPartElement = clientWebPart.ClientWebPartElement;
			SPClientSideWebPartManifestEntry sPClientSideWebPartManifestEntry = JsonDeepCloner.Clone(original);
			sPClientSideWebPartManifestEntry.Title = new Dictionary<string, string> { { "default", clientWebPartElement.Title } };
			sPClientSideWebPartManifestEntry.Description = new Dictionary<string, string> { { "default", clientWebPartElement.Description } };
			sPClientSideWebPartManifestEntry.Properties["clientWebPartId"] = clientWebPart.ComponentId.ToString();
			sPClientSideWebPartManifestEntry.Properties["clientWebPartProperties"] = SPClientWebPartPropertiesBuilder.Build(clientWebPart);
			sPClientSideWebPartManifestEntry.Properties["commonProperties"] = SPClientWebPartPropertiesBuilder.BuildCommonProperties(clientWebPart);
			list.Add(sPClientSideWebPartManifestEntry);
		}
		manifestTemplate.PreConfiguredEntries = list.ToArray();
		return manifestTemplate;
	}

	string IClientWebPartManifestBuilder.BuildJson(List<ClientWebPart> clientWebParts, SPClientSideWebPartManifest manifestTemplate)
	{
		return JsonConvert.SerializeObject((object)BuildObject(clientWebParts, manifestTemplate));
	}
}
