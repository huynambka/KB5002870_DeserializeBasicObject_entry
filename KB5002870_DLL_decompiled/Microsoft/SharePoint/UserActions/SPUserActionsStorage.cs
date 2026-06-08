using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions;

internal class SPUserActionsStorage
{
	private enum UserActionField
	{
		UserId,
		SiteId,
		DocId,
		EntityType,
		EntityId,
		Type,
		Time,
		UserLoginName,
		UserTitle,
		UserEmail,
		UserIsDomainGroup
	}

	private const int MaxLimit = 2000;

	private const int DefaultLimit = 100;

	private static readonly Guid ReusePrincipalInfoKSId = new Guid("EE123C6C-D613-44DE-BDEB-FCC99F7A3754");

	internal SPUserActionEntityType EntityType { get; private set; }

	internal int EntityId { get; private set; }

	internal SPListItem ListItem { get; private set; }

	internal SPComment Comment { get; private set; }

	private SPSite Site { get; set; }

	private SPWeb Web { get; set; }

	private Guid DocId { get; set; }

	internal SPUserActionsStorage(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		ListItem = item;
		EntityId = 0;
		EntityType = SPUserActionEntityType.ListItem;
		Site = item.Web.Site;
		Web = item.Web;
		DocId = item.UniqueId;
	}

	internal SPUserActionsStorage(SPComment comment)
	{
		if (comment == null)
		{
			throw new ArgumentNullException("comment");
		}
		Comment = comment;
		EntityId = int.Parse(comment.Id);
		EntityType = SPUserActionEntityType.Comment;
		Site = comment.CommentedItem.Web.Site;
		Web = comment.CommentedItem.Web;
		DocId = comment.CommentedItem.UniqueId;
	}

	internal SPUserAction AddUserAction(SPUserActionInformation userActionInfo)
	{
		if (userActionInfo == null)
		{
			throw new ArgumentNullException("userActionInfo");
		}
		if (userActionInfo.User == null)
		{
			throw new ArgumentNullException("userActionInfo.User");
		}
		try
		{
			DateTime dateTime = ((userActionInfo.Time != DateTime.MinValue) ? userActionInfo.Time : DateTime.UtcNow);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddDocUserAction(Site.ID, DocId, (short)EntityType, EntityId, (short)userActionInfo.Type, userActionInfo.User.PrincipalId, dateTime);
			if (!Site.ContentDatabase.SupportsActionTimeInAddDocUserAction && sPSqlCommand.Parameters.Contains("@Time"))
			{
				sPSqlCommand.Parameters.RemoveAt("@Time");
			}
			Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			HandleSQLResult(sPSqlCommand.ReturnValue);
			return CreateSPUserAction(userActionInfo, dateTime);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654279u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AddUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", Site.ID, DocId, EntityType, EntityId, ex);
			throw;
		}
	}

	internal SPUserAction UpsertUserAction(SPUserActionInformation userActionInfo)
	{
		if (userActionInfo == null)
		{
			throw new ArgumentNullException("userActionInfo");
		}
		if (userActionInfo.User == null)
		{
			throw new ArgumentNullException("userActionInfo.User");
		}
		if (!Site.ContentDatabase.SupportsUpdateInDocUserAction)
		{
			throw new NotSupportedException("UpsertUserAction");
		}
		try
		{
			DateTime dateTime = ((userActionInfo.Time != DateTime.MinValue) ? userActionInfo.Time : DateTime.UtcNow);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpsertDocUserAction(Site.ID, DocId, (short)EntityType, EntityId, (short)userActionInfo.Type, userActionInfo.User.PrincipalId, dateTime);
			Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			HandleSQLResult(sPSqlCommand.ReturnValue);
			return CreateSPUserAction(userActionInfo, dateTime);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34198750u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UpsertUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", Site.ID, DocId, EntityType, EntityId, ex);
			throw;
		}
	}

