using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class User
{
	[DataMember(IsRequired = false)]
	public string Name { get; set; }

	[DataMember(IsRequired = false)]
	public string PublishingUserName { get; set; }

	[DataMember(IsRequired = false)]
	public string PublishingPassword { get; set; }
}
