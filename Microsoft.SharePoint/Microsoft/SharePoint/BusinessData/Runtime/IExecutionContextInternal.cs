using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003702 RID: 14082
	internal interface IExecutionContextInternal
	{
		// Token: 0x1700A607 RID: 42503
		// (get) Token: 0x06020910 RID: 133392
		// (set) Token: 0x06020911 RID: 133393
		bool PreventNextExecution { get; set; }

		// Token: 0x1700A608 RID: 42504
		// (get) Token: 0x06020912 RID: 133394
		// (set) Token: 0x06020913 RID: 133395
		IMethodInstance FollowingMethodInstance { get; set; }
	}
}
