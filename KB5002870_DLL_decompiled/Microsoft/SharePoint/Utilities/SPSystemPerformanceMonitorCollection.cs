using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSystemPerformanceMonitorCollection : IEnumerable<SPSystemPerformanceMonitor>, IEnumerable
{
	private List<SPSystemPerformanceMonitor> m_Monitors = new List<SPSystemPerformanceMonitor>();

	private long m_Version;

	public int Count => m_Monitors.Count;

	internal long Version
	{
		get
		{
			return m_Version;
		}
		set
		{
			m_Version = value;
		}
	}

	public SPSystemPerformanceMonitor this[int iIndex] => m_Monitors[iIndex];

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPSystemPerformanceMonitor> GetEnumerator()
	{
		return m_Monitors.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_Monitors.GetEnumerator();
	}

	public void Add(SPSystemPerformanceMonitor monitor)
	{
		m_Monitors.Add(monitor);
	}

	public void AddRange(SPSystemPerformanceMonitorCollection collection)
	{
		if (collection == null)
		{
			return;
		}
		foreach (SPSystemPerformanceMonitor item in collection)
		{
			Add(item);
		}
	}

	public void RemoveAt(int index)
	{
		m_Monitors.RemoveAt(index);
	}

	public void Clear()
	{
		m_Monitors.Clear();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < m_Monitors.Count; i++)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}\t{1}\n", new object[2]
			{
				i,
				m_Monitors[i].ToString()
			});
		}
		return stringBuilder.ToString();
	}
}
