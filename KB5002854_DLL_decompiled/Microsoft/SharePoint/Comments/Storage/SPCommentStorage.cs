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

namespace Microsoft.SharePoint.Comments.Storage;

internal class SPCommentStorage : ISPCommentStorage, IDisposable
{
	internal enum CommentField
	{
		Id,
		SiteId,
		DocId,
		Text,
		ParentId,
		UserId,
		Created,
		LatestReplyDate,
		UIVersion,
		Location,
		ReplyCount,
		LikeCount,
		ModifiedBy,
		ModifiedDate,
		LikeId,
		UserLoginName,
		UserTitle,
		UserEmail,
		UserIsDomainGroup,
		UserIsActive,
		UserIsDeleted,
		ModifiedByLoginName,
		ModifiedByTitle,
		ModifiedByEmail,
		ModifiedByIsDomainGroup,
		ModifiedByIsActive,
		ModifiedByIsDeleted
	}

	internal enum CommentExportField
	{
		Id,
		Text,
		ParentId,
		UserId,
		Created,
		UIVersion,
		ModifiedBy,
		ModifiedDate,
		Location
	}

	internal enum UserActionField
	{
		CommentId,
		Time,
		UserId,
		UserLoginName,
		UserTitle,
		UserEmail,
		UserIsDomainGroup,
		UserIsActive,
		UserIsDeleted
	}

	internal const int UnknownCommentUser = -1;

	private const int DefaultLimit = 30;

	private const int MaxLimit = 200;

	private const int MaxGetNumberOfReplies = 10;

	private const int MaxCommentsPerFile = int.MaxValue;

	private const int MaxGetNumberOfLikes = 2;

	private const int ParentIdL1Comment = 0;

	private const int DefaultNumberOfLikes = 50;

	internal const int MaxExportLimit = 2000;

	private static readonly Guid OwnerInfoWithEmailKsId = new Guid("F4AB837A-65F9-4ED7-97DD-7EF771CFE256");

