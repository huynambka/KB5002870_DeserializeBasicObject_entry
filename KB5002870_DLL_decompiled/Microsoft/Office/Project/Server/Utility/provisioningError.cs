using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Utility;

[DataContract]
internal class provisioningError
{
	[DataMember]
	public string errorDetail { get; set; }

	[DataMember]
	internal bool resolved { get; set; }

	[DataMember]
	public string service { get; set; }

	[DataMember]
	public DateTime? timestamp { get; set; }
}
