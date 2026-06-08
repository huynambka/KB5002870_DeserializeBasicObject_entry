using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B09 RID: 2825
	internal class SPRoutingMachineHealthData
	{
		// Token: 0x1700236F RID: 9071
		// (get) Token: 0x06007990 RID: 31120 RVA: 0x00382654 File Offset: 0x00380854
		// (set) Token: 0x06007991 RID: 31121 RVA: 0x0038265C File Offset: 0x0038085C
		public int MachineHealth { get; set; }

		// Token: 0x17002370 RID: 9072
		// (get) Token: 0x06007992 RID: 31122 RVA: 0x00382665 File Offset: 0x00380865
		// (set) Token: 0x06007993 RID: 31123 RVA: 0x0038266D File Offset: 0x0038086D
		public DateTime UpdatedTime { get; set; }
	}
}
