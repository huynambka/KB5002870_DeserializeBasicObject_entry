using System.ComponentModel;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class Subscription
{
	[DataMember]
	[Description("Subscription Name")]
	public string Name { get; set; }

	[DataMember]
	[Description("Subscription Description")]
	public string Description { get; set; }

	[DataMember]
	public bool Suspended { get; set; }

	[DataMember]
	public string OwnerUserName { get; set; }
}
