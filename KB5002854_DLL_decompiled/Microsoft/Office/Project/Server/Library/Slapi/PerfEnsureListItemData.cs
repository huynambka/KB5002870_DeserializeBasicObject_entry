using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class PerfEnsureListItemData : SPSimpleUsageEvent
{
	internal bool UseManagedPipe;

	internal int RowCount;

	internal int ColumnCount;

	internal string ListInternalName;

	internal string ViewName;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("UseManagedPipe", UseManagedPipe);
			dictionary.Add("RowCount", RowCount);
			dictionary.Add("ColumnCount", ColumnCount);
			dictionary.Add("ListInternalName", ListInternalName);
			dictionary.Add("ViewName", ViewName);
			return dictionary;
		}
	}

	public PerfEnsureListItemData(bool pUseManagedPipe, int pRowCount, int pColumnCount, string pListInternalName, string pViewName)
	{
		UseManagedPipe = pUseManagedPipe;
		RowCount = pRowCount;
		ColumnCount = pColumnCount;
		ListInternalName = pListInternalName;
		ViewName = pViewName;
	}

	internal PerfEnsureListItemData()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PerfEnsureListItemData", PropertyDictionary);
	}

	public static void WriteLog(bool pUseManagedPipe, int pRowCount, int pColumnCount, string pListInternalName, string pViewName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("UseManagedPipe", pUseManagedPipe);
		dictionary.Add("RowCount", pRowCount);
		dictionary.Add("ColumnCount", pColumnCount);
		dictionary.Add("ListInternalName", pListInternalName);
		dictionary.Add("ViewName", pViewName);
		SPSimpleUsageEventLog.WriteLog("PerfEnsureListItemData", dictionary);
	}
}
