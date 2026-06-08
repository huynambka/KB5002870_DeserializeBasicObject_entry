using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[DataContract]
public class EptInfo
{
	[DataMember]
	public Guid EptUid { get; set; }

	[DataMember]
	public string EptName { get; set; }

	[DataMember]
	public string EptDescription { get; set; }

	[DataMember]
	public string CreatePdpUrl { get; set; }

	[DataMember]
	public string EptImageUrl { get; set; }

	[DataMember]
	public bool IsManaged { get; set; }

	[DataMember]
	public bool IsDefaultEpt { get; set; }

	[DataMember]
	public bool HasWorkflow { get; set; }
}
