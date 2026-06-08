using System;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments;

[ClientCallableType(Name = "comment", ServerTypeId = "CF92A455-8511-4D0F-A0C2-22F4406CD04B", EntityKeyPropertyNames = "Id", DeleteMethodClientName = "DeleteComment", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class CommentEntity
{
	private SPComment comment;

	[ClientCallableProperty(Name = "id")]
	internal string Id => comment.Id;

	[ClientCallableProperty(Name = "text")]
	internal string Text => comment.Text;

	[ClientCallableProperty(Name = "author")]
	internal Principal Author => new Principal(comment.OwnerInfo);

	[ClientCallableProperty(Name = "listId")]
	internal Guid ListId => comment.CommentedItem.ParentList.ID;

	[ClientCallableProperty(Name = "itemId")]
	internal int ItemId => comment.CommentedItem.ID;

	[ClientCallableProperty(Name = "createdDate")]
	internal DateTime CreatedDate => comment.CreatedDate;

	[ClientCallableProperty(Name = "parentId")]
	internal string ParentId => comment.ParentId;

	[ClientCallableProperty(Name = "isReply")]
	internal bool IsReply => comment.IsReply;

	[ClientCallableProperty(Name = "replyCount")]
	internal int ReplyCount => comment.ReplyCount;

	[ClientCallableProperty(Name = "replies")]
	internal ReplyEntitySet Replies => new ReplyEntitySet(comment);

	[ClientCallableProperty(Name = "isLikedByUser")]
	internal bool IsLikedByUser => comment.IsLikedByUser;

	[ClientCallableProperty(Name = "likeCount")]
	internal int LikeCount => comment.LikeCount;

	[ClientCallableProperty(Name = "likedBy")]
	internal LikeEntitySet LikedBy => new LikeEntitySet(comment);

	[ClientCallableProperty(Name = "mentions")]
	internal Identity[] Mentions => null;

	internal Uri UrlPath
	{
		get
		{
			string uriString = $"{comment.CommentedItem.Web.Url}/_api/web/lists('{ListId}')/GetItemById({ItemId})/Comments({Id})";
			return new Uri(uriString, UriKind.Absolute);
		}
	}

	internal CommentEntity(SPComment comment)
	{
		if (comment == null)
		{
			throw new ArgumentNullException("comment");
		}
		this.comment = comment;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Like()
	{
		if (!CommentsUtils.IsCommentLikesFeatureEnabled(comment.CommentedItem.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(23961804u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentEntity.Like() returning since CommentLikes feature is disabled");
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntity.Like()", TaggingUtilities.ReserveTag(23875808u), TaggingUtilities.ReserveTag(23875809u), TaggingUtilities.ReserveTag(23875810u), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_Like);
		try
		{
			comment.Like();
			sPReliabilityMonitor.Success();
		}
		catch (SPCommentException ex)
		{
			if (ex.ErrorCode == SPCommentErrorCode.CommentLikeLimitExceeded)
			{
				ClientServiceException ex2 = new ClientServiceException("LikeCount limit exceeded", ex);
				ex2.ErrorInformation = new ErrorInformation();
				ex2.ErrorInformation.Message = "LikeCount limit exceeded";
				ex2.ErrorInformation.RESTfulErrorCode = "507";
				ex2.ErrorInformation.HttpStatusCode = (HttpStatusCode)507;
				ex2.ErrorInformation.ErrorValue = "Insufficient Storage";
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23875811u), ex2);
				throw ex2;
			}
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Unlike()
	{
		if (!CommentsUtils.IsCommentLikesFeatureEnabled(comment.CommentedItem.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(23961805u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentEntity.Unlike() returning since CommentLikes feature is disabled");
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntity.Unlike()", TaggingUtilities.ReserveTag(23875840u), TaggingUtilities.ReserveTag(23875841u), TaggingUtilities.ReserveTag(23875842u), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_Unlike);
		try
		{
			comment.Unlike();
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
	internal void DeleteComment()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntity.DeleteComment()", TaggingUtilities.ReserveTag(21377633u), TaggingUtilities.ReserveTag(21377634u), TaggingUtilities.ReserveTag(21377635u));
		try
		{
			comment.Delete();
			sPReliabilityMonitor.Success();
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21377664u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}
}
