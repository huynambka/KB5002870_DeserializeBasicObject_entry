using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008D9 RID: 2265
	internal interface ISPFileSystemEnumeratorHost
	{
		// Token: 0x17001A3E RID: 6718
		// (get) Token: 0x06005DBA RID: 23994
		long FetchLimit { get; }

		// Token: 0x06005DBB RID: 23995
		bool EnumerateFolder(SPContentDatabase database, Guid siteId, Guid folderId, ref Guid lastDocId, out List<SPFileSystemEnumerator.SPDocToProcess> files, out List<SPFileSystemEnumerator.SPFolderToProcess> folders);

		// Token: 0x06005DBC RID: 23996
		List<SPFileSystemEnumerator.SPFileSlimToProcess> EnumerateCurrentStreams(SPContentDatabase database, Guid siteId, Guid docId);
	}
}
