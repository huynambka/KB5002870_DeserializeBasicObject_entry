using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BEC RID: 7148
	internal class ItemReferenceListState
	{
		// Token: 0x170056B9 RID: 22201
		// (get) Token: 0x06011C25 RID: 72741 RVA: 0x006DF16F File Offset: 0x006DD36F
		// (set) Token: 0x06011C26 RID: 72742 RVA: 0x006DF177 File Offset: 0x006DD377
		[JsonProperty]
		internal Guid Id { get; set; }

		// Token: 0x170056BA RID: 22202
		// (get) Token: 0x06011C27 RID: 72743 RVA: 0x006DF180 File Offset: 0x006DD380
		// (set) Token: 0x06011C28 RID: 72744 RVA: 0x006DF188 File Offset: 0x006DD388
		[JsonProperty]
		internal bool IsOrphan { get; set; }

		// Token: 0x170056BB RID: 22203
		// (get) Token: 0x06011C29 RID: 72745 RVA: 0x006DF191 File Offset: 0x006DD391
		// (set) Token: 0x06011C2A RID: 72746 RVA: 0x006DF199 File Offset: 0x006DD399
		[JsonProperty]
		internal DateTime Created { get; set; }

		// Token: 0x170056BC RID: 22204
		// (get) Token: 0x06011C2B RID: 72747 RVA: 0x006DF1A2 File Offset: 0x006DD3A2
		// (set) Token: 0x06011C2C RID: 72748 RVA: 0x006DF1AA File Offset: 0x006DD3AA
		private Dictionary<string, string> Items { get; set; }
	}
}
