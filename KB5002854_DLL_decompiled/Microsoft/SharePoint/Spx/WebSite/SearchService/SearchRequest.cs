using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "SearchRequest", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class SearchRequest : RequestBase
{
	[OptionalField]
	private string QueryField;

	[OptionalField]
	private SearchOptions SearchOptionsField;

	[OptionalField]
	private StructuredSearchQuery StructuredQueryField;

	[DataMember]
	public string Query
	{
		get
		{
			return QueryField;
		}
		set
		{
			if (!object.ReferenceEquals(QueryField, value))
			{
				QueryField = value;
				RaisePropertyChanged("Query");
			}
		}
	}

	[DataMember]
	public SearchOptions SearchOptions
	{
		get
		{
			return SearchOptionsField;
		}
		set
		{
			if (!object.ReferenceEquals(SearchOptionsField, value))
			{
				SearchOptionsField = value;
				RaisePropertyChanged("SearchOptions");
			}
		}
	}

	[DataMember]
	public StructuredSearchQuery StructuredQuery
	{
		get
		{
			return StructuredQueryField;
		}
		set
		{
			if (!object.ReferenceEquals(StructuredQueryField, value))
			{
				StructuredQueryField = value;
				RaisePropertyChanged("StructuredQuery");
			}
		}
	}
}
