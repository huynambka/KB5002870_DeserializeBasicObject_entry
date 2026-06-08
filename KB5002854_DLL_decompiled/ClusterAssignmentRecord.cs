using System;
using System.Runtime.Serialization;

[DataContract]
public class ClusterAssignmentRecord
{
	[DataMember(IsRequired = false, EmitDefaultValue = false)]
	public Uri FixedClusterUri { get; set; }

	[DataMember(IsRequired = false, EmitDefaultValue = false)]
	public Uri DynamicClusterUri { get; set; }

	[DataMember]
	public int TTLSeconds { get; set; }

	public override string ToString()
	{
		return $"ClusterAssignmentRecord (FixedClusterUri={FixedClusterUri}, DynamicClusterUri={DynamicClusterUri}, TTL={TTLSeconds}s)";
	}
}
