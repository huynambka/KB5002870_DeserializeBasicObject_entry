using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AlertType", ServerTypeId = "{f85cc567-3843-4630-abe8-e49f46365b7f}")]
[SubsetCallableType]
public enum SPAlertType
{
	List,
	Item,
	Custom
}
