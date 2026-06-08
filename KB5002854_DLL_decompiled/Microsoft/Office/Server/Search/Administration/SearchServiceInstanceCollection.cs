using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("477AE505-FED0-4297-AC9B-3A71028345B4")]
internal sealed class SearchServiceInstanceCollection : SPPersistedChildCollection<SearchServiceInstance>
{
	public SearchServiceInstanceCollection(SPServer server)
		: base((SPPersistedObject)(object)server)
	{
	}
}
