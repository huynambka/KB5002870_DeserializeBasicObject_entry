using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200142C RID: 5164
	[SubsetCallableType]
	[ClientCallableType(Name = "FileSystemObjectType")]
	public enum SPFileSystemObjectType
	{
		// Token: 0x0400846A RID: 33898
		Invalid = -1,
		// Token: 0x0400846B RID: 33899
		File,
		// Token: 0x0400846C RID: 33900
		Folder,
		// Token: 0x0400846D RID: 33901
		Web
	}
}
