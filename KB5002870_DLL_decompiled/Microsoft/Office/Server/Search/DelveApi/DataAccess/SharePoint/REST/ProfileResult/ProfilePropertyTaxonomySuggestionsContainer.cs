using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class ProfilePropertyTaxonomySuggestionsContainer
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal List<ProfilePropertyTaxonomySuggestionGroups> Groups { get; set; }
}
