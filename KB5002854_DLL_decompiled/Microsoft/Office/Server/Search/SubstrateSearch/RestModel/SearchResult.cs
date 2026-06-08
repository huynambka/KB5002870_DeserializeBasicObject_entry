using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal sealed class SearchResult
{
	[DataMember]
	public int ElapsedTime { get; set; }

	[DataMember]
	public IEnumerable<KeyValue> Properties { get; set; }

	[DataMember]
	public string SpellingSuggestion { get; set; }

	[DataMember]
	public IEnumerable<Guid> TriggeredRules { get; set; }

	[DataMember]
	public QueryResult PrimaryQueryResult { get; set; }

	[DataMember]
	public IEnumerable<QueryResult> SecondaryQueryResults { get; set; }
}
