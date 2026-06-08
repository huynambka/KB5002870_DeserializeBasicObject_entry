using System;
using System.IO;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033DB RID: 13275
	internal interface IEndpoint
	{
		// Token: 0x1700A004 RID: 40964
		// (get) Token: 0x0601F085 RID: 127109
		EndpointType EndpointType { get; }

		// Token: 0x0601F086 RID: 127110
		Stream ProcessRequest(SyncRequestContext requestContext);
	}
}
