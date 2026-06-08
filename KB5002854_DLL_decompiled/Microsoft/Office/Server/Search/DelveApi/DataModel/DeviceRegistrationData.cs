using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class DeviceRegistrationData
{
	[DataMember]
	public string Platform { get; set; }

	[DataMember]
	public string ActivityId { get; set; }

	[DataMember]
	public string DeviceToken { get; set; }

	[DataMember]
	public string AppId { get; set; }

	[DataMember]
	public string DeviceId { get; set; }

	[DataMember]
	public DateTimeOffset Expiration { get; set; }
}
