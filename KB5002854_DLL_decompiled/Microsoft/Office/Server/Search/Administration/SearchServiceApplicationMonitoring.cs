using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("2D7F14A4-289F-47bf-BD65-5A933FC13EA5")]
internal class SearchServiceApplicationMonitoring : SPPersistedObject
{
	[Persisted]
	private float queriesPerMinute;

	[Persisted]
	private float crawlDocumentsPerSecond;

	public float QueriesPerMinute
	{
		get
		{
			return queriesPerMinute;
		}
		set
		{
			queriesPerMinute = value;
		}
	}

	public float CrawlDocumentsPerSecond
	{
		get
		{
			return crawlDocumentsPerSecond;
		}
		set
		{
			crawlDocumentsPerSecond = value;
		}
	}

	public SearchServiceApplicationMonitoring()
	{
	}

	public SearchServiceApplicationMonitoring(string name, SearchServiceApplication parent)
		: base(name, (SPPersistedObject)(object)parent)
	{
	}
}
