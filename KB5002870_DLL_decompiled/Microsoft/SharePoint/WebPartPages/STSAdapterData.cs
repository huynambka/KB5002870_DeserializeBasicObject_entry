using System.Collections.Specialized;

namespace Microsoft.SharePoint.WebPartPages;

internal class STSAdapterData
{
	internal object[,] listItems;

	internal string[] schemaCollection;

	internal bool[] isLookupArray;

	internal NameValueCollection indexArray;

	internal uint rowCount;

	internal string resultRoot;

	internal string resultRow;

	public STSAdapterData()
	{
		resultRoot = (resultRow = string.Empty);
	}
}
