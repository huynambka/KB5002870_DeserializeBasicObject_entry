using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000971 RID: 2417
	internal class SPPersistedObjectDerivedCollectionCacheState
	{
		// Token: 0x060063D5 RID: 25557 RVA: 0x002EF41E File Offset: 0x002ED61E
		public SPPersistedObjectDerivedCollectionCacheState()
		{
		}

		// Token: 0x060063D6 RID: 25558 RVA: 0x002EF448 File Offset: 0x002ED648
		public SPPersistedObjectDerivedCollectionCacheState(long configVersion, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, List<SPPersistedObjectDependencyRecord> dependencyRecords, List<SPPersistedObjectContainerFields> objectContainerFields)
		{
			this.m_configVersion = configVersion;
			this.m_classDict = classDict;
			this.m_dependencyRecords = dependencyRecords;
			this.m_ocfByParentIdAndId = objectContainerFields;
			int num = ((objectContainerFields == null) ? 0 : objectContainerFields.Count);
			this.m_idToOcfDict = new Dictionary<Guid, SPPersistedObjectContainerFields>(num);
			foreach (SPPersistedObjectContainerFields sppersistedObjectContainerFields in objectContainerFields)
			{
				if (!this.m_idToOcfDict.ContainsKey(sppersistedObjectContainerFields.Id))
				{
					this.m_idToOcfDict.Add(sppersistedObjectContainerFields.Id, sppersistedObjectContainerFields);
				}
				else
				{
					ULS.SendTraceTag(25262145U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCacheState constructor: Invalid data - id {0} was duplicated in the list.", new object[] { sppersistedObjectContainerFields.Id });
				}
			}
		}

		// Token: 0x060063D7 RID: 25559 RVA: 0x002EF548 File Offset: 0x002ED748
		public SPPersistedObjectDerivedCollectionCacheState(long configVersion, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, List<SPPersistedObjectDependencyRecord> dependencyRecords, List<SPPersistedObjectContainerFields> objectContainerFields, List<SPPersistedObjectContainerFields> objectContainerFieldsById)
		{
			this.m_configVersion = configVersion;
			this.m_classDict = classDict;
			this.m_dependencyRecords = dependencyRecords;
			this.m_ocfByParentIdAndId = objectContainerFields;
			this.m_ocfById = objectContainerFieldsById;
			if (this.m_ocfById == null)
			{
				this.m_ocfById = new List<SPPersistedObjectContainerFields>(objectContainerFields);
				this.m_ocfById.Sort(new SPPOCFComparerById());
			}
		}

		// Token: 0x17001C3D RID: 7229
		// (get) Token: 0x060063D8 RID: 25560 RVA: 0x002EF5C7 File Offset: 0x002ED7C7
		// (set) Token: 0x060063D9 RID: 25561 RVA: 0x002EF5CF File Offset: 0x002ED7CF
		public long ConfigVersion
		{
			get
			{
				return this.m_configVersion;
			}
			set
			{
				this.m_configVersion = value;
			}
		}

		// Token: 0x17001C3E RID: 7230
		// (get) Token: 0x060063DA RID: 25562 RVA: 0x002EF5D8 File Offset: 0x002ED7D8
		// (set) Token: 0x060063DB RID: 25563 RVA: 0x002EF5E0 File Offset: 0x002ED7E0
		public List<SPPersistedObjectContainerFields> ByParentIdAndId
		{
			get
			{
				return this.m_ocfByParentIdAndId;
			}
			set
			{
				this.m_ocfByParentIdAndId = value;
			}
		}

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x060063DC RID: 25564 RVA: 0x002EF5EC File Offset: 0x002ED7EC
		// (set) Token: 0x060063DD RID: 25565 RVA: 0x002EF684 File Offset: 0x002ED884
		public List<SPPersistedObjectContainerFields> ById
		{
			get
			{
				if (this.m_ocfById == null && this.m_ocfByParentIdAndId != null)
				{
					ULS.SendTraceTag(25262146U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCacheState.ById: Falling back functionalities activated.");
					lock (this.m_mutex)
					{
						if (this.m_ocfById == null && this.m_ocfByParentIdAndId != null)
						{
							this.m_ocfById = new List<SPPersistedObjectContainerFields>(this.m_ocfByParentIdAndId);
							this.m_ocfById.Sort(new SPPOCFComparerById());
						}
					}
				}
				return this.m_ocfById;
			}
			set
			{
				this.m_ocfById = value;
			}
		}

		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x060063DE RID: 25566 RVA: 0x002EF690 File Offset: 0x002ED890
		public Dictionary<Guid, SPPersistedObjectContainerFields> ByIdDict
		{
			get
			{
				if (this.m_idToOcfDict == null && this.m_ocfByParentIdAndId != null)
				{
					ULS.SendTraceTag(25262147U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCacheState.ById: Falling back functionalities activated for object container hashtable.");
					lock (this.m_mutex_hashtable)
					{
						if (this.m_idToOcfDict == null && this.m_ocfByParentIdAndId != null)
						{
							int count = this.m_ocfByParentIdAndId.Count;
							this.m_idToOcfDict = new Dictionary<Guid, SPPersistedObjectContainerFields>(count);
							foreach (SPPersistedObjectContainerFields sppersistedObjectContainerFields in this.m_ocfByParentIdAndId)
							{
								if (!this.m_idToOcfDict.ContainsKey(sppersistedObjectContainerFields.Id))
								{
									this.m_idToOcfDict.Add(sppersistedObjectContainerFields.Id, sppersistedObjectContainerFields);
								}
								else
								{
									ULS.SendTraceTag(25262148U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCacheState.ByIdDict: Invalid data - id {0} was duplicated in the list.", new object[] { sppersistedObjectContainerFields.Id });
								}
							}
						}
					}
				}
				return this.m_idToOcfDict;
			}
		}

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x060063DF RID: 25567 RVA: 0x002EF7C0 File Offset: 0x002ED9C0
		// (set) Token: 0x060063E0 RID: 25568 RVA: 0x002EF7C8 File Offset: 0x002ED9C8
		public List<SPPersistedObjectDependencyRecord> DependencyRecords
		{
			get
			{
				return this.m_dependencyRecords;
			}
			set
			{
				this.m_dependencyRecords = value;
			}
		}

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x060063E1 RID: 25569 RVA: 0x002EF7D1 File Offset: 0x002ED9D1
		// (set) Token: 0x060063E2 RID: 25570 RVA: 0x002EF7D9 File Offset: 0x002ED9D9
		public Dictionary<Guid, SPPersistedObjectClassRecord> ClassDict
		{
			get
			{
				return this.m_classDict;
			}
			set
			{
				this.m_classDict = value;
			}
		}

		// Token: 0x04003B9A RID: 15258
		private long m_configVersion = (long)SPConstants.InvalidRowVersion;

		// Token: 0x04003B9B RID: 15259
		private List<SPPersistedObjectContainerFields> m_ocfByParentIdAndId;

		// Token: 0x04003B9C RID: 15260
		private List<SPPersistedObjectContainerFields> m_ocfById;

		// Token: 0x04003B9D RID: 15261
		private Dictionary<Guid, SPPersistedObjectContainerFields> m_idToOcfDict;

		// Token: 0x04003B9E RID: 15262
		private List<SPPersistedObjectDependencyRecord> m_dependencyRecords;

		// Token: 0x04003B9F RID: 15263
		private Dictionary<Guid, SPPersistedObjectClassRecord> m_classDict;

		// Token: 0x04003BA0 RID: 15264
		private object m_mutex = new object();

		// Token: 0x04003BA1 RID: 15265
		private object m_mutex_hashtable = new object();
	}
}
