using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Linq.Provider;

namespace Microsoft.SharePoint.Linq;

internal class EntityTracker
{
	private class WeakEntityNotifyHandler
	{
		public EntityTracker EntityTracker { get; private set; }

		public EntityRef EntityRef { get; private set; }

		public WeakEntityNotifyHandler(EntityTracker entityTracker, EntityRef entityRef)
		{
			EntityTracker = entityTracker;
			EntityRef = entityRef;
		}

		public void PropertyChangedEventHandler(object sender, PropertyChangedEventArgs e)
		{
			EntityTracker.WeakEntityChanged(EntityRef);
		}
	}

	private struct WeakEntityRef
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct WeakEntityRefEqualityComparer : IEqualityComparer<WeakEntityRef>
		{
			public bool Equals(WeakEntityRef x, WeakEntityRef y)
			{
				return object.ReferenceEquals(x.Entity, y.Entity);
			}

			public int GetHashCode(WeakEntityRef x)
			{
				return x.hash;
			}
		}

		private int hash;

		private WeakReference entityOrHandler;

		public static readonly WeakEntityRefEqualityComparer Comparer = default(WeakEntityRefEqualityComparer);

		public EntityRef EntityRef
		{
			get
			{
				if (IsGarbageCollected)
				{
					return null;
				}
				if (entityOrHandler.Target is WeakEntityNotifyHandler weakEntityNotifyHandler)
				{
					return weakEntityNotifyHandler.EntityRef;
				}
				return new EntityRef(entityOrHandler.Target, null, null, null, null);
			}
		}

		private object Entity
		{
			get
			{
				if (IsGarbageCollected)
				{
					return null;
				}
				if (entityOrHandler.Target is WeakEntityNotifyHandler weakEntityNotifyHandler)
				{
					return weakEntityNotifyHandler.EntityRef.Entity;
				}
				return entityOrHandler.Target;
			}
		}

		internal bool IsGarbageCollected => !entityOrHandler.IsAlive;

		private WeakEntityRef(int hash, WeakReference entityOrHandler)
		{
			this.hash = hash;
			this.entityOrHandler = entityOrHandler;
		}

		public static WeakEntityRef AsRef(EntityTracker tracker, EntityRef eref)
		{
			WeakReference weakReference;
			if (eref.ItemMappingInfo.IsUpdatable)
			{
				WeakEntityNotifyHandler weakEntityNotifyHandler = new WeakEntityNotifyHandler(tracker, eref);
				((INotifyPropertyChanged)eref.Entity).PropertyChanged += weakEntityNotifyHandler.PropertyChangedEventHandler;
				weakReference = new WeakReference(weakEntityNotifyHandler);
			}
			else
			{
				weakReference = new WeakReference(eref.Entity);
			}
			return new WeakEntityRef(eref.Hash, weakReference);
		}

