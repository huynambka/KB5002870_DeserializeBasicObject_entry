using Microsoft.SharePoint.Activities;

namespace Microsoft.SharePoint.Comments;

internal class AddCommentResult
{
	internal SPComment Comment { get; set; }

	internal ActivityCreationAttributes ActivityAttributes { get; set; }
}
