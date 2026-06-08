using System;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public class ProfileDateTime : IVersionable<ProfileDateTime>
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual int DateTimeType { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual DateTime DateTimeValue { get; set; }

	public ProfileDateTime ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
