using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments.Client;

namespace Microsoft.SharePoint.Comments;

[ClientCallableType(ValueObject = true, ServerTypeId = "75E3FC0F-62B4-47FA-BFBE-D671D91B8066", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class CommentInformation
{
	[ClientCallableProperty(Name = "text")]
	internal string Text { get; set; }

	[ClientCallableProperty(Name = "mentions")]
	internal Identity[] Mentions { get; set; }

	internal CommentData ToData()
	{
		CommentData commentData = new CommentData();
		commentData.Text = Text;
		return commentData;
	}
}
