using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserResourceType", ServerTypeId = "{2D547585-ED67-4CB5-836F-E860F2B283CA}")]
[SubsetCallableType]
public enum SPResourceType
{
	SingleLine,
	MultiLine
}
