using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001170 RID: 4464
	internal class SPCommentCollection : IEnumerable<SPComment>, IEnumerable
	{
		// Token: 0x0600B2CB RID: 45771 RVA: 0x0047D834 File Offset: 0x0047BA34
		internal SPCommentCollection(SPListItem commentedItem, CommentQuery query, ISPCommentStorage commentStorage = null)
		{
			this.CommentedItem = commentedItem;
			this.query = query;
			if (commentStorage == null)
			{
				this.CommentStorage = SPCommentStorageFactory.GetCommentStorage(this.CommentedItem);
			}
		}

		// Token: 0x0600B2CC RID: 45772 RVA: 0x0047D85E File Offset: 0x0047BA5E
		internal SPCommentCollection(CommentQueryResult result)
		{
			this.Result = result;
		}

		// Token: 0x0600B2CD RID: 45773 RVA: 0x0047D86D File Offset: 0x0047BA6D
		internal SPCommentCollection(SPListItem commentedItem)
		{
			this.CommentedItem = commentedItem;
			this.query = new CommentQuery();
			this.CommentStorage = SPCommentStorageFactory.GetCommentStorage(this.CommentedItem);
		}

		// Token: 0x0600B2CE RID: 45774 RVA: 0x0047D898 File Offset: 0x0047BA98
		public IEnumerator<SPComment> GetEnumerator()
		{
			if (this.Comments != null)
			{
				return this.Comments.GetEnumerator();
			}
			return Enumerable.Empty<SPComment>().GetEnumerator();
		}

		// Token: 0x0600B2CF RID: 45775 RVA: 0x0047D8BD File Offset: 0x0047BABD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170035C4 RID: 13764
		// (get) Token: 0x0600B2D0 RID: 45776 RVA: 0x0047D8C5 File Offset: 0x0047BAC5
		internal List<SPComment> Comments
		{
			get
			{
				return this.Result.Comments;
			}
		}

		// Token: 0x170035C5 RID: 13765
		// (get) Token: 0x0600B2D1 RID: 45777 RVA: 0x0047D8D2 File Offset: 0x0047BAD2
		internal string SkipToken
		{
			get
			{
				return this.Result.PageInfo;
			}
		}

		// Token: 0x170035C6 RID: 13766
		// (get) Token: 0x0600B2D2 RID: 45778 RVA: 0x0047D8DF File Offset: 0x0047BADF
		internal bool HasNextLink
		{
			get
			{
				return this.Result.HasNextLink;
			}
		}

		// Token: 0x170035C7 RID: 13767
		// (get) Token: 0x0600B2D3 RID: 45779 RVA: 0x0047D8EC File Offset: 0x0047BAEC
		internal long TotalCount
		{
			get
			{
				return this.Result.TotalCount;
			}
		}

		// Token: 0x170035C8 RID: 13768
		// (get) Token: 0x0600B2D4 RID: 45780 RVA: 0x0047D8FC File Offset: 0x0047BAFC
		// (set) Token: 0x0600B2D5 RID: 45781 RVA: 0x0047D95B File Offset: 0x0047BB5B
		private CommentQueryResult Result
		{
			get
			{
				if (this.result == null)
				{
					if (!this.CommentedItem.EffectiveCommentsDisabled)
					{
						this.result = this.CommentStorage.GetComments(this.CommentedItem, this.query);
					}
					else
					{
						this.result = new CommentQueryResult
						{
							Comments = new List<SPComment>()
						};
					}
				}
				return this.result;
			}
			set
			{
				this.result = value;
			}
		}

		// Token: 0x0600B2D6 RID: 45782 RVA: 0x0047D964 File Offset: 0x0047BB64
		internal SPComment GetById(int id)
		{
			return this.CommentStorage.GetComment(this.CommentedItem, id);
		}

		// Token: 0x0600B2D7 RID: 45783 RVA: 0x0047D978 File Offset: 0x0047BB78
		internal SPComment AddComment(CommentData commentData)
		{
			this.ValidateCanAddComment();
			SPCommentCollection.ValidateCommentData(commentData);
			AddCommentResult addCommentResult = this.CommentStorage.AddComment(this.CommentedItem, commentData);
			if (addCommentResult.ActivityAttributes != null && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsNotifications))
			{
				SPCommentCollection.CommentNotificationInfo commentNotificationInfo = new SPCommentCollection.CommentNotificationInfo(addCommentResult.Comment, addCommentResult.ActivityAttributes);
				SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(SPCommentCollection.SendNotification), commentNotificationInfo, this.CommentedItem.Web.CurrentUser.UserToken);
			}
			return addCommentResult.Comment;
		}

		// Token: 0x0600B2D8 RID: 45784 RVA: 0x0047DA04 File Offset: 0x0047BC04
		internal void DeleteAll()
		{
			this.CommentedItem.CheckPermissions(SPBasePermissions.EditListItems);
			this.CommentStorage.DeleteComments(this.CommentedItem);
		}

		// Token: 0x0600B2D9 RID: 45785 RVA: 0x0047DA24 File Offset: 0x0047BC24
		private void ValidateCanAddComment()
		{
			if (this.CommentedItem.FileSystemObjectType != SPFileSystemObjectType.File)
			{
				ULS.SendTraceTag(22119513U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Cannot add comment because item is not a file. FileSystemObjectType = {0}", new object[] { this.CommentedItem.FileSystemObjectType });
				throw new NotSupportedException();
			}
			if (!this.CommentedItem.ParentList.CommentsSupported)
			{
				ULS.SendTraceTag(22904921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Comments are not supported in this list. List template = {0}", new object[] { this.CommentedItem.ParentList.BaseTemplate });
				throw new NotSupportedException();
			}
			if (this.CommentedItem.ParentList.BaseTemplate != SPListTemplateType.WebPageLibrary)
			{
				if ((this.CommentedItem.EffectiveBasePermissions & (SPBasePermissions.EditListItems | SPBasePermissions.ReviewListItems)) == SPBasePermissions.EmptyMask)
				{
					ULS.SendTraceTag(26007494U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Cannot add comment because user doesn't have enough permissions. ListTemplate = {0}. BasePermissions = {1}.", new object[]
					{
						this.CommentedItem.ParentList.BaseTemplate,
						this.CommentedItem.EffectiveBasePermissions
					});
					throw new SPCommentException(SPResource.GetString("AddCommentNotEnoughPermissions", new object[0]), SPCommentErrorCode.NotEnoughPermissions);
				}
			}
			else
			{
				SPCommentsDisabledScope commentsOnSitePagesDisabledScope = this.CommentedItem.Web.CommentsOnSitePagesDisabledScope;
				if (commentsOnSitePagesDisabledScope != SPCommentsDisabledScope.None)
				{
					ULS.SendTraceTag(22119512U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCommentCollection.ValidateCanAddComment: Cannot add comment because comments are disabled for this item. ListTemplate = {0}. SiteId = {1}. WebId = {2}. ItemId = {3}", new object[]
					{
						this.CommentedItem.ParentList.BaseTemplate,
						this.CommentedItem.Web.Site.ID,
						this.CommentedItem.Web.ID,
						this.CommentedItem.UniqueId
					});
					if (commentsOnSitePagesDisabledScope == SPCommentsDisabledScope.Web)
					{
						throw new SPCommentException(SPResource.GetString("CommentsOnSitePagesDisabledInSite", new object[0]), SPCommentErrorCode.CommentsDisabledOnWeb);
					}
					if (commentsOnSitePagesDisabledScope == SPCommentsDisabledScope.Site)
					{
						throw new SPCommentException(SPResource.GetString("CommentsOnSitePagesDisabledInSiteCollection", new object[0]), SPCommentErrorCode.CommentsDisabledOnSite);
					}
					throw new SPCommentException(SPResource.GetString("CommentsOnSitePagesDisabledInTenant", new object[0]), SPCommentErrorCode.CommentsDisabledOnTenant);
				}
			}
		}

		// Token: 0x0600B2DA RID: 45786 RVA: 0x0047DC3C File Offset: 0x0047BE3C
		private static void ValidateCommentData(CommentData comment)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			if (string.IsNullOrWhiteSpace(comment.Text))
			{
				throw new SPCommentException(SPResource.GetString("CommentTextEmpty", new object[0]), SPCommentErrorCode.EmptyText);
			}
			if (comment.Text.Length > 2000)
			{
				throw new SPCommentException(SPResource.GetString("CommentTextTooLong", new object[0]), SPCommentErrorCode.TextTooLong);
			}
		}

		// Token: 0x0600B2DB RID: 45787 RVA: 0x0047DCA4 File Offset: 0x0047BEA4
		private static void SendNotification(object notificationInfo)
		{
			SPCommentCollection.SendNotification(notificationInfo as SPCommentCollection.CommentNotificationInfo);
		}

		// Token: 0x0600B2DC RID: 45788 RVA: 0x0047DCB4 File Offset: 0x0047BEB4
		private static void SendNotification(SPCommentCollection.CommentNotificationInfo notificationInfo)
		{
			if (notificationInfo == null)
			{
				ULS.SendTraceTag(24470723U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SendNotification. notificationInfo is null, can't send notification.");
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Comments.SendNotification", TaggingUtilities.ReserveTag(24470724U), TaggingUtilities.ReserveTag(24470725U), TaggingUtilities.ReserveTag(24470726U), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_SendNotification, SPLogType.Engagement, null))
			{
				try
				{
					using (SPSite spsite = new SPSite(notificationInfo.SiteId))
					{
						using (SPWeb spweb = spsite.OpenWeb(notificationInfo.WebId))
						{
							SPList splist = spweb.Lists[notificationInfo.ListId];
							SPListItem itemById = splist.GetItemById(notificationInfo.CommentedItemId);
							SPActivityObject spactivityObject = SPActivityObject.CreateSPCommentActivityObject(itemById, notificationInfo.Comment, spweb.CurrentUser, notificationInfo.CommentUri);
							spactivityObject.ActivityCreationAttributes = notificationInfo.ActivityAttributes;
							spactivityObject.ShouldNotRecord = true;
							SPActivityController.ProcessActivity(spactivityObject);
							spreliabilityMonitor.Success(null);
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
			}
		}

		// Token: 0x04006629 RID: 26153
		private const int MaxCommentLenght = 2000;

		// Token: 0x0400662A RID: 26154
		internal SPListItem CommentedItem;

		// Token: 0x0400662B RID: 26155
		private CommentQuery query;

		// Token: 0x0400662C RID: 26156
		private CommentQueryResult result;

		// Token: 0x0400662D RID: 26157
		private readonly ISPCommentStorage CommentStorage;

		// Token: 0x02001171 RID: 4465
		private class CommentNotificationInfo
		{
			// Token: 0x170035C9 RID: 13769
			// (get) Token: 0x0600B2DD RID: 45789 RVA: 0x0047DDFC File Offset: 0x0047BFFC
			// (set) Token: 0x0600B2DE RID: 45790 RVA: 0x0047DE04 File Offset: 0x0047C004
			public Guid SiteId { get; private set; }

			// Token: 0x170035CA RID: 13770
			// (get) Token: 0x0600B2DF RID: 45791 RVA: 0x0047DE0D File Offset: 0x0047C00D
			// (set) Token: 0x0600B2E0 RID: 45792 RVA: 0x0047DE15 File Offset: 0x0047C015
			public Guid WebId { get; private set; }

			// Token: 0x170035CB RID: 13771
			// (get) Token: 0x0600B2E1 RID: 45793 RVA: 0x0047DE1E File Offset: 0x0047C01E
			// (set) Token: 0x0600B2E2 RID: 45794 RVA: 0x0047DE26 File Offset: 0x0047C026
			public Guid ListId { get; private set; }

			// Token: 0x170035CC RID: 13772
			// (get) Token: 0x0600B2E3 RID: 45795 RVA: 0x0047DE2F File Offset: 0x0047C02F
			// (set) Token: 0x0600B2E4 RID: 45796 RVA: 0x0047DE37 File Offset: 0x0047C037
			public int CommentedItemId { get; private set; }

			// Token: 0x170035CD RID: 13773
			// (get) Token: 0x0600B2E5 RID: 45797 RVA: 0x0047DE40 File Offset: 0x0047C040
			// (set) Token: 0x0600B2E6 RID: 45798 RVA: 0x0047DE48 File Offset: 0x0047C048
			public SPComment Comment { get; private set; }

			// Token: 0x170035CE RID: 13774
			// (get) Token: 0x0600B2E7 RID: 45799 RVA: 0x0047DE51 File Offset: 0x0047C051
			// (set) Token: 0x0600B2E8 RID: 45800 RVA: 0x0047DE59 File Offset: 0x0047C059
			public ActivityCreationAttributes ActivityAttributes { get; private set; }

			// Token: 0x170035CF RID: 13775
			// (get) Token: 0x0600B2E9 RID: 45801 RVA: 0x0047DE62 File Offset: 0x0047C062
			// (set) Token: 0x0600B2EA RID: 45802 RVA: 0x0047DE6A File Offset: 0x0047C06A
			public Uri CommentUri { get; private set; }

			// Token: 0x0600B2EB RID: 45803 RVA: 0x0047DE74 File Offset: 0x0047C074
			public CommentNotificationInfo(SPComment comment, ActivityCreationAttributes activityAttributes)
			{
				if (comment == null)
				{
					throw new ArgumentNullException("comment");
				}
				this.SiteId = comment.CommentedItem.Web.Site.ID;
				this.WebId = comment.CommentedItem.Web.ID;
				this.ListId = comment.CommentedItem.ParentList.ID;
				this.CommentedItemId = comment.CommentedItem.ID;
				this.Comment = comment;
				this.ActivityAttributes = activityAttributes;
				this.CommentUri = comment.Uri;
			}
		}
	}
}
