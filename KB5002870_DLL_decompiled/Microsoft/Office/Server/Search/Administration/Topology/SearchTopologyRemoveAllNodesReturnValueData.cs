using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("171db6ce-086b-4eb8-9016-94dea5086150")]
internal class SearchTopologyRemoveAllNodesReturnValueData : SPPersistedObject
{
	[Persisted]
	private bool returnValue;

	public bool ReturnValue
	{
		get
		{
			return returnValue;
		}
		set
		{
			returnValue = value;
		}
	}

	public SearchTopologyRemoveAllNodesReturnValueData()
	{
	}

	private SearchTopologyRemoveAllNodesReturnValueData(string objectName, SPPersistedObject parent)
		: base(objectName, parent)
	{
	}

	public static SearchTopologyRemoveAllNodesReturnValueData GetInstance(SearchServiceApplication searchServiceApplication, string systemName)
	{
		string text = ObjectName(systemName);
		SearchTopologyRemoveAllNodesReturnValueData child = ((SPPersistedObject)searchServiceApplication).GetChild<SearchTopologyRemoveAllNodesReturnValueData>(text);
		if ((SPPersistedObject)(object)child == (SPPersistedObject)null)
		{
			child = new SearchTopologyRemoveAllNodesReturnValueData(text, (SPPersistedObject)(object)searchServiceApplication);
			((SPPersistedObject)child).Update();
		}
		else
		{
			child = ((SPPersistedObject)child).Clone() as SearchTopologyRemoveAllNodesReturnValueData;
		}
		return child;
	}

	public static SearchTopologyRemoveAllNodesReturnValueData GetInstanceWithRetries(SearchServiceApplication searchServiceApplication, string systemName)
	{
		ULS.SendTraceTag(19011221u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Trying to get instance of SearchTopologyRemoveAllNodesReturnValueData for constellation {0}", systemName);
		string text = ObjectName(systemName);
		int num = 30;
		int num2 = 0;
		SearchTopologyRemoveAllNodesReturnValueData searchTopologyRemoveAllNodesReturnValueData = null;
		while ((SPPersistedObject)(object)searchTopologyRemoveAllNodesReturnValueData == (SPPersistedObject)null && num2 < num)
		{
			searchTopologyRemoveAllNodesReturnValueData = ((SPPersistedObject)searchServiceApplication).GetChild<SearchTopologyRemoveAllNodesReturnValueData>(text);
			if ((SPPersistedObject)(object)searchTopologyRemoveAllNodesReturnValueData == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(19011222u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not find instance of SearchTopologyRemoveAllNodesReturnValueData for constellation {0} iteration {1}. Keep trying...", systemName, num2);
				num2++;
				Thread.Sleep(1000);
			}
		}
		if ((SPPersistedObject)(object)searchTopologyRemoveAllNodesReturnValueData == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(19011223u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Could not find instance of SearchTopologyRemoveAllNodesReturnValueData for constellation {0}. Creating new object", systemName);
			searchTopologyRemoveAllNodesReturnValueData = new SearchTopologyRemoveAllNodesReturnValueData(text, (SPPersistedObject)(object)searchServiceApplication);
			((SPPersistedObject)searchTopologyRemoveAllNodesReturnValueData).Update();
		}
		else
		{
			searchTopologyRemoveAllNodesReturnValueData = ((SPPersistedObject)searchTopologyRemoveAllNodesReturnValueData).Clone() as SearchTopologyRemoveAllNodesReturnValueData;
		}
		return searchTopologyRemoveAllNodesReturnValueData;
	}

	private static string ObjectName(string systemName)
	{
		return "ReturnValue-RemoveAllNodes-" + systemName;
	}
}
