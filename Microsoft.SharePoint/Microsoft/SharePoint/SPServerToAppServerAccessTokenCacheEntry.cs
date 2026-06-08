using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001649 RID: 5705
	[DataContract]
	internal class SPServerToAppServerAccessTokenCacheEntry
	{
		// Token: 0x170046D5 RID: 18133
		// (get) Token: 0x0600E82B RID: 59435 RVA: 0x005B11D9 File Offset: 0x005AF3D9
		// (set) Token: 0x0600E82C RID: 59436 RVA: 0x005B11E1 File Offset: 0x005AF3E1
		[DataMember]
		public string Token { get; set; }

		// Token: 0x170046D6 RID: 18134
		// (get) Token: 0x0600E82D RID: 59437 RVA: 0x005B11EA File Offset: 0x005AF3EA
		// (set) Token: 0x0600E82E RID: 59438 RVA: 0x005B11F2 File Offset: 0x005AF3F2
		[DataMember]
		public DateTime ExpirationDateTime { get; set; }

		// Token: 0x170046D7 RID: 18135
		// (get) Token: 0x0600E82F RID: 59439 RVA: 0x005B11FB File Offset: 0x005AF3FB
		// (set) Token: 0x0600E830 RID: 59440 RVA: 0x005B1203 File Offset: 0x005AF403
		[DataMember]
		public string CorrelationId { get; set; }
	}
}
