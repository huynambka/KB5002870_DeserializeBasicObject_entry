using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "d5043671-9047-43eb-a833-9d6b5407268b", CollectionChildItemType = typeof(EngagementComment), CollectionIndexerMethodClientName = "GetById", ObjectUrlPathPropertyName = "UrlPath", CollectionCreateEntityMethodClientName = "Add")]
public abstract class EngagementCommentCollection : PJClientCallable<EngagementUpdateTracker>, IEnumerable<EngagementComment>, IEnumerable
{
	internal const string UrlSegment = "Comments";

	private Lazy<IDictionary<Guid, EngagementComment>> _comments;

	private Lazy<Uri> _urlPath;

	internal Engagement Engagement { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal EngagementCommentCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Engagement.UrlPath, "Comments" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_comments = new Lazy<IDictionary<Guid, EngagementComment>>(delegate
		{
			InitCommentData();
			return (from row in Engagement.EngagementRow.GetEngagementCommentsRows()
				select CreateEngagementComment(row)).ToDictionary((EngagementComment comment) => comment.ClientId);
		});
	}

	protected abstract EngagementComment CreateEngagementComment(EngagementDataSet.EngagementCommentsRow row);

	[ClientCallableMethod]
	public EngagementComment Add(string comment)
	{
		EngagementDataSet.EngagementCommentsRow engagementCommentsRow = Engagement.EngagementData.EngagementComments.NewEngagementCommentsRow();
		engagementCommentsRow.COMMENT_UID = PSUtility.NewSequentialUid();
		engagementCommentsRow.EGMT_UID = Engagement.ClientId;
		engagementCommentsRow.COMMENT_MESSAGE = comment ?? string.Empty;
		Engagement.EngagementData.EngagementComments.AddEngagementCommentsRow(engagementCommentsRow);
		EngagementComment engagementComment = CreateEngagementComment(engagementCommentsRow);
		if (_comments.IsValueCreated)
		{
			_comments.Value.Add(engagementComment.ClientId, engagementComment);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Engagement.RESTfulUpdate();
		}
		return engagementComment;
	}

	public EngagementComment GetByGuid(Guid guid)
	{
		if (!_comments.Value.TryGetValue(guid, out var value))
		{
			return null;
		}
		return value;
	}

	public EngagementComment GetById(string id)
	{
		if (Guid.TryParse(id, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	public IEnumerator<EngagementComment> GetEnumerator()
	{
		return _comments.Value.Values.OrderBy((EngagementComment comment) => comment.Created).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void InitCommentData()
	{
		if (!Engagement.CommentsLoaded)
		{
			EngagementDataSet.EngagementCommentsDataTable table = RetrieveEngagementCommentData();
			Engagement.EngagementData.Merge(table);
			Engagement.CommentsLoaded = true;
		}
	}

	protected virtual EngagementDataSet.EngagementCommentsDataTable RetrieveEngagementCommentData()
	{
		return CallPSITag(19142488u, (PSI psi) => psi.CSOMWebService.ReadCommentsForEngagements(new Guid[1] { Engagement.ClientId })).EngagementComments;
	}
}
internal class EngagementCommentCollection<T> : EngagementCommentCollection where T : EngagementComment, new()
{
	protected override EngagementComment CreateEngagementComment(EngagementDataSet.EngagementCommentsRow row)
	{
		T result = new T();
		Guid cOMMENT_UID = row.COMMENT_UID;
		result.ClientId = cOMMENT_UID;
		result.Collection = this;
		result.CommentRow = row;
		return result;
	}
}
