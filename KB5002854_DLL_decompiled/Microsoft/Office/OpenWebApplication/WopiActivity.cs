using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiActivity
{
	[DataMember]
	public string Type { get; set; }

	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public string Timestamp { get; set; }

	[DataMember]
	public string HostTimestamp { get; set; }

	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiPerson[] People { get; set; }

	[DataMember]
	public Dictionary<string, object> Data { get; set; }

	public WopiActivity()
	{
		Type = string.Empty;
		Id = string.Empty;
		Timestamp = string.Empty;
		HostTimestamp = string.Empty;
		People = new Microsoft.Office.OpenWebApplication.WopiPerson[0];
		Data = new Dictionary<string, object>();
	}
}
