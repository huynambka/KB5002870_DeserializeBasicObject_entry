using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003457 RID: 13399
	internal class PolicyValueRange
	{
		// Token: 0x0601F3F3 RID: 127987 RVA: 0x00ABFFE5 File Offset: 0x00ABE1E5
		public PolicyValueRange()
		{
		}

		// Token: 0x0601F3F4 RID: 127988 RVA: 0x00ABFFED File Offset: 0x00ABE1ED
		public PolicyValueRange(int start, int end)
		{
			this.StartValue = start;
			this.EndValue = end;
		}

		// Token: 0x1700A111 RID: 41233
		// (get) Token: 0x0601F3F5 RID: 127989 RVA: 0x00AC0003 File Offset: 0x00ABE203
		// (set) Token: 0x0601F3F6 RID: 127990 RVA: 0x00AC000B File Offset: 0x00ABE20B
		public int StartValue { get; set; }

		// Token: 0x1700A112 RID: 41234
		// (get) Token: 0x0601F3F7 RID: 127991 RVA: 0x00AC0014 File Offset: 0x00ABE214
		// (set) Token: 0x0601F3F8 RID: 127992 RVA: 0x00AC001C File Offset: 0x00ABE21C
		public int EndValue { get; set; }
	}
}
