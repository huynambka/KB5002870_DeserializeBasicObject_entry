using System.Collections.Generic;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class TaxonomicProperties : IVersionable<TaxonomicProperties>
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public List<ProfilePropertyValue> Skills { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public List<ProfilePropertyValue> PastProjects { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public List<ProfilePropertyValue> Interest { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public List<ProfilePropertyValue> Schools { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public List<ProfilePropertyValue> Responsibilities { get; set; }

	public TaxonomicProperties ToVersion(int version)
	{
		if (version >= 1 && version <= 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
