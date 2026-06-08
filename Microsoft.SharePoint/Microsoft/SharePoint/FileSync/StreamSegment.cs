using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003463 RID: 13411
	internal class StreamSegment
	{
		// Token: 0x1700A13F RID: 41279
		// (get) Token: 0x0601F45D RID: 128093 RVA: 0x00AC0B86 File Offset: 0x00ABED86
		// (set) Token: 0x0601F45E RID: 128094 RVA: 0x00AC0B8E File Offset: 0x00ABED8E
		public long Length { get; set; }

		// Token: 0x1700A140 RID: 41280
		// (get) Token: 0x0601F45F RID: 128095 RVA: 0x00AC0B97 File Offset: 0x00ABED97
		// (set) Token: 0x0601F460 RID: 128096 RVA: 0x00AC0B9F File Offset: 0x00ABED9F
		public string SourceResourceId { get; set; }

		// Token: 0x1700A141 RID: 41281
		// (get) Token: 0x0601F461 RID: 128097 RVA: 0x00AC0BA8 File Offset: 0x00ABEDA8
		// (set) Token: 0x0601F462 RID: 128098 RVA: 0x00AC0BB0 File Offset: 0x00ABEDB0
		public string SourceETag { get; set; }
	}
}
