using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "S", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class ServerEvent : Event
{
	[DataMember(Name = "CID")]
	public Guid CorrelationId { get; set; }
}
