using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(BindingConfiguration))]
public class GetObjectResultForBinding
{
	[DataMember]
	public BindingConfiguration GetObjectResult { get; set; }
}
