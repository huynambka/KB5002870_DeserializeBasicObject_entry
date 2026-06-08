using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Http;

[DataContract]
public class SearchComponentStatus
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string ServerName { get; set; }

	[DataMember]
	public string ConstellationName { get; set; }

	[DataMember]
	public string ConstellationType { get; set; }

	[DataMember]
	public Guid TopologyId { get; set; }

	[DataMember]
	public string State { get; set; }

	[DataMember]
	public string Message { get; set; }
}
