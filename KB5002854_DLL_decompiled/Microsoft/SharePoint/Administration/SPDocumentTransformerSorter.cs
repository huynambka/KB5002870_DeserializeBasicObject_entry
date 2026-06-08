using System.Collections;

namespace Microsoft.SharePoint.Administration;

internal class SPDocumentTransformerSorter : IComparer
{
	public int Compare(object o1, object o2)
	{
		SPDocumentConverter sPDocumentConverter = o1 as SPDocumentConverter;
		SPDocumentConverter sPDocumentConverter2 = o2 as SPDocumentConverter;
		return string.Compare(sPDocumentConverter.Name, sPDocumentConverter2.Name);
	}
}
