using System.Runtime.Serialization;

namespace Microsoft.SharePoint.BusinessData.Administration;

[DataContract(Name = "MetadataObjectNotFoundExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
internal class MetadataObjectNotFoundExceptionState : MetadataExceptionState
{
	[DataMember]
	public string SearchCriteria;

	public override MetadataException ReconstructException => new MetadataObjectNotFoundException(this);
}
