using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
public struct TriggerUpdate
{
	[DataMember]
	public string description;

	[DataMember]
	public DateTime nextStart;
}
