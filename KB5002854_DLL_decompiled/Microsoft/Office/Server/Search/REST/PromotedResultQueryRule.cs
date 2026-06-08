using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "PromotedResultQueryRule", ServerTypeId = "{3d66dac4-a5ad-4b67-812b-937c59223204}", SampleUrl = "{apiroot}/searchsetting/getpromotedresultqueryrules", ValueObject = true)]
public sealed class PromotedResultQueryRule
{
	[ClientCallable]
	[DataMember]
	public string DisplayName { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime StartDate { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime EndDate { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime ReviewDate { get; set; }

	[ClientCallable]
	[DataMember]
	public string Contact { get; set; }

	[ClientCallable]
	[DataMember]
	public bool IsPromotedResultsOnly { get; set; }

	[ClientCallable]
	[DataMember]
	public IList<PromotedResult> PromotedResults { get; set; }

	[ClientCallable]
	[DataMember]
	public IList<QueryCondition> QueryConditions { get; set; }

	[ClientCallable]
	[DataMember]
	public IList<ContextCondition> ContextConditions { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime CreationDate { get; set; }

	[ClientCallable]
	[DataMember]
	public DateTime LastModifiedDate { get; set; }
}
