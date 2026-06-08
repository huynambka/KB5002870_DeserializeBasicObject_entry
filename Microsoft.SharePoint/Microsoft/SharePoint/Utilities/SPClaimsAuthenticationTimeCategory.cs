using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002018 RID: 8216
	public enum SPClaimsAuthenticationTimeCategory
	{
		// Token: 0x0400D40B RID: 54283
		None,
		// Token: 0x0400D40C RID: 54284
		CacheMemoryMiss,
		// Token: 0x0400D40D RID: 54285
		CacheMemoryHit,
		// Token: 0x0400D40E RID: 54286
		CacheMemoryHitWithTimeOut,
		// Token: 0x0400D40F RID: 54287
		CacheVelocityMiss,
		// Token: 0x0400D410 RID: 54288
		CacheVelocityHit,
		// Token: 0x0400D411 RID: 54289
		CacheVelocityHitWithTimeOut,
		// Token: 0x0400D412 RID: 54290
		ClaimsIdentityNotSet
	}
}
