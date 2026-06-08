using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001051 RID: 4177
	public interface IClientWebPartRenderer
	{
		// Token: 0x0600A952 RID: 43346
		string Render(ClientWebPart clientWebPart, Dictionary<string, string> properties);
	}
}
