using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F3 RID: 5875
	[SubsetCallableType]
	[ClientCallableType(Name = "ViewScope", ServerTypeId = "{ABA82FB7-B9B3-4b03-9D2A-0D82F3199037}")]
	public enum SPViewScope
	{
		// Token: 0x040095E3 RID: 38371
		[ClientCallable(Name = "DefaultValue")]
		Default,
		// Token: 0x040095E4 RID: 38372
		Recursive,
		// Token: 0x040095E5 RID: 38373
		RecursiveAll,
		// Token: 0x040095E6 RID: 38374
		FilesOnly
	}
}
