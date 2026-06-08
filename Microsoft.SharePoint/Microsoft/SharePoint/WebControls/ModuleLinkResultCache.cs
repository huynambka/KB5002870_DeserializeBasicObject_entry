using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200220D RID: 8717
	internal sealed class ModuleLinkResultCache : BaseModuleLinkResultCache<ModuleLinkCacheValue>
	{
		// Token: 0x170065C5 RID: 26053
		// (get) Token: 0x06015674 RID: 87668 RVA: 0x0083B2E7 File Offset: 0x008394E7
		public static ModuleLinkResultCache Instance
		{
			get
			{
				if (ModuleLinkResultCache.s_instance == null)
				{
					ModuleLinkResultCache.s_instance = new ModuleLinkResultCache();
				}
				return ModuleLinkResultCache.s_instance;
			}
		}

		// Token: 0x0400DDFF RID: 56831
		private static ModuleLinkResultCache s_instance;
	}
}
