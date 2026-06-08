using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal sealed class SPSecurityTokenServiceMetadataKey
{
	[DataMember(Name = "usage", EmitDefaultValue = false)]
	public string Usage { get; set; }

	[DataMember(Name = "keyValue", EmitDefaultValue = false)]
	public SPSecurityTokenServiceMetadataKeyValue KeyValue { get; set; }
}
