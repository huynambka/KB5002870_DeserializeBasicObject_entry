using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class PublishingCredential
{
	[DataMember(IsRequired = true)]
	public string UserName { get; set; }

	[DataMember(IsRequired = true)]
	public string Password { get; set; }
}
