using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001093 RID: 4243
	internal interface IClientWebPartManifestBuilder
	{
		// Token: 0x0600AB57 RID: 43863
		string BuildJson(List<ClientWebPart> clientWebParts, SPClientSideWebPartManifest manifestTemplate);
	}
}
