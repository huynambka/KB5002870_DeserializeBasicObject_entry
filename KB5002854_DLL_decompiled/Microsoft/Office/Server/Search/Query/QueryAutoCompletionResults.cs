using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QueryAutoCompletionResults", ServerTypeId = "{A18D0722-E006-476B-B783-8F64C2859507}", SampleUrl = "{apiroot}/search/autocompletions", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class QueryAutoCompletionResults
{
	[ClientCallable]
	[DataMember]
	public IEnumerable<QueryAutoCompletion> Queries { get; set; }

	[ClientCallable]
	[DataMember]
	public string CorrelationId { get; set; }

	[ClientCallable]
	[DataMember]
	public long CoreExecutionTimeMs { get; set; }

	public QueryAutoCompletionResults(IEnumerable<QueryAutoCompletion> autoCompletions, string correlationId, long coreExecutionTimeMs)
	{
		Queries = autoCompletions;
		CorrelationId = correlationId;
		CoreExecutionTimeMs = coreExecutionTimeMs;
	}
}
