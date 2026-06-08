using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020BE RID: 8382
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface ISPHttpRequest
	{
		// Token: 0x17006281 RID: 25217
		// (get) Token: 0x0601494C RID: 84300
		string HttpMethod { get; }

		// Token: 0x17006282 RID: 25218
		// (get) Token: 0x0601494D RID: 84301
		string UserAgent { get; }

		// Token: 0x17006283 RID: 25219
		// (get) Token: 0x0601494E RID: 84302
		string Url { get; }

		// Token: 0x17006284 RID: 25220
		// (get) Token: 0x0601494F RID: 84303
		NameValueCollection Headers { get; }

		// Token: 0x17006285 RID: 25221
		// (get) Token: 0x06014950 RID: 84304
		string FilePath { get; }
	}
}
