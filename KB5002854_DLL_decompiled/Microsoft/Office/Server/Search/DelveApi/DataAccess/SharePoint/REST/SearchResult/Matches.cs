using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

[DataContract]
internal class Matches
{
	[DataMember(Name = "results")]
	public IList<ActivityTagSuggestion> Results { get; set; }
}
