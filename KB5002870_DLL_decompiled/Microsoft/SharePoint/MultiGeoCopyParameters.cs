using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{b9902d98-ef0e-4212-bfaa-0274917287d3}", ValueObject = true, Name = "MultiGeoCopyParameters")]
[DataContract]
[SubsetCallableType]
public class MultiGeoCopyParameters
{
	[ClientCallable]
	[DataMember(Name = "jobId")]
	public Guid jobId { get; set; }

	[ClientCallable]
	[DataMember(Name = "userId")]
	public int userId { get; set; }

	[ClientCallable]
	[DataMember(Name = "binaryPayload")]
	public byte[] binaryPayload { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public MultiGeoCopyParameters()
	{
	}

	[ClientCallable]
	public MultiGeoCopyParameters(Guid jobId, byte[] binaryPayload, int userId)
	{
		this.jobId = jobId;
		this.binaryPayload = binaryPayload;
		this.userId = userId;
	}
}
