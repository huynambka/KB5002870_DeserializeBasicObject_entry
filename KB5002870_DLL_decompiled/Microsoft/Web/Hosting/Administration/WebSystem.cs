using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class WebSystem
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Username { get; set; }

	[DataMember]
	public string Password { get; set; }

	[DataMember]
	public string FileShare { get; set; }

	[DataMember]
	public string PublishingDns { get; set; }

	[DataMember]
	public string FtpDns { get; set; }

	[DataMember]
	public string ParkingPage { get; set; }

	[DataMember]
	public string ParkingPageContent { get; set; }

	[DataMember]
	public string StorageDomain { get; set; }
}
