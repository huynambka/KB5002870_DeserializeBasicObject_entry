using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class WebPlan
{
	[DataMember]
	public string WebSystem { get; set; }
}
