using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QuerySuggestionResults", ServerTypeId = "{EF071CB4-7FAB-4E8D-9480-F15D30DC696D}", SampleUrl = "{apiroot}/search/suggest", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class QuerySuggestionResults
{
	private QuerySuggestionQuery[] _queries;

	private PersonalResultSuggestion[] _personalResults;

	private string[] _nameSuggestions;

	[ClientCallable]
	[DataMember]
	public QuerySuggestionQuery[] Queries
	{
		get
		{
			return _queries;
		}
		set
		{
			_queries = value;
		}
	}

	[ClientCallable]
	[DataMember]
	public PersonalResultSuggestion[] PersonalResults
	{
		get
		{
			return _personalResults;
		}
		set
		{
			_personalResults = value;
		}
	}

	[ClientCallable]
	[DataMember]
	public string[] PeopleNames
	{
		get
		{
			return _nameSuggestions;
		}
		set
		{
			_nameSuggestions = value;
		}
	}

	public QuerySuggestionResults(QuerySuggestionQuery[] queries, PersonalResultSuggestion[] personalResults, string[] names)
	{
		_queries = queries;
		_personalResults = personalResults;
		_nameSuggestions = names;
	}
}
