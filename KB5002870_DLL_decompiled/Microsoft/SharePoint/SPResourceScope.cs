using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserResourceScope", ServerTypeId = "{159F28D2-02D4-4295-A365-1C9A2C65D4EC}")]
[SubsetCallableType]
public enum SPResourceScope
{
	Web,
	List
}
