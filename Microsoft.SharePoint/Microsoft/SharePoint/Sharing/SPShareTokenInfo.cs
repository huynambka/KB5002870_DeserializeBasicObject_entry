using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001B84 RID: 7044
	internal class SPShareTokenInfo
	{
		// Token: 0x170055DD RID: 21981
		// (get) Token: 0x060118B1 RID: 71857 RVA: 0x006CEE33 File Offset: 0x006CD033
		// (set) Token: 0x060118B2 RID: 71858 RVA: 0x006CEE3B File Offset: 0x006CD03B
		internal SPShareTokenType Type { get; set; }

		// Token: 0x170055DE RID: 21982
		// (get) Token: 0x060118B3 RID: 71859 RVA: 0x006CEE44 File Offset: 0x006CD044
		// (set) Token: 0x060118B4 RID: 71860 RVA: 0x006CEE4C File Offset: 0x006CD04C
		internal byte[] Bytes { get; set; }
	}
}
