using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserCustomActionScope")]
[SubsetCallableType]
public enum SPUserCustomActionScope
{
	Unknown = 0,
	Site = 2,
	Web = 3,
	List = 4
}
