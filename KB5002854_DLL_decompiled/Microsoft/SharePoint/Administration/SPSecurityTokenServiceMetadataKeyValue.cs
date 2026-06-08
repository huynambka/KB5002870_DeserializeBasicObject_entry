using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal sealed class SPSecurityTokenServiceMetadataKeyValue
{
	[DataMember(Name = "type", EmitDefaultValue = false)]
	public string Type { get; set; }

	[DataMember(Name = "value", EmitDefaultValue = false)]
	public string Value { get; set; }
}
