using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Http;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
internal class ZeroTermsQuerySuggestionParameters
{
	[DataMember]
	public QueryProperties Properties { get; set; }

	[DataMember]
	public int NumberOfQuerySuggestions { get; set; }

	[DataMember]
	public int NumberOfResultSuggestions { get; set; }

	[DataMember]
	public bool CapitalizeFirstLetters { get; set; }
}
