using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200135D RID: 4957
	[SubsetCallableType]
	public enum SPEventHostType
	{
		// Token: 0x04007FD5 RID: 32725
		Invalid = -1,
		// Token: 0x04007FD6 RID: 32726
		Site,
		// Token: 0x04007FD7 RID: 32727
		Web,
		// Token: 0x04007FD8 RID: 32728
		List,
		// Token: 0x04007FD9 RID: 32729
		ListItem,
		// Token: 0x04007FDA RID: 32730
		ContentType,
		// Token: 0x04007FDB RID: 32731
		Workflow,
		// Token: 0x04007FDC RID: 32732
		Feature,
		// Token: 0x04007FDD RID: 32733
		WorkflowList
	}
}
