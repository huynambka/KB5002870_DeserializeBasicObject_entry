using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "1fe80081-4288-4df7-90b6-75d723b74397")]
public abstract class EngagementComment : PJClientCallable<EngagementUpdateTracker>
{
	private Lazy<Uri> _urlPath;

	internal EngagementCommentCollection Collection { get; set; }

	internal EngagementDataSet.EngagementCommentsRow CommentRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public DateTime Created
	{
		get
		{
			if (!CommentRow.IsCOMMENT_CREATED_DATENull())
			{
				return CommentRow.COMMENT_CREATED_DATE;
			}
			return DateTime.MinValue;
		}
	}

	[ClientCallableProperty]
	public SPUser Author
	{
		get
		{
			if (!CommentRow.IsCOMMENT_AUTHOR_RES_UIDNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(CommentRow.COMMENT_AUTHOR_RES_UID);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public string Message => CommentRow.COMMENT_MESSAGE;

	internal string ObjectId => PJClientCallable<EngagementUpdateTracker>.MergeIds(Collection.Engagement.ObjectId, base.ClientId);

	internal EngagementComment()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { Collection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}
}
