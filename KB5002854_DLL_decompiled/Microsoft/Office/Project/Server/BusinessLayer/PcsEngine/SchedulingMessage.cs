using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class SchedulingMessage
{
	[DataMember]
	public SchedulingMessageId messageId { get; set; }

	[DataMember]
	public SchedulingMessageType messageType { get; set; }
}
