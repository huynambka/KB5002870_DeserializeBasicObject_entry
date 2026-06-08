using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Comments;

[ClientCallableType(IsBeta = true, Name = "CommentsDisabledScope")]
internal enum SPCommentsDisabledScope
{
	None,
	Item,
	Web,
	Tenant,
	Site
}
