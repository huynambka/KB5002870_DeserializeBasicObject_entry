using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200169F RID: 5791
	[ClientCallableType(Name = "AlertEventType", ServerTypeId = "{4391f4e7-c93f-4527-9c73-24f30d3a9291}")]
	[SubsetCallableType]
	public enum SPEventType
	{
		// Token: 0x040093F5 RID: 37877
		[ClientCallable(Name = "AddObject")]
		Add = 1,
		// Token: 0x040093F6 RID: 37878
		[ClientCallable(Name = "ModifyObject")]
		Modify,
		// Token: 0x040093F7 RID: 37879
		[ClientCallable(Name = "DeleteObject")]
		Delete = 4,
		// Token: 0x040093F8 RID: 37880
		Discussion = 4080,
		// Token: 0x040093F9 RID: 37881
		All = -1
	}
}
