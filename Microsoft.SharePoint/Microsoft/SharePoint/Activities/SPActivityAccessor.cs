using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Activities.Migration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000235 RID: 565
	internal class SPActivityAccessor : IActivityAccessor
	{
		// Token: 0x06001DDA RID: 7642 RVA: 0x001C90E8 File Offset: 0x001C72E8
		internal SPActivityAccessor(SPFile file)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.m_web = file.Web;
			this.m_site = ((this.m_web != null) ? this.m_web.Site : null);
			this.m_listId = file.DocumentLibraryId;
			this.m_itemId = ((file.Item != null) ? file.Item.ID : 0);
			this.m_uniqueId = file.UniqueId;
			this.m_uiVersion = file.UIVersion;
			this.m_userId = ((this.m_web != null && this.m_web.CurrentUser != null) ? this.m_web.CurrentUser.ID : SPActivityAccessor.DefaultUserId);
			this.m_objectTypeSQL = SPActivityAccessor.SPActivityObjectTypeSQL.File;
			this.m_fullUrl = ActivityUtils.GetServerRelativeUrl(file.Web, file.Url);
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x001C9254 File Offset: 0x001C7454
		internal SPActivityAccessor(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.m_web = item.Web;
			this.m_site = ((this.m_web != null) ? this.m_web.Site : null);
			this.m_listId = item.ParentList.ID;
			this.m_itemId = item.ID;
			this.m_uniqueId = item.UniqueId;
			this.m_uiVersion = ((item.File != null) ? item.File.UIVersion : SPActivityAccessor.DefaultVersion);
			this.m_userId = ((this.m_web != null && this.m_web.CurrentUser != null) ? this.m_web.CurrentUser.ID : SPActivityAccessor.DefaultUserId);
			this.m_objectTypeSQL = SPActivityAccessor.SPActivityObjectTypeSQL.Item;
			this.m_fullUrl = ActivityUtils.GetServerRelativeUrl(item.Web, item.Url);
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x001C93C8 File Offset: 0x001C75C8
		internal SPActivityAccessor(SPFolder folder)
		{
			if (folder == null)
			{
				throw new ArgumentNullException("folder");
			}
			this.m_web = folder.ParentWeb;
			this.m_site = ((this.m_web != null) ? this.m_web.Site : null);
			this.m_listId = folder.ParentListId;
			this.m_itemId = ((folder.Item != null) ? folder.Item.ID : 0);
			this.m_uniqueId = folder.UniqueId;
			this.m_userId = ((this.m_web != null && this.m_web.CurrentUser != null) ? this.m_web.CurrentUser.ID : SPActivityAccessor.DefaultUserId);
			this.m_objectTypeSQL = SPActivityAccessor.SPActivityObjectTypeSQL.Folder;
			this.m_fullUrl = ActivityUtils.GetServerRelativeUrl(folder.ParentWeb, folder.Url);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x001C9528 File Offset: 0x001C7728
		internal SPActivityAccessor(SPWeb web, Guid listId, int itemId, SPActivityQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			this.m_web = web;
			this.m_site = ((this.m_web != null) ? this.m_web.Site : null);
			this.m_listId = listId;
			this.m_itemId = itemId;
			this.Initialize(query);
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x001C9614 File Offset: 0x001C7814
		internal SPActivityAccessor(SPList list, SPActivityQuery activityQuery)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (activityQuery == null)
			{
				throw new ArgumentNullException("activityQuery");
			}
			this.m_web = list.ParentWeb;
			this.m_site = ((this.m_web != null) ? this.m_web.Site : null);
			this.m_listId = list.ID;
			this.Initialize(activityQuery);
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x001C9710 File Offset: 0x001C7910
		internal SPActivityAccessor(SPWeb web, Guid listId, SPActivityQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			this.m_web = web;
			this.m_site = ((this.m_web != null) ? this.m_web.Site : null);
			this.m_listId = listId;
			this.m_userId = query.UserId;
			this.m_objectTypeMaskSQL = query.ObjectTypeMaskSQL;
			this.m_activityTypeMaskSQLExternal = query.ActivityTypeMaskSQLExternal;
			this.m_activityTypeMaskSQLInternal = query.ActivityTypeMaskSQLInternal;
			this.m_bIsAscending = query.IsAscending;
			this.m_activityTimeStart = query.ActivityTimeStart;
			this.m_activityTimeEnd = query.ActivityTimeEnd;
			this.m_activityIdStart = query.ActivityIdStart;
			this.m_activityIdEnd = query.ActivityIdEnd;
			this.m_fetchLimit = query.FetchLimit;
			this.m_pathLike = query.PathLike;
			this.m_bRecursiveAll = query.RecursiveAll;
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x001C987B File Offset: 0x001C7A7B
		// (set) Token: 0x06001DE1 RID: 7649 RVA: 0x001C9883 File Offset: 0x001C7A83
		internal SPActivityToken ScanLimitToken
		{
			get
			{
				return this.m_scanLimitToken;
			}
			private set
			{
				this.m_scanLimitToken = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x001C988C File Offset: 0x001C7A8C
		// (set) Token: 0x06001DE3 RID: 7651 RVA: 0x001C9893 File Offset: 0x001C7A93
		internal static int ScanLimit
		{
			get
			{
				return SPActivityAccessor.m_maxRowsToScan;
			}
			set
			{
				SPActivityAccessor.m_maxRowsToScan = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001DE4 RID: 7652 RVA: 0x001C989B File Offset: 0x001C7A9B
		internal static bool EnableActivities
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPActivityAccessor.EnableActivitiesKillSwitch, "10/3/2016", "SPActivityAccessor.EnableActivitiesKillSwitch");
			}
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x001C98B4 File Offset: 0x001C7AB4
		private void Initialize(SPActivityQuery query)
		{
			this.m_docVersions = query.DocVersions;
			this.m_userId = query.UserId;
			this.m_objectTypeMaskSQL = query.ObjectTypeMaskSQL;
			this.m_activityTypeMaskSQLExternal = query.ActivityTypeMaskSQLExternal;
			this.m_activityTypeMaskSQLInternal = query.ActivityTypeMaskSQLInternal;
			this.m_activityTimeStart = query.ActivityTimeStart;
			this.m_activityTimeEnd = query.ActivityTimeEnd;
			this.m_activityIdStart = query.ActivityIdStart;
			this.m_activityIdEnd = query.ActivityIdEnd;
			this.m_bIsAscending = query.IsAscending;
			this.m_fetchLimit = query.FetchLimit;
			this.m_pathLike = query.PathLike;
			this.m_bRecursiveAll = query.RecursiveAll;
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x001C9960 File Offset: 0x001C7B60
		internal string AddActivity(SPActivityClient clientActivity)
		{
			if (clientActivity == null)
			{
				throw new ArgumentNullException("Invalid argument: clientActivity");
			}
			long invalidActivityId = SPActivityAccessor.InvalidActivityId;
			DateTime utcNow = DateTime.UtcNow;
			this.AddActivity(clientActivity, out utcNow, out invalidActivityId);
			return new SPActivityToken(utcNow, invalidActivityId).ToString();
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x001C99A0 File Offset: 0x001C7BA0
		public ActivityCreationAttributes AddActivityReturnAttributes(ActivityForStore activityForStore)
		{
			if (activityForStore == null)
			{
				throw new ArgumentNullException("Invalid argument: activityForStore");
			}
			long invalidActivityId = SPActivityAccessor.InvalidActivityId;
			DateTime utcNow = DateTime.UtcNow;
			try
			{
				this.AddActivity(activityForStore as SPActivityClient, out utcNow, out invalidActivityId);
			}
			catch (SPDuplicateActivityException)
			{
				ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
				ULS.SendTraceTag(23627672U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Duplicate activity is attempted to be inserted. Skipped insertion.");
				activityCreationAttributes.CreationResult = ActivityCreationResult.Duplicate;
				return activityCreationAttributes;
			}
			return new ActivityCreationAttributes(utcNow, invalidActivityId);
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x001C9A1C File Offset: 0x001C7C1C
		internal void AddActivity(SPActivityClient clientActivity, out DateTime activityTime, out long activityId)
		{
			string text = string.Empty;
			byte[] array = null;
			if (clientActivity == null)
			{
				throw new ArgumentNullException("Invalid argument: clientActivity");
			}
			long num;
			if (clientActivity.IsExternal)
			{
				if (clientActivity.ActivityTypes == null || clientActivity.ActivityTypes.Count == 0)
				{
					num = SPActivityAccessor.ConvertToExternalSQLActivityType(clientActivity.ActivityType);
				}
				else
				{
					num = SPActivityAccessor.ConvertToExternalSQLActivityType(clientActivity.ActivityTypes);
				}
				if (clientActivity.SerializedProperties != null)
				{
					array = Encoding.UTF8.GetBytes(clientActivity.SerializedProperties);
				}
				this.m_objectTypeSQL = SPActivityAccessor.SPActivityObjectTypeSQL.Item;
			}
			else if (clientActivity.ActivityTypes == null || clientActivity.ActivityTypes.Count == 0)
			{
				num = SPActivityAccessor.ConvertToInternalSQLActivityType(clientActivity.ActivityType);
				long num2 = num;
				if (num2 != 256L)
				{
					if (num2 == 512L)
					{
						text = clientActivity.ActivityValue as string;
					}
				}
				else
				{
					text = clientActivity.ActivityValue as string;
				}
			}
			else
			{
				num = SPActivityAccessor.ConvertToInternalSQLActivityType(clientActivity.ActivityTypes);
				if ((num & 256L) == 256L)
				{
					text = clientActivity.ActivityValue as string;
				}
				else if ((num & 512L) == 512L)
				{
					text = clientActivity.ActivityValue as string;
				}
			}
			this.AddActivityInternal(clientActivity, num, this.m_objectTypeSQL, array, text, out activityTime, out activityId);
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x001C9B4C File Offset: 0x001C7D4C
		internal List<SPActivityCount> GetActivityCounts()
		{
			List<SPActivityCount> list = new List<SPActivityCount>();
			SqlSession sqlSession = this.m_site.ContentDatabase.SqlSession;
			if (!this.m_site.ContentDatabase.SupportsQueryActivities)
			{
				throw new NotSupportedException();
			}
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetActivitiesLite(new Guid?(this.m_site.ID), new Guid?(this.m_listId), new long?((long)this.m_activityTypeMaskSQLInternal), new long?((long)this.m_activityTypeMaskSQLExternal), new int?((int)this.m_objectTypeMaskSQL), (this.m_activityTimeStart != SPActivityAccessor.InvalidActivityTime) ? new DateTime?(this.m_activityTimeStart) : null, (this.m_activityTimeEnd != SPActivityAccessor.InvalidActivityTime) ? new DateTime?(this.m_activityTimeEnd) : null, new bool?(this.m_bIsAscending), (this.m_activityIdStart != SPActivityAccessor.InvalidActivityId) ? new long?(this.m_activityIdStart) : null, (this.m_activityIdEnd != SPActivityAccessor.InvalidActivityId) ? new long?(this.m_activityIdEnd) : null, new int?(SPActivityAccessor.m_maxRowsToScan)))
				{
					SqlParameterCollection parameters = spsqlCommand.Parameters;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, true))
					{
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							long num = (long)array[(int)((UIntPtr)0)];
							long num2 = (long)array[(int)((UIntPtr)1)];
							DateTime dateTime = DateTime.SpecifyKind((DateTime)array[(int)((UIntPtr)2)], DateTimeKind.Utc);
							if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
							{
								if (array.Length > 3)
								{
									long num3 = (long)array[(int)((UIntPtr)3)];
									list.Add(new SPActivityCount(num, num2, dateTime, num3, 1));
								}
								else
								{
									list.Add(new SPActivityCount(num, num2, dateTime, 1));
								}
							}
							else
							{
								list.Add(new SPActivityCount(num, num2, dateTime, 1));
							}
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						ULS.SendTraceTag(26011042U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivityCounts: Could not retrieve activitiescounts for [SiteId '{0}', ListId '{1}', ActivityTimeInit '{2}', ActivityTimeEnd '{3}', ItemId '{4}', UserId '{5}', IntTypeMask '{6}', ExtTypeMask '{7}', ObjectTypeMask '{8}'] ErrorCode: '{9}'.", new object[]
						{
							this.m_site.ID,
							this.m_listId,
							this.m_activityTimeStart,
							this.m_activityTimeEnd,
							this.m_itemId,
							this.m_userId,
							this.m_activityTypeMaskSQLInternal,
							this.m_activityTypeMaskSQLExternal,
							this.m_objectTypeMaskSQL,
							spsqlCommand.ReturnValue
						});
						throw new SPException("Unexpected return code while retrieving activities.");
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(26011043U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivityCounts: Unexpected SQL error while retrieving activities for [SiteId '{0}', ListId '{1}', ActivityTimeInit {2}, ActivityTimeEnd {3}, ItemId '{4}', UserId '{5}', IntTypeMask '{6}', ExtTypeMask '{7}', ObjectTypeMask '{8}'] Exception: '{9}'.", new object[]
				{
					this.m_site.ID,
					this.m_listId,
					this.m_activityTimeStart,
					this.m_activityTimeEnd,
					this.m_itemId,
					this.m_userId,
					this.m_activityTypeMaskSQLInternal,
					this.m_activityTypeMaskSQLExternal,
					this.m_objectTypeMaskSQL,
					ex.ToString()
				});
				throw new SPException(string.Format("Unexpected SQL error while retrieving activities. {0}", ex));
			}
			return list;
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x001C9F54 File Offset: 0x001C8154
		internal List<SPActivity> GetFileExtendedActivities()
		{
			if (!this.m_site.ContentDatabase.SupportFileExtendedActivities)
			{
				throw new NotSupportedException();
			}
			SqlSession sqlSession = this.m_site.ContentDatabase.SqlSession;
			List<SPActivity> list = new List<SPActivity>();
			try
			{
				SPStoredProceduresContent.tvpArrayOfDocVersions tvpArrayOfDocVersions;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetFileExtendedActivities(new Guid?(this.m_site.ID), new int?(this.m_userId), out tvpArrayOfDocVersions, new short?(2), new int?(100)))
				{
					SqlParameterCollection parameters = spsqlCommand.Parameters;
					this.PopulateDocVersionsForSQL(this.m_docVersions, ref tvpArrayOfDocVersions);
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, true))
					{
						Dictionary<string, SPActivity> dictionary = new Dictionary<string, SPActivity>();
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								object[] array = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array);
								bool flag = SPActivityAccessor.IsFolderFilesDeletionActivity(array);
								if (!flag || (flag && !this.TrimForFolderFilesDeletion(array)))
								{
									this.ProcessUrlForMoveActivities(array);
									SPActivity spactivity = new SPActivity(array);
									spactivity.SupportsUserInfoFields = this.m_site.ContentDatabase.SupportsActivitiesUserInfoFields;
									spactivity.SupportsNavigationId = this.m_site.ContentDatabase.SupportsNavigationIDInActivities;
									spactivity.SupportsUrl0 = this.m_site.ContentDatabase.SupportsAddUrlColumnToActivities;
									dictionary.Add(spactivity.Token.ToString(), spactivity);
								}
							}
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								object[] array2 = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array2);
								SPActivityUser userFromRow = this.GetUserFromRow(array2);
								string text = new SPActivityToken(userFromRow.ActivityTime, userFromRow.ActivityId).ToString();
								if (dictionary[text] != null)
								{
									dictionary[text].Audience.Add(userFromRow);
								}
								else
								{
									ULS.SendTraceTag(36452383U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetFileExtendedActivities: Unexpected empty activity: {0}", new object[] { text });
								}
							}
							list.AddRange(dictionary.Values);
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						ULS.SendTraceTag(33855325U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetFileExtendedActivities: Could not retrieve activities for [SiteId '{0}', Listid '{1}', UserId '{2}'] ErrorCode: '{3}'.", new object[]
						{
							this.m_site.ID,
							this.m_listId,
							this.m_userId,
							spsqlCommand.ReturnValue
						});
						throw new SPException(string.Format("Unexpected return code while retrieving file extended activities {0}.", spsqlCommand.ReturnValue));
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(33855326U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetFileExtendedActivities: Unexpected SQL error while retrieving activities for [SiteId '{0}', Listid '{1}', UserId '{2}'] Exception: '{3}'.", new object[]
				{
					this.m_site.ID,
					this.m_listId,
					this.m_userId,
					ex.ToString()
				});
				throw new SPException("Unexpected SQL error while retrieving file extended activities.", ex);
			}
			return list;
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x001CA2B4 File Offset: 0x001C84B4
		internal List<SPActivity> GetActivities()
		{
			int num = 0;
			object[] array = null;
			bool flag = false;
			List<SPActivity> list = new List<SPActivity>();
			while (num < this.m_fetchLimit && !flag)
			{
				if (array != null)
				{
					SPActivityToken token = new SPActivity(array).Token;
					this.m_activityTimeStart = token.ActivityTimeStart;
					this.m_activityIdStart = (long)token.ActivityIdStart;
					array = null;
				}
				num = this.GetActivitiesInternal(ref list, ref array, ref flag, (long)(this.m_fetchLimit - num));
			}
			return list;
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x001CA324 File Offset: 0x001C8524
		internal static List<SPActivityType> GetActivityTypes(SPActivityAccessor.SPActivityTypeSQLExternal extActivityTypeSQL)
		{
			List<SPActivityType> list = new List<SPActivityType>();
			foreach (object obj in Enum.GetValues(typeof(SPActivityAccessor.SPActivityTypeSQLExternal)))
			{
				SPActivityAccessor.SPActivityTypeSQLExternal spactivityTypeSQLExternal = (SPActivityAccessor.SPActivityTypeSQLExternal)obj;
				if ((extActivityTypeSQL & spactivityTypeSQLExternal) == spactivityTypeSQLExternal)
				{
					SPActivityAccessor.SPActivityTypeSQLExternal spactivityTypeSQLExternal2 = spactivityTypeSQLExternal;
					if (spactivityTypeSQLExternal2 <= SPActivityAccessor.SPActivityTypeSQLExternal.AddAtMention && spactivityTypeSQLExternal2 >= SPActivityAccessor.SPActivityTypeSQLExternal.AddComment)
					{
						switch ((int)(spactivityTypeSQLExternal2 - SPActivityAccessor.SPActivityTypeSQLExternal.AddComment))
						{
						case 0:
							list.Add(SPActivityType.AddComment);
							break;
						case 1:
							list.Add(SPActivityType.AddAtMention);
							break;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x001CA3D8 File Offset: 0x001C85D8
		internal static List<SPActivityType> GetActivityTypes(SPActivityAccessor.SPActivityTypeSQLInternal intActivityTypeSQL)
		{
			List<SPActivityType> list = new List<SPActivityType>();
			foreach (object obj in Enum.GetValues(typeof(SPActivityAccessor.SPActivityTypeSQLInternal)))
			{
				SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal = (SPActivityAccessor.SPActivityTypeSQLInternal)obj;
				if ((intActivityTypeSQL & spactivityTypeSQLInternal) == spactivityTypeSQLInternal)
				{
					SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal2 = spactivityTypeSQLInternal;
					if (spactivityTypeSQLInternal2 <= SPActivityAccessor.SPActivityTypeSQLInternal.AddHashtag)
					{
						if (spactivityTypeSQLInternal2 <= SPActivityAccessor.SPActivityTypeSQLInternal.Restore)
						{
							if (spactivityTypeSQLInternal2 <= SPActivityAccessor.SPActivityTypeSQLInternal.Rename)
							{
								if (spactivityTypeSQLInternal2 < SPActivityAccessor.SPActivityTypeSQLInternal.None)
								{
									continue;
								}
								switch ((int)spactivityTypeSQLInternal2)
								{
								case 0:
								case 3:
								case 5:
								case 6:
								case 7:
									continue;
								case 1:
									list.Add(SPActivityType.Add);
									continue;
								case 2:
									list.Add(SPActivityType.Edit);
									continue;
								case 4:
									list.Add(SPActivityType.DeleteChildItem);
									continue;
								case 8:
									list.Add(SPActivityType.Rename);
									continue;
								}
							}
							if (spactivityTypeSQLInternal2 != SPActivityAccessor.SPActivityTypeSQLInternal.ChangeVersion)
							{
								if (spactivityTypeSQLInternal2 == SPActivityAccessor.SPActivityTypeSQLInternal.Restore)
								{
									list.Add(SPActivityType.Restore);
								}
							}
							else
							{
								list.Add(SPActivityType.ChangeVersion);
							}
						}
						else if (spactivityTypeSQLInternal2 != SPActivityAccessor.SPActivityTypeSQLInternal.MoveAwayChild)
						{
							if (spactivityTypeSQLInternal2 != SPActivityAccessor.SPActivityTypeSQLInternal.MoveInto)
							{
								if (spactivityTypeSQLInternal2 == SPActivityAccessor.SPActivityTypeSQLInternal.AddHashtag)
								{
									list.Add(SPActivityType.AddHashtag);
								}
							}
							else
							{
								list.Add(SPActivityType.MoveInto);
							}
						}
						else
						{
							list.Add(SPActivityType.MoveAwayChild);
						}
					}
					else if (spactivityTypeSQLInternal2 <= SPActivityAccessor.SPActivityTypeSQLInternal.AddCommentOnItem)
					{
						if (spactivityTypeSQLInternal2 != SPActivityAccessor.SPActivityTypeSQLInternal.DeleteHashtag)
						{
							if (spactivityTypeSQLInternal2 != SPActivityAccessor.SPActivityTypeSQLInternal.Share)
							{
								if (spactivityTypeSQLInternal2 == SPActivityAccessor.SPActivityTypeSQLInternal.AddCommentOnItem)
								{
									list.Add(SPActivityType.AddCommentOnItem);
								}
							}
							else
							{
								list.Add(SPActivityType.Share);
							}
						}
						else
						{
							list.Add(SPActivityType.DeleteHashtag);
						}
					}
					else if (spactivityTypeSQLInternal2 != SPActivityAccessor.SPActivityTypeSQLInternal.Checkin)
					{
						if (spactivityTypeSQLInternal2 != SPActivityAccessor.SPActivityTypeSQLInternal.Checkout)
						{
							if (spactivityTypeSQLInternal2 == SPActivityAccessor.SPActivityTypeSQLInternal.DiscardCheckout)
							{
								list.Add(SPActivityType.DiscardCheckout);
							}
						}
						else
						{
							list.Add(SPActivityType.Checkout);
						}
					}
					else
					{
						list.Add(SPActivityType.Checkin);
					}
				}
			}
			return list;
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x001CA5C8 File Offset: 0x001C87C8
		internal static long ConvertToInternalSQLActivityType(SPActivityType activityType)
		{
			switch (activityType)
			{
			case SPActivityType.Add:
				return 1L;
			case SPActivityType.Edit:
				return 2L;
			case SPActivityType.DeleteChildItem:
				return 4L;
			case SPActivityType.Rename:
				return 8L;
			case SPActivityType.ChangeVersion:
				return 16L;
			case SPActivityType.Restore:
				return 32L;
			case SPActivityType.MoveAwayChild:
				return 64L;
			case SPActivityType.MoveInto:
				return 128L;
			case SPActivityType.AddHashtag:
				return 256L;
			case SPActivityType.DeleteHashtag:
				return 512L;
			case SPActivityType.Share:
				return 1024L;
			case SPActivityType.AddCommentOnItem:
				return 2048L;
			case SPActivityType.Checkin:
				return 4096L;
			case SPActivityType.Checkout:
				return 8192L;
			case SPActivityType.DiscardCheckout:
				return 16384L;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x001CA680 File Offset: 0x001C8880
		internal static long ConvertToInternalSQLActivityType(List<SPActivityType> activityTypes)
		{
			long num = 0L;
			using (List<SPActivityType>.Enumerator enumerator = activityTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case SPActivityType.Add:
						num |= 1L;
						break;
					case SPActivityType.Edit:
						num |= 2L;
						break;
					case SPActivityType.DeleteChildItem:
						num |= 4L;
						break;
					case SPActivityType.Rename:
						num |= 8L;
						break;
					case SPActivityType.ChangeVersion:
						num |= 16L;
						break;
					case SPActivityType.AddHashtag:
						num |= 256L;
						break;
					case SPActivityType.DeleteHashtag:
						num |= 512L;
						break;
					case SPActivityType.Share:
						num |= 1024L;
						break;
					case SPActivityType.AddCommentOnItem:
						num |= 2048L;
						break;
					case SPActivityType.Checkin:
						num |= 4096L;
						break;
					case SPActivityType.Checkout:
						num |= 8192L;
						break;
					case SPActivityType.DiscardCheckout:
						num |= 16384L;
						break;
					}
				}
			}
			if (num == 0L)
			{
				throw new NotSupportedException();
			}
			return num;
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x001CA7A0 File Offset: 0x001C89A0
		internal static long ConvertToExternalSQLActivityType(SPActivityType activityType)
		{
			switch (activityType)
			{
			case SPActivityType.AddComment:
				return -9223372036854775807L;
			case SPActivityType.AddAtMention:
				return -9223372036854775806L;
			default:
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x001CA7DC File Offset: 0x001C89DC
		internal static long ConvertToExternalSQLActivityType(List<SPActivityType> activityTypes)
		{
			long num = 0L;
			using (List<SPActivityType>.Enumerator enumerator = activityTypes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case SPActivityType.AddComment:
						num |= -9223372036854775807L;
						break;
					case SPActivityType.AddAtMention:
						num |= -9223372036854775806L;
						break;
					}
				}
			}
			if (num == 0L)
			{
				throw new NotSupportedException();
			}
			return num;
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x001CA864 File Offset: 0x001C8A64
		private void AddActivityInternal(SPActivityClient clientActivity, long activityTypeSQL, SPActivityAccessor.SPActivityObjectTypeSQL activityObjectTypeSQL, byte[] activityPropBytes, string contentText, out DateTime activityTime, out long activityId)
		{
			activityId = -1L;
			activityTime = DateTime.UtcNow;
			int num = 0;
			if (!this.m_site.ContentDatabase.SupportsActivities)
			{
				throw new NotSupportedException();
			}
			try
			{
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				SPSqlCommand spsqlCommand;
				if (this.m_site.ContentDatabase.SupportsActivitiesPeople)
				{
					Guid? guid = new Guid?(this.m_site.ID);
					Guid? guid2 = ((this.m_web != null) ? new Guid?(this.m_web.ID) : null);
					Guid? guid3 = ((this.m_listId != Guid.Empty) ? new Guid?(this.m_listId) : null);
					int? num2 = ((this.m_itemId > 0) ? new int?(this.m_itemId) : null);
					Guid? guid4 = ((this.m_uniqueId != Guid.Empty) ? new Guid?(this.m_uniqueId) : null);
					long? num3 = new long?(activityTypeSQL);
					int? num4 = new int?((int)activityObjectTypeSQL);
					string fullUrl = this.m_fullUrl;
					int? num5 = ((this.m_userId != 0) ? new int?(this.m_userId) : null);
					int? num6 = ((this.m_uiVersion != SPActivityAccessor.DefaultVersion) ? new int?(this.m_uiVersion) : null);
					DateTime? externalTime = clientActivity.ExternalTime;
					byte[] array = null;
					int? num7 = ((clientActivity.Int0 != SPActivityAccessor.DefaultSubType) ? new int?(clientActivity.Int0) : null);
					string text = clientActivity.Text0;
					byte[] array2 = null;
					Guid? deliveryId = clientActivity.DeliveryId;
					string contentId = clientActivity.ContentId;
					bool? flag = new bool?(clientActivity.StoreFlag);
					DateTime? dateTime = null;
					long? num8 = null;
					int? num9 = null;
					string people = clientActivity.People;
					string navigationId = clientActivity.NavigationId;
					string text2 = null;
					SPStoredProceduresContent.tvpArrayOfActivitiesPeople tvpArrayOfActivitiesPeople;
					spsqlCommand = SPStoredProceduresContent.proc_LogActivityEx(guid, guid2, guid3, num2, guid4, num3, num4, fullUrl, num5, num6, out sqlParameter2, externalTime, array, activityPropBytes, num7, text, contentText, array2, deliveryId, contentId, flag, dateTime, num8, num9, people, new bool?(SPActivityAccessor.EnableActivities), navigationId, out sqlParameter, text2, out tvpArrayOfActivitiesPeople, clientActivity.CommentId, null, null);
					this.PopulateActivitiesPeopleUserIds(clientActivity.Audience, ref tvpArrayOfActivitiesPeople);
				}
				else
				{
					SqlParameter sqlParameter3 = null;
					SqlParameter sqlParameter4 = null;
					Guid? guid5 = new Guid?(this.m_site.ID);
					Guid? guid6 = ((this.m_web != null) ? new Guid?(this.m_web.ID) : null);
					Guid? guid7 = ((this.m_listId != Guid.Empty) ? new Guid?(this.m_listId) : null);
					int? num10 = ((this.m_itemId > 0) ? new int?(this.m_itemId) : null);
					Guid? guid8 = ((this.m_uniqueId != Guid.Empty) ? new Guid?(this.m_uniqueId) : null);
					long? num11 = new long?(activityTypeSQL);
					int? num12 = new int?((int)activityObjectTypeSQL);
					string fullUrl2 = this.m_fullUrl;
					int? num13 = ((this.m_userId != 0) ? new int?(this.m_userId) : null);
					int? num14 = ((this.m_uiVersion != SPActivityAccessor.DefaultVersion) ? new int?(this.m_uiVersion) : null);
					DateTime? externalTime2 = clientActivity.ExternalTime;
					byte[] array3 = null;
					int? num15 = ((clientActivity.Int0 != SPActivityAccessor.DefaultSubType) ? new int?(clientActivity.Int0) : null);
					string text3 = null;
					byte[] array4 = null;
					Guid? deliveryId2 = clientActivity.DeliveryId;
					string contentId2 = clientActivity.ContentId;
					bool? flag2 = new bool?(clientActivity.StoreFlag);
					DateTime? dateTime2 = null;
					long? num16 = null;
					int? num17 = null;
					string people2 = clientActivity.People;
					string navigationId2 = clientActivity.NavigationId;
					string text4 = null;
					spsqlCommand = SPStoredProceduresContent.proc_LogActivity(guid5, guid6, guid7, num10, guid8, num11, num12, fullUrl2, num13, num14, out sqlParameter2, externalTime2, array3, activityPropBytes, num15, text3, contentText, array4, deliveryId2, contentId2, flag2, dateTime2, num16, num17, people2, new bool?(SPActivityAccessor.EnableActivities), navigationId2, out sqlParameter, text4, out sqlParameter3, out sqlParameter4, clientActivity.CommentId, null, null);
				}
				using (spsqlCommand)
				{
					if (!this.m_site.ContentDatabase.SupportsOutputNewActivity)
					{
						spsqlCommand.Parameters["@Time"].Value = DBNull.Value;
						spsqlCommand.Parameters["@Time"].Direction = ParameterDirection.Input;
						if (spsqlCommand.Parameters.Contains("@NewActivityId"))
						{
							spsqlCommand.Parameters.RemoveAt("@NewActivityId");
						}
					}
					if (!this.m_site.ContentDatabase.SupportsNavigationIDInActivities && spsqlCommand.Parameters.Contains("@NavigationId"))
					{
						spsqlCommand.Parameters.RemoveAt("@NavigationId");
					}
					if (!this.m_site.ContentDatabase.SupportsAddUrlColumnToActivities && spsqlCommand.Parameters.Contains("@Url0"))
					{
						spsqlCommand.Parameters.RemoveAt("@Url0");
					}
					if (!this.m_site.ContentDatabase.SupportsActivitiesPeople && !this.m_site.ContentDatabase.SupportsOutputActivitiesProperties)
					{
						if (spsqlCommand.Parameters.Contains("@EditCoalescedTime"))
						{
							spsqlCommand.Parameters.RemoveAt("@EditCoalescedTime");
						}
						if (spsqlCommand.Parameters.Contains("@bIsEditCoalesced"))
						{
							spsqlCommand.Parameters.RemoveAt("@bIsEditCoalesced");
						}
					}
					if (!this.m_site.ContentDatabase.SupportsComments && spsqlCommand.Parameters.Contains("@CommentId"))
					{
						spsqlCommand.Parameters.RemoveAt("@CommentId");
					}
					if (!this.m_site.ContentDatabase.SupportsAttributionForMultiAuthEditActivity)
					{
						if (spsqlCommand.Parameters.Contains("@CoalesceRollingWindowInterval"))
						{
							spsqlCommand.Parameters.RemoveAt("@CoalesceRollingWindowInterval");
						}
						if (spsqlCommand.Parameters.Contains("@CoalesceFixedWindowInterval"))
						{
							spsqlCommand.Parameters.RemoveAt("@CoalesceFixedWindowInterval");
						}
					}
					SqlSession sqlSession = this.m_site.ContentDatabase.SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					num = spsqlCommand.ReturnValue;
					if (num != 0)
					{
						int num18 = num;
						if (num18 == 183)
						{
							ULS.SendTraceTag(22098202U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddActivityInternal: Duplicate activity is attempted to be inserted. Skipped insertion.");
							throw new SPDuplicateActivityException();
						}
						ULS.SendTraceTag(22098203U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "AddActivityInternal: Could not insert activity for [DocId='{0}', UserId='{1}', Site='{2}']: [returnValue={3}].", new object[]
						{
							this.m_uniqueId,
							this.m_userId,
							this.m_site.ID,
							num
						});
						throw new SPException("Unexpected error while inserting activity.");
					}
					else
					{
						if (sqlParameter.Value == DBNull.Value)
						{
							throw new NotSupportedException("Invalid value on insert: activityId");
						}
						activityId = (long)sqlParameter.Value;
						activityTime = DateTime.SpecifyKind((DateTime)sqlParameter2.Value, DateTimeKind.Utc);
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(20300747U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "AddActivityInternal: Could not insert activity for [DocId='{0}', UserId='{1}', Site='{2}']: [returnValue={3}]. Exception: '{4}'.", new object[]
				{
					this.m_uniqueId,
					this.m_userId,
					this.m_site.ID,
					num,
					ex.ToString()
				});
				throw new SPException("Encountered Unexpected SqlException while inserting activity.");
			}
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x001CAFAC File Offset: 0x001C91AC
		private int GetActivitiesInternal(ref List<SPActivity> currentActivities, ref object[] currentRow, ref bool doneWithActivitiesScan, long maxCount = 0L)
		{
			SqlSession sqlSession = this.m_site.ContentDatabase.SqlSession;
			if (!this.m_site.ContentDatabase.SupportsActivities)
			{
				throw new NotSupportedException();
			}
			try
			{
				SPSqlCommand spsqlCommand = null;
				SPStoredProceduresContent.tvpArrayOfDocVersions tvpArrayOfDocVersions;
				if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport) || !this.m_site.ContentDatabase.SupportsQueryActivities)
				{
					spsqlCommand = SPStoredProceduresContent.proc_GetActivities(new Guid?(this.m_site.ID), (this.m_web != null) ? new Guid?(this.m_web.ID) : null, (this.m_listId != Guid.Empty) ? new Guid?(this.m_listId) : null, (this.m_itemId > 0) ? new int?(this.m_itemId) : null, out tvpArrayOfDocVersions, (this.m_userId != 0) ? new int?(this.m_userId) : null, (this.m_activityTimeStart != SPActivityAccessor.InvalidActivityTime) ? new DateTime?(this.m_activityTimeStart) : null, (this.m_activityIdStart != SPActivityAccessor.InvalidActivityId) ? new long?(this.m_activityIdStart) : null, new long?((long)this.m_activityTypeMaskSQLInternal), new long?((long)this.m_activityTypeMaskSQLExternal), new int?((int)this.m_objectTypeMaskSQL), new int?(this.m_fetchLimit), new bool?(this.m_bRecursiveAll), this.m_pathLike, new bool?(SPActivityAccessor.EnableActivities));
				}
				else
				{
					Guid? guid = new Guid?(this.m_site.ID);
					Guid? guid2 = ((this.m_web != null) ? new Guid?(this.m_web.ID) : null);
					Guid? guid3 = ((this.m_listId != Guid.Empty) ? new Guid?(this.m_listId) : null);
					int? num = ((this.m_itemId > 0) ? new int?(this.m_itemId) : null);
					int? num2 = ((this.m_userId != 0) ? new int?(this.m_userId) : null);
					DateTime? dateTime = ((this.m_activityTimeStart != SPActivityAccessor.InvalidActivityTime) ? new DateTime?(this.m_activityTimeStart) : null);
					DateTime? dateTime2 = ((this.m_activityTimeEnd != SPActivityAccessor.InvalidActivityTime) ? new DateTime?(this.m_activityTimeEnd) : null);
					bool? flag = new bool?(this.m_bIsAscending);
					long? num3 = ((this.m_activityIdStart != SPActivityAccessor.InvalidActivityId) ? new long?(this.m_activityIdStart) : null);
					long? num4 = ((this.m_activityIdEnd != SPActivityAccessor.InvalidActivityId) ? new long?(this.m_activityIdEnd) : null);
					long? num5 = new long?((long)this.m_activityTypeMaskSQLInternal);
					long? num6 = new long?((long)this.m_activityTypeMaskSQLExternal);
					int? num7 = new int?((int)this.m_objectTypeMaskSQL);
					int? num8 = new int?(this.m_fetchLimit);
					int? num9 = new int?(SPActivityAccessor.m_maxRowsToScan);
					spsqlCommand = SPStoredProceduresContent.proc_GetActivitiesV2(guid, guid2, guid3, num, out tvpArrayOfDocVersions, num2, dateTime, dateTime2, flag, num3, num4, num5, num6, num7, num8, new bool?(this.m_bRecursiveAll), this.m_pathLike, num9);
				}
				using (spsqlCommand)
				{
					SqlParameterCollection parameters = spsqlCommand.Parameters;
					this.PopulateDocVersionsForSQL(this.m_docVersions, ref tvpArrayOfDocVersions);
					if (!this.m_site.ContentDatabase.SupportsScanLimitActivities && spsqlCommand.Parameters.Contains("@ScanLimit"))
					{
						spsqlCommand.Parameters.RemoveAt("@ScanLimit");
					}
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, true))
					{
						if (currentActivities == null)
						{
							currentActivities = new List<SPActivity>();
						}
						int num10 = 0;
						bool flag2 = true;
						Dictionary<string, SPActivity> dictionary = new Dictionary<string, SPActivity>();
						if (sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								object[] array = new object[sqlDataReader.FieldCount];
								currentRow = array;
								sqlDataReader.GetValues(array);
								bool flag3 = SPActivityAccessor.IsFolderFilesDeletionActivity(array);
								if (!flag3 || (flag3 && !this.TrimForFolderFilesDeletion(array)))
								{
									this.ProcessUrlForMoveActivities(array);
									SPActivity spactivity = new SPActivity(array);
									spactivity.SupportsUserInfoFields = this.m_site.ContentDatabase.SupportsActivitiesUserInfoFields;
									spactivity.SupportsNavigationId = this.m_site.ContentDatabase.SupportsNavigationIDInActivities;
									spactivity.SupportsUrl0 = this.m_site.ContentDatabase.SupportsAddUrlColumnToActivities;
									spactivity.SupportsScanLimit = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport) && this.m_site.ContentDatabase.SupportsScanLimitActivities;
									if (spactivity.ScanLimitReached)
									{
										this.ScanLimitToken = spactivity.Token;
										if (!spactivity.WhereClause)
										{
											continue;
										}
									}
									if (this.m_site.ContentDatabase.SupportsActivitiesPeople)
									{
										dictionary.Add(spactivity.Token.ToString(), spactivity);
									}
									else
									{
										currentActivities.Add(spactivity);
									}
									num10++;
									if (maxCount > 0L && (long)num10 >= maxCount)
									{
										flag2 = false;
										break;
									}
								}
							}
						}
						if (this.m_site.ContentDatabase.SupportsActivitiesPeople && sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								object[] array2 = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array2);
								SPActivityUser userFromRow = this.GetUserFromRow(array2);
								string text = new SPActivityToken(userFromRow.ActivityTime, userFromRow.ActivityId).ToString();
								dictionary[text].Audience.Add(userFromRow);
							}
							currentActivities.AddRange(dictionary.Values);
						}
						if (flag2)
						{
							doneWithActivitiesScan = true;
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						if (returnValue != 1168)
						{
							ULS.SendTraceTag(20300749U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivitiesInternal: Could not retrieve activities for [SiteId '{0}', Listid '{1}', ItemId '{2}', UserId '{3}', IntTypeMask '{4}', ExtTypeMask '{5}', ObjectTypeMask '{6}'] ErrorCode: '{7}'.", new object[]
							{
								this.m_site.ID,
								this.m_listId,
								this.m_itemId,
								this.m_userId,
								this.m_activityTypeMaskSQLInternal,
								this.m_activityTypeMaskSQLExternal,
								this.m_objectTypeMaskSQL,
								spsqlCommand.ReturnValue
							});
							throw new SPException("Unexpected return code while retrieving activities.");
						}
						if (this.m_activityIdStart != SPActivityAccessor.InvalidActivityId)
						{
							ULS.SendTraceTag(23078428U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetActivitiesInternal: Could not obtain start token for activities retrieval for [SiteId '{0}', ListId '{1}', ItemId '{2}', UserId '{3}', StartTime '{4}', StartId '{5}'].", new object[]
							{
								this.m_site.ID,
								this.m_listId,
								this.m_itemId,
								this.m_userId,
								this.m_activityTimeStart,
								this.m_activityIdStart
							});
							throw new SPException("Could not obtain start token while retrieving activities.");
						}
						ULS.SendTraceTag(24135578U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "GetActivitiesInternal: No entries in the table for [SiteId '{0}', ListId '{1}', ItemId '{2}'].", new object[]
						{
							this.m_site.ID,
							this.m_listId,
							this.m_itemId
						});
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(23078429U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivitiesInternal: Unexpected SQL error while retrieving activities for [SiteId '{0}', Listid '{1}', ItemId '{2}', UserId '{3}', IntTypeMask '{4}', ExtTypeMask '{5}', ObjectTypeMask '{6}'] Exception: '{7}'.", new object[]
				{
					this.m_site.ID,
					this.m_listId,
					this.m_itemId,
					this.m_userId,
					this.m_activityTypeMaskSQLInternal,
					this.m_activityTypeMaskSQLExternal,
					this.m_objectTypeMaskSQL,
					ex.ToString()
				});
				throw new SPException(string.Format("Unexpected SQL error while retrieving activities. {0}", ex));
			}
			if (currentActivities != null)
			{
				return currentActivities.Count;
			}
			throw new ArgumentException("Invalid argument: activities");
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x001CB7FC File Offset: 0x001C99FC
		private SPActivityUser GetUserFromRow(object[] row)
		{
			SPActivityUser spactivityUser = new SPActivityUser();
			object obj = row[(int)((UIntPtr)0)];
			spactivityUser.SiteId = ((obj is DBNull) ? Guid.Empty : ((Guid)obj));
			obj = row[(int)((UIntPtr)1)];
			spactivityUser.ActivityId = ((obj is DBNull) ? SPActivityAccessor.InvalidActivityId : ((long)obj));
			spactivityUser.ActivityTime = DateTime.SpecifyKind((DateTime)row[(int)((UIntPtr)2)], DateTimeKind.Utc);
			spactivityUser.PeopleType = (SPActivityAccessor.SPActivityPeopleTypeSQL)row[(int)((UIntPtr)3)];
			spactivityUser.UserId = (int)row[(int)((UIntPtr)4)];
			obj = row[(int)((UIntPtr)10)];
			spactivityUser.IdText = ((obj is DBNull) ? null : (obj as string));
			spactivityUser.IdType = (SPActivityAccessor.SPActivityPeopleIdTypeSQL)row[(int)((UIntPtr)11)];
			obj = row[(int)((UIntPtr)5)];
			spactivityUser.EmailInternal = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)6)];
			spactivityUser.TitleInternal = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)7)];
			spactivityUser.LoginNameInternal = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)8)];
			spactivityUser.IsActiveInternal = !(obj is DBNull) && Convert.ToBoolean(obj);
			obj = row[(int)((UIntPtr)9)];
			spactivityUser.IsDeleted = !(obj is DBNull) && Convert.ToBoolean(obj);
			return spactivityUser;
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x001CB940 File Offset: 0x001C9B40
		private bool TrimForFolderFilesDeletion(object[] row)
		{
			if (this.m_web == null || this.m_site == null)
			{
				return true;
			}
			object obj = row[(int)((UIntPtr)17)];
			return obj == null || obj is DBNull || !this.CurrentUserHasPermissions(obj);
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x001CB97C File Offset: 0x001C9B7C
		private void ProcessUrlForMoveActivities(object[] row)
		{
			SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal = (SPActivityAccessor.SPActivityTypeSQLInternal)row[(int)((UIntPtr)8)];
			if (spactivityTypeSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.MoveAwayChild) || spactivityTypeSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.MoveInto))
			{
				object obj = row[(int)((UIntPtr)17)];
				if (obj is DBNull)
				{
					return;
				}
				if (!this.CurrentUserHasPermissions((byte[])obj))
				{
					row[(int)((UIntPtr)30)] = DBNull.Value;
				}
			}
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x001CB9E8 File Offset: 0x001C9BE8
		private bool CurrentUserHasPermissions(object acl)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.OpenItems;
			SPBasePermissions effectiveRightsForAcl = this.m_site.GetEffectiveRightsForAcl(new SPReusableAcl(0UL, acl), this.m_web);
			return (effectiveRightsForAcl & spbasePermissions) != SPBasePermissions.EmptyMask;
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x001CBA20 File Offset: 0x001C9C20
		private static bool IsFolderFilesDeletionActivity(object[] row)
		{
			SPActivityAccessor.SPActivityObjectTypeSQL spactivityObjectTypeSQL = (SPActivityAccessor.SPActivityObjectTypeSQL)row[(int)((UIntPtr)9)];
			SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal = (SPActivityAccessor.SPActivityTypeSQLInternal)row[(int)((UIntPtr)8)];
			bool flag = spactivityObjectTypeSQL.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder);
			bool flag2 = spactivityTypeSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem);
			return flag && flag2;
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x001CBA70 File Offset: 0x001C9C70
		private void PopulateDocVersionsForSQL(Dictionary<Guid, int> docVersions, ref SPStoredProceduresContent.tvpArrayOfDocVersions tvpArrayOfDocVersions)
		{
			if (this.m_docVersions != null)
			{
				foreach (KeyValuePair<Guid, int> keyValuePair in docVersions)
				{
					Guid key = keyValuePair.Key;
					int? num = ((keyValuePair.Value == SPActivityAccessor.DefaultVersion) ? null : new int?(keyValuePair.Value));
					tvpArrayOfDocVersions.Add(key, num);
				}
			}
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x001CBAF8 File Offset: 0x001C9CF8
		private void PopulateActivitiesPeopleUserIds(List<SPActivityUser> recipients, ref SPStoredProceduresContent.tvpArrayOfActivitiesPeople tvpArrayOfActivitiesPeople)
		{
			if (recipients != null)
			{
				int num = -1;
				HashSet<int> hashSet = new HashSet<int>();
				foreach (SPActivityUser spactivityUser in recipients)
				{
					if (spactivityUser.IdType == SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable)
					{
						if (hashSet.Add(spactivityUser.UserId))
						{
							tvpArrayOfActivitiesPeople.Add((int)spactivityUser.PeopleType, (int)spactivityUser.IdType, spactivityUser.UserId, null);
						}
					}
					else
					{
						tvpArrayOfActivitiesPeople.Add((int)spactivityUser.PeopleType, (int)spactivityUser.IdType, num--, spactivityUser.IdText);
					}
				}
			}
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x001CBBA0 File Offset: 0x001C9DA0
		internal static ActivityExportQueryResult ExportActivities(SPWeb web, ActivityExportQuery query)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (!web.Site.ContentDatabase.SupportsActivitiesImportExport)
			{
				throw new NotSupportedException();
			}
			SqlSession sqlSession = web.Site.SqlSession;
			int num = Math.Min(query.PageSize, 2000);
			num = Math.Max(num, 1000);
			int num2 = num + 1;
			bool flag = false;
			long? num3 = null;
			DateTime? dateTime = null;
			if (!string.IsNullOrWhiteSpace(query.SkipToken))
			{
				SPActivityToken spactivityToken = new SPActivityToken(query.SkipToken);
				if (spactivityToken != null)
				{
					num3 = new long?((long)spactivityToken.ActivityIdStart);
					dateTime = new DateTime?(spactivityToken.ActivityTimeStart);
				}
			}
			List<ActivityExportImportData> list = new List<ActivityExportImportData>();
			Dictionary<string, ActivityExportImportData> dictionary = new Dictionary<string, ActivityExportImportData>();
			try
			{
				Guid? guid = new Guid?(web.Site.ID);
				Guid? guid2 = new Guid?(query.DocId);
				int? num4 = new int?(num2);
				long? num5 = num3;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ExportDocActivities(guid, guid2, num4, dateTime, num5))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							if (dictionary.Count >= num)
							{
								flag = true;
								break;
							}
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							ActivityExportImportData activityExportImportData = SPActivityAccessor.ConvertRowToActivityExportImportData(array);
							string text = activityExportImportData.Token.ToString();
							dictionary.Add(text, activityExportImportData);
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								object[] array2 = new object[sqlDataReader.FieldCount];
								sqlDataReader.GetValues(array2);
								ActivityPeopleExportImportData activityPeopleExportImportData = SPActivityAccessor.ConvertRowToActivityPeopleExportImportData(array2);
								string text = new SPActivityToken(activityPeopleExportImportData.ActivityTime, activityPeopleExportImportData.ActivityId).ToString();
								if (dictionary[text].Audience == null)
								{
									dictionary[text].Audience = new List<ActivityPeopleExportImportData>();
								}
								dictionary[text].Audience.Add(activityPeopleExportImportData);
							}
						}
						list.AddRange(dictionary.Values);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34964241U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ExportActivities: SiteId {0}. DocId {1}. Exception: {2}.", new object[]
				{
					web.Site.ID,
					query.DocId,
					ex
				});
				throw;
			}
			string text2 = null;
			if (flag)
			{
				ActivityExportImportData activityExportImportData2 = list.Last<ActivityExportImportData>();
				SPActivityToken spactivityToken2 = new SPActivityToken(activityExportImportData2.Time, activityExportImportData2.Id);
				text2 = spactivityToken2.ToString();
			}
			return new ActivityExportQueryResult(list, text2);
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x001CBE88 File Offset: 0x001CA088
		private static ActivityExportImportData ConvertRowToActivityExportImportData(object[] row)
		{
			ActivityExportImportData activityExportImportData = new ActivityExportImportData();
			activityExportImportData.Id = (long)row[(int)((UIntPtr)0)];
			object obj = row[(int)((UIntPtr)1)];
			activityExportImportData.UIVersion = ((obj is DBNull) ? null : ((int?)obj));
			obj = row[(int)((UIntPtr)2)];
			activityExportImportData.Level = ((obj is DBNull) ? null : ((byte?)obj));
			activityExportImportData.UserId = (int)row[(int)((UIntPtr)3)];
			activityExportImportData.Type = (long)row[(int)((UIntPtr)4)];
			activityExportImportData.ObjectType = (int)row[(int)((UIntPtr)5)];
			activityExportImportData.Time = DateTime.SpecifyKind((DateTime)row[(int)((UIntPtr)6)], DateTimeKind.Utc);
			obj = row[(int)((UIntPtr)7)];
			activityExportImportData.ActivityProperties = ((obj is DBNull) ? null : Encoding.UTF8.GetString((byte[])obj));
			obj = row[(int)((UIntPtr)8)];
			activityExportImportData.Int0 = ((obj is DBNull) ? null : ((int?)obj));
			obj = row[(int)((UIntPtr)9)];
			activityExportImportData.Text0 = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)10)];
			activityExportImportData.ContentText0 = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)11)];
			activityExportImportData.ContentBin0 = ((obj is DBNull) ? null : Encoding.UTF8.GetString((byte[])obj));
			obj = row[(int)((UIntPtr)12)];
			activityExportImportData.Time1 = ((obj is DBNull) ? null : new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc)));
			obj = row[(int)((UIntPtr)13)];
			activityExportImportData.ClientContentId = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)14)];
			activityExportImportData.AppId = ((obj is DBNull) ? null : ((int?)obj));
			obj = row[(int)((UIntPtr)15)];
			activityExportImportData.People = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)16)];
			activityExportImportData.ParentTime = ((obj is DBNull) ? null : new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc)));
			obj = row[(int)((UIntPtr)17)];
			activityExportImportData.ParentId = ((obj is DBNull) ? null : ((long?)obj));
			obj = row[(int)((UIntPtr)18)];
			activityExportImportData.Size = ((obj is DBNull) ? null : ((long?)obj));
			obj = row[(int)((UIntPtr)19)];
			activityExportImportData.NavigationId = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)20)];
			activityExportImportData.Url0 = ((obj is DBNull) ? null : (obj as string));
			obj = row[(int)((UIntPtr)21)];
			activityExportImportData.CommentId = ((obj is DBNull) ? null : ((int?)obj));
			return activityExportImportData;
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x001CC150 File Offset: 0x001CA350
		private static ActivityPeopleExportImportData ConvertRowToActivityPeopleExportImportData(object[] row)
		{
			ActivityPeopleExportImportData activityPeopleExportImportData = new ActivityPeopleExportImportData();
			object obj = row[(int)((UIntPtr)0)];
			activityPeopleExportImportData.ActivityId = ((obj is DBNull) ? SPActivityAccessor.InvalidActivityId : ((long)obj));
			activityPeopleExportImportData.ActivityTime = DateTime.SpecifyKind((DateTime)row[(int)((UIntPtr)1)], DateTimeKind.Utc);
			activityPeopleExportImportData.PeopleType = (int)row[(int)((UIntPtr)2)];
			activityPeopleExportImportData.UserId = (int)row[(int)((UIntPtr)3)];
			obj = row[(int)((UIntPtr)4)];
			activityPeopleExportImportData.IdText = ((obj is DBNull) ? null : (obj as string));
			activityPeopleExportImportData.IdType = (int)row[(int)((UIntPtr)5)];
			return activityPeopleExportImportData;
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x001CC1E4 File Offset: 0x001CA3E4
		internal static void ImportActivities(SPListItem item, List<ActivityExportImportData> activitiesData, bool bDeleteBeforeImport = false)
		{
			SPSite spsite = ((item != null) ? item.Web.Site : null);
			if (!spsite.ContentDatabase.SupportsActivitiesImportExport)
			{
				throw new NotSupportedException();
			}
			try
			{
				SPStoredProceduresContent.tvpImportActivities tvpImportActivities;
				SPStoredProceduresContent.tvpImportActivitiesPeople tvpImportActivitiesPeople;
				SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ImportDocActivities(new Guid?(spsite.ID), new Guid?(item.UniqueId), out tvpImportActivities, out tvpImportActivitiesPeople, new bool?(bDeleteBeforeImport));
				SPActivityAccessor.PopulateTvpImportActivities(item, activitiesData, ref tvpImportActivities, ref tvpImportActivitiesPeople);
				using (spsqlCommand)
				{
					SqlSession sqlSession = spsite.ContentDatabase.SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						ULS.SendTraceTag(34964243U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ImportActivities: Could not import activities [returnValue={0}].", new object[] { returnValue });
						throw new SPException("Unexpected error while importing activities.");
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(34964244U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ImportActivities Failed. Exception: {0}", new object[] { ex.ToString() });
				throw new SPException("Encountered Unexpected SqlException while importing activities.");
			}
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x001CC310 File Offset: 0x001CA510
		private static void PopulateTvpImportActivities(SPListItem item, List<ActivityExportImportData> activities, ref SPStoredProceduresContent.tvpImportActivities tvpImportActivities, ref SPStoredProceduresContent.tvpImportActivitiesPeople tvpImportActivitiesPeople)
		{
			if (activities != null && item != null)
			{
				foreach (ActivityExportImportData activityExportImportData in activities)
				{
					try
					{
						tvpImportActivities.Add(activityExportImportData.Id, item.Web.Site.ID, new Guid?(item.Web.ID), new Guid?(item.ParentList.ID), new int?(item.ID), new Guid?(item.UniqueId), (activityExportImportData.UIVersion != SPActivityAccessor.DefaultVersion) ? activityExportImportData.UIVersion : null, activityExportImportData.Level, new int?(activityExportImportData.UserId), activityExportImportData.Type, activityExportImportData.ObjectType, activityExportImportData.Time, ActivityUtils.GetServerRelativeUrl(item.Web, item.Url), (activityExportImportData.ActivityProperties != null) ? Convert.FromBase64String(activityExportImportData.ActivityProperties) : null, activityExportImportData.Int0, activityExportImportData.Text0, activityExportImportData.ContentText0, (activityExportImportData.ContentBin0 != null) ? Convert.FromBase64String(activityExportImportData.ContentBin0) : null, activityExportImportData.Time1, activityExportImportData.ParentTime, activityExportImportData.ParentId, activityExportImportData.AppId, activityExportImportData.People, activityExportImportData.NavigationId, activityExportImportData.Url0, activityExportImportData.CommentId);
						if (activityExportImportData.Audience != null && activityExportImportData.Audience.Count > 0)
						{
							SPActivityAccessor.PopulateTvpImportActivitiesPeople(item, activityExportImportData.Audience, ref tvpImportActivitiesPeople);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(34964245U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "tvpImportActivities.Add Failed. Exception: {0}", new object[] { ex.ToString() });
					}
				}
			}
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x001CC510 File Offset: 0x001CA710
		private static void PopulateTvpImportActivitiesPeople(SPListItem item, List<ActivityPeopleExportImportData> activitiesPeople, ref SPStoredProceduresContent.tvpImportActivitiesPeople tvpImportActivitiesPeople)
		{
			if (item != null && activitiesPeople != null)
			{
				foreach (ActivityPeopleExportImportData activityPeopleExportImportData in activitiesPeople)
				{
					try
					{
						tvpImportActivitiesPeople.Add(activityPeopleExportImportData.ActivityId, item.Web.Site.ID, activityPeopleExportImportData.ActivityTime, activityPeopleExportImportData.PeopleType, activityPeopleExportImportData.IdType, activityPeopleExportImportData.UserId, activityPeopleExportImportData.IdText);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(34964246U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "tvpImportActivitiesPeople.Add Failed. Exception: {0}", new object[] { ex.ToString() });
					}
				}
			}
		}

		// Token: 0x0400143A RID: 5178
		public const int ERROR_NOT_FOUND = 1168;

		// Token: 0x0400143B RID: 5179
		internal const int ERROR_ALREADY_EXISTS = 183;

		// Token: 0x0400143C RID: 5180
		internal const int InternalCountLimit = 1000;

		// Token: 0x0400143D RID: 5181
		internal const int MaxLimit = 2000;

		// Token: 0x0400143E RID: 5182
		internal const int DocumentCountLimitInFileExtendedActivities = 50;

		// Token: 0x0400143F RID: 5183
		internal const int FileExtendedActivityMaxLimitPerDocument = 100;

		// Token: 0x04001440 RID: 5184
		internal static DateTime InvalidActivityTime = DateTime.MinValue;

		// Token: 0x04001441 RID: 5185
		internal static long InvalidActivityId = -1L;

		// Token: 0x04001442 RID: 5186
		internal static int InvalidUIVersion = -1;

		// Token: 0x04001443 RID: 5187
		internal static int DefaultSubType = -1;

		// Token: 0x04001444 RID: 5188
		internal static int DefaultVersion = -1;

		// Token: 0x04001445 RID: 5189
		internal static int DefaultUserId = 0;

		// Token: 0x04001446 RID: 5190
		private SPWeb m_web;

		// Token: 0x04001447 RID: 5191
		private SPSite m_site;

		// Token: 0x04001448 RID: 5192
		private Guid m_listId = Guid.Empty;

		// Token: 0x04001449 RID: 5193
		private int m_itemId;

		// Token: 0x0400144A RID: 5194
		private Guid m_uniqueId = Guid.Empty;

		// Token: 0x0400144B RID: 5195
		private int m_uiVersion = SPActivityAccessor.DefaultVersion;

		// Token: 0x0400144C RID: 5196
		private Dictionary<Guid, int> m_docVersions = new Dictionary<Guid, int>();

		// Token: 0x0400144D RID: 5197
		private int m_userId = SPActivityAccessor.DefaultUserId;

		// Token: 0x0400144E RID: 5198
		private SPActivityAccessor.SPActivityTypeSQLExternal m_activityTypeMaskSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All;

		// Token: 0x0400144F RID: 5199
		private SPActivityAccessor.SPActivityTypeSQLInternal m_activityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All;

		// Token: 0x04001450 RID: 5200
		private SPActivityAccessor.SPActivityObjectTypeSQL m_objectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.All;

		// Token: 0x04001451 RID: 5201
		private SPActivityAccessor.SPActivityObjectTypeSQL m_objectTypeSQL;

		// Token: 0x04001452 RID: 5202
		private long m_activityIdStart = SPActivityAccessor.InvalidActivityId;

		// Token: 0x04001453 RID: 5203
		private long m_activityIdEnd = SPActivityAccessor.InvalidActivityId;

		// Token: 0x04001454 RID: 5204
		private bool m_bIsAscending;

		// Token: 0x04001455 RID: 5205
		private DateTime m_activityTimeStart = SPActivityAccessor.InvalidActivityTime;

		// Token: 0x04001456 RID: 5206
		private DateTime m_activityTimeEnd = SPActivityAccessor.InvalidActivityTime;

		// Token: 0x04001457 RID: 5207
		internal int DefaultActivitySubtype = SPActivityAccessor.DefaultSubType;

		// Token: 0x04001458 RID: 5208
		private string m_pathLike;

		// Token: 0x04001459 RID: 5209
		private bool m_bRecursiveAll;

		// Token: 0x0400145A RID: 5210
		private string m_fullUrl;

		// Token: 0x0400145B RID: 5211
		private int m_fetchLimit;

		// Token: 0x0400145C RID: 5212
		private static int m_maxRowsToScan = 5000;

		// Token: 0x0400145D RID: 5213
		private SPActivityToken m_scanLimitToken;

		// Token: 0x0400145E RID: 5214
		internal static readonly Guid EnableActivitiesKillSwitch = new Guid("25F44A6D-AB56-4F0C-9285-D446540071F8");

		// Token: 0x0400145F RID: 5215
		internal static readonly Guid ScanLimitActivitiesKillSwitch = new Guid("26518A9F-F9EC-483B-A904-B2144635DDC6");

		// Token: 0x02000236 RID: 566
		internal enum ActivityFields
		{
			// Token: 0x04001461 RID: 5217
			Id,
			// Token: 0x04001462 RID: 5218
			SiteId,
			// Token: 0x04001463 RID: 5219
			WebId,
			// Token: 0x04001464 RID: 5220
			ListId,
			// Token: 0x04001465 RID: 5221
			ItemId,
			// Token: 0x04001466 RID: 5222
			DocId,
			// Token: 0x04001467 RID: 5223
			UIVersion,
			// Token: 0x04001468 RID: 5224
			UserId,
			// Token: 0x04001469 RID: 5225
			Type,
			// Token: 0x0400146A RID: 5226
			ObjectType,
			// Token: 0x0400146B RID: 5227
			Time,
			// Token: 0x0400146C RID: 5228
			ItemFullUrl,
			// Token: 0x0400146D RID: 5229
			ActivityProperties,
			// Token: 0x0400146E RID: 5230
			Int0,
			// Token: 0x0400146F RID: 5231
			Text0,
			// Token: 0x04001470 RID: 5232
			ContentText0,
			// Token: 0x04001471 RID: 5233
			ContentBin0,
			// Token: 0x04001472 RID: 5234
			Acl,
			// Token: 0x04001473 RID: 5235
			Time1,
			// Token: 0x04001474 RID: 5236
			ClientContentId,
			// Token: 0x04001475 RID: 5237
			AppId,
			// Token: 0x04001476 RID: 5238
			People,
			// Token: 0x04001477 RID: 5239
			ParentTime,
			// Token: 0x04001478 RID: 5240
			ParentId,
			// Token: 0x04001479 RID: 5241
			UserEmail,
			// Token: 0x0400147A RID: 5242
			UserTitle,
			// Token: 0x0400147B RID: 5243
			UserLoginName,
			// Token: 0x0400147C RID: 5244
			UserActive,
			// Token: 0x0400147D RID: 5245
			UserDeleted,
			// Token: 0x0400147E RID: 5246
			NavigationId,
			// Token: 0x0400147F RID: 5247
			Url0,
			// Token: 0x04001480 RID: 5248
			CommentId,
			// Token: 0x04001481 RID: 5249
			ScanLimitReached,
			// Token: 0x04001482 RID: 5250
			WhereClause
		}

		// Token: 0x02000237 RID: 567
		internal enum ClientDeliveryFields
		{
			// Token: 0x04001484 RID: 5252
			SiteId,
			// Token: 0x04001485 RID: 5253
			DocId,
			// Token: 0x04001486 RID: 5254
			DeliveryId
		}

		// Token: 0x02000238 RID: 568
		internal enum PeopleFields
		{
			// Token: 0x04001488 RID: 5256
			SiteId,
			// Token: 0x04001489 RID: 5257
			ActivityId,
			// Token: 0x0400148A RID: 5258
			ActivityTime,
			// Token: 0x0400148B RID: 5259
			PeopleType,
			// Token: 0x0400148C RID: 5260
			UserId,
			// Token: 0x0400148D RID: 5261
			Email,
			// Token: 0x0400148E RID: 5262
			Title,
			// Token: 0x0400148F RID: 5263
			LoginName,
			// Token: 0x04001490 RID: 5264
			IsActive,
			// Token: 0x04001491 RID: 5265
			IsDeleted,
			// Token: 0x04001492 RID: 5266
			IdText,
			// Token: 0x04001493 RID: 5267
			IdType
		}

		// Token: 0x02000239 RID: 569
		internal enum ActivityCountFields
		{
			// Token: 0x04001495 RID: 5269
			RowNumber,
			// Token: 0x04001496 RID: 5270
			Id,
			// Token: 0x04001497 RID: 5271
			Date,
			// Token: 0x04001498 RID: 5272
			ActivityType
		}

		// Token: 0x0200023A RID: 570
		internal enum ActivityExportFields
		{
			// Token: 0x0400149A RID: 5274
			Id,
			// Token: 0x0400149B RID: 5275
			UIVersion,
			// Token: 0x0400149C RID: 5276
			Level,
			// Token: 0x0400149D RID: 5277
			UserId,
			// Token: 0x0400149E RID: 5278
			Type,
			// Token: 0x0400149F RID: 5279
			ObjectType,
			// Token: 0x040014A0 RID: 5280
			Time,
			// Token: 0x040014A1 RID: 5281
			ActivityProperties,
			// Token: 0x040014A2 RID: 5282
			Int0,
			// Token: 0x040014A3 RID: 5283
			Text0,
			// Token: 0x040014A4 RID: 5284
			ContentText0,
			// Token: 0x040014A5 RID: 5285
			ContentBin0,
			// Token: 0x040014A6 RID: 5286
			Time1,
			// Token: 0x040014A7 RID: 5287
			ClientContentId,
			// Token: 0x040014A8 RID: 5288
			AppId,
			// Token: 0x040014A9 RID: 5289
			People,
			// Token: 0x040014AA RID: 5290
			ParentTime,
			// Token: 0x040014AB RID: 5291
			ParentId,
			// Token: 0x040014AC RID: 5292
			Size,
			// Token: 0x040014AD RID: 5293
			NavigationId,
			// Token: 0x040014AE RID: 5294
			Url0,
			// Token: 0x040014AF RID: 5295
			CommentId
		}

		// Token: 0x0200023B RID: 571
		internal enum ActivityPeopleExportFields
		{
			// Token: 0x040014B1 RID: 5297
			ActivityId,
			// Token: 0x040014B2 RID: 5298
			ActivityTime,
			// Token: 0x040014B3 RID: 5299
			PeopleType,
			// Token: 0x040014B4 RID: 5300
			UserId,
			// Token: 0x040014B5 RID: 5301
			IdText,
			// Token: 0x040014B6 RID: 5302
			IdType
		}

		// Token: 0x0200023C RID: 572
		[Flags]
		internal enum SPActivityTypeSQLInternal : long
		{
			// Token: 0x040014B8 RID: 5304
			None = 0L,
			// Token: 0x040014B9 RID: 5305
			Add = 1L,
			// Token: 0x040014BA RID: 5306
			Edit = 2L,
			// Token: 0x040014BB RID: 5307
			DeleteChildItem = 4L,
			// Token: 0x040014BC RID: 5308
			Rename = 8L,
			// Token: 0x040014BD RID: 5309
			ChangeVersion = 16L,
			// Token: 0x040014BE RID: 5310
			Restore = 32L,
			// Token: 0x040014BF RID: 5311
			MoveAwayChild = 64L,
			// Token: 0x040014C0 RID: 5312
			MoveInto = 128L,
			// Token: 0x040014C1 RID: 5313
			AddHashtag = 256L,
			// Token: 0x040014C2 RID: 5314
			DeleteHashtag = 512L,
			// Token: 0x040014C3 RID: 5315
			Share = 1024L,
			// Token: 0x040014C4 RID: 5316
			AddCommentOnItem = 2048L,
			// Token: 0x040014C5 RID: 5317
			Checkin = 4096L,
			// Token: 0x040014C6 RID: 5318
			Checkout = 8192L,
			// Token: 0x040014C7 RID: 5319
			DiscardCheckout = 16384L,
			// Token: 0x040014C8 RID: 5320
			All = 9223372036854775807L
		}

		// Token: 0x0200023D RID: 573
		[Flags]
		internal enum SPActivityTypeSQLExternal : long
		{
			// Token: 0x040014CA RID: 5322
			None = -9223372036854775808L,
			// Token: 0x040014CB RID: 5323
			AddComment = -9223372036854775807L,
			// Token: 0x040014CC RID: 5324
			AddAtMention = -9223372036854775806L,
			// Token: 0x040014CD RID: 5325
			All = -1L
		}

		// Token: 0x0200023E RID: 574
		[Flags]
		internal enum SPActivityObjectTypeSQL
		{
			// Token: 0x040014CF RID: 5327
			None = 0,
			// Token: 0x040014D0 RID: 5328
			Site = 1,
			// Token: 0x040014D1 RID: 5329
			Web = 2,
			// Token: 0x040014D2 RID: 5330
			List = 4,
			// Token: 0x040014D3 RID: 5331
			Item = 8,
			// Token: 0x040014D4 RID: 5332
			Folder = 16,
			// Token: 0x040014D5 RID: 5333
			File = 32,
			// Token: 0x040014D6 RID: 5334
			All = 65535
		}

		// Token: 0x0200023F RID: 575
		[Flags]
		internal enum SPActivityPeopleTypeSQL
		{
			// Token: 0x040014D8 RID: 5336
			None = 0,
			// Token: 0x040014D9 RID: 5337
			CommentAuthor = 1,
			// Token: 0x040014DA RID: 5338
			CommentParticipant = 2,
			// Token: 0x040014DB RID: 5339
			Mentionee = 4,
			// Token: 0x040014DC RID: 5340
			SharedWithPeople = 8,
			// Token: 0x040014DD RID: 5341
			All = 65535
		}

		// Token: 0x02000240 RID: 576
		[Flags]
		internal enum SPActivityPeopleIdTypeSQL
		{
			// Token: 0x040014DF RID: 5343
			None = 0,
			// Token: 0x040014E0 RID: 5344
			UserInfoTable = 1,
			// Token: 0x040014E1 RID: 5345
			PickerEntity_Email = 2,
			// Token: 0x040014E2 RID: 5346
			ActivityClientIdentity_Name = 4,
			// Token: 0x040014E3 RID: 5347
			All = 65535
		}
	}
}
