using System;

namespace Microsoft.SharePoint.Sharing.Internal
{
	// Token: 0x02001EB5 RID: 7861
	internal interface ISharingAsyncTask
	{
		// Token: 0x17005E71 RID: 24177
		// (get) Token: 0x0601374C RID: 79692
		bool HasWorkToDo { get; }

		// Token: 0x0601374D RID: 79693
		bool Run(SPWeb web, SPListItem listItem);
	}
}
