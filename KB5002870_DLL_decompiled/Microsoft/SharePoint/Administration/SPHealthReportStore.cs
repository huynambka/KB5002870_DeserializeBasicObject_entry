using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("708D9802-A6AF-40a2-86A5-F7018D589161")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHealthReportStore : SPPersistedObject
{
	internal const string OBJECTNAME = "HealthReportSQL";

	internal static readonly string TOPACTIVEUSER = SPResource.GetString("TopActiveUserHealthReportName");

	internal static readonly string SLOWESTPAGE = SPResource.GetString("SlowestPagesHealthReportName");

	[Persisted]
	private Dictionary<string, SPHealthReportCreationData> m_CreationData = new Dictionary<string, SPHealthReportCreationData>();

	public static SPHealthReportStore Local
	{
		get
		{
			SPHealthReportStore result = null;
			if (SPFarm.Local != null)
			{
				result = SPFarm.Local.GetChild<SPHealthReportStore>("HealthReportSQL");
			}
			return result;
		}
	}

	public ReadOnlyCollection<SPHealthReportCreationData> AllReports
	{
		get
		{
			List<SPHealthReportCreationData> list = new List<SPHealthReportCreationData>(m_CreationData.Values);
			list.Sort((SPHealthReportCreationData first, SPHealthReportCreationData second) => string.Compare(first.Name, second.Name, StringComparison.CurrentCultureIgnoreCase));
			return new ReadOnlyCollection<SPHealthReportCreationData>(list);
		}
	}

	public void AddHealthReport(SPHealthReportCreationData creationData)
	{
		if (creationData == null)
		{
			throw new ArgumentNullException("creationData");
		}
		m_CreationData[creationData.Name.ToUpperInvariant()] = creationData;
	}

	public void RemoveHealthReport(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (name.Equals(TOPACTIVEUSER, StringComparison.OrdinalIgnoreCase) || name.Equals(SLOWESTPAGE, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(SPResource.GetString("BuiltInReportCannotDelete", name));
		}
		m_CreationData.Remove(name.ToUpperInvariant());
	}

	public bool Contains(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		return m_CreationData.ContainsKey(name.ToUpperInvariant());
	}

	public SPHealthReportCreationData GetReportCreationData(string reportName)
	{
		if (string.IsNullOrEmpty(reportName))
		{
			return null;
		}
		return m_CreationData[reportName.ToUpperInvariant()];
	}

	public SPHealthReportStore(SPPersistedObject parent)
		: base("HealthReportSQL", parent)
	{
		AddHealthReport(new SPHealthReportCreationData(TOPACTIVEUSER, "dbo.proc_GetMostActiveUsers", isStoreProcedure: true, supportSelectWebApplication: true, supportLogTime: true, supportMachineName: true, supportMaxRows: true));
		AddHealthReport(new SPHealthReportCreationData(SLOWESTPAGE, "dbo.proc_GetSlowestPages", isStoreProcedure: true, supportSelectWebApplication: true, supportLogTime: true, supportMachineName: true, supportMaxRows: true));
	}

	public SPHealthReportStore()
	{
	}
}
