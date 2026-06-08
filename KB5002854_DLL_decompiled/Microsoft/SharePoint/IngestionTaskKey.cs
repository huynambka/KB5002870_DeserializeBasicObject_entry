using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{3314041B-E208-4492-A0E9-A275FA3F6204}", ValueObject = true)]
[DataContract]
[Serializable]
[SubsetCallableType]
public class IngestionTaskKey
{
	[ClientCallable]
	[DataMember]
	public string IngestionTableAccountName { get; set; }

	[ClientCallable]
	[DataMember]
	public string IngestionTableAccountKey { get; set; }

	[ClientCallable]
	[DataMember]
	public string JobId { get; set; }

	[ClientCallable]
	[DataMember]
	public string TaskId { get; set; }

	[ClientCallable]
	[DataMember]
	public string TenantName { get; set; }
}
