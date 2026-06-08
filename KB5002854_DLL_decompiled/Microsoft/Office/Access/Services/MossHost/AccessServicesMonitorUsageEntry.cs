using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessServicesMonitorUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_serverName;

	private string m_workload;

	private string m_connectivity;

	private int m_databasesOnline;

	private int m_databasesTotal;

	public string ServerName
	{
		get
		{
			return m_serverName;
		}
		set
		{
			m_serverName = value;
		}
	}

	public string Workload
	{
		get
		{
			return m_workload;
		}
		set
		{
			m_workload = value;
		}
	}

	public string Connectivity
	{
		get
		{
			return m_connectivity;
		}
		set
		{
			m_connectivity = value;
		}
	}

	public int DatabasesOnline
	{
		get
		{
			return m_databasesOnline;
		}
		set
		{
			m_databasesOnline = value;
		}
	}

	public int DatabasesTotal
	{
		get
		{
			return m_databasesTotal;
		}
		set
		{
			m_databasesTotal = value;
		}
	}

	public override Type ParentType => typeof(AccessServicesMonitorUsageProvider);

	public AccessServicesMonitorUsageEntry()
	{
	}

	public AccessServicesMonitorUsageEntry(string serverName, string workload, string connectivity, int databasesOnline, int databasesTotal)
	{
		Initialize(serverName, workload, connectivity, databasesOnline, databasesTotal);
	}

	public AccessServicesMonitorUsageEntry(object[] value)
		: base(value)
	{
		Initialize((string)value[SPUsageEntry.CommonColumnCount], (string)value[SPUsageEntry.CommonColumnCount + 1], (string)value[SPUsageEntry.CommonColumnCount + 2], (int)value[SPUsageEntry.CommonColumnCount + 3], (int)value[SPUsageEntry.CommonColumnCount + 4]);
	}

	private void Initialize(string serverName, string workload, string connectivity, int databasesOnline, int databasesTotal)
	{
		ServerName = serverName;
		Workload = workload;
		Connectivity = connectivity;
		DatabasesOnline = databasesOnline;
		DatabasesTotal = databasesTotal;
	}

	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("Server", (object)ServerName);
		info.AddValue("Workload", (object)Workload);
		info.AddValue("Connectivity", (object)Connectivity);
		info.AddValue("Databases_Online", (object)DatabasesOnline);
		info.AddValue("Databases_Total", (object)DatabasesTotal);
	}
}
