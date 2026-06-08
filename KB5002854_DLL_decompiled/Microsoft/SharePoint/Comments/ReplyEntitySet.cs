using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments;

[ClientCallableType(ServerTypeId = "654CF8E5-C667-46B8-8779-AF0D82828C65", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetCommentsQueryResult", ObjectUrlPathPropertyName = "UrlPath", CollectionCreateEntityMethodClientName = "AddReply", CollectionChildItemType = typeof(CommentEntity))]
internal class ReplyEntitySet : IEnumerable<CommentEntity>, IEnumerable
{
	private SPCommentCollection collection;

	private SPComment parent;

	private List<CommentEntity> commentsCache;

	private List<CommentEntity> Comments
	{
		get
		{
			if (commentsCache == null)
			{
				commentsCache = new List<CommentEntity>();
				foreach (SPComment item in collection)
				{
					commentsCache.Add(new CommentEntity(item));
				}
			}
			return commentsCache;
		}
	}

	internal Uri UrlPath
	{
		get
		{
			string uriString = $"{parent.CommentedItem.Web.Url}/_api/web/lists('{parent.CommentedItem.ParentList.ID}')/GetItemById({parent.CommentedItem.ID})/Comments({parent.Id})/replies";
			return new Uri(uriString, UriKind.Absolute);
		}
	}

	public IEnumerator<CommentEntity> GetEnumerator()
	{
		if (Comments != null)
		{
			return Comments.GetEnumerator();
		}
		return Enumerable.Empty<CommentEntity>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal ReplyEntitySet(SPComment comment)
	{
		parent = comment;
		collection = parent.Replies;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
	internal CommentEntity AddReply(CommentInformation commentInfo)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI.AddReply()", TaggingUtilities.ReserveTag(21377679u), TaggingUtilities.ReserveTag(21377680u), TaggingUtilities.ReserveTag(21377681u), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_AddReply);
		if (commentInfo == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836500u), "CommentInfo is null");
			throw new ArgumentNullException("commentInfo");
		}
		try
		{
			if (parent.IsReply)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836501u), "Cannot reply to a reply");
				throw new InvalidOperationException("Cannot reply to a reply.");
			}
			CommentData commentData = commentInfo.ToData();
			commentData.ParentComment = parent;
			commentData.User = ((parent.CommentedItem.Web != null && parent.CommentedItem.Web.CurrentUser != null) ? parent.CommentedItem.Web.CurrentUser : null);
			SPCommentCollection sPCommentCollection = new SPCommentCollection(parent.CommentedItem);
			CommentEntity result = new CommentEntity(sPCommentCollection.AddComment(commentData));
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (SPException ex)
		{
			int errorCode = ex.ErrorCode;
			if (errorCode == -2147023080)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36739027u), ex);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36739028u), ex);
			}
			throw;
		}
		catch (SPCommentException ex2)
		{
			switch (ex2.ErrorCode)
			{
			case SPCommentErrorCode.EmptyText:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836502u), ex2);
				break;
			case SPCommentErrorCode.TextTooLong:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836503u), ex2);
				break;
			case SPCommentErrorCode.CommentsDisabledOnItem:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904917u), ex2);
				break;
			case SPCommentErrorCode.CommentsDisabledOnWeb:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904918u), ex2);
				break;
			case SPCommentErrorCode.CommentsDisabledOnTenant:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904919u), ex2);
				break;
			case SPCommentErrorCode.CommentsDisabledOnSite:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23393232u), ex2);
				break;
			case SPCommentErrorCode.NotEnoughPermissions:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(26007493u), ex2);
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22836504u), ex2);
				break;
			}
			throw CommentsUtils.CreateClientServiceException(ex2);
		}
		catch (NotSupportedException ex3)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904920u), ex3);
			throw;
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex4);
			throw;
		}
	}

	internal RESTfulQueryResult<CommentEntity> GetCommentsQueryResult(RESTfulQuery restfulQuery)
	{
		bool flag = false;
		if (collection == null)
		{
			CommentQuery query = new CommentQuery(restfulQuery, CommentQuerySortType.Created);
			collection = parent.GetReplies(query);
			flag = true;
		}
		RESTfulQueryResult<CommentEntity> rESTfulQueryResult = new RESTfulQueryResult<CommentEntity>(Comments);
		rESTfulQueryResult.InlineCount = collection.TotalCount;
		if (collection.HasNextLink)
		{
			if (flag)
			{
				rESTfulQueryResult.NextPageSkipToken = collection.SkipToken;
			}
			else if (string.IsNullOrEmpty(collection.SkipToken))
			{
				rESTfulQueryResult.NextLink = UrlPath;
			}
			else
			{
				UriBuilder uriBuilder = new UriBuilder(UrlPath);
				uriBuilder.Query += string.Format("{0}={1}", Uri.EscapeDataString("$skiptoken"), Uri.EscapeDataString(collection.SkipToken));
				rESTfulQueryResult.NextLink = uriBuilder.Uri;
			}
		}
		return rESTfulQueryResult;
	}
}
