using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("8E8A42A7-A4F4-475b-83B6-DBF2611C5A76")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPPerformanceCategoryDefinition : SPAutoSerializingObject
{
	internal static string s_WebServiceCategory = "SharePoint Foundation";

	internal static string[] s_WebServiceDefaultCounterNames = new string[3] { "Global Heap Size", "Native Heap Count", "Process ID" };

	[Persisted]
	private string m_CategoryName;

	[Persisted]
	private List<string> m_CounterNames;

	[Persisted]
	private string m_ProviderName;

	public string CategoryName
	{
		get
		{
			return m_CategoryName;
		}
		set
		{
			m_CategoryName = value;
		}
	}

	public IList<string> CounterNames => m_CounterNames;

	public string LocalizedCategoryName
	{
		get
		{
			if (string.IsNullOrEmpty(m_CategoryName) || PdhLocalizationNameHelper.IsSystemUseEnglishName())
			{
				return m_CategoryName;
			}
			string text = PdhLocalizationNameHelper.EnglishNameToLocalizationName(m_CategoryName);
			if (text != null)
			{
				return text;
			}
			return m_CategoryName;
		}
	}

	public string ProviderName
	{
		get
		{
			return m_ProviderName;
		}
		set
		{
			m_ProviderName = value;
		}
	}

	public abstract IList<string> InstanceNames { get; }

	public SPPerformanceCategoryDefinition()
	{
	}

	protected SPPerformanceCategoryDefinition(string categoryName, IList<string> counterNames)
	{
		m_CategoryName = categoryName;
		m_CounterNames = new List<string>();
		m_CounterNames.AddRange(counterNames);
	}

	public virtual bool ShouldMonitorInstance(string instanceName)
	{
		return true;
	}

	public virtual void AddInstance(string instanceName)
	{
	}

	public abstract void RemoveInstance(string instanceName);

	public bool ContainsCounter(string counter)
	{
		if (m_CounterNames == null || string.IsNullOrEmpty(counter))
		{
			return false;
		}
		bool result = false;
		foreach (string counterName in m_CounterNames)
		{
			if (counter.Equals(counterName, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public virtual void AddCounter(string counterName)
	{
		if (m_CounterNames == null)
		{
			m_CounterNames = new List<string>();
		}
		if (!CounterNames.Contains(counterName))
		{
			CounterNames.Add(counterName);
		}
	}

	public virtual void RemoveCounter(string counterName)
	{
		if (m_CounterNames == null || string.IsNullOrEmpty(counterName))
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (string counterName2 in m_CounterNames)
		{
			if (!counterName2.Equals(counterName, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(counterName2);
			}
		}
		m_CounterNames = list;
	}
}
