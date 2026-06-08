using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal sealed class SPSecurityTokenServiceMetadataEndpoint
{
	[DataMember(Name = "location", EmitDefaultValue = false)]
	public string Location { get; set; }

	[DataMember(Name = "protocol", EmitDefaultValue = false)]
	public string Protocol { get; set; }

	[DataMember(Name = "usage", EmitDefaultValue = false)]
	public string Usage { get; set; }
}
