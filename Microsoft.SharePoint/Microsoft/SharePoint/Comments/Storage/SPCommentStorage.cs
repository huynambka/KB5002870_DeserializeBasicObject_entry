using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Comments.Migration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.UserActions;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments.Storage
{
	// Token: 0x0200117F RID: 4479
	internal class SPCommentStorage : ISPCommentStorage, IDisposable
	{
		// Token: 0x0600B376 RID: 45942 RVA: 0x00481524 File Offset: 0x0047F724
		public AddCommentResult AddComment(SPListItem commentedItem, CommentData comment)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			if (this.GetCommentsDisabled(commentedItem))
			{
				throw new SPCommentException("Comments are disabled for this item.", SPCommentErrorCode.CommentsDisabledOnItem);
			}
			if (commentedItem.CommentCount >= 2147483647)
			{
				throw new SPCommentException("File has reached the maximum number of comments.", SPCommentErrorCode.MaxNumberOfComments);
			}
			AddCommentResult addCommentResult = new AddCommentResult();
			int num = 0;
			if (comment.ParentComment != null)
			{
				num = int.Parse(comment.ParentComment.Id, CultureInfo.InvariantCulture);
			}
			SqlSession sqlSession = commentedItem.Web.Site.SqlSession;
			AddCommentResult addCommentResult2;
			try
			{
				Guid? guid = new Guid?(commentedItem.Web.Site.ID);
				Guid? guid2 = new Guid?(commentedItem.UniqueId);
				byte[] bytes = Encoding.UTF8.GetBytes(comment.Text);
				int? num2 = new int?(num);
				int? num3 = new int?(comment.User.ID);
				int? num4 = new int?((int)commentedItem[SPBuiltInFieldId._UIVersion]);
				string text = null;
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddDocComment(guid, guid2, bytes, num2, num3, new bool?(true), text, num4, out sqlParameter, out sqlParameter2))
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
					SPCommentStorage.HandleSQLResult(spsqlCommand.ReturnValue);
					SPPrincipalInfo spprincipalInfo;
					if (SPKillSwitch.IsActivated(SPCommentStorage.OwnerInfoWithEmailKsId, "01/08/2018", "CommentOwnerInfoWithEmailKsId"))
					{
						spprincipalInfo = SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, SPPrincipalType.User, comment.User.LoginName, comment.User);
					}
					else
					{
						spprincipalInfo = SPPrincipalInfo.CreateFromSPUser(comment.User);
					}
					SPCommentInformation spcommentInformation = new SPCommentInformation
					{
						Id = (int)sqlParameter.Value,
						Text = comment.Text,
						OwnerInfo = spprincipalInfo,
						ParentId = num,
						IsReply = (comment.ParentComment != null),
						ReplyCount = 0,
						CreatedDate = DateTime.UtcNow,
						LatestReplyDate = DateTime.UtcNow,
						LikeCount = 0,
						ParentComment = comment.ParentComment
					};
					addCommentResult.Comment = new SPComment(commentedItem, spcommentInformation);
					addCommentResult.ActivityAttributes = SPCommentStorage.ParseActivityAttributes(sqlParameter2.Value as string);
					addCommentResult2 = addCommentResult;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654240U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AddComment: SiteId {0}. DocId {1}. ParentId {2}. Exception: {3}.", new object[]
				{
					commentedItem.Web.Site.ID,
					commentedItem.UniqueId,
					num,
					ex
				});
				throw;
			}
			return addCommentResult2;
		}

		// Token: 0x0600B377 RID: 45943 RVA: 0x004817CC File Offset: 0x0047F9CC
		public void DeleteComment(SPComment comment)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			try
			{
				SqlSession sqlSession = comment.CommentedItem.Web.Site.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteDocComment(new Guid?(comment.CommentedItem.Web.Site.ID), new Guid?(comment.CommentedItem.UniqueId), new int?(Convert.ToInt32(comment.Id))))
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
					SPCommentStorage.HandleSQLResult(spsqlCommand.ReturnValue);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654241U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DeleteComment: SiteId {0}. DocId {1}. Id {2}. Exception: {3}.", new object[]
				{
					comment.CommentedItem.Web.Site.ID,
					comment.CommentedItem.UniqueId,
					comment.Id,
					ex
				});
				throw;
			}
		}

		// Token: 0x0600B378 RID: 45944 RVA: 0x004818E0 File Offset: 0x0047FAE0
		public void DeleteComments(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			SqlSession sqlSession = item.Web.Site.SqlSession;
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteAllDocComments(new Guid?(item.Web.Site.ID), new Guid?(item.UniqueId)))
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
					SPCommentStorage.HandleSQLResult(spsqlCommand.ReturnValue);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654242U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DeleteComments: SiteId {0}. DocId {1}. Exception: {2}.", new object[]
				{
					item.Web.Site.ID,
					item.UniqueId,
					ex
				});
				throw;
			}
		}

		// Token: 0x0600B379 RID: 45945 RVA: 0x004819C0 File Offset: 0x0047FBC0
		public SPComment GetComment(SPListItem commentedItem, int id)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			int? num = null;
			if (commentedItem.Web.CurrentUser != null && !commentedItem.Web.CurrentUser.IsShareByLinkGuestUser)
			{
				num = new int?(commentedItem.Web.CurrentUser.ID);
			}
			SPComment spcomment = null;
			try
			{
				SqlSession sqlSession = commentedItem.Web.Site.SqlSession;
				Guid? guid = new Guid?(commentedItem.Web.Site.ID);
				Guid? guid2 = new Guid?(commentedItem.UniqueId);
				int? num2 = new int?(id);
				int? num3 = new int?(0);
				int? num4 = new int?(0);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocComment(guid, guid2, num2, num3, num, num4))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						SPCommentInformation spcommentInformation = null;
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							spcommentInformation = SPCommentStorage.ConvertRowToCommentInfo(array, true);
						}
						if (spcommentInformation == null)
						{
							ULS.SendTraceTag(24654243U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetComment: Comment was not found. SiteId {0}. DocId {1}. Id {2}", new object[]
							{
								commentedItem.Web.Site.ID,
								commentedItem.UniqueId,
								id
							});
							return null;
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								object[] array2 = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array2);
								SPUserActionInformation spuserActionInformation = SPCommentStorage.ConvertRowToLikeInformation(array2);
								SPLikeInformation splikeInformation = new SPLikeInformation(spuserActionInformation.User, spuserActionInformation.Time);
								spcommentInformation.LikedBy.Add(splikeInformation);
							}
						}
						spcomment = new SPComment(commentedItem, spcommentInformation);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654272U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetComment: SiteId {0}. DocId {1}. Id {2}. Exception: {3}.", new object[]
				{
					commentedItem.Web.Site.ID,
					commentedItem.UniqueId,
					id,
					ex
				});
				throw;
			}
			return spcomment;
		}

		// Token: 0x0600B37A RID: 45946 RVA: 0x00481C30 File Offset: 0x0047FE30
		public CommentQueryResult GetComments(SPListItem commentedItem, CommentQuery query)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			CommentQueryResult commentQueryResult = new CommentQueryResult();
			if (!SPKillSwitch.IsActivated(SPCommentStorage.GetCommentsUseDisabledFlagKsId, "4/17/2018", "GetCommentsUseDisabledFlag") && this.GetCommentsDisabled(commentedItem))
			{
				ULS.SendTraceTag(36844552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comments are disabled on item.");
				return commentQueryResult;
			}
			CommentsToken commentsToken;
			IList<SPCommentInformation> docComments = SPCommentStorage.GetDocComments(commentedItem, query, out commentsToken);
			if (commentsToken != null)
			{
				commentQueryResult.PageInfo = commentsToken.ToString();
				commentQueryResult.HasNextLink = true;
			}
			bool flag = query.NumberOfLikes > 0;
			foreach (SPCommentInformation spcommentInformation in docComments)
			{
				SPComment spcomment = new SPComment(commentedItem, spcommentInformation);
				if (query.WithReplies)
				{
					spcomment.ReplyResult = new CommentQueryResult();
					if (spcommentInformation.Replies.Count > 0)
					{
						foreach (SPCommentInformation spcommentInformation2 in spcommentInformation.Replies)
						{
							SPComment spcomment2 = new SPComment(commentedItem, spcommentInformation2);
							if (flag)
							{
								SPCommentStorage.InitLikedByResult(spcomment2, spcommentInformation2.LikedBy);
							}
							spcomment.ReplyResult.Comments.Add(spcomment2);
						}
					}
					if (spcommentInformation.Replies.Count < spcomment.ReplyCount)
					{
						spcomment.ReplyResult.HasNextLink = true;
						if (spcommentInformation.Replies.Count > 0)
						{
							SPCommentInformation spcommentInformation3 = spcommentInformation.Replies.Last<SPCommentInformation>();
							CommentsToken commentsToken2 = new CommentsToken(CommentsTokenType.SkipToken, spcommentInformation3, spcommentInformation3.CreatedDate);
							spcomment.ReplyResult.PageInfo = commentsToken2.ToString();
						}
					}
				}
				if (flag)
				{
					SPCommentStorage.InitLikedByResult(spcomment, spcommentInformation.LikedBy);
				}
				commentQueryResult.Comments.Add(spcomment);
			}
			commentQueryResult.TotalCount = (long)commentedItem.CommentCount;
			return commentQueryResult;
		}

		// Token: 0x0600B37B RID: 45947 RVA: 0x00481E44 File Offset: 0x00480044
		public bool GetCommentsDisabled(SPListItem commentedItem)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			int commentFlags = commentedItem.CommentFlags;
			return (commentFlags & 1) > 0;
		}

		// Token: 0x0600B37C RID: 45948 RVA: 0x00481E6C File Offset: 0x0048006C
		public void SetCommentsDisabled(SPListItem commentedItem, bool value)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			int num = commentedItem.CommentFlags;
			if (value)
			{
				num |= 1;
			}
			else
			{
				num &= -2;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetCommentFlags(new Guid?(commentedItem.Web.Site.ID), new Guid?(commentedItem.UniqueId), new int?(num), new int?(commentedItem.Web.CurrentUser.ID)))
			{
				commentedItem.Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600B37D RID: 45949 RVA: 0x00481F18 File Offset: 0x00480118
		internal static CommentExportQueryResult ExportComments(SPWeb web, CommentExportQuery query)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (!web.Site.ContentDatabase.SupportsCommentsImportExport)
			{
				throw new NotSupportedException();
			}
			SqlSession sqlSession = web.Site.SqlSession;
			int num = Math.Min(query.PageSize, 2000);
			num = Math.Max(num, 30);
			int num2 = num + 1;
			bool flag = false;
			int? num3 = null;
			int? num4 = null;
			CommentsToken commentsToken = CommentsToken.FromString(query.SkipToken);
			if (commentsToken != null)
			{
				num4 = new int?(commentsToken.ParentId);
				num3 = new int?(commentsToken.Id);
			}
			List<CommentExportData> list = new List<CommentExportData>();
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ExportDocComments(new Guid?(web.Site.ID), new Guid?(query.DocId), new int?(num2), num3, num4))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							if (list.Count >= num)
							{
								flag = true;
								break;
							}
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							CommentExportData commentExportData = SPCommentStorage.ConvertRowToCommentExportData(array);
							list.Add(commentExportData);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34669846U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ExportComments: SiteId {0}. DocId {1}. Exception: {2}.", new object[]
				{
					web.Site.ID,
					query.DocId,
					ex
				});
				throw;
			}
			string text = null;
			if (flag)
			{
				CommentExportData commentExportData2 = list.Last<CommentExportData>();
				CommentsToken commentsToken2 = new CommentsToken
				{
					Id = commentExportData2.Id,
					ParentId = commentExportData2.ParentId,
					Time = commentExportData2.Created,
					Type = CommentsTokenType.SkipToken
				};
				text = commentsToken2.ToString();
			}
			return new CommentExportQueryResult(list, text);
		}

		// Token: 0x0600B37E RID: 45950 RVA: 0x0048213C File Offset: 0x0048033C
		internal static void ImportComments(SPListItem commentedItem, IList<CommentImportData> commentsData)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			if (commentsData == null || commentsData.Count == 0)
			{
				throw new ArgumentNullException("commentsData");
			}
			if (!commentedItem.Web.Site.ContentDatabase.SupportsCommentsImportExport)
			{
				throw new NotSupportedException();
			}
			SqlSession sqlSession = commentedItem.Web.Site.SqlSession;
			try
			{
				SPStoredProceduresContent.tvpDocComments tvpDocComments;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ImportDocComments(new Guid?(commentedItem.Web.Site.ID), new Guid?(commentedItem.UniqueId), out tvpDocComments))
				{
					foreach (CommentImportData commentImportData in commentsData)
					{
						tvpDocComments.Add(commentedItem.Web.Site.ID, commentedItem.UniqueId, commentImportData.ParentId, commentImportData.Id, commentImportData.Data, commentImportData.UserId, commentImportData.CreatedDate, commentImportData.LatestReplyDate, commentImportData.UIVersion, commentImportData.ReplyCount, commentImportData.LikeCount, commentImportData.ModifiedBy, commentImportData.ModifiedDate, commentImportData.Location);
					}
					sqlSession.ExecuteNonQuery(spsqlCommand);
					SPCommentStorage.HandleSQLResult(spsqlCommand.ReturnValue);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34669847U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ImportComment: SiteId {0}. DocId {1}. Exception: {2}.", new object[]
				{
					commentedItem.Web.Site.ID,
					commentedItem.UniqueId,
					ex
				});
				throw;
			}
		}

		// Token: 0x0600B37F RID: 45951 RVA: 0x004822F0 File Offset: 0x004804F0
		private static IList<SPCommentInformation> GetDocComments(SPListItem commentedItem, CommentQuery query, out CommentsToken nextPageToken)
		{
			Dictionary<int, SPCommentInformation> dictionary = new Dictionary<int, SPCommentInformation>();
			nextPageToken = null;
			DateTime dateTime = (query.Ascending ? SqlDateTime.MinValue.Value : SqlDateTime.MaxValue.Value);
			int num = 0;
			int? num2 = null;
			int num3 = Math.Min(query.NumPreviewReplies, 10);
			int num4 = Math.Min(query.Limit, 200);
			if (num4 <= 0)
			{
				num4 = 30;
			}
			int num5 = num4 + 1;
			int num6 = Math.Min(query.NumberOfLikes, 2);
			CommentQuerySortType sortType = query.SortType;
			CommentsToken commentsToken = CommentsToken.FromString(query.SkipToken);
			if (commentsToken != null)
			{
				dateTime = commentsToken.Time;
				num2 = new int?(commentsToken.Id);
			}
			if (query.GetReplies)
			{
				num = int.Parse(query.CommentId);
				num3 = 0;
			}
			int? num7 = null;
			if (commentedItem.Web.CurrentUser != null && !commentedItem.Web.CurrentUser.IsShareByLinkGuestUser)
			{
				num7 = new int?(commentedItem.Web.CurrentUser.ID);
			}
			bool flag = false;
			try
			{
				Dictionary<int, SPCommentInformation> dictionary2 = new Dictionary<int, SPCommentInformation>();
				SqlSession sqlSession = commentedItem.Web.Site.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocComments(new Guid?(commentedItem.Web.Site.ID), new Guid?(commentedItem.UniqueId), new int?(num), new DateTime?(dateTime), new int?((int)sortType), new bool?(query.Ascending), new int?(num5), new int?(num3), num7, new int?(num6), num2))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						int num8 = 0;
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							SPCommentInformation spcommentInformation = SPCommentStorage.ConvertRowToCommentInfo(array, true);
							if (num == spcommentInformation.ParentId)
							{
								if (num8 >= num4)
								{
									flag = true;
								}
								else
								{
									dictionary.Add(spcommentInformation.Id, spcommentInformation);
									num8++;
								}
							}
							else
							{
								dictionary2.Add(spcommentInformation.Id, spcommentInformation);
							}
						}
						foreach (SPCommentInformation spcommentInformation2 in dictionary2.Values)
						{
							if (dictionary.ContainsKey(spcommentInformation2.ParentId))
							{
								SPCommentInformation spcommentInformation3 = dictionary[spcommentInformation2.ParentId];
								spcommentInformation3.Replies.Add(spcommentInformation2);
							}
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								object[] array2 = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array2);
								SPUserActionInformation spuserActionInformation = SPCommentStorage.ConvertRowToLikeInformation(array2);
								SPLikeInformation splikeInformation = new SPLikeInformation(spuserActionInformation.User, spuserActionInformation.Time);
								if (dictionary.ContainsKey(spuserActionInformation.EntityId))
								{
									dictionary[spuserActionInformation.EntityId].LikedBy.Add(splikeInformation);
								}
								else if (dictionary2.ContainsKey(spuserActionInformation.EntityId))
								{
									dictionary2[spuserActionInformation.EntityId].LikedBy.Add(splikeInformation);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetComments: SiteId {0}. DocId {1}. SortType {2}. NumOfReplies = {3}. Exception: {4}.", new object[]
				{
					commentedItem.Web.Site.ID,
					commentedItem.UniqueId,
					sortType,
					num3,
					ex
				});
				throw;
			}
			if (flag)
			{
				SPCommentInformation spcommentInformation4 = dictionary.Values.Last<SPCommentInformation>();
				DateTime dateTime2 = DateTime.MaxValue;
				if (sortType == CommentQuerySortType.LatestReply)
				{
					dateTime2 = spcommentInformation4.LatestReplyDate;
				}
				else if (sortType == CommentQuerySortType.Created)
				{
					dateTime2 = spcommentInformation4.CreatedDate;
				}
				nextPageToken = new CommentsToken(CommentsTokenType.SkipToken, dictionary.Values.Last<SPCommentInformation>(), dateTime2);
			}
			return dictionary.Values.ToList<SPCommentInformation>();
		}

		// Token: 0x0600B380 RID: 45952 RVA: 0x00482734 File Offset: 0x00480934
		public void SaveComment(SPComment comment)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600B381 RID: 45953 RVA: 0x0048273C File Offset: 0x0048093C
		private static SPCommentInformation ConvertRowToCommentInfo(object[] row, bool hasUserInfo)
		{
			int num = (int)row[0];
			byte[] array = (byte[])row[3];
			string commentDataAsString = SPCommentStorage.GetCommentDataAsString(array);
			int num2 = (int)row[5];
			int num3 = (int)row[10];
			DateTime dateTime = DateTime.SpecifyKind((DateTime)row[6], DateTimeKind.Utc);
			DateTime dateTime2 = DateTime.SpecifyKind((DateTime)row[7], DateTimeKind.Utc);
			int num4 = (int)row[4];
			SPPrincipalInfo spprincipalInfo = null;
			if (hasUserInfo)
			{
				spprincipalInfo = SPCommentStorage.CreateSPPrincipalInfo(num2, row, 15);
			}
			int? num5 = row[12] as int?;
			SPPrincipalInfo spprincipalInfo2 = null;
			if (num5 != null && hasUserInfo)
			{
				spprincipalInfo2 = SPCommentStorage.CreateSPPrincipalInfo(num5.Value, row, 21);
			}
			DateTime? dateTime3 = row[13] as DateTime?;
			if (dateTime3 != null)
			{
				dateTime3 = new DateTime?(DateTime.SpecifyKind(dateTime3.Value, DateTimeKind.Utc));
			}
			int num6 = (int)row[8];
			string text = row[9] as string;
			int? num7 = row[11] as int?;
			int? num8 = row[14] as int?;
			return new SPCommentInformation
			{
				Id = num,
				Text = commentDataAsString,
				OwnerInfo = spprincipalInfo,
				ParentId = num4,
				IsReply = (num4 > 0),
				ReplyCount = num3,
				CreatedDate = dateTime,
				LatestReplyDate = dateTime2,
				ModifiedBy = spprincipalInfo2,
				ModifiedDate = dateTime3,
				UIVersion = num6,
				Location = text,
				LikeCount = (num7 ?? 0),
				OwnerId = num2,
				ModifiedByUserId = num5,
				Replies = new List<SPCommentInformation>(),
				LikedBy = new List<SPLikeInformation>(),
				IsLikedByUser = (num8 != null)
			};
		}

		// Token: 0x0600B382 RID: 45954 RVA: 0x00482914 File Offset: 0x00480B14
		private static CommentExportData ConvertRowToCommentExportData(object[] row)
		{
			int num = (int)row[0];
			byte[] array = (byte[])row[1];
			int num2 = (int)row[3];
			DateTime dateTime = DateTime.SpecifyKind((DateTime)row[4], DateTimeKind.Utc);
			int num3 = (int)row[2];
			int? num4 = row[6] as int?;
			DateTime? dateTime2 = row[7] as DateTime?;
			if (dateTime2 != null)
			{
				dateTime2 = new DateTime?(DateTime.SpecifyKind(dateTime2.Value, DateTimeKind.Utc));
			}
			int num5 = (int)row[5];
			string text = row[8] as string;
			return new CommentExportData
			{
				Id = num,
				Text = array,
				ParentId = num3,
				UserId = num2,
				Created = dateTime,
				ModifiedBy = num4,
				ModifiedDate = dateTime2,
				UIVersion = num5,
				Location = text
			};
		}

		// Token: 0x0600B383 RID: 45955 RVA: 0x00482A00 File Offset: 0x00480C00
		private static SPUserActionInformation ConvertRowToLikeInformation(object[] row)
		{
			int num = (int)row[0];
			DateTime dateTime = DateTime.SpecifyKind((DateTime)row[1], DateTimeKind.Utc);
			int num2 = (int)row[2];
			SPPrincipalInfo spprincipalInfo = SPCommentStorage.CreateSPPrincipalInfo(num2, row, 3);
			return new SPUserActionInformation
			{
				EntityId = num,
				EntityType = SPUserActionEntityType.Comment,
				Time = dateTime,
				User = spprincipalInfo
			};
		}

		// Token: 0x0600B384 RID: 45956 RVA: 0x00482A64 File Offset: 0x00480C64
		private static SPPrincipalInfo CreateSPPrincipalInfo(int userId, object[] row, int startIndex)
		{
			string columnValue = SPCommentStorage.GetColumnValue<string>(row[startIndex]);
			string columnValue2 = SPCommentStorage.GetColumnValue<string>(row[startIndex + 1]);
			string columnValue3 = SPCommentStorage.GetColumnValue<string>(row[startIndex + 2]);
			bool columnValue4 = SPCommentStorage.GetColumnValue<bool>(row[startIndex + 3]);
			SPCommentStorage.GetColumnValue<bool>(row[startIndex + 4]);
			Convert.ToBoolean(SPCommentStorage.GetColumnValue<int>(row[startIndex + 5]));
			return new SPPrincipalInfo(MatchType.AccountName, columnValue4 ? SPPrincipalType.SecurityGroup : SPPrincipalType.User, columnValue, userId, columnValue3, string.Empty, string.Empty, columnValue2, string.Empty, string.Empty);
		}

		// Token: 0x0600B385 RID: 45957 RVA: 0x00482AE0 File Offset: 0x00480CE0
		private static T GetColumnValue<T>(object column)
		{
			T t = default(T);
			if (!(column is DBNull))
			{
				t = (T)((object)column);
			}
			return t;
		}

		// Token: 0x0600B386 RID: 45958 RVA: 0x00482B08 File Offset: 0x00480D08
		private static void HandleSQLResult(int returnValue)
		{
			if (returnValue == 0)
			{
				return;
			}
			if (returnValue == 2)
			{
				throw new FileNotFoundException();
			}
			if (returnValue == 212 || returnValue == 1816)
			{
				throw new SPException(SPResource.GetString("SiteLockedOrOverquota", new object[0]), -2147023080);
			}
			ULS.SendTraceTag(24654275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unknown error. SQL return value {0}.", new object[] { returnValue });
			throw new SPCommentException("Unknown error.", SPCommentErrorCode.Unknown);
		}

		// Token: 0x0600B387 RID: 45959 RVA: 0x00482B84 File Offset: 0x00480D84
		private static void InitLikedByResult(SPComment comment, IList<SPLikeInformation> likedBy)
		{
			comment.LikedByResult = new LikedByQueryResult();
			if (likedBy.Count > 0)
			{
				comment.LikedByResult.LikesInfo.AddRange(likedBy);
			}
			if (likedBy.Count < comment.LikeCount)
			{
				SPLikeInformation splikeInformation = likedBy.Last<SPLikeInformation>();
				SPUserActionToken spuserActionToken = new SPUserActionToken(splikeInformation.User.PrincipalId, splikeInformation.DateTime);
				comment.LikedByResult.SkipToken = spuserActionToken.ToString();
			}
		}

		// Token: 0x0600B388 RID: 45960 RVA: 0x00482BF4 File Offset: 0x00480DF4
		private static ActivityCreationAttributes ParseActivityAttributes(string activityProperties)
		{
			ActivityCreationAttributes activityCreationAttributes = null;
			if (activityProperties != null)
			{
				string[] array = activityProperties.Split(new char[] { ',' });
				long num;
				DateTime dateTime;
				if (array.Length == 2 && long.TryParse(array[0], out num) && DateTime.TryParse(array[1], out dateTime))
				{
					dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
					activityCreationAttributes = new ActivityCreationAttributes(dateTime, num);
				}
			}
			return activityCreationAttributes;
		}

		// Token: 0x0600B389 RID: 45961 RVA: 0x00482C4C File Offset: 0x00480E4C
		private static string GetCommentDataAsString(byte[] data)
		{
			return Encoding.UTF8.GetString(data);
		}

		// Token: 0x0600B38A RID: 45962 RVA: 0x00482C59 File Offset: 0x00480E59
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600B38B RID: 45963 RVA: 0x00482C68 File Offset: 0x00480E68
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x040066A2 RID: 26274
		internal const int UnknownCommentUser = -1;

		// Token: 0x040066A3 RID: 26275
		private const int DefaultLimit = 30;

		// Token: 0x040066A4 RID: 26276
		private const int MaxLimit = 200;

		// Token: 0x040066A5 RID: 26277
		private const int MaxGetNumberOfReplies = 10;

		// Token: 0x040066A6 RID: 26278
		private const int MaxCommentsPerFile = 2147483647;

		// Token: 0x040066A7 RID: 26279
		private const int MaxGetNumberOfLikes = 2;

		// Token: 0x040066A8 RID: 26280
		private const int ParentIdL1Comment = 0;

		// Token: 0x040066A9 RID: 26281
		private const int DefaultNumberOfLikes = 50;

		// Token: 0x040066AA RID: 26282
		internal const int MaxExportLimit = 2000;

		// Token: 0x040066AB RID: 26283
		private static readonly Guid OwnerInfoWithEmailKsId = new Guid("F4AB837A-65F9-4ED7-97DD-7EF771CFE256");

		// Token: 0x040066AC RID: 26284
		private static readonly Guid GetCommentsUseDisabledFlagKsId = new Guid("2AFADF7A-B348-4D9B-A652-A01523CBBF55");

		// Token: 0x02001180 RID: 4480
		internal enum CommentField
		{
			// Token: 0x040066AE RID: 26286
			Id,
			// Token: 0x040066AF RID: 26287
			SiteId,
			// Token: 0x040066B0 RID: 26288
			DocId,
			// Token: 0x040066B1 RID: 26289
			Text,
			// Token: 0x040066B2 RID: 26290
			ParentId,
			// Token: 0x040066B3 RID: 26291
			UserId,
			// Token: 0x040066B4 RID: 26292
			Created,
			// Token: 0x040066B5 RID: 26293
			LatestReplyDate,
			// Token: 0x040066B6 RID: 26294
			UIVersion,
			// Token: 0x040066B7 RID: 26295
			Location,
			// Token: 0x040066B8 RID: 26296
			ReplyCount,
			// Token: 0x040066B9 RID: 26297
			LikeCount,
			// Token: 0x040066BA RID: 26298
			ModifiedBy,
			// Token: 0x040066BB RID: 26299
			ModifiedDate,
			// Token: 0x040066BC RID: 26300
			LikeId,
			// Token: 0x040066BD RID: 26301
			UserLoginName,
			// Token: 0x040066BE RID: 26302
			UserTitle,
			// Token: 0x040066BF RID: 26303
			UserEmail,
			// Token: 0x040066C0 RID: 26304
			UserIsDomainGroup,
			// Token: 0x040066C1 RID: 26305
			UserIsActive,
			// Token: 0x040066C2 RID: 26306
			UserIsDeleted,
			// Token: 0x040066C3 RID: 26307
			ModifiedByLoginName,
			// Token: 0x040066C4 RID: 26308
			ModifiedByTitle,
			// Token: 0x040066C5 RID: 26309
			ModifiedByEmail,
			// Token: 0x040066C6 RID: 26310
			ModifiedByIsDomainGroup,
			// Token: 0x040066C7 RID: 26311
			ModifiedByIsActive,
			// Token: 0x040066C8 RID: 26312
			ModifiedByIsDeleted
		}

		// Token: 0x02001181 RID: 4481
		internal enum CommentExportField
		{
			// Token: 0x040066CA RID: 26314
			Id,
			// Token: 0x040066CB RID: 26315
			Text,
			// Token: 0x040066CC RID: 26316
			ParentId,
			// Token: 0x040066CD RID: 26317
			UserId,
			// Token: 0x040066CE RID: 26318
			Created,
			// Token: 0x040066CF RID: 26319
			UIVersion,
			// Token: 0x040066D0 RID: 26320
			ModifiedBy,
			// Token: 0x040066D1 RID: 26321
			ModifiedDate,
			// Token: 0x040066D2 RID: 26322
			Location
		}

		// Token: 0x02001182 RID: 4482
		internal enum UserActionField
		{
			// Token: 0x040066D4 RID: 26324
			CommentId,
			// Token: 0x040066D5 RID: 26325
			Time,
			// Token: 0x040066D6 RID: 26326
			UserId,
			// Token: 0x040066D7 RID: 26327
			UserLoginName,
			// Token: 0x040066D8 RID: 26328
			UserTitle,
			// Token: 0x040066D9 RID: 26329
			UserEmail,
			// Token: 0x040066DA RID: 26330
			UserIsDomainGroup,
			// Token: 0x040066DB RID: 26331
			UserIsActive,
			// Token: 0x040066DC RID: 26332
			UserIsDeleted
		}
	}
}
