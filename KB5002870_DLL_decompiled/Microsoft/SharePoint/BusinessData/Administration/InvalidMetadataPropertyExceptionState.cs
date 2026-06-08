using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration;

[DataContract(Name = "InvalidMetadataPropertyExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
internal class InvalidMetadataPropertyExceptionState : MetadataExceptionState
{
	[DataMember]
	public string InvalidPropertyName;

	[DataMember]
	public string MetadataObjectName;

	public override MetadataException ReconstructException => new InvalidMetadataPropertyException(this);
}
