using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal interface ISPFileSystemEnumeratorHost
{
	long FetchLimit { get; }

	bool EnumerateFolder(SPContentDatabase database, Guid siteId, Guid folderId, ref Guid lastDocId, out List<SPFileSystemEnumerator.SPDocToProcess> files, out List<SPFileSystemEnumerator.SPFolderToProcess> folders);

	List<SPFileSystemEnumerator.SPFileSlimToProcess> EnumerateCurrentStreams(SPContentDatabase database, Guid siteId, Guid docId);
}