	private static readonly Guid GetCommentsUseDisabledFlagKsId = new Guid("2AFADF7A-B348-4D9B-A652-A01523CBBF55");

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
		if (GetCommentsDisabled(commentedItem))
		{
			throw new SPCommentException("Comments are disabled for this item.", SPCommentErrorCode.CommentsDisabledOnItem);
		}
		if (commentedItem.CommentCount >= int.MaxValue)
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
		try
		{
			Guid? siteId = commentedItem.Web.Site.ID;
			Guid? docId = commentedItem.UniqueId;
			byte[] bytes = Encoding.UTF8.GetBytes(comment.Text);
			int? parentId = num;
			int? userId = comment.User.ID;
			int? uIVersion = (int)commentedItem[SPBuiltInFieldId._UIVersion];
			string location = null;
			SqlParameter CommentId;
			SqlParameter ActivityProperties;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddDocComment(siteId, docId, bytes, parentId, userId, true, location, uIVersion, out CommentId, out ActivityProperties);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			HandleSQLResult(sPSqlCommand.ReturnValue);
			SPPrincipalInfo ownerInfo = ((!SPKillSwitch.IsActivated(OwnerInfoWithEmailKsId, "01/08/2018", "CommentOwnerInfoWithEmailKsId")) ? SPPrincipalInfo.CreateFromSPUser(comment.User) : SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, SPPrincipalType.User, comment.User.LoginName, comment.User));
			SPCommentInformation sPCommentInformation = new SPCommentInformation();
			sPCommentInformation.Id = (int)CommentId.Value;
			sPCommentInformation.Text = comment.Text;
			sPCommentInformation.OwnerInfo = ownerInfo;
			sPCommentInformation.ParentId = num;
			sPCommentInformation.IsReply = comment.ParentComment != null;
			sPCommentInformation.ReplyCount = 0;
			sPCommentInformation.CreatedDate = DateTime.UtcNow;
			sPCommentInformation.LatestReplyDate = DateTime.UtcNow;
			sPCommentInformation.LikeCount = 0;
			sPCommentInformation.ParentComment = comment.ParentComment;
			SPCommentInformation commentInfo = sPCommentInformation;
			addCommentResult.Comment = new SPComment(commentedItem, commentInfo);
			addCommentResult.ActivityAttributes = ParseActivityAttributes(ActivityProperties.Value as string);
			return addCommentResult;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654240u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AddComment: SiteId {0}. DocId {1}. ParentId {2}. Exception: {3}.", commentedItem.Web.Site.ID, commentedItem.UniqueId, num, ex);
			throw;
		}
	}

	public void DeleteComment(SPComment comment)
	{
		if (comment == null)
		{
			throw new ArgumentNullException("comment");
		}
		try
		{
			SqlSession sqlSession = comment.CommentedItem.Web.Site.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteDocComment(comment.CommentedItem.Web.Site.ID, comment.CommentedItem.UniqueId, Convert.ToInt32(comment.Id));
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			HandleSQLResult(sPSqlCommand.ReturnValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654241u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DeleteComment: SiteId {0}. DocId {1}. Id {2}. Exception: {3}.", comment.CommentedItem.Web.Site.ID, comment.CommentedItem.UniqueId, comment.Id, ex);
			throw;
		}
	}

	public void DeleteComments(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		SqlSession sqlSession = item.Web.Site.SqlSession;
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteAllDocComments(item.Web.Site.ID, item.UniqueId);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			HandleSQLResult(sPSqlCommand.ReturnValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654242u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DeleteComments: SiteId {0}. DocId {1}. Exception: {2}.", item.Web.Site.ID, item.UniqueId, ex);
			throw;
		}
	}

	public SPComment GetComment(SPListItem commentedItem, int id)
	{
		if (commentedItem == null)
		{
			throw new ArgumentNullException("commentedItem");
		}
		int? userId = null;
		if (commentedItem.Web.CurrentUser != null && !commentedItem.Web.CurrentUser.IsShareByLinkGuestUser)
		{
			userId = commentedItem.Web.CurrentUser.ID;
		}
		SPComment sPComment = null;
		try
		{
			SqlSession sqlSession = commentedItem.Web.Site.SqlSession;
			Guid? siteId = commentedItem.Web.Site.ID;
			Guid? docId = commentedItem.UniqueId;
			int? id2 = id;
			int? numberOfReplies = 0;
			int? numberOfLikes = 0;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocComment(siteId, docId, id2, numberOfReplies, userId, numberOfLikes);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			SPCommentInformation sPCommentInformation = null;
			while (sqlDataReader.Read())
			{
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				sPCommentInformation = ConvertRowToCommentInfo(array, hasUserInfo: true);
			}
			if (sPCommentInformation == null)
			{
				ULS.SendTraceTag(24654243u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetComment: Comment was not found. SiteId {0}. DocId {1}. Id {2}", commentedItem.Web.Site.ID, commentedItem.UniqueId, id);
				return null;
			}
			if (sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					object[] array2 = new object[sqlDataReader.FieldCount];
					sqlDataReader.GetValues(array2);
					SPUserActionInformation sPUserActionInformation = ConvertRowToLikeInformation(array2);
					SPLikeInformation item = new SPLikeInformation(sPUserActionInformation.User, sPUserActionInformation.Time);
					sPCommentInformation.LikedBy.Add(item);
				}
			}
			return new SPComment(commentedItem, sPCommentInformation);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654272u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetComment: SiteId {0}. DocId {1}. Id {2}. Exception: {3}.", commentedItem.Web.Site.ID, commentedItem.UniqueId, id, ex);
			throw;
		}
	}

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
		if (!SPKillSwitch.IsActivated(GetCommentsUseDisabledFlagKsId, "4/17/2018", "GetCommentsUseDisabledFlag") && GetCommentsDisabled(commentedItem))
		{
			ULS.SendTraceTag(36844552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Comments are disabled on item.");
			return commentQueryResult;
		}
		CommentsToken nextPageToken;
		IList<SPCommentInformation> docComments = GetDocComments(commentedItem, query, out nextPageToken);
		if (nextPageToken != null)
		{
			commentQueryResult.PageInfo = nextPageToken.ToString();
			commentQueryResult.HasNextLink = true;
		}
		bool flag = query.NumberOfLikes > 0;
		foreach (SPCommentInformation item in docComments)
		{
			SPComment sPComment = new SPComment(commentedItem, item);
			if (query.WithReplies)
			{
				sPComment.ReplyResult = new CommentQueryResult();
				if (item.Replies.Count > 0)
				{
					foreach (SPCommentInformation reply in item.Replies)
					{
						SPComment sPComment2 = new SPComment(commentedItem, reply);
						if (flag)
						{
							InitLikedByResult(sPComment2, reply.LikedBy);
						}
						sPComment.ReplyResult.Comments.Add(sPComment2);
					}
				}
				if (item.Replies.Count < sPComment.ReplyCount)
				{
					sPComment.ReplyResult.HasNextLink = true;
					if (item.Replies.Count > 0)
					{
						SPCommentInformation sPCommentInformation = item.Replies.Last();
						CommentsToken commentsToken = new CommentsToken(CommentsTokenType.SkipToken, sPCommentInformation, sPCommentInformation.CreatedDate);
						sPComment.ReplyResult.PageInfo = commentsToken.ToString();
					}
				}
			}
			if (flag)
			{
				InitLikedByResult(sPComment, item.LikedBy);
			}
			commentQueryResult.Comments.Add(sPComment);
		}
		commentQueryResult.TotalCount = commentedItem.CommentCount;
		return commentQueryResult;
	}

	public bool GetCommentsDisabled(SPListItem commentedItem)
	{
		if (commentedItem == null)
		{
			throw new ArgumentNullException("commentedItem");
		}
		int commentFlags = commentedItem.CommentFlags;
		return (commentFlags & 1) > 0;
	}

	public void SetCommentsDisabled(SPListItem commentedItem, bool value)
	{
		if (commentedItem == null)
		{
			throw new ArgumentNullException("commentedItem");
		}
		int commentFlags = commentedItem.CommentFlags;
		commentFlags = ((!value) ? (commentFlags & -2) : (commentFlags | 1));
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetCommentFlags(commentedItem.Web.Site.ID, commentedItem.UniqueId, commentFlags, commentedItem.Web.CurrentUser.ID);
		commentedItem.Web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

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
		int val = Math.Min(query.PageSize, 2000);
		val = Math.Max(val, 30);
		int value = val + 1;
		bool flag = false;
		int? lastId = null;
		int? lastParentId = null;
		CommentsToken commentsToken = CommentsToken.FromString(query.SkipToken);
		if (commentsToken != null)
		{
			lastParentId = commentsToken.ParentId;
			lastId = commentsToken.Id;
		}
		List<CommentExportData> list = new List<CommentExportData>();
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ExportDocComments(web.Site.ID, query.DocId, value, lastId, lastParentId);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				if (list.Count >= val)
				{
					flag = true;
					break;
				}
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				CommentExportData item = ConvertRowToCommentExportData(array);
				list.Add(item);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34669846u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ExportComments: SiteId {0}. DocId {1}. Exception: {2}.", web.Site.ID, query.DocId, ex);
			throw;
		}
		string skipToken = null;
		if (flag)
		{
			CommentExportData commentExportData = list.Last();
			CommentsToken commentsToken2 = new CommentsToken();
			commentsToken2.Id = commentExportData.Id;
			commentsToken2.ParentId = commentExportData.ParentId;
			commentsToken2.Time = commentExportData.Created;
			commentsToken2.Type = CommentsTokenType.SkipToken;
			CommentsToken commentsToken3 = commentsToken2;
			skipToken = commentsToken3.ToString();
		}
		return new CommentExportQueryResult(list, skipToken);
	}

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
			SPStoredProceduresContent.tvpDocComments DocComments;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ImportDocComments(commentedItem.Web.Site.ID, commentedItem.UniqueId, out DocComments);
			foreach (CommentImportData commentsDatum in commentsData)
			{
				DocComments.Add(commentedItem.Web.Site.ID, commentedItem.UniqueId, commentsDatum.ParentId, commentsDatum.Id, commentsDatum.Data, commentsDatum.UserId, commentsDatum.CreatedDate, commentsDatum.LatestReplyDate, commentsDatum.UIVersion, commentsDatum.ReplyCount, commentsDatum.LikeCount, commentsDatum.ModifiedBy, commentsDatum.ModifiedDate, commentsDatum.Location);
			}
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			HandleSQLResult(sPSqlCommand.ReturnValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34669847u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ImportComment: SiteId {0}. DocId {1}. Exception: {2}.", commentedItem.Web.Site.ID, commentedItem.UniqueId, ex);
			throw;
		}
	}

	private static IList<SPCommentInformation> GetDocComments(SPListItem commentedItem, CommentQuery query, out CommentsToken nextPageToken)
	{
		Dictionary<int, SPCommentInformation> dictionary = new Dictionary<int, SPCommentInformation>();
		nextPageToken = null;
		DateTime value = (query.Ascending ? SqlDateTime.MinValue.Value : SqlDateTime.MaxValue.Value);
		int num = 0;
		int? lastId = null;
		int num2 = Math.Min(query.NumPreviewReplies, 10);
		int num3 = Math.Min(query.Limit, 200);
		if (num3 <= 0)
		{
			num3 = 30;
		}
		int value2 = num3 + 1;
		int value3 = Math.Min(query.NumberOfLikes, 2);
		CommentQuerySortType sortType = query.SortType;
		CommentsToken commentsToken = CommentsToken.FromString(query.SkipToken);
		if (commentsToken != null)
		{
			value = commentsToken.Time;
			lastId = commentsToken.Id;
		}
		if (query.GetReplies)
		{
			num = int.Parse(query.CommentId);
			num2 = 0;
		}
		int? userId = null;
		if (commentedItem.Web.CurrentUser != null && !commentedItem.Web.CurrentUser.IsShareByLinkGuestUser)
		{
			userId = commentedItem.Web.CurrentUser.ID;
		}
		bool flag = false;
		try
		{
			Dictionary<int, SPCommentInformation> dictionary2 = new Dictionary<int, SPCommentInformation>();
			SqlSession sqlSession = commentedItem.Web.Site.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocComments(commentedItem.Web.Site.ID, commentedItem.UniqueId, num, value, (int)sortType, query.Ascending, value2, num2, userId, value3, lastId);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			int num4 = 0;
			while (sqlDataReader.Read())
			{
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				SPCommentInformation sPCommentInformation = ConvertRowToCommentInfo(array, hasUserInfo: true);
				if (num == sPCommentInformation.ParentId)
				{
					if (num4 >= num3)
					{
						flag = true;
						continue;
					}
					dictionary.Add(sPCommentInformation.Id, sPCommentInformation);
					num4++;
				}
				else
				{
					dictionary2.Add(sPCommentInformation.Id, sPCommentInformation);
				}
			}
			foreach (SPCommentInformation value4 in dictionary2.Values)
			{
				if (dictionary.ContainsKey(value4.ParentId))
				{
					SPCommentInformation sPCommentInformation2 = dictionary[value4.ParentId];
					sPCommentInformation2.Replies.Add(value4);
				}
			}
			if (sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					object[] array2 = new object[sqlDataReader.FieldCount];
					sqlDataReader.GetValues(array2);
					SPUserActionInformation sPUserActionInformation = ConvertRowToLikeInformation(array2);
					SPLikeInformation item = new SPLikeInformation(sPUserActionInformation.User, sPUserActionInformation.Time);
					if (dictionary.ContainsKey(sPUserActionInformation.EntityId))
					{
						dictionary[sPUserActionInformation.EntityId].LikedBy.Add(item);
					}
					else if (dictionary2.ContainsKey(sPUserActionInformation.EntityId))
					{
						dictionary2[sPUserActionInformation.EntityId].LikedBy.Add(item);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654274u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetComments: SiteId {0}. DocId {1}. SortType {2}. NumOfReplies = {3}. Exception: {4}.", commentedItem.Web.Site.ID, commentedItem.UniqueId, sortType, num2, ex);
			throw;
		}
		if (flag)
		{
			SPCommentInformation sPCommentInformation3 = dictionary.Values.Last();
			DateTime time = DateTime.MaxValue;
			switch (sortType)
			{
			case CommentQuerySortType.LatestReply:
				time = sPCommentInformation3.LatestReplyDate;
				break;
			case CommentQuerySortType.Created:
				time = sPCommentInformation3.CreatedDate;
				break;
			}
			nextPageToken = new CommentsToken(CommentsTokenType.SkipToken, dictionary.Values.Last(), time);
		}
		return dictionary.Values.ToList();
	}

	public void SaveComment(SPComment comment)
	{
		throw new NotImplementedException();
	}

	private static SPCommentInformation ConvertRowToCommentInfo(object[] row, bool hasUserInfo)
	{
		int id = (int)row[0];
		byte[] data = (byte[])row[3];
		string commentDataAsString = GetCommentDataAsString(data);
		int num = (int)row[5];
		int replyCount = (int)row[10];
		DateTime createdDate = DateTime.SpecifyKind((DateTime)row[6], DateTimeKind.Utc);
		DateTime latestReplyDate = DateTime.SpecifyKind((DateTime)row[7], DateTimeKind.Utc);
		int num2 = (int)row[4];
		SPPrincipalInfo ownerInfo = null;
		if (hasUserInfo)
		{
			ownerInfo = CreateSPPrincipalInfo(num, row, 15);
		}
		int? modifiedByUserId = row[12] as int?;
		SPPrincipalInfo modifiedBy = null;
		if (modifiedByUserId.HasValue && hasUserInfo)
		{
			modifiedBy = CreateSPPrincipalInfo(modifiedByUserId.Value, row, 21);
		}
		DateTime? modifiedDate = row[13] as DateTime?;
		if (modifiedDate.HasValue)
		{
			modifiedDate = DateTime.SpecifyKind(modifiedDate.Value, DateTimeKind.Utc);
		}
		int uIVersion = (int)row[8];
		string location = row[9] as string;
		int? num3 = row[11] as int?;
		int? num4 = row[14] as int?;
		SPCommentInformation sPCommentInformation = new SPCommentInformation();
		sPCommentInformation.Id = id;
		sPCommentInformation.Text = commentDataAsString;
		sPCommentInformation.OwnerInfo = ownerInfo;
		sPCommentInformation.ParentId = num2;
		sPCommentInformation.IsReply = num2 > 0;
		sPCommentInformation.ReplyCount = replyCount;
		sPCommentInformation.CreatedDate = createdDate;
		sPCommentInformation.LatestReplyDate = latestReplyDate;
		sPCommentInformation.ModifiedBy = modifiedBy;
		sPCommentInformation.ModifiedDate = modifiedDate;
		sPCommentInformation.UIVersion = uIVersion;
		sPCommentInformation.Location = location;
		sPCommentInformation.LikeCount = num3 ?? 0;
		sPCommentInformation.OwnerId = num;
		sPCommentInformation.ModifiedByUserId = modifiedByUserId;
		sPCommentInformation.Replies = new List<SPCommentInformation>();
		sPCommentInformation.LikedBy = new List<SPLikeInformation>();
		sPCommentInformation.IsLikedByUser = num4.HasValue;
		return sPCommentInformation;
	}

	private static CommentExportData ConvertRowToCommentExportData(object[] row)
	{
		int id = (int)row[0];
		byte[] text = (byte[])row[1];
		int userId = (int)row[3];
		DateTime created = DateTime.SpecifyKind((DateTime)row[4], DateTimeKind.Utc);
		int parentId = (int)row[2];
		int? modifiedBy = row[6] as int?;
		DateTime? modifiedDate = row[7] as DateTime?;
		if (modifiedDate.HasValue)
		{
			modifiedDate = DateTime.SpecifyKind(modifiedDate.Value, DateTimeKind.Utc);
		}
		int uIVersion = (int)row[5];
		string location = row[8] as string;
		CommentExportData commentExportData = new CommentExportData();
		commentExportData.Id = id;
		commentExportData.Text = text;
		commentExportData.ParentId = parentId;
		commentExportData.UserId = userId;
		commentExportData.Created = created;
		commentExportData.ModifiedBy = modifiedBy;
		commentExportData.ModifiedDate = modifiedDate;
		commentExportData.UIVersion = uIVersion;
		commentExportData.Location = location;
		return commentExportData;
	}

	private static SPUserActionInformation ConvertRowToLikeInformation(object[] row)
	{
		int entityId = (int)row[0];
		DateTime time = DateTime.SpecifyKind((DateTime)row[1], DateTimeKind.Utc);
		int userId = (int)row[2];
		SPPrincipalInfo user = CreateSPPrincipalInfo(userId, row, 3);
		SPUserActionInformation sPUserActionInformation = new SPUserActionInformation();
		sPUserActionInformation.EntityId = entityId;
		sPUserActionInformation.EntityType = SPUserActionEntityType.Comment;
		sPUserActionInformation.Time = time;
		sPUserActionInformation.User = user;
		return sPUserActionInformation;
	}

	private static SPPrincipalInfo CreateSPPrincipalInfo(int userId, object[] row, int startIndex)
	{
		string columnValue = GetColumnValue<string>(row[startIndex]);
		string columnValue2 = GetColumnValue<string>(row[startIndex + 1]);
		string columnValue3 = GetColumnValue<string>(row[startIndex + 2]);
		bool columnValue4 = GetColumnValue<bool>(row[startIndex + 3]);
		GetColumnValue<bool>(row[startIndex + 4]);
		Convert.ToBoolean(GetColumnValue<int>(row[startIndex + 5]));
		return new SPPrincipalInfo(MatchType.AccountName, (!columnValue4) ? SPPrincipalType.User : SPPrincipalType.SecurityGroup, columnValue, userId, columnValue3, string.Empty, string.Empty, columnValue2, string.Empty, string.Empty);
	}

	private static T GetColumnValue<T>(object column)
	{
		T result = default(T);
		if (!(column is DBNull))
		{
			return (T)column;
		}
		return result;
	}

	private static void HandleSQLResult(int returnValue)
	{
		if (returnValue == 0)
		{
			return;
		}
		switch (returnValue)
		{
		case 212:
		case 1816:
			throw new SPException(SPResource.GetString("SiteLockedOrOverquota"), -2147023080);
		case 2:
			throw new FileNotFoundException();
		default:
			ULS.SendTraceTag(24654275u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unknown error. SQL return value {0}.", returnValue);
			throw new SPCommentException("Unknown error.", SPCommentErrorCode.Unknown);
		}
	}

	private static void InitLikedByResult(SPComment comment, IList<SPLikeInformation> likedBy)
	{
		comment.LikedByResult = new LikedByQueryResult();
		if (likedBy.Count > 0)
		{
			comment.LikedByResult.LikesInfo.AddRange(likedBy);
		}
		if (likedBy.Count < comment.LikeCount)
		{
			SPLikeInformation sPLikeInformation = likedBy.Last();
			SPUserActionToken sPUserActionToken = new SPUserActionToken(sPLikeInformation.User.PrincipalId, sPLikeInformation.DateTime);
			comment.LikedByResult.SkipToken = sPUserActionToken.ToString();
		}
	}

	private static ActivityCreationAttributes ParseActivityAttributes(string activityProperties)
	{
		ActivityCreationAttributes result = null;
		if (activityProperties != null)
		{
			string[] array = activityProperties.Split(',');
			if (array.Length == 2 && long.TryParse(array[0], out var result2) && DateTime.TryParse(array[1], out var result3))
			{
				result3 = DateTime.SpecifyKind(result3, DateTimeKind.Utc);
				result = new ActivityCreationAttributes(result3, result2);
			}
		}
		return result;
	}

	private static string GetCommentDataAsString(byte[] data)
	{
		return Encoding.UTF8.GetString(data);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}
