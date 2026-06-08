using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class ProfilePropertyTaxonomySuggestionGroups
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal bool IsNewKeyword;

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal List<ProfilePropertyTaxonomySuggestion> Suggestions;

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal string Header { get; set; }
}
