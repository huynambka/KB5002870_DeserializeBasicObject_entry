using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Comments.Storage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Likes.Storage;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001176 RID: 4470
	internal class SPCommentList : ISPCommentStorage, IDisposable, ISPLikeableItemLikesStorage
	{
		// Token: 0x170035E7 RID: 13799
		// (get) Token: 0x0600B31F RID: 45855 RVA: 0x0047E0A6 File Offset: 0x0047C2A6
		// (set) Token: 0x0600B320 RID: 45856 RVA: 0x0047E0AE File Offset: 0x0047C2AE
		private SPWeb Web { get; set; }

		// Token: 0x170035E8 RID: 13800
		// (get) Token: 0x0600B321 RID: 45857 RVA: 0x0047E0B7 File Offset: 0x0047C2B7
		// (set) Token: 0x0600B322 RID: 45858 RVA: 0x0047E0BF File Offset: 0x0047C2BF
		private SPWeb WebAsSystem { get; set; }

		// Token: 0x170035E9 RID: 13801
		// (get) Token: 0x0600B323 RID: 45859 RVA: 0x0047E0C8 File Offset: 0x0047C2C8
		// (set) Token: 0x0600B324 RID: 45860 RVA: 0x0047E0D0 File Offset: 0x0047C2D0
		private SPSite SiteAsSystem { get; set; }

		// Token: 0x170035EA RID: 13802
		// (get) Token: 0x0600B325 RID: 45861 RVA: 0x0047E0D9 File Offset: 0x0047C2D9
		private SPList CommentList
		{
			get
			{
				if (this.m_commentList == null)
				{
					this.m_commentList = this.GetList();
				}
				return this.m_commentList;
			}
		}

		// Token: 0x170035EB RID: 13803
		// (get) Token: 0x0600B326 RID: 45862 RVA: 0x0047E0F5 File Offset: 0x0047C2F5
		// (set) Token: 0x0600B327 RID: 45863 RVA: 0x0047E0FD File Offset: 0x0047C2FD
		private bool FallbackToDBStorage { get; set; }

		// Token: 0x170035EC RID: 13804
		// (get) Token: 0x0600B328 RID: 45864 RVA: 0x0047E106 File Offset: 0x0047C306
		// (set) Token: 0x0600B329 RID: 45865 RVA: 0x0047E10E File Offset: 0x0047C30E
		private ILikeableItem LikeableItem { get; set; }

		// Token: 0x0600B32A RID: 45866 RVA: 0x0047E118 File Offset: 0x0047C318
		public SPCommentList(SPWeb web, bool fallbackToDBStorage = false)
		{
			this.Web = web;
			this.isCommentLikesFeatureEnabled = CommentsUtils.IsCommentLikesFeatureEnabled(this.Web.Site.SiteSubscription);
			this.isPageLikesFeatureEnabled = LikesUtils.IsPageLikesFeatureEnabled(this.Web.Site.SiteSubscription);
			this.FallbackToDBStorage = fallbackToDBStorage;
		}

		// Token: 0x0600B32B RID: 45867 RVA: 0x0047E16F File Offset: 0x0047C36F
		internal SPCommentList(ILikeableItem item, bool fallbackToDBStorage = false)
			: this(item.ListItem.Web, fallbackToDBStorage)
		{
			this.LikeableItem = item;
		}

		// Token: 0x0600B32C RID: 45868 RVA: 0x0047E18C File Offset: 0x0047C38C
		public AddCommentResult AddComment(SPListItem commentedItem, CommentData commentData)
		{
			AddCommentResult addCommentResult2;
			using (new SPMonitoredScope("SPCommentList.AddComment()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(5)
			}))
			{
				if (commentData == null)
				{
					throw new ArgumentNullException("commentData");
				}
				if (commentedItem == null)
				{
					throw new ArgumentNullException("commentedItem");
				}
				if (string.IsNullOrEmpty(commentData.Text))
				{
					throw new ArgumentNullException("commentData.Text");
				}
				if (commentData.User == null)
				{
					throw new ArgumentNullException("commentData.User");
				}
				AddCommentResult addCommentResult = new AddCommentResult();
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					if (!this.FallbackToDBStorage || this.CommentList != null)
					{
						this.EnsureCommentsList();
						SPListItem splistItem = null;
						string text = "0";
						bool flag = false;
						SPListItemCollection items = this.CommentList.GetItems(SPQuery.TrivialQueryUtc);
						SPListItem splistItem2;
						SPListItem splistItem3;
						if (commentData.ParentComment != null)
						{
							try
							{
								flag = true;
								text = commentData.ParentComment.Id;
								splistItem = this.GetItemByIdDatesInUTC(int.Parse(text, CultureInfo.InvariantCulture));
								splistItem2 = this.GetCommentedItemRootFolder(commentedItem, false);
							}
							catch (ArgumentException ex)
							{
								ULS.SendTraceTag(21804257U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the parent comment. Exception = {0}", new object[] { ex });
								throw new InvalidOperationException("Invalid parent comment.");
							}
							SPFolder folder = splistItem.Folder;
							SPCommentList.ValidateCommentsSettings(splistItem2);
							splistItem3 = items.Add(folder.ServerRelativePath, SPFileSystemObjectType.File, SPResourcePath.FromDecodedUrl(Guid.NewGuid().ToString()));
						}
						else
						{
							if (this.FallbackToDBStorage)
							{
								splistItem2 = this.GetCommentedItemRootFolder(commentedItem, false);
								if (splistItem2 == null)
								{
									goto IL_0368;
								}
							}
							else
							{
								splistItem2 = this.GetCommentedItemRootFolder(commentedItem, true);
							}
							SPCommentList.ValidateCommentsSettings(splistItem2);
							splistItem3 = items.Add(splistItem2.Folder.ServerRelativePath, SPFileSystemObjectType.Folder, SPResourcePath.FromDecodedUrl(Guid.NewGuid().ToString()));
						}
						splistItem3["Text"] = commentData.Text;
						splistItem3["Owner"] = commentData.User;
						splistItem3["OwnerType"] = (int)this.GetUserType(commentData.User);
						splistItem3["ListId"] = commentedItem.ParentList.ID;
						splistItem3["ItemId"] = commentedItem.ID;
						splistItem3["ItemGuid"] = commentedItem.UniqueId;
						splistItem3["ParentId"] = text;
						splistItem3["IsReply"] = flag;
						splistItem3["RecentReplyIds"] = string.Empty;
						splistItem3["LatestReplyDate"] = DateTime.UtcNow;
						splistItem3["LikeCount"] = 0;
						splistItem3["LikedBy"] = null;
						splistItem3.Update();
						IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUserUtility.GetPrincipalInfoByIds(commentedItem.Web, new List<int> { commentData.User.ID }, false);
						SPPrincipalInfo spprincipalInfo = principalInfoByIds[commentData.User.ID];
						SPComment spcomment = this.ListItemToSPComment(commentedItem, splistItem3, spprincipalInfo, splistItem);
						if (spcomment.IsReply)
						{
							this.UpdateParentAddReply(splistItem, spcomment);
							this.UpdateCommentedItemRootAddReply(splistItem2);
						}
						ULS.SendTraceTag(21804258U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully added a new comment.");
						addCommentResult.Comment = spcomment;
						addCommentResult.ActivityAttributes = SPCommentList.RecordActivity(spcomment);
						SPReliabilityMonitorBase.WriteUsageTag(36739029U, "Added comment in SPList", null, default(Guid), null, null);
						return addCommentResult;
					}
				}
				IL_0368:
				SPCommentStorage spcommentStorage = new SPCommentStorage();
				addCommentResult2 = spcommentStorage.AddComment(commentedItem, commentData);
			}
			return addCommentResult2;
		}

		// Token: 0x0600B32D RID: 45869 RVA: 0x0047E570 File Offset: 0x0047C770
		public void SaveComment(SPComment comment)
		{
			using (new SPMonitoredScope("SPCommentList.SaveComment()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(2)
			}))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					if (this.CommentList == null)
					{
						throw new InvalidOperationException();
					}
					if (comment == null)
					{
						throw new ArgumentNullException("comment");
					}
					SPListItem splistItem = null;
					try
					{
						splistItem = this.GetItemByIdDatesInUTC(int.Parse(comment.Id));
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(21804259U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment. Exception = {0}", new object[] { ex });
						throw;
					}
					this.SPCommentToListItem(comment, ref splistItem);
					splistItem.Update();
				}
				ULS.SendTraceTag(21804288U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully saved the comment.");
			}
		}

		// Token: 0x0600B32E RID: 45870 RVA: 0x0047E674 File Offset: 0x0047C874
		public void DeleteComment(SPComment comment)
		{
			using (new SPMonitoredScope("SPCommentList.DeleteComment()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(5)
			}))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					if (this.CommentList == null)
					{
						throw new InvalidOperationException();
					}
					try
					{
						SPListItem itemById = this.CommentList.GetItemById(int.Parse(comment.Id));
						itemById.Recycle();
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(21804289U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not delete the comment. Exception = {0}", new object[] { ex });
						throw;
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(21804290U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not find the comment. Exception = {0}", new object[] { ex2 });
						throw;
					}
					if (comment.IsReply)
					{
						SPListItem itemByIdDatesInUTC = this.GetItemByIdDatesInUTC(int.Parse(comment.ParentId));
						this.UpdateParentDeleteReply(itemByIdDatesInUTC, comment);
						this.UpdateCommentedItemRootDeleteReply(comment.CommentedItem);
					}
					else
					{
						this.UpdateCommentedItemRootDeleteComment(comment);
					}
				}
				ULS.SendTraceTag(21804291U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully deleted the comment.");
			}
		}

		// Token: 0x0600B32F RID: 45871 RVA: 0x0047E7D8 File Offset: 0x0047C9D8
		public void DeleteComments(SPListItem item)
		{
			using (new SPMonitoredScope("SPCommentList.DeleteComments()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(3)
			}))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					if (this.CommentList == null)
					{
						throw new InvalidOperationException();
					}
					SPFolder folder = this.GetFolder(item, false);
					if (folder == null)
					{
						ULS.SendTraceTag(21804292U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment folder.");
						return;
					}
					try
					{
						folder.Recycle();
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(21804293U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not delete comments. Exception = {0}", new object[] { ex });
						throw;
					}
				}
				ULS.SendTraceTag(21804294U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully deleted comments.");
			}
		}

		// Token: 0x0600B330 RID: 45872 RVA: 0x0047E8D8 File Offset: 0x0047CAD8
		public SPComment GetComment(SPListItem commentedItem, int id)
		{
			SPComment spcomment;
			using (new SPMonitoredScope("SPCommentList.GetComment()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(1)
			}))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					if (this.CommentList == null)
					{
						spcomment = null;
					}
					else
					{
						SPListItem splistItem = null;
						try
						{
							splistItem = this.GetItemByIdDatesInUTC(id);
						}
						catch (ArgumentException ex)
						{
							ULS.SendTraceTag(21804295U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment. Exception = {0}", new object[] { ex });
							return null;
						}
						SPComment spcomment2 = this.ListItemToSPComment(commentedItem, splistItem, null, null);
						if (spcomment2.CommentBelongsToItem(commentedItem))
						{
							ULS.SendTraceTag(21804296U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully retrieved a comment.");
							spcomment = spcomment2;
						}
						else
						{
							ULS.SendTraceTag(21804297U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comment does not belong to the item. Comment Id = {0}", new object[] { id });
							spcomment = null;
						}
					}
				}
			}
			return spcomment;
		}

		// Token: 0x0600B331 RID: 45873 RVA: 0x0047EA3C File Offset: 0x0047CC3C
		public CommentQueryResult GetComments(SPListItem commentedItem, CommentQuery query)
		{
			CommentQueryResult commentQueryResult2;
			using (new SPMonitoredScope("SPCommentList.GetComments()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(10)
			}))
			{
				if (query == null)
				{
					throw new ArgumentNullException("query");
				}
				if (commentedItem == null)
				{
					throw new ArgumentNullException("commentedItem");
				}
				CommentQueryResult commentQueryResult = new CommentQueryResult();
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					if (this.CommentList == null)
					{
						commentQueryResult2 = commentQueryResult;
					}
					else
					{
						SPQuery spquery = new SPQuery();
						SPListItem commentedItemRootFolder = this.GetCommentedItemRootFolder(commentedItem, false);
						if (commentedItemRootFolder == null)
						{
							commentQueryResult2 = commentQueryResult;
						}
						else if (SPCommentList.AreCommentsDisabled(commentedItemRootFolder))
						{
							ULS.SendTraceTag(22904922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comments are disabled on item.");
							commentQueryResult2 = commentQueryResult;
						}
						else
						{
							SPFolder folder = commentedItemRootFolder.Folder;
							spquery.Folder = folder;
							int num = this.GetCommentCount(commentedItemRootFolder, query.IncludeNumberOfRepliesInCount);
							if (CommentsUtils.IsCommentsOrderByCreatedDateEnabled(commentedItem.Web.Site.SiteSubscription))
							{
								spquery.Query = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
							}
							else
							{
								spquery.Query = "<OrderBy><FieldRef Name=\"LatestReplyDate\" Ascending=\"FALSE\" /></OrderBy>";
							}
							spquery.ExpandUserField = true;
							spquery.DatesInUtc = true;
							if (query.GetReplies)
							{
								SPListItem itemById = this.CommentList.GetItemById(int.Parse(query.CommentId));
								spquery.Folder = itemById.Folder;
								num = itemById.Folder.ItemCount;
								spquery.Query = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
							}
							uint num2 = 30U;
							if (query.Limit > 200)
							{
								query.Limit = 200;
							}
							if (query.Limit != 0)
							{
								num2 = (uint)query.Limit;
							}
							spquery.RowLimit = num2;
							commentQueryResult.Limit = (int)num2;
							commentQueryResult.TotalCount = (long)num;
							if (!string.IsNullOrEmpty(query.SkipToken))
							{
								spquery.ListItemCollectionPosition = new SPListItemCollectionPosition(query.SkipToken);
							}
							ULS.SendTraceTag(21804298U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPQuery for GetComments. `{0}`", new object[] { spquery });
							SPListItemCollection items = this.CommentList.GetItems(spquery);
							Dictionary<SPComment, SPListItem> dictionary = new Dictionary<SPComment, SPListItem>();
							foreach (object obj in items)
							{
								SPListItem splistItem = (SPListItem)obj;
								SPComment spcomment = this.ListItemToSPComment(commentedItem, splistItem, null, null);
								commentQueryResult.Comments.Add(spcomment);
								dictionary.Add(spcomment, splistItem);
							}
							if (items.ListItemCollectionPosition != null)
							{
								commentQueryResult.PageInfo = items.ListItemCollectionPosition.PagingInfo;
								commentQueryResult.HasNextLink = true;
							}
							if (query.WithReplies)
							{
								foreach (SPComment spcomment2 in commentQueryResult.Comments)
								{
									spcomment2.ReplyResult = new CommentQueryResult();
								}
								this.FetchReplies(commentedItem, commentQueryResult, query.NumPreviewReplies, dictionary, folder);
							}
							if (this.isCommentLikesFeatureEnabled && query.NumberOfLikes > 0)
							{
								List<SPComment> list;
								if (!query.WithReplies)
								{
									list = commentQueryResult.Comments;
								}
								else
								{
									list = commentQueryResult.Comments.SelectMany<SPComment, SPComment>((SPComment x) => x.ReplyResult.Comments.Concat<SPComment>(new SPComment[] { x })).ToList<SPComment>();
								}
								List<SPComment> list2 = list;
								list2.ForEach(delegate(SPComment x)
								{
									x.LikedByResult = new LikedByQueryResult();
								});
								this.FetchLikedBy(list2, query.NumberOfLikes);
							}
							ULS.SendTraceTag(21804299U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully retrieved comments.");
							SPReliabilityMonitorBase.WriteUsageTag(36739030U, "Read comments from SPList", null, default(Guid), null, null);
							commentQueryResult2 = commentQueryResult;
						}
					}
				}
			}
			return commentQueryResult2;
		}

		// Token: 0x0600B332 RID: 45874 RVA: 0x0047EE44 File Offset: 0x0047D044
		public bool GetCommentsDisabled(SPListItem commentedItem)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			bool flag = false;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (this.CommentList == null)
				{
					return false;
				}
				SPListItem commentedItemRootFolder = this.GetCommentedItemRootFolder(commentedItem, false);
				if (commentedItemRootFolder == null)
				{
					return false;
				}
				flag = SPCommentList.AreCommentsDisabled(commentedItemRootFolder);
			}
			return flag;
		}

		// Token: 0x0600B333 RID: 45875 RVA: 0x0047EEB4 File Offset: 0x0047D0B4
		public void SetCommentsDisabled(SPListItem commentedItem, bool value)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (!this.FallbackToDBStorage || this.CommentList != null)
				{
					this.EnsureCommentsList();
					SPListItem splistItem;
					if (this.FallbackToDBStorage)
					{
						splistItem = this.GetCommentedItemRootFolder(commentedItem, false);
					}
					else
					{
						splistItem = this.GetCommentedItemRootFolder(commentedItem, true);
					}
					if (splistItem != null)
					{
						splistItem["CommentsDisabled"] = value;
						splistItem.Update();
						return;
					}
				}
			}
			SPCommentStorage spcommentStorage = new SPCommentStorage();
			spcommentStorage.SetCommentsDisabled(commentedItem, value);
		}

		// Token: 0x0600B334 RID: 45876 RVA: 0x0047EF58 File Offset: 0x0047D158
		LikedByQueryResult ISPLikeableItemLikesStorage.GetLikedBy(LikedByQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (this.LikeableItem.ItemType == LikeableItemType.Comment)
			{
				return this.GetLikedBy(this.LikeableItem as SPComment, query);
			}
			if (!this.isPageLikesFeatureEnabled)
			{
				ULS.SendTraceTag(24438674U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.GetLikedBy(SPLikeableItem, ...) returning since PageLikes feature is disabled");
				return new LikedByQueryResult();
			}
			LikedByQueryResult likedByQueryResult;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPListItem commentedItemRootFolder = this.GetCommentedItemRootFolder(this.LikeableItem.ListItem, false);
				if (commentedItemRootFolder == null || !commentedItemRootFolder.Fields.ContainsFieldWithStaticName("LikedBy"))
				{
					likedByQueryResult = new LikedByQueryResult();
				}
				else
				{
					List<SPCommentList.LikeData> list;
					try
					{
						list = SPCommentList.DeserializeLikeDataList(commentedItemRootFolder["LikedBy"] as string);
					}
					catch
					{
						ULS.SendTraceTag(24438675U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "likedBy list data corrupted, returning empty LikedByQueryResult");
						return new LikedByQueryResult();
					}
					likedByQueryResult = this.GetLikedByFromLikeDataList(list, query);
				}
			}
			return likedByQueryResult;
		}

		// Token: 0x0600B335 RID: 45877 RVA: 0x0047F060 File Offset: 0x0047D260
		bool ISPLikeableItemLikesStorage.LikeItem(SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (this.LikeableItem.ItemType == LikeableItemType.Comment)
			{
				return this.LikeComment(this.LikeableItem as SPComment, user);
			}
			if (!this.isPageLikesFeatureEnabled)
			{
				ULS.SendTraceTag(24438676U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.LikeItem() returning since PageLikes feature is disabled");
				return false;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				if (!this.FallbackToDBStorage || this.CommentList != null)
				{
					this.EnsureCommentsList();
					SPListItem splistItem;
					if (this.FallbackToDBStorage)
					{
						splistItem = this.GetCommentedItemRootFolder(this.LikeableItem.ListItem, false);
						if (splistItem == null)
						{
							goto IL_0115;
						}
					}
					else
					{
						splistItem = this.GetCommentedItemRootFolder(this.LikeableItem.ListItem, true);
					}
					if (splistItem.Fields.ContainsFieldWithStaticName("LikeCount"))
					{
						int num = (int)(splistItem["LikeCount"] ?? (-1));
						if (this.FallbackToDBStorage && num <= 0)
						{
							goto IL_0115;
						}
						if (num >= 500)
						{
							throw new SPLikeException("Item has reached the maximum number of likes.", SPLikeErrorCode.LikeLimitExceeded);
						}
					}
					return this.ToggleItemLike(splistItem, user, true);
				}
			}
			IL_0115:
			ISPLikeableItemLikesStorage isplikeableItemLikesStorage = new SPLikesStorage(this.LikeableItem);
			return isplikeableItemLikesStorage.LikeItem(user);
		}

		// Token: 0x0600B336 RID: 45878 RVA: 0x0047F1A8 File Offset: 0x0047D3A8
		bool ISPLikeableItemLikesStorage.UnlikeItem(SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (this.LikeableItem.ItemType == LikeableItemType.Comment)
			{
				return this.UnlikeComment(this.LikeableItem as SPComment, user);
			}
			if (!this.isPageLikesFeatureEnabled)
			{
				ULS.SendTraceTag(24438677U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.UnlikeItem() returning since PageLikes feature is disabled");
				return false;
			}
			bool flag;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPListItem commentedItemRootFolder = this.GetCommentedItemRootFolder(this.LikeableItem.ListItem, false);
				flag = commentedItemRootFolder != null && this.ToggleItemLike(commentedItemRootFolder, user, false);
			}
			return flag;
		}

		// Token: 0x0600B337 RID: 45879 RVA: 0x0047F254 File Offset: 0x0047D454
		private LikedByQueryResult GetLikedBy(SPComment comment, LikedByQuery query)
		{
			if (!this.isCommentLikesFeatureEnabled)
			{
				ULS.SendTraceTag(24438678U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCommentList.GetLikedBy(SPComment, ...) returning empty result since CommentLikes feature is disabled");
				return new LikedByQueryResult();
			}
			if (comment == null || query == null)
			{
				throw new ArgumentNullException((comment == null) ? "comment" : "query");
			}
			return this.GetLikedByFromLikeDataList(comment.LikedByData, query);
		}

		// Token: 0x0600B338 RID: 45880 RVA: 0x0047F2B0 File Offset: 0x0047D4B0
		private bool LikeComment(SPComment comment, SPUser user)
		{
			bool flag;
			using (new SPMonitoredScope("SPCommentList.LikeComment()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(5)
			}))
			{
				if (comment == null || user == null)
				{
					throw new ArgumentNullException((comment == null) ? "comment" : "user");
				}
				if (comment.LikeCount == 500)
				{
					throw new SPCommentException("LikeCount limit exceeded", SPCommentErrorCode.CommentLikeLimitExceeded);
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					flag = this.ToggleItemLike(this.GetCommentItem(comment), user, true);
				}
			}
			return flag;
		}

		// Token: 0x0600B339 RID: 45881 RVA: 0x0047F36C File Offset: 0x0047D56C
		private bool UnlikeComment(SPComment comment, SPUser user)
		{
			bool flag;
			using (new SPMonitoredScope("SPCommentList.UnlikeComment()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(5)
			}))
			{
				if (comment == null || user == null)
				{
					throw new ArgumentNullException((comment == null) ? "comment" : "user");
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					flag = this.ToggleItemLike(this.GetCommentItem(comment), user, false);
				}
			}
			return flag;
		}

		// Token: 0x0600B33A RID: 45882 RVA: 0x0047F40C File Offset: 0x0047D60C
		private static void ValidateCommentsSettings(SPListItem commentFolderItem)
		{
			if (SPCommentList.AreCommentsDisabled(commentFolderItem))
			{
				throw new SPCommentException("Comments are disabled for this item.", SPCommentErrorCode.CommentsDisabledOnItem);
			}
		}

		// Token: 0x0600B33B RID: 45883 RVA: 0x0047F424 File Offset: 0x0047D624
		private static bool AreCommentsDisabled(SPListItem commentItemRootFolder)
		{
			bool flag = false;
			if (commentItemRootFolder.Fields.GetFieldByInternalName("CommentsDisabled", false) != null)
			{
				flag = (commentItemRootFolder["CommentsDisabled"] as bool?) ?? false;
			}
			return flag;
		}

		// Token: 0x0600B33C RID: 45884 RVA: 0x0047F474 File Offset: 0x0047D674
		private void FetchReplies(SPListItem commentedItem, CommentQueryResult comments, int numPreviewReplies, Dictionary<SPComment, SPListItem> commentListItemMap, SPFolder commentFolder)
		{
			int num = numPreviewReplies;
			if (num > 5)
			{
				num = 5;
			}
			if (num < 0)
			{
				num = 0;
			}
			Dictionary<string, SPComment> dictionary = new Dictionary<string, SPComment>();
			List<string> list = new List<string>();
			foreach (SPComment spcomment in comments.Comments)
			{
				if (spcomment.ReplyCount > 0)
				{
					foreach (string text in spcomment.RecentReplyIds.Take<string>(num))
					{
						dictionary.Add(text, spcomment);
						list.Add(text);
					}
				}
			}
			list.Sort(new SPCommentList.IdComparer());
			if (commentFolder == null || comments.Comments.Count == 0)
			{
				return;
			}
			int num2 = 0;
			int num3 = 0;
			while (num3 < 5 && num2 != list.Count)
			{
				SPQuery spquery = new SPQuery();
				spquery.Folder = commentFolder;
				spquery.ExpandUserField = true;
				spquery.DatesInUtc = true;
				string text2 = "<Where><In><FieldRef Name='ID'/><Values>";
				int num4 = 0;
				while (num4 < 50 && num2 < list.Count)
				{
					text2 += string.Format("<Value Type='Integer'>{0}</Value>", list[num2++]);
					num4++;
				}
				text2 += "</Values></In></Where>";
				text2 += "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
				spquery.Query = text2;
				spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
				SPListItemCollection items = this.CommentList.GetItems(spquery);
				foreach (object obj in items)
				{
					SPListItem splistItem = (SPListItem)obj;
					SPComment spcomment2 = this.ListItemToSPComment(commentedItem, splistItem, null, null);
					dictionary[spcomment2.Id].ReplyResult.Comments.Add(spcomment2);
				}
				num3++;
			}
			foreach (SPComment spcomment3 in comments.Comments)
			{
				if (spcomment3.ReplyCount > 0)
				{
					spcomment3.ReplyResult.TotalCount = (long)spcomment3.ReplyCount;
					if (spcomment3.ReplyResult.Comments.Count == 0)
					{
						spcomment3.ReplyResult.HasNextLink = true;
					}
					else if (spcomment3.ReplyCount > spcomment3.ReplyResult.Comments.Count)
					{
						SPComment spcomment4 = spcomment3.ReplyResult.Comments[spcomment3.ReplyResult.Comments.Count - 1];
						spcomment3.ReplyResult.PageInfo = string.Format("Paged=TRUE&p_Created={0:yyyyMMdd HH:mm:ss}&p_ID={1}&RootFolder={2}", spcomment4.CreatedDate.ToUniversalTime(), spcomment4.Id, commentListItemMap[spcomment3].Folder.Url);
						spcomment3.ReplyResult.HasNextLink = true;
					}
				}
			}
		}

		// Token: 0x0600B33D RID: 45885 RVA: 0x0047F818 File Offset: 0x0047DA18
		private void FetchLikedBy(IEnumerable<SPComment> comments, int likedByPreviewCount)
		{
			List<SPComment> list = comments.Where<SPComment>((SPComment comment) => comment.LikedByData != null && comment.LikedByData.Any<SPCommentList.LikeData>()).ToList<SPComment>();
			if (!list.Any<SPComment>())
			{
				return;
			}
			List<int> list2 = (from likeData in list.SelectMany<SPComment, SPCommentList.LikeData>((SPComment comment) => comment.LikedByData.Take<SPCommentList.LikeData>(likedByPreviewCount))
				select likeData.UserId).Distinct<int>().ToList<int>();
			IDictionary<int, SPPrincipalInfo> principalInfoById = SPUserUtility.GetPrincipalInfoByIds(this.Web, list2, true);
			foreach (SPComment spcomment in list)
			{
				List<SPCommentList.LikeData> list3 = spcomment.LikedByData.Take<SPCommentList.LikeData>(likedByPreviewCount).ToList<SPCommentList.LikeData>();
				int count = list3.Count;
				spcomment.LikedByResult.LikesInfo = (from likeData in list3
					where principalInfoById.ContainsKey(likeData.UserId)
					select new SPLikeInformation(principalInfoById[likeData.UserId], likeData.DateTime)).ToList<SPLikeInformation>();
				spcomment.LikedByResult.TotalCount = new long?((long)spcomment.LikedByData.Count);
				spcomment.LikedByResult.SkipToken = ((spcomment.LikedByData.Count > count) ? count.ToString() : null);
			}
		}

		// Token: 0x0600B33E RID: 45886 RVA: 0x0047F9A8 File Offset: 0x0047DBA8
		private SPFolder GetFolder(SPListItem commentedItem, bool createIfMissing)
		{
			if (this.CommentList == null)
			{
				return null;
			}
			string text = commentedItem.UniqueId.ToString();
			SPFolder spfolder = null;
			try
			{
				spfolder = this.CommentList.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(this.CommentList.RootFolderPath + "/" + text));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21377685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment folder. Exception = {0}", new object[] { ex });
				throw;
			}
			if (!spfolder.Exists && createIfMissing)
			{
				spfolder = this.CreateFolder(text);
			}
			if (spfolder == null || !spfolder.Exists)
			{
				return null;
			}
			return spfolder;
		}

		// Token: 0x0600B33F RID: 45887 RVA: 0x0047FA60 File Offset: 0x0047DC60
		private SPListItem GetCommentItem(SPComment comment)
		{
			if (this.CommentList == null)
			{
				throw new InvalidOperationException();
			}
			SPListItem itemById;
			try
			{
				itemById = this.CommentList.GetItemById(comment.Id, int.Parse(comment.Id), null, false, null, true, new bool?(false));
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(23875846U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find the comment. Exception = {0}", new object[] { ex });
				throw;
			}
			return itemById;
		}

		// Token: 0x0600B340 RID: 45888 RVA: 0x0047FADC File Offset: 0x0047DCDC
		private SPListItem GetCommentedItemRootFolder(SPListItem commentedItem, bool createIfMissing)
		{
			if (this.CommentList == null)
			{
				return null;
			}
			SPListItem splistItem = null;
			string text = commentedItem.UniqueId.ToString();
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format("<Where><And><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">{0}</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">{1}</Value></Eq></And></Where>", text, this.CommentList.RootFolderPath.DecodedUrl);
			spquery.QueryOpt = SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.FileRef;
			spquery.RowLimit = 1U;
			spquery.DatesInUtc = true;
			SPListItemCollection items = this.CommentList.GetItems(spquery);
			if (items.Count == 0 && createIfMissing)
			{
				SPFolder spfolder = this.CreateFolder(text);
				splistItem = spfolder.Item;
			}
			else if (items.Count > 0)
			{
				splistItem = items[0];
			}
			return splistItem;
		}

		// Token: 0x0600B341 RID: 45889 RVA: 0x0047FB88 File Offset: 0x0047DD88
		private SPFolder CreateFolder(string folderName)
		{
			SPFolder spfolder2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("CommentsList: SPCommentList.CreateFolder()", TaggingUtilities.ReserveTag(21804300U), TaggingUtilities.ReserveTag(21804301U), TaggingUtilities.ReserveTag(21804302U), SPLogType.Engagement, null))
			{
				SPFolder spfolder = null;
				try
				{
					SPListItem splistItem = this.CommentList.Items.Add(this.CommentList.RootFolderPath, SPFileSystemObjectType.Folder, SPResourcePath.FromDecodedUrl(folderName));
					splistItem.Update();
					spfolder = splistItem.Folder;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21804303U), ex, null);
					ULS.SendTraceTag(21804304U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not create a new folder for comments. Exception = {0}", new object[] { ex });
					throw;
				}
				ULS.SendTraceTag(21804305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully created a new folder for comments. Folder name: {0}", new object[] { folderName });
				spreliabilityMonitor.Success(null);
				spfolder2 = spfolder;
			}
			return spfolder2;
		}

		// Token: 0x0600B342 RID: 45890 RVA: 0x0047FC88 File Offset: 0x0047DE88
		private void EnsureCommentsList()
		{
			if (this.CommentList == null)
			{
				ULS.SendTraceTag(21377683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comment list doesn't exist. Creating a new list.");
				this.CreateList();
				this.Web.Lists.IncludeRootFolder = true;
				this.Web.Lists.SetListsStateAsDirty();
				this.m_commentList = this.Web.Lists.GetListByName("Comments.30017244-8B12-4607-9D41-89A859BD352D", true);
				return;
			}
			try
			{
				SPCommentList.EnsureFields(this.CommentList);
				SPCommentList.EnsureListIndices(this.CommentList);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22904923U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to ensure list schema is up to date. Exception = {0}", new object[] { ex });
			}
		}

		// Token: 0x0600B343 RID: 45891 RVA: 0x0047FD44 File Offset: 0x0047DF44
		private SPList GetList()
		{
			this.Web.Lists.IncludeRootFolder = true;
			SPList splist = this.Web.Lists.TryGetList("Comments.30017244-8B12-4607-9D41-89A859BD352D");
			if (splist == null)
			{
				ULS.SendTraceTag(21377684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Comment list doesn't exist, returning null");
			}
			return splist;
		}

		// Token: 0x0600B344 RID: 45892 RVA: 0x0047FD94 File Offset: 0x0047DF94
		private static void EnsureFields(SPList list)
		{
			foreach (KeyValuePair<string, string> keyValuePair in SPCommentList.ListFields)
			{
				if (SPListUtility.EnsureFieldAsXml(list.Fields, keyValuePair.Key, keyValuePair.Value))
				{
					ULS.SendTraceTag(22904924U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Added field with. Name {0}", new object[] { keyValuePair.Key });
				}
			}
		}

		// Token: 0x0600B345 RID: 45893 RVA: 0x0047FE24 File Offset: 0x0047E024
		private static void EnsureListIndices(SPList list)
		{
			if (list.FieldIndexes.Count >= SPFieldIndexCollection.Capacity)
			{
				ULS.SendTraceTag(22904925U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "List already has maximum number of indices.");
				return;
			}
			foreach (string text in SPCommentList.IndexFields)
			{
				if (!SPCommentList.EnsureFieldIndexed(text, list))
				{
					ULS.SendTraceTag(22904926U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to index field {0}.", new object[] { text });
				}
			}
			if (!SPCommentList.EnsureFieldIndexed(SPBuiltInFieldId.Created, list))
			{
				ULS.SendTraceTag(22904927U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to index built in created field.");
			}
		}

		// Token: 0x0600B346 RID: 45894 RVA: 0x004800B0 File Offset: 0x0047E2B0
		private void CreateList()
		{
			SPCommentList.<>c__DisplayClass11 CS$<>8__locals1 = new SPCommentList.<>c__DisplayClass11();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.list = null;
			using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("CommentsList: SPCommentList.CreateList()", TaggingUtilities.ReserveTag(21804306U), TaggingUtilities.ReserveTag(21804307U), TaggingUtilities.ReserveTag(21804308U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("SPCommentList.CreateList()", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(),
					new SPSqlQueryCounter(35)
				}))
				{
					try
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(CS$<>8__locals1.<>4__this.Web.Site.ID))
							{
								using (SPWeb spweb = spsite.OpenWeb(CS$<>8__locals1.<>4__this.Web.ID))
								{
									bool flag = SPKillSwitch.IsActivated(SPCommentList.ListPropertiesInTemplateKillSwitchId, "8/27/2017", "ListTemplateWithSecurity");
									SPListTemplateType splistTemplateType = SPListTemplateType.GenericList;
									Guid guid = spweb.Lists.Add("Comments.30017244-8B12-4607-9D41-89A859BD352D", "Comment List", null, LegacyListTemplate.LookupAssociatedFeatureId(ref splistTemplateType), (int)splistTemplateType, null, SPCommentList.Schema.ListDefinition, null, SPListTemplate.QuickLaunchOptions.Off);
									CS$<>8__locals1.list = spweb.Lists[guid];
									CS$<>8__locals1.list.BreakRoleInheritance(false);
									if (flag)
									{
										CS$<>8__locals1.list.Hidden = true;
										CS$<>8__locals1.list.ReadSecurity = 2;
										CS$<>8__locals1.list.WriteSecurity = 4;
										CS$<>8__locals1.list.NoCrawl = true;
										CS$<>8__locals1.list.DisableGridEditing = true;
									}
									CS$<>8__locals1.list.RequestAccessEnabled = false;
									if (flag)
									{
										CS$<>8__locals1.list.Update();
									}
									if (SPKillSwitch.IsActivated(SPCommentList.CreatedFieldIndexedInSchemaKillSwitchId, "08/27/2017", "CreatedFieldIndexedInSchema") && !SPCommentList.EnsureFieldIndexed(SPBuiltInFieldId.Created, CS$<>8__locals1.list))
									{
										ULS.SendTraceTag(22904928U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not set index in the created field.");
									}
									ULS.SendTraceTag(21804310U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Successfully created a comment list for the web.");
									monitor.Success(null);
								}
							}
						});
					}
					catch (Exception ex)
					{
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21804311U), ex, null);
						ULS.SendTraceTag(21804312U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not create a new list for comments. Exception = {0}", new object[] { ex });
						throw;
					}
				}
			}
		}

		// Token: 0x0600B347 RID: 45895 RVA: 0x004801E0 File Offset: 0x0047E3E0
		private static bool EnsureFieldIndexed(string fieldName, SPList list)
		{
			SPField spfield = list.Fields[fieldName];
			return SPCommentList.EnsureFieldIndexed(spfield, list);
		}

		// Token: 0x0600B348 RID: 45896 RVA: 0x00480204 File Offset: 0x0047E404
		private static bool EnsureFieldIndexed(Guid fieldId, SPList list)
		{
			SPField spfield = list.Fields[fieldId];
			return SPCommentList.EnsureFieldIndexed(spfield, list);
		}

		// Token: 0x0600B349 RID: 45897 RVA: 0x00480225 File Offset: 0x0047E425
		private static bool EnsureFieldIndexed(SPField field, SPList list)
		{
			if (field == null)
			{
				return false;
			}
			if (field.Indexed)
			{
				return true;
			}
			list.FieldIndexes.Add(field);
			return true;
		}

		// Token: 0x0600B34A RID: 45898 RVA: 0x00480250 File Offset: 0x0047E450
		private SPComment ListItemToSPComment(SPListItem commentedItem, SPListItem item, SPPrincipalInfo ownerInfo = null, SPListItem parentCommentItem = null)
		{
			bool flag = false;
			if ((SPCommentList.UserType)item["OwnerType"] == SPCommentList.UserType.External)
			{
				flag = true;
			}
			SPFieldUserValue spfieldUserValue = new SPFieldUserValue(commentedItem.Web, item["Owner"].ToString());
			SPPrincipalInfo spprincipalInfo;
			if (ownerInfo == null)
			{
				spprincipalInfo = new SPPrincipalInfo(MatchType.AccountName, SPPrincipalType.User, spfieldUserValue.LoginName, spfieldUserValue.LookupId, spfieldUserValue.Email, spfieldUserValue.SipAddress, null, spfieldUserValue.Title, spfieldUserValue.Department, spfieldUserValue.JobTitle, flag);
			}
			else
			{
				spprincipalInfo = ownerInfo;
			}
			int num;
			if (!int.TryParse(item[SPBuiltInFieldId.ItemChildCount].ToString(), out num))
			{
				ULS.SendTraceTag(21804313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Invalid ReplyCount");
			}
			DateTime dateTime = (DateTime)item[SPBuiltInFieldId.Created];
			DateTime dateTime2 = (DateTime)item["LatestReplyDate"];
			int num2 = ((this.isCommentLikesFeatureEnabled && item.Fields.ContainsFieldWithStaticName("LikeCount")) ? ((int)(item["LikeCount"] ?? 0)) : 0);
			bool flag2 = false;
			List<SPCommentList.LikeData> list;
			try
			{
				list = ((this.isCommentLikesFeatureEnabled && item.Fields.ContainsFieldWithStaticName("LikedBy")) ? SPCommentList.DeserializeLikeDataList(item["LikedBy"] as string) : null);
				if (list != null)
				{
					flag2 = list.Select<SPCommentList.LikeData, int>((SPCommentList.LikeData x) => x.UserId).Contains(commentedItem.Web.CurrentUser.ID);
				}
			}
			catch
			{
				list = null;
			}
			SPComment spcomment = null;
			if (parentCommentItem != null)
			{
				spcomment = this.ListItemToSPComment(commentedItem, parentCommentItem, null, null);
			}
			SPCommentInformation spcommentInformation = new SPCommentInformation
			{
				Id = item.ID,
				Text = (string)item["Text"],
				OwnerInfo = spprincipalInfo,
				ParentId = (int)item["ParentId"],
				IsReply = (bool)item["IsReply"],
				ReplyCount = num,
				CreatedDate = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc),
				LatestReplyDate = DateTime.SpecifyKind(dateTime2, DateTimeKind.Utc),
				LikeCount = num2,
				OwnerId = spprincipalInfo.PrincipalId,
				LikedByData = list,
				IsLikedByUser = flag2,
				RecentReplyIds = SPCommentList.DeserializeReplyIds((string)item["RecentReplyIds"]),
				ParentComment = spcomment
			};
			return new SPComment(commentedItem, spcommentInformation)
			{
				LikedByData = list
			};
		}

		// Token: 0x0600B34B RID: 45899 RVA: 0x004804E8 File Offset: 0x0047E6E8
		private void SPCommentToListItem(SPComment comment, ref SPListItem item)
		{
			item["Text"] = comment.Text;
			SPUser byIDNoThrow = comment.CommentedItem.Web.SiteUsers.GetByIDNoThrow(comment.OwnerInfo.PrincipalId);
			item["Owner"] = byIDNoThrow;
			item["OwnerType"] = (int)this.GetUserType(byIDNoThrow);
			item["ListId"] = comment.CommentedItem.ParentList.ID;
			item["ItemId"] = comment.CommentedItem.ID;
			item["ItemGuid"] = comment.CommentedItem.UniqueId;
			item["ParentId"] = comment.ParentId;
			item["IsReply"] = comment.IsReply;
			item["RecentReplyIds"] = SPCommentList.SerializeReplyIds(comment.RecentReplyIds);
			item["LatestReplyDate"] = comment.LatestReplyDate;
		}

		// Token: 0x0600B34C RID: 45900 RVA: 0x00480600 File Offset: 0x0047E800
		private SPCommentList.UserType GetUserType(SPUser user)
		{
			SPCommentList.UserType userType = SPCommentList.UserType.Internal;
			if (user.IsShareByEmailGuestUser)
			{
				userType = SPCommentList.UserType.External;
			}
			if (user.IsShareByLinkGuestUser)
			{
				userType = SPCommentList.UserType.Anonymous;
			}
			return userType;
		}

		// Token: 0x0600B34D RID: 45901 RVA: 0x00480624 File Offset: 0x0047E824
		private static string SerializeReplyIds(IList<string> list)
		{
			if (list.Count > 5)
			{
				throw new InvalidOperationException("Invalid array length for recent replies.");
			}
			return string.Join(",", list);
		}

		// Token: 0x0600B34E RID: 45902 RVA: 0x00480648 File Offset: 0x0047E848
		private static List<string> DeserializeReplyIds(string str)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(str))
			{
				return list;
			}
			list = str.Split(new char[] { ',' }).ToList<string>();
			if (list.Count > 5)
			{
				throw new InvalidOperationException("Invalid array length for recent replies.");
			}
			return list;
		}

		// Token: 0x0600B34F RID: 45903 RVA: 0x00480693 File Offset: 0x0047E893
		private static string SerializeLikeDataList(List<SPCommentList.LikeData> listToSerialize)
		{
			if (listToSerialize == null)
			{
				return null;
			}
			return new JavaScriptSerializer().Serialize(listToSerialize);
		}

		// Token: 0x0600B350 RID: 45904 RVA: 0x004806A5 File Offset: 0x0047E8A5
		private static List<SPCommentList.LikeData> DeserializeLikeDataList(string stringToDeserialize)
		{
			if (!string.IsNullOrEmpty(stringToDeserialize))
			{
				return new JavaScriptSerializer().Deserialize<List<SPCommentList.LikeData>>(stringToDeserialize);
			}
			return new List<SPCommentList.LikeData>();
		}

		// Token: 0x0600B351 RID: 45905 RVA: 0x00480720 File Offset: 0x0047E920
		private LikedByQueryResult GetLikedByFromLikeDataList(List<SPCommentList.LikeData> likedByData, LikedByQuery query)
		{
			LikedByQueryResult likedByQueryResult = new LikedByQueryResult();
			if (likedByData == null || !likedByData.Any<SPCommentList.LikeData>())
			{
				return likedByQueryResult;
			}
			if (query.User != null)
			{
				int num = likedByData.FindIndex((SPCommentList.LikeData likeData) => likeData.UserId == query.User.ID);
				likedByQueryResult.IsLikedByUser = new bool?(num != -1);
			}
			int num2 = 0;
			if (!string.IsNullOrEmpty(query.SkipToken) && !int.TryParse(query.SkipToken, out num2))
			{
				throw new InvalidOperationException("Invalid Skiptoken");
			}
			int num3 = query.RowLimit ?? 3;
			num3 = Math.Min(num3, 200);
			List<SPCommentList.LikeData> list = likedByData.Skip<SPCommentList.LikeData>(num2).Take<SPCommentList.LikeData>(num3).ToList<SPCommentList.LikeData>();
			IDictionary<int, SPPrincipalInfo> usersDictionary = SPUserUtility.GetPrincipalInfoByIds(this.Web, list.Select<SPCommentList.LikeData, int>((SPCommentList.LikeData x) => x.UserId).ToList<int>(), true);
			List<SPLikeInformation> list2 = (from likeData in list
				where usersDictionary.ContainsKey(likeData.UserId)
				select new SPLikeInformation(usersDictionary[likeData.UserId], likeData.DateTime)).ToList<SPLikeInformation>();
			likedByQueryResult.LikesInfo = list2;
			likedByQueryResult.TotalCount = new long?((long)likedByData.Count);
			int num4 = num2 + list.Count;
			likedByQueryResult.SkipToken = ((num4 >= likedByData.Count) ? null : num4.ToString());
			return likedByQueryResult;
		}

		// Token: 0x0600B352 RID: 45906 RVA: 0x004808B4 File Offset: 0x0047EAB4
		private bool ToggleItemLike(SPListItem listItem, SPUser user, bool isLike)
		{
			if (!listItem.Fields.ContainsFieldWithStaticName("LikedBy"))
			{
				if (!isLike)
				{
					ULS.SendTraceTag(23875847U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User unliked item with non-existant likedBy list");
					return false;
				}
				this.EnsureCommentsList();
			}
			bool flag = (isLike ? this.AddUserToLikedBy(listItem, user) : this.RemoveUserFromLikedBy(listItem, user));
			ULS.SendTraceTag(23875848U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, isLike ? "Successfully liked the item." : "Successfully unliked the item.");
			return flag;
		}

		// Token: 0x0600B353 RID: 45907 RVA: 0x00480938 File Offset: 0x0047EB38
		private bool AddUserToLikedBy(SPListItem item, SPUser userToAdd)
		{
			List<SPCommentList.LikeData> list;
			try
			{
				list = SPCommentList.DeserializeLikeDataList(item["LikedBy"] as string);
			}
			catch
			{
				ULS.SendTraceTag(24438679U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "likedBy list data corrupted, starting fresh list");
				list = new List<SPCommentList.LikeData>();
			}
			if (list.Select<SPCommentList.LikeData, int>((SPCommentList.LikeData likeInfo) => likeInfo.UserId).Contains(userToAdd.ID))
			{
				ULS.SendTraceTag(23875849U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddUserToLikedBy(...) was called with a user who had already liked the item");
				return false;
			}
			SPCommentList.LikeData likeData = new SPCommentList.LikeData(userToAdd.ID, DateTime.UtcNow);
			list.Add(likeData);
			string text = SPCommentList.SerializeLikeDataList(list);
			item["LikedBy"] = text;
			item["LikeCount"] = list.Count;
			item.Update();
			return true;
		}

		// Token: 0x0600B354 RID: 45908 RVA: 0x00480A40 File Offset: 0x0047EC40
		private bool RemoveUserFromLikedBy(SPListItem item, SPUser userToRemove)
		{
			if (!item.Fields.ContainsFieldWithStaticName("LikedBy"))
			{
				ULS.SendTraceTag(23875850U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RemoveUserFromLikedBy(...) was called with a item with a non-existant LikedBy field");
				return false;
			}
			List<SPCommentList.LikeData> list;
			try
			{
				list = SPCommentList.DeserializeLikeDataList(item["LikedBy"] as string);
			}
			catch
			{
				ULS.SendTraceTag(24438680U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "likedBy list data corrupted, returning false");
				return false;
			}
			int num = list.FindIndex((SPCommentList.LikeData likeData) => likeData.UserId == userToRemove.ID);
			if (num == -1)
			{
				ULS.SendTraceTag(23875851U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RemoveUserFromLikedBy(...) was called with a user who already did not like the item");
				return false;
			}
			list.RemoveAt(num);
			string text = SPCommentList.SerializeLikeDataList(list);
			item["LikedBy"] = text;
			item["LikeCount"] = list.Count;
			item.Update();
			return true;
		}

		// Token: 0x0600B355 RID: 45909 RVA: 0x00480B34 File Offset: 0x0047ED34
		private List<string> GetRecentReplyIds(SPFolder parentFolder)
		{
			DateTime? dateTime;
			return this.GetRecentReplyIds(parentFolder, out dateTime);
		}

		// Token: 0x0600B356 RID: 45910 RVA: 0x00480B4C File Offset: 0x0047ED4C
		private List<string> GetRecentReplyIds(SPFolder parentFolder, out DateTime? latestReplyDate)
		{
			if (parentFolder == null)
			{
				throw new ArgumentNullException("parentFolder");
			}
			latestReplyDate = null;
			List<string> list = new List<string>();
			SPQuery spquery = new SPQuery();
			spquery.Query = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";
			spquery.RowLimit = 5U;
			spquery.Folder = parentFolder;
			spquery.DatesInUtc = true;
			SPListItemCollection items = this.CommentList.GetItems(spquery);
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (latestReplyDate == null)
				{
					latestReplyDate = new DateTime?((DateTime)splistItem[SPBuiltInFieldId.Created]);
				}
				list.Add(splistItem.ID.ToString());
			}
			return list;
		}

		// Token: 0x0600B357 RID: 45911 RVA: 0x00480C28 File Offset: 0x0047EE28
		private void UpdateParentDeleteReply(SPListItem parent, SPComment reply)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (reply == null)
			{
				throw new ArgumentNullException("reply");
			}
			if (parent.ID.ToString() != reply.ParentId)
			{
				throw new InvalidOperationException("Reply does not belong to the parent.");
			}
			bool flag = false;
			List<string> list = new List<string>();
			List<string> list2 = SPCommentList.DeserializeReplyIds((string)parent["RecentReplyIds"]);
			DateTime? dateTime = null;
			foreach (string text in list2)
			{
				if (text == reply.Id)
				{
					flag = true;
					list = this.GetRecentReplyIds(parent.Folder, out dateTime);
				}
			}
			if (flag)
			{
				parent["RecentReplyIds"] = SPCommentList.SerializeReplyIds(list);
				if (dateTime != null)
				{
					parent["LatestReplyDate"] = dateTime.Value;
				}
				else
				{
					parent["LatestReplyDate"] = parent[SPBuiltInFieldId.Created];
				}
				parent.Update();
			}
		}

		// Token: 0x0600B358 RID: 45912 RVA: 0x00480D4C File Offset: 0x0047EF4C
		private void UpdateParentAddReply(SPListItem parent, SPComment reply)
		{
			if (parent.ID.ToString() != reply.ParentId)
			{
				throw new InvalidOperationException("Reply does not belong to the parent.");
			}
			parent["RecentReplyIds"] = SPCommentList.SerializeReplyIds(this.GetRecentReplyIds(parent.Folder));
			parent["LatestReplyDate"] = reply.CreatedDate;
			parent.Update();
		}

		// Token: 0x0600B359 RID: 45913 RVA: 0x00480DB8 File Offset: 0x0047EFB8
		private void UpdateCommentedItemRootAddReply(SPListItem commentedItemRoot)
		{
			try
			{
				int? num = commentedItemRoot["ReplyCount"] as int?;
				commentedItemRoot["ReplyCount"] = (num ?? 0) + 1;
				commentedItemRoot.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22904929U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootAddReply: Exception when updating root folder. {0}", new object[] { ex });
			}
		}

		// Token: 0x0600B35A RID: 45914 RVA: 0x00480E40 File Offset: 0x0047F040
		private void UpdateCommentedItemRootDeleteReply(SPListItem commentedItem)
		{
			try
			{
				SPListItem commentedItemRootFolder = this.GetCommentedItemRootFolder(commentedItem, false);
				if (commentedItemRootFolder == null)
				{
					ULS.SendTraceTag(22904930U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteReply: Commented item root folder was not found. Commented item unique Id = {0}", new object[] { commentedItem.UniqueId });
				}
				else
				{
					int? num = commentedItemRootFolder["ReplyCount"] as int?;
					if (num != null && num.Value > 0)
					{
						commentedItemRootFolder["ReplyCount"] = num.Value - 1;
						commentedItemRootFolder.Update();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22904931U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteReply: Exception when updating root folder. {0}", new object[] { ex });
			}
		}

		// Token: 0x0600B35B RID: 45915 RVA: 0x00480F0C File Offset: 0x0047F10C
		private void UpdateCommentedItemRootDeleteComment(SPComment comment)
		{
			try
			{
				SPListItem commentedItemRootFolder = this.GetCommentedItemRootFolder(comment.CommentedItem, false);
				if (commentedItemRootFolder == null)
				{
					ULS.SendTraceTag(22904960U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteComment: Commented item root folder was not found. Commented item unique Id = {0}", new object[] { comment.CommentedItem.UniqueId });
				}
				else
				{
					int? num = commentedItemRootFolder["ReplyCount"] as int?;
					if (num != null && num.Value > 0 && comment.ReplyCount > 0)
					{
						int num2 = num.Value - comment.ReplyCount;
						if (num2 < 0)
						{
							num2 = 0;
						}
						commentedItemRootFolder["ReplyCount"] = num2;
						commentedItemRootFolder.Update();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22904961U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UpdateCommentedItemRootDeleteComment: Exception when updating root folder. {0}", new object[] { ex });
			}
		}

		// Token: 0x0600B35C RID: 45916 RVA: 0x00481054 File Offset: 0x0047F254
		private void EnsureElevatedWebAndSite()
		{
			if (this.WebAsSystem == null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					this.SiteAsSystem = new SPSite(this.Web.Site.ID);
					this.WebAsSystem = this.SiteAsSystem.OpenWeb(this.Web.ID);
					this.WebAsSystem.Lists.IncludeRootFolder = true;
				});
			}
		}

		// Token: 0x0600B35D RID: 45917 RVA: 0x00481084 File Offset: 0x0047F284
		private int GetCommentCount(SPListItem commentedItemRoot, bool includeReplies)
		{
			string text = (string)commentedItemRoot[SPBuiltInFieldId.FolderChildCount];
			int num;
			int.TryParse(text, out num);
			if (includeReplies && commentedItemRoot.Fields.GetFieldByInternalName("ReplyCount", false) != null)
			{
				int? num2 = commentedItemRoot["ReplyCount"] as int?;
				if (num2 != null && num2.Value > 0)
				{
					num += num2.Value;
				}
			}
			return num;
		}

		// Token: 0x0600B35E RID: 45918 RVA: 0x004810F5 File Offset: 0x0047F2F5
		private SPListItem GetItemByIdDatesInUTC(int id)
		{
			return this.CommentList.GetItemById(id.ToString(CultureInfo.InvariantCulture), id, null, false, null, true, new bool?(true));
		}

		// Token: 0x0600B35F RID: 45919 RVA: 0x0048111C File Offset: 0x0047F31C
		private static ActivityCreationAttributes RecordActivity(SPComment comment)
		{
			ActivityCreationAttributes activityCreationAttributes = null;
			if (SPKillSwitch.IsActivated(SPCommentList.DisableRecordActivityKillSwitchId, "08/24/2017", "Disable record activity"))
			{
				ULS.SendTraceTag(24470727U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RecordActivity: Kill switch for skipping adding activity is activated");
				return activityCreationAttributes;
			}
			try
			{
				SPActivityAccessor spactivityAccessor = new SPActivityAccessor(comment.CommentedItem);
				SPActivityClient spactivityClient = new SPActivityClient(null, SPActivityType.AddCommentOnItem);
				if (comment.IsReply)
				{
					spactivityClient.Int0 = int.Parse(comment.ParentId, CultureInfo.InvariantCulture);
				}
				activityCreationAttributes = spactivityAccessor.AddActivityReturnAttributes(spactivityClient);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24470728U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RecordActivity: Unable to record activity. Exception = {0}", new object[] { ex });
			}
			return activityCreationAttributes;
		}

		// Token: 0x0600B360 RID: 45920 RVA: 0x004811D0 File Offset: 0x0047F3D0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600B361 RID: 45921 RVA: 0x004811DF File Offset: 0x0047F3DF
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.WebAsSystem != null)
				{
					this.WebAsSystem.Dispose();
					this.WebAsSystem = null;
				}
				if (this.SiteAsSystem != null)
				{
					this.SiteAsSystem.Dispose();
					this.SiteAsSystem = null;
				}
			}
		}

		// Token: 0x04006657 RID: 26199
		private const string ListName = "Comments.30017244-8B12-4607-9D41-89A859BD352D";

		// Token: 0x04006658 RID: 26200
		private const string ListDesc = "Comment List";

		// Token: 0x04006659 RID: 26201
		private const int defaultLikeCount = 0;

		// Token: 0x0400665A RID: 26202
		private const int DefaultLimit = 30;

		// Token: 0x0400665B RID: 26203
		private const int MaxLimit = 200;

		// Token: 0x0400665C RID: 26204
		private const int LikesDefaultQueryLimit = 3;

		// Token: 0x0400665D RID: 26205
		private const int LikesMaxQueryLimit = 200;

		// Token: 0x0400665E RID: 26206
		private const int NumRecentReplyIds = 5;

		// Token: 0x0400665F RID: 26207
		private const int MaxLikeCount = 500;

		// Token: 0x04006660 RID: 26208
		private const string ParentIdL1Comment = "0";

		// Token: 0x04006661 RID: 26209
		private static string[] IndexFields = new string[] { "ParentId", "Owner", "LatestReplyDate" };

		// Token: 0x04006662 RID: 26210
		private static List<KeyValuePair<string, string>> ListFields = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("Text", "\r\n                <Field DisplayName=\"Text\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{67d33aca-23e0-423c-928c-e89b9682d0d9}\"\r\n                    StaticName=\"Text\"\r\n                    Name=\"Text\" />"),
			new KeyValuePair<string, string>("Owner", "\r\n                <Field DisplayName=\"Owner\"\r\n                    Type=\"User\"\r\n                    Required=\"TRUE\"\r\n                    List=\"UserInfo\"\r\n                    ID=\"{60e00821-b90e-446b-8bed-a7ff53429959}\"\r\n                    StaticName=\"Owner\"\r\n                    Name=\"Owner\"\r\n                    Indexed=\"TRUE\"/>"),
			new KeyValuePair<string, string>("OwnerType", "\r\n                <Field DisplayName= \"OwnerType\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{975e3e6d-7f33-435c-bc5a-c776754c9430}\"\r\n                    StaticName=\"OwnerType\"\r\n                    Name=\"OwnerType\" />"),
			new KeyValuePair<string, string>("ListId", "\r\n                <Field DisplayName = \"ListId\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{f12e1164-56d5-4989-b42e-209983661ec1}\"\r\n                    StaticName=\"ListId\"\r\n                    Name=\"ListId\"/>"),
			new KeyValuePair<string, string>("ItemId", "\r\n                <Field DisplayName = \"ItemId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{260f9cbd-d13f-4bf0-8d49-6fe591d543c0}\"\r\n                    StaticName=\"ItemId\"\r\n                    Name=\"ItemId\"/>"),
			new KeyValuePair<string, string>("ItemGuid", "\r\n                <Field DisplayName = \"ItemGuid\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{78d97704-c8fd-4b3d-8cce-4bbed2d4e9c8}\"\r\n                    StaticName=\"ItemGuid\"\r\n                    Name=\"ItemGuid\"/>"),
			new KeyValuePair<string, string>("ParentId", "\r\n                <Field DisplayName = \"ParentId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7da1b310-5988-42af-b091-fe44603495be}\"\r\n                    StaticName=\"ParentId\"\r\n                    Name=\"ParentId\"\r\n                    Indexed=\"TRUE\"/>"),
			new KeyValuePair<string, string>("IsReply", "\r\n                <Field DisplayName = \"IsReply\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7b44f7cb-1b05-4c18-91e5-ce8d651108e8}\"\r\n                    StaticName=\"IsReply\"\r\n                    Name=\"IsReply\"/>"),
			new KeyValuePair<string, string>("RecentReplyIds", "\r\n                <Field DisplayName = \"RecentReplyIds\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{ace7fa54-ecc6-449c-84c2-3d61f40d9755}\"\r\n                    StaticName=\"RecentReplyIds\"\r\n                    Name=\"RecentReplyIds\"/>"),
			new KeyValuePair<string, string>("LatestReplyDate", "\r\n                <Field DisplayName = \"LatestReplyDate\"\r\n                    Type=\"DateTime\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{de0750f9-de26-4a3f-83c0-5757c3e2eee9}\"\r\n                    StaticName=\"LatestReplyDate\"\r\n                    Name=\"LatestReplyDate\"\r\n                    Indexed=\"TRUE\"/>"),
			new KeyValuePair<string, string>("CommentsDisabled", "\r\n                <Field DisplayName = \"CommentsDisabled\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{09F618FA-1CDB-44A8-84E4-21E9CFFEEDB2}\"\r\n                    StaticName=\"CommentsDisabled\"\r\n                    Name=\"CommentsDisabled\"/>"),
			new KeyValuePair<string, string>("ReplyCount", "\r\n                <Field DisplayName= \"ReplyCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{652B3B07-0F20-43FC-B0AF-3B4EE6CC2714}\"\r\n                    StaticName=\"ReplyCount\"\r\n                    Name=\"ReplyCount\"/>"),
			new KeyValuePair<string, string>("LikeCount", "\r\n                <Field DisplayName= \"LikeCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{9E9AE0E7-C9AE-475A-A8B5-6BBE60396211}\"\r\n                    StaticName=\"LikeCount\"\r\n                    Name=\"LikeCount\"/>"),
			new KeyValuePair<string, string>("LikedBy", "\r\n                <Field DisplayName= \"LikedBy\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{2C57F564-A77D-4A51-84E3-7A10AA26D7D7}\"\r\n                    StaticName=\"LikedBy\"\r\n                    Name=\"LikedBy\"/>")
		};

		// Token: 0x04006663 RID: 26211
		private static readonly Guid DisableRecordActivityKillSwitchId = new Guid("24554CCD-2CE1-405F-85BD-6457F8209833");

		// Token: 0x04006664 RID: 26212
		private static readonly Guid ListPropertiesInTemplateKillSwitchId = new Guid("CE685FB8-72F6-4461-B479-FA4D1FC2BAD3");

		// Token: 0x04006665 RID: 26213
		private static readonly Guid CreatedFieldIndexedInSchemaKillSwitchId = new Guid("A2C289BC-16FF-42BB-ABEC-A4BEC5FBE6B5");

		// Token: 0x04006666 RID: 26214
		private readonly bool isCommentLikesFeatureEnabled;

		// Token: 0x04006667 RID: 26215
		private readonly bool isPageLikesFeatureEnabled;

		// Token: 0x04006668 RID: 26216
		private SPList m_commentList;

		// Token: 0x02001177 RID: 4471
		internal static class FieldNames
		{
			// Token: 0x04006675 RID: 26229
			internal const string Text = "Text";

			// Token: 0x04006676 RID: 26230
			internal const string Owner = "Owner";

			// Token: 0x04006677 RID: 26231
			internal const string OwnerType = "OwnerType";

			// Token: 0x04006678 RID: 26232
			internal const string ListId = "ListId";

			// Token: 0x04006679 RID: 26233
			internal const string ItemId = "ItemId";

			// Token: 0x0400667A RID: 26234
			internal const string ItemGuid = "ItemGuid";

			// Token: 0x0400667B RID: 26235
			internal const string ParentId = "ParentId";

			// Token: 0x0400667C RID: 26236
			internal const string IsReply = "IsReply";

			// Token: 0x0400667D RID: 26237
			internal const string RecentReplyIds = "RecentReplyIds";

			// Token: 0x0400667E RID: 26238
			internal const string LatestReplyDate = "LatestReplyDate";

			// Token: 0x0400667F RID: 26239
			internal const string CommentsDisabled = "CommentsDisabled";

			// Token: 0x04006680 RID: 26240
			internal const string ReplyCount = "ReplyCount";

			// Token: 0x04006681 RID: 26241
			internal const string LikeCount = "LikeCount";

			// Token: 0x04006682 RID: 26242
			internal const string LikedBy = "LikedBy";
		}

		// Token: 0x02001178 RID: 4472
		private static class Schema
		{
			// Token: 0x04006683 RID: 26243
			internal const string TextFieldDefinition = "\r\n                <Field DisplayName=\"Text\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{67d33aca-23e0-423c-928c-e89b9682d0d9}\"\r\n                    StaticName=\"Text\"\r\n                    Name=\"Text\" />";

			// Token: 0x04006684 RID: 26244
			internal const string OwnerFieldDefinition = "\r\n                <Field DisplayName=\"Owner\"\r\n                    Type=\"User\"\r\n                    Required=\"TRUE\"\r\n                    List=\"UserInfo\"\r\n                    ID=\"{60e00821-b90e-446b-8bed-a7ff53429959}\"\r\n                    StaticName=\"Owner\"\r\n                    Name=\"Owner\"\r\n                    Indexed=\"TRUE\"/>";

			// Token: 0x04006685 RID: 26245
			internal const string OwnerTypeFieldDefinition = "\r\n                <Field DisplayName= \"OwnerType\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{975e3e6d-7f33-435c-bc5a-c776754c9430}\"\r\n                    StaticName=\"OwnerType\"\r\n                    Name=\"OwnerType\" />";

			// Token: 0x04006686 RID: 26246
			internal const string ListIdFieldDefinition = "\r\n                <Field DisplayName = \"ListId\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{f12e1164-56d5-4989-b42e-209983661ec1}\"\r\n                    StaticName=\"ListId\"\r\n                    Name=\"ListId\"/>";

			// Token: 0x04006687 RID: 26247
			internal const string ItemIdFieldDefinition = "\r\n                <Field DisplayName = \"ItemId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{260f9cbd-d13f-4bf0-8d49-6fe591d543c0}\"\r\n                    StaticName=\"ItemId\"\r\n                    Name=\"ItemId\"/>";

			// Token: 0x04006688 RID: 26248
			internal const string ItemGuidFieldDefinition = "\r\n                <Field DisplayName = \"ItemGuid\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{78d97704-c8fd-4b3d-8cce-4bbed2d4e9c8}\"\r\n                    StaticName=\"ItemGuid\"\r\n                    Name=\"ItemGuid\"/>";

			// Token: 0x04006689 RID: 26249
			internal const string ParentIdFieldDefinition = "\r\n                <Field DisplayName = \"ParentId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7da1b310-5988-42af-b091-fe44603495be}\"\r\n                    StaticName=\"ParentId\"\r\n                    Name=\"ParentId\"\r\n                    Indexed=\"TRUE\"/>";

			// Token: 0x0400668A RID: 26250
			internal const string IsReplyFieldDefinition = "\r\n                <Field DisplayName = \"IsReply\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7b44f7cb-1b05-4c18-91e5-ce8d651108e8}\"\r\n                    StaticName=\"IsReply\"\r\n                    Name=\"IsReply\"/>";

			// Token: 0x0400668B RID: 26251
			internal const string RecentReplyIdsFieldDefinition = "\r\n                <Field DisplayName = \"RecentReplyIds\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{ace7fa54-ecc6-449c-84c2-3d61f40d9755}\"\r\n                    StaticName=\"RecentReplyIds\"\r\n                    Name=\"RecentReplyIds\"/>";

			// Token: 0x0400668C RID: 26252
			internal const string LatestReplyDateFieldDefinition = "\r\n                <Field DisplayName = \"LatestReplyDate\"\r\n                    Type=\"DateTime\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{de0750f9-de26-4a3f-83c0-5757c3e2eee9}\"\r\n                    StaticName=\"LatestReplyDate\"\r\n                    Name=\"LatestReplyDate\"\r\n                    Indexed=\"TRUE\"/>";

			// Token: 0x0400668D RID: 26253
			internal const string CommentsDisabledFieldDefinition = "\r\n                <Field DisplayName = \"CommentsDisabled\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{09F618FA-1CDB-44A8-84E4-21E9CFFEEDB2}\"\r\n                    StaticName=\"CommentsDisabled\"\r\n                    Name=\"CommentsDisabled\"/>";

			// Token: 0x0400668E RID: 26254
			internal const string ReplyCountFieldDefinition = "\r\n                <Field DisplayName= \"ReplyCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{652B3B07-0F20-43FC-B0AF-3B4EE6CC2714}\"\r\n                    StaticName=\"ReplyCount\"\r\n                    Name=\"ReplyCount\"/>";

			// Token: 0x0400668F RID: 26255
			internal const string LikeCountFieldDefinition = "\r\n                <Field DisplayName= \"LikeCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{9E9AE0E7-C9AE-475A-A8B5-6BBE60396211}\"\r\n                    StaticName=\"LikeCount\"\r\n                    Name=\"LikeCount\"/>";

			// Token: 0x04006690 RID: 26256
			internal const string LikedByFieldDefinition = "\r\n                <Field DisplayName= \"LikedBy\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{2C57F564-A77D-4A51-84E3-7A10AA26D7D7}\"\r\n                    StaticName=\"LikedBy\"\r\n                    Name=\"LikedBy\"/>";

			// Token: 0x04006691 RID: 26257
			internal static string ListDefinition = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<List xmlns:ows=\"Microsoft SharePoint\"\r\n    BaseType=\"0\"\r\n    Direction=\"$Resources:Direction;\"\r\n    Title=\"Comments.30017244-8B12-4607-9D41-89A859BD352D\"\r\n    Description=\"Comment List\"\r\n    ServerTemplate=\"100\"\r\n    Hidden=\"TRUE\"\r\n    HiddenList=\"TRUE\"\r\n    SecurityBits=\"24\"\r\n    NoCrawl=\"TRUE\"\r\n    DisableGridEditing=\"TRUE\">\r\n  <MetaData>\r\n    <Fields>\r\n                <Field DisplayName=\"Text\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{67d33aca-23e0-423c-928c-e89b9682d0d9}\"\r\n                    StaticName=\"Text\"\r\n                    Name=\"Text\" />\r\n                <Field DisplayName=\"Owner\"\r\n                    Type=\"User\"\r\n                    Required=\"TRUE\"\r\n                    List=\"UserInfo\"\r\n                    ID=\"{60e00821-b90e-446b-8bed-a7ff53429959}\"\r\n                    StaticName=\"Owner\"\r\n                    Name=\"Owner\"\r\n                    Indexed=\"TRUE\"/>\r\n                <Field DisplayName= \"OwnerType\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{975e3e6d-7f33-435c-bc5a-c776754c9430}\"\r\n                    StaticName=\"OwnerType\"\r\n                    Name=\"OwnerType\" />\r\n                <Field DisplayName = \"ListId\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{f12e1164-56d5-4989-b42e-209983661ec1}\"\r\n                    StaticName=\"ListId\"\r\n                    Name=\"ListId\"/>\r\n                <Field DisplayName = \"ItemId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{260f9cbd-d13f-4bf0-8d49-6fe591d543c0}\"\r\n                    StaticName=\"ItemId\"\r\n                    Name=\"ItemId\"/>\r\n                <Field DisplayName = \"ItemGuid\"\r\n                    Type=\"Guid\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{78d97704-c8fd-4b3d-8cce-4bbed2d4e9c8}\"\r\n                    StaticName=\"ItemGuid\"\r\n                    Name=\"ItemGuid\"/>\r\n                <Field DisplayName = \"ParentId\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7da1b310-5988-42af-b091-fe44603495be}\"\r\n                    StaticName=\"ParentId\"\r\n                    Name=\"ParentId\"\r\n                    Indexed=\"TRUE\"/>\r\n                <Field DisplayName = \"IsReply\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{7b44f7cb-1b05-4c18-91e5-ce8d651108e8}\"\r\n                    StaticName=\"IsReply\"\r\n                    Name=\"IsReply\"/>\r\n                <Field DisplayName = \"RecentReplyIds\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{ace7fa54-ecc6-449c-84c2-3d61f40d9755}\"\r\n                    StaticName=\"RecentReplyIds\"\r\n                    Name=\"RecentReplyIds\"/>\r\n                <Field DisplayName = \"LatestReplyDate\"\r\n                    Type=\"DateTime\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{de0750f9-de26-4a3f-83c0-5757c3e2eee9}\"\r\n                    StaticName=\"LatestReplyDate\"\r\n                    Name=\"LatestReplyDate\"\r\n                    Indexed=\"TRUE\"/>\r\n                <Field DisplayName = \"CommentsDisabled\"\r\n                    Type=\"Boolean\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{09F618FA-1CDB-44A8-84E4-21E9CFFEEDB2}\"\r\n                    StaticName=\"CommentsDisabled\"\r\n                    Name=\"CommentsDisabled\"/>\r\n                <Field DisplayName= \"ReplyCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{652B3B07-0F20-43FC-B0AF-3B4EE6CC2714}\"\r\n                    StaticName=\"ReplyCount\"\r\n                    Name=\"ReplyCount\"/>\r\n                <Field DisplayName= \"LikeCount\"\r\n                    Type=\"Integer\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{9E9AE0E7-C9AE-475A-A8B5-6BBE60396211}\"\r\n                    StaticName=\"LikeCount\"\r\n                    Name=\"LikeCount\"/>\r\n                <Field DisplayName= \"LikedBy\"\r\n                    Type=\"Note\"\r\n                    Required=\"TRUE\"\r\n                    ID=\"{2C57F564-A77D-4A51-84E3-7A10AA26D7D7}\"\r\n                    StaticName=\"LikedBy\"\r\n                    Name=\"LikedBy\"/></Fields>\r\n    <Forms>\r\n      <Form Type=\"DisplayForm\" Url=\"DispForm.aspx\" SetupPath=\"pages\\form.aspx\" WebPartZoneID=\"Main\" />\r\n      <Form Type=\"EditForm\" Url=\"EditForm.aspx\" SetupPath=\"pages\\form.aspx\" WebPartZoneID=\"Main\" />\r\n      <Form Type=\"NewForm\" Url=\"NewForm.aspx\" SetupPath=\"pages\\form.aspx\" WebPartZoneID=\"Main\" />\r\n    </Forms>\r\n  </MetaData>\r\n</List>";

			// Token: 0x04006692 RID: 26258
			internal static string CreatedFieldDefinition = "\r\n                <Field ID=\"" + SPBuiltInFieldId.Created + "\"\r\n                    Name=\"Created\"\r\n                    SourceID=\"http://schemas.microsoft.com/sharepoint/v3\"\r\n                    StaticName=\"Created\"\r\n                    DisplayName=\"$Resources:core,Created;\"\r\n                    Indexed=\"TRUE\"/>";
		}

		// Token: 0x02001179 RID: 4473
		internal static class Queries
		{
			// Token: 0x04006693 RID: 26259
			internal const string OrderByLatestReply = "<OrderBy><FieldRef Name=\"LatestReplyDate\" Ascending=\"FALSE\" /></OrderBy>";

			// Token: 0x04006694 RID: 26260
			internal const string OrderByID = "<OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>";

			// Token: 0x04006695 RID: 26261
			internal const string GetCommentedItemRootFolder = "<Where><And><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">{0}</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">{1}</Value></Eq></And></Where>";
		}

		// Token: 0x0200117A RID: 4474
		[Serializable]
		public struct LikeData
		{
			// Token: 0x170035ED RID: 13805
			// (get) Token: 0x0600B36C RID: 45932 RVA: 0x004813D3 File Offset: 0x0047F5D3
			// (set) Token: 0x0600B36D RID: 45933 RVA: 0x004813DB File Offset: 0x0047F5DB
			public int UserId { get; set; }

			// Token: 0x170035EE RID: 13806
			// (get) Token: 0x0600B36E RID: 45934 RVA: 0x004813E4 File Offset: 0x0047F5E4
			// (set) Token: 0x0600B36F RID: 45935 RVA: 0x004813EC File Offset: 0x0047F5EC
			public DateTime DateTime { get; set; }

			// Token: 0x0600B370 RID: 45936 RVA: 0x004813F5 File Offset: 0x0047F5F5
			public LikeData(int userId, DateTime dateTime)
			{
				this = default(SPCommentList.LikeData);
				this.UserId = userId;
				this.DateTime = dateTime;
			}
		}

		// Token: 0x0200117B RID: 4475
		private enum UserType
		{
			// Token: 0x04006699 RID: 26265
			Internal,
			// Token: 0x0400669A RID: 26266
			External,
			// Token: 0x0400669B RID: 26267
			Anonymous
		}

		// Token: 0x0200117C RID: 4476
		private class IdComparer : IComparer<string>
		{
			// Token: 0x0600B371 RID: 45937 RVA: 0x0048140C File Offset: 0x0047F60C
			public int Compare(string a, string b)
			{
				int num = 0;
				int num2 = 0;
				int.TryParse(a, out num);
				int.TryParse(b, out num2);
				return num.CompareTo(num2);
			}
		}
	}
}
