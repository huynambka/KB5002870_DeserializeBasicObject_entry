using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal class SPJsonWebKeyMetadataDocument
{
	[DataMember(Name = "keys", EmitDefaultValue = false)]
	public SPJsonWebKeyMetadata[] Keys { get; set; }
}
