using System.Collections.Generic;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ClientSideComponent;

internal interface IClientWebPartManifestBuilder
{
	string BuildJson(List<ClientWebPart> clientWebParts, SPClientSideWebPartManifest manifestTemplate);
}
