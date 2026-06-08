using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200115D RID: 4445
	[ClientCallableType(ServerTypeId = "CD5F0978-E82F-4C1E-80FA-E23ECC819C17", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetCommentsQueryResult", CollectionCreateEntityMethodClientName = "AddComment", CollectionChildItemType = typeof(CommentEntity), IsBeta = true)]
	internal class CommentEntitySet : IEnumerable<CommentEntity>, IEnumerable
	{
		// Token: 0x17003576 RID: 13686
		// (get) Token: 0x0600B203 RID: 45571 RVA: 0x0047BD38 File Offset: 0x00479F38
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

		// Token: 0x17003577 RID: 13687
		// (get) Token: 0x0600B204 RID: 45572 RVA: 0x0047BDA8 File Offset: 0x00479FA8
		private string SkipToken
		{
			get
			{
				return this.collection.SkipToken;
			}
		}

		// Token: 0x17003578 RID: 13688
		// (get) Token: 0x0600B205 RID: 45573 RVA: 0x0047BDB5 File Offset: 0x00479FB5
		private long TotalCount
		{
			get
			{
				return this.collection.TotalCount;
			}
		}

		// Token: 0x0600B206 RID: 45574 RVA: 0x0047BDC2 File Offset: 0x00479FC2
		public IEnumerator<CommentEntity> GetEnumerator()
		{
			if (this.Comments != null)
			{
				return this.Comments.GetEnumerator();
			}
			return Enumerable.Empty<CommentEntity>().GetEnumerator();
		}

		// Token: 0x0600B207 RID: 45575 RVA: 0x0047BDE7 File Offset: 0x00479FE7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600B208 RID: 45576 RVA: 0x0047BDEF File Offset: 0x00479FEF
		internal CommentEntitySet(SPListItem item, CommentQuery query)
		{
			this.collection = new SPCommentCollection(item, query, null);
			this.query = query;
		}

		// Token: 0x0600B209 RID: 45577 RVA: 0x0047BE0C File Offset: 0x0047A00C
		[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
		internal CommentEntity GetById(int id)
		{
			CommentEntity commentEntity2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.GetById()", TaggingUtilities.ReserveTag(21377665U), TaggingUtilities.ReserveTag(21377666U), TaggingUtilities.ReserveTag(21377667U), SPLogType.Engagement, null))
			{
				try
				{
					SPComment byId = this.collection.GetById(id);
					if (byId == null)
					{
						throw this.NotFound("Comment Not Found");
					}
					CommentEntity commentEntity = new CommentEntity(byId);
					spreliabilityMonitor.Success(null);
					commentEntity2 = commentEntity;
				}
				catch (ClientServiceException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21377668U), ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
			return commentEntity2;
		}

		// Token: 0x0600B20A RID: 45578 RVA: 0x0047BECC File Offset: 0x0047A0CC
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
		internal CommentEntity AddComment(CommentInformation commentInfo)
		{
			CommentEntity commentEntity2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.AddComment()", TaggingUtilities.ReserveTag(21377669U), TaggingUtilities.ReserveTag(21377670U), TaggingUtilities.ReserveTag(21377671U), SPComponentId.SharePoint, SPFeatureId.SharePoint_Comments, SPOperationId.SharePoint_Comments_AddComment, SPLogType.Engagement, null))
			{
				if (commentInfo == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836496U), "CommentInfo is null", null);
					throw new ArgumentNullException("commentInfo");
				}
				try
				{
					CommentData commentData = commentInfo.ToData();
					commentData.User = ((this.collection.CommentedItem.Web != null && this.collection.CommentedItem.Web.CurrentUser != null) ? this.collection.CommentedItem.Web.CurrentUser : null);
					SPComment spcomment = this.collection.AddComment(commentData);
					CommentEntity commentEntity = new CommentEntity(spcomment);
					spreliabilityMonitor.Success(null);
					commentEntity2 = commentEntity;
				}
				catch (InvalidOperationException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22119511U), ex, null);
					throw;
				}
				catch (SPException ex2)
				{
					int errorCode = ex2.ErrorCode;
					if (errorCode == -2147023080)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36739025U), ex2, null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36739026U), ex2, null);
					}
					throw;
				}
				catch (SPCommentException ex3)
				{
					switch (ex3.ErrorCode)
					{
					case SPCommentErrorCode.EmptyText:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836497U), ex3, null);
						goto IL_0214;
					case SPCommentErrorCode.TextTooLong:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22836498U), ex3, null);
						goto IL_0214;
					case SPCommentErrorCode.CommentsDisabledOnItem:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904913U), ex3, null);
						goto IL_0214;
					case SPCommentErrorCode.CommentsDisabledOnWeb:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904914U), ex3, null);
						goto IL_0214;
					case SPCommentErrorCode.CommentsDisabledOnTenant:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904915U), ex3, null);
						goto IL_0214;
					case SPCommentErrorCode.CommentsDisabledOnSite:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23393231U), ex3, null);
						goto IL_0214;
					case SPCommentErrorCode.NotEnoughPermissions:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(26007492U), ex3, null);
						goto IL_0214;
					}
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22836499U), ex3, null);
					IL_0214:
					throw CommentsUtils.CreateClientServiceException(ex3);
				}
				catch (NotSupportedException ex4)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22904916U), ex4, null);
					throw;
				}
				catch (Exception ex5)
				{
					spreliabilityMonitor.UnexpectedFailure(ex5, null);
					throw;
				}
			}
			return commentEntity2;
		}

		// Token: 0x0600B20B RID: 45579 RVA: 0x0047C1BC File Offset: 0x0047A3BC
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal bool DeleteAll()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.DeleteAll()", TaggingUtilities.ReserveTag(21377672U), TaggingUtilities.ReserveTag(21377673U), TaggingUtilities.ReserveTag(21377674U), SPLogType.Engagement, null))
			{
				try
				{
					this.collection.DeleteAll();
					spreliabilityMonitor.Success(null);
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21377675U), ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
			return true;
		}

		// Token: 0x0600B20C RID: 45580 RVA: 0x0047C260 File Offset: 0x0047A460
		internal RESTfulQueryResult<CommentEntity> GetCommentsQueryResult(RESTfulQuery query)
		{
			RESTfulQueryResult<CommentEntity> restfulQueryResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsAPI: CommentEntitySet.GetCommentsQueryResult()", TaggingUtilities.ReserveTag(21377676U), TaggingUtilities.ReserveTag(21377677U), TaggingUtilities.ReserveTag(21377678U), SPLogType.Engagement, null))
			{
				try
				{
					RESTfulQueryResult<CommentEntity> restfulQueryResult = new RESTfulQueryResult<CommentEntity>(this.Comments);
					restfulQueryResult.InlineCount = new long?(this.TotalCount);
					if (!string.IsNullOrEmpty(this.SkipToken))
					{
						restfulQueryResult.NextPageSkipToken = this.SkipToken;
					}
					spreliabilityMonitor.Success(null);
					restfulQueryResult2 = restfulQueryResult;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return restfulQueryResult2;
		}

		// Token: 0x0600B20D RID: 45581 RVA: 0x0047C30C File Offset: 0x0047A50C
		private ClientServiceException NotFound(string msg)
		{
			return new ClientServiceException
			{
				ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotFound),
					Message = msg
				}
			};
		}

		// Token: 0x040065D1 RID: 26065
		private SPCommentCollection collection;

		// Token: 0x040065D2 RID: 26066
		private CommentQuery query;

		// Token: 0x040065D3 RID: 26067
		private List<CommentEntity> commentsCache;
	}
}
