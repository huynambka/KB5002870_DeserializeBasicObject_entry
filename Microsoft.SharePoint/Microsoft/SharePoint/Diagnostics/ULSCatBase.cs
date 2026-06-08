using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BDB RID: 11227
	internal class ULSCatBase
	{
		// Token: 0x17008A46 RID: 35398
		// (get) Token: 0x0601B230 RID: 111152 RVA: 0x009567D7 File Offset: 0x009549D7
		public uint Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x0601B231 RID: 111153 RVA: 0x009567DF File Offset: 0x009549DF
		public ULSCatBase(uint id)
		{
			this.m_id = id;
		}

		// Token: 0x17008A47 RID: 35399
		// (get) Token: 0x0601B232 RID: 111154 RVA: 0x009567EE File Offset: 0x009549EE
		public static ULSCatBase msoulscat_Unknown
		{
			get
			{
				if (ULSCatBase.__msoulscat_Unknown == null)
				{
					ULSCatBase.__msoulscat_Unknown = new ULSCatBase(0U);
				}
				return ULSCatBase.__msoulscat_Unknown;
			}
		}

		// Token: 0x04011E40 RID: 73280
		private uint m_id;

		// Token: 0x04011E41 RID: 73281
		private static ULSCatBase __msoulscat_Unknown;
	}
}
