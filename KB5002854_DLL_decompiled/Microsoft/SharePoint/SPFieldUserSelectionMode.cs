using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldUserSelectionMode", ServerTypeId = "{8A8096E8-E1D2-46f7-9851-6C47C5DA92BB}")]
[SubsetCallableType]
public enum SPFieldUserSelectionMode
{
	PeopleOnly,
	PeopleAndGroups
}
