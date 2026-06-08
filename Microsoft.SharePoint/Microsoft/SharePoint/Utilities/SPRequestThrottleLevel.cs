using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C0 RID: 8384
	public enum SPRequestThrottleLevel
	{
		// Token: 0x0400D6F5 RID: 55029
		Normal,
		// Token: 0x0400D6F6 RID: 55030
		FirstStage = 16,
		// Token: 0x0400D6F7 RID: 55031
		SecondStage = 32,
		// Token: 0x0400D6F8 RID: 55032
		Never = 48,
		// Token: 0x0400D6F9 RID: 55033
		NotSet = 64
	}
}
