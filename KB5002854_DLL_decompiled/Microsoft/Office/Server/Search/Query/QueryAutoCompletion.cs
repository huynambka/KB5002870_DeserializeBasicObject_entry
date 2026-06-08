using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QueryAutoCompletion", ServerTypeId = "{A2967D9C-4DE2-4B3E-B803-DDE07ACEDE25}", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class QueryAutoCompletion
{
	[ClientCallable]
	[DataMember]
	public string Query { get; set; }

	[ClientCallable]
	[DataMember]
	public IEnumerable<QueryAutoCompletionMatch> Matches { get; set; }

	[ClientCallable]
	[DataMember]
	public string Source { get; set; }

	[ClientCallable]
	[DataMember]
	public double Score { get; set; }

	public QueryAutoCompletion(IEnumerable<QueryAutoCompletionMatch> autoCompletionMatches, string query, string source, double score)
	{
		Matches = autoCompletionMatches;
		Query = query;
		Source = source;
		Score = score;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "QueryCompletionQuery(Query={0}, Source={1}, Score={2}, Matches=[{3}])", Query, Source, Score, string.Join(";", Matches));
	}
}
