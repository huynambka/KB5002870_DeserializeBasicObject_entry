using System;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200115C RID: 4444
	[ClientCallableType(Name = "comment", ServerTypeId = "CF92A455-8511-4D0F-A0C2-22F4406CD04B", EntityKeyPropertyNames = "Id", DeleteMethodClientName = "DeleteComment", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class CommentEntity
	{
		// Token: 0x0600B1F0 RID: 45552 RVA: 0x0047B922 File Offset: 0x00479B22
		internal CommentEntity(SPComment comment)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			this.comment = comment;
		}

		// Token: 0x17003567 RID: 13671
		// (get) Token: 0x0600B1F1 RID: 45553 RVA: 0x0047B93F File Offset: 0x00479B3F
		[ClientCallableProperty(Name = "id")]
		internal string Id
		{
			get
			{
				return this.comment.Id;
			}
		}

		// Token: 0x17003568 RID: 13672
		// (get) Token: 0x0600B1F2 RID: 45554 RVA: 0x0047B94C File Offset: 0x00479B4C
		[ClientCallableProperty(Name = "text")]
		internal string Text
		{
			get
			{
				return this.comment.Text;
			}
		}

		// Token: 0x17003569 RID: 13673
		// (get) Token: 0x0600B1F3 RID: 45555 RVA: 0x0047B959 File Offset: 0x00479B59
		[ClientCallableProperty(Name = "author")]
		internal Microsoft.SharePoint.Sharing.Principal Author
		{
			get
			{
				return new Microsoft.SharePoint.Sharing.Principal(this.comment.OwnerInfo);
			}
		}

		// Token: 0x1700356A RID: 13674
		// (get) Token: 0x0600B1F4 RID: 45556 RVA: 0x0047B96B File Offset: 0x00479B6B
		[ClientCallableProperty(Name = "listId")]
		internal Guid ListId
		{
			get
			{
				return this.comment.CommentedItem.ParentList.ID;
			}
		}

		// Token: 0x1700356B RID: 13675
		// (get) Token: 0x0600B1F5 RID: 45557 RVA: 0x0047B982 File Offset: 0x00479B82
		[ClientCallableProperty(Name = "itemId")]
		internal int ItemId
		{
			get
			{
				return this.comment.CommentedItem.ID;
			}
		}

		// Token: 0x1700356C RID: 13676
		// (get) Token: 0x0600B1F6 RID: 45558 RVA: 0x0047B994 File Offset: 0x00479B94
		[ClientCallableProperty(Name = "createdDate")]
		internal DateTime CreatedDate
		{
			get
			{
				return this.comment.CreatedDate;
			}
		}

		// Token: 0x1700356D RID: 13677
		// (get) Token: 0x0600B1F7 RID: 45559 RVA: 0x0047B9A1 File Offset: 0x00479BA1
		[ClientCallableProperty(Name = "parentId")]
		internal string ParentId
		{
			get
			{
				return this.comment.ParentId;
			}
		}

		// Token: 0x1700356E RID: 13678
		// (get) Token: 0x0600B1F8 RID: 45560 RVA: 0x0047B9AE File Offset: 0x00479BAE
		[ClientCallableProperty(Name = "isReply")]
		internal bool IsReply
		{
			get
			{
				return this.comment.IsReply;
			}
		}

		// Token: 0x1700356F RID: 13679
		// (get) Token: 0x0600B1F9 RID: 45561 RVA: 0x0047B9BB File Offset: 0x00479BBB
		[ClientCallableProperty(Name = "replyCount")]
		internal int ReplyCount
		{
			get
			{
				return this.comment.ReplyCount;
			}
		}

		// Token: 0x17003570 RID: 13680
		// (get) Token: 0x0600B1FA RID: 45562 RVA: 0x0047B9C8 File Offset: 0x00479BC8
		[ClientCallableProperty(Name = "replies")]
		internal ReplyEntitySet Replies
		{
			get
			{
				return new ReplyEntitySet(this.comment);
			}
		}

		// Token: 0x17003571 RID: 13681
		// (get) Token: 0x0600B1FB RID: 45563 RVA: 0x0047B9D5 File Offset: 0x00479BD5
		[ClientCallableProperty(Name = "isLikedByUser")]
		internal bool IsLikedByUser
		{
			get
			{
				return this.comment.IsLikedByUser;
			}
		}

		// Token: 0x17003572 RID: 13682
		// (get) Token: 0x0600B1FC RID: 45564 RVA: 0x0047B9E2 File Offset: 0x00479BE2
		[ClientCallableProperty(Name = "likeCount")]
		internal int LikeCount
		{
			get
			{
				return this.comment.LikeCount;
			}
		}

		// Token: 0x17003573 RID: 13683
		// (get) Token: 0x0600B1FD RID: 45565 RVA: 0x0047B9EF File Offset: 0x00479BEF
		[ClientCallableProperty(Name = "likedBy")]
		internal LikeEntitySet LikedBy
		{
			get
			{
				return new LikeEntitySet(this.comment, null);
			}
		}

		// Token: 0x17003574 RID: 13684
		// (get) Token: 0x0600B1FE RID: 45566 RVA: 0x0047B9FD File Offset: 0x00479BFD
		[ClientCallableProperty(Name = "mentions")]
		internal Identity[] Mentions
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600B1FF RID: 45567 RVA: 0x0047BA00 File Offset: 0x00479C00
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Like()
		{
			if (!CommentsUtils.IsCommentLikesFeatureEnabled(this.comment.CommentedItem.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(23961804U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentEntity.Like() returning since CommentLikes feature is disabled");
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntity.Like()", TaggingUtilities.ReserveTag(23875808U), TaggingUtilities.ReserveTag(23875809U), TaggingUtilities.ReserveTag(23875810U), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_Like, SPLogType.Engagement, null))
			{
				try
				{
					this.comment.Like();
					spreliabilityMonitor.Success(null);
				}
				catch (SPCommentException ex)
				{
					if (ex.ErrorCode == SPCommentErrorCode.CommentLikeLimitExceeded)
					{
						ClientServiceException ex2 = new ClientServiceException("LikeCount limit exceeded", ex);
						ex2.ErrorInformation = new ErrorInformation();
						ex2.ErrorInformation.Message = "LikeCount limit exceeded";
						ex2.ErrorInformation.RESTfulErrorCode = "507";
						ex2.ErrorInformation.HttpStatusCode = new HttpStatusCode?((HttpStatusCode)507);
						ex2.ErrorInformation.ErrorValue = "Insufficient Storage";
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23875811U), ex2, null);
						throw ex2;
					}
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
		}

		// Token: 0x0600B200 RID: 45568 RVA: 0x0047BB64 File Offset: 0x00479D64
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Unlike()
		{
			if (!CommentsUtils.IsCommentLikesFeatureEnabled(this.comment.CommentedItem.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(23961805U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CommentEntity.Unlike() returning since CommentLikes feature is disabled");
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntity.Unlike()", TaggingUtilities.ReserveTag(23875840U), TaggingUtilities.ReserveTag(23875841U), TaggingUtilities.ReserveTag(23875842U), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_Unlike, SPLogType.Engagement, null))
			{
				try
				{
					this.comment.Unlike();
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
		}

		// Token: 0x0600B201 RID: 45569 RVA: 0x0047BC34 File Offset: 0x00479E34
		[ClientCallableMethod(RemoveThisObjectFromParentCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
		internal void DeleteComment()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntity.DeleteComment()", TaggingUtilities.ReserveTag(21377633U), TaggingUtilities.ReserveTag(21377634U), TaggingUtilities.ReserveTag(21377635U), SPLogType.Engagement, null))
			{
				try
				{
					this.comment.Delete();
					spreliabilityMonitor.Success(null);
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21377664U), ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
		}

		// Token: 0x17003575 RID: 13685
		// (get) Token: 0x0600B202 RID: 45570 RVA: 0x0047BCD4 File Offset: 0x00479ED4
		internal Uri UrlPath
		{
			get
			{
				string text = string.Format("{0}/_api/web/lists('{1}')/GetItemById({2})/Comments({3})", new object[]
				{
					this.comment.CommentedItem.Web.Url,
					this.ListId,
					this.ItemId,
					this.Id
				});
				return new Uri(text, UriKind.Absolute);
			}
		}

		// Token: 0x040065D0 RID: 26064
		private SPComment comment;
	}
}
