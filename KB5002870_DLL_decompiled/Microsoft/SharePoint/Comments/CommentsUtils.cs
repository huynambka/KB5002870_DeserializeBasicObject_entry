using System;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Comments;

internal static class CommentsUtils
{
	internal static ClientServiceException CreateClientServiceException(SPCommentException exception)
	{
		ClientServiceException ex = new ClientServiceException(exception.Message, exception);
		ex.ErrorInformation = new ErrorInformation
		{
			Message = exception.Message,
			RESTfulErrorCode = exception.ErrorCode.ToString()
		};
		if (exception.ErrorCode == SPCommentErrorCode.CommentsDisabledOnItem || exception.ErrorCode == SPCommentErrorCode.CommentsDisabledOnWeb || exception.ErrorCode == SPCommentErrorCode.CommentsDisabledOnTenant || exception.ErrorCode == SPCommentErrorCode.CommentsDisabledOnSite || exception.ErrorCode == SPCommentErrorCode.NotEnoughPermissions)
		{
			ex.ErrorInformation.HttpStatusCode = HttpStatusCode.Forbidden;
		}
		else
		{
			ex.ErrorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
		}
		return ex;
	}

	internal static bool IsCommentLikesFeatureEnabled(SPSiteSubscription subscription)
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentLikes, GetSiteSubscriptionId(subscription));
	}

	internal static bool IsCommentsOrderByCreatedDateEnabled(SPSiteSubscription subscription)
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsOrderByCreated, GetSiteSubscriptionId(subscription));
	}

	internal static CommentQuerySortType GetDefaultSortType(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		CommentQuerySortType result = CommentQuerySortType.Created;
		if (listItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary && !IsCommentsOrderByCreatedDateEnabled(listItem.Web.Site.SiteSubscription))
		{
			result = CommentQuerySortType.LatestReply;
		}
		return result;
	}

	private static Guid GetSiteSubscriptionId(SPSiteSubscription subscription)
	{
		return subscription?.Id.Id ?? Guid.Empty;
	}
}
