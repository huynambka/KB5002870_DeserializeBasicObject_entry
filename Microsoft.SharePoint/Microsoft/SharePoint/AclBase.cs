using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E52 RID: 7762
	internal abstract class AclBase
	{
		// Token: 0x060132D0 RID: 78544 RVA: 0x0075E22F File Offset: 0x0075C42F
		internal AclBase(SharingBase cbap)
		{
			this.m_cbap = cbap;
		}

		// Token: 0x0400C8B3 RID: 51379
		protected internal SharingBase m_cbap;
	}
}
