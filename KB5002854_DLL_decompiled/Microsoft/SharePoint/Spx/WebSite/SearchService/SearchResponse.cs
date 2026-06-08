using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "SearchResponse", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class SearchResponse : ResponseBase
{
	[OptionalField]
	private QuerySuggestion QuerySuggestionField;

	[OptionalField]
	private SearchResultSet[] ResultSetsField;

	[DataMember]
	public QuerySuggestion QuerySuggestion
	{
		get
		{
			return QuerySuggestionField;
		}
		set
		{
			if (!object.ReferenceEquals(QuerySuggestionField, value))
			{
				QuerySuggestionField = value;
				RaisePropertyChanged("QuerySuggestion");
			}
		}
	}

	[DataMember]
	public SearchResultSet[] ResultSets
	{
		get
		{
			return ResultSetsField;
		}
		set
		{
			if (!object.ReferenceEquals(ResultSetsField, value))
			{
				ResultSetsField = value;
				RaisePropertyChanged("ResultSets");
			}
		}
	}
}
