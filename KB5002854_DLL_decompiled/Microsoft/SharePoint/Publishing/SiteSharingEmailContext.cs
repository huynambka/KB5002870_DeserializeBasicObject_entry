using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SiteSharingEmailContext", ServerTypeId = "2d732678-a6ff-42a8-91e0-ee9ff0b3213c", ValueObject = true)]
[DataContract]
public class SiteSharingEmailContext
{
	[ClientCallable(Name = "Url", IsBeta = true)]
	[DataMember]
	public string Url { get; set; }

	[ClientCallable(Name = "Message", IsBeta = true)]
	[DataMember]
	public string Message { get; set; }

	[ClientCallable(Name = "CustomTitle", IsBeta = true)]
	[DataMember]
	public string CustomTitle { get; set; }

	[ClientCallable(Name = "CustomDescription", IsBeta = true)]
	[DataMember]
	public string CustomDescription { get; set; }
}
