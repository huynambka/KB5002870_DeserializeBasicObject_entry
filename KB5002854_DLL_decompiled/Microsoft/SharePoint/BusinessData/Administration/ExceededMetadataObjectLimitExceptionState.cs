using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration;

[DataContract(Name = "ExceededMetadataObjectLimitExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
internal class ExceededMetadataObjectLimitExceptionState : MetadataExceptionState
{
	[DataMember]
	public int Limit;

	public override MetadataException ReconstructException => new ExceededMetadataObjectLimitException(this);
}
