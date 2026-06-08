using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Internal.Activities;

namespace Microsoft.SharePoint.Activities;

internal sealed class SPActivityCollection : SPBaseCollection
{
	internal enum ActivityQueryScope
	{
		Item,
		Folder,
		List,
		Web,
		BadgeQuery
	}

	internal class SPActivityListItemRaw : IListItemRaw
	{
		private int m_itemId = -1;

		private Guid m_uniqueId = Guid.Empty;

		private Guid m_listId = Guid.Empty;

		public int itemId => m_itemId;

		public Guid uniqueId => m_uniqueId;

		public Guid listId => m_listId;

		public SPActivityListItemRaw(SPActivity activity)
		{
			object obj = activity.ItemId;
			object obj2 = activity.UniqueId;
			object obj3 = activity.ListId;
			if (activity.ItemId.HasValue && !(activity.UniqueId is DBNull) && !(activity.ListId is DBNull))
			{
				m_itemId = (int)obj;
				m_uniqueId = (Guid)obj2;
				m_listId = (Guid)obj3;
			}
		}
	}

	private SPWeb m_web;

	private SPList m_list;

	private SPFile m_file;

	private SPListItem m_listItem;

	private SPFolder m_folder;

	private Guid m_listId;

	private int m_itemId;

	private Dictionary<Guid, int> m_docVersions = new Dictionary<Guid, int>();

	private SPActivityQuery m_query;

	private bool m_badgingOnly;

	private List<SPActivity> m_rows;

	private bool m_fIsDirty = true;

	private Dictionary<Guid, SPListItem> m_dictListItem = new Dictionary<Guid, SPListItem>();

	private List<Guid> m_processedItems = new List<Guid>();

	private SPActivityToken m_lastActivityToken;

	private ActivityQueryScope m_scope;

	private string m_viewFieldsItem;

	private Guid m_itemUniqueId = Guid.Empty;

	private static readonly Guid DocVersionsQueryKillSwitch_Id = new Guid("C4F145FD-B5CD-44A2-BE57-FD1AE5A14D77");

	private static readonly Guid ByPassTrimmingKillSwitch_Id = new Guid("79A83B8E-7A81-46F4-A7FB-8DE082FD4E1C");

	internal SPActivityQuery Query
	{
		get
		{
			return m_query;
		}
		set
		{
			m_query = value;
		}
	}

