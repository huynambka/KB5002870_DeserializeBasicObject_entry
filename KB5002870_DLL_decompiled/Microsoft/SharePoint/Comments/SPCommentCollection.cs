using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments;

internal class SPCommentCollection : IEnumerable<SPComment>, IEnumerable
{
	private class CommentNotificationInfo
	{
		public Guid SiteId { get; private set; }

		public Guid WebId { get; private set; }

		public Guid ListId { get; private set; }

		public int CommentedItemId { get; private set; }

		public SPComment Comment { get; private set; }

		public ActivityCreationAttributes ActivityAttributes { get; private set; }

		public Uri CommentUri { get; private set; }

		public CommentNotificationInfo(SPComment comment, ActivityCreationAttributes activityAttributes)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			SiteId = comment.CommentedItem.Web.Site.ID;
			WebId = comment.CommentedItem.Web.ID;
			ListId = comment.CommentedItem.ParentList.ID;
			CommentedItemId = comment.CommentedItem.ID;
			Comment = comment;
			ActivityAttributes = activityAttributes;
			CommentUri = comment.Uri;
		}
	}

	private const int MaxCommentLenght = 2000;

	internal SPListItem CommentedItem;

	private CommentQuery query;

	private CommentQueryResult result;

	private readonly ISPCommentStorage CommentStorage;

	internal List<SPComment> Comments => Result.Comments;

	internal string SkipToken => Result.PageInfo;

	internal bool HasNextLink => Result.HasNextLink;

	internal long TotalCount => Result.TotalCount;

	private CommentQueryResult Result
	{
		get
		{
			if (result == null)
			{
				if (!CommentedItem.EffectiveCommentsDisabled)
				{
					result = CommentStorage.GetComments(CommentedItem, query);
				}
				else
				{
					result = new CommentQueryResult
					{
						Comments = new List<SPComment>()
					};
				}
			}
			return result;
		}
		set
		{
			result = value;
		}
	}

	internal SPCommentCollection(SPListItem commentedItem, CommentQuery query, ISPCommentStorage commentStorage = null)
	{
		CommentedItem = commentedItem;
		this.query = query;
		if (commentStorage == null)
		{
			CommentStorage = SPCommentStorageFactory.GetCommentStorage(CommentedItem);
		}
	}

	internal SPCommentCollection(CommentQueryResult result)
	{
		Result = result;
	}

	internal SPCommentCollection(SPListItem commentedItem)
	{
		CommentedItem = commentedItem;
		query = new CommentQuery();
		CommentStorage = SPCommentStorageFactory.GetCommentStorage(CommentedItem);
	}

	public IEnumerator<SPComment> GetEnumerator()
	{
		if (Comments != null)
		{
			return Comments.GetEnumerator();
		}
		return Enumerable.Empty<SPComment>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal SPComment GetById(int id)
	{
		return CommentStorage.GetComment(CommentedItem, id);
	}

	internal SPComment AddComment(CommentData commentData)
	{
		ValidateCanAddComment();
		ValidateCommentData(commentData);
		AddCommentResult addCommentResult = CommentStorage.AddComment(CommentedItem, commentData);
		if (addCommentResult.ActivityAttributes != null && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsNotifications))
		{
			CommentNotificationInfo state = new CommentNotificationInfo(addCommentResult.Comment, addCommentResult.ActivityAttributes);
			SPThreadPool.QueueUserWorkItemWithCurrentContext(SendNotification, state, CommentedItem.Web.CurrentUser.UserToken);
		}
		return addCommentResult.Comment;
	}

	internal void DeleteAll()
	{
		CommentedItem.CheckPermissions(SPBasePermissions.EditListItems);
		CommentStorage.DeleteComments(CommentedItem);
	}

	private void ValidateCanAddComment()
	{
		if (CommentedItem.FileSystemObjectType != SPFileSystemObjectType.File)
		{
			ULS.SendTraceTag(22119513u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Cannot add comment because item is not a file. FileSystemObjectType = {0}", CommentedItem.FileSystemObjectType);
			throw new NotSupportedException();
		}
		if (!CommentedItem.ParentList.CommentsSupported)
		{
			ULS.SendTraceTag(22904921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Comments are not supported in this list. List template = {0}", CommentedItem.ParentList.BaseTemplate);
			throw new NotSupportedException();
		}
		if (CommentedItem.ParentList.BaseTemplate != SPListTemplateType.WebPageLibrary)
		{
			if ((CommentedItem.EffectiveBasePermissions & (SPBasePermissions.EditListItems | SPBasePermissions.ReviewListItems)) == 0)
			{
				ULS.SendTraceTag(26007494u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Cannot add comment because user doesn't have enough permissions. ListTemplate = {0}. BasePermissions = {1}.", CommentedItem.ParentList.BaseTemplate, CommentedItem.EffectiveBasePermissions);
				throw new SPCommentException(SPResource.GetString("AddCommentNotEnoughPermissions"), SPCommentErrorCode.NotEnoughPermissions);
			}
			return;
		}
		SPCommentsDisabledScope commentsOnSitePagesDisabledScope = CommentedItem.Web.CommentsOnSitePagesDisabledScope;
		if (commentsOnSitePagesDisabledScope != SPCommentsDisabledScope.None)
		{
			ULS.SendTraceTag(22119512u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Cannot add comment because comments are disabled for this item. ListTemplate = {0}. SiteId = {1}. WebId = {2}. ItemId = {3}", CommentedItem.ParentList.BaseTemplate, CommentedItem.Web.Site.ID, CommentedItem.Web.ID, CommentedItem.UniqueId);
			switch (commentsOnSitePagesDisabledScope)
			{
			case SPCommentsDisabledScope.Web:
				throw new SPCommentException(SPResource.GetString("CommentsOnSitePagesDisabledInSite"), SPCommentErrorCode.CommentsDisabledOnWeb);
			case SPCommentsDisabledScope.Site:
				throw new SPCommentException(SPResource.GetString("CommentsOnSitePagesDisabledInSiteCollection"), SPCommentErrorCode.CommentsDisabledOnSite);
			default:
				throw new SPCommentException(SPResource.GetString("CommentsOnSitePagesDisabledInTenant"), SPCommentErrorCode.CommentsDisabledOnTenant);
			}
		}
	}

	private static void ValidateCommentData(CommentData comment)
	{
		if (comment == null)
		{
			throw new ArgumentNullException("comment");
		}
		if (string.IsNullOrWhiteSpace(comment.Text))
		{
			throw new SPCommentException(SPResource.GetString("CommentTextEmpty"), SPCommentErrorCode.EmptyText);
		}
		if (comment.Text.Length > 2000)
		{
			throw new SPCommentException(SPResource.GetString("CommentTextTooLong"), SPCommentErrorCode.TextTooLong);
		}
	}

	private static void SendNotification(object notificationInfo)
	{
		SendNotification(notificationInfo as CommentNotificationInfo);
	}

	private static void SendNotification(CommentNotificationInfo notificationInfo)
	{
		if (notificationInfo == null)
		{
			ULS.SendTraceTag(24470723u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendNotification. notificationInfo is null, can't send notification.");
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Comments.SendNotification", TaggingUtilities.ReserveTag(24470724u), TaggingUtilities.ReserveTag(24470725u), TaggingUtilities.ReserveTag(24470726u), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_SendNotification);
		try
		{
			using SPSite sPSite = new SPSite(notificationInfo.SiteId);
			using SPWeb sPWeb = sPSite.OpenWeb(notificationInfo.WebId);
			SPList sPList = sPWeb.Lists[notificationInfo.ListId];
			SPListItem itemById = sPList.GetItemById(notificationInfo.CommentedItemId);
			SPActivityObject sPActivityObject = SPActivityObject.CreateSPCommentActivityObject(itemById, notificationInfo.Comment, sPWeb.CurrentUser, notificationInfo.CommentUri);
			sPActivityObject.ActivityCreationAttributes = notificationInfo.ActivityAttributes;
			sPActivityObject.ShouldNotRecord = true;
			SPActivityController.ProcessActivity(sPActivityObject);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
		}
	}
}
