using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E3 RID: 5859
	[SubsetCallableType]
	[ClientCallableType(Name = "UserCustomActionRegistrationType")]
	public enum SPUserCustomActionRegistrationType
	{
		// Token: 0x04009590 RID: 38288
		None,
		// Token: 0x04009591 RID: 38289
		List,
		// Token: 0x04009592 RID: 38290
		ContentType,
		// Token: 0x04009593 RID: 38291
		ProgId,
		// Token: 0x04009594 RID: 38292
		FileType
	}
}
