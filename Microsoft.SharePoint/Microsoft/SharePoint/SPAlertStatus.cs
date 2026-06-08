using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200169E RID: 5790
	[ClientCallableType(Name = "AlertStatus", ServerTypeId = "{fa775b69-4580-40cf-b674-6cc3a82fd88b}")]
	[SubsetCallableType]
	public enum SPAlertStatus
	{
		// Token: 0x040093F1 RID: 37873
		On,
		// Token: 0x040093F2 RID: 37874
		Off,
		// Token: 0x040093F3 RID: 37875
		Error
	}
}
