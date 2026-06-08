using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration;

internal class SPFileSystemEnumeratorFactory : ISPFileSystemEnumeratorFactory
{
	public ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, Guid siteId, Guid webId, Guid docId, byte level, bool isFolder)
	{
		return new SPFileSystemEnumerator(host, contentDatabase, siteId, webId, docId, level, isFolder);
	}

	public ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, XElement state)
	{
		return new SPFileSystemEnumerator(host, contentDatabase, state);
	}
}
