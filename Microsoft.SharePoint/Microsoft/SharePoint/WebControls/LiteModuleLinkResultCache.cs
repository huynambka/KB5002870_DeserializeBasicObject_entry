using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002213 RID: 8723
	internal sealed class LiteModuleLinkResultCache : BaseModuleLinkResultCache<LiteModuleLinkCacheValue>
	{
		// Token: 0x170065D8 RID: 26072
		// (get) Token: 0x060156B6 RID: 87734 RVA: 0x0083C8FC File Offset: 0x0083AAFC
		public static LiteModuleLinkResultCache Instance
		{
			get
			{
				if (LiteModuleLinkResultCache.s_instance == null)
				{
					LiteModuleLinkResultCache.s_instance = new LiteModuleLinkResultCache();
				}
				return LiteModuleLinkResultCache.s_instance;
			}
		}

		// Token: 0x0400DE21 RID: 56865
		private static LiteModuleLinkResultCache s_instance;
	}
}
