using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.Log;

[DataContract]
public sealed class LogEntry
{
	[DataMember]
	public string EventId { get; set; }

	[DataMember]
	public Dictionary<string, object> Properties { get; set; }
}
