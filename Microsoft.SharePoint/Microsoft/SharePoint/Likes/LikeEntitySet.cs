using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C86 RID: 7302
	[ClientCallableType(ServerTypeId = "F6A8FB59-0ACD-44E3-AA48-FFAEA55D1CB6", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetUsersQueryResult", ObjectUrlPathPropertyName = "UrlPath", CollectionChildItemType = typeof(LikeEntity))]
	internal class LikeEntitySet : IEnumerable<LikeEntity>, IEnumerable
	{
		// Token: 0x060120EC RID: 73964 RVA: 0x006F2DEC File Offset: 0x006F0FEC
		internal LikeEntitySet(ILikeableItem item, LikedByQueryResult likedByQueryResult = null)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.LikedByQueryResult = likedByQueryResult;
			this.likeableItem = item;
			this.componentId = SPComponentId.SharePoint;
			string text;
			if (this.likeableItem.ItemType == LikeableItemType.ListItem)
			{
				this.featureId = SPFeatureId.SharePoint_SitePage;
				this.operationId = SPOperationId.SharePoint_SitePage_GetLikedBy;
				text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/lists('{1}')/GetItemById({2})/likedBy", new object[]
				{
					this.likeableItem.ListItem.Web.Url,
					this.likeableItem.ListItem.ParentList.ID,
					this.likeableItem.ListItem.ID
				});
			}
			else
			{
				if (this.likeableItem.ItemType != LikeableItemType.Comment)
				{
					throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "LikeEntitySet does not support type: {0}", new object[] { item.GetType() }));
				}
				this.featureId = SPFeatureId.SharePoint_Comments;
				this.operationId = SPOperationId.SharePoint_Comments_GetLikedBy;
				SPComment spcomment = this.likeableItem as SPComment;
				text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/lists('{1}')/GetItemById({2})/Comments({3})/likedBy", new object[]
				{
					this.likeableItem.ListItem.Web.Url,
					this.likeableItem.ListItem.ParentList.ID,
					this.likeableItem.ListItem.ID,
					spcomment.Id
				});
			}
			this.urlPath = new Uri(text, UriKind.Absolute);
		}

		// Token: 0x170057DD RID: 22493
		// (get) Token: 0x060120ED RID: 73965 RVA: 0x006F2F82 File Offset: 0x006F1182
		// (set) Token: 0x060120EE RID: 73966 RVA: 0x006F2F8A File Offset: 0x006F118A
		internal List<LikeEntity> Likes { get; private set; }

		// Token: 0x170057DE RID: 22494
		// (get) Token: 0x060120EF RID: 73967 RVA: 0x006F2F93 File Offset: 0x006F1193
		// (set) Token: 0x060120F0 RID: 73968 RVA: 0x006F2F9B File Offset: 0x006F119B
		private LikedByQueryResult LikedByQueryResult { get; set; }

		// Token: 0x060120F1 RID: 73969 RVA: 0x006F2FA4 File Offset: 0x006F11A4
		public IEnumerator<LikeEntity> GetEnumerator()
		{
			if (this.Likes == null)
			{
				return Enumerable.Empty<LikeEntity>().GetEnumerator();
			}
			return this.Likes.GetEnumerator();
		}

		// Token: 0x060120F2 RID: 73970 RVA: 0x006F2FC9 File Offset: 0x006F11C9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060120F3 RID: 73971 RVA: 0x006F2FDC File Offset: 0x006F11DC
		internal RESTfulQueryResult<LikeEntity> GetUsersQueryResult(RESTfulQuery query)
		{
			RESTfulQueryResult<LikeEntity> restfulQueryResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("LikesAPI: LikeEntitySet.GetUsersQueryResult()", TaggingUtilities.ReserveTag(24438681U), TaggingUtilities.ReserveTag(24438682U), TaggingUtilities.ReserveTag(24438683U), this.componentId, this.featureId, this.operationId, SPLogType.Engagement, null))
			{
				try
				{
					LikedByQueryResult likedByQueryResult = this.LikedByQueryResult;
					int? num = null;
					if (likedByQueryResult == null)
					{
						LikedByQuery likedByQuery = new LikedByQuery(query);
						likedByQueryResult = this.likeableItem.GetLikedBy(likedByQuery);
					}
					else if (likedByQueryResult.LikesInfo != null)
					{
						num = new int?(likedByQueryResult.LikesInfo.Count);
					}
					List<LikeEntity> list;
					if (likedByQueryResult.LikesInfo == null)
					{
						list = new List<LikeEntity>();
					}
					else
					{
						list = likedByQueryResult.LikesInfo.ConvertAll<LikeEntity>((SPLikeInformation likeInfo) => new LikeEntity(likeInfo));
					}
					this.Likes = list;
					RESTfulQueryResult<LikeEntity> restfulQueryResult = new RESTfulQueryResult<LikeEntity>(this.Likes);
					restfulQueryResult.InlineCount = likedByQueryResult.TotalCount;
					string skipToken = likedByQueryResult.SkipToken;
					if (!string.IsNullOrEmpty(skipToken))
					{
						if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.RequestProcessor != null && !string.IsNullOrWhiteSpace(RESTfulOperationContext.Current.RequestProcessor.RequestPath) && RESTfulOperationContext.Current.RequestProcessor.RequestPath.EndsWith("/likedby", StringComparison.OrdinalIgnoreCase))
						{
							restfulQueryResult.NextPageSkipToken = skipToken;
						}
						else
						{
							UriBuilder uriBuilder = new UriBuilder(this.UrlPath);
							string text = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[]
							{
								Uri.EscapeDataString("$skiptoken"),
								Uri.EscapeDataString(skipToken)
							});
							if (num != null)
							{
								text += string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[]
								{
									Uri.EscapeDataString("$top"),
									num.Value
								});
							}
							UriBuilder uriBuilder2 = uriBuilder;
							uriBuilder2.Query += text;
							restfulQueryResult.NextLink = uriBuilder.Uri;
						}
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

		// Token: 0x170057DF RID: 22495
		// (get) Token: 0x060120F4 RID: 73972 RVA: 0x006F323C File Offset: 0x006F143C
		internal Uri UrlPath
		{
			get
			{
				return this.urlPath;
			}
		}

		// Token: 0x0400BC86 RID: 48262
		private readonly ILikeableItem likeableItem;

		// Token: 0x0400BC87 RID: 48263
		private readonly SPComponentId componentId;

		// Token: 0x0400BC88 RID: 48264
		private readonly SPFeatureId featureId;

		// Token: 0x0400BC89 RID: 48265
		private readonly SPOperationId operationId;

		// Token: 0x0400BC8A RID: 48266
		private readonly Uri urlPath;
	}
}
