using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020015D4 RID: 5588
	[ClientCallableType(Name = "RecycleBinItemType")]
	[SubsetCallableType]
	public enum SPRecycleBinItemType
	{
		// Token: 0x04008F71 RID: 36721
		[ClientCallable(Name = "None")]
		Invalid,
		// Token: 0x04008F72 RID: 36722
		File,
		// Token: 0x04008F73 RID: 36723
		FileVersion,
		// Token: 0x04008F74 RID: 36724
		ListItem,
		// Token: 0x04008F75 RID: 36725
		List,
		// Token: 0x04008F76 RID: 36726
		Folder,
		// Token: 0x04008F77 RID: 36727
		FolderWithLists,
		// Token: 0x04008F78 RID: 36728
		Attachment,
		// Token: 0x04008F79 RID: 36729
		ListItemVersion,
		// Token: 0x04008F7A RID: 36730
		CascadeParent,
		// Token: 0x04008F7B RID: 36731
		Web,
		// Token: 0x04008F7C RID: 36732
		App
	}
}
