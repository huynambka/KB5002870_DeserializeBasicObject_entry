using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyResourceCollection : ICollection, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private PolicyResourceCollection m_Base;

		private int m_Index;

		object IEnumerator.Current => m_Base[m_Index];

		internal Enumerator(PolicyResourceCollection policyResourceCollection)
		{
			m_Base = policyResourceCollection;
			m_Index = -1;
		}

		bool IEnumerator.MoveNext()
		{
			m_Index++;
			if (m_Base.IsDirty)
			{
				throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
			}
			return m_Index < m_Base.Count;
		}

		void IEnumerator.Reset()
		{
			m_Index = -1;
		}
	}

	private string m_featureId;

	private PolicyConfigService m_policyConfigService;

	private SortedList m_SortedList;

	public PolicyResource this[string Id]
	{
		get
		{
			if (!m_policyConfigService.m_resourcesList.ContainsKey(Id))
			{
				return null;
			}
			string xmlDefinition = m_policyConfigService.m_resourcesList[Id];
			return new PolicyResource(this, xmlDefinition);
		}
	}

	public PolicyResource this[int index]
	{
		get
		{
			if (index < 0 || index > m_SortedList.Count)
			{
				return null;
			}
			string id = (string)m_SortedList.GetByIndex(index);
			return this[id];
		}
	}

	public int Count => m_SortedList.Count;

	public bool IsDirty => false;

	public bool IsSynchronized => false;

	public object SyncRoot => this;

	internal PolicyResourceCollection(string featureId)
	{
		m_featureId = featureId;
		m_policyConfigService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(PolicyConfigService.ServiceName);
		if (!((SPPersistedObject)(object)m_policyConfigService != (SPPersistedObject)null))
		{
			return;
		}
		m_SortedList = new SortedList();
		foreach (string value in m_policyConfigService.m_resourcesList.Values)
		{
			PolicyResource policyResource = new PolicyResource(null, value);
			if (policyResource.FeatureId == m_featureId)
			{
				m_SortedList.Add(policyResource.Id, policyResource.Id);
			}
		}
	}

	public static void Add(string xmlManifest)
	{
		PolicyConfigService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(PolicyConfigService.ServiceName);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			Add(value, fDeferredUpdate: false, xmlManifest);
		}
	}

	public static void Add(PolicyConfigService service, bool fDeferredUpdate, string xmlManifest)
	{
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		PolicyResource.ValidateManifest(xmlManifest, out var strID);
		if (!service.m_resourcesList.ContainsKey(strID))
		{
			service.m_resourcesList.Add(strID, xmlManifest);
			if (!fDeferredUpdate)
			{
				((SPPersistedObject)service).Update();
			}
			return;
		}
		throw new InvalidOperationException("There is already a policy resource with this id.");
	}

	public static void Delete(string Id)
	{
		PolicyConfigService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(PolicyConfigService.ServiceName);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			if (!value.m_resourcesList.ContainsKey(Id))
			{
				throw new InvalidOperationException("There is no such policy resource.");
			}
			value.m_resourcesList.Remove(Id);
			((SPPersistedObject)value).Update();
		}
	}

	internal void UpdateItem(string Id, string xmlDefinition)
	{
		m_policyConfigService.m_resourcesList.Remove(Id);
		m_policyConfigService.m_resourcesList.Add(Id, xmlDefinition);
		((SPPersistedObject)m_policyConfigService).Update();
	}

	public void CopyTo(Array array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (array.Rank != 1 || Count + index > array.Length)
		{
			throw new ArgumentException("array");
		}
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public IEnumerator GetEnumerator()
	{
		return new Enumerator(this);
	}
}
