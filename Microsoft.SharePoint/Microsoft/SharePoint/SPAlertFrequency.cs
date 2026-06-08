using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A0 RID: 5792
	[SubsetCallableType]
	[ClientCallableType(Name = "AlertFrequency", ServerTypeId = "{659c8ec2-c3ef-4cc3-9226-48c9037dd7d8}")]
	public enum SPAlertFrequency
	{
		// Token: 0x040093FB RID: 37883
		Immediate,
		// Token: 0x040093FC RID: 37884
		Daily,
		// Token: 0x040093FD RID: 37885
		Weekly
	}
}
