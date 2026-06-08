using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class SearchTagSuggestions
{
	[DataMember]
	internal string TDSuggestionsBatchId { get; set; }

	[DataMember]
	internal string TDSuggestionsInstanceId { get; set; }

	[DataMember]
	internal List<Suggestion> Suggestions { get; set; }
}