	internal SPUserActionQueryResult GetUserActions(SPUserActionQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		DateTime? startDate = null;
		int? lastUserId = null;
		if (!string.IsNullOrWhiteSpace(query.SkipToken))
		{
			SPUserActionToken sPUserActionToken = SPUserActionToken.FromString(query.SkipToken);
			if (sPUserActionToken != null)
			{
				lastUserId = sPUserActionToken.Id;
				startDate = sPUserActionToken.Time;
			}
		}
		int num = Math.Min(query.Limit, 2000);
		if (num <= 0)
		{
			num = 100;
		}
		int value = num + 1;
		try
		{
			SPUserActionQueryResult sPUserActionQueryResult = new SPUserActionQueryResult();
			bool flag = false;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocUserActions(Site.ID, DocId, (short)EntityType, EntityId, (short)query.Type, value, (short)query.SortType, lastUserId, startDate))
			{
				using SqlDataReader sqlDataReader = Site.SqlSession.ExecuteReader(sPSqlCommand);
				int num2 = 0;
				sPUserActionQueryResult.UserActions = new List<SPUserAction>();
				while (sqlDataReader.Read())
				{
					if (num2 >= num)
					{
						flag = true;
						continue;
					}
					object[] array = new object[sqlDataReader.FieldCount];
					sqlDataReader.GetValues(array);
					SPUserAction item = ConvertRowToUserAction(ListItem, Comment, array);
					sPUserActionQueryResult.UserActions.Add(item);
					num2++;
				}
			}
			if (flag)
			{
				SPUserAction action = sPUserActionQueryResult.UserActions.Last();
				SPUserActionToken sPUserActionToken2 = new SPUserActionToken(action);
				sPUserActionQueryResult.SkipToken = sPUserActionToken2.ToString();
			}
			return sPUserActionQueryResult;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654280u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetUserActions: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", Site.ID, DocId, EntityType, EntityId, ex);
			throw;
		}
	}

	internal SPUserAction GetUserAction(SPUserActionType type, int id)
	{
		try
		{
			SPUserAction result = null;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocUserAction(Site.ID, DocId, (short)EntityType, EntityId, (short)type, id))
			{
				using SqlDataReader sqlDataReader = Site.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					object[] array = new object[sqlDataReader.FieldCount];
					sqlDataReader.GetValues(array);
					result = ConvertRowToUserAction(ListItem, Comment, array);
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Type = {4}. Id = {5} Exception: {6}.", Site.ID, DocId, EntityType, EntityId, type, id, ex);
			throw;
		}
	}

	internal void DeleteUserAction(SPUserActionInformation userActionInfo)
	{
		if (userActionInfo == null)
		{
			throw new ArgumentNullException("userActionInfo");
		}
		if (userActionInfo.User == null)
		{
			throw new ArgumentNullException("userActionInfo.User");
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteDocUserAction(Site.ID, DocId, (short)EntityType, EntityId, (short)userActionInfo.Type, userActionInfo.User.PrincipalId);
			Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			HandleSQLResult(sPSqlCommand.ReturnValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DeleteUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", Site.ID, DocId, EntityType, EntityId, ex);
			throw;
		}
	}

	internal IList<SPUserActionInformation> GetUserActionsByIds(IList<SPUserActionInformation> userActionIds)
	{
		if (userActionIds == null || userActionIds.Count == 0)
		{
			throw new ArgumentNullException("userActionIds");
		}
		IList<SPUserActionInformation> list = new List<SPUserActionInformation>();
		try
		{
			SPStoredProceduresContent.tvpDocUserActionIds Ids;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocUserActionsByIds(Site.ID, out Ids);
			foreach (SPUserActionInformation userActionId in userActionIds)
			{
				if (userActionId.User != null)
				{
					Ids.Add(userActionId.DocId, (short)userActionId.EntityType, userActionId.EntityId, (short)userActionId.Type, userActionId.User.PrincipalId);
				}
			}
			using SqlDataReader sqlDataReader = Site.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				list.Add(ConvertRowToUserActionData(array));
			}
			return list;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654283u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetUserActionsByIds: SiteId {0}. DocId {1}. Exception: {3}.", Site.ID, DocId, ex);
			throw;
		}
	}

	private static SPUserAction ConvertRowToUserAction(SPListItem listItem, SPComment comment, object[] row)
	{
		SPUserActionInformation sPUserActionInformation = ConvertRowToUserActionData(row);
		int userId = (int)row[0];
		SPPrincipalInfo principal = CreateSPPrincipalInfo(userId, row, 7);
		if (sPUserActionInformation.EntityType == SPUserActionEntityType.ListItem)
		{
			return new SPUserAction(listItem, sPUserActionInformation.Type, sPUserActionInformation.Time, principal);
		}
		return new SPUserAction(comment, sPUserActionInformation.Type, sPUserActionInformation.Time, principal);
	}

	private static SPUserActionInformation ConvertRowToUserActionData(object[] row)
	{
		SPUserActionEntityType entityType = (SPUserActionEntityType)row[3];
		int entityId = (int)row[4];
		SPUserActionType type = (SPUserActionType)row[5];
		DateTime time = DateTime.SpecifyKind((DateTime)row[6], DateTimeKind.Utc);
		Guid docId = (Guid)row[2];
		SPUserActionInformation sPUserActionInformation = new SPUserActionInformation();
		sPUserActionInformation.EntityType = entityType;
		sPUserActionInformation.EntityId = entityId;
		sPUserActionInformation.Time = time;
		sPUserActionInformation.Type = type;
		sPUserActionInformation.DocId = docId;
		return sPUserActionInformation;
	}

	private static SPPrincipalInfo CreateSPPrincipalInfo(int userId, object[] row, int startIndex)
	{
		string loginName = (string)row[startIndex];
		string displayName = (string)row[startIndex + 1];
		string email = (string)row[startIndex + 2];
		bool flag = (bool)row[startIndex + 3];
		_ = (bool)row[startIndex + 4];
		Convert.ToBoolean(row[startIndex + 5]);
		return new SPPrincipalInfo(MatchType.AccountName, (!flag) ? SPPrincipalType.User : SPPrincipalType.SecurityGroup, loginName, userId, email, string.Empty, string.Empty, displayName, string.Empty, string.Empty);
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
			throw new SPException(SPResource.GetString("SiteLockedOrOverquota"), -2147024684);
		case 2:
			throw new FileNotFoundException();
		case 183:
			throw new SPUserActionException("Duplicate action attempted to be inserted.", SPUserActionErrorCode.DuplicateAction);
		case 1168:
			throw new SPUserActionException("Action was not found.", SPUserActionErrorCode.ActionNotFound);
		default:
			ULS.SendTraceTag(24654284u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unknown error. SQL return value {0}.", returnValue);
			throw new SPUserActionException("Unknown error.", SPUserActionErrorCode.Unknown);
		}
	}

	private SPUserAction CreateSPUserAction(SPUserActionInformation userActionInfo, DateTime currentActionTime)
	{
		SPPrincipalInfo sPPrincipalInfo = null;
		if (SPKillSwitch.IsActivated(ReusePrincipalInfoKSId, "04/19/2018", "ReusePrincipalInfo"))
		{
			IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUserUtility.GetPrincipalInfoByIds(Web, new List<int> { userActionInfo.User.PrincipalId }, includeDeleted: false);
			sPPrincipalInfo = principalInfoByIds[userActionInfo.User.PrincipalId];
		}
		else
		{
			sPPrincipalInfo = userActionInfo.User;
		}
		if (EntityType == SPUserActionEntityType.ListItem)
		{
			return new SPUserAction(ListItem, userActionInfo.Type, currentActionTime, sPPrincipalInfo);
		}
		return new SPUserAction(Comment, userActionInfo.Type, currentActionTime, sPPrincipalInfo);
	}
}
