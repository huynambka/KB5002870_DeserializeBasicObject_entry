using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C8 RID: 712
	[DataContract]
	internal class WsaStreamEntry
	{
		// Token: 0x06002357 RID: 9047 RVA: 0x001E84A1 File Offset: 0x001E66A1
		internal WsaStreamEntry(uint id, uint width)
		{
			this.Id = id;
			this.Width = width;
			this.Rows = new List<WsaStreamRow>();
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x001E84C2 File Offset: 0x001E66C2
		// (set) Token: 0x06002359 RID: 9049 RVA: 0x001E84CA File Offset: 0x001E66CA
		[DataMember(IsRequired = true)]
		internal uint Id { get; set; }

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x001E84D3 File Offset: 0x001E66D3
		// (set) Token: 0x0600235B RID: 9051 RVA: 0x001E84DB File Offset: 0x001E66DB
		[DataMember(IsRequired = true)]
		internal uint Width { get; set; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x001E84E4 File Offset: 0x001E66E4
		// (set) Token: 0x0600235D RID: 9053 RVA: 0x001E84EC File Offset: 0x001E66EC
		[DataMember(IsRequired = true)]
		internal IList<WsaStreamRow> Rows { get; set; }
	}
}
