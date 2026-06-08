using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(PolicyConfiguration))]
public class GetObjectResultForPolicy
{
	[DataMember]
	public PolicyConfiguration GetObjectResult { get; set; }
}
