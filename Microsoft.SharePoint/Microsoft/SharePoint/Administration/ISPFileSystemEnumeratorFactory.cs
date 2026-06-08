using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E2 RID: 2274
	internal interface ISPFileSystemEnumeratorFactory
	{
		// Token: 0x06005E0C RID: 24076
		ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, Guid siteId, Guid webId, Guid docId, byte level, bool isFolder);

		// Token: 0x06005E0D RID: 24077
		ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, XElement state);
	}
}
