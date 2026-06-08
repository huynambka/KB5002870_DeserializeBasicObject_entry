using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "PromotedResultsOperationsResult", ServerTypeId = "{79c14aea-3c92-4181-932b-a4db9d0ff597}", SampleUrl = "{apiroot}/searchsetting/getpromotedresultqueryrules", ValueObject = true)]
public sealed class PromotedResultsOperationsResult
{
	[ClientCallable]
	[DataMember]
	public SearchObjectOwnerResult SearchObjectOwner { get; set; }

	[ClientCallable]
	[DataMember]
	public IList<PromotedResultQueryRule> Result { get; set; }
}
