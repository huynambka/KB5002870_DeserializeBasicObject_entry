using System.Collections;
using System.Xml.Xsl;

namespace Microsoft.SharePoint.WebPartPages;

internal class XsltCacheEntry
{
	internal Hashtable _hashTable;

	internal XslCompiledTransform _xslCompiledTransform;

	internal XsltCacheEntry(XslCompiledTransform command, Hashtable table)
	{
		_xslCompiledTransform = command;
		_hashTable = table;
	}
}
