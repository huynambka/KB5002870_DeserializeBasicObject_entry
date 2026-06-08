using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[DataContract]
public class RetentionEventStatus
{
	[DataMember]
	public Guid Identity { get; set; }

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public uint ProcessedItems { get; set; }

	[DataMember]
	public uint FailedItems { get; set; }

	[DataMember]
	public string LastException { get; set; }

	[DataMember]
	public bool Completed { get; set; }

	[DataMember]
	public int NumberOfRetries { get; set; }

	public override string ToString()
	{
		return JsonUtils.Serialize(this);
	}
}
