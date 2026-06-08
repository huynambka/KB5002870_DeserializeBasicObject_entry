namespace Microsoft.SharePoint.Comments;

internal class CommentData
{
	internal string Text { get; set; }

	internal SPUser User { get; set; }

	internal SPComment ParentComment { get; set; }
}
