using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E3 RID: 2275
	internal class SPFileSystemEnumeratorFactory : ISPFileSystemEnumeratorFactory
	{
		// Token: 0x06005E0E RID: 24078 RVA: 0x002CD79A File Offset: 0x002CB99A
		public ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, Guid siteId, Guid webId, Guid docId, byte level, bool isFolder)
		{
			return new SPFileSystemEnumerator(host, contentDatabase, siteId, webId, docId, level, isFolder);
		}

		// Token: 0x06005E0F RID: 24079 RVA: 0x002CD7AC File Offset: 0x002CB9AC
		public ISPFileSystemEnumerator Create(ISPFileSystemEnumeratorHost host, SPContentDatabase contentDatabase, XElement state)
		{
			return new SPFileSystemEnumerator(host, contentDatabase, state);
		}
	}
}
