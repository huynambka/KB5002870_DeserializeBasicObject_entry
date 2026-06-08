using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserActions;

namespace Microsoft.SharePoint.Likes.Storage;

internal class SPLikesStorage : ISPLikeableItemLikesStorage
{
	private const int DefaultNumberOfLikes = 200;

	private const int MaxLikeCount = 500;

	private ILikeableItem LikeableItem { get; set; }

	private SPWeb Web => LikeableItem.ListItem.Web;

	private SPUserActionsStorage Storage { get; set; }

	internal SPLikesStorage(ILikeableItem item)
	{
		LikeableItem = item;
		if (LikeableItem.ItemType == LikeableItemType.Comment)
		{
			Storage = new SPUserActionsStorage(LikeableItem as SPComment);
		}
		else
		{
			Storage = new SPUserActionsStorage(LikeableItem.ListItem);
		}
	}

	LikedByQueryResult ISPLikeableItemLikesStorage.GetLikedBy(LikedByQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		int limit = query.RowLimit ?? 200;
		SPUserActionQuery sPUserActionQuery = new SPUserActionQuery();
		sPUserActionQuery.Type = SPUserActionType.Like;
		sPUserActionQuery.Limit = limit;
		sPUserActionQuery.SkipToken = query.SkipToken;
		sPUserActionQuery.SortType = SPUserActionQuerySortType.Time;
		SPUserActionQuery query2 = sPUserActionQuery;
		SPUserActionQueryResult userActions = Storage.GetUserActions(query2);
		LikedByQueryResult likedByQueryResult = new LikedByQueryResult();
		likedByQueryResult.SkipToken = userActions.SkipToken;
		likedByQueryResult.TotalCount = LikeableItem.LikeCount;
		int? num = null;
		if (query.User != null)
		{
			num = query.User.ID;
		}
		likedByQueryResult.LikesInfo = new List<SPLikeInformation>(userActions.UserActions.Count);
		foreach (SPUserAction userAction2 in userActions.UserActions)
		{
			likedByQueryResult.LikesInfo.Add(new SPLikeInformation(userAction2.Principal, userAction2.Time));
			if (num.HasValue && userAction2.Principal.PrincipalId == num)
			{
				likedByQueryResult.IsLikedByUser = true;
			}
		}
		if (num.HasValue && !likedByQueryResult.IsLikedByUser.HasValue)
		{
			if (!string.IsNullOrWhiteSpace(likedByQueryResult.SkipToken))
			{
				SPUserAction userAction = Storage.GetUserAction(SPUserActionType.Like, num.Value);
				likedByQueryResult.IsLikedByUser = userAction != null;
			}
			else
			{
				likedByQueryResult.IsLikedByUser = false;
			}
		}
		return likedByQueryResult;
	}

	bool ISPLikeableItemLikesStorage.LikeItem(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (LikeableItem.LikeCount >= 500)
		{
			throw new SPLikeException("Item has reached the maximum number of likes.", SPLikeErrorCode.LikeLimitExceeded);
		}
		bool result = true;
		try
		{
			SPUserActionInformation sPUserActionInformation = new SPUserActionInformation(user);
			sPUserActionInformation.Type = SPUserActionType.Like;
			SPUserActionInformation userActionInfo = sPUserActionInformation;
			Storage.AddUserAction(userActionInfo);
		}
		catch (SPUserActionException ex)
		{
			ULS.SendTraceTag(25215009u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Like: SiteId {0}. DocId {1}. UserId {2}. Exception: {3}.", Web.Site.ID, LikeableItem.ListItem.UniqueId, user.ID, ex);
			if (ex.ErrorCode != SPUserActionErrorCode.DuplicateAction)
			{
				throw;
			}
			result = false;
		}
		return result;
	}

	bool ISPLikeableItemLikesStorage.UnlikeItem(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		bool flag = false;
		SPUserActionInformation sPUserActionInformation = new SPUserActionInformation(user);
		sPUserActionInformation.Type = SPUserActionType.Like;
		SPUserActionInformation userActionInfo = sPUserActionInformation;
		try
		{
			Storage.DeleteUserAction(userActionInfo);
			return true;
		}
		catch (SPUserActionException ex)
		{
			if (ex.ErrorCode == SPUserActionErrorCode.ActionNotFound)
			{
				return false;
			}
			throw;
		}
	}
}
