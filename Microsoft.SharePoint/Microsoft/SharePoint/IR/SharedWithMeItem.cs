using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BED RID: 7149
	internal class SharedWithMeItem
	{
		// Token: 0x170056BD RID: 22205
		// (get) Token: 0x06011C2E RID: 72750 RVA: 0x006DF1BB File Offset: 0x006DD3BB
		// (set) Token: 0x06011C2F RID: 72751 RVA: 0x006DF1C3 File Offset: 0x006DD3C3
		[JsonProperty]
		public Guid SiteId { get; set; }

		// Token: 0x170056BE RID: 22206
		// (get) Token: 0x06011C30 RID: 72752 RVA: 0x006DF1CC File Offset: 0x006DD3CC
		// (set) Token: 0x06011C31 RID: 72753 RVA: 0x006DF1D4 File Offset: 0x006DD3D4
		[JsonProperty]
		public Guid WebId { get; set; }

		// Token: 0x170056BF RID: 22207
		// (get) Token: 0x06011C32 RID: 72754 RVA: 0x006DF1DD File Offset: 0x006DD3DD
		// (set) Token: 0x06011C33 RID: 72755 RVA: 0x006DF1E5 File Offset: 0x006DD3E5
		[JsonProperty]
		public Guid UniqueId { get; set; }

		// Token: 0x170056C0 RID: 22208
		// (get) Token: 0x06011C34 RID: 72756 RVA: 0x006DF1EE File Offset: 0x006DD3EE
		// (set) Token: 0x06011C35 RID: 72757 RVA: 0x006DF1F6 File Offset: 0x006DD3F6
		[JsonProperty]
		public DateTime DateRemoved { get; set; }
	}
}
