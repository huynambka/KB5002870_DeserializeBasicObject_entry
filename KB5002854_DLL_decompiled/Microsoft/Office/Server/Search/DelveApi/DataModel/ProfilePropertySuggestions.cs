using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class ProfilePropertySuggestions : IVersionable<ProfilePropertySuggestions>
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string DisplayName { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string TermPath { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string TermId { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public string Synonyms { get; set; }

	public ProfilePropertySuggestions ToVersion(int version)
	{
		if (version >= 1 && version <= 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
