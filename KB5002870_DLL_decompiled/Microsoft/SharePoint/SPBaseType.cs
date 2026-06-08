using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "BaseType")]
[SubsetCallableType]
public enum SPBaseType
{
	[ClientCallable(Name = "None")]
	UnspecifiedBaseType = -1,
	GenericList,
	DocumentLibrary,
	Unused,
	DiscussionBoard,
	Survey,
	Issue
}
