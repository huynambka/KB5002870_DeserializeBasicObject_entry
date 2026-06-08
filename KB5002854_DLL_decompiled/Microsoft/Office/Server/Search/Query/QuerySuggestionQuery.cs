using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QuerySuggestionQuery", ServerTypeId = "{44908C33-C578-4342-905A-EE284B67B415}", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class QuerySuggestionQuery
{
	private string _queryBeforeHighlighting;

	internal string OriginalQuery => _queryBeforeHighlighting;

	[ClientCallable]
	[DataMember]
	public string Query { get; set; }

	[ClientCallable]
	[DataMember]
	public bool IsPersonal { get; set; }

	public QuerySuggestionQuery(string query, string queryBeforeHighlighting, bool isPersonal)
	{
		Query = query;
		IsPersonal = isPersonal;
		_queryBeforeHighlighting = queryBeforeHighlighting;
	}
}
