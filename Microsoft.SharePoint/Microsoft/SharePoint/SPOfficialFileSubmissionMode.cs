using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001556 RID: 5462
	[SubsetCallableType]
	public enum SPOfficialFileSubmissionMode
	{
		// Token: 0x04008CDE RID: 36062
		Manual,
		// Token: 0x04008CDF RID: 36063
		ExpirationPolicy,
		// Token: 0x04008CE0 RID: 36064
		Workflow,
		// Token: 0x04008CE1 RID: 36065
		None
	}
}
