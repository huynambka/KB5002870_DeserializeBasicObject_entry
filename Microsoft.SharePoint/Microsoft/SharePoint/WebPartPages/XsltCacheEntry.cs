using System;
using System.Collections;
using System.Xml.Xsl;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DBD RID: 11709
	internal class XsltCacheEntry
	{
		// Token: 0x0601C662 RID: 116322 RVA: 0x009B04B0 File Offset: 0x009AE6B0
		internal XsltCacheEntry(XslCompiledTransform command, Hashtable table)
		{
			this._xslCompiledTransform = command;
			this._hashTable = table;
		}

		// Token: 0x040179DB RID: 96731
		internal Hashtable _hashTable;

		// Token: 0x040179DC RID: 96732
		internal XslCompiledTransform _xslCompiledTransform;
	}
}
