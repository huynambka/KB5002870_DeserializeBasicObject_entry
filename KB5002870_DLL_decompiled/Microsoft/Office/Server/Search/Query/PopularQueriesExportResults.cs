using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class PopularQueriesExportResults
{
	[DataMember]
	public DateTime TimeStamp { get; set; }

	[DataMember]
	public bool LastBucket { get; set; }

	[DataMember]
	public List<PopularQuery> PopularQueries { get; set; }
}
