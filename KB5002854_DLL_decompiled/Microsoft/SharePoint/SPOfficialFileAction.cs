using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum SPOfficialFileAction
{
	Copy,
	Move,
	Link
}
