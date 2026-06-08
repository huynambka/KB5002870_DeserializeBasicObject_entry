using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RelationshipDeleteBehaviorType")]
[SubsetCallableType]
public enum SPRelationshipDeleteBehavior
{
	None,
	Cascade,
	Restrict
}
