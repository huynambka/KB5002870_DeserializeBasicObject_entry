using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003425 RID: 13349
	internal class SyncRecordCollection : ICollection<SyncRecordBase>, IEnumerable<SyncRecordBase>, IEnumerable
	{
		// Token: 0x0601F24F RID: 127567 RVA: 0x00AB62CD File Offset: 0x00AB44CD
		protected void ThrowIfReadOnly()
		{
			if (this.m_isReadOnly)
			{
				throw new SyncInvalidOperationException("SyncRecordCollection.ThrowIfReadOnly: collection is read only.");
			}
		}

		// Token: 0x0601F250 RID: 127568 RVA: 0x00AB6300 File Offset: 0x00AB4500
		public IEnumerable<SyncRecordBase> GetChildren(string parentKey)
		{
			ULS.SendTraceTag(3762115U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Fetching children: ParentResourceId:{0}", new object[] { parentKey });
			if (this.m_childrenListMap != null)
			{
				List<SyncRecordBase> list = null;
				this.m_childrenListMap.TryGetValue(parentKey, out list);
				return list;
			}
			return this.m_orderedRecordList.Where<SyncRecordBase>((SyncRecordBase record) => record.ParentKey == parentKey);
		}

		// Token: 0x0601F251 RID: 127569 RVA: 0x00AB6380 File Offset: 0x00AB4580
		public void FinalizeCollection()
		{
			using (new SPMonitoredScope("SyncRecordCollection.CalculateParentIdentifiers"))
			{
				if (this.IsReadOnly)
				{
					throw new SyncInvalidOperationException("Parent identifier has already been set. The collection is read only now.");
				}
				if (this.Count != 0 && !this.EmitFlatRecords)
				{
					if (this.RootRecord == null)
					{
						throw new SyncInvalidOperationException("Parent identifiers cannot be calculated for a collection without a RootRecord. root record is null.");
					}
					List<SyncRecordBase> list = new List<SyncRecordBase>();
					foreach (SyncRecordBase syncRecordBase in this)
					{
						if (syncRecordBase != this.RootRecord && (syncRecordBase.ParentKey == null || !this.m_itemMap.ContainsKey(syncRecordBase.ParentKey)))
						{
							list.Add(syncRecordBase);
						}
					}
					if (list.Count > 0)
					{
						ULS.SendTraceTag(3762120U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Processing {0} orphan records", new object[] { list.Count });
						foreach (SyncRecordBase syncRecordBase2 in list)
						{
							ULS.SendTraceTag(4530583U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "CalculateParentIdentifiersAndSetReadOnly: RecordOrphan: ResourceID:[{0}] ParentResourceID[{1}] ItemType:[{2}] IsDeleted:[{3}] Key:[{4}] ParentKey:[{5}]", new object[] { syncRecordBase2.ResourceID, syncRecordBase2.ParentResourceID, syncRecordBase2.ItemType, syncRecordBase2.IsDeleted, syncRecordBase2.Key, syncRecordBase2.ParentKey });
							if (syncRecordBase2.IsDeleted)
							{
								if (syncRecordBase2.ParentKey == null || !this.m_itemMap.ContainsKey(syncRecordBase2.ParentKey))
								{
									ULS.SendTraceTag(3762121U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "Re-parenting orphan delete ({0}) to root record ({1})", new object[]
									{
										syncRecordBase2.ResourceID,
										this.RootRecord.ResourceID
									});
									ULS.SendTraceTag(4530584U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.VerboseEx, "CalculateParentIdentifiersAndSetReadOnly: ReParenting: ResourceID:[{0}] ParentResourceID[{1}] ItemType:[{2}] IsDeleted:[{3}] Key:[{4}] ParentKey:[{5}]", new object[] { syncRecordBase2.ResourceID, syncRecordBase2.ParentResourceID, syncRecordBase2.ItemType, syncRecordBase2.IsDeleted, syncRecordBase2.Key, syncRecordBase2.ParentKey });
									syncRecordBase2.ParentKey = this.RootRecord.ResourceID;
								}
							}
							else
							{
								ULS.SendTraceTag(3762123U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Unexpected orphan record found in results set: '{0}'", new object[] { syncRecordBase2.ResourceID });
								this.Remove(syncRecordBase2);
							}
						}
					}
					if (!SyncRecordCollection.DisableOfficeMain3375250Fix)
					{
						this.PopulateChildrenLists();
					}
					this.IsReadOnly = true;
				}
			}
		}

		// Token: 0x0601F252 RID: 127570 RVA: 0x00AB6684 File Offset: 0x00AB4884
		private void PopulateChildrenLists()
		{
			this.m_childrenListMap = new Dictionary<string, List<SyncRecordBase>>();
			foreach (SyncRecordBase syncRecordBase in this)
			{
				if (syncRecordBase != this.RootRecord)
				{
					List<SyncRecordBase> list = null;
					if (!this.m_childrenListMap.TryGetValue(syncRecordBase.ParentKey, out list))
					{
						list = new List<SyncRecordBase>();
						this.m_childrenListMap[syncRecordBase.ParentKey] = list;
					}
					list.Add(syncRecordBase);
				}
			}
		}

		// Token: 0x1700A085 RID: 41093
		// (get) Token: 0x0601F253 RID: 127571 RVA: 0x00AB6710 File Offset: 0x00AB4910
		private static bool DisableOfficeMain3375250Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(SyncRecordCollection.s_DisableOfficeMain3375250Fix, "10/05/2017", "DisableOfficeMain3375250Fix");
			}
		}

		// Token: 0x0601F254 RID: 127572 RVA: 0x00AB6728 File Offset: 0x00AB4928
		private string GetCollisionID(SyncRecordBase record)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { record.ParentResourceID, record.RelationshipName });
		}

		// Token: 0x0601F255 RID: 127573 RVA: 0x00AB6760 File Offset: 0x00AB4960
		private void CheckForCollision(SyncRecordBase item)
		{
			string collisionID = this.GetCollisionID(item);
			if (this.m_collisionDetectionMap.ContainsKey(collisionID))
			{
				SyncRecordBase syncRecordBase = this.m_collisionDetectionMap[collisionID];
				if (syncRecordBase.IsDeleted || item.IsDeleted)
				{
					if (!item.IsDeleted)
					{
						this.m_collisionDetectionMap[collisionID] = item;
					}
					return;
				}
				ULS.SendTraceTag(4847561U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Items which share the same path were added to the collection: ParentID={0}", new object[] { item.ParentResourceID });
				if (syncRecordBase.ResourceID != item.ResourceID)
				{
					ULS.SendTraceTag(4847562U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Multiple non-deleted items were added to the collection with the same ParentResourceID and RelationshipName.Collision A: ParentID={0} ID={1}; Deleted={2}  Collision B: ParentID={3}; ID={4}; Deleted={5}", new object[] { syncRecordBase.ParentResourceID, syncRecordBase.ResourceID, syncRecordBase.IsDeleted, item.ParentResourceID, item.ResourceID, item.IsDeleted });
					throw new SyncInvalidOperationException("Multiple non-deleted items were added to the collection with the same ParentResourceID and RelationshipName.");
				}
			}
			else
			{
				this.m_collisionDetectionMap[collisionID] = item;
			}
		}

		// Token: 0x1700A086 RID: 41094
		// (get) Token: 0x0601F256 RID: 127574 RVA: 0x00AB6869 File Offset: 0x00AB4A69
		// (set) Token: 0x0601F257 RID: 127575 RVA: 0x00AB6871 File Offset: 0x00AB4A71
		public SyncToken SyncToken
		{
			get
			{
				return this.m_syncToken;
			}
			set
			{
				this.ThrowIfReadOnly();
				this.m_syncToken = value;
			}
		}

		// Token: 0x1700A087 RID: 41095
		public SyncRecordBase this[string uniqueKey]
		{
			get
			{
				return this.m_itemMap[uniqueKey];
			}
		}

		// Token: 0x1700A088 RID: 41096
		// (get) Token: 0x0601F259 RID: 127577 RVA: 0x00AB688E File Offset: 0x00AB4A8E
		// (set) Token: 0x0601F25A RID: 127578 RVA: 0x00AB6898 File Offset: 0x00AB4A98
		public SyncRecord RootRecord
		{
			get
			{
				return this.m_rootRecord;
			}
			set
			{
				string text = ((value != null) ? value.ResourceID : "null");
				ULS.SendTraceTag(3762125U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Attaching root folder record to query results: {0}", new object[] { text });
				this.ThrowIfReadOnly();
				this.m_rootRecord = value;
			}
		}

		// Token: 0x0601F25B RID: 127579 RVA: 0x00AB68E8 File Offset: 0x00AB4AE8
		public void Add(SyncRecordBase item)
		{
			this.ThrowIfReadOnly();
			bool flag = false;
			if (item == null)
			{
				throw new SyncInvalidOperationException("Cannot add null record to collection");
			}
			if (string.IsNullOrEmpty(item.UniqueKey))
			{
				throw new SyncInvalidOperationException("Cannot add record to collection with null UniqueKey");
			}
			if (this.m_itemMap.ContainsKey(item.UniqueKey))
			{
				if (!string.Equals(this.m_itemMap[item.UniqueKey].ResourceID, item.ResourceID, StringComparison.Ordinal))
				{
					throw new SyncInvalidOperationException("UniqueKey collision SyncRecordCollection with different ResourceIDs");
				}
				foreach (SyncRecordBase syncRecordBase in this.m_orderedRecordList)
				{
					if (item.AreEquivalentForSync(syncRecordBase))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				this.m_orderedRecordList.Add(item);
				this.m_itemMap[item.UniqueKey] = item;
				this.CheckForCollision(item);
			}
		}

		// Token: 0x0601F25C RID: 127580 RVA: 0x00AB69DC File Offset: 0x00AB4BDC
		public void AddRange(List<SyncRecordBase> items)
		{
			this.ThrowIfReadOnly();
			foreach (SyncRecordBase syncRecordBase in items)
			{
				this.Add(syncRecordBase);
			}
		}

		// Token: 0x0601F25D RID: 127581 RVA: 0x00AB6A30 File Offset: 0x00AB4C30
		public void Clear()
		{
			this.ThrowIfReadOnly();
			this.m_orderedRecordList.Clear();
			this.m_itemMap.Clear();
			this.m_collisionDetectionMap.Clear();
		}

		// Token: 0x0601F25E RID: 127582 RVA: 0x00AB6A59 File Offset: 0x00AB4C59
		public bool Contains(SyncRecordBase item)
		{
			return this.m_itemMap.ContainsKey(item.UniqueKey);
		}

		// Token: 0x0601F25F RID: 127583 RVA: 0x00AB6A6C File Offset: 0x00AB4C6C
		public void CopyTo(SyncRecordBase[] array, int arrayIndex)
		{
			this.m_orderedRecordList.CopyTo(array, arrayIndex);
		}

		// Token: 0x1700A089 RID: 41097
		// (get) Token: 0x0601F260 RID: 127584 RVA: 0x00AB6A7B File Offset: 0x00AB4C7B
		public int Count
		{
			get
			{
				return this.m_orderedRecordList.Count;
			}
		}

		// Token: 0x1700A08A RID: 41098
		// (get) Token: 0x0601F261 RID: 127585 RVA: 0x00AB6A88 File Offset: 0x00AB4C88
		// (set) Token: 0x0601F262 RID: 127586 RVA: 0x00AB6A90 File Offset: 0x00AB4C90
		public bool IsReadOnly
		{
			get
			{
				return this.m_isReadOnly;
			}
			set
			{
				if (this.m_isReadOnly != value)
				{
					this.ThrowIfReadOnly();
					this.m_isReadOnly = value;
				}
			}
		}

		// Token: 0x1700A08B RID: 41099
		// (get) Token: 0x0601F263 RID: 127587 RVA: 0x00AB6AA8 File Offset: 0x00AB4CA8
		// (set) Token: 0x0601F264 RID: 127588 RVA: 0x00AB6AB0 File Offset: 0x00AB4CB0
		public bool EmitPermissions { get; set; }

		// Token: 0x1700A08C RID: 41100
		// (get) Token: 0x0601F265 RID: 127589 RVA: 0x00AB6AB9 File Offset: 0x00AB4CB9
		// (set) Token: 0x0601F266 RID: 127590 RVA: 0x00AB6AC1 File Offset: 0x00AB4CC1
		public bool EmitIrm { get; set; }

		// Token: 0x1700A08D RID: 41101
		// (get) Token: 0x0601F267 RID: 127591 RVA: 0x00AB6ACA File Offset: 0x00AB4CCA
		// (set) Token: 0x0601F268 RID: 127592 RVA: 0x00AB6AD2 File Offset: 0x00AB4CD2
		public bool EmitFlatRecords { get; set; }

		// Token: 0x0601F269 RID: 127593 RVA: 0x00AB6ADB File Offset: 0x00AB4CDB
		public bool Remove(SyncRecordBase item)
		{
			this.ThrowIfReadOnly();
			this.m_orderedRecordList.Remove(item);
			this.m_collisionDetectionMap.Remove(this.GetCollisionID(item));
			return this.m_itemMap.Remove(item.ResourceID);
		}

		// Token: 0x0601F26A RID: 127594 RVA: 0x00AB6B14 File Offset: 0x00AB4D14
		public IEnumerator<SyncRecordBase> GetEnumerator()
		{
			return this.m_orderedRecordList.GetEnumerator();
		}

		// Token: 0x0601F26B RID: 127595 RVA: 0x00AB6B26 File Offset: 0x00AB4D26
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_orderedRecordList.GetEnumerator();
		}

		// Token: 0x04019A15 RID: 104981
		private List<SyncRecordBase> m_orderedRecordList = new List<SyncRecordBase>();

		// Token: 0x04019A16 RID: 104982
		private Dictionary<string, SyncRecordBase> m_itemMap = new Dictionary<string, SyncRecordBase>();

		// Token: 0x04019A17 RID: 104983
		private Dictionary<string, SyncRecordBase> m_collisionDetectionMap = new Dictionary<string, SyncRecordBase>();

		// Token: 0x04019A18 RID: 104984
		private Dictionary<string, List<SyncRecordBase>> m_childrenListMap;

		// Token: 0x04019A19 RID: 104985
		private bool m_isReadOnly;

		// Token: 0x04019A1A RID: 104986
		private SyncToken m_syncToken;

		// Token: 0x04019A1B RID: 104987
		private SyncRecord m_rootRecord;

		// Token: 0x04019A1C RID: 104988
		private static Guid s_DisableOfficeMain3375250Fix = new Guid("5F0AE521-63BA-4CA7-8FEE-324DAAF3633A");
	}
}
