using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014EC RID: 5356
	[ClientCallableType(IsBeta = true, Name = "ListExperience")]
	[SubsetCallableType]
	public enum SPListExperience
	{
		// Token: 0x040089DC RID: 35292
		Auto,
		// Token: 0x040089DD RID: 35293
		NewExperience,
		// Token: 0x040089DE RID: 35294
		ClassicExperience
	}
}
