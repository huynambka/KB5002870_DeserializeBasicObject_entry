using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration;

[DataContract(Name = "InvalidMetadataObjectExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
internal class InvalidMetadataObjectExceptionState : MetadataExceptionState
{
	[DataMember]
	public string InvalidFieldName;

	[DataMember]
	public string InvalidMetadataObjectName;

	[DataMember]
	public uint InvalidMetadataObjectId;

	public override MetadataException ReconstructException => new InvalidMetadataObjectException(this);
}
