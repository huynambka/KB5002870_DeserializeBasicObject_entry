using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x020014BE RID: 5310
	public class ProxyRequestResponse<T>
	{
		// Token: 0x170041CE RID: 16846
		// (get) Token: 0x0600D738 RID: 55096 RVA: 0x0054FE2C File Offset: 0x0054E02C
		// (set) Token: 0x0600D739 RID: 55097 RVA: 0x0054FE34 File Offset: 0x0054E034
		[JsonProperty("value")]
		public T value { get; set; }
	}
}
