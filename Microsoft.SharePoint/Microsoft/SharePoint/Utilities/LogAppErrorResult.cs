using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002149 RID: 8521
	[ClientCallableType]
	public enum LogAppErrorResult
	{
		// Token: 0x0400D945 RID: 55621
		Success,
		// Token: 0x0400D946 RID: 55622
		ErrorsThrottled = -1,
		// Token: 0x0400D947 RID: 55623
		AccessDenied = -2
	}
}
