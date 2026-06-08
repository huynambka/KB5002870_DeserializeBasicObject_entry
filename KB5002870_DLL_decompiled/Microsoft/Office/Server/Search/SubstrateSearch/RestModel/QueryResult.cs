using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

[DataContract]
internal sealed class QueryResult
{
	[DataMember]
	public string QueryId { get; set; }

	[DataMember]
	public Guid QueryRuleId { get; set; }

	[DataMember]
	public RelevantResults RelevantResults { get; set; }

	[DataMember]
	public RefinementResults RefinementResults { get; set; }

	[DataMember]
	public SpecialTermResults SpecialTermResults { get; set; }

	[DataMember]
	public IEnumerable<CustomResult> CustomResults { get; set; }
}
