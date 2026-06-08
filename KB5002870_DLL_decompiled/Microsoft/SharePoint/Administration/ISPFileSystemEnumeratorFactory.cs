using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration;

internal interface ISPFileSystemEnumeratorFactory
{
	ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, Guid siteId, Guid webId, Guid docId, byte level, bool isFolder);

	ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, XElement state);
}
