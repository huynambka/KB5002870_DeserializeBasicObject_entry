using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.MicroService.Internal
{
	// Token: 0x02001D0D RID: 7437
	internal struct SPMediaAnalysisDataContractComparer : IEqualityComparer<SPMediaAnalysisDataContract>
	{
		// Token: 0x0601263A RID: 75322 RVA: 0x0070E470 File Offset: 0x0070C670
		public bool Equals(SPMediaAnalysisDataContract x, SPMediaAnalysisDataContract y)
		{
			if (x == null)
			{
				return y == null;
			}
			return y != null && (x.WebId.Equals(y.WebId) && x.SiteId.Equals(y.SiteId) && x.ListId.Equals(y.ListId)) && x.ItemUniqueId.Equals(y.ItemUniqueId);
		}

		// Token: 0x0601263B RID: 75323 RVA: 0x0070E4E4 File Offset: 0x0070C6E4
		public int GetHashCode(SPMediaAnalysisDataContract obj)
		{
			if (obj == null)
			{
				return -1;
			}
			return obj.WebId.GetHashCode() ^ obj.SiteId.GetHashCode() ^ obj.ListId.GetHashCode() ^ obj.ItemUniqueId.GetHashCode();
		}
	}
}
