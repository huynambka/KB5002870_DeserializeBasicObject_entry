using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("D513D13D-DD24-4FBE-9FF9-73D59F980523")]
internal class SearchTopologyActivationExceptionData : SPPersistedObject
{
	private const string constObjectName = "SearchTopologyActivationExceptionData";

	[Persisted]
	private string message;

	public string Message
	{
		get
		{
			return message;
		}
		set
		{
			message = value;
		}
	}

	public SearchTopologyActivationExceptionData()
	{
	}

	private SearchTopologyActivationExceptionData(SPPersistedObject parent, string objectName)
		: base(objectName, parent)
	{
	}

	public static SearchTopologyActivationExceptionData GetInstance(SearchServiceApplication searchServiceApplication, string constellationName)
	{
		string fullObjectName = GetFullObjectName(constellationName);
		SearchTopologyActivationExceptionData searchTopologyActivationExceptionData = ((SPPersistedObject)searchServiceApplication).GetChild<SearchTopologyActivationExceptionData>(fullObjectName);
		if ((SPPersistedObject)(object)searchTopologyActivationExceptionData == (SPPersistedObject)null)
		{
			searchTopologyActivationExceptionData = new SearchTopologyActivationExceptionData((SPPersistedObject)(object)searchServiceApplication, fullObjectName);
			((SPPersistedObject)searchTopologyActivationExceptionData).Update();
		}
		return searchTopologyActivationExceptionData;
	}

	private static string GetFullObjectName(string constellationName)
	{
		return string.Format("{0}-{1}", "SearchTopologyActivationExceptionData", constellationName);
	}

	public void Clear()
	{
		message = string.Empty;
		((SPPersistedObject)this).Update();
	}
}
