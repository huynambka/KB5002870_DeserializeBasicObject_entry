using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal class Query
{
	[DataMember]
	public Matches Matches { get; set; }

	public bool HasMatch()
	{
		if (Matches != null && Matches.Results != null)
		{
			return Matches.Results.FirstOrDefault() != null;
		}
		return false;
	}
}
