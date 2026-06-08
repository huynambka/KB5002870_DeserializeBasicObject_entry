using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Name = "Site", Namespace = "http://schemas.microsoft.com/windowsazure")]
internal class PublicAzureSite
{
	[DataMember(IsRequired = false)]
	public string Name { get; set; }

	[DataMember(IsRequired = false)]
	public string[] HostNames { get; set; }

	[DataMember(IsRequired = false)]
	public PublicAzureWebSpace WebSpaceToCreate { get; set; }
}
