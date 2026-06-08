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

namespace Microsoft.SharePoint.Activities;

internal class SPActivityAccessor : IActivityAccessor
{
	internal enum ActivityFields
	{
		Id,
		SiteId,
		WebId,
		ListId,
		ItemId,
		DocId,
		UIVersion,
		UserId,
		Type,
		ObjectType,
		Time,
		ItemFullUrl,
		ActivityProperties,
		Int0,
		Text0,
		ContentText0,
		ContentBin0,
		Acl,
		Time1,
		ClientContentId,
		AppId,
		People,
		ParentTime,
		ParentId,
		UserEmail,
		UserTitle,
		UserLoginName,
		UserActive,
		UserDeleted,
		NavigationId,
		Url0,
		CommentId,
		ScanLimitReached,
		WhereClause
	}

	internal enum ClientDeliveryFields
	{
		SiteId,
		DocId,
		DeliveryId
	}

	internal enum PeopleFields
	{
		SiteId,
		ActivityId,
		ActivityTime,
		PeopleType,
		UserId,
		Email,
		Title,
		LoginName,
		IsActive,
		IsDeleted,
		IdText,
		IdType
	}

	internal enum ActivityCountFields
	{
		RowNumber,
		Id,
		Date,
		ActivityType
	}

	internal enum ActivityExportFields
	{
		Id,
		UIVersion,
		Level,
		UserId,
		Type,
		ObjectType,
		Time,
		ActivityProperties,
		Int0,
		Text0,
		ContentText0,
		ContentBin0,
		Time1,
		ClientContentId,
		AppId,
		People,
		ParentTime,
		ParentId,
		Size,
		NavigationId,
		Url0,
		CommentId
	}

	internal enum ActivityPeopleExportFields
	{
		ActivityId,
		ActivityTime,
		PeopleType,
		UserId,
		IdText,
		IdType
	}

	[Flags]
	internal enum SPActivityTypeSQLInternal : long
	{
		None = 0L,
		Add = 1L,
		Edit = 2L,
		DeleteChildItem = 4L,
		Rename = 8L,
		ChangeVersion = 0x10L,
		Restore = 0x20L,
		MoveAwayChild = 0x40L,
		MoveInto = 0x80L,
		AddHashtag = 0x100L,
		DeleteHashtag = 0x200L,
		Share = 0x400L,
		AddCommentOnItem = 0x800L,
		Checkin = 0x1000L,
		Checkout = 0x2000L,
		DiscardCheckout = 0x4000L,
		All = long.MaxValue
	}

	[Flags]
	internal enum SPActivityTypeSQLExternal : long
	{
		None = long.MinValue,
		AddComment = -9223372036854775807L,
		AddAtMention = -9223372036854775806L,
		All = -1L
	}

	[Flags]
	internal enum SPActivityObjectTypeSQL
	{
		None = 0,
		Site = 1,
		Web = 2,
		List = 4,
		Item = 8,
		Folder = 0x10,
		File = 0x20,
		All = 0xFFFF
	}

	[Flags]
	internal enum SPActivityPeopleTypeSQL
	{
		None = 0,
		CommentAuthor = 1,
		CommentParticipant = 2,
		Mentionee = 4,
		SharedWithPeople = 8,
		All = 0xFFFF
	}

	[Flags]
	internal enum SPActivityPeopleIdTypeSQL
	{
		None = 0,
		UserInfoTable = 1,
		PickerEntity_Email = 2,
		ActivityClientIdentity_Name = 4,
		All = 0xFFFF
	}

	public const int ERROR_NOT_FOUND = 1168;

	internal const int ERROR_ALREADY_EXISTS = 183;

	internal const int InternalCountLimit = 1000;

	internal const int MaxLimit = 2000;

	internal const int DocumentCountLimitInFileExtendedActivities = 50;

	internal const int FileExtendedActivityMaxLimitPerDocument = 100;

	internal static DateTime InvalidActivityTime = DateTime.MinValue;

	internal static long InvalidActivityId = -1L;

	internal static int InvalidUIVersion = -1;

	internal static int DefaultSubType = -1;

	internal static int DefaultVersion = -1;

	internal static int DefaultUserId = 0;

	private SPWeb m_web;

	private SPSite m_site;

	private Guid m_listId = Guid.Empty;

	private int m_itemId;

	private Guid m_uniqueId = Guid.Empty;

	private int m_uiVersion = DefaultVersion;

	private Dictionary<Guid, int> m_docVersions = new Dictionary<Guid, int>();

	private int m_userId = DefaultUserId;

	private SPActivityTypeSQLExternal m_activityTypeMaskSQLExternal = SPActivityTypeSQLExternal.All;

	private SPActivityTypeSQLInternal m_activityTypeMaskSQLInternal = SPActivityTypeSQLInternal.All;

	private SPActivityObjectTypeSQL m_objectTypeMaskSQL = SPActivityObjectTypeSQL.All;

	private SPActivityObjectTypeSQL m_objectTypeSQL;

	private long m_activityIdStart = InvalidActivityId;

	private long m_activityIdEnd = InvalidActivityId;

	private bool m_bIsAscending;

	private DateTime m_activityTimeStart = InvalidActivityTime;

	private DateTime m_activityTimeEnd = InvalidActivityTime;

	internal int DefaultActivitySubtype = DefaultSubType;

	private string m_pathLike;

	private bool m_bRecursiveAll;

	private string m_fullUrl;

	private int m_fetchLimit;

	private static int m_maxRowsToScan = 5000;

	private SPActivityToken m_scanLimitToken;

	internal static readonly Guid EnableActivitiesKillSwitch = new Guid("25F44A6D-AB56-4F0C-9285-D446540071F8");

	internal static readonly Guid ScanLimitActivitiesKillSwitch = new Guid("26518A9F-F9EC-483B-A904-B2144635DDC6");

	internal SPActivityToken ScanLimitToken
	{
		get
		{
			return m_scanLimitToken;
		}
		private set
		{
			m_scanLimitToken = value;
		}
	}

	internal static int ScanLimit
	{
		get
		{
			return m_maxRowsToScan;
		}
		set
		{
			m_maxRowsToScan = value;
		}
	}

	internal static bool EnableActivities => !SPKillSwitch.IsActivated(EnableActivitiesKillSwitch, "10/3/2016", "SPActivityAccessor.EnableActivitiesKillSwitch");

