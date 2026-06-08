using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x02001F29 RID: 7977
	internal class SPUserActionsStorage
	{
		// Token: 0x06013C43 RID: 80963 RVA: 0x007AA3A0 File Offset: 0x007A85A0
		internal SPUserActionsStorage(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.ListItem = item;
			this.EntityId = 0;
			this.EntityType = SPUserActionEntityType.ListItem;
			this.Site = item.Web.Site;
			this.Web = item.Web;
			this.DocId = item.UniqueId;
		}

		// Token: 0x06013C44 RID: 80964 RVA: 0x007AA400 File Offset: 0x007A8600
		internal SPUserActionsStorage(SPComment comment)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			this.Comment = comment;
			this.EntityId = int.Parse(comment.Id);
			this.EntityType = SPUserActionEntityType.Comment;
			this.Site = comment.CommentedItem.Web.Site;
			this.Web = comment.CommentedItem.Web;
			this.DocId = comment.CommentedItem.UniqueId;
		}

		// Token: 0x17005F6E RID: 24430
		// (get) Token: 0x06013C45 RID: 80965 RVA: 0x007AA478 File Offset: 0x007A8678
		// (set) Token: 0x06013C46 RID: 80966 RVA: 0x007AA480 File Offset: 0x007A8680
		internal SPUserActionEntityType EntityType { get; private set; }

		// Token: 0x17005F6F RID: 24431
		// (get) Token: 0x06013C47 RID: 80967 RVA: 0x007AA489 File Offset: 0x007A8689
		// (set) Token: 0x06013C48 RID: 80968 RVA: 0x007AA491 File Offset: 0x007A8691
		internal int EntityId { get; private set; }

		// Token: 0x17005F70 RID: 24432
		// (get) Token: 0x06013C49 RID: 80969 RVA: 0x007AA49A File Offset: 0x007A869A
		// (set) Token: 0x06013C4A RID: 80970 RVA: 0x007AA4A2 File Offset: 0x007A86A2
		internal SPListItem ListItem { get; private set; }

		// Token: 0x17005F71 RID: 24433
		// (get) Token: 0x06013C4B RID: 80971 RVA: 0x007AA4AB File Offset: 0x007A86AB
		// (set) Token: 0x06013C4C RID: 80972 RVA: 0x007AA4B3 File Offset: 0x007A86B3
		internal SPComment Comment { get; private set; }

		// Token: 0x17005F72 RID: 24434
		// (get) Token: 0x06013C4D RID: 80973 RVA: 0x007AA4BC File Offset: 0x007A86BC
		// (set) Token: 0x06013C4E RID: 80974 RVA: 0x007AA4C4 File Offset: 0x007A86C4
		private SPSite Site { get; set; }

		// Token: 0x17005F73 RID: 24435
		// (get) Token: 0x06013C4F RID: 80975 RVA: 0x007AA4CD File Offset: 0x007A86CD
		// (set) Token: 0x06013C50 RID: 80976 RVA: 0x007AA4D5 File Offset: 0x007A86D5
		private SPWeb Web { get; set; }

		// Token: 0x17005F74 RID: 24436
		// (get) Token: 0x06013C51 RID: 80977 RVA: 0x007AA4DE File Offset: 0x007A86DE
		// (set) Token: 0x06013C52 RID: 80978 RVA: 0x007AA4E6 File Offset: 0x007A86E6
		private Guid DocId { get; set; }

		// Token: 0x06013C53 RID: 80979 RVA: 0x007AA4F0 File Offset: 0x007A86F0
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
			SPUserAction spuserAction;
			try
			{
				DateTime dateTime = ((userActionInfo.Time != DateTime.MinValue) ? userActionInfo.Time : DateTime.UtcNow);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_AddDocUserAction(new Guid?(this.Site.ID), new Guid?(this.DocId), new short?((short)this.EntityType), new int?(this.EntityId), new short?((short)userActionInfo.Type), new int?(userActionInfo.User.PrincipalId), new DateTime?(dateTime)))
				{
					if (!this.Site.ContentDatabase.SupportsActionTimeInAddDocUserAction && spsqlCommand.Parameters.Contains("@Time"))
					{
						spsqlCommand.Parameters.RemoveAt("@Time");
					}
					this.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					SPUserActionsStorage.HandleSQLResult(spsqlCommand.ReturnValue);
					spuserAction = this.CreateSPUserAction(userActionInfo, dateTime);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654279U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AddUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", new object[]
				{
					this.Site.ID,
					this.DocId,
					this.EntityType,
					this.EntityId,
					ex
				});
				throw;
			}
			return spuserAction;
		}

		// Token: 0x06013C54 RID: 80980 RVA: 0x007AA688 File Offset: 0x007A8888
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
			if (!this.Site.ContentDatabase.SupportsUpdateInDocUserAction)
			{
				throw new NotSupportedException("UpsertUserAction");
			}
			SPUserAction spuserAction;
			try
			{
				DateTime dateTime = ((userActionInfo.Time != DateTime.MinValue) ? userActionInfo.Time : DateTime.UtcNow);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpsertDocUserAction(new Guid?(this.Site.ID), new Guid?(this.DocId), new short?((short)this.EntityType), new int?(this.EntityId), new short?((short)userActionInfo.Type), new int?(userActionInfo.User.PrincipalId), new DateTime?(dateTime)))
				{
					this.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					SPUserActionsStorage.HandleSQLResult(spsqlCommand.ReturnValue);
					spuserAction = this.CreateSPUserAction(userActionInfo, dateTime);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34198750U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UpsertUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", new object[]
				{
					this.Site.ID,
					this.DocId,
					this.EntityType,
					this.EntityId,
					ex
				});
				throw;
			}
			return spuserAction;
		}

		// Token: 0x06013C55 RID: 80981 RVA: 0x007AA808 File Offset: 0x007A8A08
		internal SPUserActionQueryResult GetUserActions(SPUserActionQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			DateTime? dateTime = null;
			int? num = null;
			if (!string.IsNullOrWhiteSpace(query.SkipToken))
			{
				SPUserActionToken spuserActionToken = SPUserActionToken.FromString(query.SkipToken);
				if (spuserActionToken != null)
				{
					num = new int?(spuserActionToken.Id);
					dateTime = new DateTime?(spuserActionToken.Time);
				}
			}
			int num2 = Math.Min(query.Limit, 2000);
			if (num2 <= 0)
			{
				num2 = 100;
			}
			int num3 = num2 + 1;
			SPUserActionQueryResult spuserActionQueryResult2;
			try
			{
				SPUserActionQueryResult spuserActionQueryResult = new SPUserActionQueryResult();
				bool flag = false;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocUserActions(new Guid?(this.Site.ID), new Guid?(this.DocId), new short?((short)this.EntityType), new int?(this.EntityId), new short?((short)query.Type), new int?(num3), new short?((short)query.SortType), num, dateTime))
				{
					using (SqlDataReader sqlDataReader = this.Site.SqlSession.ExecuteReader(spsqlCommand))
					{
						int num4 = 0;
						spuserActionQueryResult.UserActions = new List<SPUserAction>();
						while (sqlDataReader.Read())
						{
							if (num4 >= num2)
							{
								flag = true;
							}
							else
							{
								object[] array = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array);
								SPUserAction spuserAction = SPUserActionsStorage.ConvertRowToUserAction(this.ListItem, this.Comment, array);
								spuserActionQueryResult.UserActions.Add(spuserAction);
								num4++;
							}
						}
					}
				}
				if (flag)
				{
					SPUserAction spuserAction2 = spuserActionQueryResult.UserActions.Last<SPUserAction>();
					SPUserActionToken spuserActionToken2 = new SPUserActionToken(spuserAction2);
					spuserActionQueryResult.SkipToken = spuserActionToken2.ToString();
				}
				spuserActionQueryResult2 = spuserActionQueryResult;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654280U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetUserActions: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", new object[]
				{
					this.Site.ID,
					this.DocId,
					this.EntityType,
					this.EntityId,
					ex
				});
				throw;
			}
			return spuserActionQueryResult2;
		}

		// Token: 0x06013C56 RID: 80982 RVA: 0x007AAA6C File Offset: 0x007A8C6C
		internal SPUserAction GetUserAction(SPUserActionType type, int id)
		{
			SPUserAction spuserAction2;
			try
			{
				SPUserAction spuserAction = null;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocUserAction(new Guid?(this.Site.ID), new Guid?(this.DocId), new short?((short)this.EntityType), new int?(this.EntityId), new short?((short)type), new int?(id)))
				{
					using (SqlDataReader sqlDataReader = this.Site.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							spuserAction = SPUserActionsStorage.ConvertRowToUserAction(this.ListItem, this.Comment, array);
						}
					}
				}
				spuserAction2 = spuserAction;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Type = {4}. Id = {5} Exception: {6}.", new object[]
				{
					this.Site.ID,
					this.DocId,
					this.EntityType,
					this.EntityId,
					type,
					id,
					ex
				});
				throw;
			}
			return spuserAction2;
		}

		// Token: 0x06013C57 RID: 80983 RVA: 0x007AABCC File Offset: 0x007A8DCC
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
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteDocUserAction(new Guid?(this.Site.ID), new Guid?(this.DocId), new short?((short)this.EntityType), new int?(this.EntityId), new short?((short)userActionInfo.Type), new int?(userActionInfo.User.PrincipalId)))
				{
					this.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					SPUserActionsStorage.HandleSQLResult(spsqlCommand.ReturnValue);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DeleteUserAction: SiteId {0}. DocId {1}. EntityType {2}. EntityId {3}. Exception: {4}. ", new object[]
				{
					this.Site.ID,
					this.DocId,
					this.EntityType,
					this.EntityId,
					ex
				});
				throw;
			}
		}

		// Token: 0x06013C58 RID: 80984 RVA: 0x007AACFC File Offset: 0x007A8EFC
		internal IList<SPUserActionInformation> GetUserActionsByIds(IList<SPUserActionInformation> userActionIds)
		{
			if (userActionIds == null || userActionIds.Count == 0)
			{
				throw new ArgumentNullException("userActionIds");
			}
			IList<SPUserActionInformation> list = new List<SPUserActionInformation>();
			try
			{
				SPStoredProceduresContent.tvpDocUserActionIds tvpDocUserActionIds;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocUserActionsByIds(new Guid?(this.Site.ID), out tvpDocUserActionIds))
				{
					foreach (SPUserActionInformation spuserActionInformation in userActionIds)
					{
						if (spuserActionInformation.User != null)
						{
							tvpDocUserActionIds.Add(spuserActionInformation.DocId, (short)spuserActionInformation.EntityType, spuserActionInformation.EntityId, (short)spuserActionInformation.Type, spuserActionInformation.User.PrincipalId);
						}
					}
					using (SqlDataReader sqlDataReader = this.Site.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							list.Add(SPUserActionsStorage.ConvertRowToUserActionData(array));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654283U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetUserActionsByIds: SiteId {0}. DocId {1}. Exception: {3}.", new object[]
				{
					this.Site.ID,
					this.DocId,
					ex
				});
				throw;
			}
			return list;
		}

		// Token: 0x06013C59 RID: 80985 RVA: 0x007AAE80 File Offset: 0x007A9080
		private static SPUserAction ConvertRowToUserAction(SPListItem listItem, SPComment comment, object[] row)
		{
			SPUserActionInformation spuserActionInformation = SPUserActionsStorage.ConvertRowToUserActionData(row);
			int num = (int)row[0];
			SPPrincipalInfo spprincipalInfo = SPUserActionsStorage.CreateSPPrincipalInfo(num, row, 7);
			if (spuserActionInformation.EntityType == SPUserActionEntityType.ListItem)
			{
				return new SPUserAction(listItem, spuserActionInformation.Type, spuserActionInformation.Time, spprincipalInfo);
			}
			return new SPUserAction(comment, spuserActionInformation.Type, spuserActionInformation.Time, spprincipalInfo);
		}

		// Token: 0x06013C5A RID: 80986 RVA: 0x007AAED8 File Offset: 0x007A90D8
		private static SPUserActionInformation ConvertRowToUserActionData(object[] row)
		{
			SPUserActionEntityType spuserActionEntityType = (SPUserActionEntityType)row[3];
			int num = (int)row[4];
			SPUserActionType spuserActionType = (SPUserActionType)row[5];
			DateTime dateTime = DateTime.SpecifyKind((DateTime)row[6], DateTimeKind.Utc);
			Guid guid = (Guid)row[2];
			return new SPUserActionInformation
			{
				EntityType = spuserActionEntityType,
				EntityId = num,
				Time = dateTime,
				Type = spuserActionType,
				DocId = guid
			};
		}

		// Token: 0x06013C5B RID: 80987 RVA: 0x007AAF50 File Offset: 0x007A9150
		private static SPPrincipalInfo CreateSPPrincipalInfo(int userId, object[] row, int startIndex)
		{
			string text = (string)row[startIndex];
			string text2 = (string)row[startIndex + 1];
			string text3 = (string)row[startIndex + 2];
			bool flag = (bool)row[startIndex + 3];
			bool flag2 = (bool)row[startIndex + 4];
			Convert.ToBoolean(row[startIndex + 5]);
			return new SPPrincipalInfo(MatchType.AccountName, flag ? SPPrincipalType.SecurityGroup : SPPrincipalType.User, text, userId, text3, string.Empty, string.Empty, text2, string.Empty, string.Empty);
		}

		// Token: 0x06013C5C RID: 80988 RVA: 0x007AAFC8 File Offset: 0x007A91C8
		private static void HandleSQLResult(int returnValue)
		{
			if (returnValue == 0)
			{
				return;
			}
			if (returnValue > 183)
			{
				if (returnValue != 212)
				{
					if (returnValue == 1168)
					{
						throw new SPUserActionException("Action was not found.", SPUserActionErrorCode.ActionNotFound);
					}
					if (returnValue != 1816)
					{
						goto IL_006D;
					}
				}
				throw new SPException(SPResource.GetString("SiteLockedOrOverquota", new object[0]), -2147024684);
			}
			if (returnValue == 2)
			{
				throw new FileNotFoundException();
			}
			if (returnValue == 183)
			{
				throw new SPUserActionException("Duplicate action attempted to be inserted.", SPUserActionErrorCode.DuplicateAction);
			}
			IL_006D:
			ULS.SendTraceTag(24654284U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unknown error. SQL return value {0}.", new object[] { returnValue });
			throw new SPUserActionException("Unknown error.", SPUserActionErrorCode.Unknown);
		}

		// Token: 0x06013C5D RID: 80989 RVA: 0x007AB074 File Offset: 0x007A9274
		private SPUserAction CreateSPUserAction(SPUserActionInformation userActionInfo, DateTime currentActionTime)
		{
			SPPrincipalInfo spprincipalInfo;
			if (SPKillSwitch.IsActivated(SPUserActionsStorage.ReusePrincipalInfoKSId, "04/19/2018", "ReusePrincipalInfo"))
			{
				IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUserUtility.GetPrincipalInfoByIds(this.Web, new List<int> { userActionInfo.User.PrincipalId }, false);
				spprincipalInfo = principalInfoByIds[userActionInfo.User.PrincipalId];
			}
			else
			{
				spprincipalInfo = userActionInfo.User;
			}
			if (this.EntityType == SPUserActionEntityType.ListItem)
			{
				return new SPUserAction(this.ListItem, userActionInfo.Type, currentActionTime, spprincipalInfo);
			}
			return new SPUserAction(this.Comment, userActionInfo.Type, currentActionTime, spprincipalInfo);
		}

		// Token: 0x0400CF11 RID: 53009
		private const int MaxLimit = 2000;

		// Token: 0x0400CF12 RID: 53010
		private const int DefaultLimit = 100;

		// Token: 0x0400CF13 RID: 53011
		private static readonly Guid ReusePrincipalInfoKSId = new Guid("EE123C6C-D613-44DE-BDEB-FCC99F7A3754");

		// Token: 0x02001F2A RID: 7978
		private enum UserActionField
		{
			// Token: 0x0400CF1C RID: 53020
			UserId,
			// Token: 0x0400CF1D RID: 53021
			SiteId,
			// Token: 0x0400CF1E RID: 53022
			DocId,
			// Token: 0x0400CF1F RID: 53023
			EntityType,
			// Token: 0x0400CF20 RID: 53024
			EntityId,
			// Token: 0x0400CF21 RID: 53025
			Type,
			// Token: 0x0400CF22 RID: 53026
			Time,
			// Token: 0x0400CF23 RID: 53027
			UserLoginName,
			// Token: 0x0400CF24 RID: 53028
			UserTitle,
			// Token: 0x0400CF25 RID: 53029
			UserEmail,
			// Token: 0x0400CF26 RID: 53030
			UserIsDomainGroup
		}
	}
}
