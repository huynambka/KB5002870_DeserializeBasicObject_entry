using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal class Queries
{
	[DataMember(Name = "results")]
	public IList<Query> Results { get; set; }
}
