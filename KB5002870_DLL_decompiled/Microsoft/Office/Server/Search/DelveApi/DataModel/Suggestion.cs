using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
internal class Suggestion
{
	[DataMember]
	internal string SuggestedQuery { get; set; }

	[DataMember]
	internal string TDSuggestionId { get; set; }
}
