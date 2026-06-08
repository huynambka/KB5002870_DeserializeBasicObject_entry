using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x0200308C RID: 12428
	[SubsetCallableType]
	[ClientCallableType(Name = "SiteHealthStatusType", ServerTypeId = "9a7aa548-96ab-4616-9f62-929d8007dac6")]
	public enum SPSiteHealthStatusType
	{
		// Token: 0x040191CF RID: 102863
		Passed,
		// Token: 0x040191D0 RID: 102864
		FailedWarning,
		// Token: 0x040191D1 RID: 102865
		FailedError
	}
}