	internal SPWeb Web
	{
		get
		{
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	public SPActivity this[int index]
	{
		get
		{
			InitCollection();
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return m_rows[index];
		}
	}

	public override int Count
	{
		get
		{
			InitCollection();
			return m_rows.Count;
		}
	}

	public List<SPActivity> Rows => m_rows;

	internal override bool IsDirty => m_fIsDirty;

	internal SPActivityToken LastActivityToken => m_lastActivityToken;

	internal Dictionary<Guid, SPListItem> DictListItems => m_dictListItem;

	internal ActivityQueryScope Scope => m_scope;

	internal ActivityResourceOutputLevel ResourceOutputLevel => OutputLevelFromScope(Scope);

	public SPActivityCollection(SPFile file, SPActivityQuery query, string viewFields = null)
	{
		m_file = file;
		m_web = file.Web;
		m_listId = file.DocumentLibraryId;
		m_itemId = ((file.Item != null) ? file.Item.ID : 0);
		m_viewFieldsItem = viewFields;
		m_scope = ActivityQueryScope.Item;
		BuildCollection(query);
	}

	public SPActivityCollection(SPListItem item, SPActivityQuery query, string viewFields = null)
	{
		m_listItem = item;
		m_web = item.Web;
		m_listId = item.ParentList.ID;
		m_itemId = item.ID;
		m_viewFieldsItem = viewFields;
		if (!m_dictListItem.ContainsKey(item.UniqueId))
		{
			m_dictListItem.Add(item.UniqueId, item);
		}
		m_scope = ActivityQueryScope.Item;
		if (!SPKillSwitch.IsActivated(DocVersionsQueryKillSwitch_Id, "12/19/2017", "DocVersionsQueryKillSwitch"))
		{
			query.DocVersions = new Dictionary<Guid, int>();
			query.DocVersions.Add(item.UniqueId, SPActivityAccessor.DefaultVersion);
		}
		BuildCollection(query);
	}

	public SPActivityCollection(SPFolder folder, SPActivityQuery query, string viewFields = null)
	{
		m_folder = folder;
		m_web = folder.ParentWeb;
		m_listId = folder.ParentListId;
		m_itemId = ((folder.Item != null) ? folder.Item.ID : 0);
		m_viewFieldsItem = viewFields;
		m_itemUniqueId = ((folder.Item != null) ? folder.Item.UniqueId : Guid.Empty);
		m_scope = ActivityQueryScope.Folder;
		BuildCollection(query);
	}

	public SPActivityCollection(SPList list, SPActivityQuery query, string viewFields = null, ActivityQueryScope scope = ActivityQueryScope.List, bool badgingOnly = false)
	{
		m_list = list;
		m_web = list.ParentWeb;
		m_listId = list.ID;
		m_viewFieldsItem = viewFields;
		m_scope = scope;
		m_badgingOnly = badgingOnly;
		BuildCollection(query);
	}

	public SPActivityCollection(SPWeb web, SPActivityQuery query, string viewFields = null)
	{
		m_web = web;
		m_viewFieldsItem = viewFields;
		m_scope = ActivityQueryScope.Web;
		BuildCollection(query);
	}

	internal override object ItemAtIndex(int rowIndex)
	{
		return this[rowIndex];
	}

	internal override void Undirty()
	{
		InitCollection();
	}

	internal void BuildCollection(SPActivityQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		Query = query;
		InitCollection();
	}

	internal void Remove(Guid uniqueId)
	{
		if (m_rows != null)
		{
			m_rows.RemoveAll((SPActivity _) => _.UniqueId == uniqueId);
		}
	}

	internal void RemoveAt(int index)
	{
		if (m_rows != null)
		{
			m_rows.RemoveAt(index);
		}
	}

	internal static ActivityResourceOutputLevel OutputLevelFromScope(ActivityQueryScope scope)
	{
		switch (scope)
		{
		case ActivityQueryScope.Item:
			return ActivityResourceOutputLevel.Hide;
		case ActivityQueryScope.Folder:
			return ActivityResourceOutputLevel.InList;
		case ActivityQueryScope.List:
			return ActivityResourceOutputLevel.InList;
		case ActivityQueryScope.Web:
			return ActivityResourceOutputLevel.Web;
		case ActivityQueryScope.BadgeQuery:
			return ActivityResourceOutputLevel.Hide;
		default:
			ULS.SendTraceTag(23967384u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unknown scope");
			return ActivityResourceOutputLevel.Hide;
		}
	}

	private void InitCollection()
	{
		if (!m_fIsDirty)
		{
			return;
		}
		if (Query.ForFileExtendedActivities)
		{
			DBFetchAndProcessFileExtendedActivities();
			FilterFileExtendedActivities();
			m_fIsDirty = false;
			return;
		}
		int fetchLimit = Query.FetchLimit;
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LimitFolderActivities) && Query.IsFolderQuery;
		int num = ((!m_query.RequireSecurityTrim || fetchLimit <= 10) ? 1 : (10 * fetchLimit / 100));
		int num2 = Query.FetchLimit + num;
		if (num2 > 2000)
		{
			Query.FetchLimit = 2000;
		}
		else
		{
			Query.FetchLimit = num2;
		}
		int num3 = 0;
		int preTrimCount;
		SPActivityToken nextRoundToken;
		SPActivityToken scanLimitToken;
		while (DBFetchAndProcess(out preTrimCount, out nextRoundToken, out scanLimitToken) == 0 && preTrimCount > 0 && num3 < 3 && !flag)
		{
			num3++;
			Query.Token = nextRoundToken;
		}
		int count = m_rows.Count;
		if (count > fetchLimit)
		{
			m_lastActivityToken = m_rows[fetchLimit - 1].Token;
			m_rows.RemoveRange(fetchLimit, count - fetchLimit);
		}
		else if (preTrimCount == Query.FetchLimit)
		{
			m_lastActivityToken = nextRoundToken;
		}
		else if (m_lastActivityToken == null && scanLimitToken != null)
		{
			m_lastActivityToken = scanLimitToken;
		}
		if (flag)
		{
			m_lastActivityToken = null;
		}
		m_fIsDirty = false;
	}

	private int DBFetchAndProcess(out int preTrimCount, out SPActivityToken nextRoundToken, out SPActivityToken scanLimitToken)
	{
		SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(m_web, m_listId, m_itemId, Query);
		m_rows = sPActivityAccessor.GetActivities();
		nextRoundToken = null;
		scanLimitToken = sPActivityAccessor.ScanLimitToken;
		preTrimCount = m_rows.Count;
		if (preTrimCount > 0)
		{
			nextRoundToken = m_rows[preTrimCount - 1].Token;
		}
		if (m_query.RequireSecurityTrim)
		{
			ProcessActivities();
		}
		if (m_rows.Count == 0)
		{
			m_dictListItem.Clear();
		}
		return m_rows.Count;
	}

	private int DBFetchAndProcessFileExtendedActivities()
	{
		if (!Query.ForFileExtendedActivities)
		{
			throw new InvalidOperationException("The Query is not for File Extended activities");
		}
		SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(m_list, Query);
		m_rows = sPActivityAccessor.GetFileExtendedActivities();
		if (m_query.RequireSecurityTrim)
		{
			ProcessActivities();
		}
		if (m_rows.Count == 0)
		{
			m_dictListItem.Clear();
		}
		return m_rows.Count;
	}

	private void FilterFileExtendedActivities()
	{
		if (!m_badgingOnly)
		{
			return;
		}
		List<Guid> list = m_rows.Select((SPActivity x) => x.UniqueId).Distinct().ToList();
		List<SPActivity> list2 = new List<SPActivity>();
		foreach (Guid itemUniqueId in list)
		{
			List<SPActivity> rows = m_rows;
			Func<SPActivity, bool> predicate = (SPActivity a) => a.UniqueId == itemUniqueId;
			IEnumerable<SPActivity> source = rows.Where(predicate);
			IEnumerable<SPActivity> source2 = source.Where((SPActivity a) => a.ActivityTypes.Contains(SPActivityType.AddAtMention));
			if (source2.Any())
			{
				list2.AddRange(source2.ToList());
				continue;
			}
			source2 = source.Where((SPActivity a) => a.ActivityTypes.Contains(SPActivityType.AddComment));
			if (source2.Any())
			{
				list2.AddRange(source2.ToList());
				continue;
			}
			source2 = source.Where((SPActivity a) => a.ActivityTypes.Contains(SPActivityType.Edit));
			if (source2.Any())
			{
				list2.AddRange(source2.ToList());
			}
		}
		m_rows = list2;
	}

	private void ProcessActivities()
	{
		IListItemsProcessor listItemsProcessor = CompMgrRoot.CreateInstance("Microsoft.SharePoint.Internal.Activities.ChangeItemsProcessor") as IListItemsProcessor;
		if (m_scope == ActivityQueryScope.Web)
		{
			m_web.Lists.IncludeRootFolder = true;
			m_web.Lists.Undirty();
		}
		foreach (SPActivity row in m_rows)
		{
			SPActivityAccessor.SPActivityObjectTypeSQL objectType = (SPActivityAccessor.SPActivityObjectTypeSQL)row.ObjectType;
			if ((!objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Item) && !objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder)) || !row.ItemId.HasValue)
			{
				continue;
			}
			SPList sPList = m_list;
			if (m_scope != ActivityQueryScope.List)
			{
				try
				{
					sPList = m_web.Lists[row.ListId];
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21762578u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityCollection:Failed to get SPList", ex);
				}
			}
			if (sPList != null)
			{
				SPDocumentLibrary sPDocumentLibrary = sPList as SPDocumentLibrary;
				if (m_scope != ActivityQueryScope.Web || (!sPList.Hidden && !sPList.NoCrawl && !sPList.RootFolderPath.DecodedUrl.Equals(m_web.SiteAssetsLibraryUrl) && (sPDocumentLibrary == null || !sPDocumentLibrary.IsCatalog)))
				{
					listItemsProcessor.AddToListItemDicts(new SPActivityListItemRaw(row));
				}
			}
		}
		listItemsProcessor.ProcessListItems(m_web, TrimActivityItems, m_dictListItem, m_viewFieldsItem);
	}

