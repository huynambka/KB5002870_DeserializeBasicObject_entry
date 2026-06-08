using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DataContext : IDisposable
{
	private struct LoadedList
	{
		public IBaseList List;

		public Func<IBaseList> GetList;

		public string Url;
	}

	private bool disposed;

	private SPDataConnection dataConnection;

	private bool crossSiteCollection;

	private bool objectTrackingEnabled;

	internal SPDataConnection DataConnection
	{
		get
		{
			if (dataConnection == null)
			{
				dataConnection = new SPServerDataConnection(Web, crossSiteCollection);
			}
			return dataConnection;
		}
	}

	private Dictionary<string, Dictionary<Type, LoadedList>> LoadedLists { get; set; }

	public ChangeConflictCollection ChangeConflicts { get; internal set; }

	public bool DeferredLoadingEnabled { get; set; }

	public string Web { get; private set; }

	public TextWriter Log { get; set; }

	public bool ObjectTrackingEnabled
	{
		get
		{
			return objectTrackingEnabled;
		}
		set
		{
			if (IsObjectTrackingEnabledReadOnly)
			{
				ULS.SendTraceTag(6875092u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object tracking is not enabled");
				throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledCannotBeChanged"));
			}
			objectTrackingEnabled = value;
		}
	}

	internal bool AllowInefficientQueries { get; set; }

	internal bool IsObjectTrackingEnabledReadOnly { get; set; }

	internal EntityTracker EntityTracker { get; private set; }

	public DataContext(string requestUrl)
		: this(requestUrl, crossSiteCollection: false)
	{
	}

	public DataContext(string requestUrl, bool crossSiteCollection)
	{
		Web = requestUrl;
		ObjectTrackingEnabled = true;
		DeferredLoadingEnabled = true;
		EntityTracker = new EntityTracker(this);
		LoadedLists = new Dictionary<string, Dictionary<Type, LoadedList>>();
		this.crossSiteCollection = crossSiteCollection;
	}

	public virtual EntityList<T> GetList<T>(string listName)
	{
		if (string.IsNullOrEmpty(listName))
		{
			throw new ArgumentNullException("listName");
		}
		return (EntityList<T>)GetList<T>(listName, () => GetUrl(null, listName), () => new EntityList<T>(this, DataConnection.GetList(null, listName), SPItemMappingInfo.Create(typeof(T))), checkUrl: false);
	}

	internal string GetUrl(string url, string listName)
	{
		if (url != null && url.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return url + "/" + listName;
		}
		return DataConnection.DefaultWebUrl + (string.IsNullOrEmpty(url) ? string.Empty : ("/" + url)) + "/" + listName;
	}

	internal IBaseList GetList<T>(string listName, Func<string> getUrl, Func<IBaseList> getList, bool checkUrl)
	{
		if (!LoadedLists.TryGetValue(listName, out var value))
		{
			value = new Dictionary<Type, LoadedList>();
			LoadedLists.Add(listName, value);
		}
		if (!value.TryGetValue(typeof(T), out var value2))
		{
			value2.List = getList();
			value2.GetList = getList;
			value2.Url = getUrl();
			value.Add(typeof(T), value2);
		}
		else if (checkUrl && !string.Equals(getUrl(), value2.Url, StringComparison.OrdinalIgnoreCase))
		{
			Type typeFromHandle = typeof(T);
			ULS.SendTraceTag(6875079u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "List of type '{0}', name '{1}' already exist at url '{2}'", new object[3] { typeFromHandle.FullName, listName, value2.Url });
			throw new InvalidOperationException(Resources.GetString("TypeAlreadyAssociatedWithList", typeFromHandle, listName, value2.Url));
		}
		return value2.List;
	}

	public void RegisterList<T>(string newListName, string newWebUrl, string oldListName)
	{
		if (string.IsNullOrEmpty(newListName))
		{
			throw new ArgumentNullException("newListName");
		}
		if (string.IsNullOrEmpty(oldListName))
		{
			throw new ArgumentNullException("oldListName");
		}
		GetList<T>(oldListName, () => GetUrl(newWebUrl, newListName), () => new EntityList<T>(this, DataConnection.GetList(newWebUrl, newListName, oldListName), SPItemMappingInfo.Create(typeof(T))), checkUrl: true);
	}

	public void RegisterList<T>(string newListName, string oldListName)
	{
		if (string.IsNullOrEmpty(newListName))
		{
			throw new ArgumentNullException("newListName");
		}
		if (string.IsNullOrEmpty(oldListName))
		{
			throw new ArgumentNullException("oldListName");
		}
		GetList<T>(oldListName, () => GetUrl(null, newListName), () => new EntityList<T>(this, DataConnection.GetList(null, newListName, oldListName), SPItemMappingInfo.Create(typeof(T))), checkUrl: true);
	}

	public void SubmitChanges()
	{
		SubmitChanges(ConflictMode.FailOnFirstConflict);
	}

	public void SubmitChanges(ConflictMode failureMode)
	{
		SubmitChanges(failureMode, systemUpdate: false);
	}

	public void SubmitChanges(ConflictMode failureMode, bool systemUpdate)
	{
		if (!ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875080u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ObjectTracking is not enabled");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		if (ChangeConflicts != null)
		{
			if (ChangeConflicts.Any((ObjectChangeConflict occ) => !occ.IsResolved))
			{
				ULS.SendTraceTag(6875081u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Conflicts must be resolved before changes are submitted");
				throw new InvalidOperationException(Resources.GetString("ResolveConflictsBeforeSubmit"));
			}
			ChangeConflicts.Clear();
		}
		try
		{
			EntityTracker.SubmitChanges(failureMode, systemUpdate);
		}
		catch (ChangeConflictException ex)
		{
			Util.LogException(TaggingUtilities.ReserveTag(6875082u), ex);
			ProcessChangeConflicts();
			throw;
		}
		if (ChangeConflicts != null && ChangeConflicts.Count > 0)
		{
			ProcessChangeConflicts();
			ULS.SendTraceTag(6875083u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object is not in sync with database");
			throw new ChangeConflictException(Resources.GetString("ValuesOutOfSyncWithDB"));
		}
	}

	private void ProcessChangeConflicts()
	{
		IDictionary<SPDataList, IList<ObjectChangeConflict>> dictionary = new Dictionary<SPDataList, IList<ObjectChangeConflict>>();
		foreach (ObjectChangeConflict changeConflict in ChangeConflicts)
		{
			if (!dictionary.TryGetValue(changeConflict.EntityRef.List, out var value))
			{
				value = new List<ObjectChangeConflict>();
				dictionary.Add(changeConflict.EntityRef.List, value);
			}
			value.Add(changeConflict);
		}
		foreach (KeyValuePair<SPDataList, IList<ObjectChangeConflict>> x in dictionary)
		{
			KeyValuePair<SPDataList, IList<ObjectChangeConflict>> keyValuePair = x;
			SPItemMappingInfo itemMappingInfo = keyValuePair.Value.First().EntityRef.ItemMappingInfo;
			KeyValuePair<SPDataList, IList<ObjectChangeConflict>> keyValuePair2 = x;
			foreach (IEnumerable<ObjectChangeConflict> item in keyValuePair2.Value.Batcher(100))
			{
				IEnumerable<KeyValuePair<ObjectChangeConflict, EntityId>> enumerable = item.Select(delegate(ObjectChangeConflict occ)
				{
					SPItemMappingInfo sPItemMappingInfo = itemMappingInfo;
					object entity = occ.EntityRef.Entity;
					KeyValuePair<SPDataList, IList<ObjectChangeConflict>> keyValuePair4 = x;
					return new KeyValuePair<ObjectChangeConflict, EntityId>(occ, sPItemMappingInfo.GetId(entity, keyValuePair4.Key.Name));
				});
				SPDataQuery query = Util.BuildFetchEntitiesQuery(itemMappingInfo.IdPropertyMap.ToFieldRef(null), enumerable.Select((KeyValuePair<ObjectChangeConflict, EntityId> kvp) => kvp.Value));
				KeyValuePair<SPDataList, IList<ObjectChangeConflict>> keyValuePair3 = x;
				IEnumerable<SPListItem> sPDataListItems = SPQueryable.GetSPDataListItems(this, keyValuePair3.Key, query);
				IEnumerable<KeyValuePair<SPListItem, EntityId>> inner = sPDataListItems.Select(delegate(SPListItem item)
				{
					SPItemMappingInfo sPItemMappingInfo = itemMappingInfo;
					KeyValuePair<SPDataList, IList<ObjectChangeConflict>> keyValuePair4 = x;
					return new KeyValuePair<SPListItem, EntityId>(item, sPItemMappingInfo.GetId(item, keyValuePair4.Key.Name));
				});
				var enumerable2 = from occEid in enumerable
					join itemEid in inner on occEid.Value equals itemEid.Value into foundEids
					from foundEid in foundEids.DefaultIfEmpty()
					select new
					{
						ObjectChangeConflict = occEid.Key,
						Item = foundEid.Key
					};
				foreach (var item2 in enumerable2)
				{
					if (item2.Item == null)
					{
						item2.ObjectChangeConflict.IsDeleted = true;
						EntityTracker.Delete(item2.ObjectChangeConflict.EntityRef.Entity, EntityState.Deleted);
					}
					else
					{
						item2.ObjectChangeConflict.InitializeMemberChangeConflicts(item2.Item);
					}
				}
			}
		}
	}

	public void Refresh(RefreshMode mode, params object[] entities)
	{
		Refresh(mode, entities.AsEnumerable());
	}

	public void Refresh(RefreshMode mode, IEnumerable entities)
	{
		if (entities == null)
		{
			throw new ArgumentNullException("entities");
		}
		if (!ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875084u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object tracking is not enabled");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		IDictionary<SPDataList, IList<EntityRef>> dictionary = new Dictionary<SPDataList, IList<EntityRef>>();
		foreach (object entity2 in entities)
		{
			if (!EntityTracker.TryGetId(entity2, out var eid) || !EntityTracker.TryGetRef(eid, out var eref))
			{
				ULS.SendTraceTag(6875085u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Entity '{0}' cannot be found", new object[1] { entity2 });
				throw new InvalidOperationException(Resources.GetString("CannotFindEntity"));
			}
			if (eref.ItemMappingInfo == null || !eref.ItemMappingInfo.IsUpdatable)
			{
				ULS.SendTraceTag(6875086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Entity with id '{0}' cannot be updated", new object[1] { eid.Value() });
				throw new InvalidOperationException(Resources.GetString("CannotRefreshUnupdatableEntity"));
			}
			if (!dictionary.TryGetValue(eref.List, out var value))
			{
				value = new List<EntityRef>();
				dictionary.Add(eref.List, value);
			}
			value.Add(eref);
		}
		foreach (KeyValuePair<SPDataList, IList<EntityRef>> x in dictionary)
		{
			KeyValuePair<SPDataList, IList<EntityRef>> keyValuePair = x;
			SPItemMappingInfo itemMappingInfo = keyValuePair.Value.First().ItemMappingInfo;
			KeyValuePair<SPDataList, IList<EntityRef>> keyValuePair2 = x;
			foreach (IEnumerable<EntityRef> item in keyValuePair2.Value.Batcher(100))
			{
				IEnumerable<KeyValuePair<EntityRef, EntityId>> enumerable = item.Select(delegate(EntityRef entityRef)
				{
					SPItemMappingInfo sPItemMappingInfo = itemMappingInfo;
					object entity = entityRef.Entity;
					KeyValuePair<SPDataList, IList<EntityRef>> keyValuePair4 = x;
					return new KeyValuePair<EntityRef, EntityId>(entityRef, sPItemMappingInfo.GetId(entity, keyValuePair4.Key.Name));
				});
				SPDataQuery query = Util.BuildFetchEntitiesQuery(itemMappingInfo.IdPropertyMap.ToFieldRef(null), enumerable.Select((KeyValuePair<EntityRef, EntityId> kvp) => kvp.Value));
				KeyValuePair<SPDataList, IList<EntityRef>> keyValuePair3 = x;
				IEnumerable<SPListItem> sPDataListItems = SPQueryable.GetSPDataListItems(this, keyValuePair3.Key, query);
				IEnumerable<KeyValuePair<SPListItem, EntityId>> inner = sPDataListItems.Select(delegate(SPListItem item)
				{
					SPItemMappingInfo sPItemMappingInfo = itemMappingInfo;
					KeyValuePair<SPDataList, IList<EntityRef>> keyValuePair4 = x;
					return new KeyValuePair<SPListItem, EntityId>(item, sPItemMappingInfo.GetId(item, keyValuePair4.Key.Name));
				});
				var enumerable2 = from erefEid in enumerable
					join itemEid in inner on erefEid.Value equals itemEid.Value into foundEids
					from foundEid in foundEids.DefaultIfEmpty()
					select new
					{
						EntityRef = erefEid.Key,
						Item = foundEid.Key
					};
				foreach (var item2 in enumerable2)
				{
					if (item2.Item == null)
					{
						EntityTracker.Delete(item2.EntityRef.Entity, EntityState.Deleted);
						continue;
					}
					ObjectChangeConflict objectChangeConflict = new ObjectChangeConflict(item2.EntityRef);
					objectChangeConflict.InitializeMemberChangeConflicts(item2.Item);
					objectChangeConflict.Resolve(mode);
				}
			}
		}
	}

	public void Refresh(RefreshMode mode, object entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (!ObjectTrackingEnabled)
		{
			ULS.SendTraceTag(6875087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Object tracking is not enabled");
			throw new InvalidOperationException(Resources.GetString("ObjectTrackingEnabledNeedsToBeSet"));
		}
		if (!EntityTracker.TryGetId(entity, out var eid) || !EntityTracker.TryGetRef(eid, out var eref))
		{
			ULS.SendTraceTag(6875088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find object '{0}'", new object[1] { entity });
			throw new InvalidOperationException(Resources.GetString("CannotFindEntity"));
		}
		if (eref.ItemMappingInfo == null || !eref.ItemMappingInfo.IsUpdatable)
		{
			ULS.SendTraceTag(6875089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Entity with id '{0}' cannot be refreshed", new object[1] { eid.Value() });
			throw new InvalidOperationException(Resources.GetString("CannotRefreshUnupdatableEntity"));
		}
		SPDataQuery query = Util.BuildFetchEntitiesQuery(eref.ItemMappingInfo.IdPropertyMap.ToFieldRef(null), eid.GetElementAsEnumerable());
		SPListItem val = SPQueryable.GetSPDataListItems(this, eref.List, query).FirstOrDefault();
		if (val == null)
		{
			EntityTracker.Delete(entity, EntityState.Deleted);
			return;
		}
		ObjectChangeConflict objectChangeConflict = new ObjectChangeConflict(eref);
		objectChangeConflict.InitializeMemberChangeConflicts(val);
		objectChangeConflict.Resolve(mode);
	}

	internal virtual SPItemMappingInfo GetItemMappingInfo(Type entityType, string listName)
	{
		return SPItemMappingInfo.Create(entityType);
	}

	internal SPDataList GetLatestList(string listName)
	{
		if (!LoadedLists.TryGetValue(listName, out var value))
		{
			ULS.SendTraceTag(6875090u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "List with name = '{0}' cannot be found", new object[1] { listName });
			throw new InvalidOperationException(Resources.GetString("CannotFindList", listName));
		}
		LoadedList loadedList = value.Values.FirstOrDefault();
		if (loadedList.Equals(default(LoadedList)))
		{
			ULS.SendTraceTag(6875091u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "List with name = '{0}' cannot be found", new object[1] { listName });
			throw new InvalidOperationException(Resources.GetString("CannotFindList", listName));
		}
		return loadedList.GetList().DataList;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && dataConnection != null)
			{
				dataConnection.Dispose();
			}
			disposed = true;
		}
	}

	~DataContext()
	{
		Dispose(disposing: false);
	}
}
