using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration;

[DataContract(Name = "ConcurrentModificationExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
internal class ConcurrentModificationExceptionState : MetadataExceptionState
{
	[DataMember]
	public uint MetadataObjectId;

	public override MetadataException ReconstructException => new ConcurrentModificationException(this);
}
