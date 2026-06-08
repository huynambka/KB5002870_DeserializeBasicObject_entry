using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "QueryCondition", ServerTypeId = "{ff443aec-c8ee-49ea-8e57-4678d78000a5}", SampleUrl = "{apiroot}/searchsetting/getpromotedresultqueryrules", ValueObject = true)]
public sealed class QueryCondition
{
	[ClientCallable]
	[DataMember]
	public string QueryConditionType { get; set; }

	[ClientCallable]
	[DataMember]
	public string MatchingOptions { get; set; }

	[ClientCallable]
	[DataMember]
	public string SubjectTermsOrigin { get; set; }

	[ClientCallable]
	[DataMember]
	public int LCID { get; set; }

	[ClientCallable]
	[DataMember]
	public IList<string> Terms { get; set; }
}
