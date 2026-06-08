using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class ProfilePropertyTaxonomySuggestion
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal bool IsKeyword { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal bool IsSynonym { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal string Synonyms { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal string Description { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal string DefaultLabel { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal List<string> Completions { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal string Id { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal List<string> Paths { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	internal List<string> Starts { get; set; }
}