	private void TrimActivityItems(Dictionary<string, bool> trimmedItemUniqueIds)
	{
		if (!SPKillSwitch.IsActivated(ByPassTrimmingKillSwitch_Id, "02/19/2019", "ByPassTrimmingKillSwitch") && m_query.ByPassTrimming && DoesCurrentUserHaveMorePrivilege())
		{
			return;
		}
		int count = m_rows.Count;
		string value = ((!string.IsNullOrEmpty(m_query.PathLike)) ? (m_query.PathLike + '/') : null);
		for (int num = count - 1; num >= 0; num--)
		{
			SPActivity sPActivity = m_rows[num];
			SPActivityAccessor.SPActivityObjectTypeSQL objectType = (SPActivityAccessor.SPActivityObjectTypeSQL)sPActivity.ObjectType;
			if (objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder) && (sPActivity.ActivityTypesList.Contains(SPActivityType.MoveAwayChild) || sPActivity.ActivityTypesList.Contains(SPActivityType.DeleteChildItem)) && !sPActivity.ItemId.HasValue)
			{
				SPList sPList = null;
				try
				{
					m_web.Lists.ListsForCurrentUser = true;
					sPList = m_web.Lists[sPActivity.ListId];
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23457821u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "User has no permission to access the list", ex);
				}
				if (sPList == null)
				{
					m_rows.RemoveAt(num);
				}
			}
			else
			{
				if (!objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Item) && !objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder))
				{
					continue;
				}
				Guid uniqueId = sPActivity.UniqueId;
				string key = $"{sPActivity.ListId},{sPActivity.UniqueId}";
				if (!m_processedItems.Contains(uniqueId))
				{
					if (!trimmedItemUniqueIds.ContainsKey(key) || trimmedItemUniqueIds[key])
					{
						m_rows.RemoveAt(num);
						continue;
					}
					m_processedItems.Add(uniqueId);
				}
				SPListItem sPListItem = m_dictListItem[uniqueId];
				if (m_scope == ActivityQueryScope.Folder && m_query.RecursiveAll)
				{
					string serverRelativeUrl = ActivityUtils.GetServerRelativeUrl(sPListItem.Web, sPListItem.Url);
					if (m_itemUniqueId != uniqueId && !string.IsNullOrEmpty(value) && !serverRelativeUrl.StartsWith(value))
					{
						m_rows.RemoveAt(num);
						continue;
					}
				}
				bool flag = sPActivity.UIVersionVal != SPActivityAccessor.InvalidUIVersion && sPActivity.UIVersionVal % SPListItem.MAX_MINORVERSION != 0;
				DraftVisibilityType draftVersionVisibility = sPListItem.ParentList.DraftVersionVisibility;
				if (flag && draftVersionVisibility != DraftVisibilityType.Reader)
				{
					SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
					string s = sPListItem["PermMask"].ToString().Remove(0, 2);
					sPBasePermissions = (SPBasePermissions)ulong.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
					if ((SPBasePermissions.ApproveItems & sPBasePermissions) != SPBasePermissions.ApproveItems && !CurrentUserIsActivityAuthor(sPActivity) && ((draftVersionVisibility == DraftVisibilityType.Approver && (SPBasePermissions.ApproveItems & sPBasePermissions) != SPBasePermissions.ApproveItems) || (draftVersionVisibility == DraftVisibilityType.Author && (SPBasePermissions.EditListItems & sPBasePermissions) != SPBasePermissions.EditListItems)))
					{
						m_rows.RemoveAt(num);
					}
				}
			}
		}
	}

	private bool CurrentUserIsActivityAuthor(SPActivity activity)
	{
		if (Web.CurrentUser != null && !Web.CurrentUser.IsShareByLinkGuestUser)
		{
			return activity.Actor.UserId == Web.CurrentUser.ID;
		}
		return false;
	}

	private bool DoesCurrentUserHaveMorePrivilege()
	{
		bool result = false;
		if (Web != null)
		{
			SPUser currentUser = Web.CurrentUser;
			if (currentUser != null && (currentUser.IsSiteAdmin || currentUser.IsSiteAuditor))
			{
				result = true;
			}
		}
		return result;
	}
}
