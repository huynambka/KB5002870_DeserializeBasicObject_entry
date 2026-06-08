using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments;

[ClientCallableType(ServerTypeId = "CD5F0978-E82F-4C1E-80FA-E23ECC819C17", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetCommentsQueryResult", CollectionCreateEntityMethodClientName = "AddComment", CollectionChildItemType = typeof(CommentEntity), IsBeta = true)]
internal class CommentEntitySet : IEnumerable<CommentEntity>, IEnumerable
{
	private SPCommentCollection collection;

	private CommentQuery query;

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

	private string SkipToken => collection.SkipToken;

	private long TotalCount => collection.TotalCount;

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

	internal CommentEntitySet(SPListItem item, CommentQuery query)
	{
		collection = new SPCommentCollection(item, query);
		this.query = query;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
	internal CommentEntity GetById(int id)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.GetById()", TaggingUtilities.ReserveTag(21377665u), TaggingUtilities.ReserveTag(21377666u), TaggingUtilities.ReserveTag(21377667u));
		try
		{
			SPComment byId = collection.GetById(id);
			if (byId == null)
			{
				throw NotFound("Comment Not Found");
			}
			CommentEntity result = new CommentEntity(byId);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (ClientServiceException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21377668u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
	internal CommentEntity AddComment(CommentInformation commentInfo)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.AddComment()", TaggingUtilities.ReserveTag(21377669u), TaggingUtilities.ReserveTag(21377670u), TaggingUtilities.ReserveTag(21377671u), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_AddComment);
		if (commentInfo == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836496u), "CommentInfo is null");
			throw new ArgumentNullException("commentInfo");
		}
		try
		{
			CommentData commentData = commentInfo.ToData();
			commentData.User = ((collection.CommentedItem.Web != null && collection.CommentedItem.Web.CurrentUser != null) ? collection.CommentedItem.Web.CurrentUser : null);
			SPComment comment = collection.AddComment(commentData);
			CommentEntity result = new CommentEntity(comment);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (InvalidOperationException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22119511u), ex);
			throw;
		}
		catch (SPException ex2)
		{
			int errorCode = ex2.ErrorCode;
			if (errorCode == -2147023080)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36739025u), ex2);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36739026u), ex2);
			}
			throw;
		}
		catch (SPCommentException ex3)
		{
			switch (ex3.ErrorCode)
			{
			case SPCommentErrorCode.EmptyText:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836497u), ex3);
				break;
			case SPCommentErrorCode.TextTooLong:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836498u), ex3);
				break;
			case SPCommentErrorCode.CommentsDisabledOnItem:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904913u), ex3);
				break;
			case SPCommentErrorCode.CommentsDisabledOnWeb:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904914u), ex3);
				break;
			case SPCommentErrorCode.CommentsDisabledOnTenant:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904915u), ex3);
				break;
			case SPCommentErrorCode.CommentsDisabledOnSite:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23393231u), ex3);
				break;
			case SPCommentErrorCode.NotEnoughPermissions:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(26007492u), ex3);
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22836499u), ex3);
				break;
			}
			throw CommentsUtils.CreateClientServiceException(ex3);
		}
		catch (NotSupportedException ex4)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904916u), ex4);
			throw;
		}
		catch (Exception ex5)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex5);
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool DeleteAll()
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.DeleteAll()", TaggingUtilities.ReserveTag(21377672u), TaggingUtilities.ReserveTag(21377673u), TaggingUtilities.ReserveTag(21377674u)))
		{
			try
			{
				collection.DeleteAll();
				sPReliabilityMonitor.Success();
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21377675u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
		}
		return true;
	}

	internal RESTfulQueryResult<CommentEntity> GetCommentsQueryResult(RESTfulQuery query)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.GetCommentsQueryResult()", TaggingUtilities.ReserveTag(21377676u), TaggingUtilities.ReserveTag(21377677u), TaggingUtilities.ReserveTag(21377678u));
		try
		{
			RESTfulQueryResult<CommentEntity> rESTfulQueryResult = new RESTfulQueryResult<CommentEntity>(Comments);
			rESTfulQueryResult.InlineCount = TotalCount;
			if (!string.IsNullOrEmpty(SkipToken))
			{
				rESTfulQueryResult.NextPageSkipToken = SkipToken;
			}
			sPReliabilityMonitor.Success();
			return rESTfulQueryResult;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	private ClientServiceException NotFound(string msg)
	{
		ClientServiceException ex = new ClientServiceException();
		ex.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound,
			Message = msg
		};
		return ex;
	}
}
