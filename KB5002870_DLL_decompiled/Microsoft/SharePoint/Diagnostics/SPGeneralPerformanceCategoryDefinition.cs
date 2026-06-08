using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPGeneralPerformanceCategoryDefinition : SPPerformanceCategoryDefinition
{
	[Persisted]
	private bool m_MonitorAllInstances;

	[Persisted]
	private List<string> m_InstanceNames;

	public override IList<string> InstanceNames
	{
		get
		{
			if (m_MonitorAllInstances)
			{
				List<string> list = new List<string>();
				list.Add("*");
				return list;
			}
			return m_InstanceNames;
		}
	}

	public bool MonitorAllInstances
	{
		get
		{
			return m_MonitorAllInstances;
		}
		set
		{
			m_MonitorAllInstances = value;
		}
	}

	public SPGeneralPerformanceCategoryDefinition()
	{
	}

	public SPGeneralPerformanceCategoryDefinition(string categoryName, IList<string> counterNames)
		: base(categoryName, counterNames)
	{
	}

	public SPGeneralPerformanceCategoryDefinition(string categoryName, IList<string> counterNames, IList<string> instanceNames)
		: base(categoryName, counterNames)
	{
		m_InstanceNames = new List<string>(instanceNames);
	}

	public SPGeneralPerformanceCategoryDefinition(string categoryName, IList<string> counterNames, bool monitorAllInstances)
		: base(categoryName, counterNames)
	{
		m_MonitorAllInstances = monitorAllInstances;
	}

	public override bool ShouldMonitorInstance(string instanceName)
	{
		if (m_MonitorAllInstances)
		{
			return true;
		}
		bool result = false;
		string cleanedInstanceName = CleanupInstanceName(instanceName);
		if (!string.IsNullOrEmpty(instanceName) && m_InstanceNames != null)
		{
			result = m_InstanceNames.Exists((string element) => 0 == string.Compare(cleanedInstanceName, element, StringComparison.OrdinalIgnoreCase));
		}
		return result;
	}

	public override void AddInstance(string instanceName)
	{
		if (!string.IsNullOrEmpty(instanceName))
		{
			if (m_InstanceNames == null)
			{
				m_InstanceNames = new List<string>();
			}
			instanceName = instanceName.ToUpperInvariant();
			if (!ShouldMonitorInstance(instanceName))
			{
				m_InstanceNames.Add(instanceName);
			}
		}
	}

	public override void RemoveInstance(string instanceName)
	{
		if (!string.IsNullOrEmpty(instanceName))
		{
			if (MonitorAllInstances)
			{
				throw new InvalidOperationException("This category definition monitors all instances. Cannot remove a single instance");
			}
			m_InstanceNames.Remove(instanceName.ToUpperInvariant());
		}
	}

	private static string CleanupInstanceName(string instanceName)
	{
		int num = instanceName.IndexOf('#');
		if (num > 0)
		{
			return instanceName.Remove(num);
		}
		return instanceName;
	}
}
