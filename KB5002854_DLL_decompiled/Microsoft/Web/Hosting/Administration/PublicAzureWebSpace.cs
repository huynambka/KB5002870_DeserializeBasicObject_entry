using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
internal class PublicAzureWebSpace
{
	[DataMember(IsRequired = false)]
	public string GeoRegion { get; set; }

	[DataMember(IsRequired = false)]
	public string Name { get; set; }

	[DataMember(IsRequired = false)]
	public string Plan { get; set; }
}
