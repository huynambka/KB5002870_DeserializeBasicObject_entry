using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPPersistedObjectDerivedCollectionCacheState
{
	private long m_configVersion = SPConstants.InvalidRowVersion;

	private List<SPPersistedObjectContainerFields> m_ocfByParentIdAndId;

	private List<SPPersistedObjectContainerFields> m_ocfById;

	private Dictionary<Guid, SPPersistedObjectContainerFields> m_idToOcfDict;

	private List<SPPersistedObjectDependencyRecord> m_dependencyRecords;

	private Dictionary<Guid, SPPersistedObjectClassRecord> m_classDict;

	private object m_mutex = new object();

	private object m_mutex_hashtable = new object();

	public long ConfigVersion
	{
		get
		{
			return m_configVersion;
		}
		set
		{
			m_configVersion = value;
		}
	}

	public List<SPPersistedObjectContainerFields> ByParentIdAndId
	{
		get
		{
			return m_ocfByParentIdAndId;
		}
		set
		{
			m_ocfByParentIdAndId = value;
		}
	}

	public List<SPPersistedObjectContainerFields> ById
	{
		get
		{
			if (m_ocfById == null && m_ocfByParentIdAndId != null)
			{
				ULS.SendTraceTag(25262146u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCacheState.ById: Falling back functionalities activated.");
				lock (m_mutex)
				{
					if (m_ocfById == null && m_ocfByParentIdAndId != null)
					{
						m_ocfById = new List<SPPersistedObjectContainerFields>(m_ocfByParentIdAndId);
						m_ocfById.Sort(new SPPOCFComparerById());
					}
				}
			}
			return m_ocfById;
		}
		set
		{
			m_ocfById = value;
		}
	}

	public Dictionary<Guid, SPPersistedObjectContainerFields> ByIdDict
	{
		get
		{
			if (m_idToOcfDict == null && m_ocfByParentIdAndId != null)
			{
				ULS.SendTraceTag(25262147u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPPersistedObjectDerivedCollectionCacheState.ById: Falling back functionalities activated for object container hashtable.");
				lock (m_mutex_hashtable)
				{
					if (m_idToOcfDict == null && m_ocfByParentIdAndId != null)
					{
						int count = m_ocfByParentIdAndId.Count;
						m_idToOcfDict = new Dictionary<Guid, SPPersistedObjectContainerFields>(count);
						foreach (SPPersistedObjectContainerFields item in m_ocfByParentIdAndId)
						{
							if (!m_idToOcfDict.ContainsKey(item.Id))
							{
								m_idToOcfDict.Add(item.Id, item);
								continue;
							}
							ULS.SendTraceTag(25262148u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCacheState.ByIdDict: Invalid data - id {0} was duplicated in the list.", item.Id);
						}
					}
				}
			}
			return m_idToOcfDict;
		}
	}

	public List<SPPersistedObjectDependencyRecord> DependencyRecords
	{
		get
		{
			return m_dependencyRecords;
		}
		set
		{
			m_dependencyRecords = value;
		}
	}

	public Dictionary<Guid, SPPersistedObjectClassRecord> ClassDict
	{
		get
		{
			return m_classDict;
		}
		set
		{
			m_classDict = value;
		}
	}

	public SPPersistedObjectDerivedCollectionCacheState()
	{
	}

	public SPPersistedObjectDerivedCollectionCacheState(long configVersion, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, List<SPPersistedObjectDependencyRecord> dependencyRecords, List<SPPersistedObjectContainerFields> objectContainerFields)
	{
		m_configVersion = configVersion;
		m_classDict = classDict;
		m_dependencyRecords = dependencyRecords;
		m_ocfByParentIdAndId = objectContainerFields;
		m_idToOcfDict = new Dictionary<Guid, SPPersistedObjectContainerFields>(objectContainerFields?.Count ?? 0);
		foreach (SPPersistedObjectContainerFields objectContainerField in objectContainerFields)
		{
			if (!m_idToOcfDict.ContainsKey(objectContainerField.Id))
			{
				m_idToOcfDict.Add(objectContainerField.Id, objectContainerField);
				continue;
			}
			ULS.SendTraceTag(25262145u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPPersistedObjectDerivedCollectionCacheState constructor: Invalid data - id {0} was duplicated in the list.", objectContainerField.Id);
		}
	}

	public SPPersistedObjectDerivedCollectionCacheState(long configVersion, Dictionary<Guid, SPPersistedObjectClassRecord> classDict, List<SPPersistedObjectDependencyRecord> dependencyRecords, List<SPPersistedObjectContainerFields> objectContainerFields, List<SPPersistedObjectContainerFields> objectContainerFieldsById)
	{
		m_configVersion = configVersion;
		m_classDict = classDict;
		m_dependencyRecords = dependencyRecords;
		m_ocfByParentIdAndId = objectContainerFields;
		m_ocfById = objectContainerFieldsById;
		if (m_ocfById == null)
		{
			m_ocfById = new List<SPPersistedObjectContainerFields>(objectContainerFields);
			m_ocfById.Sort(new SPPOCFComparerById());
		}
	}
}
