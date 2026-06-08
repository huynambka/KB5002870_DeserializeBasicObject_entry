using System;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001166 RID: 4454
	internal static class CommentsUtils
	{
		// Token: 0x0600B23C RID: 45628 RVA: 0x0047C8BC File Offset: 0x0047AABC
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
				ex.ErrorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.Forbidden);
			}
			else
			{
				ex.ErrorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest);
			}
			return ex;
		}

		// Token: 0x0600B23D RID: 45629 RVA: 0x0047C960 File Offset: 0x0047AB60
		internal static bool IsCommentLikesFeatureEnabled(SPSiteSubscription subscription)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentLikes, CommentsUtils.GetSiteSubscriptionId(subscription));
		}

		// Token: 0x0600B23E RID: 45630 RVA: 0x0047C972 File Offset: 0x0047AB72
		internal static bool IsCommentsOrderByCreatedDateEnabled(SPSiteSubscription subscription)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsOrderByCreated, CommentsUtils.GetSiteSubscriptionId(subscription));
		}

		// Token: 0x0600B23F RID: 45631 RVA: 0x0047C984 File Offset: 0x0047AB84
		internal static CommentQuerySortType GetDefaultSortType(SPListItem listItem)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			CommentQuerySortType commentQuerySortType = CommentQuerySortType.Created;
			if (listItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary && !CommentsUtils.IsCommentsOrderByCreatedDateEnabled(listItem.Web.Site.SiteSubscription))
			{
				commentQuerySortType = CommentQuerySortType.LatestReply;
			}
			return commentQuerySortType;
		}

		// Token: 0x0600B240 RID: 45632 RVA: 0x0047C9CA File Offset: 0x0047ABCA
		private static Guid GetSiteSubscriptionId(SPSiteSubscription subscription)
		{
			if (subscription == null)
			{
				return Guid.Empty;
			}
			return subscription.Id.Id;
		}
	}
}
