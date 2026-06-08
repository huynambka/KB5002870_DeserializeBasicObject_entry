using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001726 RID: 5926
	[ClientCallableType(Name = "WebResponseInfo", ServerTypeId = "{73b6054a-aa40-41e4-a34f-5a6f898e6d4f}", ValueObject = true)]
	internal class SPWebResponseInfo
	{
		// Token: 0x17004B9A RID: 19354
		// (get) Token: 0x0600F516 RID: 62742 RVA: 0x005FC524 File Offset: 0x005FA724
		// (set) Token: 0x0600F517 RID: 62743 RVA: 0x005FC52C File Offset: 0x005FA72C
		[ClientCallable]
		public int StatusCode { get; set; }

		// Token: 0x17004B9B RID: 19355
		// (get) Token: 0x0600F518 RID: 62744 RVA: 0x005FC535 File Offset: 0x005FA735
		// (set) Token: 0x0600F519 RID: 62745 RVA: 0x005FC53D File Offset: 0x005FA73D
		[ClientCallable]
		public Dictionary<string, string> Headers { get; internal set; }

		// Token: 0x17004B9C RID: 19356
		// (get) Token: 0x0600F51A RID: 62746 RVA: 0x005FC546 File Offset: 0x005FA746
		// (set) Token: 0x0600F51B RID: 62747 RVA: 0x005FC54E File Offset: 0x005FA74E
		[ClientCallable]
		public string Body { get; set; }
	}
}
