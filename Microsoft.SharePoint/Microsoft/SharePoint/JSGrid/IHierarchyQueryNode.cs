using System;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C3B RID: 7227
	internal interface IHierarchyQueryNode
	{
		// Token: 0x17005754 RID: 22356
		// (get) Token: 0x06011E56 RID: 73302
		int OutlineLevel { get; }

		// Token: 0x17005755 RID: 22357
		// (get) Token: 0x06011E57 RID: 73303
		bool IsParent { get; }

		// Token: 0x17005756 RID: 22358
		// (get) Token: 0x06011E58 RID: 73304
		object Key { get; }

		// Token: 0x17005757 RID: 22359
		// (get) Token: 0x06011E59 RID: 73305
		object ParentKey { get; }
	}
}
