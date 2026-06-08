using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ADD RID: 10973
	internal sealed class NodeAffinityChanged : SqlExtendedEvent
	{
		// Token: 0x170084B3 RID: 33971
		// (get) Token: 0x0601A5D7 RID: 107991 RVA: 0x00946909 File Offset: 0x00944B09
		// (set) Token: 0x0601A5D8 RID: 107992 RVA: 0x00946911 File Offset: 0x00944B11
		public ushort Id { get; set; }

		// Token: 0x170084B4 RID: 33972
		// (get) Token: 0x0601A5D9 RID: 107993 RVA: 0x0094691A File Offset: 0x00944B1A
		// (set) Token: 0x0601A5DA RID: 107994 RVA: 0x00946922 File Offset: 0x00944B22
		public ulong OldAffinityMask { get; set; }

		// Token: 0x170084B5 RID: 33973
		// (get) Token: 0x0601A5DB RID: 107995 RVA: 0x0094692B File Offset: 0x00944B2B
		// (set) Token: 0x0601A5DC RID: 107996 RVA: 0x00946933 File Offset: 0x00944B33
		public ulong NewAffinityMask { get; set; }

		// Token: 0x170084B6 RID: 33974
		// (get) Token: 0x0601A5DD RID: 107997 RVA: 0x0094693C File Offset: 0x00944B3C
		public override string EventName
		{
			get
			{
				return "sqlos.node_affinity_changed";
			}
		}

		// Token: 0x0601A5DE RID: 107998 RVA: 0x00946944 File Offset: 0x00944B44
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.OldAffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.NewAffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
