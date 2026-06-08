using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class EgregiousMonitoredScope : SPSimpleUsageEvent
{
	internal string Name;

	internal string ParentName;

	internal long Duration;

	internal long CpuDuration;

	internal int QueryCount;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Name", Name);
			dictionary.Add("ParentName", ParentName);
			dictionary.Add("Duration", Duration);
			dictionary.Add("CpuDuration", CpuDuration);
			dictionary.Add("QueryCount", QueryCount);
			return dictionary;
		}
	}

	public EgregiousMonitoredScope(string pName, string pParentName, long pDuration, long pCpuDuration, int pQueryCount)
	{
		Name = pName;
		ParentName = pParentName;
		Duration = pDuration;
		CpuDuration = pCpuDuration;
		QueryCount = pQueryCount;
	}

	internal EgregiousMonitoredScope()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("EgregiousMonitoredScope", PropertyDictionary);
	}

	public static void WriteLog(string pName, string pParentName, long pDuration, long pCpuDuration, int pQueryCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Name", pName);
		dictionary.Add("ParentName", pParentName);
		dictionary.Add("Duration", pDuration);
		dictionary.Add("CpuDuration", pCpuDuration);
		dictionary.Add("QueryCount", pQueryCount);
		SPSimpleUsageEventLog.WriteLog("EgregiousMonitoredScope", dictionary);
	}
}