	internal SPActivityAccessor(SPFile file)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		m_web = file.Web;
		m_site = ((m_web != null) ? m_web.Site : null);
		m_listId = file.DocumentLibraryId;
		m_itemId = ((file.Item != null) ? file.Item.ID : 0);
		m_uniqueId = file.UniqueId;
		m_uiVersion = file.UIVersion;
		m_userId = ((m_web != null && m_web.CurrentUser != null) ? m_web.CurrentUser.ID : DefaultUserId);
		m_objectTypeSQL = SPActivityObjectTypeSQL.File;
		m_fullUrl = ActivityUtils.GetServerRelativeUrl(file.Web, file.Url);
	}

	internal SPActivityAccessor(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		m_web = item.Web;
		m_site = ((m_web != null) ? m_web.Site : null);
		m_listId = item.ParentList.ID;
		m_itemId = item.ID;
		m_uniqueId = item.UniqueId;
		m_uiVersion = ((item.File != null) ? item.File.UIVersion : DefaultVersion);
		m_userId = ((m_web != null && m_web.CurrentUser != null) ? m_web.CurrentUser.ID : DefaultUserId);
		m_objectTypeSQL = SPActivityObjectTypeSQL.Item;
		m_fullUrl = ActivityUtils.GetServerRelativeUrl(item.Web, item.Url);
	}

	internal SPActivityAccessor(SPFolder folder)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		m_web = folder.ParentWeb;
		m_site = ((m_web != null) ? m_web.Site : null);
		m_listId = folder.ParentListId;
		m_itemId = ((folder.Item != null) ? folder.Item.ID : 0);
		m_uniqueId = folder.UniqueId;
		m_userId = ((m_web != null && m_web.CurrentUser != null) ? m_web.CurrentUser.ID : DefaultUserId);
		m_objectTypeSQL = SPActivityObjectTypeSQL.Folder;
		m_fullUrl = ActivityUtils.GetServerRelativeUrl(folder.ParentWeb, folder.Url);
	}

	internal SPActivityAccessor(SPWeb web, Guid listId, int itemId, SPActivityQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		m_web = web;
		m_site = ((m_web != null) ? m_web.Site : null);
		m_listId = listId;
		m_itemId = itemId;
		Initialize(query);
	}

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
		m_web = list.ParentWeb;
		m_site = ((m_web != null) ? m_web.Site : null);
		m_listId = list.ID;
		Initialize(activityQuery);
	}

	internal SPActivityAccessor(SPWeb web, Guid listId, SPActivityQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		m_web = web;
		m_site = ((m_web != null) ? m_web.Site : null);
		m_listId = listId;
		m_userId = query.UserId;
		m_objectTypeMaskSQL = query.ObjectTypeMaskSQL;
		m_activityTypeMaskSQLExternal = query.ActivityTypeMaskSQLExternal;
		m_activityTypeMaskSQLInternal = query.ActivityTypeMaskSQLInternal;
		m_bIsAscending = query.IsAscending;
		m_activityTimeStart = query.ActivityTimeStart;
		m_activityTimeEnd = query.ActivityTimeEnd;
		m_activityIdStart = query.ActivityIdStart;
		m_activityIdEnd = query.ActivityIdEnd;
		m_fetchLimit = query.FetchLimit;
		m_pathLike = query.PathLike;
		m_bRecursiveAll = query.RecursiveAll;
	}

	private void Initialize(SPActivityQuery query)
	{
		m_docVersions = query.DocVersions;
		m_userId = query.UserId;
		m_objectTypeMaskSQL = query.ObjectTypeMaskSQL;
		m_activityTypeMaskSQLExternal = query.ActivityTypeMaskSQLExternal;
		m_activityTypeMaskSQLInternal = query.ActivityTypeMaskSQLInternal;
		m_activityTimeStart = query.ActivityTimeStart;
		m_activityTimeEnd = query.ActivityTimeEnd;
		m_activityIdStart = query.ActivityIdStart;
		m_activityIdEnd = query.ActivityIdEnd;
		m_bIsAscending = query.IsAscending;
		m_fetchLimit = query.FetchLimit;
		m_pathLike = query.PathLike;
		m_bRecursiveAll = query.RecursiveAll;
	}

	internal string AddActivity(SPActivityClient clientActivity)
	{
		if (clientActivity == null)
		{
			throw new ArgumentNullException("Invalid argument: clientActivity");
		}
		long activityId = InvalidActivityId;
		DateTime activityTime = DateTime.UtcNow;
		AddActivity(clientActivity, out activityTime, out activityId);
		return new SPActivityToken(activityTime, activityId).ToString();
	}

	public ActivityCreationAttributes AddActivityReturnAttributes(ActivityForStore activityForStore)
	{
		if (activityForStore == null)
		{
			throw new ArgumentNullException("Invalid argument: activityForStore");
		}
		long activityId = InvalidActivityId;
		DateTime activityTime = DateTime.UtcNow;
		try
		{
			AddActivity(activityForStore as SPActivityClient, out activityTime, out activityId);
		}
		catch (SPDuplicateActivityException)
		{
			ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
			ULS.SendTraceTag(23627672u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Duplicate activity is attempted to be inserted. Skipped insertion.");
			activityCreationAttributes.CreationResult = ActivityCreationResult.Duplicate;
			return activityCreationAttributes;
		}
		return new ActivityCreationAttributes(activityTime, activityId);
	}

	internal void AddActivity(SPActivityClient clientActivity, out DateTime activityTime, out long activityId)
	{
		string contentText = string.Empty;
		byte[] activityPropBytes = null;
		long num = 0L;
		if (clientActivity == null)
		{
			throw new ArgumentNullException("Invalid argument: clientActivity");
		}
		if (clientActivity.IsExternal)
		{
			num = ((clientActivity.ActivityTypes != null && clientActivity.ActivityTypes.Count != 0) ? ConvertToExternalSQLActivityType(clientActivity.ActivityTypes) : ConvertToExternalSQLActivityType(clientActivity.ActivityType));
			if (clientActivity.SerializedProperties != null)
			{
				activityPropBytes = Encoding.UTF8.GetBytes(clientActivity.SerializedProperties);
			}
			m_objectTypeSQL = SPActivityObjectTypeSQL.Item;
		}
		else if (clientActivity.ActivityTypes == null || clientActivity.ActivityTypes.Count == 0)
		{
			num = ConvertToInternalSQLActivityType(clientActivity.ActivityType);
			switch (num)
			{
			case 256L:
				contentText = clientActivity.ActivityValue as string;
				break;
			case 512L:
				contentText = clientActivity.ActivityValue as string;
				break;
			}
		}
		else
		{
			num = ConvertToInternalSQLActivityType(clientActivity.ActivityTypes);
			if ((num & 0x100) == 256)
			{
				contentText = clientActivity.ActivityValue as string;
			}
			else if ((num & 0x200) == 512)
			{
				contentText = clientActivity.ActivityValue as string;
			}
		}
		AddActivityInternal(clientActivity, num, m_objectTypeSQL, activityPropBytes, contentText, out activityTime, out activityId);
	}

	internal List<SPActivityCount> GetActivityCounts()
	{
		List<SPActivityCount> list = new List<SPActivityCount>();
		SqlSession sqlSession = m_site.ContentDatabase.SqlSession;
		if (!m_site.ContentDatabase.SupportsQueryActivities)
		{
			throw new NotSupportedException();
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetActivitiesLite(m_site.ID, m_listId, (long)m_activityTypeMaskSQLInternal, (long)m_activityTypeMaskSQLExternal, (int)m_objectTypeMaskSQL, (m_activityTimeStart != InvalidActivityTime) ? new DateTime?(m_activityTimeStart) : ((DateTime?)null), (m_activityTimeEnd != InvalidActivityTime) ? new DateTime?(m_activityTimeEnd) : ((DateTime?)null), m_bIsAscending, (m_activityIdStart != InvalidActivityId) ? new long?(m_activityIdStart) : ((long?)null), (m_activityIdEnd != InvalidActivityId) ? new long?(m_activityIdEnd) : ((long?)null), m_maxRowsToScan);
			_ = sPSqlCommand.Parameters;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, retryForDeadLock: true))
			{
				while (sqlDataReader.Read())
				{
					object[] array = new object[sqlDataReader.FieldCount];
					sqlDataReader.GetValues(array);
					long rowNumber = (long)array[0];
					long id = (long)array[1];
					DateTime date = DateTime.SpecifyKind((DateTime)array[2], DateTimeKind.Utc);
					if (!SPKillSwitch.IsActivated(ActivityRestUtils.scanLimitBugFix, "12/11/2017", "ScanLimitBugFix"))
					{
						if (array.Length > 3)
						{
							long activityType = (long)array[3];
							list.Add(new SPActivityCount(rowNumber, id, date, activityType, 1));
						}
						else
						{
							list.Add(new SPActivityCount(rowNumber, id, date, 1));
						}
					}
					else
					{
						list.Add(new SPActivityCount(rowNumber, id, date, 1));
					}
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				ULS.SendTraceTag(26011042u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivityCounts: Could not retrieve activitiescounts for [SiteId '{0}', ListId '{1}', ActivityTimeInit '{2}', ActivityTimeEnd '{3}', ItemId '{4}', UserId '{5}', IntTypeMask '{6}', ExtTypeMask '{7}', ObjectTypeMask '{8}'] ErrorCode: '{9}'.", m_site.ID, m_listId, m_activityTimeStart, m_activityTimeEnd, m_itemId, m_userId, m_activityTypeMaskSQLInternal, m_activityTypeMaskSQLExternal, m_objectTypeMaskSQL, sPSqlCommand.ReturnValue);
				throw new SPException("Unexpected return code while retrieving activities.");
			}
			return list;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(26011043u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivityCounts: Unexpected SQL error while retrieving activities for [SiteId '{0}', ListId '{1}', ActivityTimeInit {2}, ActivityTimeEnd {3}, ItemId '{4}', UserId '{5}', IntTypeMask '{6}', ExtTypeMask '{7}', ObjectTypeMask '{8}'] Exception: '{9}'.", m_site.ID, m_listId, m_activityTimeStart, m_activityTimeEnd, m_itemId, m_userId, m_activityTypeMaskSQLInternal, m_activityTypeMaskSQLExternal, m_objectTypeMaskSQL, ex.ToString());
			throw new SPException($"Unexpected SQL error while retrieving activities. {ex}");
		}
	}

	internal List<SPActivity> GetFileExtendedActivities()
	{
		if (!m_site.ContentDatabase.SupportFileExtendedActivities)
		{
			throw new NotSupportedException();
		}
		SqlSession sqlSession = m_site.ContentDatabase.SqlSession;
		List<SPActivity> list = new List<SPActivity>();
		try
		{
			SPStoredProceduresContent.tvpArrayOfDocVersions DocVersions;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetFileExtendedActivities(m_site.ID, m_userId, out DocVersions, 2, 100);
			_ = sPSqlCommand.Parameters;
			PopulateDocVersionsForSQL(m_docVersions, ref DocVersions);
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, retryForDeadLock: true))
			{
				Dictionary<string, SPActivity> dictionary = new Dictionary<string, SPActivity>();
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						object[] array = new object[sqlDataReader.FieldCount];
						sqlDataReader.GetValues(array);
						bool flag = IsFolderFilesDeletionActivity(array);
						if (!flag || (flag && !TrimForFolderFilesDeletion(array)))
						{
							ProcessUrlForMoveActivities(array);
							SPActivity sPActivity = new SPActivity(array);
							sPActivity.SupportsUserInfoFields = m_site.ContentDatabase.SupportsActivitiesUserInfoFields;
							sPActivity.SupportsNavigationId = m_site.ContentDatabase.SupportsNavigationIDInActivities;
							sPActivity.SupportsUrl0 = m_site.ContentDatabase.SupportsAddUrlColumnToActivities;
							dictionary.Add(sPActivity.Token.ToString(), sPActivity);
						}
					}
				}
				if (sqlDataReader.NextResult())
				{
					while (sqlDataReader.Read())
					{
						object[] array2 = new object[sqlDataReader.FieldCount];
						sqlDataReader.GetValues(array2);
						SPActivityUser userFromRow = GetUserFromRow(array2);
						string text = new SPActivityToken(userFromRow.ActivityTime, userFromRow.ActivityId).ToString();
						if (dictionary[text] != null)
						{
							dictionary[text].Audience.Add(userFromRow);
							continue;
						}
						ULS.SendTraceTag(36452383u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetFileExtendedActivities: Unexpected empty activity: {0}", text);
					}
					list.AddRange(dictionary.Values);
				}
			}
			if (sPSqlCommand.ReturnValue != 0)
			{
				ULS.SendTraceTag(33855325u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetFileExtendedActivities: Could not retrieve activities for [SiteId '{0}', Listid '{1}', UserId '{2}'] ErrorCode: '{3}'.", m_site.ID, m_listId, m_userId, sPSqlCommand.ReturnValue);
				throw new SPException($"Unexpected return code while retrieving file extended activities {sPSqlCommand.ReturnValue}.");
			}
			return list;
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(33855326u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetFileExtendedActivities: Unexpected SQL error while retrieving activities for [SiteId '{0}', Listid '{1}', UserId '{2}'] Exception: '{3}'.", m_site.ID, m_listId, m_userId, ex.ToString());
			throw new SPException("Unexpected SQL error while retrieving file extended activities.", ex);
		}
	}

	internal List<SPActivity> GetActivities()
	{
		int num = 0;
		object[] currentRow = null;
		bool doneWithActivitiesScan = false;
		List<SPActivity> currentActivities = new List<SPActivity>();
		while (num < m_fetchLimit && !doneWithActivitiesScan)
		{
			if (currentRow != null)
			{
				SPActivityToken token = new SPActivity(currentRow).Token;
				m_activityTimeStart = token.ActivityTimeStart;
				m_activityIdStart = (long)token.ActivityIdStart;
				currentRow = null;
			}
			num = GetActivitiesInternal(ref currentActivities, ref currentRow, ref doneWithActivitiesScan, m_fetchLimit - num);
		}
		return currentActivities;
	}

	internal static List<SPActivityType> GetActivityTypes(SPActivityTypeSQLExternal extActivityTypeSQL)
	{
		List<SPActivityType> list = new List<SPActivityType>();
		foreach (SPActivityTypeSQLExternal value in Enum.GetValues(typeof(SPActivityTypeSQLExternal)))
		{
			if ((extActivityTypeSQL & value) != value)
			{
				continue;
			}
			SPActivityTypeSQLExternal sPActivityTypeSQLExternal2 = value;
			if (sPActivityTypeSQLExternal2 <= SPActivityTypeSQLExternal.AddAtMention && sPActivityTypeSQLExternal2 >= SPActivityTypeSQLExternal.AddComment)
			{
				switch (sPActivityTypeSQLExternal2 - -9223372036854775807L)
				{
				case ~SPActivityTypeSQLExternal.All:
					list.Add(SPActivityType.AddComment);
					break;
				case (SPActivityTypeSQLExternal)1L:
					list.Add(SPActivityType.AddAtMention);
					break;
				}
			}
		}
		return list;
	}

	internal static List<SPActivityType> GetActivityTypes(SPActivityTypeSQLInternal intActivityTypeSQL)
	{
		List<SPActivityType> list = new List<SPActivityType>();
		foreach (SPActivityTypeSQLInternal value in Enum.GetValues(typeof(SPActivityTypeSQLInternal)))
		{
			if ((intActivityTypeSQL & value) != value)
			{
				continue;
			}
			SPActivityTypeSQLInternal sPActivityTypeSQLInternal2 = value;
			if (sPActivityTypeSQLInternal2 <= SPActivityTypeSQLInternal.AddHashtag)
			{
				if (sPActivityTypeSQLInternal2 <= SPActivityTypeSQLInternal.Restore)
				{
					if (sPActivityTypeSQLInternal2 <= SPActivityTypeSQLInternal.Rename)
					{
						if (sPActivityTypeSQLInternal2 < SPActivityTypeSQLInternal.None)
						{
							continue;
						}
						switch (sPActivityTypeSQLInternal2)
						{
						case SPActivityTypeSQLInternal.Add:
							list.Add(SPActivityType.Add);
							continue;
						case SPActivityTypeSQLInternal.Edit:
							list.Add(SPActivityType.Edit);
							continue;
						case SPActivityTypeSQLInternal.DeleteChildItem:
							list.Add(SPActivityType.DeleteChildItem);
							continue;
						case SPActivityTypeSQLInternal.Rename:
							list.Add(SPActivityType.Rename);
							continue;
						case SPActivityTypeSQLInternal.None:
						case SPActivityTypeSQLInternal.Add | SPActivityTypeSQLInternal.Edit:
						case SPActivityTypeSQLInternal.Add | SPActivityTypeSQLInternal.DeleteChildItem:
						case SPActivityTypeSQLInternal.Edit | SPActivityTypeSQLInternal.DeleteChildItem:
						case SPActivityTypeSQLInternal.Add | SPActivityTypeSQLInternal.Edit | SPActivityTypeSQLInternal.DeleteChildItem:
							continue;
						}
					}
					switch (sPActivityTypeSQLInternal2)
					{
					case SPActivityTypeSQLInternal.ChangeVersion:
						list.Add(SPActivityType.ChangeVersion);
						break;
					case SPActivityTypeSQLInternal.Restore:
						list.Add(SPActivityType.Restore);
						break;
					}
				}
				else
				{
					switch (sPActivityTypeSQLInternal2)
					{
					case SPActivityTypeSQLInternal.MoveAwayChild:
						list.Add(SPActivityType.MoveAwayChild);
						break;
					case SPActivityTypeSQLInternal.MoveInto:
						list.Add(SPActivityType.MoveInto);
						break;
					case SPActivityTypeSQLInternal.AddHashtag:
						list.Add(SPActivityType.AddHashtag);
						break;
					}
				}
			}
			else
			{
				switch (sPActivityTypeSQLInternal2)
				{
				case SPActivityTypeSQLInternal.DeleteHashtag:
					list.Add(SPActivityType.DeleteHashtag);
					break;
				case SPActivityTypeSQLInternal.AddCommentOnItem:
					list.Add(SPActivityType.AddCommentOnItem);
					break;
				case SPActivityTypeSQLInternal.Share:
					list.Add(SPActivityType.Share);
					break;
				case SPActivityTypeSQLInternal.Checkin:
					list.Add(SPActivityType.Checkin);
					break;
				case SPActivityTypeSQLInternal.Checkout:
					list.Add(SPActivityType.Checkout);
					break;
				case SPActivityTypeSQLInternal.DiscardCheckout:
					list.Add(SPActivityType.DiscardCheckout);
					break;
				}
			}
		}
		return list;
	}

	internal static long ConvertToInternalSQLActivityType(SPActivityType activityType)
	{
		return activityType switch
		{
			SPActivityType.Add => 1L, 
			SPActivityType.Edit => 2L, 
			SPActivityType.DeleteChildItem => 4L, 
			SPActivityType.Rename => 8L, 
			SPActivityType.ChangeVersion => 16L, 
			SPActivityType.Restore => 32L, 
			SPActivityType.MoveAwayChild => 64L, 
			SPActivityType.MoveInto => 128L, 
			SPActivityType.AddHashtag => 256L, 
			SPActivityType.DeleteHashtag => 512L, 
			SPActivityType.Share => 1024L, 
			SPActivityType.AddCommentOnItem => 2048L, 
			SPActivityType.Checkin => 4096L, 
			SPActivityType.Checkout => 8192L, 
			SPActivityType.DiscardCheckout => 16384L, 
			_ => throw new NotSupportedException(), 
		};
	}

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
					num |= 1;
					break;
				case SPActivityType.Edit:
					num |= 2;
					break;
				case SPActivityType.DeleteChildItem:
					num |= 4;
					break;
				case SPActivityType.Rename:
					num |= 8;
					break;
				case SPActivityType.ChangeVersion:
					num |= 0x10;
					break;
				case SPActivityType.AddHashtag:
					num |= 0x100;
					break;
				case SPActivityType.DeleteHashtag:
					num |= 0x200;
					break;
				case SPActivityType.Share:
					num |= 0x400;
					break;
				case SPActivityType.AddCommentOnItem:
					num |= 0x800;
					break;
				case SPActivityType.Checkin:
					num |= 0x1000;
					break;
				case SPActivityType.Checkout:
					num |= 0x2000;
					break;
				case SPActivityType.DiscardCheckout:
					num |= 0x4000;
					break;
				}
			}
		}
		if (num == 0)
		{
			throw new NotSupportedException();
		}
		return num;
	}

	internal static long ConvertToExternalSQLActivityType(SPActivityType activityType)
	{
		return activityType switch
		{
			SPActivityType.AddComment => -9223372036854775807L, 
			SPActivityType.AddAtMention => -9223372036854775806L, 
			_ => throw new NotSupportedException(), 
		};
	}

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
		if (num == 0)
		{
			throw new NotSupportedException();
		}
		return num;
	}

	private void AddActivityInternal(SPActivityClient clientActivity, long activityTypeSQL, SPActivityObjectTypeSQL activityObjectTypeSQL, byte[] activityPropBytes, string contentText, out DateTime activityTime, out long activityId)
	{
		activityId = -1L;
		activityTime = DateTime.UtcNow;
		int num = 0;
		if (!m_site.ContentDatabase.SupportsActivities)
		{
			throw new NotSupportedException();
		}
		try
		{
			SqlParameter NewActivityId = null;
			SqlParameter Time = null;
			SPSqlCommand sPSqlCommand;
			if (m_site.ContentDatabase.SupportsActivitiesPeople)
			{
				Guid? siteId = m_site.ID;
				Guid? webId = ((m_web != null) ? new Guid?(m_web.ID) : ((Guid?)null));
				Guid? listId = ((m_listId != Guid.Empty) ? new Guid?(m_listId) : ((Guid?)null));
				int? itemId = ((m_itemId > 0) ? new int?(m_itemId) : ((int?)null));
				Guid? docId = ((m_uniqueId != Guid.Empty) ? new Guid?(m_uniqueId) : ((Guid?)null));
				long? type = activityTypeSQL;
				int? objectType = (int)activityObjectTypeSQL;
				string fullUrl = m_fullUrl;
				int? userId = ((m_userId != 0) ? new int?(m_userId) : ((int?)null));
				int? uIVersion = ((m_uiVersion != DefaultVersion) ? new int?(m_uiVersion) : ((int?)null));
				DateTime? externalTime = clientActivity.ExternalTime;
				int? @int = ((clientActivity.Int0 != DefaultSubType) ? new int?(clientActivity.Int0) : ((int?)null));
				string text = clientActivity.Text0;
				Guid? deliveryId = clientActivity.DeliveryId;
				string contentId = clientActivity.ContentId;
				bool? clientStoreFlag = clientActivity.StoreFlag;
				string people = clientActivity.People;
				string navigationId = clientActivity.NavigationId;
				string url = null;
				sPSqlCommand = SPStoredProceduresContent.proc_LogActivityEx(siteId, webId, listId, itemId, docId, type, objectType, fullUrl, userId, uIVersion, out Time, externalTime, null, activityPropBytes, @int, text, contentText, null, deliveryId, contentId, clientStoreFlag, null, null, null, people, EnableActivities, navigationId, out NewActivityId, url, out var ArrayOfActivitiesPeople, clientActivity.CommentId, null, null);
				PopulateActivitiesPeopleUserIds(clientActivity.Audience, ref ArrayOfActivitiesPeople);
			}
			else
			{
				SqlParameter EditCoalescedTime = null;
				SqlParameter bIsEditCoalesced = null;
				Guid? siteId2 = m_site.ID;
				Guid? webId2 = ((m_web != null) ? new Guid?(m_web.ID) : ((Guid?)null));
				Guid? listId2 = ((m_listId != Guid.Empty) ? new Guid?(m_listId) : ((Guid?)null));
				int? itemId2 = ((m_itemId > 0) ? new int?(m_itemId) : ((int?)null));
				Guid? docId2 = ((m_uniqueId != Guid.Empty) ? new Guid?(m_uniqueId) : ((Guid?)null));
				long? type2 = activityTypeSQL;
				int? objectType2 = (int)activityObjectTypeSQL;
				string fullUrl2 = m_fullUrl;
				int? userId2 = ((m_userId != 0) ? new int?(m_userId) : ((int?)null));
				int? uIVersion2 = ((m_uiVersion != DefaultVersion) ? new int?(m_uiVersion) : ((int?)null));
				DateTime? externalTime2 = clientActivity.ExternalTime;
				int? int2 = ((clientActivity.Int0 != DefaultSubType) ? new int?(clientActivity.Int0) : ((int?)null));
				Guid? deliveryId2 = clientActivity.DeliveryId;
				string contentId2 = clientActivity.ContentId;
				bool? clientStoreFlag2 = clientActivity.StoreFlag;
				string people2 = clientActivity.People;
				string navigationId2 = clientActivity.NavigationId;
				string url2 = null;
				sPSqlCommand = SPStoredProceduresContent.proc_LogActivity(siteId2, webId2, listId2, itemId2, docId2, type2, objectType2, fullUrl2, userId2, uIVersion2, out Time, externalTime2, null, activityPropBytes, int2, null, contentText, null, deliveryId2, contentId2, clientStoreFlag2, null, null, null, people2, EnableActivities, navigationId2, out NewActivityId, url2, out EditCoalescedTime, out bIsEditCoalesced, clientActivity.CommentId, null, null);
			}
			using (sPSqlCommand)
			{
				if (!m_site.ContentDatabase.SupportsOutputNewActivity)
				{
					sPSqlCommand.Parameters["@Time"].Value = DBNull.Value;
					sPSqlCommand.Parameters["@Time"].Direction = ParameterDirection.Input;
					if (sPSqlCommand.Parameters.Contains("@NewActivityId"))
					{
						sPSqlCommand.Parameters.RemoveAt("@NewActivityId");
					}
				}
				if (!m_site.ContentDatabase.SupportsNavigationIDInActivities && sPSqlCommand.Parameters.Contains("@NavigationId"))
				{
					sPSqlCommand.Parameters.RemoveAt("@NavigationId");
				}
				if (!m_site.ContentDatabase.SupportsAddUrlColumnToActivities && sPSqlCommand.Parameters.Contains("@Url0"))
				{
					sPSqlCommand.Parameters.RemoveAt("@Url0");
				}
				if (!m_site.ContentDatabase.SupportsActivitiesPeople && !m_site.ContentDatabase.SupportsOutputActivitiesProperties)
				{
					if (sPSqlCommand.Parameters.Contains("@EditCoalescedTime"))
					{
						sPSqlCommand.Parameters.RemoveAt("@EditCoalescedTime");
					}
					if (sPSqlCommand.Parameters.Contains("@bIsEditCoalesced"))
					{
						sPSqlCommand.Parameters.RemoveAt("@bIsEditCoalesced");
					}
				}
				if (!m_site.ContentDatabase.SupportsComments && sPSqlCommand.Parameters.Contains("@CommentId"))
				{
					sPSqlCommand.Parameters.RemoveAt("@CommentId");
				}
				if (!m_site.ContentDatabase.SupportsAttributionForMultiAuthEditActivity)
				{
					if (sPSqlCommand.Parameters.Contains("@CoalesceRollingWindowInterval"))
					{
						sPSqlCommand.Parameters.RemoveAt("@CoalesceRollingWindowInterval");
					}
					if (sPSqlCommand.Parameters.Contains("@CoalesceFixedWindowInterval"))
					{
						sPSqlCommand.Parameters.RemoveAt("@CoalesceFixedWindowInterval");
					}
				}
				SqlSession sqlSession = m_site.ContentDatabase.SqlSession;
				sqlSession.ExecuteNonQuery(sPSqlCommand);
				num = sPSqlCommand.ReturnValue;
				if (num != 0)
				{
					int num2 = num;
					if (num2 == 183)
					{
						ULS.SendTraceTag(22098202u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "AddActivityInternal: Duplicate activity is attempted to be inserted. Skipped insertion.");
						throw new SPDuplicateActivityException();
					}
					ULS.SendTraceTag(22098203u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "AddActivityInternal: Could not insert activity for [DocId='{0}', UserId='{1}', Site='{2}']: [returnValue={3}].", m_uniqueId, m_userId, m_site.ID, num);
					throw new SPException("Unexpected error while inserting activity.");
				}
				if (NewActivityId.Value == DBNull.Value)
				{
					throw new NotSupportedException("Invalid value on insert: activityId");
				}
				activityId = (long)NewActivityId.Value;
				activityTime = DateTime.SpecifyKind((DateTime)Time.Value, DateTimeKind.Utc);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(20300747u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "AddActivityInternal: Could not insert activity for [DocId='{0}', UserId='{1}', Site='{2}']: [returnValue={3}]. Exception: '{4}'.", m_uniqueId, m_userId, m_site.ID, num, ex.ToString());
			throw new SPException("Encountered Unexpected SqlException while inserting activity.");
		}
	}

	private int GetActivitiesInternal(ref List<SPActivity> currentActivities, ref object[] currentRow, ref bool doneWithActivitiesScan, long maxCount = 0L)
	{
		SqlSession sqlSession = m_site.ContentDatabase.SqlSession;
		if (!m_site.ContentDatabase.SupportsActivities)
		{
			throw new NotSupportedException();
		}
		try
		{
			SPSqlCommand sPSqlCommand = null;
			SPStoredProceduresContent.tvpArrayOfDocVersions DocVersions = default(SPStoredProceduresContent.tvpArrayOfDocVersions);
			sPSqlCommand = ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport) && m_site.ContentDatabase.SupportsQueryActivities) ? SPStoredProceduresContent.proc_GetActivitiesV2(m_site.ID, (m_web != null) ? new Guid?(m_web.ID) : ((Guid?)null), (m_listId != Guid.Empty) ? new Guid?(m_listId) : ((Guid?)null), (m_itemId > 0) ? new int?(m_itemId) : ((int?)null), out DocVersions, (m_userId != 0) ? new int?(m_userId) : ((int?)null), (m_activityTimeStart != InvalidActivityTime) ? new DateTime?(m_activityTimeStart) : ((DateTime?)null), (m_activityTimeEnd != InvalidActivityTime) ? new DateTime?(m_activityTimeEnd) : ((DateTime?)null), m_bIsAscending, (m_activityIdStart != InvalidActivityId) ? new long?(m_activityIdStart) : ((long?)null), (m_activityIdEnd != InvalidActivityId) ? new long?(m_activityIdEnd) : ((long?)null), (long)m_activityTypeMaskSQLInternal, (long)m_activityTypeMaskSQLExternal, (int)m_objectTypeMaskSQL, m_fetchLimit, ScanLimit: m_maxRowsToScan, bRecursiveAll: m_bRecursiveAll, PathLike: m_pathLike) : SPStoredProceduresContent.proc_GetActivities(m_site.ID, (m_web != null) ? new Guid?(m_web.ID) : ((Guid?)null), (m_listId != Guid.Empty) ? new Guid?(m_listId) : ((Guid?)null), (m_itemId > 0) ? new int?(m_itemId) : ((int?)null), out DocVersions, (m_userId != 0) ? new int?(m_userId) : ((int?)null), (m_activityTimeStart != InvalidActivityTime) ? new DateTime?(m_activityTimeStart) : ((DateTime?)null), (m_activityIdStart != InvalidActivityId) ? new long?(m_activityIdStart) : ((long?)null), (long)m_activityTypeMaskSQLInternal, (long)m_activityTypeMaskSQLExternal, (int)m_objectTypeMaskSQL, m_fetchLimit, m_bRecursiveAll, m_pathLike, EnableActivities));
			using (sPSqlCommand)
			{
				_ = sPSqlCommand.Parameters;
				PopulateDocVersionsForSQL(m_docVersions, ref DocVersions);
				if (!m_site.ContentDatabase.SupportsScanLimitActivities && sPSqlCommand.Parameters.Contains("@ScanLimit"))
				{
					sPSqlCommand.Parameters.RemoveAt("@ScanLimit");
				}
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, retryForDeadLock: true))
				{
					if (currentActivities == null)
					{
						currentActivities = new List<SPActivity>();
					}
					int num = 0;
					bool flag = true;
					Dictionary<string, SPActivity> dictionary = new Dictionary<string, SPActivity>();
					if (sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							object[] array = (currentRow = new object[sqlDataReader.FieldCount]);
							sqlDataReader.GetValues(array);
							bool flag2 = IsFolderFilesDeletionActivity(array);
							if (flag2 && (!flag2 || TrimForFolderFilesDeletion(array)))
							{
								continue;
							}
							ProcessUrlForMoveActivities(array);
							SPActivity sPActivity = new SPActivity(array);
							sPActivity.SupportsUserInfoFields = m_site.ContentDatabase.SupportsActivitiesUserInfoFields;
							sPActivity.SupportsNavigationId = m_site.ContentDatabase.SupportsNavigationIDInActivities;
							sPActivity.SupportsUrl0 = m_site.ContentDatabase.SupportsAddUrlColumnToActivities;
							sPActivity.SupportsScanLimit = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport) && m_site.ContentDatabase.SupportsScanLimitActivities;
							if (sPActivity.ScanLimitReached)
							{
								ScanLimitToken = sPActivity.Token;
								if (!sPActivity.WhereClause)
								{
									continue;
								}
							}
							if (m_site.ContentDatabase.SupportsActivitiesPeople)
							{
								dictionary.Add(sPActivity.Token.ToString(), sPActivity);
							}
							else
							{
								currentActivities.Add(sPActivity);
							}
							num++;
							if (maxCount > 0 && num >= maxCount)
							{
								flag = false;
								break;
							}
						}
					}
					if (m_site.ContentDatabase.SupportsActivitiesPeople && sqlDataReader.NextResult())
					{
						while (sqlDataReader.Read())
						{
							object[] array2 = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array2);
							SPActivityUser userFromRow = GetUserFromRow(array2);
							string key = new SPActivityToken(userFromRow.ActivityTime, userFromRow.ActivityId).ToString();
							dictionary[key].Audience.Add(userFromRow);
						}
						currentActivities.AddRange(dictionary.Values);
					}
					if (flag)
					{
						doneWithActivitiesScan = true;
					}
				}
				switch (sPSqlCommand.ReturnValue)
				{
				case 1168:
					if (m_activityIdStart == InvalidActivityId)
					{
						ULS.SendTraceTag(24135578u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "GetActivitiesInternal: No entries in the table for [SiteId '{0}', ListId '{1}', ItemId '{2}'].", m_site.ID, m_listId, m_itemId);
						break;
					}
					ULS.SendTraceTag(23078428u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetActivitiesInternal: Could not obtain start token for activities retrieval for [SiteId '{0}', ListId '{1}', ItemId '{2}', UserId '{3}', StartTime '{4}', StartId '{5}'].", m_site.ID, m_listId, m_itemId, m_userId, m_activityTimeStart, m_activityIdStart);
					throw new SPException("Could not obtain start token while retrieving activities.");
				default:
					ULS.SendTraceTag(20300749u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivitiesInternal: Could not retrieve activities for [SiteId '{0}', Listid '{1}', ItemId '{2}', UserId '{3}', IntTypeMask '{4}', ExtTypeMask '{5}', ObjectTypeMask '{6}'] ErrorCode: '{7}'.", m_site.ID, m_listId, m_itemId, m_userId, m_activityTypeMaskSQLInternal, m_activityTypeMaskSQLExternal, m_objectTypeMaskSQL, sPSqlCommand.ReturnValue);
					throw new SPException("Unexpected return code while retrieving activities.");
				case 0:
					break;
				}
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(23078429u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetActivitiesInternal: Unexpected SQL error while retrieving activities for [SiteId '{0}', Listid '{1}', ItemId '{2}', UserId '{3}', IntTypeMask '{4}', ExtTypeMask '{5}', ObjectTypeMask '{6}'] Exception: '{7}'.", m_site.ID, m_listId, m_itemId, m_userId, m_activityTypeMaskSQLInternal, m_activityTypeMaskSQLExternal, m_objectTypeMaskSQL, ex.ToString());
			throw new SPException($"Unexpected SQL error while retrieving activities. {ex}");
		}
		if (currentActivities != null)
		{
			return currentActivities.Count;
		}
		throw new ArgumentException("Invalid argument: activities");
	}

	private SPActivityUser GetUserFromRow(object[] row)
	{
		SPActivityUser sPActivityUser = new SPActivityUser();
		object obj = row[0];
		sPActivityUser.SiteId = ((obj is DBNull) ? Guid.Empty : ((Guid)obj));
		obj = row[1];
		sPActivityUser.ActivityId = ((obj is DBNull) ? InvalidActivityId : ((long)obj));
		sPActivityUser.ActivityTime = DateTime.SpecifyKind((DateTime)row[2], DateTimeKind.Utc);
		sPActivityUser.PeopleType = (SPActivityPeopleTypeSQL)row[3];
		sPActivityUser.UserId = (int)row[4];
		obj = row[10];
		sPActivityUser.IdText = ((obj is DBNull) ? null : (obj as string));
		sPActivityUser.IdType = (SPActivityPeopleIdTypeSQL)row[11];
		obj = row[5];
		sPActivityUser.EmailInternal = ((obj is DBNull) ? null : (obj as string));
		obj = row[6];
		sPActivityUser.TitleInternal = ((obj is DBNull) ? null : (obj as string));
		obj = row[7];
		sPActivityUser.LoginNameInternal = ((obj is DBNull) ? null : (obj as string));
		obj = row[8];
		sPActivityUser.IsActiveInternal = !(obj is DBNull) && Convert.ToBoolean(obj);
		obj = row[9];
		sPActivityUser.IsDeleted = !(obj is DBNull) && Convert.ToBoolean(obj);
		return sPActivityUser;
	}

	private bool TrimForFolderFilesDeletion(object[] row)
	{
		if (m_web == null || m_site == null)
		{
			return true;
		}
		object obj = row[17];
		if (obj == null || obj is DBNull)
		{
			return true;
		}
		return !CurrentUserHasPermissions(obj);
	}

	private void ProcessUrlForMoveActivities(object[] row)
	{
		SPActivityTypeSQLInternal sPActivityTypeSQLInternal = (SPActivityTypeSQLInternal)row[8];
		if (sPActivityTypeSQLInternal.HasFlag(SPActivityTypeSQLInternal.MoveAwayChild) || sPActivityTypeSQLInternal.HasFlag(SPActivityTypeSQLInternal.MoveInto))
		{
			object obj = row[17];
			if (!(obj is DBNull) && !CurrentUserHasPermissions((byte[])obj))
			{
				row[30] = DBNull.Value;
			}
		}
	}

	private bool CurrentUserHasPermissions(object acl)
	{
		SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.EditListItems | SPBasePermissions.OpenItems;
		SPBasePermissions effectiveRightsForAcl = m_site.GetEffectiveRightsForAcl(new SPReusableAcl(0uL, acl), m_web);
		return (effectiveRightsForAcl & sPBasePermissions) != 0;
	}

	private static bool IsFolderFilesDeletionActivity(object[] row)
	{
		SPActivityObjectTypeSQL sPActivityObjectTypeSQL = (SPActivityObjectTypeSQL)row[9];
		SPActivityTypeSQLInternal sPActivityTypeSQLInternal = (SPActivityTypeSQLInternal)row[8];
		bool flag = sPActivityObjectTypeSQL.HasFlag(SPActivityObjectTypeSQL.Folder);
		bool result = sPActivityTypeSQLInternal.HasFlag(SPActivityTypeSQLInternal.DeleteChildItem);
		if (flag)
		{
			return result;
		}
		return false;
	}

	private void PopulateDocVersionsForSQL(Dictionary<Guid, int> docVersions, ref SPStoredProceduresContent.tvpArrayOfDocVersions tvpArrayOfDocVersions)
	{
		if (m_docVersions == null)
		{
			return;
		}
		foreach (KeyValuePair<Guid, int> docVersion in docVersions)
		{
			Guid key = docVersion.Key;
			int? uIVersion = ((docVersion.Value == DefaultVersion) ? ((int?)null) : new int?(docVersion.Value));
			tvpArrayOfDocVersions.Add(key, uIVersion);
		}
	}

	private void PopulateActivitiesPeopleUserIds(List<SPActivityUser> recipients, ref SPStoredProceduresContent.tvpArrayOfActivitiesPeople tvpArrayOfActivitiesPeople)
	{
		if (recipients == null)
		{
			return;
		}
		int num = -1;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SPActivityUser recipient in recipients)
		{
			if (recipient.IdType == SPActivityPeopleIdTypeSQL.UserInfoTable)
			{
				if (hashSet.Add(recipient.UserId))
				{
					tvpArrayOfActivitiesPeople.Add((int)recipient.PeopleType, (int)recipient.IdType, recipient.UserId, null);
				}
			}
			else
			{
				tvpArrayOfActivitiesPeople.Add((int)recipient.PeopleType, (int)recipient.IdType, num--, recipient.IdText);
			}
		}
	}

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
		int val = Math.Min(query.PageSize, 2000);
		val = Math.Max(val, 1000);
		int value = val + 1;
		bool flag = false;
		long? num = null;
		DateTime? activityTimeInit = null;
		if (!string.IsNullOrWhiteSpace(query.SkipToken))
		{
			SPActivityToken sPActivityToken = new SPActivityToken(query.SkipToken);
			if (sPActivityToken != null)
			{
				num = (long)sPActivityToken.ActivityIdStart;
				activityTimeInit = sPActivityToken.ActivityTimeStart;
			}
		}
		List<ActivityExportImportData> list = new List<ActivityExportImportData>();
		Dictionary<string, ActivityExportImportData> dictionary = new Dictionary<string, ActivityExportImportData>();
		try
		{
			Guid? siteId = web.Site.ID;
			Guid? docId = query.DocId;
			int? pageSize = value;
			long? activityIdInit = num;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ExportDocActivities(siteId, docId, pageSize, activityTimeInit, activityIdInit);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				if (dictionary.Count >= val)
				{
					flag = true;
					break;
				}
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				ActivityExportImportData activityExportImportData = ConvertRowToActivityExportImportData(array);
				string key = activityExportImportData.Token.ToString();
				dictionary.Add(key, activityExportImportData);
			}
			if (sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					object[] array2 = new object[sqlDataReader.FieldCount];
					sqlDataReader.GetValues(array2);
					ActivityPeopleExportImportData activityPeopleExportImportData = ConvertRowToActivityPeopleExportImportData(array2);
					string key = new SPActivityToken(activityPeopleExportImportData.ActivityTime, activityPeopleExportImportData.ActivityId).ToString();
					if (dictionary[key].Audience == null)
					{
						dictionary[key].Audience = new List<ActivityPeopleExportImportData>();
					}
					dictionary[key].Audience.Add(activityPeopleExportImportData);
				}
			}
			list.AddRange(dictionary.Values);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34964241u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ExportActivities: SiteId {0}. DocId {1}. Exception: {2}.", web.Site.ID, query.DocId, ex);
			throw;
		}
		string skipToken = null;
		if (flag)
		{
			ActivityExportImportData activityExportImportData2 = list.Last();
			SPActivityToken sPActivityToken2 = new SPActivityToken(activityExportImportData2.Time, activityExportImportData2.Id);
			skipToken = sPActivityToken2.ToString();
		}
		return new ActivityExportQueryResult(list, skipToken);
	}

	private static ActivityExportImportData ConvertRowToActivityExportImportData(object[] row)
	{
		ActivityExportImportData activityExportImportData = new ActivityExportImportData();
		activityExportImportData.Id = (long)row[0];
		object obj = row[1];
		activityExportImportData.UIVersion = ((obj is DBNull) ? ((int?)null) : ((int?)obj));
		obj = row[2];
		activityExportImportData.Level = ((obj is DBNull) ? ((byte?)null) : ((byte?)obj));
		activityExportImportData.UserId = (int)row[3];
		activityExportImportData.Type = (long)row[4];
		activityExportImportData.ObjectType = (int)row[5];
		activityExportImportData.Time = DateTime.SpecifyKind((DateTime)row[6], DateTimeKind.Utc);
		obj = row[7];
		activityExportImportData.ActivityProperties = ((obj is DBNull) ? null : Encoding.UTF8.GetString((byte[])obj));
		obj = row[8];
		activityExportImportData.Int0 = ((obj is DBNull) ? ((int?)null) : ((int?)obj));
		obj = row[9];
		activityExportImportData.Text0 = ((obj is DBNull) ? null : (obj as string));
		obj = row[10];
		activityExportImportData.ContentText0 = ((obj is DBNull) ? null : (obj as string));
		obj = row[11];
		activityExportImportData.ContentBin0 = ((obj is DBNull) ? null : Encoding.UTF8.GetString((byte[])obj));
		obj = row[12];
		activityExportImportData.Time1 = ((obj is DBNull) ? ((DateTime?)null) : new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc)));
		obj = row[13];
		activityExportImportData.ClientContentId = ((obj is DBNull) ? null : (obj as string));
		obj = row[14];
		activityExportImportData.AppId = ((obj is DBNull) ? ((int?)null) : ((int?)obj));
		obj = row[15];
		activityExportImportData.People = ((obj is DBNull) ? null : (obj as string));
		obj = row[16];
		activityExportImportData.ParentTime = ((obj is DBNull) ? ((DateTime?)null) : new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc)));
		obj = row[17];
		activityExportImportData.ParentId = ((obj is DBNull) ? ((long?)null) : ((long?)obj));
		obj = row[18];
		activityExportImportData.Size = ((obj is DBNull) ? ((long?)null) : ((long?)obj));
		obj = row[19];
		activityExportImportData.NavigationId = ((obj is DBNull) ? null : (obj as string));
		obj = row[20];
		activityExportImportData.Url0 = ((obj is DBNull) ? null : (obj as string));
		obj = row[21];
		activityExportImportData.CommentId = ((obj is DBNull) ? ((int?)null) : ((int?)obj));
		return activityExportImportData;
	}

	private static ActivityPeopleExportImportData ConvertRowToActivityPeopleExportImportData(object[] row)
	{
		ActivityPeopleExportImportData activityPeopleExportImportData = new ActivityPeopleExportImportData();
		object obj = row[0];
		activityPeopleExportImportData.ActivityId = ((obj is DBNull) ? InvalidActivityId : ((long)obj));
		activityPeopleExportImportData.ActivityTime = DateTime.SpecifyKind((DateTime)row[1], DateTimeKind.Utc);
		activityPeopleExportImportData.PeopleType = (int)row[2];
		activityPeopleExportImportData.UserId = (int)row[3];
		obj = row[4];
		activityPeopleExportImportData.IdText = ((obj is DBNull) ? null : (obj as string));
		activityPeopleExportImportData.IdType = (int)row[5];
		return activityPeopleExportImportData;
	}

	internal static void ImportActivities(SPListItem item, List<ActivityExportImportData> activitiesData, bool bDeleteBeforeImport = false)
	{
		SPSite sPSite = item?.Web.Site;
		if (!sPSite.ContentDatabase.SupportsActivitiesImportExport)
		{
			throw new NotSupportedException();
		}
		try
		{
			int num = 0;
			SPStoredProceduresContent.tvpImportActivities Activities;
			SPStoredProceduresContent.tvpImportActivitiesPeople ActivitiesPeople;
			SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ImportDocActivities(sPSite.ID, item.UniqueId, out Activities, out ActivitiesPeople, bDeleteBeforeImport);
			PopulateTvpImportActivities(item, activitiesData, ref Activities, ref ActivitiesPeople);
			using (sPSqlCommand)
			{
				SqlSession sqlSession = sPSite.ContentDatabase.SqlSession;
				sqlSession.ExecuteNonQuery(sPSqlCommand);
				num = sPSqlCommand.ReturnValue;
				if (num != 0)
				{
					ULS.SendTraceTag(34964243u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ImportActivities: Could not import activities [returnValue={0}].", num);
					throw new SPException("Unexpected error while importing activities.");
				}
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(34964244u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "ImportActivities Failed. Exception: {0}", ex.ToString());
			throw new SPException("Encountered Unexpected SqlException while importing activities.");
		}
	}

	private static void PopulateTvpImportActivities(SPListItem item, List<ActivityExportImportData> activities, ref SPStoredProceduresContent.tvpImportActivities tvpImportActivities, ref SPStoredProceduresContent.tvpImportActivitiesPeople tvpImportActivitiesPeople)
	{
		if (activities == null || item == null)
		{
			return;
		}
		foreach (ActivityExportImportData activity in activities)
		{
			try
			{
				tvpImportActivities.Add(activity.Id, item.Web.Site.ID, item.Web.ID, item.ParentList.ID, item.ID, item.UniqueId, (activity.UIVersion != DefaultVersion) ? activity.UIVersion : ((int?)null), activity.Level, activity.UserId, activity.Type, activity.ObjectType, activity.Time, ActivityUtils.GetServerRelativeUrl(item.Web, item.Url), (activity.ActivityProperties != null) ? Convert.FromBase64String(activity.ActivityProperties) : null, activity.Int0, activity.Text0, activity.ContentText0, (activity.ContentBin0 != null) ? Convert.FromBase64String(activity.ContentBin0) : null, activity.Time1, activity.ParentTime, activity.ParentId, activity.AppId, activity.People, activity.NavigationId, activity.Url0, activity.CommentId);
				if (activity.Audience != null && activity.Audience.Count > 0)
				{
					PopulateTvpImportActivitiesPeople(item, activity.Audience, ref tvpImportActivitiesPeople);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34964245u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "tvpImportActivities.Add Failed. Exception: {0}", ex.ToString());
			}
		}
	}

	private static void PopulateTvpImportActivitiesPeople(SPListItem item, List<ActivityPeopleExportImportData> activitiesPeople, ref SPStoredProceduresContent.tvpImportActivitiesPeople tvpImportActivitiesPeople)
	{
		if (item == null || activitiesPeople == null)
		{
			return;
		}
		foreach (ActivityPeopleExportImportData activitiesPerson in activitiesPeople)
		{
			try
			{
				tvpImportActivitiesPeople.Add(activitiesPerson.ActivityId, item.Web.Site.ID, activitiesPerson.ActivityTime, activitiesPerson.PeopleType, activitiesPerson.IdType, activitiesPerson.UserId, activitiesPerson.IdText);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34964246u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "tvpImportActivitiesPeople.Add Failed. Exception: {0}", ex.ToString());
			}
		}
	}
}
