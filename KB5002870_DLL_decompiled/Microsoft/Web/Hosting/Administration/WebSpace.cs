using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class WebSpace
{
	[DataMember(IsRequired = false)]
	public string Name { get; set; }

	[DataMember(IsRequired = false)]
	public string Plan { get; set; }

	[DataMember(IsRequired = false)]
	public string Subscription { get; set; }

	[DataMember(IsRequired = false)]
	public string GeoLocation { get; set; }
}
