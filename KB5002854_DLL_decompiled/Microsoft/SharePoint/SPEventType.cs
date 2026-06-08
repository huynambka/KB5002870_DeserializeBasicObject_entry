using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AlertEventType", ServerTypeId = "{4391f4e7-c93f-4527-9c73-24f30d3a9291}")]
[SubsetCallableType]
public enum SPEventType
{
	[ClientCallable(Name = "AddObject")]
	Add = 1,
	[ClientCallable(Name = "ModifyObject")]
	Modify = 2,
	[ClientCallable(Name = "DeleteObject")]
	Delete = 4,
	Discussion = 4080,
	All = -1
}
