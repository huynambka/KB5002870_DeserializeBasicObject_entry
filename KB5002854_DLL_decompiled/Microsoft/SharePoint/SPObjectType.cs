using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableTreatAsExternalType]
public enum SPObjectType
{
	Web,
	List,
	Item,
	Max
}
