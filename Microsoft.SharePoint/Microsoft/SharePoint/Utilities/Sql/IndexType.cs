using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CCC RID: 11468
	public enum IndexType
	{
		// Token: 0x04017496 RID: 95382
		ClusteredPrimaryKey,
		// Token: 0x04017497 RID: 95383
		NonClusteredPrimaryKey,
		// Token: 0x04017498 RID: 95384
		ClusteredNonUnique,
		// Token: 0x04017499 RID: 95385
		ClusteredUnique,
		// Token: 0x0401749A RID: 95386
		NonClusteredNonUnique,
		// Token: 0x0401749B RID: 95387
		NonClusteredUnique
	}
}
