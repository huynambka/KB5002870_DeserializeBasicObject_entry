using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD8 RID: 11224
	internal class PCIDBase
	{
		// Token: 0x17008A3E RID: 35390
		// (get) Token: 0x0601B21D RID: 111133 RVA: 0x00956339 File Offset: 0x00954539
		public uint Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x0601B21E RID: 111134 RVA: 0x00956341 File Offset: 0x00954541
		public PCIDBase(uint id)
		{
			this.m_id = id;
		}

		// Token: 0x04011E34 RID: 73268
		private readonly uint m_id;
	}
}