		public static WeakEntityRef AsKey(object entity)
		{
			return new WeakEntityRef(entity.GetHashCode(), new WeakReference(entity));
		}
	}

	private class NewEntityRef
	{
		public EntityRef EntityRef { get; private set; }

		public HashSet<string> DependentProperties { get; set; }

		public NewEntityRef(EntityRef entityRef)
		{
			EntityRef = entityRef;
		}
	}

	private DataContext dc;

	private IDictionary<int, EntityRef> entitiesToBeUpdated;

	private IDictionary<int, EntityRef> entitiesToBeInserted;

	private IDictionary<int, EntityRef> entitiesToBeDeleted;

	private Dictionary<EntityId, WeakEntityRef> idToWeakEntity;

	private Dictionary<WeakEntityRef, EntityId> weakEntityToId;

	private IDictionary<SPDataList, IDictionary<int, IList<KeyValuePair<string, DataFile>>>> attachmentsToBeInserted;

	private IDictionary<SPDataList, IDictionary<int, IList<KeyValuePair<string, DataFile>>>> attachmentsToBeUpdated;

	private IDictionary<SPDataList, IDictionary<int, IList<string>>> attachmentsToBeDeleted;

	public EntityTracker(DataContext dc)
	{
		this.dc = dc;
		entitiesToBeUpdated = new Dictionary<int, EntityRef>();
		entitiesToBeInserted = new Dictionary<int, EntityRef>();
		entitiesToBeDeleted = new Dictionary<int, EntityRef>();
		idToWeakEntity = new Dictionary<EntityId, WeakEntityRef>();
		weakEntityToId = new Dictionary<WeakEntityRef, EntityId>(WeakEntityRef.Comparer);
	}

	public void Add(EntityId eid, EntityRef eref)
	{
		WeakEntityRef weakEntityRef = WeakEntityRef.AsRef(this, eref);
		idToWeakEntity[eid] = weakEntityRef;
		weakEntityToId[weakEntityRef] = eid;
	}

	private void Remove(EntityId eid, WeakEntityRef weakEref)
	{
		idToWeakEntity.Remove(eid);
		weakEntityToId.Remove(weakEref);
	}

	internal void Add(object entity, SPDataList list)
	{
		SPItemMappingInfo itemMappingInfo = dc.GetItemMappingInfo(entity.GetType(), list.Name);
		if (itemMappingInfo == null || !itemMappingInfo.IsUpdatable)
		{
			ULS.SendTraceTag(6875212u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Operation is invalid on an unupdatable entity of type '{0}'", new object[1] { entity.GetType().FullName });
			throw new InvalidOperationException(Resources.GetString("InvalidOperationOnUnupdatableEntity", entity.GetType()));
		}
		ITrackEntityState trackEntityState = (ITrackEntityState)entity;
		int hashCode = entity.GetHashCode();
		EntityId eid;
		switch (trackEntityState.EntityState)
		{
		case EntityState.Unchanged:
			if (itemMappingInfo.IdPropertyMap.GetFromEntity(entity) != null)
			{
				ULS.SendTraceTag(6875213u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "New entities cannot have their IDs set. To attach an entity, use Attach");
				throw new InvalidOperationException(Resources.GetString("NewEntityCannotHaveId"));
			}
			if (entitiesToBeInserted.ContainsKey(hashCode))
			{
				ULS.SendTraceTag(6875214u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot insert an entity that already exists, hash '{0}'", new object[1] { hashCode });
				throw new InvalidOperationException(Resources.GetString("CannotInsertExistingEntities"));
			}
			if (TryGetId(entity, out eid))
			{
				ULS.SendTraceTag(6875215u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot insert an entity that already exists, eid '{0}'", new object[1] { eid.HasValue() ? eid.Value() : "null" });
				throw new InvalidOperationException(Resources.GetString("CannotInsertExistingEntities"));
			}
			Add(entity, list, itemMappingInfo, trackEntityState);
			break;
		case EntityState.ToBeInserted:
			if (itemMappingInfo.IdPropertyMap.GetFromEntity(entity) != null)
			{
				ULS.SendTraceTag(6875216u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "New entities cannot have their IDs set. To attach an entity, use Attach");
				throw new InvalidOperationException(Resources.GetString("NewEntityCannotHaveId"));
			}
			if (!entitiesToBeInserted.ContainsKey(hashCode))
			{
				ULS.SendTraceTag(6875217u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot insert untracked entity. Attach entity instead, hash '{0}'", new object[1] { hashCode });
				throw new InvalidOperationException(Resources.GetString("CannotInsertUntrackedEntity"));
			}
			if (TryGetId(entity, out eid))
			{
				ULS.SendTraceTag(6875218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot insert an entity that already exists, eid '{0}'", new object[1] { eid.HasValue() ? eid.Value() : "null" });
				throw new InvalidOperationException(Resources.GetString("CannotInsertExistingEntities"));
			}
			break;
		case EntityState.ToBeRecycled:
		case EntityState.ToBeDeleted:
		{
			if (!entitiesToBeDeleted.Remove(hashCode))
			{
				ULS.SendTraceTag(6875219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot delete untracked entity. Attach entity before calling delete, hash '{0}'", new object[1] { hashCode });
				throw new InvalidOperationException(Resources.GetString("CannotDeleteUntrackedEntity"));
			}
			if (!TryGetId(entity, out eid) || !TryGetRef(eid, out var eref))
			{
				Add(entity, list, itemMappingInfo, trackEntityState);
				break;
			}
			trackEntityState.EntityState = EntityState.Unchanged;
			ITrackOriginalValues trackOriginalValues = (ITrackOriginalValues)entity;
			if (trackOriginalValues.OriginalValues != null && trackOriginalValues.OriginalValues.Count > 0)
			{
				WeakEntityChanged(eref);
			}
			break;
		}
		case EntityState.ToBeUpdated:
			ULS.SendTraceTag(6875220u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot insert updated entities");
			throw new InvalidOperationException(Resources.GetString("CannotInsertUpdatedEntities"));
		case EntityState.Deleted:
			ULS.SendTraceTag(6875221u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot insert deleted entities");
			throw new InvalidOperationException(Resources.GetString("CannotInsertDeletedEntities"));
		default:
			ULS.SendTraceTag(6875222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "InvalidOperation, EntityState '{0}'", new object[1] { trackEntityState.EntityState });
			throw new InvalidOperationException();
		}
	}

	internal void AddAttachment(int id, string fileName, DataFile dataFile, SPDataList list)
	{
		if (attachmentsToBeInserted == null)
		{
			attachmentsToBeInserted = new Dictionary<SPDataList, IDictionary<int, IList<KeyValuePair<string, DataFile>>>>();
		}
		if (!attachmentsToBeInserted.TryGetValue(list, out var value))
		{
			value = new Dictionary<int, IList<KeyValuePair<string, DataFile>>>();
			attachmentsToBeInserted.Add(list, value);
		}
		if (!value.TryGetValue(id, out var value2))
		{
			value2 = new List<KeyValuePair<string, DataFile>>();
			value.Add(id, value2);
		}
		value2.Add(new KeyValuePair<string, DataFile>(fileName, dataFile));
	}

	internal void UpdateAttachment(int id, string fileName, DataFile dataFile, SPDataList list)
	{
		if (!(list is SPServerDataList key))
		{
			string text = string.Empty;
			if (list != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "List Id '{0}', Name '{1}', Url '{2}'", new object[3] { list.Id, list.Name, list.ServerRelativeUrl });
			}
			ULS.SendTraceTag(6875223u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "List is not SPServerDataList list, logMessage '{0}'", new object[1] { text });
			throw new InvalidOperationException();
		}
		if (attachmentsToBeUpdated == null)
		{
			attachmentsToBeUpdated = new Dictionary<SPDataList, IDictionary<int, IList<KeyValuePair<string, DataFile>>>>();
		}
		if (!attachmentsToBeUpdated.TryGetValue(key, out var value))
		{
			value = new Dictionary<int, IList<KeyValuePair<string, DataFile>>>();
			attachmentsToBeUpdated.Add(key, value);
		}
		if (!value.TryGetValue(id, out var value2))
		{
			value2 = new List<KeyValuePair<string, DataFile>>();
			value.Add(id, value2);
		}
		value2.Add(new KeyValuePair<string, DataFile>(fileName, dataFile));
	}

	internal void Attach(object entity, SPDataList list)
	{
		if (TryGetId(entity, out var eid))
		{
			ULS.SendTraceTag(6875224u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot attach entities that are already being tracked, eid '{0}'", new object[1] { eid.HasValue() ? eid.Value() : "null" });
			throw new InvalidOperationException(Resources.GetString("CannotAttachExistingEntities"));
		}
		SPItemMappingInfo itemMappingInfo = dc.GetItemMappingInfo(entity.GetType(), list.Name);
		if (itemMappingInfo == null || !itemMappingInfo.IsUpdatable)
		{
			ULS.SendTraceTag(6875225u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Operation is invalid on an unupdatable entity of type '{0}'", new object[1] { entity.GetType().FullName });
			throw new InvalidOperationException(Resources.GetString("InvalidOperationOnUnupdatableEntity", entity.GetType()));
		}
		ITrackEntityState trackEntityState = (ITrackEntityState)entity;
		EntityRef eref;
		switch (trackEntityState.EntityState)
		{
		case EntityState.ToBeRecycled:
		case EntityState.ToBeDeleted:
		{
			object fromEntity = itemMappingInfo.IdPropertyMap.GetFromEntity(entity);
			if (fromEntity == null)
			{
				ULS.SendTraceTag(6875226u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Entity id cannot be null");
				throw new InvalidOperationException(Resources.GetString("EntityIdCannotBeNull"));
			}
			eid = new EntityId(fromEntity, list.Name);
			if (TryGetRef(eid, out eref))
			{
				ULS.SendTraceTag(6875227u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot attach exsiting entity");
				throw new InvalidOperationException(Resources.GetString("CannotAttachExistingEntities"));
			}
			SPDataQuery query = Util.BuildFetchEntitiesQuery(itemMappingInfo.IdPropertyMap.ToFieldRef(null), eid.GetElementAsEnumerable());
			SPListItem val = SPQueryable.GetSPDataListItems(dc, list, query).FirstOrDefault();
			if (val == null)
			{
				ULS.SendTraceTag(6875228u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot attach deleted entity");
				throw new InvalidOperationException(Resources.GetString("CannotAttachDeletedEntities"));
			}
			eref = new EntityRef(entity, list, val, itemMappingInfo, dc);
			eref.UpdateAssociationFuncs();
			Add(eid, eref);
			Delete(entity, trackEntityState.EntityState);
			break;
		}
		case EntityState.Unchanged:
		case EntityState.ToBeUpdated:
		{
			object fromEntity = itemMappingInfo.IdPropertyMap.GetFromEntity(entity);
			if (fromEntity == null)
			{
				ULS.SendTraceTag(6875229u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Entity id cannot be null");
				throw new InvalidOperationException(Resources.GetString("EntityIdCannotBeNull"));
			}
			eid = new EntityId(fromEntity, list.Name);
			if (TryGetRef(eid, out eref))
			{
				ULS.SendTraceTag(6875230u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot attach existing entity");
				throw new InvalidOperationException(Resources.GetString("CannotAttachExistingEntities"));
			}
			SPDataQuery query = Util.BuildFetchEntitiesQuery(itemMappingInfo.IdPropertyMap.ToFieldRef(null), eid.GetElementAsEnumerable());
			SPListItem val = SPQueryable.GetSPDataListItems(dc, list, query).FirstOrDefault();
			if (val == null)
			{
				ULS.SendTraceTag(6875231u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot attach deleted entity");
				throw new InvalidOperationException(Resources.GetString("CannotAttachDeletedEntities"));
			}
			eref = new EntityRef(entity, list, val, itemMappingInfo, dc);
			eref.UpdateAssociationFuncs();
			Add(eid, eref);
			ITrackOriginalValues trackOriginalValues = (ITrackOriginalValues)entity;
			if (trackOriginalValues.OriginalValues != null && trackOriginalValues.OriginalValues.Count > 0)
			{
				WeakEntityChanged(eref);
			}
			break;
		}
		case EntityState.ToBeInserted:
			if (itemMappingInfo.IdPropertyMap.GetFromEntity(entity) != null)
			{
				ULS.SendTraceTag(6875232u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "New entity cannot have an id");
				throw new InvalidOperationException(Resources.GetString("NewEntityCannotHaveId"));
			}
			if (entitiesToBeInserted.ContainsKey(entity.GetHashCode()))
			{
				ULS.SendTraceTag(6875233u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot attach existing entity");
				throw new InvalidOperationException(Resources.GetString("CannotAttachExistingEntities"));
			}
			Add(entity, list, itemMappingInfo, trackEntityState);
			break;
		case EntityState.Deleted:
			ULS.SendTraceTag(6875234u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot attach deleted entity");
			throw new InvalidOperationException(Resources.GetString("CannotAttachDeletedEntities"));
		default:
			ULS.SendTraceTag(6875235u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid entitystate '{0}'", new object[1] { trackEntityState.EntityState });
			throw new InvalidOperationException();
		}
	}

	private void Add(object entity, SPDataList list, SPItemMappingInfo itemMappingInfo, ITrackEntityState entityState)
	{
		EntityRef entityRef = new EntityRef(entity, list, null, itemMappingInfo, dc);
		entitiesToBeInserted.Add(entityRef.Hash, entityRef);
		entityState.EntityState = EntityState.ToBeInserted;
	}

	public bool TryGetRef(EntityId eid, out EntityRef eref)
	{
		if (!idToWeakEntity.TryGetValue(eid, out var value))
		{
			eref = null;
			return false;
		}
		if (value.IsGarbageCollected)
		{
			eref = null;
			return false;
		}
		eref = value.EntityRef;
		return true;
	}

	public bool TryGetId(object entity, out EntityId eid)
	{
		return weakEntityToId.TryGetValue(WeakEntityRef.AsKey(entity), out eid);
	}

	public void WeakEntityChanged(EntityRef eref)
	{
		ITrackEntityState trackEntityState = (ITrackEntityState)eref.Entity;
		if (!entitiesToBeUpdated.ContainsKey(eref.Hash) && EntityState.Deleted != trackEntityState.EntityState && EntityState.ToBeDeleted != trackEntityState.EntityState && EntityState.ToBeRecycled != trackEntityState.EntityState)
		{
			entitiesToBeUpdated.Add(eref.Hash, eref);
			trackEntityState.EntityState = EntityState.ToBeUpdated;
		}
	}

	public void SubmitChanges(ConflictMode failureMode, bool systemUpdate)
	{
		ValidateMapping();
		SubmitDeletedEntities();
		SubmitDeletedAttachments();
		SubmitNewEntities();
		SubmitNewAttachments();
		SubmitUpdatedEntities(failureMode, systemUpdate);
		SubmitUpdatedAttachments();
	}

	private void ValidateMapping()
	{
		if (entitiesToBeInserted.Count <= 0 && entitiesToBeUpdated.Count <= 0)
		{
			return;
		}
		Dictionary<string, HashSet<string>> dictionary = new Dictionary<string, HashSet<string>>();
		Dictionary<string, HashSet<SPItemMappingInfo>> dictionary2 = new Dictionary<string, HashSet<SPItemMappingInfo>>();
		foreach (EntityRef item in entitiesToBeInserted.Values.Union(entitiesToBeUpdated.Values))
		{
			if (!dictionary2.TryGetValue(item.List.Name, out var value))
			{
				value = new HashSet<SPItemMappingInfo>();
				dictionary2.Add(item.List.Name, value);
			}
			value.Add(item.ItemMappingInfo);
			if (item.ItemMappingInfo.ContentTypeAttribute != null)
			{
				if (!dictionary.TryGetValue(item.List.Name, out var value2))
				{
					value2 = new HashSet<string>();
					dictionary.Add(item.List.Name, value2);
				}
				value2.Add(item.ItemMappingInfo.ContentTypeAttribute.Id);
			}
		}
		foreach (KeyValuePair<string, HashSet<SPItemMappingInfo>> item2 in dictionary2)
		{
			SPDataList latestList = dc.GetLatestList(item2.Key);
			foreach (SPItemMappingInfo item3 in item2.Value)
			{
				PropertyMap[] array = item3.Properties.Where((PropertyMap pm) => AssociationType.Backward != pm.AssociationType).ToArray();
				KeyValuePair<PropertyMap, SPDataField>[] array2 = (from pm in array
					join f in latestList.Fields on pm.InternalName equals f.InternalName
					select new KeyValuePair<PropertyMap, SPDataField>(pm, f)).ToArray();
				if (array2.Length != array.Length)
				{
					ULS.SendTraceTag(6875264u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Columns associated with mappings have been deleted/renamed, validateSet length '{0}', currentFields length '{1}'", new object[2] { array2.Length, array.Length });
					throw new InvalidOperationException(Resources.GetString("ModifiedDeletedColumn"));
				}
				KeyValuePair<PropertyMap, SPDataField>[] array3 = array2;
				for (int num = 0; num < array3.Length; num++)
				{
					KeyValuePair<PropertyMap, SPDataField> keyValuePair = array3[num];
					if (keyValuePair.Key.FieldType != keyValuePair.Value.FieldType && (SPDataFieldType.Text != keyValuePair.Key.FieldType || SPDataFieldType.Note != keyValuePair.Value.FieldType))
					{
						ULS.SendTraceTag(6875265u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Incompatible column types. Previous type: '{0}'. Current type:'{1}'", new object[2]
						{
							keyValuePair.Key.FieldType,
							keyValuePair.Value.FieldType
						});
						throw new InvalidOperationException(Resources.GetString("IncompatibleColumnTypes", keyValuePair.Key.FieldType, keyValuePair.Value.FieldType));
					}
				}
			}
			if (!dictionary.TryGetValue(item2.Key, out var value3))
			{
				continue;
			}
			foreach (string contentTypeAttrId in value3)
			{
				IEnumerable<SPDataContentType> contentTypes = latestList.ContentTypes;
				Func<SPDataContentType, bool> predicate = (SPDataContentType ct) => !ct.Id.StartsWith(contentTypeAttrId, StringComparison.OrdinalIgnoreCase);
				if (contentTypes.All(predicate))
				{
					ULS.SendTraceTag(6875266u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find content type '{0}' on server", new object[1] { contentTypeAttrId });
					throw new InvalidOperationException(Resources.GetString("CannotFindContentType", contentTypeAttrId));
				}
			}
		}
	}

	private void SubmitNewEntities()
	{
		foreach (EntityRef value in entitiesToBeInserted.Values)
		{
			if (EntityState.ToBeInserted == ((ITrackEntityState)value.Entity).EntityState)
			{
				Stack<NewEntityRef> visited = new Stack<NewEntityRef>();
				NewEntityRef newEref = new NewEntityRef(value);
				SubmitNewEntity(newEref, visited);
			}
		}
		entitiesToBeInserted.Clear();
	}

	private void SubmitNewEntity(NewEntityRef newEref, Stack<NewEntityRef> visited)
	{
		visited.Push(newEref);
		ITrackOriginalValues trackOriginalValues = (ITrackOriginalValues)newEref.EntityRef.Entity;
		ProcessAssociatedEntities(newEref, trackOriginalValues, visited);
		if (IsFolderEntity(newEref.EntityRef))
		{
			AddFolder(newEref.EntityRef, trackOriginalValues);
		}
		else if (SPDataBaseType.DocumentLibrary == newEref.EntityRef.List.BaseType)
		{
			AddFile(newEref.EntityRef);
		}
		else
		{
			AddItem(newEref.EntityRef, trackOriginalValues);
		}
		if (newEref.DependentProperties != null)
		{
			string[] array = trackOriginalValues.OriginalValues.Keys.Except(newEref.DependentProperties).ToArray();
			foreach (string key in array)
			{
				trackOriginalValues.OriginalValues.Remove(key);
			}
			WeakEntityChanged(newEref.EntityRef);
		}
		else
		{
			trackOriginalValues.OriginalValues.Clear();
			((ITrackEntityState)newEref.EntityRef.Entity).EntityState = EntityState.Unchanged;
		}
		Add(newEref.EntityRef.ItemMappingInfo.GetId(newEref.EntityRef.Entity, newEref.EntityRef.List.Name), newEref.EntityRef);
		visited.Pop();
	}

	private void ProcessAssociatedEntities(NewEntityRef newEref, ITrackOriginalValues origVals, Stack<NewEntityRef> visited)
	{
		foreach (PropertyMap item in newEref.EntityRef.ItemMappingInfo.Properties.Where((PropertyMap p) => PropertyMapType.Association == p.PropertyMapType && origVals.OriginalValues.ContainsKey(p.MemberName)))
		{
			if (AssociationType.Single == item.AssociationType)
			{
				IBaseEntityRef baseEntityRef = (IBaseEntityRef)item.GetFromEntity(newEref.EntityRef.Entity);
				object untypedEntity = baseEntityRef.GetUntypedEntity();
				if (untypedEntity != null)
				{
					ProcessAssociatedEntity(newEref, visited, item, untypedEntity);
				}
			}
			else if (AssociationType.Multi == item.AssociationType)
			{
				IBaseEntitySet baseEntitySet = (IBaseEntitySet)item.GetFromEntity(newEref.EntityRef.Entity);
				IEnumerable<object> untypedEntities = baseEntitySet.GetUntypedEntities();
				if (untypedEntities == null)
				{
					continue;
				}
				foreach (object item2 in untypedEntities)
				{
					ProcessAssociatedEntity(newEref, visited, item, item2);
				}
			}
			else if (AssociationType.Backward != item.AssociationType)
			{
				ULS.SendTraceTag(6875267u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid association type '{0}'", new object[1] { item.AssociationType });
				throw new InvalidOperationException();
			}
		}
	}

	private void ProcessAssociatedEntity(NewEntityRef newEref, Stack<NewEntityRef> visited, PropertyMap pm, object lookupEntity)
	{
		if (!(lookupEntity is ITrackEntityState trackEntityState))
		{
			ULS.SendTraceTag(6875268u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Invalid association to a non-updatable entity");
			throw new NotSupportedException(Resources.GetString("InvalidAssociationToNonUpdatableEntity"));
		}
		EntityId eid;
		EntityRef eref;
		if (EntityState.ToBeInserted == trackEntityState.EntityState)
		{
			if (!entitiesToBeInserted.TryGetValue(lookupEntity.GetHashCode(), out var lookupEref))
			{
				ULS.SendTraceTag(6875269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "All new entities within an object graph must be added/attached before changes are submitted");
				throw new InvalidOperationException(Resources.GetString("NewEntityNotAdded"));
			}
			if (visited.Any((NewEntityRef e) => e.EntityRef == lookupEref))
			{
				if (newEref.DependentProperties == null)
				{
					newEref.DependentProperties = new HashSet<string>();
				}
				newEref.DependentProperties.Add(pm.MemberName);
			}
			else
			{
				SubmitNewEntity(new NewEntityRef(lookupEref), visited);
			}
		}
		else if (!TryGetId(lookupEntity, out eid) || !TryGetRef(eid, out eref))
		{
			ULS.SendTraceTag(6875270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "All new entities within an object graph must be added/attached before changes are submitted");
			throw new InvalidOperationException(Resources.GetString("NewEntityNotAdded"));
		}
	}

	private void SubmitNewAttachments()
	{
		if (attachmentsToBeInserted == null)
		{
			return;
		}
		foreach (KeyValuePair<SPDataList, IDictionary<int, IList<KeyValuePair<string, DataFile>>>> item in attachmentsToBeInserted)
		{
			if (!(item.Key is SPServerDataList sPServerDataList))
			{
				throw new InvalidOperationException();
			}
			foreach (KeyValuePair<int, IList<KeyValuePair<string, DataFile>>> item2 in item.Value)
			{
				EntityId eid = new EntityId(item2.Key, sPServerDataList.Name);
				EntityRef eref;
				SPListItem val = ((!TryGetRef(eid, out eref)) ? sPServerDataList.List.GetItemById(item2.Key) : eref.Item);
				if (val == null)
				{
					ULS.SendTraceTag(6875271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find list item with ID '{0}'", new object[1] { item2.Key });
					throw new InvalidOperationException(Resources.GetString("CannotFindListItem", item2.Key));
				}
				foreach (KeyValuePair<string, DataFile> item3 in item2.Value)
				{
					DataFile value = item3.Value;
					if (value.WriteStream == null)
					{
						ULS.SendTraceTag(6875272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Write stream cannot be null");
						throw new InvalidOperationException(Resources.GetString("WriteStreamCannotBeNull"));
					}
					if (value.WriteStream.CanWrite)
					{
						ULS.SendTraceTag(6875273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Write stream must be closed before changes are submitted");
						throw new InvalidOperationException(Resources.GetString("WriteStreamMustBeClosed"));
					}
					val.Attachments.Add(item3.Key, value.WriteStream.ToArray());
				}
				Update(val, systemUpdate: false);
			}
		}
		attachmentsToBeInserted.Clear();
	}

	private void SubmitUpdatedAttachments()
	{
		//IL_0247: Expected O, but got Unknown
		if (attachmentsToBeUpdated == null)
		{
			return;
		}
		foreach (KeyValuePair<SPDataList, IDictionary<int, IList<KeyValuePair<string, DataFile>>>> item in attachmentsToBeUpdated)
		{
			if (!(item.Key is SPServerDataList sPServerDataList))
			{
				ULS.SendTraceTag(6875274u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "List is not SPServerDataList");
				throw new InvalidOperationException();
			}
			foreach (KeyValuePair<int, IList<KeyValuePair<string, DataFile>>> item2 in item.Value)
			{
				EntityId eid = new EntityId(item2.Key, sPServerDataList.Name);
				EntityRef eref;
				SPListItem val = ((!TryGetRef(eid, out eref)) ? sPServerDataList.List.GetItemById(item2.Key) : eref.Item);
				if (val == null)
				{
					ULS.SendTraceTag(6875275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find list item with ID '{0}'", new object[1] { item2.Key });
					throw new InvalidOperationException(Resources.GetString("CannotFindListItem", item2.Key));
				}
				foreach (KeyValuePair<string, DataFile> item3 in item2.Value)
				{
					DataFile value = item3.Value;
					if (value.WriteStream == null)
					{
						ULS.SendTraceTag(6875276u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Write stream cannot be null");
						throw new InvalidOperationException(Resources.GetString("WriteStreamCannotBeNull"));
					}
					if (value.WriteStream.CanWrite)
					{
						ULS.SendTraceTag(6875277u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Write stream must be closed before changes are submitted");
						throw new InvalidOperationException(Resources.GetString("WriteStreamMustBeClosed"));
					}
					foreach (string attachment in val.Attachments)
					{
						if (!(attachment == item3.Key))
						{
							continue;
						}
						bool allowUnsafeUpdates = val.ParentList.ParentWeb.AllowUnsafeUpdates;
						try
						{
							if (!RequireDynamicCanary(val.ParentList.ParentWeb))
							{
								val.ParentList.ParentWeb.AllowUnsafeUpdates = true;
							}
							SPFile file = val.ParentList.ParentWeb.GetFile(val.Attachments.UrlPrefix + attachment);
							file.SaveBinary(value.WriteStream.ToArray());
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							Util.LogException(TaggingUtilities.ReserveTag(6875278u), (Exception)(object)ex2);
							throw;
						}
						finally
						{
							val.ParentList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
					}
				}
			}
		}
		attachmentsToBeUpdated.Clear();
	}

	private void SubmitUpdatedEntities(ConflictMode failureMode, bool systemUpdate)
	{
		KeyValuePair<int, EntityRef>[] array = entitiesToBeUpdated.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<int, EntityRef> keyValuePair = array[i];
			try
			{
				ITrackOriginalValues trackOriginalValues = (ITrackOriginalValues)keyValuePair.Value.Entity;
				if (SPDataBaseType.DocumentLibrary == keyValuePair.Value.List.BaseType)
				{
					UpdateFile(keyValuePair.Value, trackOriginalValues, systemUpdate);
				}
				else
				{
					UpdateItem(keyValuePair.Value, trackOriginalValues, systemUpdate);
				}
				trackOriginalValues.OriginalValues.Clear();
				((ITrackEntityState)keyValuePair.Value.Entity).EntityState = EntityState.Unchanged;
				entitiesToBeUpdated.Remove(keyValuePair.Key);
			}
			catch (ChangeConflictException ex)
			{
				if (dc.ChangeConflicts == null)
				{
					dc.ChangeConflicts = new ChangeConflictCollection();
				}
				dc.ChangeConflicts.Add(new ObjectChangeConflict(keyValuePair.Value));
				if (ConflictMode.FailOnFirstConflict == failureMode)
				{
					Util.LogException(TaggingUtilities.ReserveTag(6875279u), ex);
					throw;
				}
			}
		}
	}

	private void SubmitDeletedEntities()
	{
		foreach (EntityRef value2 in entitiesToBeDeleted.Values)
		{
			ITrackEntityState trackEntityState = (ITrackEntityState)value2.Entity;
			EntityRef[] array = entitiesToBeInserted.Values.ToArray();
			foreach (EntityRef eref in array)
			{
				RemoveReferenceToEntity(eref, value2);
			}
			EntityRef[] array2 = (from x in idToWeakEntity.Values
				where !x.IsGarbageCollected
				select x.EntityRef).ToArray();
			foreach (EntityRef eref2 in array2)
			{
				RemoveReferenceToEntity(eref2, value2);
			}
			if (TryGetId(value2.Entity, out var eid) && idToWeakEntity.TryGetValue(eid, out var value))
			{
				if (EntityState.ToBeDeleted == trackEntityState.EntityState)
				{
					Delete(value2.Item);
				}
				else
				{
					Recycle(value2.Item);
				}
				Remove(eid, value);
			}
			trackEntityState.EntityState = EntityState.Deleted;
		}
		if (entitiesToBeDeleted.Count > 0)
		{
			entitiesToBeDeleted.Clear();
		}
	}

	private void SubmitDeletedAttachments()
	{
		if (attachmentsToBeDeleted == null)
		{
			return;
		}
		foreach (KeyValuePair<SPDataList, IDictionary<int, IList<string>>> item in attachmentsToBeDeleted)
		{
			if (!(item.Key is SPServerDataList sPServerDataList))
			{
				ULS.SendTraceTag(6875280u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "List is not SPServerDataList");
				throw new InvalidOperationException();
			}
			foreach (KeyValuePair<int, IList<string>> item2 in item.Value)
			{
				EntityId eid = new EntityId(item2.Key, sPServerDataList.Name);
				EntityRef eref;
				SPListItem val = ((!TryGetRef(eid, out eref)) ? sPServerDataList.List.GetItemById(item2.Key) : eref.Item);
				if (val == null)
				{
					ULS.SendTraceTag(6875281u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SPListItem not found on server");
					throw new InvalidOperationException();
				}
				foreach (string item3 in item2.Value)
				{
					val.Attachments.Delete(item3);
				}
				Update(val, systemUpdate: false);
			}
		}
		attachmentsToBeDeleted.Clear();
	}

	internal void Delete(object entity, EntityState state)
	{
		ITrackEntityState trackEntityState = (ITrackEntityState)entity;
		if (EntityState.Deleted == trackEntityState.EntityState)
		{
			return;
		}
		int hashCode = entity.GetHashCode();
		if (!entitiesToBeDeleted.TryGetValue(hashCode, out var value))
		{
			if (entitiesToBeInserted.TryGetValue(hashCode, out value))
			{
				entitiesToBeInserted.Remove(hashCode);
				entitiesToBeDeleted.Add(hashCode, value);
			}
			else
			{
				if (!TryGetId(entity, out var eid) || !TryGetRef(eid, out value) || !idToWeakEntity.TryGetValue(eid, out var value2))
				{
					ULS.SendTraceTag(6875282u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot delete untracked entity. Attach entity before calling delete");
					throw new InvalidOperationException(Resources.GetString("CannotDeleteUntrackedEntity"));
				}
				entitiesToBeUpdated.Remove(hashCode);
				if (EntityState.Deleted == state)
				{
					entitiesToBeDeleted.Remove(hashCode);
					EntityRef[] array = entitiesToBeInserted.Values.ToArray();
					foreach (EntityRef eref in array)
					{
						RemoveReferenceToEntity(eref, value);
					}
					EntityRef[] array2 = (from e in idToWeakEntity.Values
						where !e.IsGarbageCollected
						select e.EntityRef).ToArray();
					foreach (EntityRef eref2 in array2)
					{
						RemoveReferenceToEntity(eref2, value);
					}
					Remove(eid, value2);
				}
				else
				{
					entitiesToBeDeleted.Add(hashCode, value);
				}
			}
		}
		trackEntityState.EntityState = state;
	}

	internal void DeleteAttachment(int id, string fileName, SPDataList list)
	{
		if (attachmentsToBeDeleted == null)
		{
			attachmentsToBeDeleted = new Dictionary<SPDataList, IDictionary<int, IList<string>>>();
		}
		if (!attachmentsToBeDeleted.TryGetValue(list, out var value))
		{
			value = new Dictionary<int, IList<string>>();
			attachmentsToBeDeleted.Add(list, value);
		}
		if (!value.TryGetValue(id, out var value2))
		{
			value2 = new List<string>();
			value.Add(id, value2);
		}
		value2.Add(fileName);
	}

	internal static void RemoveReferenceToEntity(EntityRef eref, EntityRef deletedEref)
	{
		foreach (PropertyMap item in eref.ItemMappingInfo.Properties.Where((PropertyMap p) => AssociationType.Backward != p.AssociationType && (PropertyMapType.Association == p.PropertyMapType || p.IsLookupId)))
		{
			object fromEntity = item.GetFromEntity(eref.Entity);
			if (fromEntity == null)
			{
				continue;
			}
			if (fromEntity is IBaseEntityRef baseEntityRef)
			{
				if (baseEntityRef.Loaded && deletedEref.Entity == baseEntityRef.GetUntypedEntity())
				{
					baseEntityRef.SetUntypedEntity(null, fireEvents: false);
				}
			}
			else if (fromEntity is IBaseEntitySet baseEntitySet)
			{
				if (!baseEntitySet.Loaded)
				{
					continue;
				}
				object[] array = baseEntitySet.GetUntypedEntities().ToArray();
				foreach (object obj in array)
				{
					if (deletedEref.Entity == obj)
					{
						baseEntitySet.RemoveUntypedEntity(deletedEref.Entity, fireEvents: false);
					}
				}
			}
			else if (fromEntity is IBaseLookupList baseLookupList)
			{
				object[] array2 = baseLookupList.GetUntypedItems().ToArray();
				foreach (object obj2 in array2)
				{
					if (obj2 == deletedEref.ItemMappingInfo.GetId(deletedEref.Entity, deletedEref.List.Name).Value())
					{
						baseLookupList.RemoveUntypedItem(obj2, fireEvents: false);
					}
				}
			}
			else if (fromEntity == deletedEref.ItemMappingInfo.GetId(deletedEref.Entity, deletedEref.List.Name).Value())
			{
				item.SetToEntity(eref.Entity, null);
			}
		}
	}

	internal void AddPropertyChange(EntityRef eref, string propertyName, object originalValue)
	{
		WeakEntityChanged(eref);
		ITrackOriginalValues trackOriginalValues = (ITrackOriginalValues)eref.Entity;
		trackOriginalValues.OriginalValues[propertyName] = originalValue;
	}

	internal void RemovePropertyChange(EntityRef eref, string propertyName)
	{
		ITrackOriginalValues trackOriginalValues = (ITrackOriginalValues)eref.Entity;
		trackOriginalValues.OriginalValues.Remove(propertyName);
		if (trackOriginalValues.OriginalValues.Count() == 0)
		{
			entitiesToBeUpdated.Remove(eref.Hash);
		}
	}

	private static void UpdateFile(EntityRef eref, ITrackOriginalValues origVals, bool systemUpdate)
	{
		//IL_00e0: Expected O, but got Unknown
		DataFile dataFile = eref.RefreshListFileWithEntity(origVals);
		Update(eref.Item, systemUpdate);
		if (dataFile != null && dataFile.WriteStream != null)
		{
			if (dataFile.WriteStream.CanWrite)
			{
				ULS.SendTraceTag(6875283u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Write stream must be closed before changes are submitted");
				throw new InvalidOperationException(Resources.GetString("WriteStreamMustBeClosed"));
			}
			bool allowUnsafeUpdates = eref.Item.ParentList.ParentWeb.AllowUnsafeUpdates;
			try
			{
				if (!RequireDynamicCanary(eref.Item.ParentList.ParentWeb))
				{
					eref.Item.ParentList.ParentWeb.AllowUnsafeUpdates = true;
				}
				eref.Item.File.SaveBinary(dataFile.WriteStream.ToArray());
				eref.Item = eref.Item.ParentList.GetItemById(((SPItem)eref.Item).ID);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				Util.LogException(TaggingUtilities.ReserveTag(6875284u), (Exception)(object)ex2);
				throw;
			}
			finally
			{
				eref.Item.ParentList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		eref.RefreshEntityWithListItem();
	}

	private static void UpdateItem(EntityRef eref, ITrackOriginalValues origVals, bool systemUpdate)
	{
		eref.RefreshListItemWithEntity(origVals);
		Update(eref.Item, systemUpdate);
		eref.RefreshEntityWithListItem();
	}

	private static void Update(SPListItem item, bool systemUpdate)
	{
		//IL_0048: Expected O, but got Unknown
		bool allowUnsafeUpdates = item.ParentList.ParentWeb.AllowUnsafeUpdates;
		try
		{
			if (!RequireDynamicCanary(item.ParentList.ParentWeb))
			{
				item.ParentList.ParentWeb.AllowUnsafeUpdates = true;
			}
			if (systemUpdate)
			{
				item.UpdateOverwriteVersion();
			}
			else
			{
				((SPItem)item).Update();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			Util.LogException(TaggingUtilities.ReserveTag(6875285u), (Exception)(object)ex2);
			if (-2130575305 != ex2.ErrorCode && -2130575338 != ex2.ErrorCode)
			{
				throw;
			}
			throw new ChangeConflictException(((Exception)(object)ex2).Message, (Exception)(object)ex2);
		}
		finally
		{
			item.ParentList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private static void Delete(SPListItem item)
	{
		//IL_003d: Expected O, but got Unknown
		bool allowUnsafeUpdates = item.ParentList.ParentWeb.AllowUnsafeUpdates;
		try
		{
			if (!RequireDynamicCanary(item.ParentList.ParentWeb))
			{
				item.ParentList.ParentWeb.AllowUnsafeUpdates = true;
			}
			((SPItem)item).Delete();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2130575338 != ex2.ErrorCode)
			{
				Util.LogException(TaggingUtilities.ReserveTag(6875286u), (Exception)(object)ex2);
				throw;
			}
		}
		finally
		{
			item.ParentList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private static void Recycle(SPListItem item)
	{
		//IL_003e: Expected O, but got Unknown
		bool allowUnsafeUpdates = item.ParentList.ParentWeb.AllowUnsafeUpdates;
		try
		{
			if (!RequireDynamicCanary(item.ParentList.ParentWeb))
			{
				item.ParentList.ParentWeb.AllowUnsafeUpdates = true;
			}
			item.Recycle();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (-2130575338 != ex2.ErrorCode)
			{
				Util.LogException(TaggingUtilities.ReserveTag(6875287u), (Exception)(object)ex2);
				throw;
			}
		}
		finally
		{
			item.ParentList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private bool IsFolderEntity(EntityRef eref)
	{
		if (eref.ItemMappingInfo.ContentTypeAttribute != null && !string.IsNullOrEmpty(eref.ItemMappingInfo.ContentTypeAttribute.Id) && eref.ItemMappingInfo.ContentTypeAttribute.Id.StartsWith("0x0120", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap != null)
		{
			string text = eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap.GetFromEntity(eref.Entity) as string;
			if (!string.IsNullOrEmpty(text) && text.StartsWith("0x0120", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static void AddFolder(EntityRef eref, ITrackOriginalValues origVals)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		SPList list = ((SPServerDataList)eref.List).List;
		string text = ((eref.ItemMappingInfo.FolderPropertyMap == null) ? null : ((string)eref.ItemMappingInfo.FolderPropertyMap.GetFromEntity(eref.Entity)));
		eref.Item = list.AddItem(text, (SPFileSystemObjectType)1);
		if (eref.ItemMappingInfo.ContentTypeAttribute != null && !string.IsNullOrEmpty(eref.ItemMappingInfo.ContentTypeAttribute.Id))
		{
			((SPItem)eref.Item)["ContentTypeId"] = (object)new SPContentTypeId(eref.ItemMappingInfo.ContentTypeAttribute.Id);
		}
		else if (eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap != null)
		{
			string text2 = eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap.GetFromEntity(eref.Entity) as string;
			if (!string.IsNullOrEmpty(text2))
			{
				((SPItem)eref.Item)["ContentTypeId"] = (object)new SPContentTypeId(text2);
			}
		}
		eref.RefreshListItemWithEntity(origVals);
		Update(eref.Item, systemUpdate: false);
		eref.Item = eref.Item.ParentList.GetItemById(((SPItem)eref.Item).ID);
		eref.RefreshEntityWithListItem();
	}

	private static void AddFile(EntityRef eref)
	{
		//IL_01df: Expected O, but got Unknown
		SPList list = ((SPServerDataList)eref.List).List;
		DataFile dataFile = (DataFile)eref.ItemMappingInfo.FilePropertyMap.GetFromEntity(eref.Entity);
		if (dataFile.WriteStream == null)
		{
			ULS.SendTraceTag(6875288u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Write stream cannot be null");
			throw new InvalidOperationException(Resources.GetString("WriteStreamCannotBeNull"));
		}
		if (dataFile.WriteStream.CanWrite)
		{
			ULS.SendTraceTag(6875289u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Write stream must be closed before changes are submitted");
			throw new InvalidOperationException(Resources.GetString("WriteStreamMustBeClosed"));
		}
		if (string.IsNullOrEmpty(dataFile.GetName()))
		{
			ULS.SendTraceTag(6875290u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "File name cannnot be null");
			throw new InvalidOperationException(Resources.GetString("FileNameCannotBeNull"));
		}
		string text = ((eref.ItemMappingInfo.FolderPropertyMap == null) ? null : ((string)eref.ItemMappingInfo.FolderPropertyMap.GetFromEntity(eref.Entity)));
		SPFolder val = ((text == null) ? list.RootFolder : list.ParentWeb.GetFolder(text));
		Hashtable hashtable = new Hashtable();
		if (eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap != null)
		{
			string value = eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap.GetFromEntity(eref.Entity) as string;
			if (!string.IsNullOrEmpty(value))
			{
				hashtable.Add(eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap.InternalName, value);
			}
		}
		bool allowUnsafeUpdates = list.ParentWeb.AllowUnsafeUpdates;
		try
		{
			if (!RequireDynamicCanary(list.ParentWeb))
			{
				list.ParentWeb.AllowUnsafeUpdates = true;
			}
			SPFile val2 = val.Files.Add(val.Url + "/" + dataFile.GetName(), dataFile.WriteStream.ToArray(), hashtable);
			eref.Item = val2.Item;
			eref.RefreshEntityWithListItem();
			dataFile.File = val2;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			Util.LogException(TaggingUtilities.ReserveTag(6875291u), (Exception)(object)ex2);
			throw;
		}
		finally
		{
			list.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private static bool RequireDynamicCanary(SPWeb web)
	{
		if (web == null)
		{
			ULS.SendTraceTag(6875292u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot get web application's dynamic canary setting");
			throw new InvalidOperationException(Resources.GetString("CannotGetDynamicCanarySetting"));
		}
		return web.RequireDynamicCanary;
	}

	private static void AddItem(EntityRef eref, ITrackOriginalValues origVals)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		SPList list = ((SPServerDataList)eref.List).List;
		string text = ((eref.ItemMappingInfo.FolderPropertyMap == null) ? null : ((string)eref.ItemMappingInfo.FolderPropertyMap.GetFromEntity(eref.Entity)));
		eref.Item = list.AddItem(text, (SPFileSystemObjectType)0);
		if (eref.ItemMappingInfo.ContentTypeAttribute != null && !string.IsNullOrEmpty(eref.ItemMappingInfo.ContentTypeAttribute.Id))
		{
			((SPItem)eref.Item)["ContentTypeId"] = (object)new SPContentTypeId(eref.ItemMappingInfo.ContentTypeAttribute.Id);
		}
		else if (eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap != null)
		{
			string text2 = eref.ItemMappingInfo.DataServiceContentTypeIdPropertyMap.GetFromEntity(eref.Entity) as string;
			if (!string.IsNullOrEmpty(text2))
			{
				((SPItem)eref.Item)["ContentTypeId"] = (object)new SPContentTypeId(text2);
			}
		}
		eref.RefreshListItemWithEntity(origVals);
		Update(eref.Item, systemUpdate: false);
		eref.Item = eref.Item.ParentList.GetItemById(((SPItem)eref.Item).ID);
		eref.RefreshEntityWithListItem();
	}
}
