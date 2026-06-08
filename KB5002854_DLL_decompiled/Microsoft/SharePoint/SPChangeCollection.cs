using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Internal.Activities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeCollection", ServerTypeId = "{2ba7a459-eeda-42d0-90e2-fad3487ad0d3}", CollectionChildItemType = typeof(SPChange), SampleUrl = "{apiroot}/web/getchanges({changequery})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeCollection : SPBaseCollection
{
	public enum CollectionScope
	{
		ContentDB,
		Site,
		Web,
		List
	}

	internal enum ChangeFields
	{
		ChangeTime,
		ChangeNumber,
		SiteId,
		WebId,
		ListId,
		ItemId,
		DocId,
		Guid0,
		Int0,
		ContentTypeId,
		FullUrl,
		ChangeType,
		ObjectType,
		LastModifiedTime,
		Int1,
		DocClientId,
		Guid1,
		TinyInt0,
		ModifiedBy,
		CorrelationId,
		Text0,
		OriginatorId,
		Acl,
		EditorEmailHint,
		EditorLoginName,
		ItemName,
		Int2,
		ModifiedById
	}

	[Flags]
	internal enum SPChangeObjectType
	{
		Item = 1,
		List = 2,
		Web = 4,
		Site = 8,
		File = 0x10,
		Folder = 0x20,
		Alert = 0x40,
		User = 0x80,
		Group = 0x100,
		ContentType = 0x200,
		Field = 0x400,
		SecurityPolicy = 0x800,
		View = 0x1000,
		FileFragment = 0x2000,
		SecurityPolicyInternal = 0x4000,
		DeletedSite = 0x8000,
		All = 0xFFFF
	}

	[Flags]
	internal enum SPChangeTypeSQL
	{
		Add = 0x1000,
		Modify = 0x2000,
		Delete = 0x4000,
		Rename = 0x8000,
		MoveInto = 0x10000,
		Restore = 0x20000,
		RoleAdd = 0x40000,
		AssignmentAdd = 0x80000,
		SystemModify = 0x100000,
		MemberAdd = 0x200000,
		MemberDelete = 0x400000,
		RoleDelete = 0x800000,
		RoleUpdate = 0x1000000,
		AssignmentDelete = 0x2000000,
		MoveAway = 0x4000000,
		Moves = 0x4010000,
		Navigation = 0x8000000,
		ScopeAdd = 0xC0000,
		ScopeDelete = 0x2800000,
		ListContentTypeAdd = 0x10000000,
		ListContentTypeDelete = 0x20000000,
		Dirty = 0x40000000,
		Activity = int.MinValue,
		All = -4096
	}

	[Flags]
	internal enum SPRoleChangeType
	{
		Normal = 0,
		ReInherit = 1,
		UniqueRoleDefinition = 2,
		UniqueAssignment = 4,
		CopyRoleDefinition = 8,
		CopyAssignment = 0x10
	}

	internal class SPChangeListItemRaw : IListItemRaw
	{
		private int m_itemId = -1;

		private Guid m_uniqueId = Guid.Empty;

		private Guid m_listId = Guid.Empty;

		public int itemId => m_itemId;

		public Guid uniqueId => m_uniqueId;

		public Guid listId => m_listId;

		public SPChangeListItemRaw(object[] row)
		{
			object obj = row[5];
			object obj2 = row[6];
			object obj3 = row[4];
			if (!(obj is DBNull) && !(obj2 is DBNull) && !(obj3 is DBNull))
			{
				m_itemId = (int)obj;
				m_uniqueId = (Guid)obj2;
				m_listId = (Guid)obj3;
			}
		}
	}

	private const int c_objectTypeMaskSecurity = 2432;

	[Obsolete("Use SPChangeQuery.FetchLimit instead, or continue fetching until 0 changes are returned.")]
	public const int CountLimit = 1000;

	internal const int InternalCountLimit = 1000;

	internal const long MaxLimit = 2000L;

	private SPContentDatabase m_db;

	private SPSite m_site;

	private SPWeb m_web;

	private Guid m_listID = Guid.Empty;

	private SPList m_list;

	private CollectionScope m_scope;

	private SPChangeToken m_changeToken;

	private SPChangeToken m_changeTokenEnd;

	private SPChangeToken m_actualChangeTokenEnd;

	private bool m_fIsDirty = true;

	private int m_count;

	private bool m_bOutOfChanges;

	private bool m_bSecurityTrimmed;

	private ArrayList m_rows;

	private object[] m_row;

	private int m_objectTypeMask = 65535;

	private int m_changeTypeMaskSQL = -4096;

	private long m_fetchLimit;

	private SPChangeToken m_firstChangeInDatabase;

	private bool m_ignoreStartTokenNotFoundError;

	private DateTime m_changesReadTime = DateTime.MinValue;

	private int m_itemId;

	private SPListItem m_listItem;

	private string m_pathLike;

	private bool m_bLatestFirst;

	private bool m_bRequireTrimming;

	private bool m_bRecursiveAll;

	private bool m_bTrackChangeTokenFromFuture;

	private Dictionary<Guid, ExtendedItemProperties> m_dictExtendedItemProperties = new Dictionary<Guid, ExtendedItemProperties>();

	private SPList m_optimizedSyncQueryList;

	private bool m_listItemTrimmed;

	private List<Guid> m_processedItems = new List<Guid>();

	private bool m_includeUserInfo;

	private bool m_readOnlyIntent;

	internal SPChangeToken ActualChangeTokenEnd => m_actualChangeTokenEnd;

	internal override bool IsDirty => m_fIsDirty;

	internal CollectionScope Scope => m_scope;

	internal Guid ScopeId => m_scope switch
	{
		CollectionScope.ContentDB => m_db.Id, 
		CollectionScope.Site => m_site.ID, 
		CollectionScope.Web => m_web.ID, 
		CollectionScope.List => m_listID, 
		_ => Guid.Empty, 
	};

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			InitChangeCollection();
			return m_count;
		}
	}

	internal bool RequireSecurityTrim
	{
		get
		{
			return m_bSecurityTrimmed;
		}
		set
		{
			m_bSecurityTrimmed = value;
		}
	}

	public SPChangeToken LastChangeToken
	{
		get
		{
			if (Count == 0)
			{
				return null;
			}
			return this[Count - 1].ChangeToken;
		}
	}

	internal DateTime ChangesReadTime => m_changesReadTime;

	internal SPWeb Web => m_web;

	internal SPList List
	{
		get
		{
			if (m_list == null && m_web != null && m_listID != Guid.Empty)
			{
				m_list = m_web.Lists[m_listID];
			}
			return m_list;
		}
	}

	internal SPListItem ListItem => m_listItem;

	public bool IncludesBeginning
	{
		get
		{
			if (Scope == CollectionScope.ContentDB && Count > 0 && m_firstChangeInDatabase != null)
			{
				return this[0].ChangeToken == m_firstChangeInDatabase;
			}
			return false;
		}
	}

	internal bool IncludeUserInfo
	{
		get
		{
			if (!RequireSecurityTrim)
			{
				return m_includeUserInfo;
			}
			return true;
		}
	}

	public SPChange this[int iIndex]
	{
		get
		{
			InitChangeCollection();
			if (iIndex < 0 || iIndex >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			object[] array = (object[])m_rows[iIndex];
			switch ((int)array[12])
			{
			case 8:
				return new SPChangeSite(this, m_rows, iIndex);
			case 4:
				return new SPChangeWeb(this, m_rows, iIndex);
			case 2:
				return new SPChangeList(this, m_rows, iIndex);
			case 1:
				return new SPChangeItem(this, m_rows, iIndex);
			case 16:
				if (array[5] != DBNull.Value)
				{
					return new SPChangeItem(this, m_rows, iIndex);
				}
				return new SPChangeFile(this, m_rows, iIndex);
			case 32:
				return new SPChangeFolder(this, m_rows, iIndex);
			case 64:
				return new SPChangeAlert(this, m_rows, iIndex);
			case 128:
				return new SPChangeUser(this, m_rows, iIndex);
			case 256:
				return new SPChangeGroup(this, m_rows, iIndex);
			case 512:
				return new SPChangeContentType(this, m_rows, iIndex);
			case 1024:
				return new SPChangeField(this, m_rows, iIndex);
			case 2048:
				return new SPChangeSecurityPolicy(this, m_rows, iIndex);
			case 4096:
				return new SPChangeView(this, m_rows, iIndex);
			case 8192:
				return new SPChangeFileFragment(this, m_rows, iIndex);
			case 16384:
				return new SPChangeSecurityPolicy(this, m_rows, iIndex);
			case 32768:
				return new SPChangeDeletedSite(this, m_rows, iIndex);
			default:
				return new SPChange(this, m_rows, iIndex);
			}
		}
	}

	internal SPChangeCollection(SPSite site, SPChangeQuery query)
	{
		m_site = site;
		m_scope = CollectionScope.Site;
		ConstructChangeCollection(query);
	}

	internal SPChangeCollection(SPWeb web, SPChangeQuery query, bool listItemTrimmed = false)
	{
		m_web = web;
		m_site = web.Site;
		m_scope = CollectionScope.Web;
		m_listItemTrimmed = listItemTrimmed;
		ConstructChangeCollection(query);
	}

	internal SPChangeCollection(SPList list, SPChangeQuery query)
	{
		m_listID = list.ID;
		m_list = list;
		m_web = list.ParentWeb;
		m_site = m_web.Site;
		m_scope = CollectionScope.List;
		ConstructChangeCollection(query);
	}

	internal SPChangeCollection(SPSite site, Guid listID, SPChangeQuery query)
	{
		m_listID = listID;
		m_site = site;
		m_scope = CollectionScope.List;
		ConstructChangeCollection(query);
	}

	internal SPChangeCollection(SPContentDatabase db, SPChangeQuery query)
	{
		m_db = db;
		m_scope = CollectionScope.ContentDB;
		ConstructChangeCollection(query);
	}

	private void ConstructChangeCollection(SPChangeQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		if (query.LatestFirst && m_scope != CollectionScope.List && m_scope != CollectionScope.Web)
		{
			ULS.SendTraceTag(18391388u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPChangeQuery with latestFirst flag not supported on scope {1}", m_scope.ToString(CultureInfo.InvariantCulture));
			throw new NotSupportedException();
		}
		if (query.RequireSecurityTrim && m_scope != CollectionScope.List && m_scope != CollectionScope.Web)
		{
			ULS.SendTraceTag(18391389u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPChangeQuery with RequireSecurityTrim flag not supported on scope {1}", m_scope.ToString(CultureInfo.InvariantCulture));
			throw new NotSupportedException();
		}
		m_changeToken = query.ChangeTokenStart;
		m_changeTokenEnd = query.ChangeTokenEnd;
		m_fetchLimit = query.FetchLimit;
		m_itemId = query.ItemId;
		m_listItem = query.ListItem;
		m_pathLike = query.PathLike;
		m_bLatestFirst = query.LatestFirst;
		m_bRecursiveAll = query.RecursiveAll;
		m_bTrackChangeTokenFromFuture = query.TrackChangeTokenFromFuture;
		m_bRequireTrimming = query.RequireSecurityTrim;
		m_includeUserInfo = query.IncludeUserInfo;
		m_readOnlyIntent = query.ReadOnlyIntent;
		ValidateChangeToken(m_changeToken);
		ValidateChangeToken(m_changeTokenEnd);
		m_objectTypeMask = query.m_objectTypeMask;
		m_changeTypeMaskSQL = query.m_changeTypeMaskSQL;
		m_ignoreStartTokenNotFoundError = query.IgnoreStartTokenNotFoundError;
		if ((m_objectTypeMask & 0x980) != 0)
		{
			if (m_scope == CollectionScope.Site)
			{
				if (!query.IncludeSecurityChangesForRegularUser && !SPUtility.IsUserSiteAdmin(m_site) && !SPUtility.IsCurrentUserPolicySiteAuditor(m_site.WebApplication, m_site.Zone))
				{
					m_objectTypeMask &= -2433;
				}
			}
			else if (m_scope != CollectionScope.ContentDB && !m_web.UserIsSiteAdmin)
			{
				m_objectTypeMask &= -2433;
			}
		}
		if (!query.IncludeInternalSecurityPolicyChanges)
		{
			m_objectTypeMask &= -16385;
		}
		if (query.OptimizedSyncQueryList != null)
		{
			m_optimizedSyncQueryList = query.OptimizedSyncQueryList;
			m_web = query.OptimizedSyncQueryList.ParentWeb;
			m_listID = query.OptimizedSyncQueryList.ID;
		}
		InitChangeCollection();
	}

	private void ValidateChangeToken(SPChangeToken changeToken)
	{
		if (changeToken != null && (changeToken.Scope != Scope || changeToken.ScopeId != ScopeId) && (Scope == CollectionScope.ContentDB || m_site == null || changeToken.Scope != CollectionScope.ContentDB || !(changeToken.ScopeId == m_site.ContentDatabaseId)))
		{
			throw new SPException(SPResource.GetString("ChangeTokenIncorrectScope"), -2130575173);
		}
	}

	private int GetChanges(SPContentDatabase database, long maxCount = 0L)
	{
		SqlSession sqlSession = ((!m_readOnlyIntent) ? database.SqlSession : database.ReadOnlyIntentSqlSession);
		IListItemsProcessor listItemsProcessor = null;
		if (!database.SupportsItemLevelChangeLogQuery && (!string.IsNullOrEmpty(m_pathLike) || m_itemId > 0))
		{
			throw new NotSupportedException();
		}
		bool flag = (m_bSecurityTrimmed = m_bRequireTrimming && ((m_scope == CollectionScope.List && !string.IsNullOrEmpty(m_pathLike)) || m_scope == CollectionScope.Web));
		if (flag)
		{
			listItemsProcessor = CompMgrRoot.CreateInstance("Microsoft.SharePoint.Internal.Activities.ChangeItemsProcessor") as IListItemsProcessor;
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetChanges((m_site == null) ? ((Guid?)null) : new Guid?(m_site.ID), (m_web == null) ? ((Guid?)null) : new Guid?(m_web.ID), (m_listID == Guid.Empty) ? ((Guid?)null) : new Guid?(m_listID), (m_changeToken == null) ? ((DateTime?)null) : ((m_changeToken.ChangeTime == SPChangeToken.InvalidChangeTime) ? ((DateTime?)null) : new DateTime?(m_changeToken.ChangeTime)), (m_changeToken == null) ? ((long?)null) : ((m_changeToken.ChangeNumber == SPChangeToken.InvalidChangeNumber) ? ((long?)null) : new long?(m_changeToken.ChangeNumber)), (m_changeTokenEnd == null) ? ((DateTime?)null) : ((m_changeTokenEnd.ChangeTime == SPChangeToken.InvalidChangeTime) ? ((DateTime?)null) : new DateTime?(m_changeTokenEnd.ChangeTime)), (m_changeTokenEnd == null) ? ((long?)null) : ((m_changeTokenEnd.ChangeNumber == SPChangeToken.InvalidChangeNumber) ? ((long?)null) : new long?(m_changeTokenEnd.ChangeNumber)), m_objectTypeMask, m_changeTypeMaskSQL, IgnoreChangeNumberIfNotFound: m_ignoreStartTokenNotFoundError || (m_bTrackChangeTokenFromFuture && database.SupportsReturningActualChangeNumber), MaxChanges: m_fetchLimit, ItemId: (m_itemId <= 0) ? ((int?)null) : new int?(m_itemId), PathLike: m_pathLike, bReturnAcl: flag, bLatestFirst: m_bLatestFirst, ClearLastWnsMessageSentTime: false, bRecursiveAll: m_bRecursiveAll, bFixTokenValidation: true, bSyncQuery: m_optimizedSyncQueryList != null, bListHasUniquePermissions: m_optimizedSyncQueryList != null && m_optimizedSyncQueryList.HasUniqueRoleAssignments, ListScopeId: (m_optimizedSyncQueryList != null) ? new Guid?(m_optimizedSyncQueryList.SecurableObjectImpl.ScopeId) : ((Guid?)null), bIncludeUserInfo: IncludeUserInfo);
			SqlParameterCollection parameters = sPSqlCommand.Parameters;
			SPContentDatabase sPContentDatabase = ((m_db != null) ? m_db : ((m_site != null) ? m_site.ContentDatabase : null));
			if (!sPContentDatabase.SupportsGetListWnsSubscriptions && parameters.Contains("@ClearLastWnsMessageSentTime"))
			{
				parameters.RemoveAt("@ClearLastWnsMessageSentTime");
			}
			if (!sPContentDatabase.SupportsReturningActualChangeNumber && parameters.Contains("@bFixTokenValidation"))
			{
				parameters.RemoveAt("@bFixTokenValidation");
			}
			if (!sPContentDatabase.SupportsItemLevelChangeLogQuery)
			{
				if (parameters.Contains("@ItemId"))
				{
					parameters.RemoveAt("@ItemId");
				}
				if (parameters.Contains("@PathLike"))
				{
					parameters.RemoveAt("@PathLike");
				}
				if (parameters.Contains("@bReturnAcl"))
				{
					parameters.RemoveAt("@bReturnAcl");
				}
				if (parameters.Contains("@bLatestFirst"))
				{
					parameters.RemoveAt("@bLatestFirst");
				}
				m_bOutOfChanges = true;
			}
			else if (string.IsNullOrEmpty(m_pathLike) && parameters.Contains("@PathLike"))
			{
				parameters.RemoveAt("@PathLike");
			}
			if (!sPContentDatabase.SupportsChangeLogRecursiveAll && parameters.Contains("@bRecursiveAll"))
			{
				parameters.RemoveAt("@bRecursiveAll");
			}
			if (!sPContentDatabase.SupportsSyncOptimizedGetChanges)
			{
				if (parameters.Contains("@bSyncQuery"))
				{
					parameters.RemoveAt("@bSyncQuery");
				}
				if (parameters.Contains("@bListHasUniquePermissions"))
				{
					parameters.RemoveAt("@bListHasUniquePermissions");
				}
				if (parameters.Contains("@ListScopeId"))
				{
					parameters.RemoveAt("@ListScopeId");
				}
			}
			if (!sPContentDatabase.SupportsEventModifiedById && parameters.Contains("@bIncludeUserInfo"))
			{
				parameters.RemoveAt("@bIncludeUserInfo");
			}
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, retryForDeadLock: true);
			if (sqlDataReader.Read())
			{
				DateTime dateTime = sqlDataReader.GetDateTime(0);
				long @int = sqlDataReader.GetInt64(1);
				if (m_rows == null)
				{
					m_changesReadTime = sqlDataReader.GetDateTime(2);
				}
				if (database.SupportsReturnActualChangeTokenForChanges && !sqlDataReader.IsDBNull(3) && !sqlDataReader.IsDBNull(4))
				{
					long int2 = sqlDataReader.GetInt64(3);
					DateTime dateTime2 = sqlDataReader.GetDateTime(4);
					m_actualChangeTokenEnd = new SPChangeToken(1, Scope, ScopeId, int2, dateTime2);
				}
				long num = -1L;
				if (database.SupportsReturningActualChangeNumber && !sqlDataReader.IsDBNull(5))
				{
					num = sqlDataReader.GetInt64(5);
				}
				if (!m_ignoreStartTokenNotFoundError && m_changeToken != null && ((m_changeToken.ChangeTime < dateTime && m_changeToken.ChangeTime != SPChangeToken.InvalidChangeTime) || (m_changeToken.ChangeNumber + 1 < @int && m_changeToken.ChangeNumber != SPChangeToken.InvalidChangeNumber)))
				{
					ULS.SendTraceTag(17306259u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeToken is too early. ChangeTime={0}, ChangeNumber={1}, ChangeTimeFirst={2}, ChangeNumberFirst={3}", m_changeToken.ChangeTime, m_changeToken.ChangeNumber, dateTime, @int);
					throw new SPInvalidChangeTokenException(SPResource.GetString("ChangeTokenTooEarly"), -2130575172, @int);
				}
				if (m_bTrackChangeTokenFromFuture && num != -1 && !m_ignoreStartTokenNotFoundError && m_changeToken != null && m_changeToken.ChangeNumber > num && m_changeToken.ChangeNumber != SPChangeToken.InvalidChangeNumber)
				{
					ULS.SendTraceTag(17306260u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeToken is from the future. ChangeTime={0}, ChangeNumber={1}, ChangeNumberActual={2}", m_changeToken.ChangeTime, m_changeToken.ChangeNumber, num);
					throw new SPInvalidChangeTokenException(SPResource.GetString("ChangeTokenFromFuture"), -2130575134, @int);
				}
				m_firstChangeInDatabase = new SPChangeToken(1, CollectionScope.ContentDB, Guid.Empty, @int, dateTime);
			}
			else
			{
				ULS.SendTraceTag(4257684u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeToken [{0}] was not found or no changes are in the database. {1}", (m_changeToken != null) ? m_changeToken.ToString() : "(NULL)", new StackTrace(1));
				if (!m_ignoreStartTokenNotFoundError)
				{
					throw new SPException(SPResource.GetString("ChangeTokenTooEarly"), -2130575172);
				}
			}
			if (m_rows == null)
			{
				m_rows = new ArrayList();
			}
			int num2 = 0;
			if (sqlDataReader.NextResult())
			{
				bool flag2 = false;
				while (sqlDataReader.Read())
				{
					object[] array = (m_row = new object[sqlDataReader.FieldCount]);
					sqlDataReader.GetValues(array);
					if (!flag || !SecurityTrimmed(array))
					{
						m_rows.Add(array);
						num2++;
						if (listItemsProcessor != null && flag && (int)array[12] == 1)
						{
							listItemsProcessor.AddToListItemIdsDict(new SPChangeListItemRaw(array));
						}
						if (maxCount > 0 && num2 >= maxCount)
						{
							break;
						}
					}
					else
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					m_bOutOfChanges = true;
				}
			}
			else
			{
				m_bOutOfChanges = true;
			}
		}
		if (listItemsProcessor != null && flag)
		{
			listItemsProcessor.ProcessListItems(m_web, m_dictExtendedItemProperties, TrimChangeItems);
		}
		if (m_rows != null)
		{
			return m_rows.Count;
		}
		return -1;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	private bool SecurityTrimmed(object[] row)
	{
		SPContentDatabase sPContentDatabase = ((m_db != null) ? m_db : ((m_site != null) ? m_site.ContentDatabase : null));
		if (!sPContentDatabase.SupportsItemLevelChangeLogQuery || m_web == null)
		{
			return true;
		}
		SPList sPList = List;
		if (sPList == null)
		{
			object obj = row[4];
			Guid guid = ((obj is Guid) ? ((Guid)obj) : Guid.Empty);
			if (guid != Guid.Empty)
			{
				m_web.Lists.IncludeRootFolder = true;
				m_web.Lists.Undirty();
				sPList = m_web.Lists.GetListById(guid, bThrowException: false);
			}
		}
		if (sPList == null)
		{
			return true;
		}
		object obj2 = row[22];
		if (obj2 == null || obj2 is DBNull)
		{
			if ((int)row[12] == 2)
			{
				return false;
			}
			return true;
		}
		SPBasePermissions sPBasePermissions = SPBasePermissions.OpenItems;
		if (sPList.DraftVersionVisibility == DraftVisibilityType.Author)
		{
			sPBasePermissions |= SPBasePermissions.EditListItems;
		}
		else if (sPList.DraftVersionVisibility == DraftVisibilityType.Approver)
		{
			sPBasePermissions |= SPBasePermissions.ApproveItems;
		}
		SPDocumentLibrary sPDocumentLibrary = sPList as SPDocumentLibrary;
		if (sPList.IsPrivate || (sPDocumentLibrary != null && sPDocumentLibrary.IsCatalog))
		{
			sPBasePermissions |= SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages;
		}
		if (sPList.Hidden || sPList.NoCrawl || sPList.RootFolderUrl.Equals(m_web.SiteAssetsLibraryUrl) || (sPDocumentLibrary != null && sPDocumentLibrary.IsCatalog))
		{
			return true;
		}
		if (sPList.ReadSecurity != 1)
		{
			sPBasePermissions |= SPBasePermissions.CancelCheckout;
		}
		SPBasePermissions effectiveRightsForAcl = m_web.Site.GetEffectiveRightsForAcl(new SPReusableAcl(0uL, obj2), m_web);
		return (effectiveRightsForAcl & sPBasePermissions) != sPBasePermissions;
	}

	internal void InitChangeCollection()
	{
		if (!m_fIsDirty)
		{
			return;
		}
		switch (m_scope)
		{
		case CollectionScope.Site:
			if (!SPUtility.IsCurrentUserPolicySiteAuditor(m_site))
			{
				_ = m_site.ReadLocked;
			}
			m_count = GetChanges(m_site.ContentDatabase, 0L);
			break;
		case CollectionScope.Web:
			_ = m_web.ServerRelativeUrl;
			m_count = GetChanges(m_site.ContentDatabase, 0L);
			break;
		case CollectionScope.List:
			m_count = 0;
			while (m_count < m_fetchLimit && !m_bOutOfChanges)
			{
				if (m_row != null)
				{
					m_changeToken = new SPChange(this, m_row).ChangeToken;
					m_row = null;
				}
				m_count = GetChanges(m_site.ContentDatabase, m_fetchLimit - m_count);
			}
			break;
		case CollectionScope.ContentDB:
			m_count = GetChanges(m_db, 0L);
			break;
		default:
			m_count = -1;
			break;
		}
		m_fIsDirty = false;
	}

	internal override object ItemAtIndex(int rowIndex)
	{
		return this[rowIndex];
	}

	internal override void Undirty()
	{
		InitChangeCollection();
	}

	internal string GetListItemTitle(Guid uniqueId)
	{
		if (m_dictExtendedItemProperties.ContainsKey(uniqueId))
		{
			return m_dictExtendedItemProperties[uniqueId].Title;
		}
		return string.Empty;
	}

	internal SPContentTypeId GetListItemContentTypeId(Guid uniqueId)
	{
		if (m_dictExtendedItemProperties.ContainsKey(uniqueId))
		{
			return m_dictExtendedItemProperties[uniqueId].ContentTypeId;
		}
		return SPContentTypeId.Empty;
	}

	internal string GetListItemFileType(Guid uniqueId)
	{
		if (m_dictExtendedItemProperties.ContainsKey(uniqueId))
		{
			return m_dictExtendedItemProperties[uniqueId].FileType;
		}
		return string.Empty;
	}

	internal SPFileSystemObjectType GetFileSystemObjectType(Guid uniqueId)
	{
		if (m_dictExtendedItemProperties.ContainsKey(uniqueId))
		{
			return m_dictExtendedItemProperties[uniqueId].FileSystemObjectType;
		}
		return SPFileSystemObjectType.Invalid;
	}

	internal void AddExtendedItemProperties(Guid uniqueId, ExtendedItemProperties extItemProperties)
	{
		m_dictExtendedItemProperties.Add(uniqueId, extItemProperties);
	}

	internal void TrimChangeItems(List<Guid> trimmedItemUniqueIds)
	{
		int count = m_count;
		for (int num = count - 1; num >= 0; num--)
		{
			object[] array = (object[])m_rows[num];
			if ((int)array[12] == 1 || (int)array[12] == 16)
			{
				Guid item = (Guid)array[6];
				if (!trimmedItemUniqueIds.Contains(item))
				{
					m_rows.RemoveAt(num);
					m_count--;
				}
			}
		}
	}

	private void TrimChangeItems(Dictionary<Guid, bool> trimmedItemUniqueIds)
	{
		int count = m_rows.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			object[] array = (object[])m_rows[num];
			if ((int)array[12] == 1)
			{
				Guid guid = (Guid)array[6];
				if (!m_processedItems.Contains(guid))
				{
					if (!trimmedItemUniqueIds.ContainsKey(guid) || trimmedItemUniqueIds[guid])
					{
						m_rows.RemoveAt(num);
					}
					else
					{
						m_processedItems.Add(guid);
					}
				}
			}
		}
		ULS.SendTraceTag(20805640u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Items count before trimming is {0}, after trimming is {1}.", count, m_rows.Count);
	}
}
