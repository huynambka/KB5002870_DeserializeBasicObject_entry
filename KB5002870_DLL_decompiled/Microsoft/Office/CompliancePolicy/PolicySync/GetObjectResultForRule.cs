using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(RuleConfiguration))]
public class GetObjectResultForRule
{
	[DataMember]
	public RuleConfiguration GetObjectResult { get; set; }
}
