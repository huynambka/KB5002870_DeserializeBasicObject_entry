using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD7 RID: 11223
	internal class POIDBase
	{
		// Token: 0x17008A3D RID: 35389
		// (get) Token: 0x0601B21B RID: 111131 RVA: 0x00956322 File Offset: 0x00954522
		public uint Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x0601B21C RID: 111132 RVA: 0x0095632A File Offset: 0x0095452A
		public POIDBase(uint id)
		{
			this.m_id = id;
		}

		// Token: 0x04011E33 RID: 73267
		private readonly uint m_id;
	}
}
