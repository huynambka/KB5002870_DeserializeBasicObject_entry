using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPCompositeIndexableStatus
{
	NotCompositeIndexable,
	AsLastFieldInIndex,
	AsAnyFieldInIndex
}
