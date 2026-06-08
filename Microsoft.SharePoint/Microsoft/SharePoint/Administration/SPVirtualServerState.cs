using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A5D RID: 2653
	public enum SPVirtualServerState
	{
		// Token: 0x04004081 RID: 16513
		Ready = 1,
		// Token: 0x04004082 RID: 16514
		NeedExtend,
		// Token: 0x04004083 RID: 16515
		NeedUpgrade = 4,
		// Token: 0x04004084 RID: 16516
		NotAdministrable = 8,
		// Token: 0x04004085 RID: 16517
		NotNTFS = 16
	}
}
