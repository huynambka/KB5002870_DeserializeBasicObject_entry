using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
[KnownType(typeof(AssociationConfiguration))]
public class GetObjectResultForAssociation
{
	[DataMember]
	public AssociationConfiguration GetObjectResult { get; set; }
}
