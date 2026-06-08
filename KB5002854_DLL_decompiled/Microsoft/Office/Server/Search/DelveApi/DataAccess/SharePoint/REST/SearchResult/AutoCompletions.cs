using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal class AutoCompletions
{
	[DataMember]
	public Queries Queries { get; set; }

	public bool HasQueries()
	{
		if (Queries != null && Queries.Results != null)
		{
			return Queries.Results.FirstOrDefault() != null;
		}
		return false;
	}
}
