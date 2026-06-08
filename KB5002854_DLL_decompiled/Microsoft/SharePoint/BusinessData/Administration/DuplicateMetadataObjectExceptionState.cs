using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration;

[DataContract(Name = "DuplicateMetadataObjectExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
internal class DuplicateMetadataObjectExceptionState : MetadataExceptionState
{
	[DataMember]
	public string DuplicateFieldName;

	[DataMember]
	public string DuplicateMetadataObjectName;

	public override MetadataException ReconstructException => new DuplicateMetadataObjectException(this);
}
