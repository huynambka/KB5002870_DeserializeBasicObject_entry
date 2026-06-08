using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A57 RID: 6743
	internal class SPDistributedCacheTest : SPDistributedCache
	{
		// Token: 0x06010E95 RID: 69269 RVA: 0x0068D3B4 File Offset: 0x0068B5B4
		internal SPDistributedCacheTest()
			: base("SPDistributedCacheWithNoEncrpt", TimeSpan.FromMinutes(10.0), SPDistributedCacheContainerType.DistributedDefaultCache, false)
		{
		}

		// Token: 0x17005373 RID: 21363
		// (get) Token: 0x06010E96 RID: 69270 RVA: 0x0068D3D1 File Offset: 0x0068B5D1
		internal override Type ClassType
		{
			get
			{
				return base.GetType();
			}
		}
	}
}
