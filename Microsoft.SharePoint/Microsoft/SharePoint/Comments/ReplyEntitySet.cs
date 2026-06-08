using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200116C RID: 4460
	[ClientCallableType(ServerTypeId = "654CF8E5-C667-46B8-8779-AF0D82828C65", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetCommentsQueryResult", ObjectUrlPathPropertyName = "UrlPath", CollectionCreateEntityMethodClientName = "AddReply", CollectionChildItemType = typeof(CommentEntity))]
	internal class ReplyEntitySet : IEnumerable<CommentEntity>, IEnumerable
	{
		// Token: 0x170035A4 RID: 13732
		// (get) Token: 0x0600B283 RID: 45699 RVA: 0x0047CBE4 File Offset: 0x0047ADE4
		private List<CommentEntity> Comments
		{
			get
			{
				if (this.commentsCache == null)
				{
					this.commentsCache = new List<CommentEntity>();
					foreach (SPComment spcomment in this.collection)
					{
						this.commentsCache.Add(new CommentEntity(spcomment));
					}
				}
				return this.commentsCache;
			}
		}

		// Token: 0x0600B284 RID: 45700 RVA: 0x0047CC54 File Offset: 0x0047AE54
		public IEnumerator<CommentEntity> GetEnumerator()
		{
			if (this.Comments != null)
			{
				return this.Comments.GetEnumerator();
			}
			return Enumerable.Empty<CommentEntity>().GetEnumerator();
		}

		// Token: 0x0600B285 RID: 45701 RVA: 0x0047CC79 File Offset: 0x0047AE79
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600B286 RID: 45702 RVA: 0x0047CC81 File Offset: 0x0047AE81
		internal ReplyEntitySet(SPComment comment)
		{
			this.parent = comment;
			this.collection = this.parent.Replies;
		}

		// Token: 0x0600B287 RID: 45703 RVA: 0x0047CCA4 File Offset: 0x0047AEA4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
		internal CommentEntity AddReply(CommentInformation commentInfo)
		{
			CommentEntity commentEntity2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI.AddReply()", TaggingUtilities.ReserveTag(21377679U), TaggingUtilities.ReserveTag(21377680U), TaggingUtilities.ReserveTag(21377681U), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_AddReply, SPLogType.Engagement, null))
			{
				if (commentInfo == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836500U), "CommentInfo is null", null);
					throw new ArgumentNullException("commentInfo");
				}
				try
				{
					if (this.parent.IsReply)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836501U), "Cannot reply to a reply", null);
						throw new InvalidOperationException("Cannot reply to a reply.");
					}
					CommentData commentData = commentInfo.ToData();
					commentData.ParentComment = this.parent;
					commentData.User = ((this.parent.CommentedItem.Web != null && this.parent.CommentedItem.Web.CurrentUser != null) ? this.parent.CommentedItem.Web.CurrentUser : null);
					SPCommentCollection spcommentCollection = new SPCommentCollection(this.parent.CommentedItem);
					CommentEntity commentEntity = new CommentEntity(spcommentCollection.AddComment(commentData));
					spreliabilityMonitor.Success(null);
					commentEntity2 = commentEntity;
				}
				catch (SPException ex)
				{
					int errorCode = ex.ErrorCode;
					if (errorCode == -2147023080)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36739027U), ex, null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36739028U), ex, null);
					}
					throw;
				}
				catch (SPCommentException ex2)
				{
					switch (ex2.ErrorCode)
					{
					case SPCommentErrorCode.EmptyText:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836502U), ex2, null);
						goto IL_0241;
					case SPCommentErrorCode.TextTooLong:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836503U), ex2, null);
						goto IL_0241;
					case SPCommentErrorCode.CommentsDisabledOnItem:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904917U), ex2, null);
						goto IL_0241;
					case SPCommentErrorCode.CommentsDisabledOnWeb:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904918U), ex2, null);
						goto IL_0241;
					case SPCommentErrorCode.CommentsDisabledOnTenant:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904919U), ex2, null);
						goto IL_0241;
					case SPCommentErrorCode.CommentsDisabledOnSite:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23393232U), ex2, null);
						goto IL_0241;
					case SPCommentErrorCode.NotEnoughPermissions:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(26007493U), ex2, null);
						goto IL_0241;
					}
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22836504U), ex2, null);
					IL_0241:
					throw CommentsUtils.CreateClientServiceException(ex2);
				}
				catch (NotSupportedException ex3)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904920U), ex3, null);
					throw;
				}
				catch (Exception ex4)
				{
					spreliabilityMonitor.UnexpectedFailure(ex4, null);
					throw;
				}
			}
			return commentEntity2;
		}

		// Token: 0x0600B288 RID: 45704 RVA: 0x0047CFA8 File Offset: 0x0047B1A8
		internal RESTfulQueryResult<CommentEntity> GetCommentsQueryResult(RESTfulQuery restfulQuery)
		{
			bool flag = false;
			if (this.collection == null)
			{
				CommentQuery commentQuery = new CommentQuery(restfulQuery, new CommentQuerySortType?(CommentQuerySortType.Created));
				this.collection = this.parent.GetReplies(commentQuery);
				flag = true;
			}
			RESTfulQueryResult<CommentEntity> restfulQueryResult = new RESTfulQueryResult<CommentEntity>(this.Comments);
			restfulQueryResult.InlineCount = new long?(this.collection.TotalCount);
			if (this.collection.HasNextLink)
			{
				if (flag)
				{
					restfulQueryResult.NextPageSkipToken = this.collection.SkipToken;
				}
				else if (string.IsNullOrEmpty(this.collection.SkipToken))
				{
					restfulQueryResult.NextLink = this.UrlPath;
				}
				else
				{
					UriBuilder uriBuilder = new UriBuilder(this.UrlPath);
					UriBuilder uriBuilder2 = uriBuilder;
					uriBuilder2.Query += string.Format("{0}={1}", Uri.EscapeDataString("$skiptoken"), Uri.EscapeDataString(this.collection.SkipToken));
					restfulQueryResult.NextLink = uriBuilder.Uri;
				}
			}
			return restfulQueryResult;
		}

		// Token: 0x170035A5 RID: 13733
		// (get) Token: 0x0600B289 RID: 45705 RVA: 0x0047D098 File Offset: 0x0047B298
		internal Uri UrlPath
		{
			get
			{
				string text = string.Format("{0}/_api/web/lists('{1}')/GetItemById({2})/Comments({3})/replies", new object[]
				{
					this.parent.CommentedItem.Web.Url,
					this.parent.CommentedItem.ParentList.ID,
					this.parent.CommentedItem.ID,
					this.parent.Id
				});
				return new Uri(text, UriKind.Absolute);
			}
		}

		// Token: 0x04006610 RID: 26128
		private SPCommentCollection collection;

		// Token: 0x04006611 RID: 26129
		private SPComment parent;

		// Token: 0x04006612 RID: 26130
		private List<CommentEntity> commentsCache;
	}
}
