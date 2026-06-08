using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class SyncRecordCollection : ICollection<SyncRecordBase>, IEnumerable<SyncRecordBase>, IEnumerable
{
	private List<SyncRecordBase> m_orderedRecordList = new List<SyncRecordBase>();

	private Dictionary<string, SyncRecordBase> m_itemMap = new Dictionary<string, SyncRecordBase>();

	private Dictionary<string, SyncRecordBase> m_collisionDetectionMap = new Dictionary<string, SyncRecordBase>();

	private Dictionary<string, List<SyncRecordBase>> m_childrenListMap;

	private bool m_isReadOnly;

	private SyncToken m_syncToken;

	private SyncRecord m_rootRecord;

	private static Guid s_DisableOfficeMain3375250Fix = new Guid("5F0AE521-63BA-4CA7-8FEE-324DAAF3633A");

	private static bool DisableOfficeMain3375250Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3375250Fix, "10/05/2017", "DisableOfficeMain3375250Fix");

	public SyncToken SyncToken
	{
		get
		{
			return m_syncToken;
		}
		set
		{
			ThrowIfReadOnly();
			m_syncToken = value;
		}
	}

	public SyncRecordBase this[string uniqueKey] => m_itemMap[uniqueKey];

	public SyncRecord RootRecord
	{
		get
		{
			return m_rootRecord;
		}
		set
		{
			string text = ((value != null) ? value.ResourceID : "null");
			ULS.SendTraceTag(3762125u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Attaching root folder record to query results: {0}", text);
			ThrowIfReadOnly();
			m_rootRecord = value;
		}
	}

	public int Count => m_orderedRecordList.Count;

	public bool IsReadOnly
	{
		get
		{
			return m_isReadOnly;
		}
		set
		{
			if (m_isReadOnly != value)
			{
				ThrowIfReadOnly();
				m_isReadOnly = value;
			}
		}
	}

	public bool EmitPermissions { get; set; }

	public bool EmitIrm { get; set; }

	public bool EmitFlatRecords { get; set; }

	protected void ThrowIfReadOnly()
	{
		if (m_isReadOnly)
		{
			throw new SyncInvalidOperationException("SyncRecordCollection.ThrowIfReadOnly: collection is read only.");
		}
	}

	public IEnumerable<SyncRecordBase> GetChildren(string parentKey)
	{
		ULS.SendTraceTag(3762115u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Fetching children: ParentResourceId:{0}", parentKey);
		if (m_childrenListMap != null)
		{
			List<SyncRecordBase> value = null;
			m_childrenListMap.TryGetValue(parentKey, out value);
			return value;
		}
		return m_orderedRecordList.Where((SyncRecordBase record) => record.ParentKey == parentKey);
	}

	public void FinalizeCollection()
	{
		using (new SPMonitoredScope("SyncRecordCollection.CalculateParentIdentifiers"))
		{
			if (IsReadOnly)
			{
				throw new SyncInvalidOperationException("Parent identifier has already been set. The collection is read only now.");
			}
			if (Count == 0 || EmitFlatRecords)
			{
				return;
			}
			if (RootRecord == null)
			{
				throw new SyncInvalidOperationException("Parent identifiers cannot be calculated for a collection without a RootRecord. root record is null.");
			}
			List<SyncRecordBase> list = new List<SyncRecordBase>();
			using (IEnumerator<SyncRecordBase> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SyncRecordBase current = enumerator.Current;
					if (current != RootRecord && (current.ParentKey == null || !m_itemMap.ContainsKey(current.ParentKey)))
					{
						list.Add(current);
					}
				}
			}
			if (list.Count > 0)
			{
				ULS.SendTraceTag(3762120u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Processing {0} orphan records", list.Count);
				foreach (SyncRecordBase item in list)
				{
					ULS.SendTraceTag(4530583u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "CalculateParentIdentifiersAndSetReadOnly: RecordOrphan: ResourceID:[{0}] ParentResourceID[{1}] ItemType:[{2}] IsDeleted:[{3}] Key:[{4}] ParentKey:[{5}]", item.ResourceID, item.ParentResourceID, item.ItemType, item.IsDeleted, item.Key, item.ParentKey);
					if (item.IsDeleted)
					{
						if (item.ParentKey == null || !m_itemMap.ContainsKey(item.ParentKey))
						{
							ULS.SendTraceTag(3762121u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "Re-parenting orphan delete ({0}) to root record ({1})", item.ResourceID, RootRecord.ResourceID);
							ULS.SendTraceTag(4530584u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "CalculateParentIdentifiersAndSetReadOnly: ReParenting: ResourceID:[{0}] ParentResourceID[{1}] ItemType:[{2}] IsDeleted:[{3}] Key:[{4}] ParentKey:[{5}]", item.ResourceID, item.ParentResourceID, item.ItemType, item.IsDeleted, item.Key, item.ParentKey);
							item.ParentKey = RootRecord.ResourceID;
						}
					}
					else
					{
						ULS.SendTraceTag(3762123u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Unexpected orphan record found in results set: '{0}'", item.ResourceID);
						Remove(item);
					}
				}
			}
			if (!DisableOfficeMain3375250Fix)
			{
				PopulateChildrenLists();
			}
			IsReadOnly = true;
		}
	}

	private void PopulateChildrenLists()
	{
		m_childrenListMap = new Dictionary<string, List<SyncRecordBase>>();
		using IEnumerator<SyncRecordBase> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SyncRecordBase current = enumerator.Current;
			if (current != RootRecord)
			{
				List<SyncRecordBase> value = null;
				if (!m_childrenListMap.TryGetValue(current.ParentKey, out value))
				{
					value = new List<SyncRecordBase>();
					m_childrenListMap[current.ParentKey] = value;
				}
				value.Add(current);
			}
		}
	}

	private string GetCollisionID(SyncRecordBase record)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { record.ParentResourceID, record.RelationshipName });
	}

	private void CheckForCollision(SyncRecordBase item)
	{
		string collisionID = GetCollisionID(item);
		if (m_collisionDetectionMap.ContainsKey(collisionID))
		{
			SyncRecordBase syncRecordBase = m_collisionDetectionMap[collisionID];
			if (syncRecordBase.IsDeleted || item.IsDeleted)
			{
				if (!item.IsDeleted)
				{
					m_collisionDetectionMap[collisionID] = item;
				}
				return;
			}
			ULS.SendTraceTag(4847561u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Items which share the same path were added to the collection: ParentID={0}", item.ParentResourceID);
			if (syncRecordBase.ResourceID != item.ResourceID)
			{
				ULS.SendTraceTag(4847562u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Multiple non-deleted items were added to the collection with the same ParentResourceID and RelationshipName.Collision A: ParentID={0} ID={1}; Deleted={2}  Collision B: ParentID={3}; ID={4}; Deleted={5}", syncRecordBase.ParentResourceID, syncRecordBase.ResourceID, syncRecordBase.IsDeleted, item.ParentResourceID, item.ResourceID, item.IsDeleted);
				throw new SyncInvalidOperationException("Multiple non-deleted items were added to the collection with the same ParentResourceID and RelationshipName.");
			}
		}
		else
		{
			m_collisionDetectionMap[collisionID] = item;
		}
	}

	public void Add(SyncRecordBase item)
	{
		ThrowIfReadOnly();
		bool flag = false;
		if (item == null)
		{
			throw new SyncInvalidOperationException("Cannot add null record to collection");
		}
		if (string.IsNullOrEmpty(item.UniqueKey))
		{
			throw new SyncInvalidOperationException("Cannot add record to collection with null UniqueKey");
		}
		if (m_itemMap.ContainsKey(item.UniqueKey))
		{
			if (!string.Equals(m_itemMap[item.UniqueKey].ResourceID, item.ResourceID, StringComparison.Ordinal))
			{
				throw new SyncInvalidOperationException("UniqueKey collision SyncRecordCollection with different ResourceIDs");
			}
			foreach (SyncRecordBase orderedRecord in m_orderedRecordList)
			{
				if (item.AreEquivalentForSync(orderedRecord))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			m_orderedRecordList.Add(item);
			m_itemMap[item.UniqueKey] = item;
			CheckForCollision(item);
		}
	}

	public void AddRange(List<SyncRecordBase> items)
	{
		ThrowIfReadOnly();
		foreach (SyncRecordBase item in items)
		{
			Add(item);
		}
	}

	public void Clear()
	{
		ThrowIfReadOnly();
		m_orderedRecordList.Clear();
		m_itemMap.Clear();
		m_collisionDetectionMap.Clear();
	}

	public bool Contains(SyncRecordBase item)
	{
		return m_itemMap.ContainsKey(item.UniqueKey);
	}

	public void CopyTo(SyncRecordBase[] array, int arrayIndex)
	{
		m_orderedRecordList.CopyTo(array, arrayIndex);
	}

	public bool Remove(SyncRecordBase item)
	{
		ThrowIfReadOnly();
		m_orderedRecordList.Remove(item);
		m_collisionDetectionMap.Remove(GetCollisionID(item));
		return m_itemMap.Remove(item.ResourceID);
	}

	public IEnumerator<SyncRecordBase> GetEnumerator()
	{
		return m_orderedRecordList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_orderedRecordList.GetEnumerator();
	}
}
