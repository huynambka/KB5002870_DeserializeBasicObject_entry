using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyFeatureCollection : ICollection, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private PolicyFeatureCollection m_Base;

		private int m_Index;

		object IEnumerator.Current => m_Base[m_Index];

		internal Enumerator(PolicyFeatureCollection policyFeatureCollection)
		{
			m_Base = policyFeatureCollection;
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

	private PolicyConfigService m_policyConfigService;

	private ArrayList m_FeaturesIds;

	public PolicyFeature this[string Id]
	{
		get
		{
			if (!m_policyConfigService.m_featuresList.ContainsKey(Id))
			{
				return null;
			}
			string xmlDefinition = m_policyConfigService.m_featuresList[Id];
			return new PolicyFeature(this, xmlDefinition);
		}
	}

	public PolicyFeature this[int index]
	{
		get
		{
			if (index < 0 || index > m_FeaturesIds.Count)
			{
				return null;
			}
			string id = (string)m_FeaturesIds[index];
			return this[id];
		}
	}

	public int Count => m_FeaturesIds.Count;

	public bool IsDirty => false;

	public bool IsSynchronized => false;

	public object SyncRoot => this;

	internal PolicyFeatureCollection()
	{
		m_policyConfigService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(PolicyConfigService.ServiceName);
		if (!((SPPersistedObject)(object)m_policyConfigService != (SPPersistedObject)null))
		{
			return;
		}
		m_FeaturesIds = new ArrayList();
		foreach (string key in m_policyConfigService.m_featuresList.Keys)
		{
			m_FeaturesIds.Add(key);
		}
	}

	internal bool IsProvisioned()
	{
		return (SPPersistedObject)(object)m_policyConfigService != (SPPersistedObject)null;
	}

	public static void Add(string xmlManifest)
	{
		PolicyConfigService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(PolicyConfigService.ServiceName);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			Add(value, fDeferredUpdate: false, xmlManifest);
		}
	}

	internal static void Add(PolicyConfigService service, bool fDeferredUpdate, string xmlManifest)
	{
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		PolicyFeature.ValidateManifest(xmlManifest, out var strID);
		if (!service.m_featuresList.ContainsKey(strID))
		{
			service.m_featuresList.Add(strID, xmlManifest);
			if (!fDeferredUpdate)
			{
				((SPPersistedObject)service).Update();
			}
			return;
		}
		throw new InvalidOperationException("There is already a policy feature with this id.");
	}

	public static void Delete(string Id)
	{
		PolicyConfigService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(PolicyConfigService.ServiceName);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			if (!value.m_featuresList.ContainsKey(Id))
			{
				throw new InvalidOperationException("There is no such policy feature.");
			}
			value.m_featuresList.Remove(Id);
			((SPPersistedObject)value).Update();
		}
	}

	internal void UpdateItem(string Id, string xmlDefinition)
	{
		m_policyConfigService.m_featuresList.Remove(Id);
		m_policyConfigService.m_featuresList.Add(Id, xmlDefinition);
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
